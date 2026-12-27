// The island's rocks (decisions 0163 and 0164; ObjectArt.cs is the hub): those that stand in its shallows, a tile each; its crags, a great stone with smaller ones against it over two tiles; and the boulders on
// its strand, with the pebbles beside them. Each is the owner's own kind of rock as the coast's mock-up sets it (CoastDrawings.g.cs, written by tools/mockups/export_coast.py): sculpted, a broad top in the light, wet along the foot where it
// stands in water. Its shade on the water is the sea's own dark, on the sand the sand's. Where each meets the water its own picture says (Waterlines.cs), and the sea breaks round it.

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ObjectArt
{
    // Counted once.
    static readonly int seaRocks = CoastDrawings.Rocks.Length, crags = CoastDrawings.Crags.Length, strandBoulders = CoastDrawings.Boulders.Length, shorePebbles = CoastDrawings.Pebbles.Length;

    /// <summary>How many designs a rock in the sea, a crag, a boulder on the strand and a handful of pebbles on sand have.</summary>
    public static int SeaRockDesigns => seaRocks;
    public static int CragDesigns => crags;
    public static int StrandBoulderDesigns => strandBoulders;
    public static int ShorePebblesDesigns => shorePebbles;

    /// <summary>The shade of what stands in the sea, on the water: the sea's own dark.</summary>
    public static readonly Rgba SeaShade = Rgba.Hex("#12344e");

    /// <summary>A rock that stands in the sea, one of SeaRockDesigns.</summary>
    public static Picture SeaRock(int design) => Stone(CoastDrawings.Rocks[design % seaRocks], SeaShade);

    /// <summary>A boulder on the strand's sand, one of StrandBoulderDesigns.</summary>
    public static Picture StrandBoulder(int design) => Stone(CoastDrawings.Boulders[design % strandBoulders], SandShade);

    /// <summary>Pebbles that lie on sand, a handful to a tile, one of ShorePebblesDesigns: the boulders' own stone, small. Feet go over them.</summary>
    public static Picture ShorePebbles(int design) => Stone(CoastDrawings.Pebbles[design % shorePebbles], SandShade);

    static Picture Stone(Drawing drawn, Rgba shade)
    {
        PixelCanvas colour = drawn.Colour();
        return new Picture(colour, drawn.OriginX, drawn.OriginY) { Cast = Cast(colour, 0, shade) };
    }

    /// <summary>A crag whole, as it stands over its two tiles, and where the middle of their south edge is in it.</summary>
    public static (PixelCanvas Colour, int OriginX, int OriginY) WholeCrag(int design)
    {
        Drawing drawn = CoastDrawings.Crags[design % crags];
        return (drawn.Colour(), drawn.OriginX, drawn.OriginY);
    }

    /// <summary>A piece of a crag: the part of the whole over its own tile, with what reaches past it, and its shade cut at the same line, so that the two pieces meet exactly (as a short log's do).</summary>
    static Picture CragPiece(ushort kind, int design)
    {
        (PixelCanvas colour, int cut, int originY) = WholeCrag(design);
        PixelCanvas cast = Cast(colour, 0, SeaShade);
        bool west = kind == Tiles.SeaCragWest;
        int from = west ? 0 : cut, wide = west ? cut : colour.Width - cut;
        return new Picture(Crop(colour, from, wide), west ? cut - Look.TS / 2 : Look.TS / 2, originY) { Cast = Crop(cast, from, west ? cut : cast.Width - cut) };
    }
}
