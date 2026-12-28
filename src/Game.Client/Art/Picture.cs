// A picture of something that stands, with what the renderer needs to place it: which of its pixels sits on
// the thing's place on the ground (the middle of its feet), and, if it has one, the picture of its lit
// pixels, which is drawn after the light so that the dark never dims it (engine guide §5.10).

using Engine.Graphics;

namespace Game.Art;

public sealed record Picture(PixelCanvas Colour, int OriginX, int OriginY, PixelCanvas? Glow = null)
{
    public int Width => Colour.Width;
    public int Height => Colour.Height;

    /// <summary>How wide the thing's shadow on the ground is, in art pixels. 0 for none: a fence's rails run on, so it has none.</summary>
    public int ShadowWidth { get; init; }

    /// <summary>How high that shadow is; 0 for half its width, as most things' is. A broad crown's is flatter than that.</summary>
    public int ShadowHeight { get; init; }

    /// <summary>
    /// For a tree whose crown thins when the player stands behind it (decision 0082): how many rows of the picture, from
    /// its top, are crown. 0 for a thing that never thins.
    /// </summary>
    public int Thins { get; init; }

    /// <summary>
    /// True for a tree, whose shadow is the dappled shade of its crown (decision 0085): lumpy at its edge, with flecks of
    /// sun in it that stir as the crown sways, lying to the lower right of its foot.
    /// </summary>
    public bool Dappled { get; init; }

    /// <summary>
    /// What lies on the ground under it (decision 0091): earth broken open round its foot, a pebble, a chip. The same size
    /// and corner as its picture, drawn with the ground under everything that stands, before any shadow.
    /// </summary>
    public PixelCanvas? Ground { get; init; }

    /// <summary>
    /// The shadow the light casts from it (decision 0091, ObjectArt.Cast): its corner is the picture's, and it reaches past
    /// the picture to the right and down. A thing that has one is shadowed by it alone, not by ShadowWidth's oval.
    /// </summary>
    public PixelCanvas? Cast { get; init; }

    /// <summary>The tone of its shadow, if it is not the ink's: a tree's shade on grass is a deep green.</summary>
    public Rgba? ShadowTone { get; init; }

    /// <summary>How far north of its tile's south edge a thing's base line is, in art pixels: a door swung back against a wall.</summary>
    public int Back { get; init; }

    /// <summary>How it bends in the wind and as somebody walks through it, or null for what stands still (decision 0192).</summary>
    public Pliant? Ply { get; init; }

    /// <summary>
    /// Where down its tile it takes its light from: its middle, or over 1 for a thing that is seen as a wall's face is and is lit,
    /// as one is, by the floor at its foot (decision 0117).
    /// </summary>
    public double LitAt { get; init; } = 0.5;

    /// <summary>Where across its tile it takes its light from: its middle, or the edge two halves of one thing share, so that both are lit alike.</summary>
    public double LitAcross { get; init; } = 0.5;

    /// <summary>
    /// True if its glow is only what light behind it shines through (a door's window, a door's paper): it is drawn while
    /// the tile to the north is lit and is lighter than the foot of it.
    /// </summary>
    public bool Through { get; init; }

    /// <summary>The shadow's height as drawn: what is said, or half the width, and three at the least.</summary>
    public int ShadowHigh => ShadowHeight > 0 ? ShadowHeight : Math.Max(3, ShadowWidth / 2);

    /// <summary>
    /// How far anything of it reaches from its place on the ground (the middle of its feet), in art pixels: it, its glow, what lies under it and each of its shadows. Whoever draws it leaves it out only when none of that touches the
    /// view, so that nothing as broad as a long table comes into sight all at once (decision 0151).
    /// </summary>
    public (int Left, int Up, int Right, int Down) Reaches()
    {
        int right = Width, down = Height, wide = ShadowWidth;
        if (Glow != null) (right, down) = (Math.Max(right, Glow.Width), Math.Max(down, Glow.Height));
        if (Ground != null) (right, down) = (Math.Max(right, Ground.Width), Math.Max(down, Ground.Height));
        if (Cast != null) (right, down) = (Math.Max(right, Cast.Width), Math.Max(down, Cast.Height));
        // An oval lies under its foot; a tree's shade a little to the right of it, and as far again down.
        return (Math.Max(OriginX, wide / 2 + 1), OriginY, Math.Max(right - OriginX, wide * 5 / 8 + 2), Math.Max(down - OriginY, wide > 0 ? Height - OriginY + ShadowHigh + 3 : 0));
    }

    /// <summary>The middle of the lit pixels, within the picture: where a halo is centred. Nothing if it has no glow.</summary>
    public (int X, int Y)? GlowCentre { get; } = MiddleOf(Glow);

    static (int X, int Y)? MiddleOf(PixelCanvas? glow)
    {
        if (glow == null) return null;
        int x0 = int.MaxValue, y0 = int.MaxValue, x1 = -1, y1 = -1;
        for (int y = 0; y < glow.Height; y++)
        {
            for (int x = 0; x < glow.Width; x++)
            {
                if (glow.GetPacked(x, y) == 0) continue;
                (x0, y0, x1, y1) = (Math.Min(x0, x), Math.Min(y0, y), Math.Max(x1, x), Math.Max(y1, y));
            }
        }
        return x1 < 0 ? null : ((x0 + x1 + 1) / 2, (y0 + y1 + 1) / 2);
    }
}
