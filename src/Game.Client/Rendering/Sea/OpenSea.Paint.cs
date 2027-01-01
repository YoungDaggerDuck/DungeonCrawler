// A frame of an open sea (OpenSea.cs is the hub): a picture as large as the window and a little more, laid on the ground before the light falls, so the world's light is its light. Its still water is copied from its chunks, and over it
// the waves are worked out for each pixel from the clock and the place alone: a chop that crosses itself, long waves that come in toward the shore wherever the shore lies, the bed bent by them by whole pixels, the water's own tone a
// step lighter where a side turns to the light and a step darker where it turns away, their light and shade in steps, thin lines of light along a crest, and a net of light on the bed of the shallows.
//
// It is painted again when the clock has moved a step on, or the view has left what was painted, or a chunk under it was made again.

using System.Numerics;
using Engine;
using Engine.Graphics;
using Game.Art;

namespace Game.Rendering;

public sealed partial class OpenSea
{
    // How far past the view it is painted, in pixels: the view may move so far before it must be painted again. The outermost few are never painted, since a pixel's bed is read from as far beside it.
    const int Pad = 12, Bend = 3;

    /// <summary>How many times a second it moves on.</summary>
    public const double Rate = 20;

    /// <summary>The picture, where its corner lies in the world's art pixels, and how large it is. Nothing of it is to be drawn unless Any.</summary>
    public PixelCanvas Under { get; private set; } = new(1, 1);
    public int Left { get; private set; }
    public int Top { get; private set; }
    public int Wide => Under.Width;
    public int High => Under.Height;
    public bool Any { get; private set; }

    /// <summary>How many times it has been painted: for tests.</summary>
    public int Painted { get; private set; }

    // The window's own copy of what its chunks hold, so that a pixel's neighbour is the next in its row whichever chunk it lies in; `seen` is the still water with whoever stands in it laid in.
    float[] shore = [];
    uint[] body = [], seen = [];
    byte[] open = [], aux = [], near = [];

    // How far each pixel's water is of the colder shore, if any is.
    byte[] chill = [];
    bool chills;
    int coast;

    // Of the wave map (SeaChunk.Waves.cs): how much of a wave comes to each pixel, how much later, how near before rock it lies, and how much farther out than its shore says; and by rock, which of its chunk's edges is the nearest (SeaChunk.EdgeAt). And how much of a line of foam is left at each corner of the
    // window's tiles.
    byte[] comers = [], late = [], ahead = [], farther = [];
    ushort[] edgeAt = [];
    float[] stoodAt = [];

    // True while those say of every pixel that nothing stands in the way: where no rock is near they are not written again.
    bool openAll;

    // How each pixel leans to the light, how much of that is the long waves', and how far aside and along its bed is seen.
    float[] leans = [], broads = [];
    sbyte[] aside = [], along = [];

    // The depth each pixel's tone is picked by, as its chunk has it; and along which of four lines each pixel's water slopes (0 across, 1 down to the right, 2 down, 3 down to the left): a crest is what is highest along that.
    byte[] tone = [], axes = [];

    // What a tone gives a pixel's colour, by how much of the bed is seen there (in twelfths) and by how dark the sea is (0 to 3): red, green and blue, in eighths of a level. And how much of the bed is seen at a depth, in twelfths.
    int[] hues = [];
    readonly byte[] seenAt = new byte[256];

    // The tones of its other coasts come after its own, one coast's after another's.
    void MakeTones()
    {
        Rgba[] tones = [.. look.Tones, .. look.Coasts.SelectMany(c => c.Tones)];
        hues = new int[tones.Length * 12 * 4 * 3];
        for (int k = 0; k < tones.Length; k++)
            for (int see = 0; see < 12; see++)
                for (int dark = 0; dark < 4; dark++)
                {
                    // (SeaChunk.LayTile: a tone's own share of a pixel is what the bed's is not, and somewhat more, since the bed is seen through the tone.)
                    double share = (1 - 0.42 * see / 12.0) * (1 - (1 - look.Night) * Math.Pow(dark / 3.0, 0.8));
                    int at = ((k * 12 + see) * 4 + dark) * 3;
                    (hues[at], hues[at + 1], hues[at + 2]) = ((int)Math.Round(tones[k].R * share * look.Lift.R * 8), (int)Math.Round(tones[k].G * share * look.Lift.G * 8), (int)Math.Round(tones[k].B * share * look.Lift.B * 8));
                }
        for (int t = 0; t < 256; t++)
        {
            double depth = Math.Min(1, t / (double)((look.Tones.Length - 1) * SeaChunk.ToneStep));
            seenAt[t] = (byte)Math.Min(11, (int)Math.Floor(Math.Clamp(look.Clear - 0.80 * depth, 0.06, 0.66) * 12));
        }
    }

