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
//              opening where it is brighter (kept apart, so it is not bounced further). Then make the points.
//
// Sky is read from the ground alone, so a wall built on sky ground leaves the sky open: the roof is still open above
// it, and the tiles round it are as deep as they were. Both distances are exact at every tile of the field because the
// sky, and the walls, are read Deep tiles past it, and neither reaches further than Deep tiles.
//
// A shut door (decision 0117) is floor that light reaches and does not leave: a stamp stops at it, nothing bounces from it, the
// day outside does not come past it, and no tile beside it takes any of its light.
//
// What everything is lit from is finer than that: four points to a tile each way, each with the light that comes to it and the way it comes from (LightField.Points.cs, decision 0190). What is here is how light a tile is in all: what bounces, and what tests and doors ask.
//
// Ground, walls and things are lit from those points: the ground from a picture of them, drawn smoothed over it (PaintPicture); a wall pixel by pixel, by which way each one faces (ReliefLight.cs); a thing by the light at its foot (FloorAt). Unlit is black.

using Engine;
using Engine.Graphics;
using Game.Content;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class LightField
{
    const int Bounces = 3;
    const float BounceShare = 0.5f;

    // By tile, three numbers each: the light in all; the same a step of the bounce ago; what bounces back to a tile from those beside it; the day round an opening. And, four numbers each, what is there without any lamp: the glimmer and the day; the fourth how light the day alone is.
    float[] floor = [], scratch = [], back = [], dayOut = [], own = [];
    bool[] wall = [], shut = [];

    // The walls among them that are built and not rock (decision 0111); and whether there are any.
    bool[] built = [];
    ushort[] under = []; // what lies on each tile: boards, or its ground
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
            back = new float[n * 3];
            own = new float[n * 4];
            wall = new bool[n];
            shut = new bool[n];
            built = new bool[n];
            under = new ushort[n];
        }
        Array.Clear(floor, 0, n * 3);
        Array.Clear(dayOut, 0, n * 3);
        Array.Clear(own, 0, n * 4);
        anyBuilt = false;
        BeginPoints();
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
                if (chunk != null && stands == Tiles.None && chunk.Tiles(TileLayer.Ground)[index] is var ground && Glimmer.Has(ground) && chunk.States(TileLayer.Ground)[index] == Tiles.OfAHollow)
                {
                    int at = j * width + i;
                    (float r, float g, float b) = Glimmer.Of(ground);
                    (floor[at * 3], floor[at * 3 + 1], floor[at * 3 + 2]) = (own[at * 4], own[at * 4 + 1], own[at * 4 + 2]) = (r, g, b);
                }
                built[j * width + i] = isBuilt[stands];
                under[j * width + i] = chunk == null ? Tiles.None : chunk.Tiles(TileLayer.Floor)[index] is not Tiles.None and var boards ? boards : chunk.Tiles(TileLayer.Ground)[index];
                anyBuilt |= isBuilt[stands];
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
                grove[j * skyWidth + i] = (byte)(ground == Tiles.SkySilt || ground == Tiles.SkySandstone ? 11 : Tiles.IsWhitefell(ground) ? 12 : Tiles.IsReedmere(ground) ? 13 : Tiles.IsFireIsle(ground) ? 14 : Tiles.IsFireShore(ground) ? ground == Tiles.CinderSand ? 17 : 18 : Tiles.IsRuinIsle(ground) ? 15 : ground == Tiles.JungleGrass ? 16 : Tiles.IsPale(ground) ? 19 : Tiles.IsAutumn(ground) ? 20 : Tiles.IsReef(ground) ? 21 : Tiles.IsNight(ground) ? 22 : Tiles.IsHall(ground) ? 8 + ground - Tiles.WhiteMarbleHall : ground == Tiles.GroveRoom ? 2 : Tiles.IsGroveGround(ground) ? 1 : ground == Tiles.TavernRoom ? 4 : Tiles.IsTavernGround(ground) ? 3 : Tiles.IsCoast(ground) ? 5 : ground == Tiles.SilverGrass ? 6 : Tiles.IsLagoon(ground) ? 7 : 0);
                // (A stone or a board in the water of a place has that place's light and no other: milestone 31.)
                if (i > 0 && ground is (Tiles.SteppingStone or Tiles.Landing or Tiles.BogLanding) && grove[j * skyWidth + i - 1] >= 19) grove[j * skyWidth + i] = grove[j * skyWidth + i - 1];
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
                        12 => Daylight.OnSnow(depth[s] / (double)Straight, X0 + i, Y0 + j, clock),
                        13 => Daylight.OnMarsh(depth[s] / (double)Straight, X0 + i, Y0 + j, clock),
                        14 => Daylight.OnFire(depth[s] / (double)Straight, X0 + i, Y0 + j, clock),
                        15 => Daylight.OnRuins(depth[s] / (double)Straight, X0 + i, Y0 + j, clock),
                        16 => Daylight.OnPalms(depth[s] / (double)Straight, X0 + i, Y0 + j, clock),
                        19 => Daylight.OnPale(depth[s] / (double)Straight, X0 + i, Y0 + j, clock),
                        22 => Daylight.AtNight(depth[s] / (double)Straight, X0 + i, Y0 + j, clock),
                        21 => Daylight.OnReef(depth[s] / (double)Straight, X0 + i, Y0 + j, clock),
                        20 => Daylight.InAutumn(depth[s] / (double)Straight, X0 + i, Y0 + j, clock),
                        17 or 18 => Daylight.OnFireShore(depth[s] / (double)Straight, X0 + i, Y0 + j, clock, grove[s] == 18),
                        _ => Daylight.InHall(depth[s] / (double)Straight, grove[s] - 8),
                    };
                    // The tavern's own rooms, when somebody in there has put the lights out.
                    if (grove[s] == 4 && gloom > 0) (r, g, b) = (r * (float)(1 - 0.92 * gloom), g * (float)(1 - 0.90 * gloom), b * (float)(1 - 0.72 * gloom));
                    (r, g, b) = (r * k, g * k, b * k);
                    floor[at * 3] += r;
                    floor[at * 3 + 1] += g;
                    floor[at * 3 + 2] += b;
                    own[at * 4] += r;
                    own[at * 4 + 1] += g;
                    own[at * 4 + 2] += b;
                    own[at * 4 + 3] = Bright(r, g, b);
                }
                else if (outside[s] <= most)
                {
                    // Kept apart and laid after the bounce (Finish), so that it is not carried further than Deep tiles.
                    (r, g, b) = grove[s] == 12 ? Daylight.OnSnow(1, X0 + i, Y0 + j, clock) : grove[s] == 13 ? Daylight.OnMarsh(1, X0 + i, Y0 + j, clock) : grove[s] == 14 ? Daylight.OnFire(1, X0 + i, Y0 + j, clock) : grove[s] == 15 ? Daylight.OnRuins(1, X0 + i, Y0 + j, clock) : grove[s] == 16 ? Daylight.OnPalms(1, X0 + i, Y0 + j, clock) : grove[s] == 19 ? Daylight.OnPale(1, X0 + i, Y0 + j, clock) : grove[s] == 22 ? Daylight.AtNight(1, X0 + i, Y0 + j, clock) : grove[s] == 21 ? Daylight.OnReef(1, X0 + i, Y0 + j, clock) : grove[s] == 20 ? Daylight.InAutumn(1, X0 + i, Y0 + j, clock) : grove[s] > 16 ? Daylight.OnFireShore(1, X0 + i, Y0 + j, clock, grove[s] == 18) : grove[s] > 10 ? Daylight.OnSand(1, X0 + i, Y0 + j, clock) : grove[s] > 7 ? Daylight.InHall(1, grove[s] - 8) : grove[s] > 5 ? Daylight.OnBorder(1, grove[s] == 7) : Daylight.At(1, X0 + i, Y0 + j, clock);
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
        if (i0 >= i1 || j0 >= j1) return;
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
        AddFine(stamp, r, g, b, i0, i1, j0, j1);
    }

    /// <summary>Caps the light, lets it bounce into the shadows, and makes the fine grid.</summary>
    public void Finish()
    {
        int n = Width * Height * 3;
        for (int i = 0; i < n; i++)
            if (floor[i] > 1) floor[i] = 1;
        Array.Clear(back, 0, n);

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
                        if (best > back[at * 3 + c]) back[at * 3 + c] = best;
                        if (best > floor[at * 3 + c]) floor[at * 3 + c] = best;
                    }
                }
            }
        }

        // The day round an opening, laid after the bounce so that it goes no further than Deep tiles out.
        for (int i = 0; i < n; i++)
            if (dayOut[i] > floor[i]) floor[i] = dayOut[i];

        MakePoints();
    }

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

    static readonly bool[] isBuilt = [.. Tiles.All.Select(k => k.Built)];

    // True for a wall with open ground south of it, inside the field.
    bool Faced(int i, int j) => wall[j * Width + i] && j + 1 < Height && !wall[(j + 1) * Width + i];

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

    // As a colour to tint something with, which cannot make it lighter than it is painted: of more than that, the hue.
    static Rgba Colour(float r, float g, float b)
    {
        float k = 255f / Math.Max(1f, Math.Max(r, Math.Max(g, b)));
        return new Rgba((byte)(r * k + 0.5f), (byte)(g * k + 0.5f), (byte)(b * k + 0.5f));
    }
}
