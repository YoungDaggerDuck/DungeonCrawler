// The waking stone's hunger (Waking.cs is the hub; decision 0122). It drinks every light, the torches' and the day's; and then, again and again, two signs of the lock flash and the blocks of the floor
// between them shoot up, one after another, through where the player stands, and sink again. In its dark any fire is what it wants most: it hops to one that is set down, bends over it and drinks it, and its
// mask is in reach for as long.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Waking
{
    /// <summary>Seconds the two signs flash, between one block going up and the next, and that the blocks stand.</summary>
    public const double Flashes = 0.95, RisesEvery = 0.04, StandsFor = 0.9;

    /// <summary>Seconds a line of blocks takes to go down again, when its tiles are floor once more.</summary>
    public const double SinksFor = 0.25;

    /// <summary>When the blocks of a wave of so many tiles go down again, in seconds from its first flash.</summary>
    public static double StandsUntil(int tiles) => Flashes + tiles * RisesEvery + StandsFor;

    /// <summary>Seconds from one line of blocks to the next: at first, and at the least, as it grows impatient.</summary>
    public const double WaveEvery = 2.5, WaveSoonest = 1.5;

    /// <summary>What a block does to whoever stands where it comes up.</summary>
    public const double BlockHarm = 20, BlockPush = 170;

    /// <summary>Seconds it takes to drink a fire, and how far from home it goes for one, in tiles.</summary>
    public const double FeedsFor = 3.2, Smells = 11;

    /// <summary>How many lines of blocks it sends between one fire and the next, at the least.</summary>
    public const int WavesBetween = 2;

    /// <summary>How far a line of blocks may run on past the second of its signs, in tiles, to find somebody outside the lock.</summary>
    public const int RunsOn = 7;

    /// <summary>How far round it torches go out as it drinks the light, in tiles.</summary>
    public const int Drains = 24;

    readonly Dictionary<(int, int), (int X, int Y)[]> lines = [];

    /// <summary>
    /// The tiles between two signs of the lock, both ends with it, from the stone's own tile: the line of blocks a wave raises. A second sign counted on from the length of the round is that sign with
    /// the line running on past it (RunsOn).
    /// </summary>
    public (int X, int Y)[] LineOf(int from, int to)
    {
        if (lines.TryGetValue((from, to), out (int X, int Y)[]? line)) return line;
        (int x0, int y0) = Ring[from];
        (int x1, int y1) = Ring[to % Ring.Length];
        int long_ = Math.Max(Math.Abs(x1 - x0), Math.Abs(y1 - y0)), more = to >= Ring.Length ? RunsOn : 0;
        line = [.. Enumerable.Range(0, long_ + 1 + more).Select(i => (x0 + Rounded((x1 - x0) * i, long_), y0 + Rounded((y1 - y0) * i, long_)))];
        return lines[(from, to)] = line;

        // A share to the nearest whole, the same way for both signs.
        static int Rounded(int n, int by) => n >= 0 ? (2 * n + by) / (2 * by) : -((-2 * n + by) / (2 * by));
    }

    void Drink(WakingState st)
    {
        const double lasts = 2.4;
        if (st.For <= GameSession.Tick * 1.5)
        {
            Tell(StoneMoment.Drinks, st.X, st.Y);
            st.Swells.Clear();
        }
        st.Dark = Math.Min(1, st.For / (lasts * 0.85));
        if (st.For < lasts) return;
        Torches(st, Tiles.Torch, Tiles.SpentTorch);
        (st.Turn, st.Dark) = (0, 1);
        Do(st, StoneAct.Hungers, 0.8);
    }

    // Every torch round it goes out, or burns again.
    void Torches(WakingState st, ushort from, ushort to)
    {
        for (int y = st.HomeY - Drains; y <= st.HomeY + Drains; y++)
            for (int x = st.HomeX - Drains; x <= st.HomeX + Drains; x++)
                if (s.World.GetTile(TileLayer.Object, x, y) == from) s.World.SetTile(TileLayer.Object, x, y, to);
    }

    void Relight(WakingState st) => Torches(st, Tiles.SpentTorch, Tiles.Torch);

    void Hunger(WakingState st)
    {
        // A fire: it lets everything else be, and goes as soon as no block stands in its way.
        if (st.Turn >= WavesBetween && Smelt(st) is { } fire)
        {
            if (st.Waves.Count > 0) return;
            GoTo(st, (fire.X + 0.5) * World.TS + (fire.X > st.HomeX ? -6 : 6), fire.Y * World.TS - 4, StoneAct.Feeds);
            return;
        }
        if (st.Rest > 0) return;
        // The second time it is hungrier: two lines at once, crossing where they stand.
        Wave? before = null;
        for (int n = Harder(st) ? 2 : 1; n > 0; n--)
        {
            Wave wave = Through(st);
            for (int k = 0; k < 4 && before is { } b && Along(b, wave); k++) wave = Through(st);
            before = wave;
            st.Waves.Add(wave);
            s.Sounds.At(Cues.SignLights, (st.HomeX + Ring[wave.From].X + 0.5) * World.TS, (st.HomeY + Ring[wave.From].Y + 0.5) * World.TS);
            s.Sounds.At(Cues.SignLights, (st.HomeX + Ring[wave.To % Ring.Length].X + 0.5) * World.TS, (st.HomeY + Ring[wave.To % Ring.Length].Y + 0.5) * World.TS);
        }
        st.Turn++;
        st.Rest = (Math.Max(WaveSoonest, WaveEvery - 0.12 * st.Turn) + (Harder(st) ? 0.5 : 0)) / Pace(st);
    }

    // Whether two lines run nearly the same way, so that together they would be one broad one.
    bool Along(Wave a, Wave b)
    {
        (int X, int Y)[] p = LineOf(a.From, a.To), q = LineOf(b.From, b.To);
        double ax = p[^1].X - p[0].X, ay = p[^1].Y - p[0].Y, bx = q[^1].X - q[0].X, by = q[^1].Y - q[0].Y;
        return Math.Abs(ax * by - ay * bx) < 0.5 * Math.Sqrt((ax * ax + ay * ay) * (bx * bx + by * by));
    }

    // The nearest fire it can come at: one that burns on the temple's floor, near enough to home, with room to stand north of it.
    (int X, int Y)? Smelt(WakingState st)
    {
        (int X, int Y)? best = null;
        double nearest = double.MaxValue;
        int cx = Num.FloorDiv(st.HomeX, Chunk.Size), cy = Num.FloorDiv(st.HomeY, Chunk.Size);
        for (int j = -1; j <= 1; j++)
            for (int i = -1; i <= 1; i++)
            {
                if (s.World.GetChunk(cx + i, cy + j) is not { } chunk) continue;
                foreach (int at in s.Census.LightsIn(cx + i, cy + j))
                {
                    if (chunk.Tiles(TileLayer.Object)[at] != Tiles.Torch || !Tiles.IsTempleFloor(chunk.Tiles(TileLayer.Ground)[at])) continue;
                    int x = chunk.TileX + at % Chunk.Size, y = chunk.TileY + at / Chunk.Size;
                    double far = Distance(x, y, st.HomeX, st.HomeY), way = Distance((x + 0.5) * World.TS, y * World.TS, st.X, st.Y);
                    if (far > Smells || way >= nearest || s.World.IsWall(x - 1, y - 1) || s.World.IsWall(x, y - 1) || s.World.IsWall(x + 1, y - 1)) continue;
                    (best, nearest) = ((x, y), way);
                }
            }
        return best;
    }

    // Two signs with the player's tile on the line between them, or as near it as any: one pair of all there are, by chance.
    Wave Through(WakingState st)
    {
        int px = Num.FloorToInt(s.Player.Body.X / World.TS) - st.HomeX, py = Num.FloorToInt(s.Player.Body.Y / World.TS) - st.HomeY;
        int most = 0, seen = 0;
        (int From, int To) chosen = default;
        // Out of the lock, a line runs on to where they are.
        bool outside = px * px + py * py > 21;
        for (int a = 0; a < Ring.Length; a++)
            for (int k = 5; k <= 19; k++)
            {
                int b = (a + k) % Ring.Length + (outside ? Ring.Length : 0);
                if (!outside && b < a) continue;
                (int X, int Y)[] line = LineOf(a, b);
                // Never through where the stone itself sits.
                if (Array.Exists(line, static t => t.X is >= -1 and <= 1 && t.Y is >= -1 and <= 0)) continue;
                int near = Array.IndexOf(line, (px, py)) >= 0 ? 2 : Array.Exists(line, t => Math.Abs(t.X - px) + Math.Abs(t.Y - py) <= 1) ? 1 : 0;
                if (near == 0 || line.Length < 6 || near < most) continue;
                if (near > most) (most, seen) = (near, 0);
                // Each as likely as the next, without a list of them.
                if (s.Random.Below(++seen) == 0) chosen = (a, b);
            }
        if (most == 0)
        {
            // Nowhere a line comes near: one along either side of the lock.
            chosen = s.Random.Below(2) == 0 ? (4, 18) : (6, 22);
        }
        return outside || s.Random.Below(2) == 0 ? new Wave(chosen.From, chosen.To, 0, 0, 0) : new Wave(chosen.To, chosen.From, 0, 0, 0);
    }

    void Waves(WakingState st, double dt)
    {
        for (int i = st.Waves.Count - 1; i >= 0; i--)
        {
            Wave wave = st.Waves[i];
            double now = wave.For + dt;
            (int X, int Y)[] line = LineOf(wave.From, wave.To);
            int risen = wave.Risen, up = wave.Up;
            for (; risen < line.Length && now >= Flashes + risen * RisesEvery; risen++)
                if (Raise(st, line[risen], wave.From + risen)) up |= 1 << risen;
            double until = StandsUntil(line.Length);
            wave = wave with { For = now, Risen = risen, Up = up };
            if (now >= until && wave.For - dt < until)
            {
                Lower(st, wave);
                Tell(StoneMoment.Sinks, (st.HomeX + line[line.Length / 2].X + 0.5) * World.TS, (st.HomeY + line[line.Length / 2].Y + 0.5) * World.TS);
            }
            if (now >= until + SinksFor) st.Waves.RemoveAt(i);
            else st.Waves[i] = wave;
        }
    }

    // A block of the floor shoots up at a tile, if nothing stands there; whoever is on it is struck and thrown to where there is room. It gives back whether one did.
    bool Raise(WakingState st, (int X, int Y) at, int sign)
    {
        (int x, int y) = (st.HomeX + at.X, st.HomeY + at.Y);
        if (!Tiles.IsTempleFloor(s.World.GetTile(TileLayer.Ground, x, y)) || Body.Blocked(s.World, x, y) || s.World.GetTile(TileLayer.Object, x, y) != Tiles.None) return false;
        bool stood = s.Player.Alive && s.Player.Body.Covers(x, y);
        s.World.SetTile(TileLayer.Object, x, y, Tiles.FloorBlock, (byte)(sign & 3));
        Tell(StoneMoment.Rises, (x + 0.5) * World.TS, (y + 0.5) * World.TS, 0.7);
        if (!stood) return true;
        Crush((x + 0.5) * World.TS, (y + 0.5) * World.TS, World.TS, BlockHarm, BlockPush);
        KeepOut(x * World.TS, y * World.TS, (x + 1) * World.TS, (y + 1) * World.TS);
        if (!s.Player.Body.Overlaps(s.World, s.Player.Body.X, s.Player.Body.Y)) return true;
        // Shut in on every side: the nearest tile with room.
        if (Nearest.Tile(x, y, 6, (u, v) => !Body.Blocked(s.World, u, v)) is { } free) s.Player.StandAt((free.X + 0.5) * World.TS, (free.Y + 0.5) * World.TS);
        return true;
    }

    // The blocks a wave sent up are floor again.
    void Lower(WakingState st, Wave wave)
    {
        (int X, int Y)[] line = LineOf(wave.From, wave.To);
        for (int i = 0; i < line.Length; i++)
            if (wave.Rose(i) && s.World.GetTile(TileLayer.Object, st.HomeX + line[i].X, st.HomeY + line[i].Y) == Tiles.FloorBlock) s.World.SetTile(TileLayer.Object, st.HomeX + line[i].X, st.HomeY + line[i].Y, Tiles.None);
    }

    // Bent over the fire. When it has drunk it, the torch is spent and it goes home.
    void Feed(WakingState st)
    {
        (int X, int Y)? torch = Drinking(st);
        if (torch != null && st.For < FeedsFor / Pace(st)) return;
        if (torch is { } spent) s.World.SetTile(TileLayer.Object, spent.X, spent.Y, Tiles.SpentTorch);
        st.Turn = 0;
        GoTo(st, (st.HomeX + 0.5) * World.TS, (st.HomeY + 1) * World.TS, StoneAct.Hungers);
    }

    /// <summary>The torch it is bent over; nothing if there is none, or it has been taken away.</summary>
    public (int X, int Y)? Drinking(WakingState st)
    {
        int y = Num.FloorToInt((st.Y + 5) / World.TS);
        for (int side = -1; side <= 1; side += 2)
        {
            int x = Num.FloorToInt((st.X + side * 6) / World.TS);
            if (s.World.GetTile(TileLayer.Object, x, y) == Tiles.Torch) return (x, y);
        }
        return null;
    }
}