    // A pixel's colour with another tone in place of the one it was laid with.
    uint Toned(uint p, int was, int now, int see, int dark)
    {
        int a = ((was * 12 + see) * 4 + dark) * 3, b = ((now * 12 + see) * 4 + dark) * 3;
        int red = (int)(p & 255) + ((hues[b] - hues[a] + 4) >> 3), green = (int)((p >> 8) & 255) + ((hues[b + 1] - hues[a + 1] + 4) >> 3), blue = (int)((p >> 16) & 255) + ((hues[b + 2] - hues[a + 2] + 4) >> 3);
        return (uint)Math.Clamp(red, 0, 255) | ((uint)Math.Clamp(green, 0, 255) << 8) | ((uint)Math.Clamp(blue, 0, 255) << 16) | 0xFF000000u;
    }

    // True if a pixel that leans so far to the light is a crest: the highest along the line its water slopes by.
    bool Tops(int i, int w, float lean) => axes[i] switch
    {
        0 => lean > leans[i - 1] && lean >= leans[i + 1],
        1 => lean > leans[i - w - 1] && lean >= leans[i + w + 1],
        2 => lean > leans[i - w] && lean >= leans[i + w],
        _ => lean > leans[i - w + 1] && lean >= leans[i + w - 1],
    };

    // By the corner of a tile, from the one at the window's own corner: which way the open sea lies; whether the sea comes and goes in a tile that touches it; where in its coming and going a wave is there (a part of one that never
    // changes); and, for a frame, how high the two waves run there and how far up the land it is wet. Then the same for one row of pixels, between two rows of corners.
    float[] wayX = [], wayY = [], phase = [], first = [], second = [], wet = [];
    bool[] comes = [];
    float[] rowWayX = [], rowWayY = [], rowPhase = [], rowFirst = [], rowSecond = [], rowWet = [];
    int cornersWide, cornersHigh, cornerX, cornerY;

    // For a frame: how the net of light on the bed sways, by the column and by the row.
    float[] swayAcross = [], swayDown = [];

    int paintedAt = int.MinValue;

    // Where the corner of what the window's arrays hold lies: the picture's own once it is painted from them. A painting takes two frames where what is shown still serves for one more: the waves' leaning in the first, the colours in
    // the second. `half` says the first is done, for which chunks, which moment and with whom standing in it; `idle` how many frames have gone by since the last painting with nothing to do.
    int atX, atY, halfAt, idle;
    bool half, halfSunk;

    // The chunks the window's arrays were copied from, and which making of each (-1 for one that was not there).
    readonly (int Cx, int Cy, int Version)[] gathered = new (int, int, int)[24];
    int gatheredCount;

    bool AsGathered()
    {
        for (int k = 0; k < gatheredCount; k++)
            if ((At(gathered[k].Cx, gathered[k].Cy)?.Version ?? -1) != gathered[k].Version) return false;
        return true;
    }

    /// <summary>
    /// Paints it for a view, the rectangle of the world's art pixels that is seen, as it is at a moment of the clock; `movers` what moves, of which whoever stands in it is seen in it. Whatever of it is in the view and not made yet is
    /// made first, if the world is there for it. Called every frame: it does nothing unless the clock has moved a step on, the view has left what is painted, or a chunk under it was made again.
    /// </summary>
    public void Paint(double clock, double left, double top, double right, double bottom, ReadOnlySpan<Mover> movers)
    {
        int x0 = Num.FloorToInt(left), y0 = Num.FloorToInt(top), x1 = (int)Math.Ceiling(right), y1 = (int)Math.Ceiling(bottom);
        int wide = (int)Math.Ceiling(right - left) + 2 * Pad + 2, high = (int)Math.Ceiling(bottom - top) + 2 * Pad + 2, moment = (int)Math.Floor(clock * Rate + 1e-6);

        // Its chunks under the view: made now, those that are not.
        for (int cy = Num.FloorDiv(y0 - Pad, SeaChunk.Px); cy <= Num.FloorDiv(y1 + Pad, SeaChunk.Px); cy++)
            for (int cx = Num.FloorDiv(x0 - Pad, SeaChunk.Px); cx <= Num.FloorDiv(x1 + Pad, SeaChunk.Px); cx++)
                if (!chunks.TryGetValue(Key(cx, cy), out SeaChunk? chunk) || !chunk.Ready || !chunk.Serves) MakeNow(cx, cy);
        // What the window holds is as its chunks are, or one of them has been made, or made again, since.
        bool same = wide == Wide && high == High && AsGathered();
        if (half)
        {
            // The second half of a painting begun the frame before, if nothing has changed under it and the view is still inside it.
            half = false;
            if (same && Holds(atX, atY, x0, y0, x1, y1))
            {
                Finish(halfAt, halfSunk, movers);
                return;
            }
        }
        bool covers = same && Holds(Left, Top, x0, y0, x1, y1);
        if (covers && moment == paintedAt)
        {
            idle++;
            return;
        }
        if (wide != Wide || high != High) Resize(wide, high);
        (atX, atY) = (x0 - Pad, y0 - Pad);
        Gather();
        if (!Any)
        {
            (Left, Top, paintedAt) = (atX, atY, moment);
            return;
        }
        float t = (float)(moment / Rate);
        bool sunk = false;
        foreach (ref readonly Mover mover in movers)
        {
            if (mover.Sunk <= 0) continue;
            if (!sunk)
            {
                Array.Copy(body, seen, body.Length);
                sunk = true;
            }
            Sink(mover);
        }
        Swell(t);
        Strike();
        Lean(t);
        // What is shown serves one frame more, if it covers the view still and is only a step old: the colours are the next frame's work. (Where frames come no oftener than the sea moves, or a picture is asked for now and then, it is
        // all painted at once.)
        if (covers && moment == paintedAt + 1 && idle > 0) (half, halfAt, halfSunk) = (true, moment, sunk);
        else Finish(moment, sunk, movers);
    }

