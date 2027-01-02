// A kind of blow: one line of the table in Blows.cs (engine guide §8.5). A blow is three times and a shape:
// it winds up, which is the warning the other side reads; it then lasts a while and lands a moment in; and at
// that moment its reach, a circle a little way in front of the one who strikes, hits everything hostile it touches.

namespace Game.Content;

public sealed record BlowKind
{
    public required string Name { get; init; }

    /// <summary>The sound it makes as it begins: a swing, a bite (a name in the client's sound library; "" for none).</summary>
    public string Sound { get; init; } = "";

    /// <summary>The sound of the warning, as the winding up begins, and of its landing; "" for none.</summary>
    public string Warns { get; init; } = "";
    public string Lands { get; init; } = "";

    /// <summary>Seconds of winding up before the blow begins.</summary>
    public double Windup { get; init; }

    /// <summary>Seconds from the blow's beginning to its landing.</summary>
    public double LandsAt { get; init; }

    /// <summary>Seconds the blow lasts, from its beginning: the one who strikes cannot turn until it is over.</summary>
    public double Lasts { get; init; } = 0.25;

    /// <summary>The reach: a circle of this radius, its middle this far in front. Both in tiles.</summary>
    public double Radius { get; init; } = 0.5;
    public double Ahead { get; init; } = 0.5;

    /// <summary>For a thrust: how far out it is felt, in tiles, all the way there from Ahead (decision 0196); a wall ends it. 0 for a blow that is one circle.</summary>
    public double Reaches { get; init; }

    /// <summary>For a sword's cut (decision 0244): how far out it is felt, in tiles, by everybody who stands before the one who strikes, nearly a quarter of the way round to either side: just where the blade is seen to go. 0 for a blow that is a circle or a thrust.</summary>
    public double Sweeps { get; init; }

    /// <summary>For a stroke of a sword: how its blade goes, which hits each it comes to as it gets to them, and nobody twice (decision 0246). Null for a blow that is felt by everybody at once, as it lands.</summary>
    public BladeWay? Blade { get; init; }

    /// <summary>How heavy what it is struck with is, from 0, a light blade, to 1: it is drawn back further, comes round a little slower, takes whoever swings it along, and stands still for longer as it meets somebody.</summary>
    public double Heft { get; init; }

    /// <summary>For how many ticks it stands still as it meets the first of them.</summary>
    public double Stops => 2 + Math.Round(3 * Heft);

    /// <summary>How far a stroke has got so many ticks after it began, in ticks, if it met somebody in one of them (`met`, or -1 if it has not): there it stands still for a moment, and all the rest of it comes that much later.</summary>
    public double Now(double tick, double met) => met < 0 || tick <= met ? tick : Math.Max(met, tick - Stops);

    /// <summary>A stroke that is one of a row (decision 0244): which follows if one goes on ("" after the last), how many went before it, and the name of the first, which is the one an item names.</summary>
    public string Then { get; init; } = "";
    public int InRow { get; init; }
    public string RowOf { get; init; } = "";

    /// <summary>How fast a step in is that goes with it, in art pixels a second as it begins; 0 for none.</summary>
    public double Steps { get; init; }

    /// <summary>How it is struck, and so how it is seen (decision 0196).</summary>
    public BlowStroke Stroke { get; init; }

    /// <summary>The harm it does to what it hits, before armour and chance.</summary>
    public double Harm { get; init; }

    /// <summary>How many times its harm it does to a creature that looks the other way (decision 0196). 1 for most.</summary>
    public double Behind { get; init; } = 1;

    /// <summary>The speed it throws its target back with, in art pixels a second.</summary>
    public double Push { get; init; } = 100;

    /// <summary>
    /// Seconds in the air for a blow that is a leap (decision 0114): the one who strikes goes, over this time, to where its
    /// target was as it left the ground, and the blow lands as it does. 0 for a blow struck where it stands.
    /// </summary>
    public double Leaps { get; init; }

    /// <summary>For one that flies and lets itself fall (decision 0256): how fast it gets itself over whoever it is after while it makes ready, in art pixels a second; it falls where it is then. 0 for a leap from where one stands.</summary>
    public double Hovers { get; init; }

    /// <summary>
    /// How far a leap or a run leads one who walks on, as a share of the way they go until it is there: 0 is where they were, 1 where they will be. It is reckoned anew each time, somewhere between these two (decision 0171).
    /// </summary>
    public double Leads { get; init; }
    public double LeadsTo { get; init; }

    /// <summary>True for a blow that hits all round, what is behind the striker too.</summary>
    public bool Round { get; init; }

    /// <summary>True for a blow that takes the player in and holds them (Game.Sim's Hold), its harm done at each squeeze.</summary>
    public bool Swallows { get; init; }

    /// <summary>True for a heavy one, struck with something in hand: whoever it meets while they make ready to strike loses that blow (the owner, decision 0171), unless they are too heavy themselves (CreatureKind.Steady). Nothing that is shot does it.</summary>
    public bool Breaks { get; init; }

