// The shore's crabs (decision 0168; the owner of them, 27 December 2026: "Just life", and of how they go: "crabs shouldn't dig themselves in"): they are about on the sand near the water, run along it sideways a tile or two, stand, hold up their claws at nothing in particular and run back. Whoever comes near sends them off along the beach, very
// fast, until they are well away; one that has rock or the sea before it turns and runs the other way, and one with no way at all holds up its claws. Somebody who stands still for a while they forget about. They come and go where nobody sees it: none appears in the view, and none is gone while it is in it.
// They are the client's, as the birds are (decision 0101): moved by the frame's time with a generator of their own, saved nowhere and deciding nothing.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Rendering;
using Game.Worlds;

namespace Game.Life;

public sealed class Crabs(ArtLibrary art, uint seed)
{
    const double TS = World.TS;

    /// <summary>The most about at once; how far off they live, across and down; how near they let somebody, and somebody who stands still; and how far off they are before they stop running from them: all in tiles.</summary>
    public const int Most = 9;
    public const double About = 32, AboutDown = 24, Shy = 3.1, ShyOfStill = 1.7, Safe = 5.5;

    /// <summary>How fast they run, of themselves and in fright, in pixels a second; and how much room one looks for before it runs somewhere.</summary>
    const double Fast = 46, Faster = 108, Room = 22;

    readonly Mulberry32 random = new(seed ^ 0xC2AB);
    readonly List<Crab> crabs = [];
    double now = double.NaN, nextTry, playerX, playerY, stillFor;
    int ids;

    /// <summary>The crabs about now.</summary>
    public IReadOnlyList<Crab> All => crabs;

    /// <summary>Sand thrown up in the last frame, by whoever bolts: where.</summary>
    public List<(double X, double Y)> Thrown { get; } = [];

    double Uniform(double least, double most) => least + (most - least) * random.Next();

    /// <summary>A frame: the time by the game's clock, where the player's feet are, and how far one sees from them across and down, all in art pixels.</summary>
    public void Frame(World world, double clock, double px, double py, double seenX, double seenY)
    {
        double dt = double.IsNaN(now) ? 0 : Math.Clamp(clock - now, 0, 0.1);
        // The world has just opened, or they are somewhere else at once: the crabs that live here have been here all along.
        bool arrives = double.IsNaN(now) || Math.Abs(px - playerX) + Math.Abs(py - playerY) > 16 * TS;
        now = clock;
        Thrown.Clear();
        stillFor = Math.Abs(px - playerX) + Math.Abs(py - playerY) < 0.2 ? stillFor + dt : 0;
        (playerX, playerY) = (px, py);
        if (arrives)
        {
            crabs.Clear();
            for (int k = 0; k < 160 && crabs.Count < Most; k++) Come(world, 6 * TS, 6 * TS);
            return;
        }
        if (dt <= 0) return;
        if (now >= nextTry || now < nextTry - 5)
        {
            nextTry = now + Uniform(0.2, 0.6);
            for (int k = 0; k < 4 && crabs.Count < Most; k++) Come(world, seenX + 2 * TS, seenY + 2 * TS);
        }
        for (int k = crabs.Count - 1; k >= 0; k--)
        {
            Crab c = crabs[k];
            Step(world, c, dt);
            if (Math.Abs(c.X - px) > Math.Max(seenX + 3 * TS, (About + 3) * TS) || Math.Abs(c.Y - py) > Math.Max(seenY + 3 * TS, (AboutDown + 3) * TS)) crabs.RemoveAt(k);
        }
    }

    // Bare sand of the shore, with room for a crab on it.
    static bool Sand(World world, int tx, int ty) => world.GetTile(TileLayer.Ground, tx, ty) == Tiles.ShoreSand && !world.IsWall(tx, ty) && world.GetTile(TileLayer.Floor, tx, ty) == Tiles.None
        && world.GetTile(TileLayer.Object, tx, ty) is var on && (on == Tiles.None || !Tiles.Of(on).Blocks);

    static bool Sand(World world, double x, double y) => Sand(world, Num.FloorToInt(x / TS), Num.FloorToInt(y / TS));

