// A mass of harder rock (Masses.cs, decision 0181): a few discs run together, how deep in it a place lies, what kind it is, and its hollows with the ways between them.

using Engine;

namespace Game.Gen;

public sealed class Mass
{
    /// <summary>A disc of it: its middle and its radius, in tiles.</summary>
    public readonly record struct Disc(double X, double Y, double Radius);

    // Within how many tiles of each other two discs run together.
    const double Runs = 8;

    public Mass(IReadOnlyList<Disc> discs, int size, bool nearHome)
    {
        (Discs, Size, NearHome) = ([.. discs], size, nearHome);
        foreach (Disc d in Discs) Deepest = Math.Max(Deepest, d.Radius);
        (X0, Y0, X1, Y1) = (int.MaxValue, int.MaxValue, int.MinValue, int.MinValue);
        foreach (Disc d in Discs)
        {
            double reach = d.Radius + Masses.Over;
            (X0, Y0) = (Math.Min(X0, (int)Math.Floor(d.X - reach)), Math.Min(Y0, (int)Math.Floor(d.Y - reach)));
            (X1, Y1) = (Math.Max(X1, (int)Math.Floor(d.X + reach) + 1), Math.Max(Y1, (int)Math.Floor(d.Y + reach) + 1));
        }
    }

    public Disc[] Discs { get; }

    /// <summary>Which of the sizes it is of (MassShape.Sizes).</summary>
    public int Size { get; }

    /// <summary>True for one that lies in the island's sure land round home (IslandShape.HomeLand): it was laid without asking where the shore is.</summary>
    public bool NearHome { get; }

    /// <summary>How deep it goes: its broadest disc's radius.</summary>
    public double Deepest { get; }

    /// <summary>The tiles it may reach, its edge as restless as it gets.</summary>
    public int X0 { get; }
    public int Y0 { get; }
    public int X1 { get; }
    public int Y1 { get; }

    /// <summary>What it is made of: told once every mass of its part of the world is laid (Masses).</summary>
    public MassRule Rule { get; internal set; } = null!;

    /// <summary>The rare hollows it has, each with the layer it is in: told with what it is made of.</summary>
    internal List<(StructureRule Rule, int Layer)> Rare { get; } = [];

    /// <summary>Its hollows and the ways between them and in from outside: thought of when first asked after (Masses.Hollow).</summary>
    internal List<MassHollow>? Hollows { get; set; }
    internal List<(Passage Way, int Layer)> Ways { get; } = [];

    /// <summary>The way in from outside, if it has one: from its outermost hollow to a cave of the land.</summary>
    public Passage? Mouth { get; internal set; }

    public bool Covers(int x, int y) => x >= X0 && x <= X1 && y >= Y0 && y <= Y1;

    /// <summary>How deep in it a place lies, in tiles, before its edge is moved: over 0 inside, and less the farther outside. Where two discs run into one another it lies a little deeper than in either.</summary>
    public double Deep(double x, double y)
    {
        double deep = double.MinValue;
        foreach (Disc d in Discs)
        {
            double dx = x - d.X, dy = y - d.Y, of = d.Radius - Math.Sqrt(dx * dx + dy * dy), apart = Math.Abs(of - deep), run = Math.Max(0, Runs - apart) / Runs;
            deep = Math.Max(of, deep) + run * run * Runs / 4;
        }
        return deep;
    }
}
