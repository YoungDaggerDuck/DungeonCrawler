// Who each of them is in a fight (decision 0171): the manners of the beasts and the slimes, one to a creature. The words are the design; the numbers beside them are how it is done, and the owner's to judge by feel. What each number means is MannerKind.cs's.

namespace Game.Content;

public static partial class Manners
{
    /// <summary>None: straight on, and strike. The queen of the petal slimes, who has no need of any.</summary>
    public static readonly MannerKind None = new() { Thinks = false };

    // ---- Mossdeep's backs

    /// <summary>Stubborn. It goes round close by with its eyes on you, rears up, throws itself at you, and gives a little ground. Struck, it springs back, or bites straight back. Hurt, it only gets angrier: it goes faster, and bites twice.</summary>
    public static readonly MannerKind Mossback = new() { From = 1.9, To = 3.0, Rounds = 0.8, Looks = 0.25, Comes = 1.3, Weaves = 0.25, BacksFrom = 1.9, BacksTo = 2.9, FirstFrom = 0.3, FirstTo = 1.1, Dodges = 0.12, Springs = 0.5, Answers = 0.3, Wild = 0.4, Feints = 0.12, Yields = 0.4, Bristles = 1.2 };

    /// <summary>It gives no ground and goes round nobody: it comes on, slow and straight. Struck three times it shuts itself up, a stone again, and nothing gets through; then it bursts open, and whoever stands beside it is thrown.</summary>
    public static readonly MannerKind Stoneback = new() { From = 1.1, To = 1.2, Rounds = 0, Looks = 0, Comes = 1, ShutsAfter = 3, ShutsFor = 1.5, Shuts = "back.shuts", Opens = "shell-burst" };

    /// <summary>Cowards, and a pack. They ring you in, well apart, and dart in one at a time when it is their turn, nip, turn tail and are off; as often as not they only pretend. One that is struck runs; as one of them falls all of them do.</summary>
    public static readonly MannerKind Plateback = new() { From = 2.6, To = 4.0, Rounds = 1.05, MindFrom = 0.6, MindTo = 1.6, Looks = 0.15, Comes = 1.35, Weaves = 0.5, BacksFrom = 2.7, BacksTo = 3.8, Backs = 1.25, TurnsTail = true,
        FirstFrom = 0.4, FirstTo = 1.8, AtOnce = 1, Apart = 2.3, Dodges = 0.3, Scatters = 0.8, Calls = true, Spreads = 1, Feints = 0.15, Yields = 1, Bristles = 0.4, FromBehind = true };

    /// <summary>It paces far out, stops, looks you over, and charges. If it has missed it may wheel round and charge again on the spot; then it is out of breath. Hurt, it always does.</summary>
    public static readonly MannerKind Hornback = new() { From = 3.6, To = 5.2, Rounds = 0.9, Looks = 0.3, Comes = 1.1, BacksFrom = 3.6, BacksTo = 4.8, Backs = 1.15, TurnsTail = true, FirstFrom = 0.5, FirstTo = 1.3, AtOnce = 1, Apart = 2.6, Again = 1, AgainChance = 0.45, AgainIfMissed = true, Answers = 0.35, Wild = 0.45, Yields = 1 };

    // ---- and the Cinderways': the same four, wilder

    /// <summary>Hot-headed: closer in, sooner back, and as often as not it bites twice.</summary>
    public static readonly MannerKind Cinderback = new() { From = 1.6, To = 3.0, Rounds = 0.75, Looks = 0.15, Comes = 1.35, Weaves = 0.2, BacksFrom = 1.5, BacksTo = 3.1, FirstFrom = 0.2, FirstTo = 0.8, Again = 1, AgainChance = 0.55, Dodges = 0.12, Springs = 0.3, Answers = 0.5, Wild = 0.5, Yields = 0.3, Bristles = 1.5 };

    /// <summary>As the stoneback; and it bursts open in flames.</summary>
    public static readonly MannerKind Oreback = Stoneback with { ShutsAfter = 4, ShutsFor = 1.4 };
    public static readonly MannerKind Slagback = Stoneback with { ShutsFor = 1.35, Opens = "slag-burst" };

    /// <summary>A pack that has lost its fear: two dart in at once, from two sides, and leave little fires behind them. Struck, one still runs.</summary>
    public static readonly MannerKind Emberback = Plateback with { From = 2.3, To = 3.5, Rounds = 1.1, AtOnce = 2, Answers = 0.35, Scatters = 0.6, FirstTo = 1.2, Feints = 0.1 };

    /// <summary>It does not know when to stop: it charges, wheels and charges again, up to three times, criss-cross, and the ground burns wherever it has been.</summary>
    public static readonly MannerKind Scorchback = Hornback with { Looks = 0.2, Again = 2, AgainChance = 0.65, Answers = 0.5, Wild = 0.5 };

    // ---- the slimes

    /// <summary>Playful. It zigzags up, sits there and wobbles at you, comes at you and thinks better of it, leaps, and bounces off again.</summary>
    public static readonly MannerKind MossSlime = new() { From = 2.0, To = 3.2, Rounds = 0.7, Looks = 0.35, Comes = 1.15, Weaves = 0.8, BacksFrom = 2.2, BacksTo = 3.2, Backs = 1.1, FirstFrom = 0.2, FirstTo = 1.0, Dodges = 0.35, Springs = 0.6, Answers = 0.2, Feints = 0.2 };

