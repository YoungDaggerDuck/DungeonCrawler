// The masses of harder rock that lie in an island's land (milestone 25, decision 0181; the plan: "Every mass of rock lies in layers: the land's own rock outside, then rimstone, then slate, then deeprock at its core"; the owner, 28 December 2026, of three maps to
// choose from: masses of all sizes). Numbers only; Game.Gen's Masses lays them out of the seed, and MassKinds.cs says what each is made of.
//
// A mass is a few discs run together, its edge restless. The broadest are laid first and the smaller ones keep off them. All of them keep off home, the coast, the valleys, and every place the world has a set number of; and every other place, way and hollow keeps
// off them. Between any two there is the land's own rock, so nothing is ever closed off by one: whoever has a stone pick digs round.

namespace Game.Content;

public sealed record MassShape
{
    /// <summary>The sizes of them, the broadest first.</summary>
    public MassSize[] Sizes { get; init; } =
    [
        new(Square: 280, Chance: 100, Least: 40, Most: 82, ArmsLeast: 16, ArmsMost: 26),
        new(Square: 136, Chance: 100, Least: 20, Most: 38, ArmsLeast: 10, ArmsMost: 16),
        new(Square: 76, Chance: 95, Least: 9, Most: 18, ArmsLeast: 4, ArmsMost: 8),
    ];

    /// <summary>How many tiles one keeps from the band of rock round home, from the shore, from a valley's sky, from a place there is a set number of, from a broad place of a plot (a meadow, HeldPlots.cs), and from another mass.</summary>
    public double OffHome { get; init; } = 26;
    public double OffShore { get; init; } = 44;
    public double OffVales { get; init; } = 9;
    public double OffPlaces { get; init; } = 17;
    public double OffBroad { get; init; } = 12;
    public double OffOthers { get; init; } = 14;

    /// <summary>In how many places of its square one is tried, the one with the most room taken; and how much of the least of its size it must have room for, or there is none.</summary>
    public int Tries { get; init; } = 16;
    public double RoomFor { get; init; } = 0.85;

    /// <summary>One hollow to so many tiles of a layer, about; and in how many masses of so many a way leads in from outside, to a hollow of the outermost layer: one sees what lies in there before one has the pick for it.</summary>
    public int TilesToAHollow { get; init; } = 330;
    public int MouthOneIn { get; init; } = 1;

    /// <summary>Of two hollows of one layer near each other, so many in a hundred are joined by a narrow way.</summary>
    public int Joined { get; init; } = 60;
}
