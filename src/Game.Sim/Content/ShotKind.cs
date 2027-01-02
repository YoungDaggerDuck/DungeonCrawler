// A kind of shot: one line of the table in Shots.cs (engine guide §8.5). A shot is a thing of its own: it
// flies straight at a speed for a time, and what it does on meeting something is in its numbers.

namespace Game.Content;

public sealed record ShotKind
{
    public required string Name { get; init; }

    /// <summary>The sound of loosing it, and of its landing on a wall (names in the client's sound library).</summary>
    public string Sound { get; init; } = "";
    public string Lands { get; init; } = "";

    /// <summary>Tiles a second.</summary>
    public double Speed { get; init; } = 15;

    /// <summary>Seconds it flies. Its range is its speed times this.</summary>
    public double Life { get; init; } = 0.8;

    /// <summary>The radius of the circle that is swept along its path, in art pixels.</summary>
    public double Radius { get; init; } = 2;

    public double Harm { get; init; }

    /// <summary>True for what a wand looses: it is magic, and no thing that is shot (GemRings.cs).</summary>
    public bool Magic { get; init; }

    /// <summary>The speed it throws what it hits back with, in art pixels a second.</summary>
    public double Push { get; init; } = 80;

    /// <summary>True if it goes on through a creature it has hit.</summary>
    public bool Pierces { get; init; }

    /// <summary>
    /// True if it comes back to the one who loosed it (decision 0114): half its life out, or at the first wall, it turns and
    /// makes for them, and may hit on its way home what it hit on its way out.
    /// </summary>
    public bool Returns { get; init; }

    /// <summary>For one that comes back, on a line (decision 0168): true if it turns as it hits a creature and brings it along, and whatever lies on its way with it.</summary>
    public bool Reels { get; init; }

    /// <summary>How well whoever shoots it reckons with the way they are going: 0 for where they are, 1 for where they will be once it is there (decision 0256). For creatures alone: the player aims for themselves.</summary>
    public double Leads { get; init; }

    /// <summary>What it leaves in the player when it meets them, and for how many seconds (decision 0256).</summary>
    public Ailment Ails { get; init; }
    public double AilsFor { get; init; }

    // ---- What a wand throws (decision 0124): it goes through the air in leaps, over whatever is low, and does what it does where it comes down. ----

    /// <summary>How many leaps it makes; 0 for a shot that flies straight. In the air it passes over everything but walls.</summary>
    public int Leaps { get; init; }

    /// <summary>How far one leap goes, in tiles. One that goes where it is aimed (Aimed) goes no further than this.</summary>
    public double Leap { get; init; }

    /// <summary>True if it comes down where the player points, when that is nearer than a whole leap.</summary>
    public bool Aimed { get; init; }

    /// <summary>How high the top of a leap is, in art pixels: for the picture alone.</summary>
    public double High { get; init; }

    /// <summary>How far round the place it comes down everything hostile is hit, in tiles, and pushed away from it; for one that flies straight, round the place where it ends.</summary>
    public double Burst { get; init; }

    /// <summary>Seconds what is hit there is held where it stands.</summary>
    public double Holds { get; init; }

    /// <summary>The sound of its coming down.</summary>
    public string Bursts { get; init; } = "";

    /// <summary>How many times it may turn off a wall or a creature before the next meeting ends it.</summary>
    public int Bounces { get; init; }

    /// <summary>How many fly at once, and how far apart, as a share of the way they go: a fan of small balls (decision 0168). Each does its own harm, and none gives a moment of safety from the next.</summary>
    public int Many { get; init; } = 1;
    public double Fan { get; init; }

    /// <summary>Of two that are loosed the second goes the other way (decision 0283).</summary>
    public bool BothWays { get; init; }

    // ---- What is thrown and lobbed out of the lands' chests (decision 0236) ----

    /// <summary>For how long leaves cling to a creature it hits, in seconds; and what comes of it if it hits one that has them already: how far about it they fly as it sheds them all at once, in tiles, and how hard (decision 0237).</summary>
    public double Clings { get; init; }
    public double Sheds { get; init; }
    public double ShedsHarm { get; init; }

    /// <summary>For one that lies where it comes down and bursts there: after how many seconds, and how far round it breaks rock, what stands about and whoever is near, in tiles (Sim/Kit). 0 for what has no fuse.</summary>
    public double Fuse { get; init; }
    public double Blasts { get; init; }

    /// <summary>How far round the place it comes down the floor burns, in tiles, and for how many seconds.</summary>
    public double Burns { get; init; }
    public double BurnsFor { get; init; }

