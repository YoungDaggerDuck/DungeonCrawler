// What the border of two lands of the island has of its own (decision 0173): the plan for the whole game, "Borderlands: six kinds of border have things of their own". A line of Borders.cs names the two lands, and what comes along stretches of the belt
// in which they lie strewn in each other (IslandShape.BeltLeast, BeltMost; Game.Gen's Meeting): a rock, a ground, what lies loose there. Data only, naming tiles by string.

namespace Game.Content;

public sealed record BorderKind
{
    /// <summary>The name tables and salts use: lower case, with dashes.</summary>
    public required string Name { get; init; }

    /// <summary>The two lands it lies between, by name: the damp one, toward which what is its own is green, and the dry one, toward which it is dusted with that land's ground, and hot (Basalt).</summary>
    public required string Damp { get; init; }
    public required string Dry { get; init; }

    /// <summary>Its own rock and its own ground, by name.</summary>
    public required string Wall { get; init; }
    public required string Ground { get; init; }

    /// <summary>About how much of the border's length has it, from 0 to 1, and how long a stretch of it is, in tiles.</summary>
    public double Share { get; init; } = 0.5;
    public double Across { get; init; } = 72;

    /// <summary>How much of the belt's breadth it takes where it is broadest, from 0 to 1.</summary>
    public double Broad { get; init; } = 0.8;

    /// <summary>How much of its floor is its own ground; the rest is that of the two lands, in patches.</summary>
    public double Paved { get; init; } = 0.6;

    /// <summary>How much more open the caves are there: added to what opens a cave, whose own numbers are about a half.</summary>
    public double Opens { get; init; }

    /// <summary>What lies loose there, on its own ground and on the lands' beside it: before what the lands' own rules lay.</summary>
    public LooseRule[] Loose { get; init; } = [];
}
