// The shore's gulls (decision 0168): they sit on the rocks in the sea and on the strand's boulders, walk about on the wet sand and bend to what they have found, look behind them, call; and every while one goes up, holds out its wings and hangs over the water in great slow circles, its shadow under it, until it comes down somewhere else. Whoever walks up to one sends it off, out
// over the sea, and those near it with it. They are the client's, as the meadow's birds are (decision 0101): moved by the frame's time with a generator of their own, saved nowhere and deciding nothing.
//
// On the wing a gull is a point with a way and a pace: it can only turn so sharply, so its circles, its long line down to a rock and the last flare over it all come of themselves.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Rendering;
using Game.Worlds;

namespace Game.Life;

public sealed class Gulls(ArtLibrary art, uint seed)
{
    const double TS = World.TS;

    /// <summary>The most about at once, how far from the player their places are looked for and at how many tiles one is let go; and how often places are looked for, in seconds.</summary>
    public const int Most = 6, Reach = 21;
    const double LetGo = 33, LookEvery = 0.7;

    /// <summary>How near a gull lets somebody come, in tiles: the shyest and the boldest; and how far a fright goes from one to the next.</summary>
    public const double ShyMost = 4.2, ShyLeast = 2.4, Spreads = 4.5;

    readonly Mulberry32 random = new(seed ^ 0x6011);
    readonly List<Gull> gulls = [];
    readonly List<(double X, double Y, double H, (int X, int Y)? Rock)> places = [];
    double now = double.NaN, looked = double.NegativeInfinity, nextCome, playerX, playerY;
    double seaX, seaY;
    int ids, sea;
    bool filled;

    /// <summary>The gulls about now.</summary>
    public IReadOnlyList<Gull> All => gulls;

    /// <summary>What they have cried in the last frame: where, how loud and how high, as shares.</summary>
    public List<(double X, double Y, double Loudness, double Rate)> Cries { get; } = [];

    /// <summary>How many took fright since they began: for tests.</summary>
    public int Frights { get; private set; }

    /// <summary>How many places for one to come down there are near the player.</summary>
    public int Places => places.Count;

    double Uniform(double least, double most) => least + (most - least) * random.Next();

    /// <summary>A frame: the time by the game's clock, and where the player's feet are, in art pixels.</summary>
    public void Frame(World world, double clock, double px, double py)
    {
        double dt = double.IsNaN(now) ? 0 : Math.Clamp(clock - now, 0, 0.1);
        bool leapt = Math.Abs(px - playerX) + Math.Abs(py - playerY) > 20 * TS;
        now = clock;
        Cries.Clear();
        (playerX, playerY) = (px, py);
        if (leapt)
        {
            // Somewhere else all at once: those that were about are not, and some are there already.
            gulls.Clear();
            (filled, looked) = (false, double.NegativeInfinity);
        }
        if (now - looked >= LookEvery || now < looked)
        {
            looked = now;
            Look(world);
            if (!filled && places.Count > 0)
            {
                filled = true;
                for (int k = 0; k < Most - 2; k++) Settle();
                nextCome = now + Uniform(3, 9);
            }
        }
        if (dt <= 0) return;
        if (places.Count > 3 && sea > 40 && gulls.Count < Most && now >= nextCome)
        {
            nextCome = now + Uniform(5, 14);
            Come();
        }
        foreach (Gull g in gulls) Step(world, g, dt);
        gulls.RemoveAll(static g => g.State == GullState.Gone);
    }

    // ---- where they may be ----

    // Every top of a rock in the sea or on the strand, and bare sand near the water, a tile in some; and where the sea is, on the mean.
    void Look(World world)
    {
        places.Clear();
        (seaX, seaY, sea) = (0, 0, 0);
        int ptx = Num.FloorToInt(playerX / TS), pty = Num.FloorToInt(playerY / TS);
        for (int ty = pty - Reach; ty <= pty + Reach; ty++)
            for (int tx = ptx - Reach; tx <= ptx + Reach; tx++)
            {
                if (world.ChunkAt(tx, ty) == null) continue;
                ushort ground = world.GetTile(TileLayer.Ground, tx, ty);
                bool wet = ground is Tiles.SeaShallows or Tiles.RimeShallows or Tiles.SeaShelf;
                if (wet)
                {
                    seaX += tx;
                    seaY += ty;
                    sea++;
                }
                if (!wet && ground is not (Tiles.ShoreSand or Tiles.RimeSand)) continue;
                ushort on = world.GetTile(TileLayer.Object, tx, ty);
                if (on is Tiles.SeaRock or Tiles.SeaCragWest or Tiles.SeaCragEast or Tiles.StrandBoulder)
                {
                    if (Top(on, tx, ty) is var (x, h)) places.Add((x, (ty + 1) * TS - 2, h, (tx, ty)));
                    continue;
                }
                if (wet || on != Tiles.None || Hash.Below(tx, ty, 0x6012, 5) != 0 || world.IsWall(tx, ty) || world.GetTile(TileLayer.Floor, tx, ty) != Tiles.None) continue;
                bool near = false;
                for (int oy = -3; oy <= 3 && !near; oy++)
                    for (int ox = -3; ox <= 3 && !near; ox++) near = Tiles.IsShallows(world.GetTile(TileLayer.Ground, tx + ox, ty + oy));
                if (near) places.Add(((tx + 0.5) * TS, (ty + 0.7) * TS, 0, null));
            }
        if (sea > 0) (seaX, seaY) = ((seaX / sea + 0.5) * TS, (seaY / sea + 0.5) * TS);
    }

