// The sheet the player's map is drawn on (decision 0155): from what they have seen (Game.Sim's Chart) and the inks (Art/MapInks.cs), as a hand with a pen and a box of colours would draw a cave from above. Open ground is a wash of its own colour; where it ends at rock there
// is a line of ink, and behind it short strokes into the stone, longest to the north, where a wall shows its face; water has a shore; a house is beams and boards; a tree is its crown. What has not been seen is paper.
//
// It is one picture, so many pixels to a tile, painted again only when something on it has changed or it is looked at elsewhere. Painting it makes nothing new once it is as large as the window lets it be.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;

namespace Game.Ui;

public sealed class MapSheet(MapInks inks)
{
    /// <summary>How many pixels a tile has, from far off to near.</summary>
    public static readonly int[] Zooms = [1, 2, 3, 4, 6];

    ushort[] kinds = [];
    int left, top, across, down;
    (int Version, int X, int Y, int Zoom, int Wide, int High) painted = (-1, 0, 0, 0, 0, 0);

    /// <summary>The picture, once it is painted.</summary>
    public PixelCanvas Picture { get; private set; } = new(1, 1);

    /// <summary>How many times it has been painted: tests watch it.</summary>
    public int Painted { get; private set; }

    /// <summary>Paints it if it must be: `originX` and `originY` are the map's pixel at its upper left corner, `zoom` pixels to a tile.</summary>
    public void Paint(Chart chart, int originX, int originY, int zoom, int wide, int high)
    {
        (int, int, int, int, int, int) now = (chart.Version, originX, originY, zoom, wide, high);
        if (now == painted) return;
        painted = now;
        Painted++;
        if (Picture.Width != wide || Picture.Height != high) Picture = new PixelCanvas(wide, high);
        // The tiles it shows, and two more on every side, for what depends on what lies beside it.
        (left, top) = (Num.FloorDiv(originX, zoom) - 2, Num.FloorDiv(originY, zoom) - 2);
        (across, down) = (wide / zoom + 6, high / zoom + 6);
        if (kinds.Length < across * down) kinds = new ushort[across * down];
        chart.Copy(left, top, across, down, kinds);

        Span<uint> into = Picture.Edit();
        Lay(into, originX, originY, zoom, wide, high);
        Doodle(into, originX, originY, zoom, wide, high);
        Plant(into, originX, originY, zoom, wide, high);
        Tear(into, wide, high);
    }

    MapClass ClassAt(int u, int v) => (uint)u < (uint)across && (uint)v < (uint)down ? inks.Of(kinds[v * across + u]).Class : MapClass.None;

    static bool Open(MapClass c) => c is MapClass.Ground or MapClass.Water or MapClass.Tree or MapClass.Thing;

    /// <summary>The bare paper at a pixel of the map: it goes along with what is drawn on it.</summary>
    public static Rgba PaperAt(int x, int y)
    {
        double v = Noise.VNoise(x / 23.0, y / 19.0, 0x3A9) * 0.6 + Noise.VNoise(x / 5.0, y / 6.0, 0x3AA) * 0.4;
        int fibre = Hash.Below(x, y, 0x3AB, 100);
        return v > 0.66 || fibre < 3 ? MapInks.PaperDark : v < 0.24 && fibre < 30 ? MapInks.PaperStain : MapInks.Paper;
    }