    /// <summary>The sound of a creature making ready to loose it.</summary>
    public string Readies { get; init; } = "";

    /// <summary>What lies or hangs where it comes down, by name (CloudKinds.cs; decision 0266); "" for nothing.</summary>
    public string Clouds { get; init; } = "";

    /// <summary>The tile it is where it comes down, by name: what sticks where it was thrown. "" for all else.</summary>
    public string Sets { get; init; } = "";

    /// <summary>The item that lies where it ended, by name: what one can pick up and throw again. "" for all else.</summary>
    public string Litters { get; init; } = "";

    /// <summary>And one time in how many it does: an arrow breaks oftener than not.</summary>
    public int LittersOneIn { get; init; } = 1;

    // ---- What the five shooters there is only one of loose (decision 0247) ----

    /// <summary>For a bolt that carries whoever it meets along with it (Flight.Nails.cs): for how many seconds it nails them to the rock it brings them to, how far it carries them at the most, in tiles, and how hard they are hit as they come against it.</summary>
    public double Nails { get; init; }
    public double Carries { get; init; }
    public double Against { get; init; }

    /// <summary>For one that goes on from whom it hits to the next, and off walls (Flight.Skips.cs): how many times, and how far off the next may be, in tiles. After the last it goes home (Returns), over everything.</summary>
    public int Skips { get; init; }
    public double SkipsFar { get; init; }

    /// <summary>For one with silk on it: for how many seconds whoever it hits has that round their legs, and can only crawl (Mob.BoundFor).</summary>
    public double Binds { get; init; }

    /// <summary>For one with cold in it: for how many seconds whoever it hits goes slower (Mob.ChilledFor, decision 0282).</summary>
    public double Chills { get; init; }

    /// <summary>What it is in truth, by luck, each time it is loosed: one of these, by name; none for what is itself (decision 0284).</summary>
    public string[] OneOf { get; init; } = [];

    /// <summary>For one that goes on through whom it meets: after how many of them it is spent; 0 for never (decision 0284).</summary>
    public int Most { get; init; }

    /// <summary>To how many others lightning leaps from whom it hits, how near they must be, in tiles, and how much of its harm they have (decision 0284).</summary>
    public int Arcs { get; init; }
    public double ArcsFar { get; init; }
    public double ArcsHarm { get; init; }

    /// <summary>For one that comes back: how hard it throws whom it meets on its way home, if otherwise than on its way out: towards whoever threw it. And whether it is on a chain, which is seen (decision 0284).</summary>
    public double PushHome { get; init; }
    public bool Chained { get; init; }

    /// <summary>For one that leaps: it goes over rock as well, and comes down behind it (decision 0285).</summary>
    public bool Over { get; init; }

    /// <summary>For two at once that come back: how fast each turns in again from its own side on its way out, in radians a second (decision 0285).</summary>
    public double Bends { get; init; }

    /// <summary>For several at once: how much slower each is than the one before it, as a share, so that they come one behind another (decision 0285).</summary>
    public double Trails { get; init; }

    /// <summary>True for one that brings along whatever lies loose near its way home (decision 0285).</summary>
    public bool Gathers { get; init; }

    /// <summary>What it bursts into where it hits somebody, by name, on along its way: as many of it as that one's own line says; not at whom it has hit (decision 0285).</summary>
    public string Splinters { get; init; } = "";

    /// <summary>For how long whoever it hits lies on the ground, and for how long poison goes on in them, in seconds (decision 0285).</summary>
    public double Floors { get; init; }
    public double Venom { get; init; }

    /// <summary>True for a thread: the player, if it meets them, is drawn in to whoever cast it (Player.Drawn.cs, decision 0268).</summary>
    public bool Hauls { get; init; }

    /// <summary>For one that comes home (Returns): how much harder it hits on its way back; 1 for as hard.</summary>
    public double HomeHarder { get; init; } = 1;

    // ---- What flies from a sword there is only one of (decision 0238) ----

    /// <summary>True for what a blade throws: it hits as whoever strikes with it does (their melee), and not as an archer.</summary>
    public bool OfABlade { get; init; }

    /// <summary>For one that finds whom it is for by itself: how fast it turns to them, in radians a second. 0 for what flies straight.</summary>
    public double Seeks { get; init; }

    /// <summary>For one that goes on through whom it hits and comes round again: after how many seconds it may hit them once more. 0 for what hits a thing once.</summary>
    public double Again { get; init; }
}
