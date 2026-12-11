// The light something gives: how far it reaches, in tiles, its colour at full strength, and how much it
// flickers (0 for a steady light). It is data only. How light is worked out and laid on is the client's
// business (Game.Client/Rendering); the simulation never asks how bright a place is.

using Engine.Graphics;

namespace Game.Content;

public sealed record LightKind(double Reach, Rgba Colour, double Flicker = 0)
{
    /// <summary>
    /// How bright a light is at a distance, as a share of its reach from 0 to 1. The curve is stepped: at 0,
    /// 19, 41 and 100 per cent of the reach it is 1.00, 0.89, 0.52 and 0. It holds, drops quickly, then tails off.
    /// </summary>
    public static double Curve(double share) => share switch
    {
        <= 0 => 1,
        < 0.19 => 1 - 0.11 * (share / 0.19),
        < 0.41 => 0.89 - 0.37 * ((share - 0.19) / 0.22),
        < 1 => 0.52 * (1 - (share - 0.41) / 0.59),
        _ => 0,
    };

    /// <summary>The small light the player always carries, so that the dark is never total where they stand.</summary>
    public static readonly LightKind Carried = new(3.6, new Rgba(150, 140, 150));
}