    /// <summary>True for a blow the one who strikes does not outlive.</summary>
    public bool Ends { get; init; }

    /// <summary>True for a pick's: it cracks what is brittle (CreatureKind.Brittle).</summary>
    public bool Cracks { get; init; }

    /// <summary>For a run: for how long its striker does not know where it is when it has run into rock, in seconds (decision 0265).</summary>
    public double Stuns { get; init; }

    /// <summary>
    /// For a blow that is a run (decision 0170; Game.Sim's Charge): how long it runs at the most, in seconds, and how fast, in art pixels a second. It goes straight on, and hits the first it meets; a wall ends it too. 0 for a blow struck where it stands. Lands is then the sound of the wall, and Lasts how long the one
    /// who ran must stand and get its breath back.
    /// </summary>
    public double Runs { get; init; }
    public double RunsAt { get; init; }

    /// <summary>True for a heavy one that says when: a glint runs over the blade in the moment from which it can no longer be turned. Whoever steps aside then is missed (decision 0263).</summary>
    public bool Glints { get; init; }

    /// <summary>
    /// For a blow that is a whirl (decision 0263; Game.Sim's Whirl): how long the one who strikes goes round and round, in seconds, how fast it gets about meanwhile, in art pixels a second, how often it is felt all round, and how fast it can change its way: whoever steps aside in time
    /// is passed. 0 for a blow that is over at once.
    /// </summary>
    public double Spins { get; init; }
    public double SpinsAt { get; init; } = 70;
    public double SpinsEvery { get; init; } = 0.22;
    public double Steers { get; init; } = 2.4;

    /// <summary>How far past where it went for it runs if it has met nobody, in tiles; 0 for one that runs for as long as its breath lasts.</summary>
    public double Past { get; init; }

    /// <summary>True for a run that does not stop at whom it meets, but goes through them (decision 0274): each once.</summary>
    public bool Through { get; init; }

    /// <summary>How long before it goes it has made up its mind where to, in seconds: from then on whoever steps aside is missed.</summary>
    public double SetFor { get; init; } = 0.16;

    /// <summary>True for a run that leaves the ground burning behind it, or a blow that leaves it burning all round (decision 0171); and for how long, in seconds.</summary>
    public bool Burns { get; init; }
    public double BurnsFor { get; init; } = 2.6;

    /// <summary>
    /// For one that strikes from its feet (decision 0256; the owner, 31 December 2026: "Seems like the hit and face the wrong ways too often?"): how much of its pace it keeps towards them while it makes ready. It turns after them all the while, until SetFor before it strikes.
    /// </summary>
    public double Presses { get; init; }

    /// <summary>What it leaves in the player when it meets them, and for how many seconds (decision 0256): they burn, or are poisoned, or slow.</summary>
    public Ailment Ails { get; init; }
    public double AilsFor { get; init; }

    /// <summary>What hangs about the one who strikes once it has landed, by name (CloudKinds.cs; decision 0266); "" for nothing. Such a blow with no harm of its own touches nobody.</summary>
    public string Clouds { get; init; } = "";

    /// <summary>True for one that comes down from above on the place where whoever it is after was, as it made up its mind (States/Thunder.cs, decision 0269): a ring on the ground says where.</summary>
    public bool Above { get; init; }

    /// <summary>What a sword does that there is only one of, done by a creature (Feat.cs): what goes on from its blow over the ground, by itself.</summary>
    public Feat Drives { get; init; }

    /// <summary>How much life the one who strikes gets for each bit of it that is taken (decision 0275): 0 for most.</summary>
    public double Drains { get; init; }

    /// <summary>
    /// For a blow that goes on for as long as it has hold of somebody (decision 0275; Game.Sim's Reap), by a thread: for how long at the most, in seconds, how often it takes something of them, and how fast it draws them in, in art
    /// pixels a second. The thread needs Throws seconds to get there, goes as far as the blow's Radius, and once it is in them parts at Stretches tiles. Any blow makes whoever holds it let go. 0 for a blow that is over at once.
    /// </summary>
    public double Reaps { get; init; }
    public double Throws { get; init; } = 0.16;
    public double Stretches { get; init; }
    public double ReapsEvery { get; init; } = 0.3;
    public double Draws { get; init; }

    /// <summary>True for a net's: it harms nobody, and whoever of Netted.cs it comes to is in the bag (decision 0270).</summary>
    public bool Nets { get; init; }

    /// <summary>For how many seconds it ties up the legs of whoever it meets, as a silk arrow does (decision 0283).</summary>
    public double Binds { get; init; }

    /// <summary>For how long whom it hits goes on hurting from the poison of it, in seconds (Mob.Venomed); for how long they lie there; and whether neither armour nor a shield nor a shell is anything to it (decision 0284).</summary>
    public double Venom { get; init; }
    public double Floors { get; init; }
    public bool Cleaves { get; init; }

    /// <summary>The speed the one who strikes is thrown forward with as the blow begins.</summary>
    public double Lunge { get; init; }
}
