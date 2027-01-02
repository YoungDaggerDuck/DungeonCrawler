// The light in fine: four points to a tile each way, each with how much light comes to the floor there and the way it comes from (decision 0190). The hub is LightField.cs.
//
//   from lamps    what each stamp says of the point (LightStamp.Fine.cs): a shadow's edge lies where it lies and not at the tiles' sides
//   beside that   the glimmer and the day, what bounces, and the day round an opening, which are worked out by the tile and run smoothly from one tile's middle to the next, but never through a wall
//   in a wall     what is seen of a wall's top is lit by the floor beside it: from the open points nearest, a point at a time inward, six at the most (Spread). Two rooms with a wall between them each light their own side of it
//
// The way is a line along the floor toward the light, east and south; how long it is says how much of the light comes along the ground. Right under a torch there is none, between two torches they take from each other, and in a shadow, where all that comes has bounced, it is short. The day stands still in the sky, before what one looks
// at and to its left.
//
// The numbers lie in rows of their own, red, green, blue, east and south, so that the wall's kernel reads eight at a time (ReliefLight.cs).

using System.Numerics;
using System.Runtime.InteropServices;
using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Art.Terrain;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class LightField
{
    /// <summary>How many points there are to a tile, each way.</summary>
    public const int Fine = LightStamp.Fine;

    /// <summary>How far into rock light is known, in points: farther than the top of any rock is seen.</summary>
    public const int Spread = 6;

    /// <summary>How much of the light beside it the top of a built wall takes all over, and of the light two tiles off where none is beside it.</summary>
    public const float BuiltShare = 0.72f, BuiltDeep = 0.6f;

    /// <summary>The way the day comes from.</summary>
    public const float DayEast = -0.55f, DaySouth = 0.22f;

    /// <summary>The size of the grid of points, and of the picture it is painted into.</summary>
    public int FineWidth => Width * Fine;
    public int FineHeight => Height * Fine;

    float[] red = [], green = [], blue = [], east = [], south = [], lamps = [], cave = [];

    // Of each point: 0 while its light is not known, then in which round it was; Queued while it waits for its round, and Shut for the floor of a shut door, which gives none of its light away.
    byte[] known = [];
    const byte Queued = 253, Shut = 254;
    int[] round = [], next = [];

    public ReadOnlySpan<float> Red => red;
    public ReadOnlySpan<float> Green => green;
    public ReadOnlySpan<float> Blue => blue;
    public ReadOnlySpan<float> East => east;
    public ReadOnlySpan<float> South => south;

    /// <summary>How light a colour is to the eye.</summary>
    static float Bright(float r, float g, float b) => 0.30f * r + 0.59f * g + 0.11f * b;

    // In a cave: how much of a lamp's light there is; and what of it hangs in the air about it and comes back from the rock: a share of the bounce, bluer than it is (the shade in a cave is cool).
    const float Lamps = 1.12f, AirR = 0.17f, AirG = 0.20f, AirB = 0.45f;

    /// <summary>How much light there can be at a place, and from how much on there is less and less more of it. It keeps its hue: were each colour cut off for itself, two torches would make yellow and then white where they meet.</summary>
    public const float Most = 1.45f;
    const float MostFrom = 1.05f;

    // How much of the day there is where nothing is a cave's any more. There light is as it was before any of this: it only ever takes away.
    const float NoCave = 0.30f;

    static void Held(ref float r, ref float g, ref float b)
    {
        float most = Math.Max(r, Math.Max(g, b));
        if (most <= MostFrom) return;
        float by = (MostFrom + (Most - MostFrom) * Nearing((most - MostFrom) / (Most - MostFrom))) / most;
        (r, g, b) = (r * by, g * by, b * by);
    }

    // From 0 toward 1, as steeply as x at first and then less and less: 1 - e^-x, near enough.
    static float Nearing(float x) => 1 - 1 / (1 + x * (1 + x * (0.5f + x * 0.1667f)));

    /// <summary>
    /// From how light on a thing looks less light than the light on it would make it, more and more so: half of what can be shown. So what is pale does not burn out by a flame, and what is dark may be lighter there than it is painted. A
    /// place's floor is told by the mean of its ground; a wall pixel by pixel (ReliefLight.cs).
    /// </summary>
    public const float Knee = 0.5f;

    static float Kneed(float light, float tone, float cave)
    {
        float v = light * tone;
        return v <= Knee ? light : light * (1 + cave * ((Knee + (1 - Knee) * Nearing((v - Knee) / (1 - Knee))) / v - 1));
    }

    void BeginPoints()
    {
        int n = Width * Height * Fine * Fine;
        if (red.Length < n)
        {
            (red, green, blue, east, south, lamps, cave) = (new float[n], new float[n], new float[n], new float[n], new float[n], new float[n], new float[n]);
            known = new byte[n];
            near = new bool[Width * Height];
            (round, next) = (new int[n], new int[n]);
        }
        foreach (float[] row in (ReadOnlySpan<float[]>)[red, green, blue, east, south, lamps, cave]) Array.Clear(row, 0, n);
        Array.Clear(known, 0, n);
    }

    // A stamp's points, over the field's tiles from (i0, j0) up to (i1, j1).
    void AddFine(LightStamp stamp, float r, float g, float b, int i0, int i1, int j0, int j1)
    {
        float light = Bright(r, g, b);
        int wide = FineWidth, its = stamp.Size * Fine, x0 = i0 * Fine, many = (i1 - i0) * Fine;
        for (int y = j0 * Fine; y < j1 * Fine; y++)
        {
            int from = (y + (Y0 - stamp.Y0) * Fine) * its + x0 + (X0 - stamp.X0) * Fine, to = y * wide + x0;
            ReadOnlySpan<float> near = stamp.Near.AsSpan(from, many);
            More(red.AsSpan(to, many), near, r);
            More(green.AsSpan(to, many), near, g);
            More(blue.AsSpan(to, many), near, b);
            More(lamps.AsSpan(to, many), near, light);
            More(east.AsSpan(to, many), stamp.East.AsSpan(from, many), light);
            More(south.AsSpan(to, many), stamp.South.AsSpan(from, many), light);
        }
    }

    static void More(Span<float> to, ReadOnlySpan<float> from, float share)
    {
        int k = 0;
        if (Vector.IsHardwareAccelerated)
        {
            Span<Vector<float>> into = MemoryMarshal.Cast<float, Vector<float>>(to);
            ReadOnlySpan<Vector<float>> of = MemoryMarshal.Cast<float, Vector<float>>(from);
            for (int v = 0; v < into.Length; v++) into[v] += of[v] * share;
            k = into.Length * Vector<float>.Count;
        }
        for (; k < to.Length; k++) to[k] += from[k] * share;
    }

    // How much of the way from a tile's middle to the next one's the two points on that side of it lie.
    static readonly float[] toNext = [2f / World.TS, 6f / World.TS];

    void MakePoints()
    {
        int wide = FineWidth;
        for (int j = 0; j < Height; j++)
        {
            for (int i = 0; i < Width; i++)
            {
                int at = j * Width + i;
                if (wall[at]) continue;
                byte mark = shut[at] ? Shut : (byte)1;
                for (int q = 0; q < 4; q++)
                {
                    // Toward each open tile on this side; light does not come round a corner that walls close off on both sides.
                    int sx = (q & 1) * 2 - 1, sy = (q >> 1) * 2 - 1;
                    bool beside = Open(i + sx, j), above = Open(i, j + sy), across = (beside || above) && Open(i + sx, j + sy);
                    int h = beside ? at + sx : at, v = above ? at + sy * Width : at, d = across ? at + sx + sy * Width : at;
                    bool any = Any(own, 4, at, h, v, d), outside = Any(dayOut, 3, at, h, v, d);
                    for (int b = 0; b < 2; b++)
                    {
                        int row = (j * Fine + (sy < 0 ? 1 - b : 2 + b)) * wide + i * Fine;
                        for (int a = 0; a < 2; a++)
                        {
                            int p = row + (sx < 0 ? 1 - a : 2 + a);
                            float wa = toNext[a], wb = toNext[b], w0 = (1 - wa) * (1 - wb), w1 = wa * (1 - wb), w2 = (1 - wa) * wb, w3 = wa * wb, r = red[p], g = green[p], l = blue[p], sun = 0;
                            if (any)
                            {
                                r += w0 * own[at * 4] + w1 * own[h * 4] + w2 * own[v * 4] + w3 * own[d * 4];
                                g += w0 * own[at * 4 + 1] + w1 * own[h * 4 + 1] + w2 * own[v * 4 + 1] + w3 * own[d * 4 + 1];
                                l += w0 * own[at * 4 + 2] + w1 * own[h * 4 + 2] + w2 * own[v * 4 + 2] + w3 * own[d * 4 + 2];
                                sun = w0 * own[at * 4 + 3] + w1 * own[h * 4 + 3] + w2 * own[v * 4 + 3] + w3 * own[d * 4 + 3];
                            }
                            float backR = w0 * back[at * 3] + w1 * back[h * 3] + w2 * back[v * 3] + w3 * back[d * 3], backG = w0 * back[at * 3 + 1] + w1 * back[h * 3 + 1] + w2 * back[v * 3 + 1] + w3 * back[d * 3 + 1];
                            float backB = w0 * back[at * 3 + 2] + w1 * back[h * 3 + 2] + w2 * back[v * 3 + 2] + w3 * back[d * 3 + 2], dark = Math.Max(0, 1 - sun / NoCave);
                            if (dark > 0)
                            {
                                float moreR = r + red[p] * (Lamps - 1) + backR * AirR, moreG = g + green[p] * (Lamps - 1) + backG * AirG, moreB = l + blue[p] * (Lamps - 1) + backB * AirB;
                                Held(ref moreR, ref moreG, ref moreB);
                                (r, g, l) = (Math.Min(r, 1) * (1 - dark) + moreR * dark, Math.Min(g, 1) * (1 - dark) + moreG * dark, Math.Min(l, 1) * (1 - dark) + moreB * dark);
                            }
                            cave[p] = dark;
                            (r, g, l) = (Math.Max(dark > 0 ? r : Math.Min(r, 1), backR), Math.Max(dark > 0 ? g : Math.Min(g, 1), backG), Math.Max(dark > 0 ? l : Math.Min(l, 1), backB));
                            if (outside)
                            {
                                r = Math.Max(r, w0 * dayOut[at * 3] + w1 * dayOut[h * 3] + w2 * dayOut[v * 3] + w3 * dayOut[d * 3]);
                                g = Math.Max(g, w0 * dayOut[at * 3 + 1] + w1 * dayOut[h * 3 + 1] + w2 * dayOut[v * 3 + 1] + w3 * dayOut[d * 3 + 1]);
                                l = Math.Max(l, w0 * dayOut[at * 3 + 2] + w1 * dayOut[h * 3 + 2] + w2 * dayOut[v * 3 + 2] + w3 * dayOut[d * 3 + 2]);
                            }
                            float all = Math.Max(Bright(r, g, l), lamps[p] + sun);
                            (red[p], green[p], blue[p], known[p]) = (r, g, l, mark);
                            (east[p], south[p]) = all > 1e-4f ? ((east[p] + sun * DayEast) / all, (south[p] + sun * DaySouth) / all) : (0, 0);
                        }
                    }
                }
            }
        }
        IntoRock();
        if (anyBuilt) LightBuilt();
        LightTops();
    }

    // The light on the tops of rock, for each point of its tiles: red, green, blue, and the way it comes from.
    readonly float[][] tops = [[], [], [], [], []];

    void FromFloor(int k, float[] floor)
    {
        if (tops[k].Length < floor.Length) tops[k] = new float[floor.Length];
        Array.Copy(floor, tops[k], FineWidth * FineHeight);
    }

    // How much of a floor's light there is on a top, by the square of how many points away it lies: nearly all of it on a wall one tile broad, and past that soon none. So the light on a top ends softly and round where the floor that gives it ends; and rock
    // two tiles broad is lit on this side alone: its far side is another room's, which one does not see from here (the owner, 28 December 2026: "sometimes you can see tops of walls behind the current wall? Even when you shouldn't be able to see that room?").
    const float TopReach = 1.55f * Fine;
    static readonly float[] onTop = [.. Enumerable.Range(0, (int)(TopReach * TopReach) + 1).Select(d => MathF.Sqrt(d)).Select(far => far <= Fine ? 1 - 0.012f * far : (1 - 0.012f * Fine) * (TopReach - far) / (TopReach - Fine))];

    // Of each point, where on a floor its light comes from, the row in the upper half of the number and the column in the lower, or -1; and how light it is on a floor.
    int[] lent = [];
    float[] glow = [];

    // One rule for every rock (the owner, 28 December 2026: "Can we make sure they also play into the same principles as other walls? And same lighting etc.? We want a coherent game!"): a top is the lightest there is of a rock, for it takes the light of the
    // brightest floor about it, whichever side that is on. (What lies before its front is that front's own light: ReliefLight.cs takes the brighter.) So the top of a thin wall is lit though the floor behind it is dark.
    //
    // It is found in two sweeps, down and up again: a point asks its neighbours which place on a floor lights them, and takes the one that lights itself most.
    void LightTops()
    {
        int wide = FineWidth, n = wide * FineHeight;
        FromFloor(0, red);
        FromFloor(1, green);
        FromFloor(2, blue);
        FromFloor(3, east);
        FromFloor(4, south);
        if (lent.Length < n) (lent, glow) = (new int[n], new float[n]);
        bool any = false;
        for (int j = 0; j < Height; j++)
            for (int i = 0; i < Width; i++)
            {
                int at = j * Width + i;
                bool open = !wall[at];
                near[at] = !open && !built[at] && AnyOpen(i, j);
                any |= near[at];
                for (int v = 0; v < Fine; v++)
                {
                    int p = (j * Fine + v) * wide + i * Fine;
                    for (int u = 0; u < Fine; u++, p++) (lent[p], glow[p]) = open ? (j * Fine + v << 16 | i * Fine + u, Bright(red[p], green[p], blue[p])) : (-1, 0);
                }
            }
        if (!any) return;
        if (far.Length < Width * Height) far = new sbyte[Width * Height];
        Array.Clear(far, 0, Width * Height);
        // Rock two tiles deep or more with a floor before it: the edge toward that floor is lit by nothing that lies behind the rock (see below).
        for (int j = 1; j < Height - 1; j++)
            for (int i = 0; i < Width; i++)
                if (near[j * Width + i] && !wall[(j + 1) * Width + i] && wall[(j - 1) * Width + i]) (far[j * Width + i], far[(j - 1) * Width + i]) = (2, 1);
        Lend(1);
        Lend(-1);
        for (int j = 0; j < Height; j++)
            for (int i = 0; i < Width; i++)
            {
                if (!near[j * Width + i]) continue;
                for (int v = 0; v < Fine; v++)
                    for (int u = 0; u < Fine; u++)
                    {
                        int y = j * Fine + v, x = i * Fine + u, p = y * wide + x, place = lent[p];
                        if (place < 0)
                        {
                            (tops[0][p], tops[1][p], tops[2][p]) = (0, 0, 0);
                            continue;
                        }
                        int from = (place >> 16) * wide + (place & 0xFFFF);
                        float share = OnTop(place, x, y);
                        (tops[0][p], tops[1][p], tops[2][p], tops[3][p], tops[4][p]) = (red[from] * share, green[from] * share, blue[from] * share, east[from], south[from]);
                    }
            }
    }

    // A front takes most of the lower tile of rock two tiles deep, so the edge of the top over it lies no further than a tile and a quarter from the floor behind: it would be lit from there, and give away what lies before it to somebody who
    // cannot see it (the owner, 28 December 2026: "sometimes you can see tops of walls behind the current wall? Even when you shouldn't be able to see that room?"). No floor behind such rock lights that edge: 2 the lower tile, 1 the upper, whose
    // lower half it is.
    sbyte[] far = [];

    // Which walls have an open tile within two of them.
    bool[] near = [];

    bool AnyOpen(int i, int j)
    {
        for (int y = Math.Max(0, j - 2); y <= Math.Min(Height - 1, j + 2); y++)
            for (int x = Math.Max(0, i - 2); x <= Math.Min(Width - 1, i + 2); x++)
                if (!wall[y * Width + x]) return true;
        return false;
    }

    static float OnTop(int place, int x, int y)
    {
        int dx = (place & 0xFFFF) - x, dy = (place >> 16) - y, d = dx * dx + dy * dy;
        return d < onTop.Length ? onTop[d] : 0;
    }

    // One sweep over the walls near a floor, from the first point to the last or back.
    void Lend(int way)
    {
        int wide = FineWidth, high = FineHeight;
        for (int row = 0; row < high; row++)
        {
            int y = way > 0 ? row : high - 1 - row, tiles = y / Fine * Width, tile = y / Fine;
            for (int column = 0; column < Width; column++)
            {
                int i = way > 0 ? column : Width - 1 - column;
                if (!near[tiles + i]) continue;
                int from = far[tiles + i] switch { 2 => (tile - 1) * Fine, 1 when y % Fine >= Fine / 2 => tile * Fine, _ => int.MinValue };
                for (int k = 0; k < Fine; k++)
                {
                    int x = i * Fine + (way > 0 ? k : Fine - 1 - k), p = y * wide + x, best = lent[p];
                    float most = best < 0 ? 0 : LightOf(best, x, y);
                    bool west = x - way >= 0 && x - way < wide, above = y - way >= 0 && y - way < high, eastward = x + way >= 0 && x + way < wide;
                    if (west) Ask(lent[p - way], x, y, from, ref best, ref most);
                    if (above)
                    {
                        int over = p - way * wide;
                        if (west) Ask(lent[over - way], x, y, from, ref best, ref most);
                        Ask(lent[over], x, y, from, ref best, ref most);
                        if (eastward) Ask(lent[over + way], x, y, from, ref best, ref most);
                    }
                    lent[p] = best;
                }
            }
        }
    }

    void Ask(int place, int x, int y, int from, ref int best, ref float most)
    {
        if (place < 0 || place == best || place >> 16 < from) return;
        float light = LightOf(place, x, y);
        if (light > most) (best, most) = (place, light);
    }

    float LightOf(int place, int x, int y) => glow[(place >> 16) * FineWidth + (place & 0xFFFF)] * OnTop(place, x, y);

    // Whether any of four tiles has a number that is not 0 in a row of so many numbers a tile.
    static bool Any(float[] of, int each, int a, int b, int c, int d) =>
        of[a * each] + of[a * each + 1] + of[a * each + 2] + of[b * each] + of[b * each + 1] + of[b * each + 2] + of[c * each] + of[c * each + 1] + of[c * each + 2] + of[d * each] + of[d * each + 1] + of[d * each + 2] > 0;

    // From the open points into the rock beside them: in each round those next to a known one, each the mean of all the known ones round it.
    void IntoRock()
    {
        int wide = FineWidth, high = FineHeight, many = 0;
        for (int j = 0; j < Height; j++)
            for (int i = 0; i < Width; i++)
            {
                if (!wall[j * Width + i]) continue;
                bool north = Open(i, j - 1), southward = Open(i, j + 1), west = Open(i - 1, j), eastward = Open(i + 1, j);
                if (!north && !southward && !west && !eastward) continue;
                for (int v = 0; v < Fine; v++)
                    for (int u = 0; u < Fine; u++)
                    {
                        if (!(north && v == 0 || southward && v == Fine - 1 || west && u == 0 || eastward && u == Fine - 1)) continue;
                        int p = (j * Fine + v) * wide + i * Fine + u;
                        round[many++] = p;
                        known[p] = Queued;
                    }
            }
        for (byte turn = 2; turn < 2 + Spread && many > 0; turn++)
        {
            for (int k = 0; k < many; k++)
            {
                int p = round[k], x = p % wide, y = p / wide, count = 0;
                float r = 0, g = 0, b = 0, e = 0, s = 0, c = 0;
                for (int dy = y > 0 ? -1 : 0; dy <= (y < high - 1 ? 1 : 0); dy++)
                    for (int dx = x > 0 ? -1 : 0; dx <= (x < wide - 1 ? 1 : 0); dx++)
                    {
                        int o = p + dy * wide + dx;
                        if (known[o] == 0 || known[o] >= turn) continue;
                        count++;
                        (r, g, b, e, s, c) = (r + red[o], g + green[o], b + blue[o], e + east[o], s + south[o], c + cave[o]);
                    }
                if (count == 0) continue;
                float share = 1f / count;
                (red[p], green[p], blue[p], east[p], south[p], cave[p]) = (r * share, g * share, b * share, e * share, s * share, c * share);
            }
            for (int k = 0; k < many; k++) known[round[k]] = turn;
            int more = 0;
            for (int k = 0; k < many; k++)
            {
                int p = round[k], x = p % wide, y = p / wide;
                if (x > 0 && known[p - 1] == 0) known[next[more++] = p - 1] = Queued;
                if (x < wide - 1 && known[p + 1] == 0) known[next[more++] = p + 1] = Queued;
                if (y > 0 && known[p - wide] == 0) known[next[more++] = p - wide] = Queued;
                if (y < high - 1 && known[p + wide] == 0) known[next[more++] = p + wide] = Queued;
            }
            (round, next, many) = (next, round, more);
        }
        for (int k = 0; k < many; k++) known[round[k]] = 0;
    }

    // The light on the top of a wall that is built (decision 0111). Rock's top is lit on the side its room is and black beyond; what is built is seen whole: all of its top takes BuiltShare of the brightest open tile beside it, so that a house lit from within keeps its corners in the dark, and one with no open tile beside
    // it BuiltDeep of the brightest two tiles off, so that a thick wall is paved and not a hole. Each side keeps its own light where that is the brighter.
    void LightBuilt()
    {
        for (int j = 0; j < Height; j++)
        {
            for (int i = 0; i < Width; i++)
            {
                if (!built[j * Width + i]) continue;
                (float r, float g, float b) = Brightest(i, j, 1);
                float share = BuiltShare;
                if (r + g + b <= 0)
                {
                    (r, g, b) = Brightest(i, j, 2);
                    share = BuiltDeep;
                }
                for (int v = 0; v < Fine; v++)
                    for (int u = 0; u < Fine; u++)
                    {
                        int p = (j * Fine + v) * FineWidth + i * Fine + u;
                        (red[p], green[p], blue[p]) = (Math.Max(red[p], r * share), Math.Max(green[p], g * share), Math.Max(blue[p], b * share));
                    }
            }
        }
    }

    /// <summary>
    /// The light at a place given in tiles, between the four points round it: what something that stands there is tinted with. It is the same blend the ground's picture is drawn with, so a thing is lit as the ground under it is. In rock it is the light its top has. Outside the field it is dark.
    /// </summary>
    public Rgba FloorAt(double tileX, double tileY)
    {
        if (!Round(tileX, tileY, out int a, out int b, out int c, out int d, out float w00, out float w10, out float w01, out float w11)) return Rgba.Black;
        return Colour(red[a] * w00 + red[b] * w10 + red[c] * w01 + red[d] * w11, green[a] * w00 + green[b] * w10 + green[c] * w01 + green[d] * w11, blue[a] * w00 + blue[b] * w10 + blue[c] * w01 + blue[d] * w11);
    }

    /// <summary>The way the light at a place comes from, east and south; its length how much of it comes along the ground, up to 1.</summary>
    public (float East, float South) WayAt(double tileX, double tileY) =>
        !Round(tileX, tileY, out int a, out int b, out int c, out int d, out float w00, out float w10, out float w01, out float w11) ? (0, 0)
            : (east[a] * w00 + east[b] * w10 + east[c] * w01 + east[d] * w11, south[a] * w00 + south[b] * w10 + south[c] * w01 + south[d] * w11);

    /// <summary>How much of a cave a place given in tiles is, from 0 in any daylight to 1.</summary>
    public float CaveOn(double tileX, double tileY) =>
        !Round(tileX, tileY, out int a, out int b, out int c, out int d, out float w00, out float w10, out float w01, out float w11) ? 0 : cave[a] * w00 + cave[b] * w10 + cave[c] * w01 + cave[d] * w11;

    // The four points round a place, and the share of each.
    bool Round(double tileX, double tileY, out int a, out int b, out int c, out int d, out float w00, out float w10, out float w01, out float w11)
    {
        double fx = (tileX - X0) * Fine - 0.5, fy = (tileY - Y0) * Fine - 0.5;
        (a, b, c, d, w00, w10, w01, w11) = (0, 0, 0, 0, 0, 0, 0, 0);
        if (fx < -0.5 || fy < -0.5 || fx > FineWidth - 0.5 || fy > FineHeight - 0.5) return false;
        int x = Num.Clamp(Num.FloorToInt(fx), 0, FineWidth - 1), y = Num.Clamp(Num.FloorToInt(fy), 0, FineHeight - 1), x1 = Math.Min(x + 1, FineWidth - 1), y1 = Math.Min(y + 1, FineHeight - 1);
        float tx = (float)Num.Clamp(fx - x, 0, 1), ty = (float)Num.Clamp(fy - y, 0, 1);
        (a, b, c, d) = (y * FineWidth + x, y * FineWidth + x1, y1 * FineWidth + x, y1 * FineWidth + x1);
        (w00, w10, w01, w11) = ((1 - tx) * (1 - ty), tx * (1 - ty), (1 - tx) * ty, tx * ty);
        return true;
    }

    // How much of a front's light is that of all the open floor about it, and not of the strip at its foot alone: what lights a wall is the whole floor it looks out on, so its light does not end where a shadow on the ground does.
    const float FromAbout = 0.42f, AtEnds = 0.65f;

    // The mean light of the floor before a front, whose foot lies at a tile: that tile, twice; those to either side of it, before it and beside its ends; and the one farther out.
    void About(int i, int row, Span<float> to)
    {
        to.Clear();
        float sum = 0;
        void Add(int x, int y, float share, Span<float> to)
        {
            if (!Open(x, y)) return;
            int p = (y * Fine + 1) * FineWidth + x * Fine + 1, q = p + FineWidth + 1;
            to[0] += share * (red[p] + red[q]);
            to[1] += share * (green[p] + green[q]);
            to[2] += share * (blue[p] + blue[q]);
            to[3] += share * (east[p] + east[q]);
            to[4] += share * (south[p] + south[q]);
            sum += 2 * share;
        }
        Add(i, row, 2, to);
        Add(i - 1, row, 1, to);
        Add(i + 1, row, 1, to);
        Add(i - 1, row - 1, 1, to);
        Add(i + 1, row - 1, 1, to);
        Add(i, row + 1, 1, to);
        if (sum > 0)
            for (int k = 0; k < 5; k++) to[k] /= sum;
    }

    /// <summary>
    /// The light at the foot of the front that the wall at a tile has (`faced`), or whose top it lies behind, for the sixteen pixels along it: red, green, blue, and the way it comes from. False if there is no front there.
    /// </summary>
    internal bool Foot(int tx, int ty, Span<float> to, out bool faced)
    {
        int i = tx - X0, j = ty - Y0;
        faced = j + 1 < Height && j >= 0 && i >= 0 && i < Width && !wall[(j + 1) * Width + i];
        if (i < 0 || j < 0 || i >= Width || j >= Height) return false;
        int row = j + 1 < Height && !wall[(j + 1) * Width + i] ? j + 1 : j + 2 < Height && !wall[(j + 2) * Width + i] ? j + 2 : -1;
        if (row < 0) return false;
        // What all the floor before it gives, for this tile and for those beside it that show a front in the same line: it goes evenly from the middle of one to the middle of the next, or there were an upright edge of light between two blocks.
        Span<float> own = stackalloc float[5], toWest = stackalloc float[5], toEast = stackalloc float[5];
        About(i, row, own);
        if (InLine(i - 1)) About(i - 1, row, toWest); else own.CopyTo(toWest);
        if (InLine(i + 1)) About(i + 1, row, toEast); else own.CopyTo(toEast);
        bool InLine(int x) => Open(x, row) && x >= 0 && x < Width && !Open(x, row - 1);
        // At an end that stands free it turns to the floor beside it, and takes that light more and more.
        int first = row * Fine * FineWidth + i * Fine, second = first + FineWidth, beside = first - 2 * FineWidth;
        bool west = Open(i - 1, row - 1), east_ = Open(i + 1, row - 1);
        for (int lx = 0; lx < World.TS; lx++)
        {
            float at = Math.Clamp((lx + 0.5f) / LightStamp.FineStep - 0.5f, 0, Fine - 1);
            int a = Math.Min((int)at, Fine - 2);
            float t = at - a, w = (1 - t) / 2 * (1 - FromAbout), w2 = t / 2 * (1 - FromAbout);
            float end = east_ && lx > 7 ? (lx - 7) * AtEnds / 8 : west && lx < 8 ? (8 - lx) * AtEnds / 8 : 0, off = (lx + 0.5f) / World.TS - 0.5f, away = Math.Abs(off);
            int side = lx > 7 ? beside + Fine : beside - 1;
            ReadOnlySpan<float> next = off < 0 ? toWest : toEast;
            for (int k = 0; k < 5; k++)
            {
                float[] of = k == 0 ? red : k == 1 ? green : k == 2 ? blue : k == 3 ? east : south;
                float light = (of[first + a] + of[second + a]) * w + (of[first + a + 1] + of[second + a + 1]) * w2 + FromAbout * (own[k] * (1 - away) + next[k] * away);
                to[k * World.TS + lx] = end > 0 ? light * (1 - end) + of[side] * end : light;
            }
        }
        return true;
    }

    /// <summary>How much of a front's light comes to the top behind it, for each row of the tile to its north: all of it by the edge, and none on the far half of that tile, which is another room's.</summary>
    internal static float Behind(int row) => Math.Clamp((row - 7) / 6f, 0, 1);

    /// <summary>The light on the top of a wall, over its tile's sixteen pixels at one row of it, `y` counted in art pixels (LightTops).</summary>
    internal void TopRow(int tx, int y, Span<float> to)
    {
        float down = Math.Clamp((y + 0.5f) / LightStamp.FineStep - 0.5f - Y0 * Fine, 0, FineHeight - 1);
        int upper = (int)down, lower = Math.Min(upper + 1, FineHeight - 1), start = (tx - X0) * Fine;
        float v = down - upper;
        for (int lx = 0; lx < World.TS; lx++)
        {
            float at = Math.Clamp(start + (lx + 0.5f) / LightStamp.FineStep - 0.5f, 0, FineWidth - 1);
            int a = (int)at, b = Math.Min(a + 1, FineWidth - 1);
            float t = at - a, w00 = (1 - t) * (1 - v), w10 = t * (1 - v), w01 = (1 - t) * v, w11 = t * v;
            int p = upper * FineWidth + a, q = upper * FineWidth + b, r = lower * FineWidth + a, s = lower * FineWidth + b;
            for (int k = 0; k < 5; k++)
            {
                float[] of = tops[k];
                to[k * World.TS + lx] = of[p] * w00 + of[q] * w10 + of[r] * w01 + of[s] * w11;
            }
        }
    }

    /// <summary>
    /// The light the screen shows at a place given in tiles: the floor's where floor shows; where a wall's front stands, that on the floor at its foot; and where the top of a wall is drawn, half a tile up the screen, the light that top has, or, over a front, that at the front's foot (decisions 0021 and 0190). For tests, and for what
    /// is drawn flat over the world. How light a pixel of rock then is goes by the way it faces too (ReliefLight.cs).
    /// </summary>
    public Rgba ShownAt(double tileX, double tileY)
    {
        int i = Num.FloorToInt(tileX) - X0, j = Num.FloorToInt(tileY) - Y0, below = Num.FloorToInt(tileY + Up) - Y0;
        if (i < 0 || j < 0 || i >= Width || j >= Height) return Rgba.Black;
        if (Faced(i, j)) return OnFront(tileX, j);
        if (below >= Height || !wall[below * Width + i]) return FloorAt(tileX, tileY);
        return OnTop(tileX, tileY + Up, below);
    }

    // The light on the top of the wall in a row of the field, at a place of its tile: that of tops, and over a front no less than that front's.
    Rgba OnTop(double tileX, double tileY, int row)
    {
        if (!Round(tileX, tileY, out int a, out int b, out int c, out int d, out float w00, out float w10, out float w01, out float w11)) return Rgba.Black;
        Span<float> all = stackalloc float[5 * World.TS];
        int tx = Num.FloorToInt(tileX), lx = Math.Clamp((int)((tileX - tx) * World.TS), 0, World.TS - 1);
        float r = tops[0][a] * w00 + tops[0][b] * w10 + tops[0][c] * w01 + tops[0][d] * w11, g = tops[1][a] * w00 + tops[1][b] * w10 + tops[1][c] * w01 + tops[1][d] * w11, l = tops[2][a] * w00 + tops[2][b] * w10 + tops[2][c] * w01 + tops[2][d] * w11;
        if (!Foot(tx, row + Y0, all, out bool faced)) return Colour(r, g, l);
        float share = faced ? 1 : Behind((int)((tileY - row - Y0) * World.TS)), footR = all[lx] * share, footG = all[World.TS + lx] * share, footB = all[2 * World.TS + lx] * share;
        return footR + footG + footB > r + g + l ? Colour(footR, footG, footB) : Colour(r, g, l);
    }

    // The light on the front of the wall in a row of the field, at a place along it.
    Rgba OnFront(double tileX, int row)
    {
        Span<float> all = stackalloc float[5 * World.TS];
        int tx = Num.FloorToInt(tileX), lx = Math.Clamp((int)((tileX - tx) * World.TS), 0, World.TS - 1);
        return Foot(tx, row + Y0, all, out _) ? Colour(all[lx], all[World.TS + lx], all[2 * World.TS + lx]) : Rgba.Black;
    }

    // How far up the screen from its place on the ground a wall's top is drawn, in tiles.
    const double Up = Look.TopRise / (double)World.TS;

    /// <summary>How much of a cave a wall's place is, from 0 to 1: that of the floor its front stands on, or of the points about its middle.</summary>
    internal float CaveAt(int tx, int ty)
    {
        int i = tx - X0, j = ty - Y0;
        if (i < 0 || j < 0 || i >= Width || j >= Height) return 0;
        if (j + 1 < Height && !wall[(j + 1) * Width + i]) j++;
        int row = j * Fine * FineWidth + i * Fine;
        float most = 0;
        for (int v = 0; v < Fine; v += Fine - 1)
            for (int u = 0; u < Fine; u += Fine - 1) most = Math.Max(most, cave[row + v * FineWidth + u]);
        return most;
    }

    /// <summary>What light is said by in a picture that is laid over the world: half of it, so that there can be more than 1 (BlendMode.Overlight).</summary>
    public const float Said = 127.5f;

    /// <summary>Paints the light on the ground into a picture, a pixel to a point, said by half (Said). The picture must be FineWidth by FineHeight.</summary>
    public void PaintPicture(PixelCanvas picture)
    {
        Span<uint> pixels = picture.Edit();
        int wide = FineWidth;
        for (int j = 0; j < Height; j++)
            for (int i = 0; i < Width; i++)
            {
                (float toneR, float toneG, float toneB) = TerrainLooks.BodyOf(under[j * Width + i]);
                for (int v = 0; v < Fine; v++)
                    for (int p = (j * Fine + v) * wide + i * Fine, end = p + Fine; p < end; p++)
                    {
                        float r = red[p], g = green[p], b = blue[p], dark = cave[p];
                        if (dark > 0) (r, g, b) = (Kneed(r, toneR, dark), Kneed(g, toneG, dark), Kneed(b, toneB, dark));
                        pixels[p] = (uint)(r * Said + 0.5f) | (uint)(g * Said + 0.5f) << 8 | (uint)(b * Said + 0.5f) << 16 | 0xFF000000;
                    }
            }
    }
}
