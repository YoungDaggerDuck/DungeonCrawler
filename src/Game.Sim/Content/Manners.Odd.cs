// Who the rest of the dead and the living pots are in a fight (decision 0265; Manners.cs is the hub). The words are the design; the numbers beside them are how it is done, and the owner's to judge by feel.

namespace Game.Content;

public static partial class Manners
{
    /// <summary>It comes on, and does not hurry. Its arms are before it. It wants to be near, and then it is suddenly there.</summary>
    public static readonly MannerKind Shroud = new() { Eyes = true, From = 1.9, To = 2.6, Rounds = 0.3, MindFrom = 0.5, MindTo = 1.2, Looks = 0.05, Comes = 1.15, FirstFrom = 0.2, FirstTo = 0.8, AtOnce = 1, Apart = 1.8, Spreads = 0.9, Yields = 0, Bristles = 1.2, Wild = 0.3 };

    /// <summary>It would rather have you in the water. It keeps its trident on you, lets fly if you stay away, and stabs if you do not.</summary>
    public static readonly MannerKind Drowned = new() { Eyes = true, From = 2.4, To = 4.4, Rounds = 0.5, MindFrom = 0.6, MindTo = 1.5, Looks = 0.25, Comes = 1.15, FirstFrom = 0.3, FirstTo = 0.9, AtOnce = 1, Throng = 3, Apart = 2.2, Answers = 0.25, Yields = 0.3, Bristles = 1 };

    /// <summary>He has come a long way, and means it. Nothing between you and him is worth going round.</summary>
    public static readonly MannerKind DeadMiner = new() { Eyes = true, From = 1.3, To = 1.9, Rounds = 0.35, MindFrom = 0.3, MindTo = 0.9, Looks = 0.05, Comes = 1.3, FirstFrom = 0.1, FirstTo = 0.5, AtOnce = 1, Again = 1, AgainChance = 0.4, AgainWarns = 0.6, Yields = 0, Answers = 0.35, Bristles = 1.4, Wild = 0.4 };

    /// <summary>Never in a hurry. It walks after you with its lantern held out, among those it has got up; it strikes only whoever comes to it.</summary>
    public static readonly MannerKind LanternKeeper = new() { Eyes = true, From = 2.6, To = 3.8, Rounds = 0.35, MindFrom = 0.9, MindTo = 2.0, Looks = 0.4, Comes = 1.05, FirstFrom = 0.8, FirstTo = 1.6, AtOnce = 1, Apart = 2.0, Yields = 0.2, Bristles = 1.5 };

    /// <summary>It goes round and round you, high and wide, and never takes its eye off you. Then it shuts it, and that is when to move.</summary>
    public static readonly MannerKind Peeper = new() { From = 3.6, To = 5.6, Rounds = 1.05, MindFrom = 0.9, MindTo = 2.2, Looks = 0.05, Comes = 1.1, Weaves = 0.25, BacksFrom = 3.8, BacksTo = 5.2, Backs = 1.1, TurnsTail = true, FirstFrom = 0.8, FirstTo = 2.2, AtOnce = 1, Apart = 2.4, Springs = 0.3, Yields = 1, Bristles = 0.3, Runs = 1.6 };

    /// <summary>It was a pot until just now, and it is cross about it. It runs at you, butts, wobbles, and runs at you again.</summary>
    public static readonly MannerKind Crockling = new() { From = 1.5, To = 2.6, Rounds = 1.1, MindFrom = 0.3, MindTo = 0.9, Looks = 0.1, Comes = 1.35, Weaves = 0.5, BacksFrom = 1.6, BacksTo = 2.4, FirstFrom = 0.1, FirstTo = 0.5, AtOnce = 2, Apart = 1.4, Dodges = 0.15, Springs = 0.2, Answers = 0.16, Feints = 0.15, Wild = 0.3 };

    /// <summary>Sideways, as crabs go, its great claw toward you. It nips, holds on for a moment, and goes back off.</summary>
    public static readonly MannerKind CrabJar = new() { From = 1.5, To = 2.4, Rounds = 1.2, MindFrom = 0.4, MindTo = 1.1, Looks = 0.15, Comes = 1.2, BacksFrom = 1.8, BacksTo = 2.6, FirstFrom = 0.2, FirstTo = 0.6, AtOnce = 1, Apart = 1.7, Answers = 0.12, Bristles = 1.1 };

    /// <summary>It was a stump for a hundred years, and is in no hurry now. It wades up to you, stands a little off, and brings its branches down: what comes at you comes from below.</summary>
    public static readonly MannerKind Stumper = new() { From = 2.0, To = 3.2, Rounds = 0.25, MindFrom = 0.7, MindTo = 1.6, Looks = 0.45, Comes = 1.2, FirstFrom = 0.1, FirstTo = 0.5, AtOnce = 1, Apart = 2.0, Yields = 0, Bristles = 1.2, Answers = 0.3 };
}
