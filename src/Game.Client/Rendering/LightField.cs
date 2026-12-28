// The frame's light (engine guide §5.9): one RGB value to an open tile, over the view and a pad of the
// largest reach. It is worked out afresh each frame from stamps (LightStamp.cs) and the day:
//
//   Begin        clear the field for a rectangle of tiles; note where the walls are, and where the ground is open to
//                the sky, Daylight.Deep tiles further each way (decision 0072)
//   Add          add a stamp, in its source's colour
//   AddDaylight  add the day on every open tile of sky ground: Daylight.Shade under the rim of an opening, Sun from
//                Deep tiles in, by each tile's depth under the opening, with the clouds' drift; and on the ground round
//                an opening, the rim's day halved every tile out, for Deep tiles. Both distances are counted in thirds of
//                a tile, 3 a step across or down and 4 a step corner to corner (a chamfer), so that an opening's light is
//                round and not a diamond or a square (review 1, S1); the one outside goes round walls, never through
//                them nor between two that meet at a corner. No stamp: nothing is kept. A wall takes none.
//   Finish       cap each channel at 1, then bounce: flood from lit open tiles into darker open neighbours,
//              x 0.5 a step, for three steps, so that a shadow is dim and not black; then lay the day round an
//              opening where it is brighter (kept apart, so it is not bounced further). Then make the fine grid.
//
// Sky is read from the ground alone, so a wall built on sky ground leaves the sky open: the roof is still open above
// it, and the tiles round it are as deep as they were. Both distances are exact at every tile of the field because the
// sky, and the walls, are read Deep tiles past it, and neither reaches further than Deep tiles.
//
// A shut door (decision 0117) is floor that light reaches and does not leave: a stamp stops at it, nothing bounces from it, the
// day outside does not come past it, and no tile beside it takes any of its light.
//
// The fine grid has four values to a tile, at its quarter points, and is what everything is lit from:
//   an open tile's four are its own light blended a quarter of the way towards the open tiles on that side,
//   so that between tiles light runs smoothly;
//   a wall's four are each the mean of the open tiles on that side of it, so that its top takes the light
//   of the room it borders, and light never passes through a wall from one room into the next. A quarter
//   with nothing open on its side takes the mean of all the open tiles round the wall: what is seen of a
//   wall's top, half a tile in from every edge (decision 0023), is lit by the room it borders.
//
// What stands takes the fine grid as a colour for each quad, blended at a point (FloorAt): a thing is lit
// as the ground it stands on is. The ground and the walls take one picture, drawn smoothed over them
// (PaintPicture): the fine grid as the screen shows the world, with a wall's light where its top or its face
// shows (Compose). Unlit is black.

using Engine;
using Engine.Graphics;
using Game.Content;
using Game.Worlds;

namespace Game.Rendering;

public sealed class LightField
{
    /// <summary>How much of the light at the foot of a wall's face the band of top above the face takes.</summary>
    public const float LipShare = 0.5f;

    const int Bounces = 3;
    const float BounceShare = 0.5f;

    float[] floor = [], scratch = [], fine = [], shown = [], dayOut = [];
    bool[] wall = [], shut = [];

    // The walls among them that are built and not rock (decision 0111), and those of basalt in columns, which are seen as deep (decision 0172); and whether there are any.
    bool[] built = [], columns = [];
    bool anyBuilt;

    // Ground open to the sky, and walls, over the field and Daylight.Deep tiles further each way; each tile's depth under
    // the opening and each other tile's distance out from it, in thirds of a tile (0 for what is not sky, and for sky),
    // worked out by AddDaylight; and whether any tile of it is sky.
    bool[] sky = [], skyWall = [];

    // Where that ground is the Blushgrove's (1), or the floor of its house (2): its evening is its own (decision 0137). Amberhollow's likewise (3, and 4 within the tavern; decision 0140); and the island's coast (5), whose day
    // is the whole sky's (decision 0162). The silver meadow (6) and the warm lagoon (7) have a dim sky each (decisions 0175 and 0176); a hall of marble one that is still (8 to 10, decision 0183); and the sand of an oasis a warm shade at its edge (11, decision 0185). Of ground that is under none, it says which sky the day outside comes from, once AddDaylight has worked that out.
    byte[] grove = [];
    byte[] depth = [], outside = [];
    int skyWidth, skyHeight;
    bool anySky;

