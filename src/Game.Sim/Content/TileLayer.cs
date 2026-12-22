// The layers of a cell (engine guide §8.3): ground (none is a pit), wall, object and liquid. A cell holds one
// tile and one byte of state in each.

namespace Game.Content;

public enum TileLayer : byte
{
    /// <summary>What is walked on. No ground is a pit.</summary>
    Ground = 0,

    /// <summary>What blocks: dug with a tool, one tile high.</summary>
    Wall = 1,

    /// <summary>What is placed: a torch, a fence. Its state says which part of the object a tile is.</summary>
    Object = 2,

    /// <summary>What fills a pit. Nothing is in this layer yet.</summary>
    Liquid = 3,

    /// <summary>
    /// What is laid over the ground: a floor of boards (decision 0109). The ground stays under it, so the day still falls on
    /// it and a place is still felt from it, and taking the floor up shows it again.
    /// </summary>
    Floor = 4,
}
