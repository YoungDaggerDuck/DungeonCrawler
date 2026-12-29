// A mark: a picture drawn over the world after everything else, unlit and with no depth, at a place on the
// ground. The aimed tile's corners are one; what somebody says is another. (The cracks in what is dug are none:
// WorldRenderer.Cracks.cs.)

using Engine.Graphics;

namespace Game.Rendering;

public struct Mark
{
    public PixelCanvas Picture;

    /// <summary>Where the picture's top-left corner goes, on the ground, in art pixels. It lands on a whole art pixel.</summary>
    public double X, Y;

    /// <summary>How strongly it is drawn, from 0 to 1.</summary>
    public double Strength;

    /// <summary>Whether it is what somebody says, to be read: kept inside the window and off the hearts (Scene.HoldWords).</summary>
    public bool Words;
}
