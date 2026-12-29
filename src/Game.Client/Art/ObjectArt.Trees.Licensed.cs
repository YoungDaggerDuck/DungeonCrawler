// The owner's own trees, as they landed on them on 20 December 2026 (decision 0103, amending 0090; ObjectArt.cs is the
// hub): the meadow's broadleaf (their regular tree), its birch and a golden birch, and the skywell's four palms, written
// into ObjectArt.Trees.g.cs by tools/mockups/export_trees.py from docs/art/licensed/07-trees.png and 08-palms.png as a
// palette and rows of letters, leaves in lower case and bark in upper case, and each its patch of darker grass as the rows
// of its ground. Here they are made pictures. A kind with more than one design takes it by a hash of the tile.

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ObjectArt
{
    /// <summary>
    /// A drawn tree: its colours by letter, its rows of letters ('.' for nothing) and the rows of its ground (its patch of
    /// grass, drawn with the ground under all that stands), the same size.
    /// </summary>
    sealed record DrawnTree((char Letter, string Hex)[] Colours, string[] Rows, string[] Ground);

    /// <summary>How many designs the broadleaf, the birch, the golden birch and the palm have.</summary>
    public static int BroadleafDesigns => BroadleafDesignsTable.Length;
    public static int DrawnBirchDesigns => BirchDesignsTable.Length;
    public static int GoldenBirchDesigns => GoldenBirchDesignsTable.Length;
    public static int PalmDesigns => PalmDesignsTable.Length;

    /// <summary>The design of a broadleaf or a birch at a tile: by a hash of the tile (each has one design for now).</summary>
    public static int DrawnTreeDesignAt(ushort kind, int x, int y) => Hash.Below(x, y, 0xD351, Designs(kind));

    /// <summary>The broadleaf (decision 0103), one of BroadleafDesigns. It stands and stops feet.</summary>
    public static Picture DrawnLeafTree(int design) => Drawn(BroadleafDesignsTable[design % BroadleafDesigns], 40, 12);

    /// <summary>A birch (decision 0103), one of DrawnBirchDesigns, or a golden one. It stands and stops feet.</summary>
    public static Picture DrawnBirch(int design, bool golden) => golden
        ? Drawn(GoldenBirchDesignsTable[design % GoldenBirchDesigns], 36, 11)
        : Drawn(BirchDesignsTable[design % DrawnBirchDesigns], 36, 11);

    /// <summary>
    /// The skywell's palm (decision 0103), one of PalmDesigns: round, round in flower, feather, feather in fruit. On its sand
    /// its shadow is warm, not the meadow's dappled green (decision 0107), and has the shape of its fronds (decision 0128, FrondShade).
    /// </summary>
    public static Picture DrawnPalm(int design)
    {
        Picture palm = Drawn(PalmDesignsTable[design % PalmDesigns], 24, 7);
        return palm with { ShadowTone = SandShade, Cast = FrondShade(palm.OriginX, palm.OriginY, design % PalmDesigns) };
    }

    /// <summary>The shade a palm leaves on the skywell's sand (decision 0107): a warm brown, never the grass's green.</summary>
    public static readonly Rgba SandShade = Rgba.Hex("#6b4a2a");

    // The picture of a drawn tree: its foot the middle of its trunk's lowest row, its crown the rows that hold leaves. What lies on the ground
    // round it is drawn only where it is something that lies there (a cherry's petals): the patch of dark leaves they were drawn with was
    // seen as a shadow with jagged edges, and is gone (decision 0194).
    static Picture Drawn(DrawnTree tree, int shadowWide, int shadowHigh, bool lies = false)
    {
        int height = tree.Rows.Length, width = tree.Rows[0].Length;
        var colours = new Dictionary<char, Rgba>();
        foreach ((char letter, string hex) in tree.Colours) colours[letter] = Rgba.Hex(hex);
        var canvas = new PixelCanvas(width, height);
        var ground = new PixelCanvas(width, height);
        int crown = 0, low = -1;
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                char under = tree.Ground[y][x];
                if (under != '.') ground.SetPixel(x, y, colours[under]);
                char letter = tree.Rows[y][x];
                if (letter == '.') continue;
                canvas.SetPixel(x, y, colours[letter]);
                if (char.IsLower(letter) || char.IsDigit(letter)) crown = y + 1;
                else low = y;
            }
        // The foot: the middle of the bark in its lowest row.
        int first = -1, last = -1;
        if (low >= 0)
            for (int x = 0; x < width; x++)
            {
                char c = tree.Rows[low][x];
                if (c != '.' && !char.IsLower(c) && !char.IsDigit(c)) (first, last) = (first < 0 ? x : first, x);
            }
        int foot = first < 0 ? width / 2 : (first + last + 1) / 2;
        return new Picture(canvas, foot, (low < 0 ? height - 1 : low) + 3)
        {
            ShadowWidth = shadowWide, ShadowHeight = shadowHigh, ShadowTone = Shade, Thins = crown, Ground = lies ? ground : null,
        };
    }
}
