// What is strewn on the grass of a place and lifts as somebody walks through it (PetalCover): the petals of the Blushgrove (decision 0137), and the leaves of Amberhollow (decision 0140), which are larger, each with a light and a dark side, and of four trees.

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Rendering;

public sealed class Strewn
{
    /// <summary>Each of its shapes: every pixel of one, and how light it is: for a petal a share of its tone, for a leaf which of its four tones.</summary>
    public required (int X, int Y, double Light)[][] Shapes { get; init; }

    /// <summary>How deep the shade on its near side is.</summary>
    public required byte Shade { get; init; }

    public required Func<ushort, bool> LiesOn { get; init; }

    /// <summary>Its tones: of a petal one from each of five, of a leaf four from each of four trees.</summary>
    public required Rgba[][] Tones { get; init; }

    bool Leafy { get; init; }

    /// <summary>The colour of a pixel of one that lies: a little less bright than in the air.</summary>
    public Rgba Colour(int tone, double light) => Leafy ? By(Tones[tone][(int)light], 0.94) : By(Tones[tone][0], light * 0.95);

    static Rgba By(Rgba c, double by) => new((byte)(c.R * by), (byte)(c.G * by), (byte)(c.B * by));

    /// <summary>Which shape and which tone one has, drawn by its place.</summary>
    public (int Shape, int Tone) Which(uint g, int x, int y)
    {
        if (!Leafy) return ((g % 100) switch { < 32 => 0, < 53 => 1, < 74 => 2, < 85 => 3, _ => 4 }, (g / 100 % 100) switch { < 12 => 0, < 39 => 1, < 69 => 2, < 90 => 3, _ => 4 });
        // Leaves of a kind lie together, about the tree they came off.
        double t = Noise.VNoise(x / 22.0, y / 22.0, 9) + 0.5 * (g / 100 % 100 / 100.0 - 0.5);
        return ((int)(g % 12), t < 0.44 ? 0 : t < 0.62 ? 1 : t < 0.72 ? 2 : 3);
    }

    public static readonly Strewn Petals = new()
    {
        Shapes = [[(0, 0, 1), (1, 0, 0.93)], [(0, 0, 1), (1, 0, 0.95), (1, 1, 0.87)], [(0, 0, 1), (1, 0, 0.95), (0, 1, 0.87)], [(0, 0, 1), (0, 1, 0.89)], [(0, 0, 1)]],
        Shade = 50, LiesOn = static ground => ground is Tiles.GroveGrass or Tiles.GroveDarkGrass, Tones = [.. PetalCover.Tones.Select(static c => (Rgba[])[c])],
    };

    public static readonly Strewn Leaves = new()
    {
        Leafy = true, Shade = 56, LiesOn = static ground => ground is Tiles.TavernGrass or Tiles.TavernEarth,
        Shapes =
        [
            [(0, 0, 2), (1, 0, 3), (0, 1, 1), (1, 1, 1)], [(0, 0, 3), (1, 0, 2), (2, 0, 1)], [(1, 0, 3), (0, 1, 2), (1, 1, 2), (2, 1, 1)], [(0, 0, 3), (1, 1, 1)], [(0, 0, 2), (1, 0, 3), (2, 0, 1), (1, 1, 1), (2, 1, 0)],
            [(0, 0, 2), (1, 0, 3), (2, 0, 2), (0, 1, 1), (1, 1, 2), (2, 1, 1), (1, 2, 0)], [(1, 0, 2), (0, 0, 3), (1, 1, 1), (0, 1, 1)], [(2, 0, 3), (1, 0, 2), (0, 0, 1)], [(1, 0, 3), (2, 1, 2), (1, 1, 2), (0, 1, 1)], [(1, 0, 3), (0, 1, 1)],
            [(2, 0, 2), (1, 0, 3), (0, 0, 1), (1, 1, 1), (0, 1, 0)], [(2, 0, 2), (1, 0, 3), (0, 0, 2), (2, 1, 1), (1, 1, 2), (0, 1, 1), (1, 2, 0)],
        ],
        Tones = [Four("#8a3a1e", "#c25a26", "#e8842e", "#f6ae52"), Four("#8f6420", "#c8902c", "#eeb740", "#fbdc7c"), Four("#6b2524", "#9c3a2a", "#c4532e", "#e07a48"), Four("#6e4a22", "#9a6c2e", "#c4923e", "#e0b860")],
    };

    static Rgba[] Four(string a, string b, string c, string d) => [Rgba.Hex(a), Rgba.Hex(b), Rgba.Hex(c), Rgba.Hex(d)];
}