    /// <summary>The rectangle of tiles the field covers.</summary>
    public int X0 { get; private set; }
    public int Y0 { get; private set; }
    public int Width { get; private set; }
    public int Height { get; private set; }

    /// <summary>The size of the fine grid, and of the picture it is painted into: two values to a tile each way.</summary>
    public int FineWidth => Width * 2;
    public int FineHeight => Height * 2;

    /// <summary>Clears the field over a rectangle of tiles and notes where the walls are.</summary>
    public void Begin(World world, int x0, int y0, int width, int height)
    {
        (X0, Y0, Width, Height) = (x0, y0, width, height);
        int n = width * height;
        if (wall.Length < n)
        {
            floor = new float[n * 3];
            scratch = new float[n * 3];
            dayOut = new float[n * 3];
            fine = new float[n * 12];
            shown = new float[n * 12];
            wall = new bool[n];
            shut = new bool[n];
            built = new bool[n];
            columns = new bool[n];
        }
        Array.Clear(floor, 0, n * 3);
        Array.Clear(dayOut, 0, n * 3);
        anyBuilt = false;
        for (int j = 0; j < height; j++)
        {
            Chunk? chunk = null;
            for (int i = 0; i < width; i++)
            {
                int x = x0 + i, y = y0 + j;
                if (chunk == null || (x & (Chunk.Size - 1)) == 0) chunk = world.ChunkAt(x, y);
                int index = Chunk.Index(x & (Chunk.Size - 1), y & (Chunk.Size - 1));
                ushort stands = chunk == null ? Tiles.None : chunk.Tiles(TileLayer.Wall)[index];
                shut[j * width + i] = chunk != null && Tiles.IsShut[chunk.Tiles(TileLayer.Object)[index]];
                wall[j * width + i] = stands != Tiles.None;
                // The floor of a hollow in harder rock has a faint light of its own (Glimmer.cs).
                if (chunk != null && stands == Tiles.None && chunk.Tiles(TileLayer.Ground)[index] is var under && Glimmer.Has(under) && chunk.States(TileLayer.Ground)[index] == Tiles.OfAHollow)
                    (floor[(j * width + i) * 3], floor[(j * width + i) * 3 + 1], floor[(j * width + i) * 3 + 2]) = Glimmer.Of(under);
                built[j * width + i] = isBuilt[stands];
                columns[j * width + i] = stands == Tiles.ColumnWall;
                anyBuilt |= isBuilt[stands] || stands == Tiles.ColumnWall;
            }
        }

        // The sky, read from the ground alone, Deep tiles past the field each way.
        const int deep = Daylight.Deep;
        (skyWidth, skyHeight) = (width + 2 * deep, height + 2 * deep);
        int m = skyWidth * skyHeight;
        if (sky.Length < m)
        {
            sky = new bool[m];
            skyWall = new bool[m];
            grove = new byte[m];
            depth = new byte[m];
            outside = new byte[m];
        }
        anySky = false;
        for (int j = 0; j < skyHeight; j++)
        {
            Chunk? chunk = null;
            for (int i = 0; i < skyWidth; i++)
            {
                int x = x0 - deep + i, y = y0 - deep + j;
                if (chunk == null || (x & (Chunk.Size - 1)) == 0) chunk = world.ChunkAt(x, y);
                int index = Chunk.Index(x & (Chunk.Size - 1), y & (Chunk.Size - 1));
                ushort ground = chunk == null ? Tiles.None : chunk.Tiles(TileLayer.Ground)[index];
                bool open = Tiles.IsSky[ground];
                sky[j * skyWidth + i] = open;
                grove[j * skyWidth + i] = (byte)(ground == Tiles.SkySilt || ground == Tiles.SkySandstone ? 11 : Tiles.IsHall(ground) ? 8 + ground - Tiles.WhiteMarbleHall : ground == Tiles.GroveRoom ? 2 : Tiles.IsGroveGround(ground) ? 1 : ground == Tiles.TavernRoom ? 4 : Tiles.IsTavernGround(ground) ? 3 : Tiles.IsCoast(ground) ? 5 : ground == Tiles.SilverGrass ? 6 : Tiles.IsLagoon(ground) ? 7 : 0);
                skyWall[j * skyWidth + i] = chunk == null || chunk.Tiles(TileLayer.Wall)[index] != Tiles.None || Tiles.IsShut[chunk.Tiles(TileLayer.Object)[index]];
                anySky |= open;
            }
        }
    }

