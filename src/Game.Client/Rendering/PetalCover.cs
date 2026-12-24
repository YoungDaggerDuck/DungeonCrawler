// The petals that lie on the grass of the Blushgrove (decision 0137; the owner, 23 December 2026: "scatter more and not as hbig lumps where they are now", and: "too many cherry blossom leaves fly up when walking around even where they are not"). How many lie on a tile is its ground's
// state, from the plan; where each lies, its shape and its tone are its place's. Of those somebody walks over one in three lifts, never more than six at once: it leaves the ground, drifts a step aside no higher than a knee, and lies where it came down.
//
// It is the client's alone and decides nothing: a tile not seen for a while lies again as it lay. WorldRenderer.Grove.cs draws what lies; Scene.Grove.Air.cs what is in the air.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Worlds;

namespace Game.Rendering;

public sealed class PetalCover(World world)
{
    const int TS = World.TS;

    /// <summary>The most that lie on one tile, and that are in the air at once.</summary>
    public const int Most = 44, MostAloft = 6;

    /// <summary>The five tones of a petal, from the deepest; and their shapes: each pixel of one, and how light it is.</summary>
    public static readonly Rgba[] Tones = [Rgba.Hex("#e684a6"), Rgba.Hex("#f3a0b9"), Rgba.Hex("#fab6c8"), Rgba.Hex("#ffcbd6"), Rgba.Hex("#ffe0e4")];
    static readonly (int X, int Y, double Light)[][] shapes = [[(0, 0, 1), (1, 0, 0.93)], [(0, 0, 1), (1, 0, 0.95), (1, 1, 0.87)], [(0, 0, 1), (1, 0, 0.95), (0, 1, 0.87)], [(0, 0, 1), (0, 1, 0.89)], [(0, 0, 1)]];

    internal struct Petal
    {
        public byte X, Y, Shape, Tone;

        // Asked whether it lifts, as somebody walked over it: once until they are gone.
        public bool Asked;
    }

    /// <summary>One petal in the air: from where to where, since when, for how long, how high, which way it turns, and its tone.</summary>
    public struct Flight
    {
        public double FromX, FromY, ToX, ToY, Since, Lasts, Up, Turn;
        public int Shape, Tone;
        public bool Flies;
    }

    /// <summary>What lies on a tile: its picture.</summary>
    public sealed class Patch
    {
        public PixelCanvas Picture { get; } = new(TS, TS);
        internal readonly Petal[] All = new Petal[Most];
        internal int Count, Seen;
        internal bool Stale;
    }

    readonly Dictionary<long, Patch> patches = [];
    readonly Stack<Patch> spare = new();
    readonly List<long> old = [];
    readonly Mulberry32 chance = new(0x9E7A15);
    int frame;

    /// <summary>What is in the air now, those of it that fly.</summary>
    public Flight[] Aloft { get; } = new Flight[MostAloft];

    static long Key(int x, int y) => ((long)x << 32) | (uint)y;

    /// <summary>Begins a frame: what has not been seen for a while is let go.</summary>
    public void Begin()
    {
        if (++frame % 120 != 0) return;
        old.Clear();
        foreach ((long key, Patch patch) in patches)
            if (patch.Seen < frame - 600) old.Add(key);
        foreach (long key in old)
        {
            spare.Push(patches[key]);
            patches.Remove(key);
        }
    }

    /// <summary>The petals of a tile, painted again if one left or came; nothing where none lie.</summary>
    public Patch? Of(int x, int y)
    {
        if (!patches.TryGetValue(Key(x, y), out Patch? patch))
        {
            int many = world.GetTile(TileLayer.Ground, x, y) is Tiles.GroveGrass or Tiles.GroveDarkGrass ? world.GetState(TileLayer.Ground, x, y) : 0;
            if (many == 0) return null;
            patches[Key(x, y)] = patch = New(x, y, many);
        }
        patch.Seen = frame;
        if (patch.Stale) Paint(patch);
        return patch.Count > 0 ? patch : null;
    }

    Patch New(int x, int y, int many)
    {
        Patch patch = spare.Count > 0 ? spare.Pop() : new Patch();
        (patch.Count, patch.Stale) = (0, true);
        for (int k = 0; k < Math.Min(many, Most - 8); k++)
        {
            uint h = Hash.Bits(x * 64 + k, y, 0x9E7A1), g = Hash.Bits(x * 64 + k, y, 0x9E7A2);
            // Some lie in a handful drawn out along the wind; none on another.
            (int px, int py) = k % 5 == 4 && patch.Count > 0 ? (patch.All[patch.Count - 1].X + 3 + (int)(h % 3), patch.All[patch.Count - 1].Y - 1 + (int)(h >> 8) % 3) : ((int)(h % 15), (int)(h >> 8) % 15);
            if ((uint)px > 14 || (uint)py > 14 || Lies(patch, px, py)) continue;
            int shape = (g % 100) switch { < 32 => 0, < 53 => 1, < 74 => 2, < 85 => 3, _ => 4 }, tone = (g / 100 % 100) switch { < 12 => 0, < 39 => 1, < 69 => 2, < 90 => 3, _ => 4 };
            patch.All[patch.Count++] = new Petal { X = (byte)px, Y = (byte)py, Shape = (byte)shape, Tone = (byte)tone };
        }
        return patch;
    }

    static bool Lies(Patch patch, int x, int y)
    {
        for (int k = 0; k < patch.Count; k++)
            if (Math.Abs(patch.All[k].X - x) <= 2 && Math.Abs(patch.All[k].Y - y) <= 1) return true;
        return false;
    }

