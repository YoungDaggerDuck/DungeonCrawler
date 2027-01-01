// How a creature bears itself in a fight, between its blows (decision 0171; the owner, 27 December 2026: "they shouldn't necessarily just run towards player - they will all end up in a big clump on top of each other! Need more randomness in terms of circling, how far back they go between attacks ... Much more engaging fights with personalities by enemy!"). A creature's line
// names one (Creatures.cs); each is written down, with who it is, in Manners.cs. What comes of it is Game.Sim's Chase and Ploys. Of every two numbers one is drawn between them each time, so that no two goes are alike.

namespace Game.Content;

public sealed record MannerKind
{
    /// <summary>True for one that never takes its eyes off them, whichever way it goes: it goes round them sideways (decision 0256). Whoever does has pictures from six sides, so that it is seen to: to either side half toward us, and half from behind (decision 0261).</summary>
    public bool Eyes { get; init; }

    /// <summary>How likely it is, once it has hit somebody and got away, to stand there for a moment and laugh (decision 0257): it can do nothing then, and it is worth going after it.</summary>
    public double Jeers { get; init; }

    /// <summary>False for one that has none: it comes straight on, and strikes as soon as it can.</summary>
    public bool Thinks { get; init; } = true;

    /// <summary>How far off whoever it is after it keeps while it waits for its next blow, in tiles.</summary>
    public double From { get; init; } = 1.8;
    public double To { get; init; } = 2.8;

    /// <summary>How fast it goes round them meanwhile, as a share of its speed; 0 for one that goes round nobody.</summary>
    public double Rounds { get; init; } = 0.8;

    /// <summary>How long it goes round one way, in seconds, before it changes its mind: how far off, how long, and whether the other way; and the chance that it stands and looks at them for a moment instead.</summary>
    public double MindFrom { get; init; } = 0.7;
    public double MindTo { get; init; } = 1.8;
    public double Looks { get; init; } = 0.2;

    /// <summary>How fast it comes in to strike, as a share of its speed, and how much it weaves as it does: 0 is straight on, 1 as much aside as on.</summary>
    public double Comes { get; init; } = 1.25;
    public double Weaves { get; init; }

    /// <summary>How far from them it goes after its blow, in tiles, and how fast; 0 for one that stays where it is. And whether it turns tail to do it, or goes backwards with its eyes on them.</summary>
    public double BacksFrom { get; init; }
    public double BacksTo { get; init; }
    public double Backs { get; init; } = 0.95;
    public bool TurnsTail { get; init; }

    /// <summary>How long it waits before its first blow once it has come near whoever it has noticed, in seconds.</summary>
    public double FirstFrom { get; init; }
    public double FirstTo { get; init; }

    /// <summary>How many of its kind may be at a blow at once: the others wait for their turn. (Of all kinds together there are never more than Crowd.Together.)</summary>
    public int AtOnce { get; init; } = 2;

    /// <summary>For one that takes heart in numbers (decision 0263): with so many of its own folk after somebody together, one more of them may be at a blow at once. 0 for one to whom that is all the same.</summary>
    public int Throng { get; init; }

    /// <summary>How far apart they keep from each other while they wait, in tiles: so they spread round whoever they are after.</summary>
    public double Apart { get; init; } = 1.7;

    /// <summary>The chance, each time it changes its mind, that it goes round to where there is most room, so that they surround whoever they are after; otherwise it goes whichever way it likes.</summary>
    public double Spreads { get; init; } = 0.85;

    /// <summary>The chance that it only pretends: it comes at them, thinks better of it just out of reach, and is off again.</summary>
    public double Feints { get; init; }

    /// <summary>How much sooner it is ready again with somebody nearer than it likes: 1 is twice as soon. So whoever walks up to one is struck, and does not drive it before them.</summary>
    public double Bristles { get; init; } = 0.8;

    /// <summary>How fast it gives ground to somebody who walks up to it while it waits, as a share of its speed.</summary>
    public double Yields { get; init; } = 0.7;

    /// <summary>True for one of a pack that goes for whoever has their back to it.</summary>
    public bool FromBehind { get; init; }

    /// <summary>How many more blows it may strike on the heels of one, the chance of each, and whether only if it has missed.</summary>
    public int Again { get; init; }
    public double AgainChance { get; init; } = 0.5;

    /// <summary>And for how much of the time it warns when it strikes on the heels of a blow: half of it for most (decision 0263: the great ones say so for longer).</summary>
    public double AgainWarns { get; init; } = 0.5;
    public bool AgainIfMissed { get; init; }

    /// <summary>The share of its health under which it is beside itself: it goes faster, waits less, and strikes once more on the heels of a blow. 0 for one that keeps its head.</summary>
    public double Wild { get; init; }

    /// <summary>The chance that it springs aside as somebody near swings something at it. It may be struck all the same.</summary>
    public double Dodges { get; init; }

    /// <summary>What it does once it has been struck and has come to itself: the chance that it springs back out of reach, and the chance that it strikes back at once. Otherwise it goes on with what it was at.</summary>
    public double Springs { get; init; }
    public double Answers { get; init; }

    /// <summary>For how long it runs off when it is struck and does neither, about, in seconds; and so do all of its kind near as one of them falls. 0 for one that stands.</summary>
    public double Scatters { get; init; }

    /// <summary>How fast it goes with its tail turned, as a share of its speed.</summary>
    public double Runs { get; init; } = 1.9;

    /// <summary>True for one of a pack: as one of them notices somebody, so do the others near it.</summary>
    public bool Calls { get; init; }

    /// <summary>After how many blows taken it shuts itself up in its shell, for how long, with what sound; nothing gets through to it then but a fifth of what strikes it. And the blow it opens again with, by name. 0 for one with no such shell.</summary>
    public int ShutsAfter { get; init; }
    public double ShutsFor { get; init; } = 1.5;
    public string Shuts { get; init; } = "";
    public string Opens { get; init; } = "";

    /// <summary>For one that is a cloak with nobody in it (CreatureKind.Sinks): after how many blows taken it lets go of itself at once, and is behind whoever struck it (decision 0274); 0 for one that only does so when it likes.</summary>
    public int SlipsAfter { get; init; }

    /// <summary>True for one that lies in wait: if its blow met nobody it goes off and lies down again somewhere else.</summary>
    public bool Slinks { get; init; }

    /// <summary>True for one that makes off while what it shot is out, since it sees nothing until it comes home.</summary>
    public bool FleesBlind { get; init; }
}
