// What stands in the silver meadow and at the warm lagoon (decisions 0175 and 0176; ObjectArt.cs is the hub), as the owner approved both on 27 December 2026 (tools/mockups/borderland2.py). What is new there was sculpted by the mock-up and is written out by export_border.py (BorderDrawings.g.cs): the ember tree with
// what has fallen from it, the low flower, warm and cold, the black boulders and an island's great stone. The rest is the game's own with ash on it: the owner's broadleaf and birch, the ferns and the bushes, each leaf's green turned to silver as light as it was, bark and all else as it is.
//
// A boulder is bare or has moss over it, and stands on the ground or with its foot in the water: which, its place says and the ground it is on (BoulderShapeAt).

using Engine;
using Engine.Graphics;
using Game.Content;
using Game.Worlds;

namespace Game.Art;

public static partial class ObjectArt
{
    /// <summary>The shade things throw on silver grass, and on the lagoon's black sand and its water.</summary>
    public static readonly Rgba SilverShade = Rgba.Hex("#2a4250"), BlackShade = Rgba.Hex("#16151f");

    // The silver of leaves, dark to light; and of grass, as TerrainLooks has it.
    static readonly string[] silverLeaf = ["#4d7482", "#6b98a4", "#93bfc3", "#bcdcd9", "#e0f4ed", "#fbfffa"];
    static readonly Rgba[] silverLeaves = [.. silverLeaf.Select(Rgba.Hex)], silverGrass = [.. new[] { "#64858c", "#759599", "#84a7a7", "#97b9b4", "#b7d4ca" }.Select(Rgba.Hex)];

    static bool OfBorderPlaces(ushort kind) => kind is Tiles.EmberTree or Tiles.EmberTreeSide or Tiles.Emberheart or Tiles.Moonheart or Tiles.CutEmberheart or Tiles.CutMoonheart or Tiles.SilverTree or Tiles.SilverBirch or Tiles.BlackBoulder or Tiles.IsleStone or Tiles.LagoonPads;

    static readonly int emberTrees = BorderDrawings.Trees.Length, hearts = BorderDrawings.Warm.Length, heartLeaves = BorderDrawings.Leaves.Length, blackBoulders = BorderDrawings.Bare.Length, isles = BorderDrawings.Isles.Length;

    static int BorderDesigns(ushort kind) => kind switch
    {
        Tiles.EmberTree => emberTrees,
        Tiles.EmberTreeSide => 1,
        Tiles.Emberheart or Tiles.Moonheart => hearts,
        Tiles.CutEmberheart or Tiles.CutMoonheart => heartLeaves,
        Tiles.SilverTree => BroadleafDesigns,
        Tiles.SilverBirch => DrawnBirchDesigns,
        Tiles.BlackBoulder => 4 * blackBoulders,
        Tiles.IsleStone => 2 * isles,
        _ => LilyPadsDesigns,
    };

    static Picture BorderPicture(ushort kind, int number)
    {
        if (Tiles.Of(kind).Unseen) return new Picture(new PixelCanvas(1, 1), 0, 1);
        switch (kind)
        {
            case Tiles.EmberTree:
            {
                // On one large sheet, so that what has fallen lies all round its foot.
                const int wide = 160, high = 168, footX = 80, footY = 114;
                Drawing tree = BorderDrawings.Trees[number], fell = BorderDrawings.Fallen[number % BorderDrawings.Fallen.Length];
                var ground = new PixelCanvas(wide, high);
                ground.DrawImage(fell.Colour(), footX - fell.OriginX, footY - fell.OriginY);
                PixelCanvas colour = Placed(tree.Colour(), wide, high, footX - tree.OriginX, footY - tree.OriginY);
                return new Picture(colour, footX, footY, Placed(tree.Shining()!, wide, high, footX - tree.OriginX, footY - tree.OriginY)) { Ground = ground, Cast = Cast(colour, 0, SilverShade) };
            }
            case Tiles.Emberheart or Tiles.Moonheart:
                return Low((kind == Tiles.Emberheart ? BorderDrawings.Warm : BorderDrawings.Cold)[number]);
            case Tiles.CutEmberheart or Tiles.CutMoonheart:
                return Low(BorderDrawings.Leaves[number]);
            case Tiles.SilverTree or Tiles.SilverBirch:
            {
                Picture tree = kind == Tiles.SilverTree ? DrawnLeafTree(number) : DrawnBirch(number, false);
                PixelCanvas colour = Silvered(tree.Colour, silverLeaves, true);
                return tree with { Colour = colour, Ground = tree.Ground == null ? null : Silvered(tree.Ground, silverGrass, false), Dappled = false, ShadowWidth = 0, Cast = Cast(colour, 0, SilverShade) };
            }
            case Tiles.BlackBoulder:
            {
                bool mossy = number / blackBoulders % 2 == 1, sunk = number / blackBoulders >= 2;
                Drawing stone = (sunk ? mossy ? BorderDrawings.MossySunk : BorderDrawings.BareSunk : mossy ? BorderDrawings.Mossy : BorderDrawings.Bare)[number % blackBoulders];
                PixelCanvas colour = stone.Colour();
                // (What stands in the water has its shade in that: OpenWater.Things.cs.)
                return new Picture(colour, stone.OriginX, stone.OriginY) { Cast = sunk ? null : Cast(colour, 0, BlackShade) };
            }
            case Tiles.IsleStone:
            {
                Drawing stone = BorderDrawings.Isles[number / 2];
                PixelCanvas colour = stone.Colour(), cast = Cast(colour, 0, BlackShade);
                bool west = number % 2 == 0;
                int cut = stone.OriginX, from = west ? 0 : cut;
                return new Picture(Crop(colour, from, west ? cut : colour.Width - cut), west ? cut - Look.TS / 2 : Look.TS / 2, stone.OriginY) { Cast = Crop(cast, from, west ? cut : cast.Width - cut) };
            }
            default:
                return LilyPads(number);
        }

        static Picture Low(Drawing drawn)
        {
            PixelCanvas colour = drawn.Colour();
            return new Picture(colour, drawn.OriginX, drawn.OriginY, drawn.Shining()) { Cast = Cast(colour, 0, SilverShade) };
        }
    }

