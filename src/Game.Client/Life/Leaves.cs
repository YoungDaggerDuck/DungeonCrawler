// Leaves falling in a meadow (decision 0102; the owner, 20 December 2026: "can we make some leaf falling particle effects?
// There is not s lot of wind, so very few! Then maybe a few more when birds fly away from a tree!"). The birds' trees near
// the player (Flock.Trees) now and then let a leaf go from a green pixel of the crown, and a bird leaving a perch shakes one
// loose, or two to four if it went in fright (Flock.TookOff). A leaf swings down slowly, turning flat one way, edge on, flat
// the other, drifts on a faint wind, lies on the grass a few seconds and is gone. Like the birds they are the client's
// (decision 0101): moved by the game's clock, from a generator of their own, saved nowhere and deciding nothing. Each is
// drawn as a mover with its shadow, cast off by its height as a bird's is.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Rendering;

namespace Game.Life;

public sealed class Leaves
{
    /// <summary>Each tree near lets a leaf go once in this many seconds on the mean; at most this many are about at once.</summary>
    public const double OneEvery = 50;
    public const int Most = 12;

    /// <summary>How fast a leaf falls, in art pixels a second; how far it swings, and how fast; how long it lies.</summary>
    const double FallLeast = 8, FallMost = 12, SwingLeast = 2.5, SwingMost = 4.5, PaceLeast = 2.0, PaceMost = 3.0;
    const double LieLeast = 3, LieMost = 6;

    static readonly Rgba ShadowTone = new(18, 52, 30, 92);

    // A leaf's three shapes, four pixels by two at most: a for its side in the sun, its crown's tone lightened toward a pale
    // yellow-green, so it shows against the crown and the grass; b for its crown's tone, its side in shade.
    static readonly string[][] Shapes = [["aaa.", ".abb"], [".aaa", "bba."], ["aab"]];
    static readonly Rgba Sun = new(232, 240, 150);

    readonly Mulberry32 random;
    readonly List<Leaf> leaves = [];
    readonly Dictionary<Rgba, Picture[]> pictures = [];
    readonly PixelCanvas shadow;
    readonly double windSide, windPhase;
    double now = double.NaN;
    int ids;

    public Leaves(uint seed)
    {
        random = new Mulberry32(seed ^ 0x1EAFu);
        windSide = random.Next() < 0.5 ? -1 : 1;
        windPhase = random.Next() * 6.28;
        shadow = new PixelCanvas(2, 1);
        shadow.SetPixel(0, 0, ShadowTone);
        shadow.SetPixel(1, 0, ShadowTone);
    }

    /// <summary>The leaves about now, and how many have fallen since they began: for tests.</summary>
    public IReadOnlyList<Leaf> All => leaves;
    public int Fell { get; private set; }
    public int Shaken { get; private set; }

    /// <summary>A frame: the time now (the game's clock), the trees near, and the birds that left a perch since the last.</summary>
    public void Frame(double clock, IReadOnlyList<Roost> trees, IReadOnlyList<TakeOff> tookOff)
    {
        double dt = double.IsNaN(now) ? 0 : Math.Clamp(clock - now, 0, 0.25);
        now = clock;
        if (dt <= 0) return;
        foreach (Roost tree in trees)
            if (tree.Leaves.Length > 0 && random.Next() < dt / OneEvery)
            {
                var (x, h, tone) = tree.Leaves[random.Below(tree.Leaves.Length)];
                Let(tree, x, h, tone);
            }
        foreach (TakeOff t in tookOff)
        {
            int n = t.Fright ? 2 + random.Below(3) : random.Next() < 0.3 ? 1 : 0;
            for (int i = 0; i < n; i++) Shake(t);
        }
        double wind = windSide * (2.5 + 1.5 * Math.Sin(now * 0.07 + windPhase));
        for (int i = leaves.Count - 1; i >= 0; i--)
        {
            Leaf l = leaves[i];
            l.Age += dt;
            if (l.Down)
            {
                if ((l.Lies -= dt) <= 0) leaves.RemoveAt(i);
                continue;
            }
            l.StartX += wind * dt;
            l.X = l.StartX + l.Swing * Math.Sin(l.Pace * l.Age + l.Phase);
            l.H -= l.Fall * dt * (0.75 + 0.25 * Math.Abs(Math.Cos(l.Pace * l.Age + l.Phase)));
            if (l.H <= 0) (l.H, l.Down) = (0, true);
        }
    }