    // Where a gull's feet are on a rock: over the broadest part of its picture near its top. Nothing for one with no room on it.
    readonly Dictionary<(ushort, int), (double Across, double High)?> tops = [];
    (double X, double H)? Top(ushort kind, int tx, int ty)
    {
        int number = ObjectArt.PictureAt(kind, tx, ty, 0);
        if (!tops.TryGetValue((kind, number), out (double Across, double High)? top))
        {
            Picture rock = art.Object(kind, number);
            top = null;
            for (int y = 2; y < rock.OriginY - 5 && top == null; y++)
            {
                int first = -1, last = -1;
                for (int x = 0; x < rock.Width; x++)
                    if (rock.Colour.GetPixel(x, y).A != 0) (first, last) = (first < 0 ? x : first, x);
                if (last - first >= 5) top = ((first + last) / 2.0 - rock.OriginX + 0.5, rock.OriginY - y - 1);
            }
            tops[(kind, number)] = top;
        }
        return top is var (across, high) ? ((tx + 0.5) * TS + across, high - 2) : null;
    }

    (double X, double Y, double H, (int X, int Y)? Rock)? Free(double leastFar)
    {
        for (int n = 0; n < 14 && places.Count > 0; n++)
        {
            var p = places[random.Below(places.Count)];
            double dx = p.X - playerX, dy = p.Y - playerY;
            if (dx * dx + dy * dy < leastFar * leastFar * TS * TS) continue;
            bool taken = false;
            foreach (Gull g in gulls)
            {
                double ax = (g.State == GullState.Lands ? g.ToX : g.X) - p.X, ay = (g.State == GullState.Lands ? g.ToY : g.Y) - p.Y;
                taken |= ax * ax + ay * ay < 20 * 20;
            }
            if (!taken) return p;
        }
        return null;
    }

    // One that is there already.
    void Settle()
    {
        if (Free(6) is not { } p) return;
        gulls.Add(new Gull { Id = ++ids, X = p.X, Y = p.Y, H = p.H, Rock = p.Rock, State = GullState.Sits, For = 0, Until = Uniform(3, 22), West = random.Next() < 0.5, Bold = Uniform(ShyLeast, ShyMost), LookLeft = Uniform(0.5, 4) });
    }

    // One comes in from out over the sea, high up.
    void Come()
    {
        double turn = Math.Atan2(seaY - playerY, seaX - playerX) + Uniform(-0.9, 0.9), x = playerX + 30 * TS * Math.Cos(turn), y = playerY + 30 * TS * Math.Sin(turn);
        var g = new Gull { Id = ++ids, X = x, Y = y, H = Uniform(60, 90), State = GullState.Soars, Turn = turn + Math.PI, Fast = 62, Bold = Uniform(ShyLeast, ShyMost) };
        About(g, Uniform(5, 13));
        gulls.Add(g);
    }

    // ---- what one does ----

    void About(Gull g, double lasts)
    {
        // Over the water, or its edge, in sight of the player as a rule.
        (g.State, g.For, g.Until) = (GullState.Soars, 0, lasts);
        double k = Uniform(0.25, 0.75);
        (g.AboutX, g.AboutY) = (playerX + (seaX - playerX) * k + Uniform(-70, 70), playerY + (seaY - playerY) * k + Uniform(-40, 40));
        (g.Broad, g.Round, g.Aloft) = (Uniform(46, 92), random.Next() < 0.5 ? 1 : -1, Uniform(42, 88));
    }