    // The ground, the water, the rock and the houses, pixel by pixel.
    void Lay(Span<uint> into, int originX, int originY, int zoom, int wide, int high)
    {
        int cut = zoom / 3;
        uint ink = MapInks.Ink.Packed, stroke = MapInks.InkLight.Packed, faint = MapInks.InkFaint.Packed, rock = MapInks.Rock.Packed, shore = MapInks.Shore.Packed;
        for (int py = 0; py < high; py++)
        {
            int my = py + originY, ty = Num.FloorDiv(my, zoom), b = my - ty * zoom, v = ty - top;
            for (int px = 0; px < wide; px++)
            {
                int mx = px + originX, tx = Num.FloorDiv(mx, zoom), a = mx - tx * zoom, u = tx - left;
                (MapClass kind, uint light, uint dark) = inks.Of(kinds[v * across + u]);
                uint c = PaperAt(mx, my).Packed;
                switch (kind)
                {
                    case MapClass.Ground or MapClass.Tree or MapClass.Thing or MapClass.Water:
                    {
                        // Ink runs round an inner corner of the rock.
                        if (cut > 0 && Corner(u, v, a, b, zoom, rocky: true) < cut)
                        {
                            c = ink;
                            break;
                        }
                        if (kind is MapClass.Tree or MapClass.Thing) (light, dark) = Under(u, v);
                        else if (kind == MapClass.Ground && zoom > 1)
                        {
                            // Where two grounds meet, the colours have run a little into each other.
                            int wx = Num.FloorDiv(mx + (int)Math.Round((Noise.VNoise(mx / 5.0, my / 5.0, 0x3B7) - 0.5) * zoom * 2.4), zoom) - left, wy = Num.FloorDiv(my + (int)Math.Round((Noise.VNoise(mx / 5.0, my / 5.0, 0x3B8) - 0.5) * zoom * 2.4), zoom) - top;
                            if ((uint)wx < (uint)across && (uint)wy < (uint)down && inks.Of(kinds[wy * across + wx]) is { Class: MapClass.Ground } run) (light, dark) = (run.Light, run.Dark);
                        }
                        bool deep = Noise.VNoise(mx / 4.2, my / 3.4, 0x3B1) > 0.55;
                        c = deep ? dark : light;
                        // Where nobody has looked further the colour thins out.
                        int thin = Math.Min(Math.Min(ClassAt(u - 1, v) == MapClass.None ? a : 99, ClassAt(u + 1, v) == MapClass.None ? zoom - 1 - a : 99), Math.Min(ClassAt(u, v - 1) == MapClass.None ? b : 99, ClassAt(u, v + 1) == MapClass.None ? zoom - 1 - b : 99));
                        if (thin < 2 && Hash.Below(mx, my, 0x3B2, 100) < 62 - 26 * thin) c = PaperAt(mx, my).Packed;
                        if (kind == MapClass.Water)
                        {
                            if (Shore(u, v, a, b, zoom)) c = shore;
                            else if (zoom >= 3 && Num.FloorMod(my, 5) == 0 && Hash.Below(Num.FloorDiv(mx, 4), my, 0x3B3, 100) < 22) c = MapInks.Paper.Packed;
                        }
                        // The foot of a wall to the north throws a little shade.
                        else if (zoom >= 3 && b == 0 && ClassAt(u, v - 1) is MapClass.Rock or MapClass.House) c = Rgba.Lerp(Rgba.Unpack(c), MapInks.Ink, 70).Packed;
                        break;
                    }
                    case MapClass.House:
                        c = b == 0 && ClassAt(u, v - 1) != MapClass.House || a == 0 && ClassAt(u - 1, v) != MapClass.House ? light : dark;
                        if (zoom == 1) c = dark;
                        break;
                    case MapClass.Rock:
                    {
                        int round = cut > 0 ? Corner(u, v, a, b, zoom, rocky: false) : 99;
                        if (round <= cut)
                        {
                            c = round == cut ? ink : Beside(u, v, a, b, zoom);
                            break;
                        }
                        // How far it is to open ground, and on which side that lies.
                        int far = zoom, along = 0;
                        bool face = false;
                        void Side(int du, int dv, int off, int at, bool isFace)
                        {
                            if (off < far && Open(ClassAt(u + du, v + dv))) (far, along, face) = (off, at, isFace);
                        }
                        Side(0, 1, zoom - 1 - b, mx, true);
                        Side(0, -1, b, mx, false);
                        Side(-1, 0, a, my, false);
                        Side(1, 0, zoom - 1 - a, my, false);
                        Side(-1, 1, Math.Max(a, zoom - 1 - b), mx, false);
                        Side(1, 1, Math.Max(zoom - 1 - a, zoom - 1 - b), mx, false);
                        Side(-1, -1, Math.Max(a, b), mx, false);
                        Side(1, -1, Math.Max(zoom - 1 - a, b), mx, false);
                        if (far == 0) c = ink;
                        else if (far < zoom)
                        {
                            int reach = (face ? zoom : Math.Max(1, zoom - 2)) - Hash.Below(along, face ? 1 : 0, 0x3B4, 3);
                            bool struck = Num.FloorMod(along + Hash.Below(Num.FloorDiv(along, 5), 0, 0x3B5, 2), face ? 2 : 3) == 0;
                            c = struck && far <= reach ? stroke : rock;
                        }
                        else c = Hash.Below(mx, my, 0x3B6, 100) < 12 ? faint : rock;
                        break;
                    }
                }
                into[py * wide + px] = c;
            }
        }
    }

