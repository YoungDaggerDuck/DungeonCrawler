// Clover on grass, as the owner drew it (decision 0079; GroundLook.cs holds it, TerrainPainter.Ground.cs paints it):
// rounded clumps of three leaflets a few pixels across, lighter than the grass they lie on, growing in drifts three to
// six tiles wide with plain grass between, and darker grass in the gaps between the clumps where a drift is thick.

using Engine.Graphics;

namespace Game.Art.Terrain;

public sealed record CloverLook
{
    /// <summary>
    /// The tones clover is painted in, from dark to light: the ground's own ramp, of which its four body tones are a
    /// part. A leaf is always the same number of steps over the body it lies on, so it keeps its contrast in a dark
    /// swath as in a light one.
    /// </summary>
    public required Rgba[] Ramp { get; init; }

    /// <summary>Where in the ramp the ground's first tone (GroundLook.Tones[0]) is.</summary>
    public required int First { get; init; }

    /// <summary>How many steps over its body a leaflet is, and one in the sun; the shade between leaflets is as many under.</summary>
    public int Over { get; init; } = 2;

    /// <summary>How thick the drift must be, from 0 to 255, before any clover grows: under it the grass is plain.</summary>
    public int Thick { get; init; } = 96;

    /// <summary>How fast clover thickens past that: the chance of a leaf in a cell, of 256, for each step of the drift over Thick.</summary>
    public int Thickens { get; init; } = 3;

    /// <summary>
    /// The chance of a leaf in a cell, of 256, from which the grass between the clumps lies in their shade, a tone
    /// down: the dark gaps of a thick drift. None if 0.
    /// </summary>
    public int Gaps { get; init; }

    /// <summary>How far over Thick the drift must be before clover covers the ground, so that no bare earth shows through it.</summary>
    public int Covers { get; init; } = 30;

    /// <summary>The most cells in 256 that hold a leaf, where the drift is thickest: under all of them, so that grass shows between.</summary>
    public int Most { get; init; } = 190;

    /// <summary>
    /// True if a leaf's sunlit leaflet may reach the ramp's palest tone but one and its other leaflets the one under
    /// that: the lime highlights of the owner's clover (review 3, S2: an eleventh of their grass against a twenty-fifth
    /// of ours). False keeps every leaflet two tones under the palest.
    /// </summary>
    public bool Lime { get; init; }
}
