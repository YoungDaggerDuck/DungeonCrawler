// A kind of tile: one line of the table in Tiles.cs. It is data only; what a tile does is in the system all of
// its kind go through, and what it looks like is in the client's art.

namespace Game.Content;

public sealed record TileKind
{
    /// <summary>The number tiles of this kind are stored as. It may change between versions; the name never does.</summary>
    public required ushort Id { get; init; }

    /// <summary>The name that saves and tables use: lower case, with dashes. It never changes.</summary>
    public required string Name { get; init; }

    /// <summary>What the player is shown.</summary>
    public required string Title { get; init; }

    public required TileLayer Layer { get; init; }

    /// <summary>The material it is made of ("earth", "stone", "wood"): its sounds and its dust go by family.</summary>
    public string Family { get; init; } = "";

    /// <summary>For ground: where two grounds meet, the one that ranks higher reaches into the lower.</summary>
    public int Rank { get; init; }

    /// <summary>For a wall: the ground of its own rock, which lies under it, by name. Generation puts it there.</summary>
    public string Under { get; init; } = "";

    /// <summary>The light it gives, if it gives any.</summary>
    public LightKind? Light { get; init; }

    /// <summary>True if nothing can walk through it: every wall, and an object such as a fence.</summary>
    public bool Blocks { get; init; }

    /// <summary>True for an object that stops feet and not shots: a fence, a table (engine guide §8.5). A wall is never low.</summary>
    public bool Low { get; init; }

    /// <summary>
    /// True for an object that lies flat on the ground, such as roots or loose stones: it is painted with the
    /// ground, under everything that stands, and blocks nothing.
    /// </summary>
    public bool Flat { get; init; }

    /// <summary>
    /// For ground: true if no feet stand on it, as still water (decision 0071). It stops feet and nothing else, as a
    /// pit does (engine guide §8.5): a shot flies over it, and nothing is built on it.
    /// </summary>
    public bool Edge { get; init; }

    /// <summary>
    /// For ground: true for water feet go into, as the sea's shallows (decision 0161): it is walked as any ground is, to the
    /// shins, and only a floor is laid on it.
    /// </summary>
    public bool Wade { get; init; }

    /// <summary>
    /// For ground: true if it lies open to the sky, where the cave's roof has fallen away (decision 0072). It looks,
    /// ranks and sounds as the ground it is the open-air kind of; the light, the simulation's light and the sound read
    /// it.
    /// </summary>
    public bool Sky { get; init; }

    /// <summary>
    /// For an object: true for a fence, which joins every other fence and any wall on its four sides (decision 0110). Alone
    /// it is a post. What it looks like joined is the client's (ObjectArt.Fences.cs); the simulation reads nothing of it.
    /// </summary>
    public bool Joins { get; init; }

    /// <summary>
    /// For a door (decision 0117): the kind it is once open, by name, on the one that is shut; and the kind it is once shut, on
    /// the one that is open. Game.Sim's Doors turns one into the other. A shut door stops light as a wall does.
    /// </summary>
    public string Opens { get; init; } = "";
    public string Shuts { get; init; } = "";

    /// <summary>For a wall: true for one that is built and not rock (decision 0111). It has no ground of its own.</summary>
    public bool Built { get; init; }

    /// <summary>
    /// For what can be dug or picked up (engine guide §8.3): its health, and the threshold a strike must
    /// beat. A strike takes its harm less the threshold; at or under the threshold it takes nothing.
    /// 0 health means it cannot be dug at all.
    /// </summary>
    public int Health { get; init; }
    public int Threshold { get; init; }

    /// <summary>The item it leaves when it is dug out, by name. "" for none.</summary>
    public string Drops { get; init; } = "";

    /// <summary>How many of that item it leaves: at least.</summary>
    public int DropCount { get; init; } = 1;

    /// <summary>
    /// The most of that item it leaves, drawn from the session's chance (Luck.Count, decision 0067): from DropCount to
    /// this. 0 for exactly DropCount.
    /// </summary>
    public int DropsUpTo { get; init; }

    /// <summary>What else it leaves with that, by an item's name, one time in so many (1: every time), drawn from the session's chance: an ore in the rock, a shell in the slate (decision 0181). "" for nothing.</summary>
    public string Also { get; init; } = "";
    public int AlsoOneIn { get; init; }

