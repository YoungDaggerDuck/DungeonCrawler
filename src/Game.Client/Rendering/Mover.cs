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
}