    // One is about somewhere near the water, farther off than so much across or down, if the place it thinks of is such a place.
    void Come(World world, double pastX, double pastY)
    {
        double x = playerX + Uniform(-About, About) * TS, y = playerY + Uniform(-AboutDown, AboutDown) * TS;
        if (Math.Abs(x - playerX) < pastX && Math.Abs(y - playerY) < pastY) return;
        int tx = Num.FloorToInt(x / TS), ty = Num.FloorToInt(y / TS);
        if (world.ChunkAt(tx, ty) == null || !Sand(world, tx, ty) || !Sand(world, tx - 1, ty) || !Sand(world, tx + 1, ty)) return;
        bool wet = false;
        for (int oy = -4; oy <= 4 && !wet; oy++)
            for (int ox = -4; ox <= 4 && !wet; ox++) wet = world.GetTile(TileLayer.Ground, tx + ox, ty + oy) == Tiles.SeaShallows;
        if (!wet) return;
        crabs.Add(new Crab { Id = ++ids, X = (tx + 0.5) * TS, Y = (ty + 0.8) * TS, Until = Uniform(0.4, 2), Way = random.Next() < 0.5 ? 1 : -1 });
    }

    void Step(World world, Crab c, double dt)
    {
        c.For += dt;
        double dx = c.X - playerX, dy = c.Y - playerY, near = Math.Sqrt(dx * dx + dy * dy) / TS;
        bool scared = near < (stillFor > 3 ? ShyOfStill : Shy);
        switch (c.State)
        {
            case CrabState.Stands:
                if (scared) Bolt(world, c, dx, dy);
                else if (c.For >= c.Until)
                {
                    if (!c.Waves && random.Next() < 0.3)
                    {
                        c.Waves = true;
                        (c.For, c.Until) = (0, Uniform(0.8, 1.6));
                        break;
                    }
                    c.Way = random.Next() < 0.35 ? c.Way : -c.Way;
                    c.Slants = Uniform(-0.22, 0.22);
                    Set(c, CrabState.Runs, Uniform(0.35, 1.3));
                }
                break;
            case CrabState.Runs or CrabState.Flees:
            {
                bool flees = c.State == CrabState.Flees;
                double fast = flees ? Faster : Fast, nx = c.X + c.Way * fast * dt, ny = c.Y + c.Slants * fast * dt;
                bool on = Sand(world, nx, ny) && Sand(world, nx + c.Way * 9, ny);
                if (!flees && scared || flees && !on)
                {
                    Bolt(world, c, dx, dy);
                    break;
                }
                if (!on)
                {
                    Set(c, CrabState.Stands, Uniform(0.5, 1.6));
                    break;
                }
                c.Ran += fast * dt;
                (c.X, c.Y) = (nx, ny);
                if (c.For < c.Until) break;
                if (flees && near < Safe) Bolt(world, c, dx, dy);
                else Set(c, CrabState.Stands, Uniform(0.5, 2.4));
                break;
            }
        }
    }

    // Up or down the beach as they run: the way they would go, then the others.
    static readonly double[] leans = [0, 0.45, -0.45, 0.9, -0.9];

    // Off along the beach, away from whoever it is, by the first way there is room; past them if there is none on this side; and if there is none at all, it stands its ground.
    void Bolt(World world, Crab c, double dx, double dy)
    {
        int away = dx >= 0 ? 1 : -1;
        double lean = Math.Clamp(dy / Math.Max(1, Math.Abs(dx)), -0.4, 0.4);
        if (c.State == CrabState.Stands) Thrown.Add((c.X, c.Y));
        for (int side = 0; side < 2; side++)
        {
            int way = side == 0 ? away : -away;
            foreach (double more in leans)
            {
                double slants = Math.Clamp(lean + more, -1, 1);
                if (!Sand(world, c.X + way * Room * 0.5, c.Y + slants * Room * 0.5) || !Sand(world, c.X + way * Room, c.Y + slants * Room)) continue;
                (c.Way, c.Slants) = (way, slants);
                Set(c, CrabState.Flees, Uniform(0.5, 0.9));
                return;
            }
        }
        if (c.State != CrabState.Stands || !c.Waves) Set(c, CrabState.Stands, 0.6);
        c.Waves = true;
    }

    static void Set(Crab c, CrabState state, double until) => (c.State, c.For, c.Until, c.Waves) = (state, 0, until, false);

    /// <summary>The frame's crabs as the renderer draws them, among what stands.</summary>
    public void AddTo(List<Mover> movers)
    {
        foreach (Crab c in crabs)
        {
            int doing = c.State != CrabState.Stands ? (int)(c.Ran / 5) % 2 == 0 ? CrabArt.Stands : CrabArt.Steps : c.Waves && (int)(c.For * 4) % 2 == 0 ? CrabArt.Threatens : CrabArt.Stands;
            Picture picture = art.Crabs.Of(doing);
            movers.Add(new Mover { Picture = picture.Colour, OriginX = picture.OriginX, OriginY = picture.OriginY, X = c.X, Y = c.Y, Order = 2, Id = 1_200_000 + c.Id, Cast = picture.Cast, CastX = -picture.OriginX, CastY = -picture.OriginY });
        }
    }
}
