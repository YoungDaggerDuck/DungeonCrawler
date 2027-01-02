// A kind of cloud (decision 0266): what hangs in the air, or lies on the ground, for a moment, and does something to whoever is in it. One line of the table in CloudKinds.cs; what comes of it is Game.Sim's Clouds.

namespace Game.Content;

public sealed record CloudKind
{
    public required string Name { get; init; }

    /// <summary>How long there is anything of it, and how much of that, at its end, it is only seen to go, in seconds.</summary>
    public double Lasts { get; init; } = 2;
    public double Thins { get; init; } = 0.4;

    /// <summary>How far about its middle it reaches as it begins and once it has spread, in tiles, and in how many seconds it does.</summary>
    public double From { get; init; }
    public double Reach { get; init; } = 1;
    public double Spreads { get; init; } = 0.01;

    /// <summary>The harm it does to whoever is in it, before armour and chance, and how often, in seconds.</summary>
    public double Harm { get; init; }
    public double Every { get; init; } = 0.5;

    /// <summary>What it leaves in the player, and for how many seconds after they have left it; and for how long a creature that was in it can only crawl.</summary>
    public Ailment Ails { get; init; }
    public double AilsFor { get; init; }
    public double Slows { get; init; }

    /// <summary>True for what lies on the ground: a pool.</summary>
    public bool Lies { get; init; }

    /// <summary>True for a rain (Rain.cs, decision 0269): what burns in it goes out, fish bite sooner, and what grows, grows.</summary>
    public bool Rains { get; init; }

    /// <summary>The sound of its beginning.</summary>
    public string Sound { get; init; } = "";

    /// <summary>How far it reaches so long after it began, in tiles.</summary>
    public double ReachAt(double age) => From + (Reach - From) * Math.Sqrt(Math.Clamp(age / Spreads, 0, 1));
}
