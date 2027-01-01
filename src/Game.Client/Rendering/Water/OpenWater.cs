// A pool or a spring in the world, as water that moves (decision 0128; the owner, 23 December 2026: "For the water in the oasis etc. I LOVE the new look of it", "Add physics so it reflects a tad"; the look is tools/mockups/oasis.py and lively.py).
//
//   OpenWater.cs         which pixels are its water, how deep each is, its bottom, and what stands by it upside down
//   OpenWater.Paint.cs   a frame of it: its bottom and what lies in it, bent by its waves, and the glints on them
//   OpenWater.Fish.cs    the fish in it
//   OpenWater.Koi.cs     the koi of a pond that has them
//   OpenWater.Shade.cs   what somebody fishes for
//   OpenWater.Lights.cs  the blind lake, whose water shines where it is stirred
//   OpenWater.Things.cs  what stands in it and lies in it, and what comes up from below: the warm lagoon's
//   OpenWater.Thick.cs   magma: its bubbles, and the heat round what stands in it
//   OpenWater.Waders.cs  whoever wades in one that is shallow, and the bubbles that come up through it
//   OpenWater.Surf.cs    a sea: its shore, and the waves that come up it
//
// Its surface is a real one (WaterSurface). Its shore is the terrain painter's, by the tiles, so that what is water to the eye is water to the feet. A clear one is painted from its bottom up (LivingLook.Tints); any other keeps the picture the
// terrain painter gave it, and only moves.
//
// It is the client's alone: nothing here is saved, hashed or decides anything. It is made a row of its tiles a frame as it comes near, and kept while it is near; a frame of it makes nothing new.