    // Each a little less bright than in the air, with a line of shade on its near side.
    static void Paint(Patch patch)
    {
        patch.Stale = false;
        Span<uint> pixels = patch.Picture.Edit();
        pixels.Clear();
        for (int k = 0; k < patch.Count; k++)
        {
            Petal petal = patch.All[k];
            foreach ((int dx, int dy, _) in shapes[petal.Shape])
                if (petal.Y + dy + 1 < TS && petal.X + dx < TS && pixels[(petal.Y + dy + 1) * TS + petal.X + dx] == 0) pixels[(petal.Y + dy + 1) * TS + petal.X + dx] = 50u << 24;
        }
        for (int k = 0; k < patch.Count; k++)
        {
            Petal petal = patch.All[k];
            foreach ((int dx, int dy, double light) in shapes[petal.Shape])
                if (petal.Y + dy < TS && petal.X + dx < TS) pixels[(petal.Y + dy) * TS + petal.X + dx] = Shaded(Tones[petal.Tone], light * 0.95).Packed;
        }
    }

    static Rgba Shaded(Rgba c, double by) => new((byte)(c.R * by), (byte)(c.G * by), (byte)(c.B * by));

    /// <summary>Somebody walks at a place, so fast: of the petals under their feet a few lift.</summary>
    public void Walk(double clock, double x, double y, double vx, double vy)
    {
        double go = Math.Sqrt(vx * vx + vy * vy);
        int tx = Num.FloorToInt(x / TS), ty = Num.FloorToInt(y / TS);
        for (int j = -2; j <= 2; j++)
            for (int i = -2; i <= 2; i++)
            {
                if (!patches.TryGetValue(Key(tx + i, ty + j), out Patch? patch)) continue;
                for (int k = 0; k < patch.Count; k++)
                {
                    ref Petal petal = ref patch.All[k];
                    double dx = (tx + i) * TS + petal.X - x, dy = (ty + j) * TS + petal.Y - y;
                    if (Math.Abs(dx) > 7 || Math.Abs(dy) > 4)
                    {
                        if (petal.Asked && (Math.Abs(dx) > 14 || Math.Abs(dy) > 12)) petal.Asked = false;
                        continue;
                    }
                    if (petal.Asked || go < 8) continue;
                    petal.Asked = true;
                    if (chance.Below(100) >= 34) continue;
                    Lift(patch, k--, clock, (tx + i) * TS, (ty + j) * TS, vx / go, vy / go, dx * -vy + dy * vx >= 0 ? 1 : -1);
                }
            }
    }

    void Lift(Patch patch, int which, double clock, int left, int top, double dx, double dy, int side)
    {
        int free = Array.FindIndex(Aloft, static f => !f.Flies);
        if (free < 0) return;
        Petal petal = patch.All[which];
        double aside = 6 + 8 * chance.Next(), along = 7 * chance.Next(), x = left + petal.X, y = top + petal.Y;
        (double toX, double toY) = (x + (-dy * side * aside + dx * along), y + (dx * side * aside + dy * along) * 0.7);
        // It comes down on grass, or stays where it is.
        if (world.GetTile(TileLayer.Ground, Num.FloorToInt(toX / TS), Num.FloorToInt(toY / TS)) is not (Tiles.GroveGrass or Tiles.GroveDarkGrass) || world.IsWall(Num.FloorToInt(toX / TS), Num.FloorToInt(toY / TS))) return;
        Aloft[free] = new Flight { FromX = x, FromY = y, ToX = toX, ToY = toY, Since = clock, Lasts = 0.9 + 0.6 * chance.Next(), Up = 4 + 6 * chance.Next(), Turn = 6.28 * chance.Next(), Shape = petal.Shape, Tone = petal.Tone, Flies = true };
        patch.All[which] = patch.All[--patch.Count];
        patch.Stale = true;
    }

    /// <summary>What was in the air and has come down lies there.</summary>
    public void Land(double clock)
    {
        for (int k = 0; k < Aloft.Length; k++)
        {
            ref Flight f = ref Aloft[k];
            if (!f.Flies || (clock >= f.Since && clock < f.Since + f.Lasts)) continue;
            f.Flies = false;
            int x = Num.FloorToInt(f.ToX), y = Num.FloorToInt(f.ToY), tx = Num.FloorDiv(x, TS), ty = Num.FloorDiv(y, TS);
            if (!patches.TryGetValue(Key(tx, ty), out Patch? patch))
            {
                patches[Key(tx, ty)] = patch = New(tx, ty, world.GetState(TileLayer.Ground, tx, ty));
                patch.Seen = frame;
            }
            if (patch.Count >= Most) continue;
            patch.All[patch.Count++] = new Petal { X = (byte)Math.Min(14, x - tx * TS), Y = (byte)Math.Min(14, y - ty * TS), Shape = (byte)((f.Shape + 1) % 3), Tone = (byte)f.Tone, Asked = true };
            patch.Stale = true;
        }
    }

    /// <summary>Where a petal in the air is at a moment, on the ground, and how high over it; and which of its four turns shows.</summary>
    public static (double X, double Y, double H, int Turn) At(in Flight f, double clock)
    {
        double u = Math.Clamp((clock - f.Since) / f.Lasts, 0, 1), out_ = 1 - Math.Pow(1 - u, 1.7), arc = Math.Sin(Math.PI * u);
        return (f.FromX + (f.ToX - f.FromX) * out_ + 1.6 * Math.Sin(f.Turn + 7 * u) * arc, f.FromY + (f.ToY - f.FromY) * u, f.Up * Math.Pow(arc, 0.9), (int)(f.Turn + 9 * u) % 4);
    }
}