    /// <summary>
    /// Adds the day (decision 0072) on every open tile of the field whose ground is open to the sky, by its depth under
    /// the opening, from Daylight.Shade at the rim to Sun from Deep tiles in, with the clouds' drift; and on the open
    /// ground round it, the rim's day halved for every tile out, to Deep tiles. Depth and distance are in thirds of a tile
    /// (Straight a step across or down, Corner a step corner to corner), so both are round. With a share, so much of the day is
    /// left (decision 0122: the waking stone drinks it); and as far as each one's dusk has come, in the Blushgrove and in Amberhollow it is evening (decision 0137).
    /// </summary>
    public void AddDaylight(double clock, double left = 1, double dusk = 0, double amberDusk = 0, double gloom = 0)
    {
        if (!anySky || left <= 0) return;
        float k = (float)left;
        const int deep = Daylight.Deep, most = deep * Straight;
        // Depth: the least sum of steps to ground not open to the sky, capped at Deep tiles, by a sweep forwards and one
        // back. A tile past the sky's rectangle is not known and counts for nothing.
        for (int at = 0; at < skyWidth * skyHeight; at++) depth[at] = sky[at] ? (byte)most : (byte)0;
        Sweep(depth, outward: false);
        // Out: the least sum of steps to sky ground over ground that is not a wall, never between two walls that meet at
        // a corner, capped at Deep tiles.
        for (int at = 0; at < skyWidth * skyHeight; at++) outside[at] = sky[at] ? (byte)0 : (byte)(most + 1);
        Sweep(outside, outward: true);

        for (int j = 0; j < Height; j++)
            for (int i = 0; i < Width; i++)
            {
                int at = j * Width + i, s = (j + deep) * skyWidth + i + deep;
                if (wall[at]) continue;
                float r, g, b;
                if (sky[s])
                {
                    (r, g, b) = grove[s] switch
                    {
                        0 => Daylight.At(depth[s] / (double)Straight, X0 + i, Y0 + j, clock),
                        < 3 => Daylight.InGrove(depth[s] / (double)Straight, X0 + i, Y0 + j, dusk, grove[s] == 2),
                        < 5 => Daylight.InAmber(depth[s] / (double)Straight, X0 + i, Y0 + j, amberDusk, grove[s] == 4),
                        5 => Daylight.OnCoast(depth[s] / (double)Straight, X0 + i, Y0 + j, clock),
                        < 8 => Daylight.OnBorder(depth[s] / (double)Straight, grove[s] == 7),
                        11 => Daylight.OnSand(depth[s] / (double)Straight, X0 + i, Y0 + j, clock),
                        _ => Daylight.InHall(depth[s] / (double)Straight, grove[s] - 8),
                    };
                    // The tavern's own rooms, when somebody in there has put the lights out.
                    if (grove[s] == 4 && gloom > 0) (r, g, b) = (r * (float)(1 - 0.92 * gloom), g * (float)(1 - 0.90 * gloom), b * (float)(1 - 0.72 * gloom));
                    floor[at * 3] += r * k;
                    floor[at * 3 + 1] += g * k;
                    floor[at * 3 + 2] += b * k;
                }
                else if (outside[s] <= most)
                {
                    // Kept apart and laid after the bounce (Finish), so that it is not carried further than Deep tiles.
                    (r, g, b) = grove[s] > 10 ? Daylight.OnSand(1, X0 + i, Y0 + j, clock) : grove[s] > 7 ? Daylight.InHall(1, grove[s] - 8) : grove[s] > 5 ? Daylight.OnBorder(1, grove[s] == 7) : Daylight.At(1, X0 + i, Y0 + j, clock);
                    float share = OutShare[outside[s]] * k;
                    (dayOut[at * 3], dayOut[at * 3 + 1], dayOut[at * 3 + 2]) = (r * share, g * share, b * share);
                }
            }
    }

    /// <summary>A step across or down, and one corner to corner, in thirds of a tile: a chamfer near enough to round.</summary>
    public const int Straight = 3, Corner = 4;

