// Daylight (decision 0072): the numbers of the light that falls where the cave's roof has fallen away, on ground open
// to the sky (TileKind.Sky). How bright a place looks is the client's business, so they are here, in one place, for an
// hour of the day to move later. LightField.AddDaylight lays it; there is no stamp and nothing is kept.
//
//   Under the opening's rim the sky is narrow, and the light is Shade: a cool sky blue at about a third of full day.
//   From Deep tiles in, it is Sun, a warm white, full day: the art is painted as it looks in full light.
//   Between, a step at a time. A slow field of noise moves over it by the clock: cloud shadow passing over grass.
//   Round an opening the rim's blue falls off by half a tile out, for Deep tiles (LightField.AddDaylight).

using Engine.Graphics;

namespace Game.Rendering;

public static class Daylight
{
    /// <summary>How many tiles in from the edge of the sky full day is reached; the sky is read this far past the field.</summary>
    public const int Deep = 3;

    /// <summary>Full day, from the third tile in: a warm white.</summary>
    public static readonly Rgba Sun = new(255, 248, 226);

    /// <summary>Under the rim of an opening: a cool sky blue at about a third of full day.</summary>
    public static readonly Rgba Shade = new(78, 98, 140);

    /// <summary>How strong the day is. There is no hour yet: day is constant.</summary>
    public const double Strength = 1;

    /// <summary>How much the cloud shadow takes away at its deepest, as a share of the day.</summary>
    public const double Drift = 0.14;

    /// <summary>How many tiles across a cloud's shadow is, and how many tiles a second it moves, west to east.</summary>
    public const double DriftTiles = 9, DriftSpeed = 1 / 3.0;

    /// <summary>
    /// The day at a sky tile of a depth in tiles (1 under the rim to Deep and more in the open, between for a tile whose
    /// nearest ground not under the sky is corner to corner), by the clock, as numbers from 0 to 1: the rim's blue to the
    /// sun's white, times the strength and the cloud shadow passing over the place.
    /// </summary>
    public static (float R, float G, float B) At(double depth, int x, int y, double clock)
    {
        double t = Math.Clamp((depth - 1) / (double)(Deep - 1), 0, 1);
        double drift = 1 - Drift * Engine.Noise.VNoise((x + 0.5 + clock * DriftSpeed) / DriftTiles, (y + 0.5) / DriftTiles, 0xDA71);
        double k = Strength * drift / 255.0;
        return ((float)((Shade.R + (Sun.R - Shade.R) * t) * k), (float)((Shade.G + (Sun.G - Shade.G) * t) * k), (float)((Shade.B + (Sun.B - Shade.B) * t) * k));
    }
}