    // How far a pixel lies from the corner of its tile it is nearest, along both sides, if the two tiles at that corner are both rock (or both open); else far.
    int Corner(int u, int v, int a, int b, int zoom, bool rocky)
    {
        bool west = a < zoom - a - 1, north = b < zoom - b - 1;
        MapClass across_ = ClassAt(u + (west ? -1 : 1), v), down_ = ClassAt(u, v + (north ? -1 : 1));
        bool both = rocky ? across_ == MapClass.Rock && down_ == MapClass.Rock : Open(across_) && Open(down_);
        return both ? (west ? a : zoom - 1 - a) + (north ? b : zoom - 1 - b) : 99;
    }

    // The ground beside a corner of rock that is rounded off.
    uint Beside(int u, int v, int a, int b, int zoom) => inks.Of(kinds[v * across + u + (a < zoom - a - 1 ? -1 : 1)]) is { Class: MapClass.Ground or MapClass.Water } beside ? beside.Light : Under(u, v).Item1;

    // What lies under something that stands: the ground most of the tiles beside it are.
    (uint, uint) Under(int u, int v)
    {
        foreach ((int du, int dv) in (ReadOnlySpan<(int, int)>)[(0, 1), (-1, 0), (1, 0), (0, -1), (-1, 1), (1, 1), (-1, -1), (1, -1), (0, 2), (2, 0), (-2, 0)])
            if ((uint)(u + du) < (uint)across && (uint)(v + dv) < (uint)down && inks.Of(kinds[(v + dv) * across + u + du]) is { Class: MapClass.Ground } beside) return (beside.Light, beside.Dark);
        return (MapInks.PaperStain.Packed, MapInks.PaperStain.Packed);
    }

    bool Shore(int u, int v, int a, int b, int zoom) => Dry(u - 1, v) && a == 0 || Dry(u + 1, v) && a == zoom - 1 || Dry(u, v - 1) && b == 0 || Dry(u, v + 1) && b == zoom - 1;

    bool Dry(int u, int v) => ClassAt(u, v) is not (MapClass.Water or MapClass.None);

    // What a pen adds here and there: blades on grass, grains on sand, a crack or a pebble on stone.
    static readonly string[] Blades = ["#..#", ".##."], Grains = ["#..", "..#"], Cracks = ["##..", "..##"];

    void Doodle(Span<uint> into, int originX, int originY, int zoom, int wide, int high)
    {
        if (zoom < 3) return;
        for (int v = 1; v < down - 1; v++)
            for (int u = 1; u < across - 1; u++)
            {
                int tx = left + u, ty = top + v;
                if (Hash.Below(tx, ty, 0x3D1, 100) >= 9) continue;
                ushort kind = kinds[v * across + u];
                if (inks.Of(kind) is not { Class: MapClass.Ground } ground || kinds[v * across + u - 1] != kind || kinds[v * across + u + 1] != kind || Tiles.Of(kind).Layer != TileLayer.Ground) continue;
                string[] strokes = Tiles.Of(kind).Family switch { "grass" or "leaf" => Blades, "sand" or "earth" => Grains, _ => Cracks };
                uint colour = Rgba.Lerp(Rgba.Unpack(ground.Dark), MapInks.Ink, 78).Packed;
                int x = tx * zoom - originX + Hash.Below(tx, ty, 0x3D2, zoom), y = ty * zoom - originY + Hash.Below(tx, ty, 0x3D3, zoom);
                for (int j = 0; j < strokes.Length; j++)
                    for (int i = 0; i < strokes[j].Length; i++)
                        if (strokes[j][i] == '#') Dot(into, wide, high, x + i, y + j, colour);
            }
    }