    // True if a picture of the window's size whose corner lies at a place covers a view, with a few pixels to spare.
    bool Holds(int cornerLeft, int cornerTop, int x0, int y0, int x1, int y1) => x0 - Bend >= cornerLeft + Bend && y0 - Bend >= cornerTop + Bend && x1 + Bend <= cornerLeft + Wide - Bend && y1 + Bend <= cornerTop + High - Bend;

    // The colours of a painting whose waves are worked out, and the picture is that painting from then on.
    void Finish(int moment, bool sunk, ReadOnlySpan<Mover> movers)
    {
        float t = (float)(moment / Rate);
        Colour(t, sunk ? seen : body);
        (Left, Top, paintedAt) = (atX, atY, moment);
        foreach (ref readonly Mover mover in movers)
            if (mover.Sunk > 0) Ripple(mover, t);
        Painted++;
        idle = 0;
    }

    void Resize(int wide, int high)
    {
        Under = new PixelCanvas(wide, high);
        int n = wide * high;
        (chill, chills) = (new byte[n], false);
        (shore, body, seen, open, aux, near) = (new float[n], new uint[n], new uint[n], new byte[n], new byte[n], new byte[n]);
        (comers, late, ahead, farther, edgeAt, openAll) = (new byte[n], new byte[n], new byte[n], new byte[n], new ushort[n], false);
        (leans, broads, aside, along, tone, axes) = (new float[n], new float[n], new sbyte[n], new sbyte[n], new byte[n], new byte[n]);
        (cornersWide, cornersHigh) = (wide / TS + 3, high / TS + 3);
        int corners = cornersWide * cornersHigh;
        (wayX, wayY, phase, first, second, wet, comes) = (new float[corners], new float[corners], new float[corners], new float[corners], new float[corners], new float[corners], new bool[corners]);
        stoodAt = new float[corners];
        (rowWayX, rowWayY, rowPhase, rowFirst, rowSecond, rowWet) = (new float[cornersWide], new float[cornersWide], new float[cornersWide], new float[cornersWide], new float[cornersWide], new float[cornersWide]);
        (swayAcross, swayDown) = (new float[wide], new float[high]);
    }

    // The window's copy of its chunks, row by row; and its corners.
    void Gather()
    {
        const int px = SeaChunk.Px;
        int w = Wide, h = High;
        Any = false;
        gatheredCount = 0;
        bool meets = false, cold = false;
        for (int cy = Num.FloorDiv(atY, px); cy <= Num.FloorDiv(atY + h - 1, px); cy++)
            for (int cx = Num.FloorDiv(atX, px); cx <= Num.FloorDiv(atX + w - 1, px); cx++)
            {
                SeaChunk? of = At(cx, cy);
                meets |= of is { Meets: true };
                if (of is { Chills: true }) (cold, coast) = (true, of.Coast);
            }
        chills = cold;
        if (!meets && !openAll)
        {
            Array.Fill(comers, (byte)255);
            Array.Clear(late);
            Array.Clear(ahead);
            Array.Clear(farther);
            Array.Clear(edgeAt);
        }
        openAll = !meets;
        for (int cy = Num.FloorDiv(atY, px); cy <= Num.FloorDiv(atY + h - 1, px); cy++)
            for (int cx = Num.FloorDiv(atX, px); cx <= Num.FloorDiv(atX + w - 1, px); cx++)
            {
                SeaChunk? chunk = At(cx, cy);
                if (gatheredCount < gathered.Length) gathered[gatheredCount++] = (cx, cy, chunk?.Version ?? -1);
                int ax = Math.Max(atX, cx * px), bx = Math.Min(atX + w, (cx + 1) * px), ay = Math.Max(atY, cy * px), by = Math.Min(atY + h, (cy + 1) * px), n = bx - ax;
                for (int y = ay; y < by; y++)
                {
                    int to = (y - atY) * w + ax - atX, from = (y - cy * px) * px + ax - cx * px;
                    if (chunk == null)
                    {
                        Array.Fill(shore, -1000f, to, n);
                        if (cold) Array.Clear(chill, to, n);
                        Array.Clear(aux, to, n);
                        if (meets) Array.Clear(edgeAt, to, n);
                        continue;
                    }
                    Array.Copy(chunk.Shore, from, shore, to, n);
                    Array.Copy(chunk.Body, from, body, to, n);
                    Array.Copy(chunk.Open, from, open, to, n);
                    Array.Copy(chunk.Aux, from, aux, to, n);
                    Array.Copy(chunk.Near, from, near, to, n);
                    Array.Copy(chunk.Tone, from, tone, to, n);
                    if (cold && chunk.Chills) Array.Copy(chunk.Chill, from, chill, to, n);
                    else if (cold) Array.Clear(chill, to, n);
                    if (chunk.Meets)
                    {
                        Array.Copy(chunk.Comers, from, comers, to, n);
                        Array.Copy(chunk.Late, from, late, to, n);
                        Array.Copy(chunk.Ahead, from, ahead, to, n);
                        Array.Copy(chunk.Farther, from, farther, to, n);
                        Array.Copy(chunk.EdgeAt, from, edgeAt, to, n);
                    }
                    else if (meets)
                    {
                        Array.Fill(comers, (byte)255, to, n);
                        Array.Clear(late, to, n);
                        Array.Clear(ahead, to, n);
                        Array.Clear(farther, to, n);
                        Array.Clear(edgeAt, to, n);
                    }
                }
                Any |= chunk != null;
            }
        if (!Any) return;
        (cornerX, cornerY) = (Num.FloorDiv(atX, TS), Num.FloorDiv(atY, TS));
        for (int j = 0; j < cornersHigh; j++)
            for (int i = 0; i < cornersWide; i++)
            {
                int tx = cornerX + i, ty = cornerY + j, k = j * cornersWide + i;
                (wayX[k], wayY[k]) = Way(tx, ty);
                stoodAt[k] = Come(tx * TS, ty * TS);
                comes[k] = Comes(tx, ty) || Comes(tx - 1, ty) || Comes(tx, ty - 1) || Comes(tx - 1, ty - 1);
                // Where a wave is in its coming and going differs softly along any shore, whichever way it runs.
                phase[k] = PhaseAt(tx * TS, ty * TS);
            }
    }

