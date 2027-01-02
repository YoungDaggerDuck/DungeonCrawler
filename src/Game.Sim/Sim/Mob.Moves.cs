// Which of the things it can do a creature is at (decision 0263; Mob.cs is the hub; Content's MoveKind says what one is, States/Repertoire.cs which is picked when). For one with a single blow or shot all of this is what its kind's line says.

using Game.Content;

namespace Game.Sim;

public sealed partial class Mob
{
    /// <summary>Which of its moves it means to do next, or is at; -1 until it has picked one.</summary>
    public int Move { get; internal set; } = -1;

    /// <summary>The last one it did; -1 for none yet.</summary>
    public int Before { get; internal set; } = -1;

    /// <summary>How often it has called others to its help.</summary>
    public int Mustered { get; internal set; }

    // The one it is at, or, before it has picked one, the first of them: that is what it comes near for.
    MoveKind? Its => Kind.Moves.Length == 0 ? null : Kind.Moves[Move < 0 || Move >= Kind.Moves.Length ? StandsAside ? FromAfar : 0 : Move];

    // The first of them it can do from where it stands aside.
    int FromAfar => Math.Max(0, Array.FindIndex(Kind.Moves, m => m.Shoots.Length > 0));

    /// <summary>The blow it is at, or means to strike with; nothing for one that shoots.</summary>
    public BlowKind? Blow => Blows.Named(Its is { } m ? m.Blow : Kind.Blow);

    /// <summary>True while it leaves the fighting to the others of its camp (CreatureKind.LetsOthers); worked out afresh each tick. And how it bears itself now.</summary>
    public bool StandsAside { get; internal set; }
    public MannerKind Manner => StandsAside && Kind.Aside is { } aside ? aside : Kind.Manner;

    /// <summary>True if what it means to do next is to be somewhere else at once.</summary>
    internal double Behind => Move >= 0 && Its is { } m ? m.Behind : 0;

    /// <summary>The shot it is at, or means to loose, by name; "" for none.</summary>
    public string Shoots => Its is { } m ? m.Shoots : Kind.Shoots;

    /// <summary>How near its target must be for it to try, in tiles.</summary>
    public double StrikesWithin => Its is { } m ? m.Within : Kind.StrikesWithin;
    public double ShootsWithin => Its is { } m ? m.Within : Kind.ShootsWithin;

    /// <summary>How long it rests after that, for how long it is dazed, and whether it may do it again at once.</summary>
    internal (double From, double To) Rests => Its is { RestsTo: > 0 } m ? (m.RestsFrom, m.RestsTo) : (Kind.RestsFrom, Kind.RestsTo);
    internal double DazedAfter => Its?.Dazes ?? 0;
    internal bool Once => Its is { Once: true };

    /// <summary>True for one that is striking on the heels of a blow, for the second time or the third.</summary>
    public bool OnItsHeels => State == MobState.Attack && Struck > 0;

    /// <summary>True while it goes round and round (BlowKind.Spins).</summary>
    public bool Whirls => State == MobState.Attack && !Strike.Landed && Blow is { Spins: > 0 } blow && StateTime >= blow.Windup;
}