    // The share of the rim's day at a distance out, in thirds: halved every tile (Straight) out.
    static readonly float[] OutShare = [.. Enumerable.Range(0, Daylight.Deep * Straight + 1).Select(d => (float)Math.Pow(0.5, d / (double)Straight))];

    // A chamfer's two sweeps over the sky's rectangle: each tile that takes a value (inward, sky ground; outward, ground
    // that is neither sky nor a wall) takes the least of its own and a neighbour's plus a step; outward, a corner step
    // only where the two tiles beside it are not both walls. The values never exceed what they began at. Outward, it takes with it which sky that is.
    void Sweep(byte[] d, bool outward)
    {
        int w = skyWidth;
        for (int j = 0; j < skyHeight; j++)
            for (int i = 0; i < w; i++)
            {
                int at = j * w + i;
                if (!Takes(at, outward)) continue;
                int v = d[at], from = at;
                if (i > 0) Least(d, at - 1, Straight, ref v, ref from);
                if (j > 0)
                {
                    Least(d, at - w, Straight, ref v, ref from);
                    if (i > 0 && Between(at - 1, at - w, outward)) Least(d, at - w - 1, Corner, ref v, ref from);
                    if (i < w - 1 && Between(at + 1, at - w, outward)) Least(d, at - w + 1, Corner, ref v, ref from);
                }
                d[at] = (byte)v;
                if (outward) grove[at] = grove[from];
            }
        for (int j = skyHeight - 1; j >= 0; j--)
            for (int i = w - 1; i >= 0; i--)
            {
                int at = j * w + i;
                if (!Takes(at, outward)) continue;
                int v = d[at], from = at;
                if (i < w - 1) Least(d, at + 1, Straight, ref v, ref from);
                if (j < skyHeight - 1)
                {
                    Least(d, at + w, Straight, ref v, ref from);
                    if (i < w - 1 && Between(at + 1, at + w, outward)) Least(d, at + w + 1, Corner, ref v, ref from);
                    if (i > 0 && Between(at - 1, at + w, outward)) Least(d, at + w - 1, Corner, ref v, ref from);
                }
                d[at] = (byte)v;
                if (outward) grove[at] = grove[from];
            }
    }

    static void Least(byte[] d, int beside, int step, ref int v, ref int from)
    {
        if (d[beside] + step < v) (v, from) = (d[beside] + step, beside);
    }

    bool Takes(int at, bool outward) => outward ? !sky[at] && !skyWall[at] : sky[at];

    // Whether a step corner to corner may pass between two tiles: inward always, outward unless both are walls.
    bool Between(int a, int b, bool outward) => !outward || !(skyWall[a] && skyWall[b]);

    /// <summary>
    /// How deep a tile is under the sky, as the last AddDaylight worked it out, in whole tiles rounded up: 0 for ground not
    /// open to it, 1 under the rim of an opening, up to Daylight.Deep in the open. 0 outside the field.
    /// </summary>
    public int SkyDepth(int x, int y) => anySky && Inside(x, y) ? (depth[(y - Y0 + Daylight.Deep) * skyWidth + x - X0 + Daylight.Deep] + Straight - 1) / Straight : 0;

    /// <summary>Adds one source's stamp, in its colour times a strength. Walls take none: they are lit from the floor beside them.</summary>
    public void Add(LightStamp stamp, Rgba colour, double strength)
    {
        float r = (float)(colour.R / 255.0 * strength), g = (float)(colour.G / 255.0 * strength), b = (float)(colour.B / 255.0 * strength);
        int i0 = Math.Max(0, stamp.X0 - X0), i1 = Math.Min(Width, stamp.X0 + stamp.Size - X0);
        int j0 = Math.Max(0, stamp.Y0 - Y0), j1 = Math.Min(Height, stamp.Y0 + stamp.Size - Y0);
        for (int j = j0; j < j1; j++)
        {
            for (int i = i0; i < i1; i++)
            {
                int at = j * Width + i;
                if (wall[at]) continue;
                float f = stamp.Share[(j + Y0 - stamp.Y0) * stamp.Size + (i + X0 - stamp.X0)];
                if (f <= 0) continue;
                floor[at * 3] += r * f;
                floor[at * 3 + 1] += g * f;
                floor[at * 3 + 2] += b * f;
            }
        }
    }