    /// <summary>By how much the waves at a place are before those elsewhere: a part of one that never changes.</summary>
    public static float PhaseAt(double x, double y) => (float)(0.10 * Math.Sin((0.8 * x + 0.6 * y) / 120) + 0.05 * Math.Sin((0.8 * y - 0.6 * x) / 47 + 2));

    // Which way the open sea lies at a corner of a tile: as any chunk that has that corner says; away from the middle of the world where none has.
    (float X, float Y) Way(int tx, int ty)
    {
        const int size = SeaChunk.Size;
        for (int k = 0; k < 4; k++)
        {
            // The corner is the first of its own chunk, and the last of the one before, across and down.
            int ox = k & 1, oy = k >> 1, lx = tx - Num.FloorDiv(tx - ox, size) * size, ly = ty - Num.FloorDiv(ty - oy, size) * size;
            if ((ox == 1 && lx != size) || (oy == 1 && ly != size)) continue;
            if (At(Num.FloorDiv(tx - ox, size), Num.FloorDiv(ty - oy, size)) is { } chunk) return (chunk.WayX[ly * (size + 1) + lx] / 127f, chunk.WayY[ly * (size + 1) + lx] / 127f);
        }
        double far = Math.Sqrt((double)tx * tx + (double)ty * ty);
        return far < 1 ? (0, 1) : ((float)(tx / far), (float)(ty / far));
    }

    // How much of a line of foam is left at a pixel of the world past what stands in its way, from 0 to 1.
    float Come(int px, int py) => At(Num.FloorDiv(px, SeaChunk.Px), Num.FloorDiv(py, SeaChunk.Px)) is { Meets: true } chunk ? Stood[chunk.Comers[(py & (SeaChunk.Px - 1)) * SeaChunk.Px + (px & (SeaChunk.Px - 1))]] : 1;

    bool Comes(int tx, int ty) => At(Num.FloorDiv(tx, SeaChunk.Size), Num.FloorDiv(ty, SeaChunk.Size)) is { } chunk && chunk.Comes[(ty & (SeaChunk.Size - 1)) * SeaChunk.Size + (tx & (SeaChunk.Size - 1))] != 0;

    // A row of pixels between two rows of corners: each corner's column as it is at that row.
    void Row(int y)
    {
        int wy = atY + y, j = Num.FloorDiv(wy, TS) - cornerY;
        float v = (wy - (cornerY + j) * TS + 0.5f) / TS;
        int a = j * cornersWide, b = a + cornersWide;
        for (int i = 0; i < cornersWide; i++)
        {
            rowWayX[i] = wayX[a + i] + (wayX[b + i] - wayX[a + i]) * v;
            rowWayY[i] = wayY[a + i] + (wayY[b + i] - wayY[a + i]) * v;
            rowPhase[i] = phase[a + i] + (phase[b + i] - phase[a + i]) * v;
            rowFirst[i] = first[a + i] + (first[b + i] - first[a + i]) * v;
            rowSecond[i] = second[a + i] + (second[b + i] - second[a + i]) * v;
            rowWet[i] = wet[a + i] + (wet[b + i] - wet[a + i]) * v;
        }
    }