    /// <summary>
    /// For an object: what is in it, by the name of a hoard (Hoards.cs, decision 0168). What is struck to pieces throws it
    /// out (a cask, a net, an old boat); a chest that nobody has opened yet has it in its slots.
    /// </summary>
    public string Hoard { get; init; } = "";

    /// <summary>
    /// For an object: true for a chest, which is opened and holds things (decision 0169, Game.Sim's Chests). Its state is how
    /// far its lid is up (Tiles.LidOf), and whether nobody has opened it yet (Tiles.Sealed). It is taken up with a pick once
    /// there is nothing in it.
    /// </summary>
    public bool Stores { get; init; }

    /// <summary>For a chest: how many slots it has, by whole rows of ten (decision 0207).</summary>
    public int Room { get; init; } = 30;

    /// <summary>
    /// For an object: what it leaves on its tile when it is taken, by name, such as the stump of roots cut (decision
    /// 0066). "" for nothing. What it leaves comes back to what was taken if the growth table says so.
    /// </summary>
    public string Leaves { get; init; } = "";

    /// <summary>
    /// For a station (Recipes.cs): the kind of tile it is while something is made at it, by name (decision 0188): a furnace that burns, an anvil with a
    /// bar on it. The growth table turns it back. "" for one that looks the same at work, as a workbench does.
    /// </summary>
    public string Works { get; init; } = "";

    /// <summary>For a station that is of use beside another alone, by that one's name (decision 0203): a bellows, beside a furnace. When something is made at it, both go to work.</summary>
    public string Beside { get; init; } = "";

    /// <summary>
    /// For ground that is one picture over several tiles (the temple's star, decision 0120): how many across and down. Generation
    /// gives each tile its part as its state, counted along the rows from the north-west. 1 for ground that is a tile's own.
    /// </summary>
    public int Across { get; init; } = 1;
    public int Down { get; init; } = 1;

    /// <summary>For ground whose state says how green it is, from 0 to Tiles.MostGreens, which generation tells by how near the moss it lies (decision 0175): silver grass.</summary>
    public bool Greens { get; init; }

    /// <summary>For an object that is used where it stands, with E or with a click on it (decision 0213): from how far off, in art pixels, from the middle of its foot. What comes of it is Game.Sim's Sites. 0 for what is not.</summary>
    public double Handy { get; init; }

    /// <summary>What it has to stand on, by the name of a floor (TileLayer.Floor): a cart on a rail (decision 0214). "" for whatever stands anywhere.</summary>
    public string Upon { get; init; } = "";

    /// <summary>For an object: true if it burns with fire, which moss draws back from (decision 0121).</summary>
    public bool Fire { get; init; }

    /// <summary>
    /// For an object: true if nothing of it is drawn from its own tile: a part of a thing that stands over several tiles, whose
    /// picture is one of them's (a lamp keeper, decision 0120), or something drawn by what it is on (moss that has drawn back).
    /// </summary>
    public bool Unseen { get; init; }

    /// <summary>For a floor: true if it bears whoever walks on it over water, and over nothing (decision 0236).</summary>
    public bool Bears { get; init; }

    /// <summary>For an object in the sea's shallows: true if it lies deep in the water (decision 0168), so that waves go over it and none breaks on it (the client's SeaChunk).</summary>
    public bool Sunk { get; init; }

    /// <summary>
    /// For a piece of a thing that lies over several tiles in a row (a fallen log, decision 0084): how many tiles west
    /// of this piece the thing's west end is. −1, the default, for a thing of one tile. The pieces of one thing are the
    /// run of tiles from its west end whose pieces count 0, 1, 2…; the stroke that breaks one takes them all.
    /// </summary>
    public int Piece { get; init; } = -1;

    /// <summary>
    /// For an object that stands over several tiles, all of the one kind (decision 0172): how many across and how many deep. Which of them a tile
    /// is, its state says (Tiles.PartOf). It is struck as one thing and taken whole. 1 and 1 for a thing of one tile.
    /// </summary>
    public int Wide { get; init; } = 1;
    public int Deep { get; init; } = 1;
}
