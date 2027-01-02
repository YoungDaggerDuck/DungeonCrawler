// Who the wraiths, the ghosts and the dragons of stone are in a fight (decision 0274; Manners.cs is the hub). The words are the design; the numbers beside them are how it is done, and the owner's to judge by feel.

namespace Game.Content;

public static partial class Manners
{
    /// <summary>It has all the time there is. It hangs there, goes round you, and never takes its eyes off you; and then there is nobody any more, and a cloak on the floor.</summary>
    public static readonly MannerKind Wraith = new() { Eyes = true, SlipsAfter = 3, From = 1.9, To = 3.2, Rounds = 0.95, MindFrom = 0.4, MindTo = 1.0, Looks = 0.15, Comes = 1.35, Weaves = 0.2, BacksFrom = 1.7, BacksTo = 2.5, Backs = 1.0, FirstFrom = 0.2, FirstTo = 0.6, AtOnce = 1, Apart = 2.4, Again = 1, AgainChance = 0.55, AgainWarns = 0.60, Yields = 0.3, Bristles = 1.1, Answers = 0.3, Wild = 0.35 };

    /// <summary>It is cold, and thinks you should be too. It stands off and lets you have it, five at a time; and if that is not enough it comes up under you.</summary>
    public static readonly MannerKind SnowWraith = new() { Eyes = true, SlipsAfter = 4, From = 2.3, To = 3.8, Rounds = 0.85, MindFrom = 0.4, MindTo = 1.0, Looks = 0.2, Comes = 1.3, Weaves = 0.2, BacksFrom = 2.0, BacksTo = 3.0, FirstFrom = 0.2, FirstTo = 0.6, AtOnce = 1, Apart = 2.4, Again = 1, AgainChance = 0.4, AgainWarns = 0.62, Yields = 0.3, Bristles = 1.1, Answers = 0.3, Wild = 0.35 };

    /// <summary>It keeps off, since it is thrown better from there; and burns higher if somebody comes too near.</summary>
    public static readonly MannerKind FlameWraith = new() { Eyes = true, SlipsAfter = 3, From = 2.6, To = 4.2, Rounds = 1.0, MindFrom = 0.4, MindTo = 1.0, Looks = 0.12, Comes = 1.25, Weaves = 0.3, BacksFrom = 2.4, BacksTo = 3.4, FirstFrom = 0.2, FirstTo = 0.5, AtOnce = 1, Apart = 2.4, Yields = 0.5, Bristles = 1.2, Answers = 0.3, Wild = 0.35 };

    /// <summary>It cannot keep still. It flutters about you, now near and now far, and is through you as soon as you look elsewhere.</summary>
    public static readonly MannerKind MothWraith = new() { Eyes = true, SlipsAfter = 3, From = 1.9, To = 3.8, Rounds = 1.2, MindFrom = 0.25, MindTo = 0.7, Looks = 0.05, Comes = 1.3, Weaves = 0.8, BacksFrom = 2.0, BacksTo = 3.0, FirstFrom = 0.2, FirstTo = 0.6, AtOnce = 1, Apart = 2.2, Again = 2, AgainChance = 0.62, AgainWarns = 0.55, Dodges = 0.2, Springs = 0.2, Yields = 0.8, Bristles = 0.8, Wild = 0.35 };

    /// <summary>He walks up to you as one walks down a field: no faster, and no slower. He is never in a hurry, and never late.</summary>
    public static readonly MannerKind Gleaner = new() { Eyes = true, SlipsAfter = 5, From = 1.8, To = 2.8, Rounds = 0.55, MindFrom = 0.4, MindTo = 0.9, Looks = 0.12, Comes = 1.25, FirstFrom = 0.2, FirstTo = 0.6, AtOnce = 1, Apart = 2.4, Again = 1, AgainChance = 0.5, AgainWarns = 0.66, Yields = 0, Bristles = 1.3, Answers = 0.35, Wild = 0.4 };