    // How every pixel of its water leans to the light, about 1 on the whole where the sea is open (tools/mockups/coast.py's `water`): two sheets of the chop, each on its own way; the waves that come in toward the shore from wherever the
    // open sea lies; and, past the shallows, the long swell, which is kept by itself too, for its own long shade.
    void Lean(float t)
    {
        int w = Wide, h = High;
        const int mask = DeepWater.Sheet - 1;
        Vector2[] chop = DeepWater.Chop;
        int ox1 = (int)MathF.Floor(t * 5.1f), oy1 = (int)MathF.Floor(t * 2.3f), ox2 = (int)MathF.Floor(-t * 3.7f), oy2 = (int)MathF.Floor(t * 3.1f);
        (rollA, rollAcrossA, rollB, rollAcrossB, swellA, swellAcrossA) = ((int)(t * 9), (int)(t * 1.5f), (int)(t * 6.3f) + 97, 131 - (int)(t * 2), (int)(t * 13), (int)(t * 2.5f));
        float swell = look.Swell;
        for (int y = Bend; y < h - Bend; y++)
        {
            Row(y);
            int wy = atY + y;
            // A tile's breadth at a time: across it the way to the open sea turns evenly, and mostly keeps between the same two of the eight ways.
            for (int x = Bend; x < w - Bend;)
            {
                int wx0 = atX + x, c = Num.FloorDiv(wx0, TS) - cornerX, to = Math.Min(w - Bend, (cornerX + c + 1) * TS - atX);
                (int straight, int slant, float share0) = Ways(rowWayX[c], rowWayY[c]);
                (int straight1, int slant1, float share1) = Ways(rowWayX[c + 1], rowWayY[c + 1]);
                bool even = straight == straight1 && slant == slant1;
                for (; x < to; x++)
                {
                    int i = y * w + x;
                    float s = shore[i];
                    if (s <= 0)
                    {
                        (leans[i], broads[i]) = (-9, 0);
                        continue;
                    }
                    int wx = atX + x;
                    float u = (wx - (cornerX + c) * TS + 0.5f) * (1f / TS), share;
                    if (even) share = share0 + (share1 - share0) * u;
                    else (straight, slant, share) = Ways(rowWayX[c] + (rowWayX[c + 1] - rowWayX[c]) * u, rowWayY[c] + (rowWayY[c + 1] - rowWayY[c]) * u);
                    bool one_ = share < 0.03f, other_ = share > 0.97f;
                    // (In the lee of rock the waves come later, as if from so much farther out.)
                    int rx = wx, ry = wy, come = comers[i];
                    if (late[i] != 0)
                    {
                        float back = late[i] * 0.25f;
                        rx -= Whole(back * (rowWayX[c] + (rowWayX[c + 1] - rowWayX[c]) * u) + 0.5f);
                        ry -= Whole(back * (rowWayY[c] + (rowWayY[c + 1] - rowWayY[c]) * u) + 0.5f);
                    }
                    float roller = one_ ? Roll(straight, rx, ry) : other_ ? Roll(slant, rx, ry) : Roll(straight, rx, ry) * (1 - share) + Roll(slant, rx, ry) * share;
                    Vector2 one = chop[((wy + oy1) & mask) * DeepWater.Sheet + ((wx + ox1) & mask)], other = chop[((wy + oy2) & mask) * DeepWater.Sheet + ((ox2 - wx) & mask)];
                    float sx = one.X - other.X, sy = one.Y + other.Y;
                    // How open the sea is here: on the shelf, and in the deep.
                    int o = open[i];
                    float shelf = Math.Min(o, 100) * 0.01f, deep = Math.Max(o - 100, 0) * 0.01f, strong = swell * (0.5f * shelf + 0.9f * deep), longs = 0;
                    if (strong > 0) longs = one_ ? Long(straight, rx, ry) : other_ ? Long(slant, rx, ry) : Long(straight, rx, ry) * (1 - share) + Long(slant, rx, ry) * share;
                    // By rock the water is stiller; near its shore every wave has lain down.
                    float lee = near[i] == 255 ? 1 : Math.Clamp(near[i] * (1 / (26 * 8f)), 0.45f, 1), still = (s >= 50 ? 1 : MathF.Max(0.25f, (s + 10) * (1 / 60f))) * lee;
                    if (come != 255)
                    {
                        // Behind rock less of every wave comes: of the long ones least.
                        float left = come * (1 / 255f);
                        still *= 0.45f + 0.55f * left;
                        longs *= left;
                        roller *= 0.35f + 0.65f * left;
                    }
                    broads[i] = longs;
                    float runs = 0.70f * roller * RollsBy * (1 - 0.35f * deep) + strong * longs;
                    float lean = (0.45f * (sx * -0.10f + sy * -0.99f) * (1 / 1.41f) * (1 - 0.35f * deep) + runs) * still;
                    leans[i] = lean;
                    if (lean > Glints)
                    {
                        // Where it may glint: along which line its water slopes, by the chop's own leaning and by the way the waves come in.
                        float gx = 0.45f * (1 / 1.41f) * sx + runs * (rowWayX[c] + (rowWayX[c + 1] - rowWayX[c]) * u), gy = 0.45f * (1 / 1.41f) * sy + runs * (rowWayY[c] + (rowWayY[c + 1] - rowWayY[c]) * u);
                        float bx = MathF.Abs(gx), by = MathF.Abs(gy);
                        axes[i] = (byte)(bx > 2.414f * by ? 0 : by > 2.414f * bx ? 2 : (gx > 0) == (gy > 0) ? 1 : 3);
                    }
                    aside[i] = (sbyte)((int)(Math.Clamp(sx * 0.55f, -Bend, Bend) + 16.5f) - 16);
                    along[i] = (sbyte)((int)(Math.Clamp(sy * 0.45f, -Bend, Bend) + 16.5f) - 16);
                }
            }
        }
    }

