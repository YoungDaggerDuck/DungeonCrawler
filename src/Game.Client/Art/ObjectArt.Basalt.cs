// What stands about of basalt in columns (decision 0172; ObjectArt.cs is the hub): stubs broken off low on one tile, stands on two, and great ones on four by two; each cold, or with something still glowing low down between its columns. They are
// sculpted by the mock-up the owner chose (tools/mockups/basalt.py) and written out by export_basalt.py (BasaltDrawings.g.cs), bare, partly green and green all over; which, a tile's state says (Tiles.OwnOf), and which of the designs, its place.
//
// A thing over several tiles is painted whole and cut at the lines between them, picture and shade alike, so that its parts meet exactly. The tiles of its front row show it; those behind show nothing.
//
// And the ferns that grow there, the game's own turned gold and rust.

using Engine;
using Engine.Graphics;
using Game.Content;
using Game.Worlds;

namespace Game.Art;

public static partial class ObjectArt
{
    static bool OfBasalt(ushort kind) => kind is >= Tiles.ColumnStub and <= Tiles.GreatEmbers;

    static readonly Lazy<Drawing[][]> basalts = new(() => [BasaltDrawings.Stubs, BasaltDrawings.EmberStubs, BasaltDrawings.Stands, BasaltDrawings.EmberStands, BasaltDrawings.Greats, BasaltDrawings.EmberGreats]);

    // How many designs a kind has, whatever its green; and how many greens.
    static int BasaltShapes(ushort kind) => kind <= Tiles.EmberStub ? BasaltDrawings.StubDesigns : kind <= Tiles.EmberStand ? BasaltDrawings.StandDesigns : BasaltDrawings.GreatDesigns;
    static int BasaltGreens(ushort kind) => kind is Tiles.EmberStub or Tiles.EmberStand or Tiles.GreatEmbers ? BasaltDrawings.EmberGreens : BasaltDrawings.Greens;

    static int BasaltDesigns(ushort kind) => BasaltGreens(kind) * BasaltShapes(kind) * Tiles.Of(kind).Wide;

    /// <summary>The number of the picture a tile of a thing of basalt shows: how green, which design by the place of its west end, and which part.</summary>
    static int BasaltShapeAt(World world, ushort kind, int x, int y)
    {
        byte state = world.GetState(TileLayer.Object, x, y);
        (int east, int north) = Tiles.PartOf(kind, state);
        int green = Math.Min(Tiles.OwnOf(state), BasaltGreens(kind) - 1), design = Hash.Below(x - east, y + north, 0xD35D, BasaltShapes(kind));
        return (green * BasaltShapes(kind) + design) * Tiles.Of(kind).Wide + east;
    }

    static Picture BasaltPicture(ushort kind, int number)
    {
        int wide = Tiles.Of(kind).Wide, east = number % wide;
        Drawing drawn = basalts.Value[kind - Tiles.ColumnStub][number / wide];
        PixelCanvas colour = drawn.Colour(), cast = Cast(colour, 0, ShadePlum);
        PixelCanvas? glow = drawn.Shining();
        if (wide == 1) return new Picture(colour, drawn.OriginX, drawn.OriginY, glow) { Cast = cast };
        int west = drawn.OriginX - wide * Look.TS / 2 + east * Look.TS, from = east == 0 ? 0 : west, to = east == wide - 1 ? colour.Width : west + Look.TS;
        return new Picture(Crop(colour, from, to - from), west + Look.TS / 2 - from, drawn.OriginY, glow == null ? null : Crop(glow, from, to - from))
        {
            Cast = Crop(cast, from, east == wide - 1 ? cast.Width - from : to - from),
        };
    }

    // ---- Ferns turned gold ----

    static readonly string[] goldLeaf = ["#3a2420", "#6e3a22", "#a65f26", "#d8942f", "#f3c44c", "#ffe88e"], rustLeaf = ["#34201f", "#5e2c22", "#933f24", "#c8602a", "#ea8f3e", "#ffc673"];
    static readonly Lazy<Plant[]> goldFerns = new(() => [.. FernTable.SelectMany(p => new[] { Turned(p, goldLeaf), Turned(p, rustLeaf) })]);
    static readonly Lazy<Plant[]> cutGoldFerns = new(() => [.. CutFernTable.SelectMany(p => new[] { Turned(p, goldLeaf), Turned(p, rustLeaf) })]);

    // A plant in other tones: each of its own to the one as light among those, its darkest few pixels to the darkest and its lightest few to the lightest.
    static Plant Turned(Plant plant, string[] to)
    {
        static double Light(string hex) => Rgba.Hex(hex) is var c ? 0.30 * c.R + 0.59 * c.G + 0.11 * c.B : 0;
        var light = plant.Colours.ToDictionary(c => c.Letter, c => Light(c.Hex));
        double[] all = [.. plant.Picture.SelectMany(r => r).Where(light.ContainsKey).Select(c => light[c]).Order()];
        double low = all[all.Length * 3 / 100], high = Math.Max(low + 1, all[all.Length * 97 / 100]);
        return plant with { Colours = [.. plant.Colours.Select(c => (c.Letter, to[(int)Math.Round(Math.Clamp((light[c.Letter] - low) / (high - low), 0, 1) * (to.Length - 1))]))] };
    }
}
