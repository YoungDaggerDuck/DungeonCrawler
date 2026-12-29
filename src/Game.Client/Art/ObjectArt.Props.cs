// What the places of people and of old things are furnished with (decision 0215; ObjectArt.cs is the hub; the drawings are PropDrawings.g.cs, written by tools/mockups/export_props.py). What lies over several tiles is painted whole and cut where its tiles meet, a piece to each tile of its front row, so that
// each is lit from its own tile and no line runs between them; what lies flat is cut into its tiles likewise.

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ObjectArt
{
    static bool OfProps(ushort kind) => kind is > Tiles.LastMine and <= Tiles.LastProp;

    // What it looks like is its tile's state: what is in a kettle, which part of a rug a tile is.
    static bool PropByState(ushort kind) => kind is Tiles.Kettle or Tiles.HermitRug || OfProps(kind) && Tiles.IsBroad[kind];

    static Drawing[] PropDrawingsOf(ushort kind) => kind switch
    {
        Tiles.HermitStove => PropDrawings.Stoves, Tiles.HermitBooks => PropDrawings.Bookcases, Tiles.HermitDesk => PropDrawings.Desks, Tiles.HermitCandles => PropDrawings.Candles, Tiles.HermitSack => PropDrawings.Sacks,
        Tiles.HermitBed => PropDrawings.Beds, Tiles.HermitRug => PropDrawings.Rugs, _ => PropDrawings.Kettles,
    };

    // How many tiles across and down a thing that lies flat is.
    static (int Wide, int High) FlatParts(ushort kind) => kind == Tiles.HermitRug ? (3, 2) : (1, 1);

    // Counted once: the drawings are made anew each time they are asked for.
    static class PropCounts
    {
        public static readonly int[] Of = [.. Enumerable.Range(0, Tiles.Count).Select(k => !OfProps((ushort)k) ? 0 : PropDrawingsOf((ushort)k).Length * Tiles.Of((ushort)k).Wide * FlatParts((ushort)k).Wide * FlatParts((ushort)k).High)];
    }

    static int PropDesigns(ushort kind) => PropCounts.Of[kind];

    /// <summary>Which picture a tile of it shows, by its state: of a broad thing first which it is, then which piece.</summary>
    static int PropShape(ushort kind, byte state) => Tiles.IsBroad[kind] ? Math.Min(Tiles.OwnOf(state), PropDrawingsOf(kind).Length - 1) * Tiles.Of(kind).Wide + Tiles.PartOf(kind, state).East : Math.Min(state, PropDesigns(kind) - 1);

    static Picture PropPicture(ushort kind, int design)
    {
        const int TS = Look.TS;
        int broad = Tiles.Of(kind).Wide;
        (int across, int down) = FlatParts(kind);
        Drawing[] all = PropDrawingsOf(kind);
        if (across * down > 1)
        {
            Drawing whole = all[design / (across * down) % all.Length];
            design %= across * down;
            PixelCanvas piece = new(TS, TS), from = whole.Colour();
            for (int y = 0; y < TS; y++)
                for (int x = 0; x < TS; x++)
                    if (design % across * TS + x < from.Width && design / across * TS + y < from.Height) piece.SetPixel(x, y, from.GetPixel(design % across * TS + x, design / across * TS + y));
            return new Picture(piece, TS / 2, TS);
        }
        Drawing drawn = all[design / broad % all.Length];
        PixelCanvas colour = drawn.Colour(), cast = Cast(colour, 7, ShadePlum);
        PixelCanvas? shines = drawn.Shining();
        if (broad == 1) return new Picture(colour, drawn.OriginX, drawn.OriginY, shines) { Cast = cast };
        int part = design % broad, west = drawn.OriginX - broad * TS / 2 + part * TS, left = part == 0 ? 0 : west, right = part == broad - 1 ? colour.Width : west + TS;
        return new Picture(Crop(colour, left, right - left), west + TS / 2 - left, drawn.OriginY, shines == null ? null : Crop(shines, left, right - left)) { Cast = Crop(cast, left, (part == broad - 1 ? cast.Width : right) - left) };
    }

    // The glow in the air round what burns there.
    static (int Radius, Rgba Colour) PropHalo(ushort kind) => kind switch
    {
        Tiles.HermitStove or Tiles.Kettle => (15, new Rgba(76, 36, 12)),
        Tiles.HermitCandles => (17, new Rgba(70, 48, 18)),
        _ => (8, new Rgba(20, 20, 20)),
    };
}
