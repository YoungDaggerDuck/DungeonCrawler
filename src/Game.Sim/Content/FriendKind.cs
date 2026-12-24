// One of those at the tavern who walk with the player for some days for a price (decision 0148): a line of Friends.cs.

namespace Game.Content;

public sealed record FriendKind
{
    public required Folk Who { get; init; }

    /// <summary>What a day of theirs costs, in coins.</summary>
    public required int Price { get; init; }

    public double Health { get; init; } = 100;
    public double Armour { get; init; } = 2;

    /// <summary>How they strike, by the name of a blow (Blows), or what they shoot (Shots); neither for one who heals.</summary>
    public string Blow { get; init; } = "";
    public string Shoots { get; init; } = "";

    /// <summary>How near a creature must be for it, in tiles; and how near one who shoots or heals lets them come.</summary>
    public double Reach { get; init; } = 1.15;
    public double KeepsOff { get; init; }

    /// <summary>How long a blow takes: until it lands, all of it; and how long they rest after it, from and to, in seconds.</summary>
    public double Lands { get; init; } = 0.24;
    public double Lasts { get; init; } = 0.5;
    public double RestsFrom { get; init; } = 0.5;
    public double RestsTo { get; init; } = 0.8;

    /// <summary>How much nearer than they are the creatures take them to be: whoever this is large for is gone for first.</summary>
    public double Draws { get; init; } = 1;

    /// <summary>What they give back when the player is hurt, in health; 0 for one who does not heal.</summary>
    public double Heals { get; init; }

    /// <summary>How much harder the player's digging goes beside them.</summary>
    public double Digs { get; init; } = 1;

    /// <summary>How far their own light reaches, in tiles; 0 for none.</summary>
    public double Light { get; init; }

    /// <summary>True for one whose every cast is something else (Company.Fights.cs).</summary>
    public bool Stray { get; init; }

    /// <summary>What they are good for, in a few words, for the window in which one hires them.</summary>
    public required string Says { get; init; }

    // ---- their words (a sign of how before each, as everything at the tavern: TavernExchange) ----

    /// <summary>What they say to being asked; to being paid; and to "How is it going?" on the way, one after the other.</summary>
    public required string Asked { get; init; }
    public required string Hired { get; init; }
    public required string[] Talks { get; init; }

    /// <summary>What they call out: something comes; it is down; the player is badly hurt; they are down themselves, and up again; and on the way, of themselves.</summary>
    public required string[] Comes { get; init; }
    public required string[] Falls { get; init; }
    public required string[] Hurt { get; init; }
    public required string[] Down { get; init; }
    public required string[] Up { get; init; }
    public required string[] Way { get; init; }

    /// <summary>What they say as they sit down with the player.</summary>
    public required string[] Sits { get; init; }

    /// <summary>An hour before their time is up; and as they go.</summary>
    public required string Soon { get; init; }
    public required string Goes { get; init; }
}