    int rollA, rollAcrossA, rollB, rollAcrossB, swellA, swellAcrossA;

    // For the way the open sea lies from a place: the two of eight ways nearest to that, the one straight and the one aslant, and the share of the one aslant; so that the long waves turn with the shore and no line shows where they do.
    static (int Straight, int Slant, float Share) Ways(float ax, float ay)
    {
        float bx = MathF.Abs(ax), by = MathF.Abs(ay), r;
        int straight, slant;
        if (bx >= by) (straight, slant, r) = (ax > 0 ? 0 : 4, ax > 0 ? (ay > 0 ? 1 : 7) : (ay > 0 ? 3 : 5), bx < 1e-6f ? 0 : by / bx);
        else (straight, slant, r) = (ay > 0 ? 2 : 6, ay > 0 ? (ax > 0 ? 1 : 3) : (ax > 0 ? 7 : 5), bx / by);
        return (straight, slant, r * (1.273f - 0.273f * r));
    }

    // The long waves that come in from one of eight ways (0 east, 2 south, 4 west, 6 north, and between): two sheets of them, each at its own pace (OpenWater's own, laid the way the sea lies).
    float Roll(int way, int wx, int wy)
    {
        const float slant = 0.70710678f;
        int v, u;
        switch (way)
        {
            case 0: (v, u) = (wx, wy); break;
            case 2: (v, u) = (wy, wx); break;
            case 4: (v, u) = (-wx, wy); break;
            case 6: (v, u) = (-wy, wx); break;
            case 1: (v, u) = (Whole((wx + wy) * slant), Whole((wx - wy) * slant)); break;
            case 3: (v, u) = (Whole((wy - wx) * slant), Whole((wx + wy) * slant)); break;
            case 5: (v, u) = (Whole(-(wx + wy) * slant), Whole((wx - wy) * slant)); break;
            default: (v, u) = (Whole((wx - wy) * slant), Whole((wx + wy) * slant)); break;
        }
        float[] rollers = OpenWater.Rollers;
        return rollers[(((v + rollA) & 255) << 8) | ((u + rollAcrossA) & 255)] + 0.7f * rollers[(((v + rollB) & 255) << 8) | ((u + rollAcrossB) & 255)];
    }

    // The long swell of the open sea from one of the eight ways: one sheet of it, its crests twice as long as the sheet has them, at the pace of a long wave.
    float Long(int way, int wx, int wy)
    {
        const float slant = 0.70710678f;
        int v, u;
        switch (way)
        {
            case 0: (v, u) = (wx, wy); break;
            case 2: (v, u) = (wy, wx); break;
            case 4: (v, u) = (-wx, wy); break;
            case 6: (v, u) = (-wy, wx); break;
            case 1: (v, u) = (Whole((wx + wy) * slant), Whole((wx - wy) * slant)); break;
            case 3: (v, u) = (Whole((wy - wx) * slant), Whole((wx + wy) * slant)); break;
            case 5: (v, u) = (Whole(-(wx + wy) * slant), Whole((wx - wy) * slant)); break;
            default: (v, u) = (Whole((wx - wy) * slant), Whole((wx + wy) * slant)); break;
        }
        int row = ((v + swellA) & 255) << 8, half = (u >> 1) + swellAcrossA;
        return (u & 1) == 0 ? Longs[row | (half & 255)] : 0.5f * (Longs[row | (half & 255)] + Longs[row | ((half + 1) & 255)]);
    }

    // How the long swell leans, a sheet that fits itself on every side: soft chance whose cells are broad and low, as a swell's crests are, the difference down it brought to 1 on the whole. And what brings the waves that come in to the
    // shore (OpenWater.Rollers, two sheets laid together) to 1 on the whole.
    static readonly float[] Longs = MakeLongs();
    static readonly float RollsBy = MakeRollsBy();