    // Crowns, and dots for what else stands in the way, over the ground: those further north first.
    void Plant(Span<uint> into, int originX, int originY, int zoom, int wide, int high)
    {
        if (zoom == 1)
        {
            for (int v = 0; v < down; v++)
                for (int u = 0; u < across; u++)
                    if (inks.Of(kinds[v * across + u]) is { Class: MapClass.Tree or MapClass.Thing } one) Dot(into, wide, high, (left + u) - originX, (top + v) - originY, one.Class == MapClass.Tree ? one.Light : one.Dark);
            return;
        }
        for (int v = 0; v < down; v++)
            for (int u = 0; u < across; u++)
            {
                (MapClass kind, uint light, uint dark) = inks.Of(kinds[v * across + u]);
                int cx = (left + u) * zoom - originX + zoom / 2, cy = (top + v) * zoom - originY + zoom / 2;
                if (kind == MapClass.Thing)
                {
                    int r = zoom >= 4 ? 1 : 0;
                    for (int j = -r; j <= r; j++)
                        for (int i = -r; i <= r; i++) Dot(into, wide, high, cx + i, cy + j, j < 0 || r == 0 ? light : dark);
                }
                else if (kind == MapClass.Tree)
                {
                    // Round, a little higher than its tile, lit from the north-west; its foot a pixel of shade.
                    double r = zoom switch { 2 => 2.2, 3 => 3.3, 4 => 4.6, _ => 6.6 };
                    int most = (int)Math.Ceiling(r);
                    cy -= zoom / 2;
                    // The shade it throws, and its trunk.
                    if (zoom >= 3)
                        for (int i = -1; i <= most; i++) Shade(into, wide, high, cx + i, cy + most);
                    for (int j = -most; j <= most; j++)
                        for (int i = -most; i <= most; i++)
                        {
                            double far = i * i + j * j * 1.25 + 0.5 * (Hash.Hash2(left + u + i * 7, top + v + j * 5, 0x3C1) - 0.5) * r;
                            if (far > r * r) continue;
                            bool edge = i * i + j * j * 1.25 > (r - 1) * (r - 1) && (j > 0 || i > r / 2);
                            Dot(into, wide, high, cx + i, cy + j, edge ? Rgba.Lerp(Rgba.Unpack(dark), MapInks.Ink, 60).Packed : i + j < -r * 0.25 ? light : dark);
                        }
                }
            }
    }

    /// <summary>A sheet with nothing on it, as large as a picture: what the other pages are written on.</summary>
    public static void Bare(PixelCanvas sheet)
    {
        Span<uint> into = sheet.Edit();
        for (int y = 0; y < sheet.Height; y++)
            for (int x = 0; x < sheet.Width; x++) into[y * sheet.Width + x] = PaperAt(x + 4000, y).Packed;
        Tear(into, sheet.Width, sheet.Height);
    }

    // The sheet's own edge: a little torn, and browner the nearer to it, as paper gets that is carried about.
    static void Tear(Span<uint> into, int wide, int high)
    {
        const int reach = 11;
        for (int y = 0; y < high; y++)
        {
            int dy = Math.Min(y, high - 1 - y);
            for (int x = 0; x < wide; x++)
            {
                int dx = Math.Min(x, wide - 1 - x);
                if (dx >= reach && dy >= reach)
                {
                    // Nothing here is near an edge: on to where the right one begins to count.
                    x = Math.Max(x, wide - 1 - reach);
                    continue;
                }
                double tornX = 0.6 + 2.6 * Noise.VNoise(y / 9.0, x < wide / 2 ? 0.5 : 9.5, 0x3E1) + 1.4 * Noise.VNoise(y / 2.4, x < wide / 2 ? 3.5 : 12.5, 0x3E2), tornY = 0.6 + 2.6 * Noise.VNoise(x / 9.0, y < high / 2 ? 0.5 : 9.5, 0x3E3) + 1.4 * Noise.VNoise(x / 2.4, y < high / 2 ? 3.5 : 12.5, 0x3E4);
                double inX = dx - tornX, inY = dy - tornY, d = Math.Min(inX, inY);
                if (inX < 5 && inY < 5) d = Math.Min(d, 5 - Math.Sqrt((5 - inX) * (5 - inX) + (5 - inY) * (5 - inY)));
                ref uint c = ref into[y * wide + x];
                if (d < 0) c = 0;
                else if (d < 1) c = MapInks.PaperEdge.Packed;
                else if (d < 7) c = Rgba.Lerp(Rgba.Unpack(c), MapInks.PaperEdge, (int)(150 * (7 - d) / 7)).Packed;
            }
        }
    }

    static void Shade(Span<uint> into, int wide, int high, int x, int y)
    {
        if ((uint)x < (uint)wide && (uint)y < (uint)high) into[y * wide + x] = Rgba.Lerp(Rgba.Unpack(into[y * wide + x]), MapInks.Ink, 80).Packed;
    }

    static void Dot(Span<uint> into, int wide, int high, int x, int y, uint colour)
    {
        if ((uint)x < (uint)wide && (uint)y < (uint)high) into[y * wide + x] = colour;
    }
}
