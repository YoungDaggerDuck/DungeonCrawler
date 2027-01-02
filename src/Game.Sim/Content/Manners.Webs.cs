// Who the spiders, the hare with antlers and the small cloud are in a fight (decisions 0268 and 0269; Manners.cs is the hub). The words are the design; the numbers beside them are how it is done, and the owner's to judge by feel.

namespace Game.Content;

public static partial class Manners
{
    /// <summary>A rush, a stop, a rush. It is never where you last looked, and never far. It jumps at you, and is off to a side before you have turned.</summary>
    public static readonly MannerKind CaveSpider = new() { From = 1.9, To = 3.3, Rounds = 1.05, MindFrom = 0.4, MindTo = 1.0, Looks = 0.25, Comes = 1.3, BacksFrom = 2.0, BacksTo = 3.0, FirstFrom = 0.1, FirstTo = 0.5, AtOnce = 2, Apart = 1.5, Springs = 0.4, Answers = 0.12, Bristles = 0.9, Wild = 0.25 };

    /// <summary>She has all the time there is. She keeps you at the end of a thread, sets down a web between you and her, and waits for you to come to her, or fetches you.</summary>
    public static readonly MannerKind WhiteWeaver = new() { From = 3.0, To = 4.6, Rounds = 0.5, MindFrom = 0.8, MindTo = 1.8, Looks = 0.3, Comes = 1.3, BacksFrom = 3.2, BacksTo = 4.4, FirstFrom = 0.3, FirstTo = 0.9, AtOnce = 1, Apart = 2.4, Yields = 0.4, Answers = 0.2, Bristles = 1.2, Wild = 0.3 };

    /// <summary>It goes round you out on the water, as fast as it likes. Then it puts its legs down, and comes across in one long slide.</summary>
    public static readonly MannerKind Skater = new() { From = 3.0, To = 4.8, Rounds = 1.3, MindFrom = 0.6, MindTo = 1.4, Looks = 0.25, Comes = 1.2, BacksFrom = 3.4, BacksTo = 4.8, Backs = 1.25, TurnsTail = true, FirstFrom = 0.5, FirstTo = 1.3, AtOnce = 1, Apart = 2.2, Springs = 0.5, Bristles = 0.5 };

    /// <summary>It would rather you had not come so near. It bites, hops off, and sits down as a flower again if you let it.</summary>
    public static readonly MannerKind PetalSpider = new() { From = 1.6, To = 2.6, Rounds = 1.1, MindFrom = 0.3, MindTo = 0.9, Looks = 0.2, Comes = 1.3, BacksFrom = 1.9, BacksTo = 2.8, FirstFrom = 0.0, FirstTo = 0.3, AtOnce = 2, Apart = 1.4, Springs = 0.5, Bristles = 1 };

    /// <summary>Nobody is to be in its meadow. This way, that way, a kick, and off over your head on two small wings that are not up to it: it comes down flat on its belly, every time.</summary>
    public static readonly MannerKind Wolpertinger = new() { From = 1.8, To = 3.4, Rounds = 0.8, MindFrom = 0.4, MindTo = 1.1, Looks = 0.1, Comes = 1.25, BacksFrom = 2.0, BacksTo = 3.2, FirstFrom = 0.2, FirstTo = 0.7, AtOnce = 1, Apart = 2.0, Springs = 0.35, Answers = 0.15, Bristles = 0.7, Wild = 0.3 };

    /// <summary>It is in a bad temper, and it would like you to share it. It stays over your head and rains on you; and when it has gone dark, be somewhere else.</summary>
    public static readonly MannerKind Drizzle = new() { From = 0.1, To = 0.9, Rounds = 0.35, MindFrom = 0.8, MindTo = 2.0, Looks = 0.05, Comes = 1.1, Weaves = 0.15, FirstFrom = 0.3, FirstTo = 0.8, AtOnce = 1, Apart = 2.6, Yields = 0, Bristles = 0.2 };
}
