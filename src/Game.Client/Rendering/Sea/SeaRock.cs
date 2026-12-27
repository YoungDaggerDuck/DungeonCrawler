// Something that stands in an open sea and that waves strike (decision 0167): a rock, a crag, a tile of a wall. SeaChunk.Rocks.cs finds them, OpenSea.Strikes.cs says when a wave strikes, and Scene.Spray.cs throws up the water.

namespace Game.Rendering;

public struct SeaRock
{
    /// <summary>Its edge, all round it: so many of its chunk's edges, from the first; and which of those a wave strikes hardest.</summary>
    public int From, Count, Fore;

    /// <summary>The line its picture is drawn by, in the world's art pixels: what is thrown up before it is drawn in front of that, and what is thrown up behind it is hidden by it.</summary>
    public float Base;

    /// <summary>The box its edge lies in, in the world's art pixels.</summary>
    public float Left, Top, Right, Bottom;

    /// <summary>The tile it stands on (the west one of two), counted from its chunk's corner; and how broad it is, in pixels.</summary>
    public int TileX, TileY, Broad;
}
