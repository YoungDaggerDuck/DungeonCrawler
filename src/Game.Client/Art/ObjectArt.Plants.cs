// The low plants (decisions 0132 and 0133, the owner's asking of 23 December 2026; ObjectArt.cs is the hub): ferns, tall grass and dry grass, broad leaves, bushes, reeds, and for the desert agaves and dwarf palms.
//
// They are painted as the owner's tree and palm are: each stands on one small foot and fans up and out from it, in a few large leaves, light along their upper middle, with a rim of its own deepest tone all round. tools/mockups/greenery.py
// draws them; export_plants.py writes them into ObjectArt.Plants.g.cs, with the shade under each. A plant grows a little north of its tile's south edge, and its leaves reach over the tiles beside it.
//
// Bushes come in colours. Half of them are plain; what the others wear (berries, roses, may, gold) goes by a slow field over the world, so that bushes near each other wear the same.

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ObjectArt
{
    /// <summary>A design of a plant: its colours by letter, its picture's rows and its shade's rows over one box ('.' for nothing), and the middle of its tile's south edge in that box.</summary>
    sealed record Plant((char Letter, string Hex)[] Colours, string[] Picture, string[] Shade, int OriginX, int OriginY);

    /// <summary>True for a kind of plant drawn here.</summary>
    public static bool IsPlant(ushort kind) => TableOf(kind) != null;

    static Plant[]? TableOf(ushort kind) => kind switch
    {
        Tiles.Fern => FernTable,
        Tiles.TallGrass => TallGrassTable,
        Tiles.DryGrass => DryGrassTable,
        Tiles.Fanleaf => BroadleafTable,
        Tiles.Bush => BushTable,
        Tiles.Reeds => ReedsTable,
        Tiles.Agave => AgaveTable,
        Tiles.DwarfPalm => DwarfPalmTable,
        _ => null,
    };

    // What grows in the sand throws a warm shade, as a palm does (decision 0107).
    static bool OnSand(ushort kind) => kind is Tiles.Agave or Tiles.DwarfPalm or Tiles.DryGrass;

    static Picture PlantPicture(ushort kind, int design)
    {
        Plant[] table = TableOf(kind)!;
        Plant p = table[design % table.Length];
        var colours = p.Colours.ToDictionary(c => c.Letter, c => Rgba.Hex(c.Hex));
        int width = p.Picture[0].Length, height = p.Picture.Length;
        (PixelCanvas colour, PixelCanvas shade) = (new PixelCanvas(width, height), new PixelCanvas(width, height));
        Rgba tone = (OnSand(kind) ? SandShade : ArtLibrary.ShadeGreen).WithAlpha(CastLight);
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                if (p.Picture[y][x] != '.') colour.SetPixel(x, y, colours[p.Picture[y][x]]);
                if (p.Shade[y][x] != '.') shade.SetPixel(x, y, p.Shade[y][x] == '@' ? tone.WithAlpha(CastDeep) : tone);
            }
        return new Picture(colour, p.OriginX, p.OriginY) { Cast = shade };
    }

    /// <summary>Where each colour of bush begins in the table, and how many designs it has: plain, in berry, in rose, in may, gold.</summary>
    static readonly (int From, int Many)[] BushColours = [(0, 4), (4, 2), (6, 2), (8, 2), (10, 2)];

    /// <summary>The design of a bush at a tile: every other one plain, and what the rest wear by a field that turns over some ten tiles.</summary>
    public static int BushDesignAt(int x, int y)
    {
        int field = Noise.Lattice(x, y, 3, 0xB0B5), wears = (Hash.Bits(x, y, 0xB0B6) & 1) == 0 ? 0 : field < 96 ? 1 : field < 128 ? 2 : field < 160 ? 3 : 4;
        (int from, int many) = BushColours[wears];
        return from + Hash.Below(x, y, 0xD351, many);
    }
}
