// Where what one walks through stands in its tile (decision 0191; ObjectArt.cs is the hub): on the very bottom of it. Whoever has their feet lower on the screen is in front: that is all there is to who hides whom, and it is told from the south side of a tile. The plants stood three to five
// pixels over that side, so somebody a pixel or two before a fern's foot was drawn behind the fern (the owner, 28 December 2026: "we need to make sure foliage always is at the very bottom of its tile ... character is both further down (feet) yet still behind?").

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ObjectArt
{
    /// <summary>
    /// True for what grows and stands and that one walks through: grass, ferns, flowers, reeds, mushrooms, moss in clumps, and the flowers of stone and small crystals of the hollows. (What floats on water does not stand, and roots lie; a bush or a tree stops feet; and what lies about in the Blushgrove is laid pixel by pixel.)
    /// </summary>
    public static bool IsFoliage(ushort kind) => !Tiles.Of(kind).Blocks && kind is not (Tiles.LilyPads or Tiles.LagoonPads or Tiles.FloatingDewleaf or Tiles.GroveBit or Tiles.Roots or Tiles.RootStump)
        && (IsPlant(kind) || Tiles.Of(kind).Family == "leaf" || OfHollows(kind) && !LiesFlat(kind));

    // Of the hollows' small things, those that lie on the floor.
    static bool LiesFlat(ushort kind) => kind is Tiles.CavePearls or Tiles.PearlNest;

    // What else one walks over, that has a height of its own: it stays where it was put in its tile, and is told by where one sees it end.
    static bool LiesAbout(ushort kind) => kind is Tiles.Roots or Tiles.RootStump or Tiles.Pebbles or Tiles.ShorePebbles or Tiles.Potsherds or Tiles.LetterBottle or Tiles.GreatShell || LiesFlat(kind);

    static Picture OnItsFoot(ushort kind, Picture picture)
    {
        bool foliage = IsFoliage(kind);
        if (!foliage && !LiesAbout(kind)) return picture;
        int foot = FootOf(picture.Colour);
        if (foot < 0 || foot == picture.OriginY) return picture;
        return foliage ? picture with { OriginY = foot } : picture with { Back = picture.OriginY - foot };
    }

    /// <summary>The row under the lowest pixel of a picture that is wholly there; -1 for an empty one.</summary>
    public static int FootOf(PixelCanvas colour)
    {
        ReadOnlySpan<uint> pixels = colour.Pixels;
        for (int i = pixels.Length - 1; i >= 0; i--)
            if (pixels[i] >> 24 > 127) return i / colour.Width + 1;
        return -1;
    }
}
