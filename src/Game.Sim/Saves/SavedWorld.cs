// What a world's small state file says (WorldJson.cs), read: the world's seed and story, the session's
// clocks, numbers and random state, which chunks were in the world, and the player, creatures and drops
// that were in it, made but not yet put into a session (SavedGame.cs does that).

using Engine.Platform;
using Game.Gen;
using Game.Sim;

namespace Game.Saves;

public sealed record SavedWorld
{
    /// <summary>The number of the save that wrote it. Region files from a later save are not trusted with it.</summary>
    public int Save { get; init; }

    public int Seed { get; init; }

    /// <summary>The world's plan, made again from its seed.</summary>
    public required Plan Plan { get; init; }

    /// <summary>The version of generation the world was begun with, and when (UTC, ISO 8601). For the player to read.</summary>
    public int BegunWith { get; init; }
    public string Begun { get; init; } = "";

    /// <summary>Seconds played, and ticks stepped.</summary>
    public double Clock { get; init; }
    public long Tick { get; init; }

    /// <summary>Seconds still to pass at once (/time pass): 0 in a save from before the console.</summary>
    public double Passing { get; init; }

    /// <summary>The session's random source as it stood.</summary>
    public uint Random { get; init; }

    /// <summary>The numbers the next creature, drop and shot will have.</summary>
    public int NextMob { get; init; } = 1;
    public int NextDrop { get; init; } = 1;
    public int NextShot { get; init; } = 1;

    /// <summary>The chunks that were in the world, by place. They come back from the region files.</summary>
    public IReadOnlyList<(int X, int Y)> Loaded { get; init; } = [];

    public PlayerState Player { get; init; }

    /// <summary>Where the player wakes after dying.</summary>
    public (double X, double Y) Wake { get; init; }

    /// <summary>The creatures and drops that were in the world, in the order they were stepped.</summary>
    public List<Mob> Mobs { get; init; } = [];
    public List<Drop> Drops { get; init; } = [];

    /// <summary>The fight with a waking stone, if one was awake (decision 0122).</summary>
    public WakingState? Waking { get; init; }

    /// <summary>The whale of a Starwell, if somebody was there (decision 0125).</summary>
    public WellState? Starwell { get; init; }

    /// <summary>The keepers' house, if somebody was there (decision 0126).</summary>
    public HouseState? Keepers { get; init; }

    /// <summary>The Blushgrove, if somebody has been there (decision 0137), and what was being given to the player (decision 0138).</summary>
    public GroveState? Grove { get; init; }

    /// <summary>The line in the water, if one is out, and what has been caught (decision 0157).</summary>
    public SavedAngling Angling { get; init; } = SavedAngling.None;

    /// <summary>What has been caught with a net: a page of Linnea's book each, how many, and whether she has drawn it (decision 0270).</summary>
    public IReadOnlyList<(int Page, int Count, bool Drawn)> Netted { get; init; } = [];

    /// <summary>The flowers of the green book that are out in the world (decision 0158).</summary>
    public IReadOnlyList<FlowerState> Flowers { get; init; } = [];

    /// <summary>What the shore remembers (decision 0168).</summary>
    public ShoreKept Shore { get; init; } = ShoreKept.None;

    /// <summary>What lies in the world's chests, and which is open (decision 0169).</summary>
    public ChestsKept Chests { get; init; } = ChestsKept.None;

    /// <summary>The player's own beds (decision 0209), and what they left where they fell (decision 0210).</summary>
    public RestKept Rest { get; init; } = RestKept.None;
    public IReadOnlyList<Pack> Packs { get; init; } = [];

    /// <summary>What the player's trinkets have under way (decision 0211).</summary>
    public TrinketsKept Trinkets { get; init; } = TrinketsKept.None;

    /// <summary>And what they have set up, called and read (decision 0236); null for nothing.</summary>
    public KitKept? Kit { get; init; }

    /// <summary>How often each kind of creature that has a treasure fell in vain (decision 0254).</summary>
    public (string Kind, int Fell)[] Spoils { get; init; } = [];
    public (string Kind, int Fell)[] Rares { get; init; } = [];

    /// <summary>The raven camps (decision 0216).</summary>
    public CampsKept Camps { get; init; } = CampsKept.None;

    /// <summary>The slime that ate a chest, while somebody is near it (decision 0218).</summary>
    public GulpState? Gulp { get; init; }

    public DrownedRoom[] Drowned { get; init; } = [];
    public OldShell[] OldShells { get; init; } = [];

    /// <summary>The hermit, if somebody has come near his hollow (decision 0215).</summary>
    public HermitState? Hermit { get; init; }

    /// <summary>What the sites have under way (decision 0213).</summary>
    public SitesKept Sites { get; init; } = SitesKept.None;
    public RidingKept Riding { get; init; } = RidingKept.None;

    /// <summary>The lines of errands that have been begun (decision 0156).</summary>
    public IReadOnlyList<SavedErrand> Errands { get; init; } = [];

    /// <summary>The tavern, if somebody has been there (decision 0141).</summary>
    public TavernState? Tavern { get; init; }

    /// <summary>The fight with the Stranger, if there was one (decision 0149).</summary>
    public DareState? Dare { get; init; }

    /// <summary>Whoever walked with the player, if anybody did (decision 0148).</summary>
    public Friend? Friend { get; init; }

    /// <summary>What was being given to the player.</summary>
    public IReadOnlyList<Given> Given { get; init; } = [];

    /// <summary>The places on the player's map, and the marks they have set on it (decision 0155).</summary>
    public (List<ChartPlace> Places, List<(int X, int Y)> Marks, List<ChartPlace> Told) Chart { get; init; } = ([], [], []);

    /// <summary>The stirs of fresh luck of the openings before, the newest last (decision 0064).</summary>
    public IReadOnlyList<Stir> Stirs { get; init; } = [];

    /// <summary>What reading found that was not as it should be.</summary>
    public JsonNotes Notes { get; init; } = new();
}
