// The forest path's trees and waystones (decision 0131, tools/mockups/forest.py). The trees are the owner's broadleaf (ObjectArt.Trees.Licensed.cs) in other leaves: four deep greens, no two the same, and two golds; bark as it was. A waystone is a
// pillar of the keepers' with moss on it; what of it shines is drawn as somebody comes near (Rendering/Scene.Forest.cs). ObjectArt.cs is the hub.

using Engine.Graphics;

namespace Game.Art;

public static partial class ObjectArt
{
    public const int DeepTrees = 4, GoldTrees = 2;

    static readonly string[] GoldLeaves = ["#4a2a1e", "#7a4420", "#ac6a24", "#d6952e", "#efbe46", "#fade74"];

    static Picture DeepTree(int design)
    {
        // How much of its red, green and blue each keeps: one deep and blue, one deep, one of the wood's own green, one lighter where the day falls.
        (double r, double g, double b) = design switch { 0 => (0.74, 0.86, 0.98), 1 => (0.86, 0.92, 0.88), 2 => (0.98, 1.00, 0.94), _ => (1.22, 1.10, 0.86) };
        return InLeaf(design, c => new Rgba((byte)Math.Min(255, c.R * r), (byte)Math.Min(255, c.G * g), (byte)Math.Min(255, c.B * b)), 62, 26); // a deep shade: the wood is dim, and the day lies between
    }

    static Picture GoldTree(int design)
    {
        Rgba[] gold = [.. GoldLeaves.Select(Rgba.Hex)];
        // By how light a leaf is among the tree's: dark, brown, orange, gold, pale.
        double[] light = [.. BroadleafDesignsTable[0].Colours.Where(c => Leafy(c.Letter)).Select(c => Lightness(Rgba.Hex(c.Hex))).Order()];
        double low = light[0], high = light[^1];
        return InLeaf(design, c => gold[Math.Clamp((int)Math.Round(0.4 + design * 0.4 + 4.6 * (Lightness(c) - low) / (high - low)), 0, gold.Length - 1)]);
    }

    static double Lightness(Rgba c) => 0.3 * c.R + 0.6 * c.G + 0.1 * c.B;

    static bool Leafy(char letter) => char.IsLower(letter) || char.IsDigit(letter);

    // The broadleaf with its leaves in other colours.
    static Picture InLeaf(int design, Func<Rgba, Rgba> leaf, int broad = 40, int high = 12)
    {
        DrawnTree tree = BroadleafDesignsTable[design % BroadleafDesigns];
        return Drawn(tree with { Colours = [.. tree.Colours.Select(c => Leafy(c.Letter) ? (c.Letter, HexOf(leaf(Rgba.Hex(c.Hex)))) : c)] }, broad, high);
    }

    static string HexOf(Rgba c) => $"#{c.R:x2}{c.G:x2}{c.B:x2}";

    static Picture WaystonePicture(int design)
    {
        Drawing mark = ForestDrawings.Marks[design].Colour;
        PixelCanvas colour = mark.Colour();
        return new Picture(colour, mark.OriginX, mark.OriginY) { ShadowWidth = 22, ShadowHeight = 9, ShadowTone = Shade };
    }
}
