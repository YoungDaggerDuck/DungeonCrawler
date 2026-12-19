// The meadow's broadleaf and birch as the owner chose them on 19 December 2026 (decision 0090; ObjectArt.cs is the hub):
// pictures worked from the picture licensed to the owner (docs/art/licensed/01-trees.png) in the mock-ups they picked,
// written into ObjectArt.Trees.g.cs by tools/mockups/export_trees.py as a palette and rows of letters, leaves in lower case
// and bark in upper case. Here they are made pictures, and a tree's design is chosen by its place so that trees near each
// other are mostly of one colouring (a slow field over the world) and of different shapes (a hash of the tile).

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ObjectArt
{
    /// <summary>A drawn tree: its colours by letter, and its rows of letters ('.' for nothing), its foot at the bottom.</summary>
    sealed record DrawnTree((char Letter, string Hex)[] Colours, string[] Rows);

    /// <summary>How many designs the broadleaf, the birch and the golden birch have.</summary>
    public static int BroadleafDesigns => BroadleafDesignsTable.Length;
    public static int DrawnBirchDesigns => BirchDesignsTable.Length;
    public static int GoldenBirchDesigns => GoldenBirchDesignsTable.Length;

    /// <summary>
    /// The colourings of each kind, as groups of its designs, and the share of the slow field each group takes, in 256ths:
    /// the broadleaf's plain greens, then forest, emerald and olive; the birch's plain greens, then yellower, bluer and
    /// fresh. Neighbouring trees fall mostly in one group, so a stand reads as one kind of tree in one season of leaf.
    /// </summary>
    static readonly (int[] Designs, int Upto)[] BroadleafGroups = [([0, 1, 2, 3, 4, 8], 150), ([5, 9], 195), ([7], 225), ([6], 256)];
    static readonly (int[] Designs, int Upto)[] BirchGroups = [([0, 1, 4, 6, 8], 150), ([2, 7], 200), ([3], 228), ([5], 256)];

    /// <summary>The design of a broadleaf or a birch at a tile: its colouring by a field that turns over some eight tiles, its shape by the tile.</summary>
    public static int DrawnTreeDesignAt(ushort kind, int x, int y)
    {
        (int[] Designs, int Upto)[]? groups = kind == Tiles.LeafTree ? BroadleafGroups : kind == Tiles.Birch ? BirchGroups : null;
        if (groups == null) return Hash.Below(x, y, 0xD351, Designs(kind));
        int field = (Noise.Lattice(x, y, 3, 0x7EE5) * 2 + Noise.Lattice(x, y, 2, 0x7EE6)) / 3;
        foreach ((int[] designs, int upto) in groups)
            if (field < upto) return designs[Hash.Below(x, y, 0xD351, designs.Length)];
        return 0;
    }

    /// <summary>A broadleaf (decision 0090), one of BroadleafDesigns. It stands and stops feet.</summary>
    public static Picture DrawnLeafTree(int design) => Drawn(BroadleafDesignsTable[design % BroadleafDesigns], 40, 12);

    /// <summary>A birch (decision 0090), one of DrawnBirchDesigns, or a golden one. It stands and stops feet.</summary>
    public static Picture DrawnBirch(int design, bool golden) => golden
        ? Drawn(GoldenBirchDesignsTable[design % GoldenBirchDesigns], 36, 11)
        : Drawn(BirchDesignsTable[design % DrawnBirchDesigns], 36, 11);

    // The picture of a drawn tree: its foot the middle of its trunk's bottom row, its crown the rows that hold leaves.
    static Picture Drawn(DrawnTree tree, int shadowWide, int shadowHigh)
    {
        int height = tree.Rows.Length, width = tree.Rows[0].Length;
        var colours = new Dictionary<char, Rgba>();
        foreach ((char letter, string hex) in tree.Colours) colours[letter] = Rgba.Hex(hex);
        var canvas = new PixelCanvas(width, height);
        int crown = 0;
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                char letter = tree.Rows[y][x];
                if (letter == '.') continue;
                canvas.SetPixel(x, y, colours[letter]);
                if (char.IsLower(letter) || char.IsDigit(letter)) crown = y + 1;
            }
        // The foot: the middle of the bark in the bottom row.
        string bottom = tree.Rows[height - 1];
        int first = -1, last = -1;
        for (int x = 0; x < width; x++)
            if (char.IsUpper(bottom[x]) || (bottom[x] != '.' && !char.IsLower(bottom[x]) && !char.IsDigit(bottom[x])))
                (first, last) = (first < 0 ? x : first, x);
        int foot = first < 0 ? width / 2 : (first + last + 1) / 2;
        return new Picture(canvas, foot, height + 2) { ShadowWidth = shadowWide, ShadowHeight = shadowHigh, ShadowTone = Shade, Dappled = true, Thins = crown };
    }
}
