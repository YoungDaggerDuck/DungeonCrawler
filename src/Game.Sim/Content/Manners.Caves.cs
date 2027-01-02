// Who the small bats and the dead are in a fight (decision 0256; Manners.cs is the hub). The words are the design; the numbers beside them are how it is done, and the owner's to judge by feel.

namespace Game.Content;

public static partial class Manners
{
    /// <summary>Never still. It flits about you, now near, now far, this way and that; hangs in the air for a moment; darts through you, and is gone again. One that is struck flies off, and is soon back; one at a time.</summary>
    public static readonly MannerKind CaveBat = new() { From = 2.0, To = 4.2, Rounds = 1.15, MindFrom = 0.25, MindTo = 0.8, Looks = 0, Comes = 1.35, Weaves = 0.7, BacksFrom = 2.8, BacksTo = 4.4, Backs = 1.5, TurnsTail = true,
        FirstFrom = 0.4, FirstTo = 1.6, AtOnce = 1, Apart = 1.5, Dodges = 0.3, Springs = 0.3, Scatters = 0.7, Calls = true, Feints = 0.25, Yields = 1, Bristles = 0.4, Runs = 1.7 };

    /// <summary>It circles wide and high, waits until you stand still, and lets itself fall.</summary>
    public static readonly MannerKind SlateBat = new() { From = 2.4, To = 4.0, Rounds = 1.0, MindFrom = 0.5, MindTo = 1.3, Looks = 0, Comes = 1.3, Weaves = 0.4, BacksFrom = 2.4, BacksTo = 3.6, Backs = 1.3, TurnsTail = true,
        FirstFrom = 0.5, FirstTo = 1.6, AtOnce = 1, Apart = 2.0, Dodges = 0.2, Springs = 0.3, Scatters = 0.5, Yields = 1, Bristles = 0.5, Runs = 1.6 };

    /// <summary>It comes, and it goes on coming. It never takes its eyes off you, goes round you only to get at you, lifts its arm as it walks, and steps into the blow; as likely as not with another on the heels of it. Hit, it hardly minds.</summary>
    public static readonly MannerKind Rattler = new() { From = 1.5, To = 2.2, Rounds = 0.6, MindFrom = 0.3, MindTo = 0.9, Looks = 0.08, Comes = 1.2, FirstFrom = 0.1, FirstTo = 0.6, AtOnce = 2, Apart = 1.5, Eyes = true,
        Again = 1, AgainChance = 0.45, Springs = 0.1, Answers = 0.55, Spreads = 0.95, Yields = 0, Bristles = 1.4, Wild = 0.35 };

    /// <summary>It was told to stand here. It turns to you, slowly, with its shield before it, and comes on a step at a time. Its axe goes up, and so does its guard come down.</summary>
    public static readonly MannerKind OldGuard = new() { From = 1.4, To = 1.9, Rounds = 0.3, MindFrom = 0.4, MindTo = 1.1, Looks = 0.2, Comes = 1.15, FirstFrom = 0.2, FirstTo = 0.7, AtOnce = 1, Apart = 1.7, Eyes = true, Again = 1, AgainChance = 0.3, Yields = 0, Bristles = 1.3 };

    /// <summary>It would rather have others between you and it. It stands still to shoot, gives ground as you come, and springs back when it is struck.</summary>
    public static readonly MannerKind BoneArcher = new() { From = 4.4, To = 6.4, Rounds = 0.6, Looks = 0.2, Eyes = true, Comes = 1, FirstFrom = 0.5, FirstTo = 1.4, AtOnce = 1, Apart = 2.4, Dodges = 0.15, Springs = 0.5, Yields = 1 };

    /// <summary>Always at the back. While there is somebody to call up it does nothing else; with nobody left it throws its own light after you.</summary>
    public static readonly MannerKind Hexbones = new() { From = 4.6, To = 6.2, Rounds = 0.5, Looks = 0.3, Eyes = true, Comes = 1, FirstFrom = 0.8, FirstTo = 1.8, AtOnce = 1, Apart = 2.6, Springs = 0.6, Yields = 1.1 };
}