    /// <summary>It does not know that it frightens anybody. It comes up to you, and through you, and is ashamed, and goes off into the wall.</summary>
    public static readonly MannerKind Ghost = new() { Eyes = true, From = 2.4, To = 4.2, Rounds = 0.7, MindFrom = 0.8, MindTo = 1.9, Looks = 0.3, Comes = 1.2, Weaves = 0.35, BacksFrom = 3.6, BacksTo = 5.4, Backs = 1.15, FirstFrom = 0.4, FirstTo = 1.4, AtOnce = 1, Throng = 3, Apart = 2.0, Yields = 0.6, Bristles = 0.8, FromBehind = true };

    /// <summary>He was so nearly there. He comes after you with his candle, half asleep still, and very cross.</summary>
    public static readonly MannerKind Sleepwalker = new() { Eyes = true, From = 2.2, To = 3.8, Rounds = 0.6, MindFrom = 0.6, MindTo = 1.5, Looks = 0.2, Comes = 1.3, Weaves = 0.5, BacksFrom = 2.0, BacksTo = 3.0, FirstFrom = 0.3, FirstTo = 0.7, AtOnce = 1, Yields = 0.3, Bristles = 1.1, Answers = 0.35, Wild = 0.4 };

    /// <summary>She keeps away from you, and looks at you, and does not want you there. If you stay she says so.</summary>
    public static readonly MannerKind GreyLady = new() { Eyes = true, From = 2.9, To = 4.4, Rounds = 0.5, MindFrom = 1.0, MindTo = 2.2, Looks = 0.5, Comes = 1.1, BacksFrom = 3.6, BacksTo = 5.0, FirstFrom = 0.6, FirstTo = 1.4, AtOnce = 1, Apart = 2.8, Springs = 0.3, Answers = 0.3, Yields = 1, Bristles = 1.6 };

    /// <summary>It is his work, and he does it properly. He stands a little off and digs; whoever comes to him has the spade.</summary>
    public static readonly MannerKind Gravedigger = new() { Eyes = true, From = 2.2, To = 3.4, Rounds = 0.35, MindFrom = 0.8, MindTo = 1.7, Looks = 0.4, Comes = 1.15, FirstFrom = 0.3, FirstTo = 0.9, AtOnce = 1, Apart = 2.2, Yields = 0.1, Bristles = 1.3, Answers = 0.25, Wild = 0.3 };

    /// <summary>You are it. It touches you, laughs until it has no breath, and is off through the wall; and there it is again.</summary>
    public static readonly MannerKind LittleGhost = new() { Eyes = true, From = 3.0, To = 5.0, Rounds = 1.0, MindFrom = 0.4, MindTo = 1.2, Looks = 0.3, Comes = 1.35, Weaves = 0.6, Jeers = 0.85, BacksFrom = 5.0, BacksTo = 7.0, Backs = 1.5, TurnsTail = true, FirstFrom = 0.3, FirstTo = 1.2, AtOnce = 1, Dodges = 0.3, Springs = 0.3, Yields = 1.3, Bristles = 0.4, Feints = 0.3, FromBehind = true };

    /// <summary>It was set there to keep people out. It comes down on you with all it weighs, looks whether that was enough, and does it again.</summary>
    public static readonly MannerKind Gargoyle = new() { From = 2.2, To = 3.6, Rounds = 0.6, MindFrom = 0.7, MindTo = 1.5, Looks = 0.35, Comes = 1.15, BacksFrom = 2.0, BacksTo = 3.2, FirstFrom = 0.1, FirstTo = 0.4, AtOnce = 1, Apart = 2.6, Yields = 0, Bristles = 1.2, ShutsAfter = 4, ShutsFor = 2.0, Shuts = "gargoyle.shuts", Opens = "gargoyle-opens" };

    /// <summary>It likes to look down on people.</summary>
    public static readonly MannerKind RoofGargoyle = new() { From = 2.8, To = 4.4, Rounds = 0.6, MindFrom = 0.7, MindTo = 1.5, Looks = 0.4, Comes = 1.15, BacksFrom = 2.4, BacksTo = 3.6, FirstFrom = 0.1, FirstTo = 0.4, AtOnce = 1, Apart = 2.6, Yields = 0, Bristles = 1.2, ShutsAfter = 4, ShutsFor = 2.0, Shuts = "gargoyle.shuts", Opens = "gargoyle-opens" };
}
