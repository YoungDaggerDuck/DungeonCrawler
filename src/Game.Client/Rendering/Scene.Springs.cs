// The two places where the lands of the island meet, as they move (decisions 0175 and 0176; Scene.cs is the hub): what of them is near the player, found by its tiles some times a second, as waters are; and the water that comes out of springs, wherever one is set into a wall (SpringArt.cs): the sheet that falls
// down the rock's front, what it throws up at its foot, a little mist, and the puddle it makes on dry ground. The warm lagoon's own is Scene.Lagoon.cs, the silver meadow's Scene.Silver.cs. Nothing here decides anything.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Art.Terrain;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    // How far from the player it is looked for, in tiles: past any window, and as far again as an ember tree is broad; and how often, in times a second.
    const int BordersAcross = Rings.Seen + 8, BordersDown = Rings.Seen + 8, BordersLooked = 8;

    // The falls near: the westmost of the springs that run together, and how many they are. The ember trees near, by the tile of their foot. And whether any silver grass, or warm water, is.
    // The falls near, and those that were there before the last of them changed: a spring is set beside another, or taken away, and until the pictures of the new fall are painted the old one runs on.
    List<(int X, int Y, int Many)> falls = [], fellBefore = [];
    bool fallsUnpainted;
    readonly List<(int X, int Y)> emberTrees = [];
    bool silverNear;
    double bordersLook;
    World? bordersOf;

    /// <summary>The falls of water near the player, each by the westmost of its springs and how many they are: for tests to read.</summary>
    public IReadOnlyList<(int X, int Y, int Many)> Falls => falls;

    void AddBorders(GameSession session, double between)
    {
        double clock = session.Clock + (between - 1) * GameSession.Tick;
        World world = session.World;
        if (bordersOf != world || clock >= bordersLook || clock < bordersLook - 1 || FallsHaveChanged(world))
        {
            if (bordersOf != world) falls.Clear();
            (bordersOf, bordersLook) = (world, clock + 1.0 / BordersLooked);
            LookForBorders(world);
        }
        AddFalls(world, clock);
        AddLagoons(session, clock);
        AddSilver(session, clock);
    }

    // True once a spring beside another has been taken away or set: looked for again at once, for one sees it.
    bool FallsHaveChanged(World world)
    {
        foreach ((int x, int y, int many) in falls)
            if (ChunkBaker.SpringRun(world, x, y) != many) return true;
        return false;
    }

    // All the falls near. One whose pictures are not painted yet has some of them painted in each frame, one fall at a time, so all are before anybody comes near enough to see it; and where it took the place of another a moment ago, that one is seen till then.
    void AddFalls(World world, double clock)
    {
        fallsUnpainted = false;
        ulong seen = 0;
        foreach ((int x, int y, int many) in falls)
        {
            int look = FallLook(world, x, y);
            if (art.Springs.IsPainted(many, look) || (!fallsUnpainted && art.Springs.Of(many, look) != null))
            {
                AddFall(world, x, y, many, clock);
                continue;
            }
            fallsUnpainted = true;
            for (int k = 0; k < Math.Min(64, fellBefore.Count); k++)
            {
                (int bx, int by, int was) = fellBefore[k];
                if (by != y || bx >= x + many || bx + was <= x || (seen >> k & 1) != 0) continue;
                seen |= 1UL << k;
                AddFall(world, bx, by, was, clock);
            }
        }
    }

    // Which of the falls one is: by its place, and by whether the open day falls on it, as it does on the brook of the forest path; the lagoon and the silver meadow have dim skies of their own.
    static int FallLook(World world, int tx, int ty) => Hash.Below(tx, ty, 0x5B00, SpringArt.Looks)
        + (world.GetTile(TileLayer.Ground, tx, ty + 1) is var ground && Tiles.IsSky[ground] && !Tiles.IsLagoon(ground) && ground != Tiles.SilverGrass && !Tiles.IsHall(ground) ? SpringArt.ByDay : 0);

    void LookForBorders(World world)
    {
        // (While the pictures of a new one are still being painted, what was there before it is still what is seen.)
        if (!fallsUnpainted) (falls, fellBefore) = (fellBefore, falls);
        falls.Clear();
        emberTrees.Clear();
        silverNear = snowNear = marshNear = glowNear = fireNear = false;
        vents.Clear();
        int px = Num.FloorToInt(PlayerX / World.TS), py = Num.FloorToInt(PlayerY / World.TS);
        for (int cy = Num.FloorDiv(py - BordersDown, Chunk.Size); cy <= Num.FloorDiv(py + BordersDown, Chunk.Size); cy++)
            for (int cx = Num.FloorDiv(px - BordersAcross, Chunk.Size); cx <= Num.FloorDiv(px + BordersAcross, Chunk.Size); cx++)
            {
                if (world.GetChunk(cx, cy) is not { } chunk) continue;
                ushort[] ground = chunk.Tiles(TileLayer.Ground), walls = chunk.Tiles(TileLayer.Wall), objects = chunk.Tiles(TileLayer.Object);
                for (int at = 0; at < Chunk.Area; at++)
                {
                    if (walls[at] == Tiles.SpringWall && ChunkBaker.SpringRun(world, chunk.TileX + at % Chunk.Size, chunk.TileY + at / Chunk.Size) is var many and > 0) falls.Add((chunk.TileX + at % Chunk.Size, chunk.TileY + at / Chunk.Size, many));
                    silverNear |= ground[at] == Tiles.SilverGrass;
                    snowNear |= ground[at] == Tiles.Snow;
                    marshNear |= Tiles.IsReedmere(ground[at]) || Tiles.IsPale(ground[at]);
                    glowNear |= ground[at] == Tiles.Threadsoil;
                    fireNear |= ground[at] == Tiles.Lava;
                    if (objects[at] == Tiles.Vent) vents.Add((chunk.TileX + at % Chunk.Size, chunk.TileY + at / Chunk.Size));
                    if (objects[at] == Tiles.EmberTree) emberTrees.Add((chunk.TileX + at % Chunk.Size, chunk.TileY + at / Chunk.Size));
                }
            }
    }

    // The water of a fall, from the front of its rock to what runs off from its foot.
    void AddFall(World world, int tx, int ty, int many, double clock)
    {
        double x = (tx + many / 2.0) * World.TS, foot = (ty + 1) * World.TS;
        if (Math.Abs(x - PlayerX) > seenX + many * World.TS || Math.Abs(foot - PlayerY) > seenY + 3 * World.TS) return;
        int look = FallLook(world, tx, ty);
        if (!art.Springs.IsPainted(many, look) || art.Springs.Of(many, look) is not { } water) return;
        int frame = (int)Math.Floor(clock * SpringArt.Rate + 5 * look), k = Num.FloorMod(frame, SpringArt.Frames);
        PixelCanvas fall = water.Falls[k], foam = water.Foams[Num.FloorMod(frame + 3, SpringArt.Frames)];
        int id = Num.FloorMod(tx * 31 + ty * 7, 4096);
        Movers.Add(new Mover { Picture = fall, OriginX = fall.Width / 2, OriginY = SpringArt.Foot, X = x, Y = foot + 0.2, Order = 1, Id = id });
        Movers.Add(new Mover { Picture = foam, OriginX = foam.Width / 2, OriginY = SpringArt.Foot, X = x, Y = foot + 0.2, Depth = foot + 6.5, Order = 1, Id = id });
        // On ground that is no water it makes a puddle.
        if (!IsWater(world, tx + many / 2, ty + 1)) Temple.OnGround.Add(new TempleView.Laid(art.Springs.Puddle(many, look), x, foot + 5, 0.92));
        for (int n = 0; n < 3 + 2 * many; n++)
        {
            double u = Wrapped(clock * 0.30 + Hash.Hash2(n, tx, 0x5B01));
            Puff(art.Steams, x + (Hash.Hash2(n, ty, 0x5B02) - 0.5) * many * World.TS, foot + 6 - 9 * u, 2.5 + 3.5 * u, 0.13 * Math.Pow(Math.Sin(Math.PI * u), 0.8), n);
        }
    }

    static bool IsWater(World world, int tx, int ty) => world.GetTile(TileLayer.Ground, tx, ty) is var ground && ground != Tiles.None && TerrainLooks.Ground(ground).Water != null;

    static double Wrapped(double t) => t - Math.Floor(t);

    // A soft round in the air, lit as what is under it is; never over the player's face, where it thins to nothing.
    void Puff(AirArt air, double x, double y, double high, double strength, int shape)
    {
        double dx = Math.Max(0, Math.Abs(x - PlayerX) - 1.35 * high - HeadHalf), dy = Math.Max(0, Math.Abs(y - (PlayerY - HeadUp)) - high - HeadHalf);
        strength *= Math.Clamp(Math.Sqrt(dx * dx + dy * dy) / 5, 0, 1);
        if (strength > 0.01) Temple.Soft.Add(new TempleView.Laid(air.Puff(high, shape), x, y, strength));
    }

    // How far over the player's middle their head is, and half how broad.
    const double HeadUp = 12, HeadHalf = 7;

    // True for a pixel that would lie over the player's face or hair.
    bool OverFace(double x, double y) => Math.Abs(x - PlayerX) <= HeadHalf + 1 && Math.Abs(y - (PlayerY - HeadUp)) <= HeadHalf + 1;
}