    /// <summary>Caps the light, lets it bounce into the shadows, and makes the fine grid.</summary>
    public void Finish()
    {
        int n = Width * Height * 3;
        for (int i = 0; i < n; i++)
            if (floor[i] > 1) floor[i] = 1;

        for (int bounce = 0; bounce < Bounces; bounce++)
        {
            Array.Copy(floor, scratch, n);
            for (int j = 0; j < Height; j++)
            {
                for (int i = 0; i < Width; i++)
                {
                    int at = j * Width + i;
                    if (wall[at]) continue;
                    for (int c = 0; c < 3; c++)
                    {
                        float best = 0;
                        if (i > 0 && Gives(at - 1)) best = Math.Max(best, scratch[(at - 1) * 3 + c]);
                        if (i < Width - 1 && Gives(at + 1)) best = Math.Max(best, scratch[(at + 1) * 3 + c]);
                        if (j > 0 && Gives(at - Width)) best = Math.Max(best, scratch[(at - Width) * 3 + c]);
                        if (j < Height - 1 && Gives(at + Width)) best = Math.Max(best, scratch[(at + Width) * 3 + c]);
                        best *= BounceShare;
                        if (best > floor[at * 3 + c]) floor[at * 3 + c] = best;
                    }
                }
            }
        }

        // The day round an opening, laid after the bounce so that it goes no further than Deep tiles out.
        for (int i = 0; i < n; i++)
            if (dayOut[i] > floor[i]) floor[i] = dayOut[i];

        for (int j = 0; j < Height; j++)
            for (int i = 0; i < Width; i++)
                for (int q = 0; q < 4; q++)
                    Quarter(i, j, (q & 1) * 2 - 1, (q >> 1) * 2 - 1);
        if (anyBuilt) LightBuilt();
        Compose();
    }

    // The light on the top of a wall that is built (decision 0111). Rock's top is lit on the side its room is and black
    // beyond; what is built is seen whole: all of its top takes BuiltShare of the brightest open tile beside it, so that a
    // house lit from within keeps its corners in the dark, and one with no open tile beside it BuiltDeep of the brightest two
    // tiles off, so that a thick wall is paved and not a hole. Each side keeps its own light where that is the brighter.
    //
    // Basalt in columns (decision 0172) is rock, and lit as rock is beside open ground; but it is seen into its second tile, whose near side takes the light of the
    // tile before it, less ColumnsDeep.
    void LightBuilt()
    {
        for (int j = 0; j < Height; j++)
        {
            for (int i = 0; i < Width; i++)
            {
                if (columns[j * Width + i]) LightColumns(i, j);
                if (!built[j * Width + i]) continue;
                (float r, float g, float b) = Brightest(i, j, 1);
                float share = BuiltShare;
                if (r + g + b <= 0)
                {
                    (r, g, b) = Brightest(i, j, 2);
                    share = BuiltDeep;
                }
                for (int q = 0; q < 4; q++)
                {
                    int to = ((j * 2 + (q >> 1)) * FineWidth + i * 2 + (q & 1)) * 3;
                    fine[to] = Math.Max(fine[to], r * share);
                    fine[to + 1] = Math.Max(fine[to + 1], g * share);
                    fine[to + 2] = Math.Max(fine[to + 2], b * share);
                }
            }
        }
    }

    void LightColumns(int i, int j)
    {
        for (int dj = -1; dj <= 1; dj++)
            for (int di = -1; di <= 1; di++)
                if (Open(i + di, j + dj)) return; // beside open ground: as any rock
        (float r, float g, float b) = Brightest(i, j, 2);
        if (r + g + b <= 0) return;
        for (int q = 0; q < 4; q++)
        {
            int to = ((j * 2 + (q >> 1)) * FineWidth + i * 2 + (q & 1)) * 3;
            (fine[to], fine[to + 1], fine[to + 2]) = (r * ColumnsDeep, g * ColumnsDeep, b * ColumnsDeep);
        }
    }

    /// <summary>How much of the light two tiles off the tops of basalt columns take that have no open ground beside them.</summary>
    public const float ColumnsDeep = 0.7f;

