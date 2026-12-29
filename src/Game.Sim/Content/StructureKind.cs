// A kind of structure: one line of the table in Structures.cs (decisions 0052 and 0053). It is data only, naming other
// content by string: its form and what defines it, the letters it adds, and where it stands. Generation lays it into
// a rectangle of letters when it is placed, and every chunk it touches stamps its own part (Game.Gen's Laid, Lay); a
// new structure is a line here, with no code round it changed.
//
// It is written in one table of letters (Game.Gen's Letters): the fixed letters of a text map (TextMap), which mean
// the same everywhere; letters relative to the biome it is laid in (W its wall, S its seam, G its ground, P its
// patch, L its light, C a place for a creature); '+' a door on the biome's ground, which a passage joins; '@' where
// the console's /go stands the player; '?' whatever the cave has there; and the letters of its own Legend. Its
// Floor, if it names one, is the ground G L C + and @ stand on in place of the biome's.

namespace Game.Content;

public sealed record StructureKind
{
    /// <summary>The name tables and the console use: lower case, with dashes. It never changes.</summary>
    public required string Name { get; init; }

    /// <summary>What the player is shown: the owner names it.</summary>
    public required string Title { get; init; }

    public required StructureForm Form { get; init; }

    /// <summary>Where it stands, biome by biome, and how often.</summary>
    public StructureSite[] Sites { get; init; } = [];

    /// <summary>A stamp's rows, the northmost first, all of one length.</summary>
    public string[] Rows { get; init; } = [];

    /// <summary>
    /// What stands on a stamp, written apart from its ground for a stamp too large to read in one map (decision 0120): rows as many and as
    /// long as Rows, each letter one of the table's or the legend's of which only the object is laid, and '.' for nothing. None for most.
    /// </summary>
    public string[] Things { get; init; } = [];

    /// <summary>
    /// How far moss has grown over a stamp's floor (decision 0121): rows as many and as long as Rows, a digit a tile from 0 to
    /// Overgrowth's most, and '.' for none. Where a digit is over 1 the seed moves it by one either way. None for most.
    /// </summary>
    public string[] Moss { get; init; } = [];

    /// <summary>
    /// Which picture of its kind the thing on a tile of a stamp is, from its north-west corner (decision 0130): for a thing that stands over many tiles, a piece to a tile. It
    /// goes before what its letter says. None for most.
    /// </summary>
    public (int X, int Y, int Piece)[] Marks { get; init; } = [];

    /// <summary>
    /// What is laid tile by tile over what its letters say (decision 0137), for a place where nearly every tile is a picture of its own: a tile by name, on whichever layer it is of, and where, from the
    /// north-west corner, and in which state. A wall that is built keeps its state on the ground under it. In the order they are written, a later one over an earlier. None for most.
    /// </summary>
    public (string Tile, (int X, int Y, int State)[] At)[] Sets { get; init; } = [];

    /// <summary>The state of its ground, tile by tile (decision 0137): rows as many and as long as Rows, '.' for 0, a digit, and past nine a letter from 'a'. None for most.</summary>
    public string[] GroundStates { get; init; } = [];

    /// <summary>
    /// True for a small place (decision 0213): there are a set number of them near home, as of the great ones, but nothing has to keep off them by more than off any other structure, and they keep no further off anything.
    /// </summary>
    public bool Small { get; init; }

    /// <summary>For a hollow in harder rock: what most of the rock along its walls is, by a wall's name (decision 0213): iron, all round a mother lode. "" for the layer's own.</summary>
    public string Lined { get; init; } = "";

    /// <summary>For one that has rock of its own round it (decision 0185): what that is, and how far it goes. Null for one that lies in the land's.</summary>
    public Girdle? Girdle { get; init; }

    /// <summary>
    /// How many plots across it lies (decision 0137): 1 for all but a place broader than a plot holds, which stands InWorld and is laid over so many beside each other.
    /// </summary>
    public int PlotsAcross { get; init; } = 1;

    /// <summary>True if a stamp may be laid turned and mirrored, in any of eight ways, as its generator chooses.</summary>
    public bool Turns { get; init; } = true;

    /// <summary>How a grown structure grows.</summary>
    public GrownRule? Grown { get; init; }

    /// <summary>A joined structure's pieces.</summary>
    public StructurePiece[] Pieces { get; init; } = [];

    /// <summary>How far across or down a joined structure may spread, in tiles.</summary>
    public int Spread { get; init; } = 40;

    /// <summary>How a ringed place grows (decision 0070): its lobes, its bands, what is strewn and its doors.</summary>
    public RingedRule? Ringed { get; init; }

    /// <summary>For StructureForm.Mined: how its line runs (decision 0214).</summary>
    public MineRule? Mine { get; init; }

    /// <summary>
    /// The ground its own floors are of, by a ground tile's name: what its G, L, C, '+' and '@' stand on. The biome's
    /// ground if it names none (a structure of stone, such as the gate, names stone, so that where the player stands
    /// is not a square of the biome's earth in its floor).
    /// </summary>
    public string Floor { get; init; } = "";

    /// <summary>Letters of its own, beside the table's.</summary>
    public StructureLetter[] Legend { get; init; } = [];
}
