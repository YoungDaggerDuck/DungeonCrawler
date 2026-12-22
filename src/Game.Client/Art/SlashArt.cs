// The path a sword has just cut through the air (decision 0113): a crescent in front of the one who struck, thin where it began
// and broad behind the blade, white with a cold inner edge. One for the blow on its way and one for it come down, for each
// facing; a sideways one is mirrored for the west.

using Engine.Graphics;

namespace Game.Art;

public static class SlashArt
{
    /// <summary>The picture's side, and the pixel of it that sits on the figure's place on the ground.</summary>
    public const int Side = 48, FeetX = 24, FeetY = 34;

    static readonly Rgba White = Rgba.Hex("#ffffff"), Cold = Rgba.Hex("#cfe6ee");

    public static PixelCanvas Paint(Facing facing, bool down)
    {
        // Where the crescent begins and ends, in degrees from the east, turning as the clock does; its middle over the feet; how
        // far out it is; and how much flatter it lies when it is swept over the ground.
        (double from, double to, int up, double radius, double flat) = (facing, down) switch
        {
            (Facing.Side, false) => (-150, -52, 11, 17.7, 1.0),
            (Facing.Side, true) => (-58, 22, 11, 17.7, 1.0),
            (Facing.Front, false) => (215, 125, 8, 17.7, 0.72),
            (Facing.Front, true) => (130, 30, 8, 17.7, 0.72),
            (_, false) => (25, -65, 12, 17.7, 0.95),
            (_, true) => (-60, -150, 12, 17.7, 0.95),
        };
        var picture = new PixelCanvas(Side, Side);
        for (int y = 0; y < Side; y++)
            for (int x = 0; x < Side; x++)
            {
                double u = x - FeetX, v = (y - FeetY + up) / flat, out_ = Math.Sqrt(u * u + v * v);
                double angle = Math.Atan2(v, u) * 180 / Math.PI;
                // How far along the crescent this is, whichever way it turns.
                double along = Turn(angle - from, to - from) / (to - from);
                if (along is < 0 or > 1) continue;
                double thick = 0.6 + 4.6 * along;
                if (out_ > radius || out_ <= radius - thick) continue;
                picture.SetPixel(x, y, out_ > radius - thick * 0.5 ? White : Cold);
            }
        return picture;
    }

    // An angle brought to within a turn that begins at nothing and goes the way of `towards`.
    static double Turn(double angle, double towards)
    {
        while (angle < 0) angle += 360;
        while (angle >= 360) angle -= 360;
        return towards < 0 && angle > 0 ? angle - 360 : angle;
    }
}
