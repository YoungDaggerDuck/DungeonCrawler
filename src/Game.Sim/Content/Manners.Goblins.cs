// Who the goblins are in a fight (decision 0257; Manners.cs is the hub). The words are the design; the numbers beside them are how it is done, and the owner's to judge by feel.

namespace Game.Content;

public static partial class Manners
{
    /// <summary>All elbows. It dances about you, makes as if to come, comes, hits you once and skips out of reach again, its face to you all the while (the owner, 31 December 2026: "Sometimes enemies don't look at the player?"); and if it got away with it, it stands there and laughs.</summary>
    public static readonly MannerKind Goblin = new() { Eyes = true, From = 2.1, To = 3.5, Rounds = 1.05, MindFrom = 0.4, MindTo = 1.2, Looks = 0.15, Comes = 1.4, Weaves = 0.45, BacksFrom = 2.7, BacksTo = 3.9, Backs = 1.3, Runs = 1.35,
        FirstFrom = 0.2, FirstTo = 1.2, AtOnce = 2, Apart = 1.7, Dodges = 0.25, Springs = 0.4, Answers = 0.3, Spreads = 0.95, Feints = 0.2, Calls = true, Jeers = 0.6, Throng = 4, Again = 1, AgainChance = 0.3 };

    /// <summary>It would rather have the others between you and it. It stands to shoot, and gives ground as soon as you come.</summary>
    public static readonly MannerKind GoblinArcher = new() { Eyes = true, From = 4.2, To = 6.4, Rounds = 0.65, Looks = 0.25, Comes = 1, FirstFrom = 0.4, FirstTo = 1.3, AtOnce = 1, Apart = 2.4, Dodges = 0.2, Springs = 0.6, Yields = 1.1, Calls = true, Throng = 4 };

    /// <summary>It walks up to you, breathing. Up goes the maul in both hands; wherever it comes down you should not be. Nothing puts it off.</summary>
    public static readonly MannerKind GoblinBrute = new() { Eyes = true, From = 1.6, To = 2.2, Rounds = 0.3, Looks = 0.2, Comes = 1.3, FirstFrom = 0.4, FirstTo = 1.0, AtOnce = 1, Yields = 0, Bristles = 1.2, Wild = 0.3, Calls = true, Throng = 4 };

    /// <summary>Always behind somebody. While there is one of hers to mend or to egg on she does nothing else.</summary>
    public static readonly MannerKind GoblinWitch = new() { Eyes = true, From = 5.0, To = 6.6, Rounds = 0.55, Looks = 0.3, Comes = 1, FirstFrom = 0.7, FirstTo = 1.6, AtOnce = 1, Apart = 2.6, Dodges = 0.25, Springs = 0.7, Yields = 1.2, Calls = true };

    /// <summary>It sees you before anybody. Out comes the horn; and then it is anywhere but near you.</summary>
    public static readonly MannerKind GoblinRunt = new() { Eyes = true, From = 6.2, To = 8.0, Rounds = 0.8, MindFrom = 0.5, MindTo = 1.4, Looks = 0.35, Comes = 1, FirstFrom = 0.5, FirstTo = 0.9, Dodges = 0.4, Springs = 0.8, Yields = 1.5, Runs = 1.2 };

    /// <summary>It has been the strongest here for years, and wants everybody to see it: a cut, another on the heels of it, and a laugh. Hurt badly, it is beside itself.</summary>
    public static readonly MannerKind GoblinChief = new() { Eyes = true, From = 1.9, To = 3.1, Rounds = 0.85, MindFrom = 0.5, MindTo = 1.4, Looks = 0.3, Comes = 1.35, Weaves = 0.2, BacksFrom = 1.9, BacksTo = 2.8, FirstFrom = 0.4, FirstTo = 1.0,
        AtOnce = 1, Again = 2, AgainChance = 0.45, AgainWarns = 0.62, Dodges = 0.15, Wild = 0.34, Calls = true, Jeers = 0.3, Throng = 3 };
}