    static float[] MakeLongs()
    {
        var high = new double[256 * 256];
        for (int k = 0; k < high.Length; k++) high[k] = 0.62 * Broad(k % 256, k / 256, 3, 5, 0x5E81) + 0.38 * Broad(k % 256, k / 256, 5, 9, 0x5E82);
        var sheet = new float[256 * 256];
        double sum = 0;
        for (int k = 0; k < sheet.Length; k++)
        {
            double lean = high[(k + 512) & 65535] - high[(k - 512) & 65535];
            sheet[k] = (float)lean;
            sum += lean * lean;
        }
        float by = (float)(1 / Math.Sqrt(sum / sheet.Length));
        for (int k = 0; k < sheet.Length; k++) sheet[k] *= by;
        return sheet;

        static double Broad(int x, int y, int acrossCells, int downCells, int salt)
        {
            double u = x * acrossCells / 256.0, v = y * downCells / 256.0;
            int i = (int)u, j = (int)v;
            (u, v) = (u - i, v - j);
            (u, v) = (u * u * (3 - 2 * u), v * v * (3 - 2 * v));
            double At(int a, int b) => Hash.Hash2(a % acrossCells, b % downCells, salt);
            return (At(i, j) + (At(i + 1, j) - At(i, j)) * u) * (1 - v) + (At(i, j + 1) + (At(i + 1, j + 1) - At(i, j + 1)) * u) * v;
        }
    }

    static float MakeRollsBy()
    {
        double sum = 0;
        foreach (float r in OpenWater.Rollers) sum += r * r;
        return (float)(1 / Math.Sqrt(sum / OpenWater.Rollers.Length * (1 + 0.7 * 0.7)));
    }

    // The whole number at or below a number that is not far from 0.
    static int Whole(float x) => (int)(x + 65536f) - 65536;

    static readonly Vector4 NetLight = new(15, 21, 12.5f, 0);