    static PixelCanvas Placed(PixelCanvas picture, int wide, int high, int x, int y)
    {
        var sheet = new PixelCanvas(wide, high);
        sheet.DrawImage(picture, x, y);
        return sheet;
    }

    /// <summary>The number of the picture of a black boulder at a tile: its design by its place, bare or with moss over it (never in the silver meadow; at the lagoon two in five), and with its foot in the water where that is what it stands in.</summary>
    static int BoulderShapeAt(World world, int x, int y)
    {
        ushort ground = world.GetTile(TileLayer.Ground, x, y);
        bool mossy = Tiles.IsLagoon(ground) && Hash.Below(x, y, 0xD35F, 5) < 2;
        return Hash.Below(x, y, 0xD35E, blackBoulders) + (mossy ? blackBoulders : 0) + (ground == Tiles.LagoonWater ? 2 * blackBoulders : 0);
    }

    // A picture whose green is silver, or all of it: each tone to the one as light among those, its darkest few pixels to the darkest and its lightest few to the lightest.
    static PixelCanvas Silvered(PixelCanvas picture, Rgba[] to, bool greenAlone)
    {
        static double Light(Rgba c) => 0.30 * c.R + 0.59 * c.G + 0.11 * c.B;
        static bool Green(Rgba c) => (c.G > c.R + 5 && c.G > c.B + 5) || c.G > c.R + 14;
        var lights = new List<double>();
        for (int y = 0; y < picture.Height; y++)
            for (int x = 0; x < picture.Width; x++)
                if (picture.GetPixel(x, y) is { A: > 0 } c && (!greenAlone || Green(c))) lights.Add(Light(c));
        lights.Sort();
        double low = lights[lights.Count * 3 / 100], high = Math.Max(low + 1, lights[lights.Count * 97 / 100]);
        var silver = new PixelCanvas(picture.Width, picture.Height);
        for (int y = 0; y < picture.Height; y++)
            for (int x = 0; x < picture.Width; x++)
            {
                Rgba c = picture.GetPixel(x, y);
                if (c.A == 0) continue;
                silver.SetPixel(x, y, greenAlone && !Green(c) ? c : to[(int)Math.Round(Math.Clamp((Light(c) - low) / (high - low), 0, 1) * (to.Length - 1))].WithAlpha(c.A));
            }
        return silver;
    }

    // ---- Ferns and bushes with ash on them ----

    // The bushes that wear nothing are the first of their table (BushColours).
    const int PlainBushes = 4;

    static readonly Lazy<Plant[]> silverFerns = new(() => [.. FernTable.Select(p => Turned(p, silverLeaf))]), cutSilverFerns = new(() => [.. CutFernTable.Select(p => Turned(p, silverLeaf))]);
    static readonly Lazy<Plant[]> silverBushes = new(() => [.. BushTable.Take(PlainBushes).Select(p => Turned(p, silverLeaf))]), cutSilverBushes = new(() => [.. CutBushTable.Select(p => Turned(p, silverLeaf))]);

    static bool OnSilver(ushort kind) => kind is Tiles.SilverFern or Tiles.CutSilverFern or Tiles.SilverBush or Tiles.CutSilverBush;
}
