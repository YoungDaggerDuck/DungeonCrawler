// The cherry of the blossom groves (decision 0135; ObjectArt.cs is the hub), and the bare tree it becomes when its blossoms are gathered. (The meadow's trees and the skywell's palms, the owner's own, are in ObjectArt.Trees.Licensed.cs.)
//
// It is the owner's own tree in bloom, made its own: the crown is theirs with its clumps nudged, its edge soft, single flowers on it; the trunk is a cherry's, banded and redder. There are two, one upright and one that leans, its crown with it, each in flower
// two ways: tools/mockups/blossoms.py draws them and export_blossom.py writes them into ObjectArt.Blossom.g.cs, with the petals round the foot as its ground; its shade is a flat round of leaves (CrownShade). Which stands where goes by the tile (PictureAt), and the bare tree there is the same one. It
// does not sway, as the owner's trees do not; its petals fall all the while.

using Engine;
using Engine.Graphics;

namespace Game.Art;

public static partial class ObjectArt
{
    /// <summary>How many frames a crown that sways has.</summary>
    public const int SwayFrames = 3;

    /// <summary>How many designs the blossom tree has; the bare tree has as many.</summary>
    public static int TreeDesigns => BlossomDesignsTable.Length;

    /// <summary>A tree in bloom, one of TreeDesigns. It stands and stops feet.</summary>
    public static Picture BlossomTree(int design)
    {
        Picture tree = Drawn(BlossomDesignsTable[design % TreeDesigns], 40, 12);
        return tree with { Dappled = false, Cast = CrownShade(tree, 23, 10, design) };
    }

    /// <summary>A tree whose blossoms were gathered (decision 0076): the same trunk, its boughs bare, a few buds. It stops feet.</summary>
    public static Picture BareTree(int design)
    {
        Picture tree = Drawn(BareDesignsTable[design % TreeDesigns], 26, 9);
        return tree with { Dappled = false, Cast = CrownShade(tree, 13, 5, design) };
    }

    // The shade of a cherry's crown: a flat round of leaves about its foot, its edge their tips, deeper in its middle, with a few spots of day in it. Over the tree's own box.
    static PixelCanvas CrownShade(Picture tree, int across, int down, int design)
    {
        var shade = new PixelCanvas(tree.Width, tree.Height);
        double cx = tree.OriginX + 1, cy = tree.OriginY - 4;
        for (int y = 0; y < tree.Height; y++)
            for (int x = 0; x < tree.Width; x++)
            {
                double u = (x + 0.5 - cx) / across, v = (y + 0.5 - cy) / down, far = Math.Sqrt(u * u + v * v);
                // The tips of leaves: clumps of three pixels by two that reach out or fall short.
                double tip = (Hash.Below((x + 90) / 3, (y + 90) / 2, 0x5AD0 + design, 100) - 50) * 0.0036;
                if (far > 0.90 + tip) continue;
                bool day = far > 0.35 && Hash.Below((x + 91) / 3, (y + 90) / 2, 0x5AD9 + design, 100) < 7;
                if (!day) shade.SetPixel(x, y, ArtLibrary.ShadeGreen.WithAlpha(far < 0.58 + tip ? CastDeep : CastLight));
            }
        return shade;
    }

    /// <summary>How many petals a kind sheds into the air at once (decision 0076): a blossom tree three, else none.</summary>
    public static int Sheds(ushort kind) => kind is Game.Content.Tiles.BlossomTree or Game.Content.Tiles.AmberTree ? 3 : 0;

    /// <summary>How many looks a petal in the air has: two of a blossom's, and three of a leaf in autumn; and which one a tree sheds.</summary>
    public const int PetalLooks = 5;
    public static int ShedLook(ushort kind, int petal) => kind == Game.Content.Tiles.AmberTree ? 2 + petal % 3 : petal % 2;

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