    // The colour of every pixel: its bed where the waves bend it to, the net of light on it, the waves' light and shade, the glints, and the foam.
    void Colour(float t, uint[] under)
    {
        int w = Wide, h = High;
        Span<uint> low = Under.Edit();
        Vector4 glint = Wide4(look.Glint), bright = Wide4(look.Bright), foam = Wide4(look.Foam);
        (foamFilm, foamPale, foamWhite, foamBack) = (Wide4(look.FoamFilm), Wide4(look.FoamPale), foam, Wide4(look.Back));
        Vector4 warmFilm = foamFilm, warmPale = foamPale, warmBack = foamBack, coldFilm = foamFilm, coldPale = foamPale, coldBack = foamBack;
        if (chills) (coldFilm, coldPale, coldBack) = (Wide4(look.Coasts[coast].Film), Wide4(look.Coasts[coast].Pale), Wide4(look.Coasts[coast].Back));
        bool isCold = false;
        byte[] noises = OpenWater.Noises, laces = OpenWater.Laces, broader = OpenWater.Broader;
        for (int x = 0; x < w; x++) swayAcross[x] = 2.4f * MathF.Sin(t * 0.9f + (atX + x) / 19f);
        for (int y = 0; y < h; y++) swayDown[y] = 3.0f * MathF.Sin(t * 0.7f + (atY + y) / 23f);
        float surfTo = look.Roll + look.Wake + 14, capFrom = look.Caps > 0 ? 1.75f - 0.25f * look.Caps : 99;
        int capAcross = (int)(t * 11), lastTone = look.Tones.Length - 1, others = (coast + 1) * (lastTone + 1);
        float toneSmall = -look.ToneBy.Small * lastTone * SeaChunk.ToneStep, toneLong = -look.ToneBy.Long * lastTone * SeaChunk.ToneStep;
        for (int y = Bend; y < h - Bend; y++)
        {
            Row(y);
            int wy = atY + y, blowRow = BlowRow(wy);
            for (int x = Bend; x < w - Bend; x++)
            {
                int i = y * w + x, a = aux[i];
                float s = shore[i];
                if ((a & SeaChunk.Covered) != 0 || s <= -SeaChunk.Highest || (s <= 0 && (a & SeaChunk.Runs) == 0))
                {
                    low[i] = 0;
                    continue;
                }
                int wx = atX + x;
                if (chills && chill[i] > 127 != isCold)
                {
                    isCold = !isCold;
                    (foamFilm, foamPale, foamBack) = isCold ? (coldFilm, coldPale, coldBack) : (warmFilm, warmPale, warmBack);
                }
                if (s <= 0)
                {
                    low[i] = Land(under[i], wx, wy, s, t, SurfAt(wx), late[i] * 0.25f, Stood[comers[i]]);
                    continue;
                }
                float lean = leans[i], broad = broads[i];
                // At its very shore what is under it is hardly moved.
                int by = Math.Min(3, (int)(s / 3)), from = i + along[i] * by / 3 * w + aside[i] * by / 3, net = a >> SeaChunk.NetShift, dark = a & SeaChunk.Dark, o = open[i];
                if (shore[from] <= 0) from = i;
                uint p = under[from];
                // The tone of the water there: its own, or the next where a wave's side turns to the light or away from it, which is what gives the sea its shape (the small waves' in the shallows and on the shelf, the long
                // swell's in the deep).
                float deep = o > 100 ? (o - 100) * 0.01f : 0, picked = tone[from] + toneSmall * lean * (1 - deep) + toneLong * broad * deep + SeaChunk.ToneStep / 2;
                int was = (tone[from] + SeaChunk.ToneStep / 2) / SeaChunk.ToneStep, now = picked <= 0 ? 0 : Math.Min((int)picked / SeaChunk.ToneStep, lastTone);
                if (now != was) p = isCold ? Toned(p, was + others, now + others, seenAt[tone[from]], dark) : Toned(p, was, now, seenAt[tone[from]], dark);
                // What changes the still water's colour here, if anything does: the net of light on the bed of the shallows, that sways; a wave's light or shade; a glint, a line a pixel across along the crest of what leans to the
                // light (in the dark where the world ends there are fewer, and at last none); foam.
                bool lit = net > 0 && laces[(((int)(wy * 1.15f + swayAcross[x]) + 2 * along[i]) & 255) << 8 | (((int)(wx * 0.9f + swayDown[y]) + 2 * aside[i]) & 255)] < 7;
                bool crest = lean > Glints && s > 2 && Tops(i, w, lean) && (dark == 0 || (dark < 3 && noises[((wy & 255) << 8) | (wx & 255)] > (dark == 1 ? 17 : 186)));
                bool shore_ = s < ShoreFoam, breaks = near[i] < 96;
                int rolls = !shore_ && (s < surfTo || ahead[i] != 0) && comers[i] != 0 ? Rolling(wx, wy, s + farther[i] * 0.5f, t, Coming(wx), 0, late[i] * 0.25f, Stood[comers[i]], Met[ahead[i]]) : 0;
                if ((rolls & 15) == 0) rolls = 0;
                bool struck = edgeAt[i] != 0;
                // Out on the open sea a white cap now and then, where the long swell stands steepest: a short white line along the edge of the steep water that faces the open sea, and a lace of foam behind it for a few pixels.
                int cap = 0;
                if (o > 60 && dark == 0 && broad > capFrom && broader[(((wy * 2) & 255) << 8) | ((wx + capAcross) & 255)] > 127)
                {
                    int corner = Num.FloorDiv(wx, TS) - cornerX;
                    float u = (wx - (cornerX + corner) * TS + 0.5f) * (1f / TS), outX = rowWayX[corner] + (rowWayX[corner + 1] - rowWayX[corner]) * u, outY = rowWayY[corner] + (rowWayY[corner + 1] - rowWayY[corner]) * u;
                    int dx = outX > 0.38f ? 1 : outX < -0.38f ? -1 : 0, dy = outY > 0.38f ? 1 : outY < -0.38f ? -1 : 0;
                    if (dx == 0 && dy == 0) dy = 1;
                    if (!(broads[i + dy * w + dx] > capFrom)) cap = 1;
                    else if (x + 5 * dx >= 0 && x + 5 * dx < w && y + 5 * dy >= 0 && y + 5 * dy < h && !(broads[i + 5 * (dy * w + dx)] > capFrom) && Lace(wx, wy, 0, 0) < 1.9f) cap = 2;
                }
                if (!lit && !crest && !shore_ && !breaks && !struck && rolls == 0 && cap == 0 && lean is >= -1.1f and <= 0.75f && (o == 0 || broad is >= -0.75f and <= 0.80f))
                {
                    low[i] = p;
                    continue;
                }
                var c = new Vector4(p & 255, (p >> 8) & 255, (p >> 16) & 255, 0);
                if (lit) c = c * (1 + 0.004f * net) + NetLight * (net * (1 / 15f));
                // The waves' own light and shade, in steps: the small waves' less out in the deep, where the long swell is seen in its own long shade.
                float shelf = Math.Min(o, 100) * 0.01f, swells = 0.35f * shelf + 0.65f * deep;
                if (lean < -1.1f) c *= 1 - 0.10f * (1 - 0.7f * deep);
                else if (lean > 0.75f) c *= 1 + 0.06f * (1 - 0.7f * deep);
                if (broad < -0.75f) c *= 1 - 0.13f * swells;
                else if (broad > 0.80f) c *= 1 + 0.08f * swells;
                if (crest) c = lean > 1.55f * Glints ? bright : Vector4.Lerp(c, glint, 0.70f);
                if (cap == 1) c = foam;
                else if (cap == 2) c = Vector4.Lerp(c, foamPale, 0.65f);
                if (shore_)
                {
                    float full = 1;
                    Foamed(ref c, ref full, wx, wy, s, t, SurfAt(wx), late[i] * 0.25f, Stood[comers[i]], Met[ahead[i]]);
                }
                else Rolled(ref c, rolls);
                if (struck) Struck(ref c, wx, wy, near[i] * (1 / 8f), BlowAt(blowRow, wx, edgeAt[i]), t);
                else if (breaks) Breaks(ref c, wx, wy, s, near[i] * (1 / 8f), t);
                c = Vector4.Clamp(c, Vector4.Zero, new Vector4(255));
                low[i] = (uint)c.X | ((uint)c.Y << 8) | ((uint)c.Z << 16) | 0xFF000000u;
            }
        }
    }

    // How far a pixel must lean to the light to glint (1 is how far the open sea leans on the whole).
    const float Glints = 1.15f;

    // How far out from the shore a wave's lip and the lace it leaves are ever seen, in pixels: nearer than that a pixel's waves are worked out in full.
    const float ShoreFoam = 30;

    static Vector4 Wide4(Rgba c) => new(c.R, c.G, c.B, 0);
}
