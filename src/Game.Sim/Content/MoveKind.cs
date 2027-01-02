// One of the several things a creature may do when it strikes (decision 0263; the owner, 31 December 2026: "goblins need to be way harder! A camp and a boss should be an actually tough fight that people can lose"). A creature with a list of them (CreatureKind.Moves) has a repertoire (Game.Sim's Repertoire): each time its turn comes it
// picks one that fits how far off whoever it is after is, seldom the same twice running, and some of them only once it has been hurt badly enough. One with no such list has its one blow, or its one shot.

namespace Game.Content;

public sealed record MoveKind
{
    /// <summary>The blow it strikes, by name (Blows.cs), or the shot it looses (Shots.cs): one of the two.</summary>
    public string Blow { get; init; } = "";
    public string Shoots { get; init; } = "";

    /// <summary>From how far off, and to how far off, it does it, in tiles.</summary>
    public double From { get; init; }
    public double Within { get; init; } = 2.5;

    /// <summary>How often it is picked, beside the others that fit: 1 for most.</summary>
    public double Often { get; init; } = 1;

    /// <summary>For one that is no blow at all: it is gone, and there again so many tiles behind whoever it is after, and at once does the first thing on its list (States/Blink.cs); 0 for none.</summary>
    public double Behind { get; init; }

    /// <summary>The share of its health it must have come down to before it does it at all; 1 for one it does from the beginning.</summary>
    public double Under { get; init; } = 1;

    /// <summary>How long it rests afterwards, in seconds: somewhere from the first to the second. 0 for as long as its kind's line says.</summary>
    public double RestsFrom { get; init; }
    public double RestsTo { get; init; }

    /// <summary>For how long it does not know where it is afterwards, in seconds: the time to get at it.</summary>
    public double Dazes { get; init; }

    /// <summary>True for one it never does again on the heels of itself (MannerKind.Again).</summary>
    public bool Once { get; init; }
}