using System.Numerics;
using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Art.Terrain;
using Game.Content;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class OpenWater
{
    const int TS = World.TS;

    /// <summary>Its tiles' rectangle, one tile more on every side, and the kind of ground it is.</summary>
    public int TileX { get; }
    public int TileY { get; }
    public int TilesWide { get; }
    public int TilesHigh { get; }
    public ushort Kind { get; }

    /// <summary>Where its pictures lie, in the world's art pixels, and how large they are.</summary>
    public int Left => TileX * TS;
    public int Top => TileY * TS;
    public int Wide => TilesWide * TS;
    public int High => TilesHigh * TS;

    /// <summary>The picture that lies with the ground, and what of it shines of itself, laid after the light: a flame that lies in it.</summary>
    public PixelCanvas Under { get; }
    public PixelCanvas Over { get; }

    /// <summary>True if anything in it shone when it was last painted.</summary>
    public bool Shines { get; private set; }

    /// <summary>True for a sea, whose waves run up its shore.</summary>
    public bool HasSurf => look.Surf;

    /// <summary>How many tiles of water it has.</summary>
    public int Tiled { get; }

    /// <summary>
    /// What may go on and on (LivingLook.Vast: magma, which is a lake here and a river there and all of it one) is kept in squares of so many tiles, each with so many round it that it knows and does not paint. So it is whole wherever one stands, no more of it is kept than is near,
    /// and where two squares meet nothing is seen: a pixel's depth is told from every shore that is near enough to change it.
    /// </summary>
    public const int Square = 24, Around = 4;

    /// <summary>True for such a square; and the tiles that are its own to paint: all of its rectangle for any other water.</summary>
    public bool Vast { get; }
    public int CoreX { get; }
    public int CoreY { get; }
    public int CoreWide { get; }
    public int CoreHigh { get; }

    readonly World world;
    readonly ArtLibrary art;
    readonly LivingLook look;
    readonly WaterLook shore;
    readonly bool[] water;
    readonly WaterScratch room;

    // Which tiles of its rectangle are its own: another water may reach into that, and is that one's to draw. (Each drew all there was in its rectangle once, and a pool was cut where the rectangle of one beside it ended.)
    readonly bool[] mine;

    // How far each pixel lies from the shore; and its bottom, seen through the water over it.
    readonly float[] far;
    readonly Vector4[] floor;

    // What stands by it, upside down: a colour, or 0. A flame's has its own mark.
    readonly uint[] mirror;
    readonly bool[] burns;
    int mirrored;
    bool looked;

    /// <summary>Its surface, once it is made.</summary>
    public WaterSurface? Surface { get; private set; }

    int rowsMade;

    /// <summary>True once it is whole, and may be drawn.</summary>
    public bool Ready => Surface != null;

    OpenWater(World world, ArtLibrary art, ushort kind, LivingLook look, int x0, int y0, int x1, int y1, HashSet<(int X, int Y)> own, WaterScratch? shared)
    {
        (this.world, this.art, Kind, this.look, Tiled, room, Vast) = (world, art, kind, look, own.Count, shared ?? new WaterScratch(), look.Vast);
        shore = TerrainLooks.Ground(kind).Water!;
        int shoreTiles = look.Surf ? ShoreTiles : 0;
        (TileX, TileY, TilesWide, TilesHigh) = (x0 - 1, y0 - 1 - shoreTiles, x1 - x0 + 3, y1 - y0 + 3 + shoreTiles);
        (CoreX, CoreY, CoreWide, CoreHigh) = Vast ? (x0 + Around, y0 + Around, Square, Square) : (TileX, TileY, TilesWide, TilesHigh);
        mine = new bool[TilesWide * TilesHigh];
        foreach ((int x, int y) in own) mine[(y - TileY) * TilesWide + x - TileX] = true;
        (Under, Over) = (new PixelCanvas(Wide, High), new PixelCanvas(Wide, High));
        (water, far, floor, mirror, burns) = (new bool[Wide * High], new float[Wide * High], new Vector4[Wide * High], new uint[Wide * High], new bool[Wide * High]);
    }

    /// <summary>How a ground's water moves, if it does.</summary>
    public static LivingLook? LivingAt(World world, int tx, int ty)
    {
        ushort ground = TerrainPainter.WaterUnder(world.GetTile(TileLayer.Ground, tx, ty));
        return ground == Tiles.None || world.GetTile(TileLayer.Wall, tx, ty) != Tiles.None ? null : TerrainLooks.Ground(ground).Water?.Living;
    }

    /// <summary>How far a water may reach, in tiles across and down: one that is larger is drawn as far as that.</summary>
    public const int Most = 120;

    /// <summary>The water a tile is of, or nothing if some of it is not in the world yet; and the rectangle of the tiles that were found of it.</summary>
    public static OpenWater? Of(World world, ArtLibrary art, int tx, int ty, out (int X0, int Y0, int X1, int Y1) found, WaterScratch? shared = null)
    {
        found = (tx, ty, tx, ty);
        if (LivingAt(world, tx, ty) is not { } look) return null;
        ushort kind = TerrainPainter.WaterUnder(world.GetTile(TileLayer.Ground, tx, ty));
        if (look.Vast) return SquareOf(world, art, kind, look, Engine.Num.FloorDiv(tx, Square) * Square, Engine.Num.FloorDiv(ty, Square) * Square, out found, shared);
        var seen = new HashSet<(int, int)> { (tx, ty) };
        var queue = new Queue<(int X, int Y)>(seen);
        (int x0, int y0, int x1, int y1) = (tx, ty, tx, ty);
        bool whole = true;
        while (queue.Count > 0)
        {
            (int x, int y) = queue.Dequeue();
            (x0, y0, x1, y1) = (Math.Min(x0, x), Math.Min(y0, y), Math.Max(x1, x), Math.Max(y1, y));
            foreach ((int nx, int ny) in ((int, int)[])[(x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)])
            {
                if (world.ChunkAt(nx, ny) == null)
                {
                    whole = false;
                    continue;
                }
                if (Math.Abs(nx - tx) > Most / 2 || Math.Abs(ny - ty) > Most / 2 || TerrainPainter.WaterUnder(world.GetTile(TileLayer.Ground, nx, ny)) != kind || LivingAt(world, nx, ny) == null || !seen.Add((nx, ny))) continue;
                queue.Enqueue((nx, ny));
            }
        }
        found = (x0, y0, x1, y1);
        if (!whole) return null;
        for (int y = y0 - 3; y <= y1 + 3; y++)
            for (int x = x0 - 3; x <= x1 + 3; x++)
                if (world.ChunkAt(x, y) == null) return null;
        return new OpenWater(world, art, kind, look, x0, y0, x1, y1, seen, shared);
    }

    // The square that begins at a tile, of what goes on and on: whatever of it lies in there, whether or not it is one piece there.
    static OpenWater? SquareOf(World world, ArtLibrary art, ushort kind, LivingLook look, int x0, int y0, out (int X0, int Y0, int X1, int Y1) found, WaterScratch? shared)
    {
        found = (x0, y0, x0 + Square - 1, y0 + Square - 1);
        for (int y = y0 - Around - 4; y < y0 + Square + Around + 4; y++)
            for (int x = x0 - Around - 4; x < x0 + Square + Around + 4; x++)
                if (world.ChunkAt(x, y) == null) return null;
        var own = new HashSet<(int, int)>();
        for (int y = y0 - Around - 1; y <= y0 + Square + Around; y++)
            for (int x = x0 - Around - 1; x <= x0 + Square + Around; x++)
                if (TerrainPainter.WaterUnder(world.GetTile(TileLayer.Ground, x, y)) == kind && LivingAt(world, x, y) != null) own.Add((x, y));
        return new OpenWater(world, art, kind, look, x0 - Around, y0 - Around, x0 + Square + Around - 1, y0 + Square + Around - 1, own, shared);
    }

    /// <summary>True if a tile lies in the rectangle that is its own to paint.</summary>
    public bool Holds(int tx, int ty) => tx >= CoreX && ty >= CoreY && tx < CoreX + CoreWide && ty < CoreY + CoreHigh;

    /// <summary>How far off it lies from a tile, across or down.</summary>
    public int Away(int tx, int ty) => Math.Max(Math.Max(CoreX - tx, tx - CoreX - CoreWide + 1), Math.Max(CoreY - ty, ty - CoreY - CoreHigh + 1));

    /// <summary>True for one that is thick, as magma: nothing falls into it with a splash.</summary>
    public bool Thick => look.Thick;

    /// <summary>How fast all of it goes, beside water: its own clock is the game's times that.</summary>
    public double Pace => look.Pace;

    /// <summary>True for a tile of it.</summary>
    public bool Owns(int tx, int ty) => Holds(tx, ty) && Mine(tx, ty);

    // The same, and for a tile a square knows about round its own.
    bool Mine(int tx, int ty) => tx >= TileX && ty >= TileY && tx < TileX + TilesWide && ty < TileY + TilesHigh && mine[(ty - TileY) * TilesWide + tx - TileX];

    // True for a tile of it, and for one beside one, where its shore may run.
    bool Touches(int tx, int ty)
    {
        for (int j = -1; j <= 1; j++)
            for (int i = -1; i <= 1; i++)
                if (Mine(tx + i, ty + j)) return true;
        return false;
    }

    /// <summary>True for a place that is its water, in the world's art pixels.</summary>
    public bool Wet(double x, double y)
    {
        int px = (int)Math.Floor(x) - Left, py = (int)Math.Floor(y) - Top;
        return (uint)px < (uint)Wide && (uint)py < (uint)High && water[py * Wide + px];
    }

    // How far a place lies from its shore, in pixels; 0 on land.
    float Out(double x, double y)
    {
        int px = (int)Math.Floor(x) - Left, py = (int)Math.Floor(y) - Top;
        return (uint)px < (uint)Wide && (uint)py < (uint)High ? far[py * Wide + px] : 0;
    }

    /// <summary>Makes the next row of its tiles: which of its pixels are water, and what the ground's own picture has there. After the last, how deep it is and its bottom, a few rows a frame, and then its surface.</summary>
    public void Make()
    {
        if (Ready) return;
        int step = rowsMade++;
        if (step < TilesHigh)
        {
            Span<bool> tile = stackalloc bool[TS * TS];
            int ty = TileY + step;
            if (look.Tints == null) TerrainPainter.PaintGround(world, Under, TileX, TileY, TileX, ty, TileX + TilesWide - 1, ty);
            ReadOnlySpan<uint> painted = Under.Pixels;
            for (int t = 0; t < TilesWide; t++)
            {
                bool others = !look.Surf && (TerrainPainter.WaterUnder(world.GetTile(TileLayer.Ground, TileX + t, ty)) == Kind ? !Mine(TileX + t, ty) : !Touches(TileX + t, ty));
                if (others) tile.Clear();
                else if (shore.Sunken != null)
                {
                    tile.Clear();
                    if (world.GetTile(TileLayer.Ground, TileX + t, ty) == Kind) TerrainPainter.SunkenWater(world, TileX + t, ty, tile);
                }
                else if (look.Surf) break;
                else if (TerrainPainter.IsPatched(Kind)) TerrainPainter.PatchWater(world, Kind, TileX + t, ty, tile);
                else TerrainPainter.RoundWater(world, TileX + t, ty, shore.RoundReach, tile);
                for (int k = 0; k < tile.Length; k++)
                {
                    int i = (step * TS + k / TS) * Wide + t * TS + k % TS;
                    water[i] = tile[k];
                    if (look.Tints != null) continue;
                    uint p = painted[i];
                    floor[i] = new Vector4(p & 255, (p >> 8) & 255, (p >> 16) & 255, 0);
                }
            }
            return;
        }
        if (step == TilesHigh)
        {
            if (look.Surf) Coast();
            else
            {
                UnderRock(true);
                Fathom();
                UnderRock(false);
            }
            if (look.Brink > 0) Bank();
            return;
        }
        int row = step - TilesHigh - 1;
        if (row < TilesHigh)
        {
            if (look.Tints != null) LayBottom(row);
            return;
        }
        Under.Edit().Clear();
        Stand();
        StandIn();
        Surface = new WaterSurface(Left, Top, Wide, High, water, room) { Flows = look.Flows, Long = look.Long };
        Stock();
        StockKoi();
        StockLights();
    }

    // What is seen of a brook's own tiles that is not water, where its shore rounds off their corners: the ground beside it goes on there as it is, and right at the water it is darker, where it turns down to it.
    void Bank()
    {
        banks = new uint[Wide * High];
        for (int y = 1; y < High - 1; y++)
            for (int x = 1; x < Wide - 1; x++)
            {
                int i = y * Wide + x;
                if (water[i] || Beside(Left + x, Top + y) is not (not 0 and var ground)) continue;
                bool brink = water[i + 1] || water[i - 1] || water[i + Wide] || water[i - Wide];
                banks[i] = !brink ? ground : new Rgba((byte)((ground & 255) * look.Brink), (byte)(((ground >> 8) & 255) * look.Brink), (byte)(((ground >> 16) & 255) * look.Brink)).Packed;
            }
    }

    // A corner of a tile of its own that its shore rounds off: what lies beside it there, so that it goes on up to the water.
    uint Beside(int x, int y)
    {
        int tx = Engine.Num.FloorDiv(x, TS), ty = Engine.Num.FloorDiv(y, TS);
        if (TerrainPainter.WaterUnder(world.GetTile(TileLayer.Ground, tx, ty)) != Kind || world.IsWall(tx, ty)) return 0;
        foreach ((int dx, int dy) in (ReadOnlySpan<(int, int)>)[(x - tx * TS < TS / 2 ? -1 : 1, 0), (0, y - ty * TS < TS / 2 ? -1 : 1)])
        {
            ushort ground = world.GetTile(TileLayer.Ground, tx + dx, ty + dy);
            if (ground != Tiles.None && !world.IsWall(tx + dx, ty + dy) && TerrainPainter.WaterUnder(ground) != Kind && TerrainLooks.Ground(ground).Tile is { } tile) return tile.At(x, y);
        }
        return 0;
    }

    uint[]? banks;

    // How far every pixel lies from the shore: a chamfer, two passes.
    void Fathom()
    {
        // (Where a square ends there is no shore: it goes on.)
        for (int i = 0; i < far.Length; i++) far[i] = water[i] && (Vast || i % Wide is > 0 && i % Wide < Wide - 1 && i >= Wide && i < far.Length - Wide) ? 400 : 0;
        Chamfer(far);
    }

    // The lagoon goes on under a rock whose foot is in it: how far out it is there is told by its sand alone (decision 0176). So does the brook where it comes out of the rock and where it goes into it (decision 0203).
    void UnderRock(bool wet)
    {
        if (Kind is not (Tiles.LagoonWater or Tiles.HotSpring or Tiles.ScaldWater or Tiles.BrookWater)) return;
        for (int ty = TileY; ty < TileY + TilesHigh; ty++)
            for (int tx = TileX; tx < TileX + TilesWide; tx++)
            {
                if (!world.IsWall(tx, ty) || !(Open(tx, ty + 1) || (Kind == Tiles.BrookWater && Open(tx, ty - 1)))) continue;
                for (int y = (ty - TileY) * TS; y < (ty - TileY + 1) * TS; y++)
                    for (int i = y * Wide + (tx - TileX) * TS; i < y * Wide + (tx - TileX + 1) * TS; i++)
                    {
                        water[i] = wet;
                        if (!wet) far[i] = 0;
                    }
            }
        bool Open(int tx, int ty) => !world.IsWall(tx, ty) && world.GetTile(TileLayer.Ground, tx, ty) == Kind;
    }

    void Chamfer(float[] far)
    {
        const float across = 1, corner = 1.4f;
        for (int y = 1; y < High - 1; y++)
            for (int x = 1; x < Wide - 1; x++)
            {
                int i = y * Wide + x;
                if (far[i] > 0) far[i] = MathF.Min(far[i], MathF.Min(MathF.Min(far[i - 1], far[i - Wide]) + across, MathF.Min(far[i - Wide - 1], far[i - Wide + 1]) + corner));
            }
        for (int y = High - 2; y > 0; y--)
            for (int x = Wide - 2; x > 0; x--)
            {
                int i = y * Wide + x;
                if (far[i] > 0) far[i] = MathF.Min(far[i], MathF.Min(MathF.Min(far[i + 1], far[i + Wide]) + across, MathF.Min(far[i + Wide - 1], far[i + Wide + 1]) + corner));
            }
    }

    // A row of a clear water's bottom, and the water over it: its sand, weed that leans in patches, shells and stones; seen less the deeper it lies, in bands whose edges wander.
    void LayBottom(int row)
    {
        Rgba[] tints = look.Tints!;
        if (look.DuskTints != null) evening ??= new Vector4[Wide * High];
        GroundLook sand = TerrainLooks.Ground(look.Bottom);
        for (int y = row * TS; y < (row + 1) * TS; y++)
            for (int x = 0; x < Wide; x++)
            {
                int i = y * Wide + x;
                if (!water[i] && !Thin(i)) continue;
                int wx = Left + x, wy = Top + y;
                uint p = sand.Tile is { } tile ? tile.At(wx, wy) : sand.Plain!.At(wx, wy);
                var bed = new Vector3((p & 255) * 0.95f, ((p >> 8) & 255) * 0.99f, (p >> 16) & 255);
                if (look.Weed.Length > 0 && far[i] > 9 && Field(wx, wy * 1.4, 15, 14) > 0.71)
                {
                    int stalk = wx / 2 + (int)Math.Round(2 * Math.Sin(wy / 3.0)), blade = Math.DivRem(wy, 5, out int up);
                    if (Hash.Below(stalk, blade, 0x3EED, 100) > 35) bed = Of(look.Weed[Math.Clamp((int)Math.Round(1.6 + 3 * (Hash.Hash2(stalk, blade, 0x3EEE) - 0.5) + (up is >= 0 and < 2 ? 1.2 : 0)), 0, look.Weed.Length - 1)]);
                }
                floor[i] = new Vector4(bed, 0);
            }
        // What lies on it: near and pale, it keeps more of its own colour.
        for (int t = 0; t < TilesWide && look.Things.Length > 0; t++)
        {
            int tx = TileX + t, ty = TileY + row;
            if (Hash.Below(tx, ty, 0x7B17, look.ThingsOneIn) != 0) continue;
            TileDetail thing = look.Things[Hash.Below(tx, ty, 0x7B18, look.Things.Length)];
            int ox = t * TS + 1 + Hash.Below(tx, ty, 0x7B19, TS - 1 - thing.Width), oy = row * TS + 1 + Hash.Below(tx, ty, 0x7B1A, TS - 1 - thing.Height);
            if (far[oy * Wide + ox] < 5 || far[(oy + thing.Height) * Wide + ox + thing.Width] < 5) continue;
            for (int j = 0; j < thing.Height; j++)
                for (int k = 0; k < thing.Width; k++)
                    if (thing.Rows[j][k] != '.') floor[(oy + j) * Wide + ox + k] = new Vector4(Of(thing.Colours[thing.Rows[j][k]]), 1);
        }
        for (int y = row * TS; y < (row + 1) * TS; y++)
            for (int x = 0; x < Wide; x++)
            {
                int i = y * Wide + x;
                if (!water[i] && !Thin(i)) continue;
                double wander = 5 * (Field(Left + x, Top + y, 22, 31) - 0.5);
                // (Its depths may be drawn out of place, as what is thick is when it is stirred: tongues of one tone reach into the next, and never as far as the shore.)
                float deep = far[i];
                if (look.Wanders > 0 && deep > 2)
                {
                    double much = look.Wanders * Math.Min(1, deep / 16), wx = Left + x + 0.3 * (Top + y), wy = Top + y - 0.3 * (Left + x);
                    int fromX = x + (int)Math.Round(much * 1.5 * (Field(wx, wy, 46, 33) + 0.45 * Field(wx, wy, 21, 35) - 0.725)), fromY = y + (int)Math.Round(much * (Field(wx, wy, 41, 34) + 0.45 * Field(wx, wy, 19, 36) - 0.725));
                    if ((uint)fromX < (uint)Wide && (uint)fromY < (uint)High) deep = MathF.Max(3, far[fromY * Wide + fromX]);
                }
                float depth = MathF.Pow(Math.Clamp((float)(deep - 1 + wander) / look.Deepest, 0, 1), look.Deepens);
                Vector3 tone = Of(tints[Math.Clamp((int)MathF.Round(depth * (tints.Length - 1)), 0, tints.Length - 1)]);
                float see = MathF.Floor(Math.Clamp(1.02f - depth * (1 - look.Show) * 1.35f, look.Show * 0.5f, 0.9f) * 12) / 12 * (look.Seen / 0.9f);
                if (floor[i].W > 0) see = MathF.Max(see, 0.62f);
                var bed = new Vector3(floor[i].X, floor[i].Y, floor[i].Z);
                Vector3 seen = bed * see * (new Vector3(0.35f) + tone * (0.65f * 1.35f / 255)) + tone * (1 - see);
                if (TerrainPainter.LandingShades(world, Left + x, Top + y)) seen *= new Vector3(0.52f, 0.56f, 0.66f);
                floor[i] = new Vector4(seen, 0);
                if (evening == null) continue;
                Vector3 late = Of(look.DuskTints![Math.Clamp((int)MathF.Round(depth * (look.DuskTints.Length - 1)), 0, look.DuskTints.Length - 1)]);
                evening[i] = new Vector4(bed * see * (new Vector3(0.35f) + late * (0.65f * 1.35f / 255)) + late * (1 - see), 0);
            }
    }

    bool[]? laps;

    // Its bottom and the water over it as an evening has them, for a water that has one.
    Vector4[]? evening;

    // Where a landing stands in it there is no water, though it is as deep there as round it: its shore is the land's.
    void Stand()
    {
        for (int i = 0; i < water.Length; i++) water[i] = water[i] && TerrainPainter.LandingAt(world, Left + i % Wide, Top + i / Wide) == 0;
        // Where it runs, it breaks against what stands in it: along a pixel or two round every stone, and longest after it.
        if (look.Flows <= 0) return;
        laps = new bool[Wide * High];
        for (int i = 3 * Wide + 3; i < water.Length - Wide - 3; i++)
            if (water[i]) laps[i] = InIt(i - 1) || InIt(i + 1) || InIt(i - Wide) || InIt(i - 2 * Wide) || InIt(i + Wide) || InIt(i - 2) || InIt(i + 2);
        bool InIt(int k) => !water[k] && TerrainPainter.LandingAt(world, Left + k % Wide, Top + k / Wide) != 0;
    }

    // The land a sea runs up over.
    bool Thin(int i) => look.Surf && coast[i] > -Highest;

    static Vector3 Of(Rgba c) => new(c.R, c.G, c.B);

    // Soft chance over the ground, from 0 to 1, a cell of so many pixels.
    static double Field(double x, double y, double cell, int salt)
    {
        (x, y) = (x / cell, y / cell);
        int ix = (int)Math.Floor(x), iy = (int)Math.Floor(y);
        double u = x - ix, v = y - iy;
        (u, v) = (u * u * (3 - 2 * u), v * v * (3 - 2 * v));
        double a = Hash.Hash2(ix, iy, 0x5B00 + salt), b = Hash.Hash2(ix + 1, iy, 0x5B00 + salt), c = Hash.Hash2(ix, iy + 1, 0x5B00 + salt), e = Hash.Hash2(ix + 1, iy + 1, 0x5B00 + salt);
        return (a + (b - a) * u) * (1 - v) + (c + (e - c) * u) * v;
    }

    /// <summary>How far under a thing's tile its foot is drawn, near enough: what stands is mirrored from there.</summary>
    const int Foot = 4;

    /// <summary>Looks what stands by it, and if that has changed lays it in the water again, upside down: each thing as far below its foot as it stands above it, the nearest to whoever looks over the others.</summary>
    public void Look()
    {
        int sum = 17;
        for (int ty = TileY - 5; ty < TileY + TilesHigh; ty++)
            for (int tx = TileX - 3; tx < TileX + TilesWide + 3; tx++) sum = unchecked(sum * 31 + world.GetTile(TileLayer.Object, tx, ty));
        if (sum == mirrored) return;
        // What stands in it has changed: a boulder broken, a stone set down.
        if (looked) StandIn();
        (mirrored, looked) = (sum, true);
        Array.Clear(mirror);
        Array.Clear(burns);
        // A landing itself: its near edge, and its posts, that go down.
        for (int x = 0; x < Wide; x++)
            for (int y = 1; y < High; y++)
            {
                if (TerrainPainter.LandingAt(world, Left + x, Top + y - 1) is var above && (above == 0 || !water[y * Wide + x])) continue;
                bool post = (Left + x & 31) is 4 or 5 or 6 or 26 or 27 or 28;
                for (int k = 0; k < (post ? 15 : 7) && y + k < High && water[(y + k) * Wide + x]; k++) mirror[(y + k) * Wide + x] = post ? 0xFF36527Cu : 0xFF2C3A5Au;
            }
        for (int ty = TileY - 5; ty < TileY + TilesHigh; ty++)
            for (int tx = TileX - 3; tx < TileX + TilesWide + 3; tx++)
            {
                ushort kind = world.GetTile(TileLayer.Object, tx, ty);
                if (kind == Tiles.None || Tiles.Of(kind).Flat || Tiles.Of(kind).Unseen) continue;
                int shape = ObjectArt.ShapeAt(world, kind, tx, ty);
                if (shape != 0 && !Tiles.IsGroveObject(kind)) continue;
                Picture picture = art.Object(kind, shape != 0 ? shape : ObjectArt.PictureAt(kind, tx, ty, 0));
                int x = tx * TS + TS / 2 - picture.OriginX, foot = (ty + 1) * TS - Foot + Raised((tx + 0.5) * TS, (ty + 0.5) * TS), top = (ty + 1) * TS - picture.OriginY;
                Turn(picture.Colour, x, foot, top, false);
                if (picture.Glow is { } glow) Turn(glow, x, foot, top, true);
            }
    }

    // How much lower in the water what stands at a place is seen: on a landing, as high as that is over it.
    int Raised(double x, double y) => Tiles.IsLanding(world.GetTile(TileLayer.Ground, (int)Math.Floor(x / TS), (int)Math.Floor(y / TS))) ? TerrainPainter.LandingThick : 0;

    // A picture whose top left is at a place in the world, laid in the mirror under the line of its foot.
    void Turn(PixelCanvas picture, int left, int foot, int top, bool glows)
    {
        ReadOnlySpan<uint> pixels = picture.Pixels;
        for (int y = 0; y < picture.Height; y++)
        {
            int to = 2 * foot - (top + y) - Top;
            if ((uint)to >= (uint)High) continue;
            for (int x = 0; x < picture.Width; x++)
            {
                uint p = pixels[y * picture.Width + x];
                int at = left + x - Left;
                if (p >> 24 < 200 || (uint)at >= (uint)Wide || !water[to * Wide + at]) continue;
                (mirror[to * Wide + at], burns[to * Wide + at]) = (p, glows);
            }
        }
    }
}