    // A leaf shaken from where a bird sat: from the crown just under its perch.
    void Shake(TakeOff t)
    {
        Roost tree = t.Tree;
        if (tree.Leaves.Length == 0) return;
        // The tone of the crown's leaf place nearest under the perch.
        var best = tree.Leaves[0];
        double bestD = double.MaxValue;
        foreach (var p in tree.Leaves)
        {
            double d = Math.Abs(p.X - t.X) + Math.Abs(p.H - (t.H - 4));
            if (d < bestD) (best, bestD) = (p, d);
        }
        if (Let(tree, t.X + (random.Next() - 0.5) * 10, t.H - 2 - random.Next() * 6, best.Tone)) Shaken++;
    }

    bool Let(Roost tree, double x, double h, Rgba tone)
    {
        if (leaves.Count >= Most) return false;
        double fall = FallLeast + (FallMost - FallLeast) * random.Next();
        double lands = tree.Foot + 2 + random.Next() * 12;
        leaves.Add(new Leaf
        {
            Id = ids++, Pictures = PicturesOf(tone), X = x, StartX = x, Y = lands, H = h + (lands - tree.Foot),
            Fall = fall, Swing = SwingLeast + (SwingMost - SwingLeast) * random.Next(),
            Pace = PaceLeast + (PaceMost - PaceLeast) * random.Next(), Phase = random.Next() * 6.28,
            Lies = LieLeast + (LieMost - LieLeast) * random.Next(),
        });
        Fell++;
        return true;
    }

    Picture[] PicturesOf(Rgba tone)
    {
        if (pictures.TryGetValue(tone, out Picture[]? made)) return made;
        var lit = new Rgba((byte)((tone.R * 5 + Sun.R * 4) / 9), (byte)((tone.G * 5 + Sun.G * 4) / 9), (byte)((tone.B * 5 + Sun.B * 4) / 9));
        made = new Picture[Shapes.Length];
        for (int s = 0; s < Shapes.Length; s++)
        {
            string[] rows = Shapes[s];
            var canvas = new PixelCanvas(rows[0].Length, rows.Length);
            for (int y = 0; y < rows.Length; y++)
                for (int x = 0; x < rows[y].Length; x++)
                    if (rows[y][x] != '.') canvas.SetPixel(x, y, rows[y][x] == 'a' ? lit : tone);
            made[s] = new Picture(canvas, rows[0].Length / 2, rows.Length - 1);
        }
        pictures[tone] = made;
        return made;
    }

    /// <summary>The frame's leaves as the renderer draws them: falling over what stands, with their shadows, or lying on the grass.</summary>
    public void AddTo(List<Mover> movers)
    {
        foreach (Leaf l in leaves)
        {
            double turn = Math.Sin(l.Pace * l.Age + l.Phase);
            int shape = l.Down ? (l.Id & 1) : turn > 0.45 ? 0 : turn < -0.45 ? 1 : 2;
            Picture p = l.Pictures[shape];
            var mover = new Mover
            {
                Picture = p.Colour, OriginX = p.OriginX, OriginY = p.OriginY,
                X = l.X, Y = l.Y, H = l.H, Order = 2, Id = 2_000_000 + l.Id,
            };
            if (!l.Down)
            {
                mover.Depth = l.Y;
                (int cx, int cy) = BirdArt.CastAt(l.H);
                (mover.Cast, mover.CastX, mover.CastY) = (shadow, cx - 1, cy);
            }
            movers.Add(mover);
        }
    }
}
