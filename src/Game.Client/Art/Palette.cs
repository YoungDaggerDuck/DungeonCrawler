// The shared ramps every picture takes its colours from (engine guide §6): 5 or 6 steps from dark to light.
// Along a ramp the hue turns warmer towards the light and bluer towards the shade, and the darks lean to
// indigo. No pure black, no pure grey, and white only for glints. Light comes from the upper left.
//
// A ramp is indexed from 0 (darkest). Pictures name colours by ramp and step, so changing a ramp here changes
// every picture that uses it.

using Engine.Graphics;

namespace Game.Art;

public static class Palette
{
    /// <summary>The darkest colour there is: outlines, and a place no light reaches.</summary>
    public static readonly Rgba Ink = Rgba.Hex("#1a1320");

    public static readonly Rgba[] Stone = Ramp("#211b30", "#36304a", "#504a64", "#6f6c80", "#908d9e", "#b5b3bf");
    public static readonly Rgba[] Earth = Ramp("#2b1b2c", "#452934", "#613a37", "#81523d", "#a57048", "#c8945a");
    public static readonly Rgba[] Wood = Ramp("#35202a", "#5e3a22", "#8a5a32", "#b07a42", "#cf9c56", "#e8c283");
    public static readonly Rgba[] Skin = Ramp("#6a3640", "#a45a4c", "#d28a66", "#eab58a", "#f8dab4");
    public static readonly Rgba[] Cloth = Ramp("#1f2548", "#2c447c", "#3d6fae", "#62a0d6", "#a4d0ee");
    public static readonly Rgba[] Leather = Ramp("#2c1a2a", "#4a2a2c", "#70422e", "#96603a", "#bb8650");
    public static readonly Rgba[] Hair = Ramp("#2a1a2e", "#4b2a2e", "#7a4530", "#a86a3c", "#d09a58");
    public static readonly Rgba[] Leaf = Ramp("#1d2b3a", "#285046", "#3d7a4a", "#6aa84f", "#a9cf62");
    public static readonly Rgba[] Flame = Ramp("#7a1f2b", "#c2412a", "#ee7b2c", "#f9b83a", "#fde98a", "#fffbe0");
    public static readonly Rgba[] Bone = Ramp("#5a4a60", "#9a8c90", "#d3c6b4", "#f6eedc", "#ffffff");
    public static readonly Rgba[] Metal = Ramp("#252338", "#434763", "#6c7892", "#a3b3c4", "#dfe9ee");

    static Rgba[] Ramp(params string[] steps) => [.. steps.Select(Rgba.Hex)];

    /// <summary>A colour part of the way between two others: t is 0 for a and 1 for b.</summary>
    public static Rgba Between(Rgba a, Rgba b, double t) => Rgba.Lerp(a, b, (int)(t * 256));
}
