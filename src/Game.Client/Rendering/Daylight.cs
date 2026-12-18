// Daylight (decision 0072): the numbers of the light that falls where the cave's roof has fallen away, on ground open
// to the sky (TileKind.Sky). How bright a place looks is the client's business, so they are here, in one place, for an
// hour of the day to move later. LightField.AddDaylight lays it; there is no stamp and nothing is kept.
//
//   Under the opening's rim the sky is narrow, and the light is Shade: a deep green at about a third of full day
//   (decision 0085; it was a cool sky blue).
//   From Deep tiles in, it is Sun, a warm white, full day: the art is painted as it looks in full light.
//   Between, a step at a time. A slow field of noise moves over it by the clock: cloud shadow passing over grass,
//   in pools some six tiles across that take up to a fifth of the day (decision 0085).
//   Round an opening the rim's blue falls off by half a tile out, for Deep tiles (LightField.AddDaylight).

using Engine.Graphics;
using Game.Art;

namespace Game.Rendering;

public static class Daylight
{
    /// <summary>How many tiles in from the edge of the sky full day is reached (four since decision 0085's second round: a wider dim margin; it was three); the sky is read this far past the field.</summary>
    public const int Deep = 4;

    /// <summary>Full day, from the third tile in: a warm white.</summary>
    public static readonly Rgba Sun = new(255, 248, 226);

    /// <summary>
    /// Under the rim of an opening: a deep green at about a third of full day (decision 0085: the sun's colour times
    /// 0.33, 0.42 and 0.33, as the edge of the owner's meadow and the shade of their study are), or milestone 16's cool
    /// sky blue with Look.GreenShade off.
    /// </summary>
    public static readonly Rgba Shade = Look.GreenShade ? new Rgba(66, 86, 58) : new Rgba(78, 98, 140);

    /// <summary>How strong the day is. There is no hour yet: day is constant.</summary>
    public const double Strength = 1;

    /// <summary>
    /// How much the cloud shadow takes away at its deepest, as a share of the day: a faint passing, never a band of dark
    /// over the open meadow (art round 25: at 0.24 it read as a shadow cast by nothing).
    /// </summary>
    public const double Drift = 0.1;

    /// <summary>How many tiles across a cloud's shadow is, and how many tiles a second it moves, west to east.</summary>
    public const double DriftTiles = 6, DriftSpeed = 1 / 3.0;

    /// <summary>
    /// How much the standing shade takes away at its deepest, as a share of the day (decision 0085): light falls through
    /// a canopy far overhead, so the open ground has small soft patches of shade, a tile or two across, which do not move.
    /// The deep shade is the trees' own (ArtLibrary.Shade): the owner's open grass is bright (art round 25; the patches
    /// were three tiles across and deeper, and read as broad bands).
    /// </summary>
    public const double Dapple = 0.2;

    /// <summary>How many tiles across a patch of standing shade is, about.</summary>
    public const double DappleTiles = 1.6;

    /// <summary>Where on its noise a cloud's shadow and the standing shade begin: below these the ground is in full sun.</summary>
    public const double CloudFrom = 0.4, DappleFrom = 0.62;

    /// <summary>The least share of the day any open tile has: under a cloud's deepest and in the standing shade at once.</summary>
    public const double Least = (1 - Drift) * (1 - Dapple);

    /// <summary>
    /// The day at a sky tile of a depth in tiles (1 under the rim to Deep and more in the open, between for a tile whose
    /// nearest ground not under the sky is corner to corner), by the clock, as numbers from 0 to 1: the rim's blue to the
    /// sun's white, times the strength and the cloud shadow passing over the place.
    /// </summary>
    public static (float R, float G, float B) At(double depth, int x, int y, double clock)
    {
        double t = Math.Clamp((depth - 1) / (double)(Deep - 1), 0, 1);
        // A passing cloud: none over some two fifths of the ground, then deepening to its full (art round 24: a cloud over
        // all of it, deepest at its middle, left a screen a fifth darker than the owner's).
        double cloud = Engine.Noise.VNoise((x + 0.5 + clock * DriftSpeed) / DriftTiles, (y + 0.5) / DriftTiles, 0xDA71);
        double drift = 1 - Drift * Math.Clamp((cloud - CloudFrom) / (1 - CloudFrom - 0.1), 0, 1);
        // The standing shade: nothing over about three fifths of the ground, then deepening to its full over a fifth of the
        // noise (it lay over half the ground before round 24).
        double patch = Engine.Noise.VNoise((x + 0.5) / DappleTiles, (y + 0.5) / DappleTiles, 0xDA72);
        double dapple = 1 - Dapple * Math.Clamp((patch - DappleFrom) / 0.2, 0, 1);
        double k = Strength * drift * dapple / 255.0;
        return ((float)((Shade.R + (Sun.R - Shade.R) * t) * k), (float)((Shade.G + (Sun.G - Shade.G) * t) * k), (float)((Shade.B + (Sun.B - Shade.B) * t) * k));
    }
}
