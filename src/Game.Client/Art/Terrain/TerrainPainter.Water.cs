// Still water, painted by how far a pixel lies from its bank (decision 0071; the hub is TerrainPainter.cs, the look
// WaterLook.cs). Water ranks lowest of the grounds, so every bank bulges over it with its own darker rim (OpenTile),
// and the shoreline is the same curve every other meeting of grounds is. Out from that curve:
//   the bank's cut edge   along a north bank, the bank's rim and shade for two pixels: the bank stands above the water
//                         (or, for a water with a Cut, four pixels of earth and stones: the meadow's pool, decision 0081)
//   the wet line          a pixel wide, darker than the body (or for a water on top of its bank, a pale rim, and no
//                         cut edge: the skywell's spring, decision 0106)
//   the shallows          paler, for two or three pixels, as wide as a slow drift says
//   the body              the look's tones, patches and grain, where its glints lie (its decals, on the body alone)
//   the deep              further out than DeepFrom pixels, its patches and grain a tone darker, its edge moved by a drift
// How far is measured from the pixel's middle to the nearest tile within two that is not water, through the bank's
// bulge, so no tile's square shows in it. It reads two tiles out and no further (Reads).

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    /// <summary>
    /// From the middle of the pixel (lx, ly) of a tile to the tile at (ox, oy) from it, each from −2 to 2: in eighths of a
    /// pixel. To the tile itself it is 0.
    /// </summary>
    static int FarDistance(int lx, int ly, int ox, int oy)
    {
        int dx = ox < 0 ? 2 * lx + 1 + (-ox - 1) * 2 * TS : ox > 0 ? 2 * TS - 1 - 2 * lx + (ox - 1) * 2 * TS : 0;
        int dy = oy < 0 ? 2 * ly + 1 + (-oy - 1) * 2 * TS : oy > 0 ? 2 * TS - 1 - 2 * ly + (oy - 1) * 2 * TS : 0;
        return FarRoot[dx * dx + dy * dy]; // the shape's table, which reaches two tiles (TerrainPainter.Shape.cs)
    }

    // True for a tile that is water: open ground whose look is water's.
    static bool IsWater(in Around a, int tx, int ty)
    {
        if (a.Wall(tx, ty) != Tiles.None) return a.OverWater(tx, ty);
        ushort ground = a.Ground(tx, ty);
        return ground != Tiles.None && TerrainLooks.Ground(ground).Water != null;
    }

    // How far the pixel (lx, ly) of a water tile lies from the nearest tile within two that is not water, in eighths.
    static int Shore(in Around a, int tx, int ty, int lx, int ly)
    {
        int nearest = int.MaxValue;
        for (int oy = -2; oy <= 2; oy++)
            for (int ox = -2; ox <= 2; ox++)
            {
                if ((ox == 0 && oy == 0) || IsWater(a, tx + ox, ty + oy)) continue;
                nearest = Math.Min(nearest, FarDistance(lx, ly, ox, oy));
            }
        return nearest;
    }

    // The weights of the five tiles across (or down) round a pixel, by where the pixel lies in its own tile, from four
    // pixels above it (for the cut under a north bank) to its foot: a smooth bump RoundReach tiles each side, in 256ths,
    // each row summing to 256. In whole numbers, written out once. Five tiles, not three (art round 24): three left the
    // steps of the pool's rows as notches in its shore; five round it into the owner's oval. A pixel's weights reach no
    // tile more than two from its own, as every terrain pixel (Reads).
    static readonly int[,] RoundWeights = MakeRoundWeights(RoundReach);

    /// <summary>How far the bump that rounds a shore reaches either side of a pixel, in tiles.</summary>
    const double RoundReach = 2.3;

    /// <summary>
    /// The reaches a water's look may round its shore by (WaterLook.RoundReach), each with its weights made once: the meadow's
    /// old oval (2.3), and a shore that keeps its tiles but rounds their corners as a block's are (0.9, decision 0108).
    /// </summary>
    static readonly (double Reach, int[,] Weights)[] RoundReaches = [(RoundReach, RoundWeights), (0.9, MakeRoundWeights(0.9))];

    /// <summary>
    /// How far in, in eighths of a pixel, a round shore's weighing still tells one pixel from the next: past it the water
    /// is as far out as its nearest tile of bank. 44 for the oval; a tighter weighing is measured all the way in (Tight).
    /// </summary>
    static int Sure(double reach) => reach == RoundReach ? 44 : 104;

    // For a tight weighing: how far in from a straight bank a pixel lies, in eighths, by the 256th of the whole its weighed
    // water comes to. The bump's running sum turned round, so a pixel is a pixel from the shore to its reach.
    static readonly int[] Tight = MakeTight(0.9);

    static int[] MakeTight(double reach)
    {
        // The bump's weight on the water's side of a straight bank, d eighths in from it: its running sum, in eighths.
        int most = (int)(reach * TS * 8);
        var upTo = new double[2 * most + 1];
        double sum = 0;
        for (int d = -most; d <= most; d++) upTo[d + most] = sum += Bump(d / (8.0 * TS) / reach * 1.5);
        var table = new int[257];
        int at = 0;
        for (int part = 0; part <= 256; part++)
        {
            while (at < 2 * most && upTo[at] / sum < part / 256.0) at++;
            table[part] = at - most;
        }
        table[128] = 0;
        return table;
    }

    // The bump a shore is weighed by: a quadratic spline, nothing past 1.5.
    static double Bump(double t)
    {
        t = Math.Abs(t);
        return t <= 0.5 ? 0.75 - t * t : t <= 1.5 ? 0.5 * (1.5 - t) * (1.5 - t) : 0;
    }

    static int[,] WeightsFor(double reach)
    {
        foreach ((double r, int[,] w) in RoundReaches)
            if (r == reach) return w;
        throw new ArgumentException($"A shore is rounded by one of the reaches TerrainPainter knows, not {reach}.");
    }

    /// <summary>How many pixels above its tile a pixel's shore may be asked (the cut of earth under a north bank).</summary>
    const int RoundAbove = 4, RoundBelow = 4;

    static int[,] MakeRoundWeights(double reach)
    {
        var weights = new int[RoundAbove + TS + RoundBelow, 5];
        var w = new double[5];
        for (int l = -RoundAbove; l < TS + RoundBelow; l++)
        {
            double sum = 0;
            for (int o = -2; o <= 2; o++)
            {
                // The oval: the bump at the tile's middle. A tight weighing: the bump over every pixel of the tile, as the
                // mock-up weighs (tools/mockups/look_water_alive.py, natural), or its corners would stay nearly square.
                w[o + 2] = 0;
                if (reach == RoundReach) w[o + 2] = Bump(((l + 0.5 - TS / 2.0) / TS - o) / reach * 1.5);
                else
                    for (int p = 0; p < TS; p++) w[o + 2] += Bump((double)(o * TS + p - l) / TS / reach * 1.5);
                sum += w[o + 2];
            }
            int given = 0;
            for (int o = 0; o < 5; o++) given += weights[l + RoundAbove, o] = (int)Math.Round(w[o] / sum * 256);
            weights[l + RoundAbove, 2] += 256 - given;
        }
        return weights;
    }

    /// <summary>
    /// For a water whose shore is drawn round: how far inside the water the pixel (lx, ly) of the tile (tx, ty) lies, in
    /// eighths of a pixel, measured by the water's tiles weighed round it; under 0 for a pixel on the bank. The tile may
    /// be water or beside it; ly may be up to RoundAbove pixels above the tile and RoundBelow under it, weighed by the tiles round it.
    /// </summary>
    static int RoundShore(in Around a, int tx, int ty, int lx, int ly, double reach)
    {
        int[,] weights = WeightsFor(reach);
        int sum = 0;
        for (int oy = -2; oy <= 2; oy++)
        {
            int row = 0;
            for (int ox = -2; ox <= 2; ox++)
                if (IsWater(a, tx + ox, ty + oy)) row += weights[lx + RoundAbove, ox + 2];
            sum += row * weights[ly + RoundAbove, oy + 2];
        }
        // Half of 65536 is the shore; across a straight bank the sum rises by some 2,170 a pixel, nearly alike all the way
        // in, so this is about eight eighths of a pixel for each pixel in.
        if (reach == RoundReach) return (sum - 32768) / 270;
        // A tight weighing is read from its table, between two of its parts.
        int part = Math.Clamp(sum >> 8, 0, 255);
        return Tight[part] + (Tight[part + 1] - Tight[part]) * (sum - (part << 8)) / 256;
    }

    /// <summary>
    /// How far out a pixel of a round water lies, in eighths, given how far its shore's weighing says (`round`, the bank's
    /// wobble taken off) and the distance to the nearest tile of bank (`far`): the weighing at the shore, the tiles past
    /// Sure, and for a tight weighing the one easing into the other, so no tile's corner shows in the deep.
    /// </summary>
    static int Outward(int round, int far, int bulge, double reach)
    {
        int sure = Sure(reach), weighed = round + bulge;
        if (reach == RoundReach) return weighed < sure ? round : far == int.MaxValue ? far : Math.Max(round, far - bulge);
        int from = sure / 2;
        if (weighed <= from) return round;
        int tiles = Math.Max(round, (far == int.MaxValue ? 2 * TS * 8 : far) - bulge);
        return round + (tiles - round) * Math.Min(weighed - from, sure - from) / (sure - from);
    }

    /// <summary>
    /// A pixel of water `out` eighths of a pixel out from the curve of its bank (int.MaxValue for none within two tiles),
    /// `below` eighths under the curving edge of a bank of ground north of it (int.MaxValue for none). `body` is set for
    /// the body and the deep, where glints may lie.
    /// </summary>
    static uint WaterColour(GroundLook look, WaterLook water, ushort material, int @out, GroundLook? northBank, int below, int wx, int wy, out bool body, in FloorThing thing = default)
    {
        body = false;
        // Clear water (decision 0108): its floor seen through it, no bank's cut, nothing for decals.
        if (water.Clear is { } clear) return ClearColour(clear, water.Rim ?? water.Shallow, @out, wx, wy, thing);
        // What shines (milestone 30, magma), as it lies still: its living picture's own tones, by how far out (Rendering/Water/OpenWater.cs, LayBottom); two tiles out it is as deep as it gets.
        if (water.Warms != null && water.Living is { Tints: { } tints, Edge: { } edge } living)
        {
            if (@out < 14) return Pack(edge);
            double deepest = Math.Min(living.Deepest, 27), at = @out == int.MaxValue ? deepest : @out / 8.0 - 1 + 5 * (Noise.VNoise(wx / 22.0, wy / 22.0, 0x3E77) - 0.5);
            return Pack(tints[Math.Clamp((int)Math.Round(at / deepest * (tints.Length - 1)), 0, tints.Length - 1)]);
        }
        if (northBank != null && water.Cut is { } cut && below < 32)
        {
            // A cut of earth: the bank's own edge for a pixel, two pixels of earth in cells of two by two, one in five a
            // stone lit on its top, then the cut's dark foot at the water.
            if (below < 8) return Pack(northBank.Edge);
            if (water.Stones is not { } stones)
            {
                // A soft bank of earth (art round 25): its lit top, its face, then its dark foot at the water, the lines
                // between wandering by a slow drift, with no cells nor stones in it to read as a dashed line.
                int wander = (Wobble.Slow(wx, wy) >> 6) * 2;
                return Pack(below < 14 + wander ? cut[2] : below < 26 + wander ? cut[1] : cut[0]);
            }
            if (below >= 24) return Pack(cut[0]);
            int cx = wx >> 1, cy = wy >> 1;
            if (Hash.Below(cx, cy, 0xBA2, 5) == 0) return Pack(stones[(wy & 1) == 0 ? 1 : 0]);
            return Pack(cut[1 + (int)(Hash.Bits(cx, cy, 0xBA3) & 1)]);
        }
        if (water.Rim is { } rim)
        {
            // On top of its bank (decision 0106): no cut under the north bank, a pale rim all round.
            if (@out < 8) return Pack(rim);
        }
        else
        {
            if (northBank != null && below < 18) return Pack(below < 9 ? northBank.Edge : northBank.Shadow);
            if (@out < 8) return Pack(water.Line);
        }
        // A thin, broken light on the water a pixel in from its line: a short stroke on one stretch in seven.
        if (@out < 16 && water.LineGlint is { } glint && Hash.Below(wx >> 2, wy >> 2, 0xBA5, 7) == 0) return Pack(glint);
        int shallows = 16 + (Wobble.Slow(wx, wy) >> 5) * 2;   // two to three and a half pixels
        if (@out < 8 + shallows) return Pack(water.Shallow);
        body = true;
        int deep = water.DeepFrom * 8 + ((Wobble.Drift(wx, wy) - 128) >> 2);
        return @out >= deep ? DeepColour(look, water, material, wx, wy) : GroundColour(look, material, wx, wy);
    }

    // The deep: the body's patches and grain a tone down, the deep's own tone below its darkest.
    static uint DeepColour(GroundLook look, WaterLook water, ushort kind, int wx, int wy)
    {
        int drift = Noise.Lattice(wx, wy, look.PatchShift, 0x6A0 + kind) * 2 + Noise.Lattice(wx, wy, look.PatchShift - 2, 0x6B0 + kind);
        int body = drift < look.Patches * 3 ? 0 : 1;
        int grain = Hash.Below(wx, wy, 0x5BEC, 1000);
        int tone = grain < look.Grain ? body + 1 : grain < look.Grain * 2 ? body - 1 : body;
        return Pack(tone < 0 ? water.Deep : look.Tones[tone]);
    }
}