    void GoesUp(Gull g, double turn, double lasts, bool cries)
    {
        (g.Turn, g.Fast, g.Beats, g.Rock) = (turn, 40, Uniform(0.9, 1.4), null);
        About(g, lasts);
        if (cries) Cries.Add((g.X, g.Y, Uniform(0.5, 0.8), Uniform(0.92, 1.1)));
    }

    /// <summary>Frightened, it is off, away from the player, and those near it with it a moment after.</summary>
    void Frighten(Gull g)
    {
        Frights++;
        double away = Math.Atan2(g.Y - playerY, g.X - playerX), out_ = Math.Atan2(seaY - g.Y, seaX - g.X), off = Math.IEEERemainder(out_ - away, 2 * Math.PI);
        GoesUp(g, away + Math.Clamp(off, -1.1, 1.1), Uniform(5, 11), cries: random.Next() < 0.75);
        foreach (Gull other in gulls)
            if (other != g && other.State is GullState.Sits or GullState.Walks && Math.Abs(other.X - g.X) + Math.Abs(other.Y - g.Y) < Spreads * TS) other.Until = Math.Min(other.Until, other.For + Uniform(0.08, 0.5));
    }

    void Step(World world, Gull g, double dt)
    {
        g.For += dt;
        double dx = g.X - playerX, dy = g.Y - playerY, far = Math.Sqrt(dx * dx + dy * dy) / TS;
        if (far > LetGo)
        {
            g.State = GullState.Gone;
            return;
        }
        switch (g.State)
        {
            case GullState.Sits:
            case GullState.Walks:
                if (far < g.Bold || (g.Rock is var (rx, ry) && !Tiles.Of(world.GetTile(TileLayer.Object, rx, ry)).Blocks)) Frighten(g);
                else if (g.For >= g.Until) GoesUp(g, Math.Atan2(seaY - g.Y, seaX - g.X) + Uniform(-0.9, 0.9), Uniform(6, 18), cries: random.Next() < 0.4);
                else OnFeet(world, g, dt);
                break;
            case GullState.Soars:
                if (g.For >= g.Until && Free(6.5) is { } to)
                {
                    (g.State, g.For) = (GullState.Lands, 0);
                    (g.ToX, g.ToY, g.ToH, g.ToRock) = (to.X, to.Y, to.H, to.Rock);
                }
                Soar(g, dt);
                break;
            case GullState.Lands: Land(g, dt); break;
        }
    }

    // Standing about: a look over the shoulder, a cry, a few steps along the sand, a peck at something.
    void OnFeet(World world, Gull g, double dt)
    {
        g.LookLeft -= dt;
        if (g.State == GullState.Walks)
        {
            double nx = g.X + (g.West ? -1 : 1) * 15 * dt;
            int tx = Num.FloorToInt((nx + (g.West ? -6 : 6)) / TS), ty = Num.FloorToInt(g.Y / TS);
            bool goes = world.GetTile(TileLayer.Ground, tx, ty) is Tiles.ShoreSand or Tiles.RimeSand && world.GetTile(TileLayer.Object, tx, ty) is Tiles.None or Tiles.ShorePebbles && !world.IsWall(tx, ty);
            if (!goes || g.LookLeft <= 0)
            {
                (g.State, g.Look, g.LookLeft) = (GullState.Sits, goes && random.Next() < 0.6 ? GullArt.Pecks : GullArt.Stands, Uniform(0.35, 0.8));
                return;
            }
            g.X = nx;
            g.Look = (int)(g.LookLeft * 6) % 2 == 0 ? GullArt.StepA : GullArt.StepB;
            return;
        }
        if (g.LookLeft > 0) return;
        double what = random.Next();
        if (g.Look != GullArt.Stands) (g.Look, g.LookLeft) = (GullArt.Stands, Uniform(0.8, 3.4));
        else if (g.Rock == null && what < 0.42)
        {
            if (random.Next() < 0.4) g.West = !g.West;
            (g.State, g.LookLeft) = (GullState.Walks, Uniform(0.7, 2.2));
        }
        else if (what < 0.68) (g.Look, g.LookLeft) = (GullArt.Looks, Uniform(0.6, 1.8));
        else if (what < 0.76)
        {
            (g.Look, g.LookLeft) = (GullArt.Calls, 0.7);
            Cries.Add((g.X, g.Y, Uniform(0.35, 0.6), Uniform(0.95, 1.15)));
        }
        else if (what < 0.86) (g.West, g.LookLeft) = (!g.West, Uniform(0.8, 3));
        else g.LookLeft = Uniform(1, 3.5);
    }