    // The light of the brightest open tile within so many tiles of a place.
    (float R, float G, float B) Brightest(int i, int j, int within)
    {
        (float R, float G, float B) best = (0, 0, 0);
        for (int dj = -within; dj <= within; dj++)
            for (int di = -within; di <= within; di++)
            {
                if (!Open(i + di, j + dj)) continue;
                int at = ((j + dj) * Width + i + di) * 3;
                if (floor[at] + floor[at + 1] + floor[at + 2] > best.R + best.G + best.B) best = (floor[at], floor[at + 1], floor[at + 2]);
            }
        return best;
    }

    /// <summary>How much of the light beside it the top of a built wall takes all over, and of the light two tiles off where none is beside it.</summary>
    public const float BuiltShare = 0.72f, BuiltDeep = 0.6f;

    static readonly bool[] isBuilt = [.. Tiles.All.Select(k => k.Built)];

    // The light as the screen shows it (docs/decisions/0021-walls-are-blocks.md). Walls stand over the ground:
    // a wall's top is drawn half a tile up the screen, which is one row of the fine grid, and its face covers
    // its own tile. So at each place of the fine grid the light that shows is one of:
    //   a face     the light on the floor at its foot, the same down the whole face
    //   a top      the light of the wall half a tile further down: its own fine value, which is the light of
    //              the open ground on that side of it, or round it. The band of top above a face also takes
    //              LipShare of the light at the face's foot, if that is the brighter: it is the block's front
    //              edge. Not all of it, or a lit room would glow over the top of a thin wall onto the floor
    //              behind.
    //   the floor  its own
    void Compose()
    {
        for (int fy = 0; fy < FineHeight; fy++)
        {
            int j = fy >> 1, below = (fy + 1) >> 1;
            for (int fx = 0; fx < FineWidth; fx++)
            {
                int i = fx >> 1, to = (fy * FineWidth + fx) * 3;
                int from = to, also = -1;
                if (Faced(i, j)) from = ((j + 1) * 2 * FineWidth + fx) * 3;
                else if (below < Height && wall[below * Width + i])
                {
                    from = ((fy + 1) * FineWidth + fx) * 3;
                    if (Faced(i, below)) also = ((below + 1) * 2 * FineWidth + fx) * 3;
                }
                for (int k = 0; k < 3; k++)
                    shown[to + k] = also < 0 ? fine[from + k] : Math.Max(fine[from + k], fine[also + k] * LipShare);
            }
        }
    }

    // True for a wall with open ground south of it, inside the field.
    bool Faced(int i, int j) => wall[j * Width + i] && j + 1 < Height && !wall[(j + 1) * Width + i];

    // One of a tile's four fine values: the one towards (sx, sy), each −1 or 1.
    void Quarter(int i, int j, int sx, int sy)
    {
        int at = j * Width + i;
        int to = ((j * 2 + (sy + 1) / 2) * FineWidth + i * 2 + (sx + 1) / 2) * 3;
        bool beside = Open(i + sx, j), above = Open(i, j + sy), corner = Open(i + sx, j + sy);
        int b = at + sx, a = at + sy * Width, c = a + sx;
        if (!wall[at])
        {
            // A quarter of the way towards each open neighbour on this side. Light does not come round a
            // corner that walls close off on both sides.
            int h = beside ? b : at, v = above ? a : at, d = corner && (beside || above) ? c : at;
            for (int k = 0; k < 3; k++)
                fine[to + k] = (9 * floor[at * 3 + k] + 3 * floor[h * 3 + k] + 3 * floor[v * 3 + k] + floor[d * 3 + k]) / 16;
            return;
        }
        // A wall: the mean of the open tiles on this side of it. With none on this side, the mean of all
        // the open tiles round it; with none round it at all, it is dark.
        int count = (beside ? 1 : 0) + (above ? 1 : 0) + (corner ? 1 : 0);
        if (count > 0)
        {
            for (int k = 0; k < 3; k++)
            {
                float sum = (beside ? floor[b * 3 + k] : 0) + (above ? floor[a * 3 + k] : 0) + (corner ? floor[c * 3 + k] : 0);
                fine[to + k] = sum / count;
            }
            return;
        }
        for (int k = 0; k < 3; k++) fine[to + k] = 0;
        for (int dj = -1; dj <= 1; dj++)
        {
            for (int di = -1; di <= 1; di++)
            {
                if ((di == 0 && dj == 0) || !Open(i + di, j + dj)) continue;
                count++;
                for (int k = 0; k < 3; k++) fine[to + k] += floor[((j + dj) * Width + i + di) * 3 + k];
            }
        }
        if (count > 0)
            for (int k = 0; k < 3; k++) fine[to + k] /= count;
    }

