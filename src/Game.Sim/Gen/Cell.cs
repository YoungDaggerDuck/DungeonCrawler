// One tile as generation's passes build it (ChunkGen.cs, decision 0045): its three layers as they stand, and the
// few facts a later pass reads of an earlier one. Each pass is a pure function of the seed, the plan and the
// place, and writes into a Cell; nothing here is kept once a chunk is made.

namespace Game.Gen;

public struct Cell
{
    /// <summary>The tile's zone and biome (BiomeMap).</summary>
    public BiomeAt Biome;

    /// <summary>The tile's layers as the passes leave them: what is finally put in the chunk.</summary>
    public ushort Ground, Wall, Object;

    /// <summary>The ground the tile has when it is open: its floor, or a patch of another ground (Cave), or a slate chamber's (Ways).</summary>
    public ushort Floor;

    /// <summary>True if the tile is open ground: by the cave's own noise (Cave) or by a planned way (Ways). A pit is open, with no ground.</summary>
    public bool Open;

    /// <summary>True if a planned way opened it (Ways): no pit is dug there.</summary>
    public bool Planned;

    /// <summary>True in a zone's closing edge, where nothing opens and no planned way applies (Cave).</summary>
    public bool Closing;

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