    // Round what it soars about: it turns toward the circle, no sharper than it can, beats while it climbs and now and then between, and else hangs on its wings.
    void Soar(Gull g, double dt)
    {
        double ox = g.X - g.AboutX, oy = (g.Y - g.AboutY) * 1.5, out_ = Math.Sqrt(ox * ox + oy * oy), a = Math.Atan2(oy, ox);
        // Along the circle, and in or out to it.
        double want = a + g.Round * (Math.PI / 2 + Math.Clamp((out_ - g.Broad) / g.Broad, -0.9, 0.9) * 1.1);
        Fly(g, want, 60, g.Aloft, dt, 1.5);
        if (g.Beats <= 0 && random.Next() < dt * 0.16) g.Beats = Uniform(0.5, 1.2);
        if (random.Next() < dt * 0.045) Cries.Add((g.X, g.Y, Uniform(0.3, 0.55), Uniform(0.9, 1.12)));
    }

    void Land(Gull g, double dt)
    {
        double dx = g.ToX - g.X, dy = g.ToY - g.Y, far = Math.Sqrt(dx * dx + dy * dy), fast = Math.Clamp(far * 0.9 + 12, 16, 62);
        // Down in a line that ends on the place, and slower and slower; the last of it with its wings beating against the air.
        double high = g.ToH + Math.Min(g.Aloft, far * 0.62);
        Fly(g, Math.Atan2(dy, dx), fast, high, dt, far < 60 ? 6 : 2.2);
        if (far < 46 && g.Beats <= 0) g.Beats = 0.3;
        if (far < 3.2 || g.For > 14)
        {
            if (g.For > 14)
            {
                About(g, Uniform(4, 9));
                return;
            }
            (g.X, g.Y, g.H, g.Rock) = (g.ToX, g.ToY, g.ToH, g.ToRock);
            (g.State, g.For, g.Until, g.Look, g.LookLeft, g.West) = (GullState.Sits, 0, Uniform(9, 34), GullArt.Stands, Uniform(0.6, 2), Math.Cos(g.Turn) < 0);
        }
    }

    static void Fly(Gull g, double want, double fast, double high, double dt, double sharp)
    {
        double off = Math.IEEERemainder(want - g.Turn, 2 * Math.PI);
        g.Turn += Math.Clamp(off, -sharp * dt, sharp * dt);
        g.Fast += Math.Clamp(fast - g.Fast, -60 * dt, 44 * dt);
        g.X += Math.Cos(g.Turn) * g.Fast * dt;
        g.Y += Math.Sin(g.Turn) * g.Fast * 0.82 * dt;
        double climbs = high - g.H;
        g.H = Math.Max(0, g.H + Math.Clamp(climbs, -46 * dt, 38 * dt));
        // It climbs by beating.
        if (climbs > 6) g.Beats = Math.Max(g.Beats, 0.15);
        g.Beats = Math.Max(0, g.Beats - dt);
        g.Beat = g.Beats > 0 ? (g.Beat + dt * 2.5) % 1 : 0;
    }

    /// <summary>The frame's gulls as the renderer draws them: one on a rock just over it, one on the sand among what stands, one on the wing over everything, its shadow under it.</summary>
    public void AddTo(List<Mover> movers)
    {
        foreach (Gull g in gulls)
        {
            if (g.State is GullState.Sits or GullState.Walks)
            {
                Picture on = art.Gulls.OnFeet(g.Look, g.West);
                bool sand = g.Rock == null;
                movers.Add(new Mover { Picture = on.Colour, OriginX = on.OriginX, OriginY = on.OriginY, X = g.X, Y = g.Y, H = g.H, Depth = sand ? 0 : g.Y + 3, Order = 3, Id = 1_300_000 + g.Id, Cast = sand ? on.Cast : null, CastX = -on.OriginX, CastY = -on.OriginY });
                continue;
            }
            int way = (int)Math.Round(g.Turn / (2 * Math.PI) * GullArt.Ways), beat = g.Beats > 0 ? (int)(g.Beat * GullArt.Beats) % GullArt.Beats : GullArt.Glides;
            Picture bird = art.Gulls.OnWing(way, beat);
            (PixelCanvas shade, int sx, int sy) = art.Gulls.Shadow(way, beat);
            (int cx, int cy) = BirdArt.CastAt(g.H);
            movers.Add(new Mover { Picture = bird.Colour, OriginX = bird.OriginX, OriginY = bird.OriginY, X = g.X, Y = g.Y, H = g.H, Depth = g.H > 14 ? double.MaxValue : g.Y + 4, Order = 5, Id = 1_300_000 + g.Id, Cast = shade, CastX = cx - sx, CastY = cy - sy });
        }
    }
}
