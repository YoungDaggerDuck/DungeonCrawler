// The daylight in the garden of the keepers' house (decision 0126): a shaft of it that comes down through a crack onto the mirror, and the broad beam the mirror sends out along the floor to the first wall in its way. It is light and no
// thing, so it is a picture added to what is there, in flat steps; the light it gives the room is the scene's (Scene.Keepers.cs).

using Engine;
using Engine.Graphics;
using Game.Worlds;

namespace Game.Rendering;

public sealed class SunBeam
{
    const int TS = World.TS;

    /// <summary>The picture, whose middle is the glass; and how far the beam went when it was last painted, in art pixels.</summary>
    public const int Side = 400;
    public PixelCanvas Picture { get; } = new(Side, Side);
    public double Far { get; private set; }

    /// <summary>How high over the mirror's foot its glass is, and how broad the beam is near it.</summary>
    public const double GlassHigh = 4, Broad = 13;

    double paintedAt = double.NaN, paintedWay = double.NaN;
    int px0 = Side, py0 = Side, px1, py1;

    /// <summary>Paints it for a way it goes (a turn, in radians) if it has turned, or a fifteenth of a second has gone by. `x` and `y` are the mirror's foot, in the world's art pixels.</summary>
    public void Paint(World world, double x, double y, double way, double clock)
    {
        if (way == paintedWay && clock - paintedAt is >= 0 and < 1 / 15.0) return;
        (paintedAt, paintedWay) = (clock, way);
        (double cos, double sin) = (Math.Cos(way), Math.Sin(way));
        double fromX = x, fromY = y - GlassHigh, far = 12;
        while (far < 190 && !world.IsWall((int)Math.Floor((fromX + cos * far) / TS), (int)Math.Floor((fromY + sin * far) / TS))) far += 3;
        Far = far;
        Span<uint> pixels = Picture.Edit();
        for (int j = py0; j < py1; j++) pixels.Slice(j * Side + px0, px1 - px0).Clear();
        double endX = cos * (far + 6), endY = sin * (far + 6);
        (px0, px1) = (Math.Max(0, (int)(Side / 2 + Math.Min(-20, endX - 22))), Math.Min(Side, (int)(Side / 2 + Math.Max(20, endX + 22))));
        (py0, py1) = (Math.Max(0, (int)(Side / 2 + Math.Min(-150, endY - 22))), Math.Min(Side, (int)(Side / 2 + Math.Max(12, endY + 22))));
        for (int j = py0; j < py1; j++)
            for (int i = px0; i < px1; i++)
            {
                double dx = i + 0.5 - Side / 2, dy = j + 0.5 - Side / 2, along = dx * cos + dy * sin, off = Math.Abs(-dx * sin + dy * cos), f = 0;
                if (along > 4 && along < far + 6)
                {
                    double half = Broad * (0.62 + 0.5 * Math.Min(1, along / 140)), q = off / half;
                    if (q < 1.12) f = Math.Min(1, 1.25 - q * q) * Math.Min(1, (far + 6 - along) / 10) * (0.90 + 0.10 * Math.Sin(along * 0.16 - clock * 1.4));
                }
                // The shaft down onto the glass: narrower as it goes up, and gone into the dark of the roof.
                double shaft = 0;
                if (dy < 2 && dy > -148)
                {
                    double q = (dx - dy * 0.10) / (7.5 + dy * 0.012);
                    if (Math.Abs(q) < 1.05) shaft = Math.Min(1, 1.1 - q * q) * (1 + dy / 148) * 0.75;
                }
                double lit = Math.Floor(f * 5 + 0.3) / 5 * 0.62 + Math.Floor(shaft * 5 + 0.3) / 5 * 0.55;
                if (lit <= 0) continue;
                pixels[j * Side + i] = (uint)Math.Min(255, 108 * lit) | ((uint)Math.Min(255, 98 * lit) << 8) | ((uint)Math.Min(255, 56 * lit) << 16);
            }
    }
}
