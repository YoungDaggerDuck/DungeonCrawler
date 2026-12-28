// A pixel of the water right at the edge of something that stands in an open sea (SeaRock): where a wave strikes it, which way it is thrown back from there, and what of a wave comes that far (decision 0167; SeaChunk.Rocks.cs makes them).

namespace Game.Rendering;

public struct SeaEdge
{
    /// <summary>The middle of the pixel, in the world's art pixels; and which way is straight out from the rock there, one long.</summary>
    public float X, Y, OutX, OutY;

    /// <summary>How squarely a wave comes in on it: 1 straight on, 0 along it, below that from behind.</summary>
    public float Square;

    /// <summary>How far from the shore a wave's line is when it is there, in pixels; the foot of the place on the shore, by which a line is told; and by how much the waves there are before those elsewhere (OpenSea.PhaseAt).</summary>
    public float At, Phase;
    public int FootX, FootY;

    /// <summary>How much of a wave comes to that rock past whatever stands farther out, and how much of one strikes just there: by that, by how squarely, and by how broad the rock is. Both from 0 to 1.</summary>
    public float Comes, Takes;
}