    bool Open(int i, int j) => i >= 0 && j >= 0 && i < Width && j < Height && Gives(j * Width + i);

    // Whether a tile's light goes to the tiles beside it: a wall has none, and a shut door keeps its own.
    bool Gives(int at) => !wall[at] && !shut[at];

    bool Inside(int x, int y) => x >= X0 && x < X0 + Width && y >= Y0 && y < Y0 + Height;

    /// <summary>The light on the floor of a tile, as numbers from 0 to 1. On a wall and outside the field it is dark.</summary>
    public (float R, float G, float B) FloorOf(int x, int y)
    {
        if (!Inside(x, y)) return (0, 0, 0);
        int at = ((y - Y0) * Width + x - X0) * 3;
        return (floor[at], floor[at + 1], floor[at + 2]);
    }

    /// <summary>The light on the floor of a tile, as a colour.</summary>
    public Rgba FloorColour(int x, int y)
    {
        (float r, float g, float b) = FloorOf(x, y);
        return Colour(r, g, b);
    }

    /// <summary>
    /// The light at a point given in tiles, blended between the four fine values round it: what something
    /// that stands there is tinted with. It is the same blend the ground's picture is drawn with, so a thing
    /// is lit as the ground under it is. Outside the field it is dark.
    /// </summary>
    public Rgba FloorAt(double tileX, double tileY) => Blend(fine, tileX, tileY);

    Rgba Blend(float[] values, double tileX, double tileY)
    {
        double fx = (tileX - X0) * 2 - 0.5, fy = (tileY - Y0) * 2 - 0.5;
        if (fx < -0.5 || fy < -0.5 || fx > FineWidth - 0.5 || fy > FineHeight - 0.5) return Rgba.Black;
        int x = Num.Clamp(Num.FloorToInt(fx), 0, FineWidth - 1), y = Num.Clamp(Num.FloorToInt(fy), 0, FineHeight - 1);
        int x1 = Math.Min(x + 1, FineWidth - 1), y1 = Math.Min(y + 1, FineHeight - 1);
        double tx = Num.Clamp(fx - x, 0, 1), ty = Num.Clamp(fy - y, 0, 1);
        double w00 = (1 - tx) * (1 - ty), w10 = tx * (1 - ty), w01 = (1 - tx) * ty, w11 = tx * ty;
        int a = (y * FineWidth + x) * 3, b = (y * FineWidth + x1) * 3, c = (y1 * FineWidth + x) * 3, d = (y1 * FineWidth + x1) * 3;
        return Colour((float)(values[a] * w00 + values[b] * w10 + values[c] * w01 + values[d] * w11),
            (float)(values[a + 1] * w00 + values[b + 1] * w10 + values[c + 1] * w01 + values[d + 1] * w11),
            (float)(values[a + 2] * w00 + values[b + 2] * w10 + values[c + 2] * w01 + values[d + 2] * w11));
    }

    /// <summary>
    /// Paints the light as the screen shows it into a picture, a pixel to a value of the fine grid: the
    /// floor's light where floor shows, and a wall's where its top or its face does. The picture must be
    /// FineWidth by FineHeight.
    /// </summary>
    public void PaintPicture(PixelCanvas picture)
    {
        Span<uint> pixels = picture.Edit();
        int n = FineWidth * FineHeight;
        for (int i = 0; i < n; i++) pixels[i] = Colour(shown[i * 3], shown[i * 3 + 1], shown[i * 3 + 2]).Packed;
    }

    /// <summary>
    /// The light the screen shows at a point given in tiles, blended as the picture is drawn: the light of
    /// whatever shows there, floor, face or top. For tests, and for what is drawn flat over the world.
    /// </summary>
    public Rgba ShownAt(double tileX, double tileY) => Blend(shown, tileX, tileY);

    static Rgba Colour(float r, float g, float b) =>
        new((byte)(Math.Min(1f, r) * 255f + 0.5f), (byte)(Math.Min(1f, g) * 255f + 0.5f), (byte)(Math.Min(1f, b) * 255f + 0.5f));
}