    /// <summary>Pushy: hardly gives way, and often leaps twice.</summary>
    public static readonly MannerKind PetalSlime = new() { From = 1.5, To = 2.3, Rounds = 0.5, Looks = 0.1, Comes = 1.2, BacksFrom = 1.5, BacksTo = 2.1, FirstFrom = 0.1, FirstTo = 0.6, Again = 1, AgainChance = 0.5, Springs = 0.3, Answers = 0.4, Yields = 0.4, Bristles = 1.2 };

    /// <summary>What is left of it: two that go round you opposite ways and take turns.</summary>
    public static readonly MannerKind SmallPetalSlime = new() { From = 1.5, To = 3.0, Rounds = 1.05, Looks = 0.1, Comes = 1.2, Weaves = 0.4, BacksFrom = 1.5, BacksTo = 3.2, Backs = 1.1, AtOnce = 1, Apart = 2.6, Dodges = 0.25, Springs = 0.6, Spreads = 1, Feints = 0.25 };

    /// <summary>It lies in wait. If you were quicker, it slinks off and lies in wait again somewhere else.</summary>
    public static readonly MannerKind PuddleSlime = new() { From = 1.2, To = 1.6, Rounds = 0, Looks = 0, Comes = 1.2, Slinks = true };

    /// <summary>It hops round you first and sets the ground alight about you; then it comes in to go off.</summary>
    public static readonly MannerKind EmberSlime = new() { From = 2.2, To = 3.0, Rounds = 1.2, MindFrom = 1.4, MindTo = 2.8, Looks = 0, Comes = 1.4, FirstFrom = 2.2, FirstTo = 4.2, AtOnce = 1, Dodges = 0.15, Springs = 0.3, Answers = 0.35 };

    /// <summary>It would rather not be near you. It keeps well off, spits its skull, and makes off until it has it back.</summary>
    public static readonly MannerKind BoneSlime = new() { From = 3.8, To = 5.4, Rounds = 0.7, Looks = 0.2, Comes = 1, FirstFrom = 0.3, FirstTo = 1.0, Dodges = 0.3, Springs = 0.7, FleesBlind = true, Yields = 1 };

    // ---- the raven thieves (decision 0216)

    /// <summary>They work together. They ring you in, well apart, and look for your back; one darts in, sticks you, has a hand in your pocket, turns tail and is off with what it found.</summary>
    public static readonly MannerKind RavenThief = new() { Eyes = true, From = 2.2, To = 3.6, Rounds = 1.0, MindFrom = 0.6, MindTo = 1.5, Looks = 0.2, Comes = 1.35, Weaves = 0.35, BacksFrom = 2.7, BacksTo = 3.9, Backs = 1.2, TurnsTail = true,
        FirstFrom = 0.3, FirstTo = 1.1, AtOnce = 2, Throng = 4, Apart = 2.2, Dodges = 0.3, Springs = 0.5, Answers = 0.2, Spreads = 1, Feints = 0.15, FromBehind = true };

    /// <summary>It would rather have somebody between you and it. It keeps well off, stands still to shoot, and gives ground as soon as you come.</summary>
    public static readonly MannerKind RavenBowman = new() { Eyes = true, From = 4.4, To = 6.6, Rounds = 0.6, Looks = 0.3, Comes = 1, FirstFrom = 0.4, FirstTo = 1.2, AtOnce = 1, Apart = 2.6, Dodges = 0.2, Springs = 0.6, Yields = 1.1 };

    /// <summary>Slow, and sure. It walks up to you, lifts its club over its head, and wherever it comes down you should not be. Nothing puts it off.</summary>
    public static readonly MannerKind RavenBrute = new() { Eyes = true, From = 1.6, To = 2.2, Rounds = 0.3, Looks = 0.15, Comes = 1.3, FirstFrom = 0.4, FirstTo = 0.9, AtOnce = 1, Yields = 0, Bristles = 1.2, Wild = 0.35 };

    /// <summary>It fences. It circles with its point toward you, comes in with a cut, and often with two more on the heels of it; swing at it, and as likely as not it is not there any more.</summary>
    public static readonly MannerKind RavenCaptain = new() { Eyes = true, From = 2.0, To = 3.2, Rounds = 0.9, MindFrom = 0.5, MindTo = 1.3, Looks = 0.3, Comes = 1.3, Weaves = 0.2, BacksFrom = 1.9, BacksTo = 2.9, FirstFrom = 0.5, FirstTo = 1.1,
        AtOnce = 1, Again = 2, AgainChance = 0.55, AgainWarns = 0.60, Dodges = 0.35, Springs = 0.5, Answers = 0.5, Wild = 0.35 };

    /// <summary>For as long as others do it for it (decision 0264): it stands well off with its head on one side and watches, and now and then throws something in.</summary>
    public static readonly MannerKind RavenCaptainAside = new() { Eyes = true, From = 4.8, To = 6.6, Rounds = 0.6, MindFrom = 0.8, MindTo = 1.9, Looks = 0.5, Comes = 1, FirstFrom = 0.9, FirstTo = 1.8, AtOnce = 1, Apart = 2.8, Dodges = 0.5, Springs = 0.6, Yields = 1.2 };
}
