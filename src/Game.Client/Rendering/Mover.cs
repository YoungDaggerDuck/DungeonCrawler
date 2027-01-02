// Something that moves, as the renderer needs it for one frame: its picture, which pixel of the picture sits
// on its place, where it is on the ground and how high above it. The simulation knows nothing of this: the
// client makes these each frame from what the session holds (engine guide §8.1).

using Engine.Graphics;

namespace Game.Rendering;

public struct Mover
{
    public PixelCanvas Picture;

    /// <summary>The picture of its lit pixels, if it has any: drawn after the light, so that the dark never dims it.</summary>
    public PixelCanvas? Glow;

    /// <summary>How much of its glow is not seen, from 0 for all of it: a lantern on its way to burning.</summary>
    public double Dims;

    /// <summary>True for a part of something broad (the old cherry's crown): it is lit where each of its corners is, not where its foot is, so that no step shows between two parts.</summary>
    public bool Broad;

    /// <summary>How clearly it is seen through whatever stands before it, from 0 to 1: the player behind something too broad to be seen through itself (the old cherry).</summary>
    public double Seen;

    /// <summary>How clearly what is behind it is seen through it, from 0 for not at all: something great that the player stands behind (decision 0199).</summary>
    public float Clear;

    /// <summary>The pixel of the picture that sits on the mover's place: the middle of its feet.</summary>
    public int OriginX, OriginY;

    /// <summary>Its place on the ground in art pixels (its base line is Y), and its height above the ground.</summary>
    public double X, Y, H;

    /// <summary>The set order of kinds, for two things on one base line: 2 drops, 3 creatures, 4 the player, 5 shots.</summary>
    public int Order;

    /// <summary>Its own number within its kind, so that a tie comes out the same every frame.</summary>
    public int Id;

    /// <summary>How wide its shadow on the ground is, in art pixels. 0 for none.</summary>
    public int ShadowWidth;

    /// <summary>How many rows of its picture, up from its feet, are under the water it stands in (decision 0162): they are not drawn with it, but seen in the water (OpenSea.Sink). 0 for something on dry ground.</summary>
    public int Sunk;

    /// <summary>
    /// The base line it is drawn by, when that is not its Y (0 for its Y): a bird on a crown just south of its tree's,
    /// so it is drawn over the tree; one in flight over all (anything south of the view: it is the view's south edge then).
    /// </summary>
    public double Depth;

    /// <summary>A shadow cast in its own shape (a bird in flight, decision 0101), and where its top left lies from the mover's place on the ground, in art pixels.</summary>
    public PixelCanvas? Cast;
    public int CastX, CastY;

    /// <summary>
    /// How far it is turned about its origin as it is drawn, in radians as the clock turns, each of its pixels with it (decision 0249): what flies points where it flies. The owner, 31 December 2026: "arrows have wrong tilt ... we can "turn" it and in theory have diagonal or any other angle pixels". 0 for
    /// all that stands or walks, whose pixels are the world's own.
    /// </summary>
    public double Turn;

    /// <summary>What of it is inside a block beside it, and not seen (decision 0201).</summary>
    public RockCut InRock;
}
