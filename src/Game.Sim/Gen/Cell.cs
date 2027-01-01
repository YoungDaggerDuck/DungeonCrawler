// One tile as generation's passes build it (ChunkGen.cs, decision 0045): its three layers as they stand, and the
// few facts a later pass reads of an earlier one. Each pass is a pure function of the seed, the plan and the
// place, and writes into a Cell; nothing here is kept once a chunk is made.

using Game.Content;

namespace Game.Gen;

public struct Cell
{
    /// <summary>The tile's zone and biome (BiomeMap).</summary>
    public BiomeAt Biome;

    /// <summary>The tile's layers as the passes leave them: what is finally put in the chunk.</summary>
    public ushort Ground, Wall, Object;

    /// <summary>
    /// What a structure lays over its ground (moss, decision 0121), and the states it lays its ground, its object and that with
    /// (decision 0120): which part of a picture a tile is, which of a kind's, how far it has grown. All none for the rest of the world.
    /// </summary>
    public ushort Over;
    public byte GroundState, ObjectState, OverState, WallState;

    /// <summary>
    /// Where a border has something of its own (decision 0173): the state its rock and its ground take, how green, dusted and hot they are (BiomeAt.State). Whatever
    /// a later pass lays in their place has none.
    /// </summary>
    public readonly byte StateOf(ushort tile, byte laid) => laid == 0 && (tile == Tiles.ColumnGround || tile == Tiles.ColumnWall) ? Biome.State : laid;

    /// <summary>The ground the tile has when it is open: its floor, or a patch of another ground (Cave), or a slate chamber's (Ways).</summary>
    public ushort Floor;

    /// <summary>Which of a far land's more grounds its floor is (Cave, decision 0271); none for the land's own. Where rock has left less than a square of four of it, it is filled (Puddles.cs).</summary>
    public ushort Patch;

    /// <summary>True if the tile is open ground: by the cave's own noise (Cave) or by a planned way (Ways). A pit is open, with no ground.</summary>
    public bool Open;

    /// <summary>True if a planned way opened it (Ways): no pit is dug there.</summary>
    public bool Planned;

    /// <summary>True in a zone's closing edge, where nothing opens and no planned way applies (Cave).</summary>
    public bool Closing;

    /// <summary>True for a tile of a valley (Vales, decision 0165): what is on it is the valley's, and nothing lies loose there.</summary>
    public bool Vale;

    /// <summary>
    /// True where something is laid as it is written (Lay): a structure's letters but its '?', and the start room's
    /// whole rectangle, '?' included. Nothing lies loose there.
    /// </summary>
    public bool Laid;

    /// <summary>The tile's three layers.</summary>
    public readonly (ushort Ground, ushort Wall, ushort Object) Layers => (Ground, Wall, Object);

    /// <summary>Opens the tile onto its floor.</summary>
    public void OpenOnto(ushort floor)
    {
        Open = true;
        Floor = floor;
        Ground = floor;
        Wall = 0;
    }
}
