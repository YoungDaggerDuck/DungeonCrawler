// The shore's crabs (decision 0168; the owner of them: "Just life"): they come up out of the sand near the water, run along it sideways a tile or two, stand, hold up their claws at nothing in particular and run back. Whoever comes near sends them off along the beach, very fast, and into the sand. Somebody who stands still for a while they forget about.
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

    /// <summary>The most about at once; how far from the player they come, at the least and at the most, and how near they let one, in tiles.</summary>
    public const int Most = 5;
    public const double Nearest = 5, Farthest = 15, Shy = 3.1, ShyOfStill = 1.7;

    /// <summary>How fast they run, of themselves and in fright, in pixels a second, and how long one takes to come up or dig in, in seconds.</summary>
    const double Fast = 46, Faster = 104, Digging = 0.34;

    readonly Mulberry32 random = new(seed ^ 0xC2AB);
    readonly List<Crab> crabs = [];
    double now = double.NaN, nextTry, playerX, playerY, stillFor;
    int ids;

    /// <summary>The crabs about now.</summary>
    public IReadOnlyList<Crab> All => crabs;

    /// <summary>Sand thrown up in the last frame, by whoever comes out of it or digs into it: where.</summary>
    public List<(double X, double Y)> Thrown { get; } = [];

    double Uniform(double least, double most) => least + (most - least) * random.Next();

    /// <summary>A frame: the time by the game's clock, and where the player's feet are, in art pixels.</summary>
    public void Frame(World world, double clock, double px, double py)
    {
        double dt = double.IsNaN(now) ? 0 : Math.Clamp(clock - now, 0, 0.1);
        now = clock;
        Thrown.Clear();
        stillFor = Math.Abs(px - playerX) + Math.Abs(py - playerY) < 0.2 ? stillFor + dt : 0;
        (playerX, playerY) = (px, py);
        if (dt <= 0) return;
        if (now >= nextTry || now < nextTry - 5)
        {
            nextTry = now + Uniform(0.7, 2.2);
            if (crabs.Count < Most) Come(world);
        }
        for (int k = crabs.Count - 1; k >= 0; k--)
        {
            Crab c = crabs[k];
            Step(world, c, dt);
            if (c.State == CrabState.Gone || Math.Abs(c.X - px) > 34 * TS || Math.Abs(c.Y - py) > 34 * TS) crabs.RemoveAt(k);
        }
    }

    // Bare sand of the shore, with room for a crab on it.
    static bool Sand(World world, int tx, int ty) => world.GetTile(TileLayer.Ground, tx, ty) == Tiles.ShoreSand && !world.IsWall(tx, ty) && world.GetTile(TileLayer.Floor, tx, ty) == Tiles.None
        && world.GetTile(TileLayer.Object, tx, ty) is var on && (on == Tiles.None || !Tiles.Of(on).Blocks);

    static bool Sand(World world, double x, double y) => Sand(world, Num.FloorToInt(x / TS), Num.FloorToInt(y / TS));

    // One comes up somewhere near the water, if the place it thinks of is such a place.
    void Come(World world)
    {
        double turn = Uniform(0, 2 * Math.PI), far = Uniform(Nearest, Farthest) * TS, x = playerX + far * Math.Cos(turn), y = playerY + far * Math.Sin(turn);
        int tx = Num.FloorToInt(x / TS), ty = Num.FloorToInt(y / TS);
        if (world.ChunkAt(tx, ty) == null || !Sand(world, tx, ty) || !Sand(world, tx - 1, ty) || !Sand(world, tx + 1, ty)) return;
        bool wet = false;
        for (int oy = -4; oy <= 4 && !wet; oy++)
            for (int ox = -4; ox <= 4 && !wet; ox++) wet = world.GetTile(TileLayer.Ground, tx + ox, ty + oy) == Tiles.SeaShallows;
        if (!wet) return;
        crabs.Add(new Crab { Id = ++ids, X = (tx + 0.5) * TS, Y = (ty + 0.8) * TS, State = CrabState.Comes, Until = Digging, Way = random.Next() < 0.5 ? 1 : -1 });
        Thrown.Add((x, y));
    }

    void Step(World world, Crab c, double dt)
    {
        c.For += dt;
        double dx = c.X - playerX, dy = c.Y - playerY, near = Math.Sqrt(dx * dx + dy * dy) / TS;
        bool scared = near < (stillFor > 3 ? ShyOfStill : Shy);
        switch (c.State)
        {
            case CrabState.Comes:
                if (c.For >= c.Until) Set(c, CrabState.Stands, Uniform(0.4, 1.4));
                break;
            case CrabState.Stands:
                if (scared)
                {
                    // Off along the beach, away from whoever it is; or straight down, if they are on top of it.
                    if (near < 1.1) Set(c, CrabState.Digs, Digging);
                    else
                    {
                        c.Way = dx >= 0 ? 1 : -1;
                        if (!Sand(world, c.X + c.Way * 20, c.Y)) c.Way = -c.Way;
                        c.Slants = Math.Clamp(dy / Math.Max(1, Math.Abs(dx)), -0.4, 0.4);
                        Set(c, CrabState.Flees, Uniform(0.7, 1.5));
                    }
                }
                else if (c.For >= c.Until)
                {
                    if (!c.Waves && random.Next() < 0.3)
                    {
                        c.Waves = true;
                        (c.For, c.Until) = (0, Uniform(0.8, 1.6));
                        break;
                    }
                    if (random.Next() < 0.06)
                    {
                        Set(c, CrabState.Digs, Digging);
                        break;
                    }
                    c.Way = random.Next() < 0.35 ? c.Way : -c.Way;
                    c.Slants = Uniform(-0.22, 0.22);
                    Set(c, CrabState.Runs, Uniform(0.35, 1.3));
                }
                break;
            case CrabState.Runs or CrabState.Flees:
            {
                double fast = c.State == CrabState.Flees ? Faster : Fast, nx = c.X + c.Way * fast * dt, ny = c.Y + c.Slants * fast * dt;
                if (c.State == CrabState.Runs && scared)
                {
                    Set(c, CrabState.Stands, 0);
                    break;
                }
                if (!Sand(world, nx + c.Way * 9, ny))
                {
                    if (c.State == CrabState.Flees) Set(c, CrabState.Digs, Digging);
                    else Set(c, CrabState.Stands, Uniform(0.5, 1.6));
                    break;
                }
                c.Ran += fast * dt;
                (c.X, c.Y) = (nx, ny);
                if (c.For >= c.Until) Set(c, c.State == CrabState.Flees ? CrabState.Digs : CrabState.Stands, c.State == CrabState.Flees ? Digging : Uniform(0.5, 2.4));
                break;
            }
            case CrabState.Digs:
                if (c.For < dt * 1.5 || random.Next() < dt * 14) Thrown.Add((c.X, c.Y));
                if (c.For >= c.Until) c.State = CrabState.Gone;
                break;
        }
    }

    static void Set(Crab c, CrabState state, double until) => (c.State, c.For, c.Until, c.Waves) = (state, 0, until, false);

    /// <summary>The frame's crabs as the renderer draws them, among what stands.</summary>
    public void AddTo(List<Mover> movers)
    {
        foreach (Crab c in crabs)
        {
            double up = c.State == CrabState.Comes ? c.For / Digging : c.State == CrabState.Digs ? 1 - c.For / Digging : 1;
            int rows = (int)Math.Round(CrabArt.High * Math.Clamp(up, 0, 1));
            if (rows < 2) continue;
            bool runs = c.State is CrabState.Runs or CrabState.Flees;
            int doing = runs ? (int)(c.Ran / 5) % 2 == 0 ? CrabArt.Stands : CrabArt.Steps : c.Waves && (int)(c.For * 4) % 2 == 0 ? CrabArt.Threatens : CrabArt.Stands;
            Picture picture = art.Crabs.Of(doing, rows);
            movers.Add(new Mover { Picture = picture.Colour, OriginX = picture.OriginX, OriginY = picture.OriginY, X = c.X, Y = c.Y, Order = 2, Id = 1_200_000 + c.Id, Cast = picture.Cast, CastX = -picture.OriginX, CastY = -picture.OriginY });
        }
    }
}
