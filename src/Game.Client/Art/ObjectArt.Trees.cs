// Every tree of the meadows, the groves, the woods and the sands (ObjectArt.cs is the hub): broadleaf, birch and golden birch, cherry in bloom and bare, palm, spruce, and the young ones; the same in other leaves are in ObjectArt.Forest.cs, .Borders.cs and .Tavern.cs.
//
// They are made of the owner's own trees (decisions 0090, 0103 and 0135, docs/art/licensed): of their leaves, one by one, laid in round bunches, each bunch lit from the upper left and deep between it and the next, with no line round anything (decision 0276; the owner, 1 January 2027: "They need to match our new no outline more 3d look",
// and "our old leaf art was better"). tools/mockups/oldleaf_trees.py draws them, export_trees.py writes them into ObjectArt.Trees.g.cs and ObjectArt.Blossom.g.cs as a palette and rows of letters. Here they are made pictures. Which of its designs stands at a tile goes by the tile. The wind bends them (ObjectArt.Pliant.cs); their shade is one plain round (CrownShade).

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ObjectArt
{
    /// <summary>A drawn tree: its colours by letter (leaves, flowers and buds small letters and digits, wood and fruit capitals), its rows of letters ('.' for nothing), the rows of its ground (a cherry's fallen petals; none for the others), and in which column the middle of its foot is.</summary>
    sealed record DrawnTree((char Letter, string Hex)[] Colours, string[] Rows, string[] Ground, int Foot);

    /// <summary>What a tree's shade is made of on grass.</summary>
    public static readonly Rgba Shade = Rgba.Hex("#0f3a16");

    /// <summary>The shade a palm leaves on sand (decision 0107): a warm brown, never the grass's green.</summary>
    public static readonly Rgba SandShade = Rgba.Hex("#6b4a2a");

    /// <summary>How many designs each has. A bare tree has as many as the cherry in bloom, a golden birch as many as the birch: the one is the other, tile for tile.</summary>
    public static int BroadleafDesigns => BroadleafDesignsTable.Length;
    public static int BirchDesigns => BirchDesignsTable.Length;
    public static int GoldenBirchDesigns => GoldenBirchDesignsTable.Length;
    public static int PalmDesigns => PalmDesignsTable.Length;
    public static int TreeDesigns => BlossomDesignsTable.Length;
    public static int SpruceDesigns => SpruceDesignsTable.Length;
    public static int YoungTreeDesigns => YoungTreeDesignsTable.Length;
    public static int YoungSpruceDesigns => YoungSpruceDesignsTable.Length;

    /// <summary>The design of a broadleaf or a birch at a tile: by a hash of the tile.</summary>
    public static int DrawnTreeDesignAt(ushort kind, int x, int y) => Hash.Below(x, y, 0xD351, Designs(kind));

    /// <summary>Each of them stands and stops feet.</summary>
    public static Picture Broadleaf(int design) => Drawn(BroadleafDesignsTable[design % BroadleafDesigns], 40, 12);
    public static Picture Birch(int design, bool golden) => Drawn(golden ? GoldenBirchDesignsTable[design % GoldenBirchDesigns] : BirchDesignsTable[design % BirchDesigns], 36, 11);
    public static Picture Spruce(int design) => Drawn(SpruceDesignsTable[design % SpruceDesigns], 30, 11);
    public static Picture YoungTree(int design) => Drawn(YoungTreeDesignsTable[design % YoungTreeDesigns], 22, 8);
    public static Picture YoungSpruce(int design) => Drawn(YoungSpruceDesignsTable[design % YoungSpruceDesigns], 20, 8);
    public static Picture BlossomTree(int design) => Drawn(BlossomDesignsTable[design % TreeDesigns], 40, 12);

    /// <summary>Trees built as the broadleaf is, in other leaves (decision 0276): under snow, hung with moss, and bearing fruit, of which there are so many to each fruit.</summary>
    const int FruitsEach = 2;
    static Picture Crowned(DrawnTree[] table, int design) => Drawn(table[design % table.Length], 40, 12);

    /// <summary>A cherry whose blossoms were gathered (decision 0076): the same trunk, its boughs bare, buds at their ends.</summary>
    public static Picture BareTree(int design) => Drawn(BareDesignsTable[design % TreeDesigns], 26, 9);

    /// <summary>A palm: thick round leaves, or torn ones, some with coconuts or dates. On its sand its shade is warm (decision 0107) and has the shape of its leaves (decision 0128, FrondShade).</summary>
    public static Picture Palm(int design)
    {
        Picture palm = Drawn(PalmDesignsTable[design % PalmDesigns], 24, 7);
        return palm with { ShadowTone = SandShade, Cast = FrondShade(palm.OriginX, palm.OriginY, design % PalmDesigns) };
    }

    // The picture of a drawn tree. Its lowest root ends three pixels over its tile's near edge.
    static Picture Drawn(DrawnTree tree, int shadowWide, int shadowHigh)
    {
        int height = tree.Rows.Length, width = tree.Rows[0].Length, low = 0;
        var colours = new Dictionary<char, Rgba>();
        foreach ((char letter, string hex) in tree.Colours) colours[letter] = Rgba.Hex(hex);
        var canvas = new PixelCanvas(width, height);
        PixelCanvas? ground = tree.Ground.Length > 0 ? new PixelCanvas(width, height) : null;
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                if (ground != null && tree.Ground[y][x] is var under and not '.') ground.SetPixel(x, y, colours[under]);
                if (tree.Rows[y][x] is not (var letter and not '.')) continue;
                canvas.SetPixel(x, y, colours[letter]);
                if (!Leafy(letter)) low = y;
            }
        return new Picture(canvas, tree.Foot, low + 3) { ShadowWidth = shadowWide, ShadowHeight = shadowHigh, ShadowTone = Shade, Ground = ground };
    }

    /// <summary>How many petals a kind sheds into the air at once (decision 0076): a blossom tree three, else none.</summary>
    public static int Sheds(ushort kind) => kind is Game.Content.Tiles.BlossomTree or Game.Content.Tiles.AmberTree or Game.Content.Tiles.RedTree or Game.Content.Tiles.FlameTree ? 3 : 0;

    /// <summary>How many looks a petal in the air has: two of a blossom's, and three of a leaf in autumn; and which one a tree sheds.</summary>
    public const int PetalLooks = 5;
    public static int ShedLook(ushort kind, int petal) => kind is Game.Content.Tiles.AmberTree or Game.Content.Tiles.RedTree or Game.Content.Tiles.FlameTree ? 2 + petal % 3 : petal % 2;

    /// <summary>A petal in the air: two or three pixels across and two down, in two of the blossom's tones, hard-edged.</summary>
    public static PixelCanvas Petal(int look)
    {
        Rgba[] b = Palette.Blossom;
        var pal = new Pal { { 'P', b[5] }, { 'p', b[4] }, { 'r', b[3] } };
        if (look >= 2) (pal['P'], pal['p'], pal['r']) = (Rendering.Strewn.Leaves.Tones[look - 2][3], Rendering.Strewn.Leaves.Tones[look - 2][2], Rendering.Strewn.Leaves.Tones[look - 2][1]);
        return Sprites.Sprite(look % 2 == 0 ? ["Pp", "pr"] : ["Pp.", ".pr"], pal);
    }

    /// <summary>
    /// Where a petal shed by a tree at (x, y) is at a moment (decision 0076), in art pixels from the middle of the tree's
    /// foot: across, how far south of the foot it will land (its base line), how high above that it is, and whether it
    /// shows. Each falls from the crown with a sway from side to side in a loop of four to six seconds, out of step with
    /// the next by a hash, and is hidden for the last part of the loop, when it would lie on the grass. A function of the
    /// clock and the place: nothing is stored.
    /// </summary>
    public static (double Across, double South, double Height, bool Shown) PetalAt(int x, int y, int petal, double clock)
    {
        uint h = Hash.Bits(x * 3 + petal, y, 0x9E7A);
        double period = 4 + (h & 0xFF) / 128.0, phase = (h >> 8 & 0xFF) / 255.0;
        double t = clock / period + phase;
        int loop = (int)Math.Floor(t);
        t -= loop;
        uint l = Hash.Bits(x * 3 + petal, y + loop * 7919, 0x9E7B);
        double from = (int)(l % 37) - 18, south = (int)(l >> 5 & 15) - 4, top = 24 + (l >> 9 & 15);
        const double Falls = 0.85;
        if (t >= Falls) return (from, south, 0, false);
        double f = t / Falls;
        double across = from + (from >= 0 ? 4 : -4) * f + 2.5 * Math.Sin((f * 2.2 + phase) * Math.Tau);
        return (Math.Round(across), south, Math.Round(top * (1 - f)), true);
    }
}
