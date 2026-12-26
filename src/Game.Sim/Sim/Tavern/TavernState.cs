// The Sleepy Mole as it stands (decision 0141): who has a bed there and for how long, who is there just now, and what of it the player has a part in. There is one in a world, made when somebody first comes to it.
// It is saved (Saves/TavernJson.cs) and hashed (Tavern.Mixed): a new field goes into both.

using Engine;
using Game.Content;

namespace Game.Sim;

public sealed class TavernState
{
    /// <summary>The north-west corner of its hollow, in tiles: every place in AmberhollowPlan is counted from there.</summary>
    public required int X { get; init; }
    public required int Y { get; init; }

    /// <summary>How many seconds of the calendar were slept away, or sat away by the fire, beside those that were played.</summary>
    public double Slept { get; set; }

    /// <summary>What decides everything there that chance decides: its own, so that nobody's luck elsewhere turns on what is ordered at a bar.</summary>
    public required Mulberry32 Chance { get; init; }

    /// <summary>A number of this world's own, by which it is settled who comes on which evening and when: the same however often it is asked.</summary>
    public required uint Seed { get; init; }

    /// <summary>The last noon at which beds were let (the first day's is 0; Never before any was), and every bed that is taken or spoken for.</summary>
    public int Day { get; set; } = Never;
    public const int Never = -9;
    public List<Stay> Stays { get; } = [];

    /// <summary>Whoever is there now, while the player is near enough to see any of them.</summary>
    public List<Guest> People { get; } = [];

    /// <summary>True while Ebbe plays; and how long this song has lasted, or this rest between two.</summary>
    public bool Plays { get; set; }
    public double PlaysFor { get; set; }

    /// <summary>The player's own part in it: where they sit, what they have ordered, whom they talk with.</summary>
    public TavernVisit You { get; init; } = new();

    /// <summary>Whose things lie on each of the stalls in the yard; nobody's while it is bare.</summary>
    public Folk[] Stalls { get; } = new Folk[Tavern.StallCount];

    /// <summary>What those who trade have with them this time, as far as the player has looked at it.</summary>
    public List<TavernShelf> Shelves { get; } = [];

    /// <summary>The notes on the board, and those the player has taken on (decision 0147); and the last morning new ones were pinned up, the first day's being 0.</summary>
    public List<TavernNote> Notes { get; } = [];
    public int Pinned { get; set; } = Never;

    /// <summary>How many ticks go by yet until the notes of this morning hang (Tavern.PinsAfter): 0 while none are due.</summary>
    public int PinsIn { get; set; }

    // What is between the player and each of them, made when they first talk.
    readonly TavernTie?[] ties = new TavernTie?[Enum.GetValues<Folk>().Length];

    /// <summary>What is between the player and somebody; made as it is asked for.</summary>
    public TavernTie TieOf(Folk who) => ties[(int)who] ??= new TavernTie();

    /// <summary>The same, or nothing if they have never talked.</summary>
    public TavernTie? Tie(Folk who) => ties[(int)who];

    /// <summary>When the Stranger is back at his table, in hours since the first midnight; 0 while he has never been away. And until when he still sits there after a fight he has lost, and wants no other.</summary>
    public double StrangerBack { get; set; }
    public double StrangerStays { get; set; }

    /// <summary>How many times he has been beaten (decision 0149); whether he has given his cloak away; after how many of those he has last spoken of a place, and which of them is next.</summary>
    public int Dared { get; set; }
    public bool Cloaked { get; set; }
    public int Hinted { get; set; }
    public int HintedOf { get; set; }

    /// <summary>True while the player lies where the Stranger has left them: they will wake upstairs.</summary>
    public bool Carried { get; set; }
}
