// A light that moves, as the renderer needs it for one frame: where it is on the ground, how far it reaches
// and its colour. Its stamp is made afresh each frame from its exact place, so its light glides and does not
// jump from tile to tile (engine guide §5.9). The player always carries one.

using Engine.Graphics;

namespace Game.Rendering;

public struct MovingLight
{
    /// <summary>Its place on the ground, in art pixels.</summary>
    public double X, Y;

    /// <summary>How far it reaches, in tiles.</summary>
    public double Reach;

    public Rgba Colour;

    /// <summary>How strong it is: 1 as a rule.</summary>
    public double Strength;

    /// <summary>The radius of the glow in the air round it, in art pixels, and how high above the ground that is drawn. 0 for none.</summary>
    public int HaloRadius;
    public double HaloHeight;
}
