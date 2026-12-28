// Rock that is one mass and has broken: stone, and dirt (decision 0190; MassLook.cs says what each is like). The walls' hub is TerrainPainter.Walls.cs. The lab it was drawn in is tools/mockups/relief (relief.c, mass_front), and this follows it number for number.
//
// A front is carved before it is coloured. For every pixel of it, and some to each side, it is worked out how far out the rock stands there and which way it faces (Carving); from that, how shut in each place is and how much of the light gets to it; and only then the pixel is painted: the colour of the stuff
// alone, and beside it, in the wall's relief, all that light has to know (Relief.cs, TerrainPainter.Carving.cs). So the same picture is lit from whichever side the torch is on.
//
//   blocks      lie side by side, a groove between two of them. Each has a side that turns west, a face, a side that turns east; a height of its own and a depth of its own in the ground, its lower corners off. Some are broken across, and what is below stands out
//   at its foot a stone here and there sits half sunk in the ground before it, over the edge of the wall's own tile by up to FootOver pixels
//   in dirt     stones stick in it, and its brim is crumbled
//   its top     is a worn edge, three pixels and some, that turns down toward the side it shows, and then the dark at once: a rock is told from the floor by that (measured on the owner's reference)
//
// How deep a front's foot lies is asked by the ground before it as well, which is darker toward it (TerrainPainter.Foot.cs).

using Engine;
using Engine.Graphics;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    // Where a row of fronts of one rock ends, as far as a tile of it can tell: in pixels of the world, or far off; and whether there is open ground there.
    readonly record struct RockRun(float West, float East, bool FreeWest, bool FreeEast)
    {
        public float Wide => East - West;
    }

    // Whether a wall's front is of one rock with another: carved from the same look (WallLook.Carved).
    static bool FrontOf(in Around a, int tx, int ty, object carved) => a.IsFaced(tx, ty) && ReferenceEquals(TerrainLooks.Wall(a.Wall(tx, ty)).Carved, carved);

    static RockRun RunOf(in Around a, int tx, int ty, object m)
    {
        const int far = 1 << 14;
        int west = 1, east = 1;
        while (west <= 2 && FrontOf(a, tx - west, ty, m)) west++;
        while (east <= 2 && FrontOf(a, tx + east, ty, m)) east++;
        // Where another wall goes on beside it, it runs on some way under that.
        bool wallWest = west <= 2 && a.IsWall(tx - west, ty), wallEast = east <= 2 && a.IsWall(tx + east, ty);
        return new RockRun(west > 2 ? tx * TS - far : (tx - west + 1) * TS - (wallWest ? 6 : 0), east > 2 ? tx * TS + far : (tx + east) * TS + (wallEast ? 6 : 0), west <= 2 && !wallWest, east <= 2 && !wallEast);
    }

    // Where the groove west of a block runs, at a height.
    static float GrooveAt(MassLook m, int i, int row, float v)
    {
        float q = v / 4.5f;
        int k = (int)MathF.Floor(q);
        float a = Of(i, row * 40 + k, 851, -m.Crooked, m.Crooked), b = Of(i, row * 40 + k + 1, 851, -m.Crooked, m.Crooked);
        return BeginsAt(m, i, row) + Of(i, row, 853, -0.16f, 0.16f) * (v - FrontHigh * 0.5f) + a + (b - a) * (q - k);
    }

    static float BeginsAt(MassLook m, int i, int row) => (i + Of(i, row, 852, -m.Stray, m.Stray)) * m.Pitch;

    // How deep a block's foot lies at a place along it, in pixels down from its top line.
    static float FootOf(MassLook m, int i, int row, float px, float west, float east)
    {
        float edge = Math.Min(px - west, east - px), deep = Of(i, row, 2061, -m.Foot, m.Foot * 0.5f) + 0.7f * Waver(px / 3.0f, row * 3.0f, 2062);
        return FrontHigh + deep - (edge < 1 ? 2.4f : edge < 2 ? 1.2f : edge < 3 ? 0.5f : 0);
    }

    // The stones that sit half sunk before a stretch of a wall's foot. One to twelve pixels at the most, and seldom two side by side.
    static int SunkStones(float share, float large, int row, in RockRun run, float from, float to, Span<HewnStone> into)
    {
        const float each = 12;
        int many = 0;
        for (int j = (int)MathF.Floor(from / each) - 1; j <= (int)MathF.Floor(to / each) + 1 && many < into.Length; j++)
        {
            if (Of(j, row, 861) > share || (j & 1) != 0 && Of(j - 1, row, 861) <= share && Of(j, row, 868) < 0.75f) continue;
            float r = Of(j, row, 862, 1.6f, 3.4f) * large, x = (j + Of(j, row, 863, 0.15f, 0.85f)) * each;
            if (x < run.West + r * 0.5f || x > run.East - r * 0.5f || x + r * 1.2f < from || x - r * 1.2f > to) continue;
            into[many++] = HewnStone.At(x, FrontHigh - r * 0.55f + Of(j, row, 864, 0.2f, 2.0f), r, r * Of(j, row, 865, 0.70f, 0.92f), r * 0.9f, (int)(Hash.Bits(j, row, 866) | 1), 0.82f, 0.18f);
        }
        return many;
    }

    // How a stone in the ground faces at a place of it: one of eight ways and no more, so that it is a few flat sides; and what of it looks down is not as dark as that, for one looks at it from above.
    static (float East, float South) Flattened(float east, float south)
    {
        if (MathF.Sqrt(east * east + south * south) <= 0.45f) return (0, -0.10f);
        (east, south) = Eighth(MathF.Atan2(south, east));
        return (east * 0.85f, south * (south > 0 ? 0.55f : 0.95f));
    }

    // The stones that stick in a front of dirt.
    static int StuckStones(MassLook m, int row, in RockRun run, float from, float to, Span<HewnStone> into)
    {
        const float each = 13;
        int many = 0;
        if (m.Sticks <= 0) return 0;
        for (int j = (int)MathF.Floor(from / each) - 1; j <= (int)MathF.Floor(to / each) + 1; j++)
            for (int k = 0; k < 2 && many < into.Length; k++)
            {
                if (Of(j, row * 2 + k, 911) > m.Sticks) continue;
                float r = Of(j, row * 2 + k, 912, 1.6f, 3.3f), x = (j + Of(j, row * 2 + k, 913, 0.1f, 0.9f)) * each;
                if (x < run.West + r || x > run.East - r || x + r * 1.2f < from || x - r * 1.2f > to) continue;
                into[many++] = HewnStone.At(x, Of(j, row * 2 + k, 914, FrontHigh * 0.26f, FrontHigh - 3.0f), r, r * Of(j, row * 2 + k, 915, 0.70f, 0.95f), r * 0.75f, (int)(Hash.Bits(j, row * 2 + k, 916) | 1), 0.82f, 0.22f);
            }
        return many;
    }

    // The stone that stands out farthest at a place, and by more than so much; -1 if none does.
    static int Foremost(ReadOnlySpan<HewnStone> stones, float px, float pv, ref float stands, out float east, out float south)
    {
        int which = -1;
        (east, south) = (0, 0);
        for (int k = 0; k < stones.Length; k++)
            if (stones[k].Stands(px, pv, out float e, out float s) is var z && z > stands) (which, stands, east, south) = (k, z, e, s);
        return which;
    }

    // Carves the front of a wall of such rock, and what of it lies some pixels to either side.
    static void CarveMass(in Around a, int tx, int ty, MassLook m, in Carving c)
    {
        RockRun run = RunOf(a, tx, ty, m);
        int first = tx * TS - CarveSide;
        Span<HewnStone> sunkSpace = stackalloc HewnStone[4], stuckSpace = stackalloc HewnStone[8];
        ReadOnlySpan<HewnStone> sunk = sunkSpace[..SunkStones(m.Sunk, m.Large, ty, run, first, first + CarveWide, sunkSpace)], stuck = stuckSpace[..StuckStones(m, ty, run, first, first + CarveWide, stuckSpace)];
        bool lone = run.Wide < 20;
        int block0 = (int)MathF.Floor(first / m.Pitch) - 2, blocks = (int)MathF.Ceiling(CarveWide / m.Pitch) + 5;
        Span<float> grooves = stackalloc float[blocks + 1];
        for (int v = -CarveOver; v < CarveHigh - CarveOver; v++)
        {
            float pv = v + 0.5f;
            for (int k = 0; k <= blocks && !lone; k++) grooves[k] = GrooveAt(m, block0 + k, ty, pv);
            int b = 0;
            for (int u = 0; u < CarveWide; u++)
            {
                float px = first + u + 0.5f;
                if (px < run.West || px >= run.East) continue;
                int at = (v + CarveOver) * CarveWide + u;
                float stands = 0.15f;
                if (Foremost(sunk, px, pv, ref stands, out float east, out float south) is >= 0 and var stone)
                {
                    (east, south) = Flattened(east, south);
                    c.Set(at, m.Sticks > 0 && Of(sunk[stone].Id & 0x0fffffff, 3, 867) < 0.3f ? SunkOther : SunkPart, m.Out.To + stands, east, south, sunk[stone].Tone);
                    continue;
                }
                if (pv > FrontHigh) continue;
                while (!lone && b < blocks - 1 && px >= grooves[b + 1]) b++;
                (int i, float left, float right) = lone ? ((int)MathF.Floor((run.West + run.East) * 0.5f / m.Pitch), run.West - 1, run.East + 1) : (block0 + b, grooves[b], grooves[b + 1]);
                Carve(m, ty, run, i, left, right, px, pv, lone, stuck, at, c);
            }
        }
    }

    // How broad the side is, at the end of a wall that stands free, that turns away, and the edge between that and its face.
    const float CornerSide = 3.6f, CornerTurn = 3.2f;

    // One pixel of a block: `left` and `right`, where the grooves beside it run at this height.
    static void Carve(MassLook m, int row, in RockRun run, int i, float left, float right, float px, float pv, bool lone, ReadOnlySpan<HewnStone> stuck, int at, in Carving c)
    {
        if (pv > FootOf(m, i, row, px, Math.Max(left, run.West), Math.Min(right, run.East)) && !lone || lone && pv > FootOf(m, i, row, px, run.West, run.East)) return;
        bool endWest = left < run.West && run.FreeWest, endEast = right > run.East && run.FreeEast;
        (left, right) = (Math.Max(left, run.West), Math.Min(right, run.East));
        float from = lone ? run.West : Math.Max(run.West, BeginsAt(m, i, row)), to = lone ? run.East : Math.Min(run.East, BeginsAt(m, i + 1, row)), wide = Math.Max(1, to - from), middle = (from + to) / 2;

        // Its top: each block's own height, a little aslant, and lower at a wall's end.
        float top = Of(i, row, 871, -m.Tall, m.Tall * 0.45f) + Of(i, row, 872, -0.14f, 0.14f) * (px - middle);
        if (wide < 5) top += 1.2f;
        if (m.Brim > 0) top += m.Brim * Waver(px / 3.2f, row * 5.0f, 2091) + (px - from < 2 || to - px < 2 ? 0.6f : 0);
        float end = Math.Min(endWest ? px - run.West : 99, endEast ? run.East - px : 99);
        if (end < 2.5f) top += (2.5f - end) * 0.9f;
        if (top < 0) top *= 0.45f; // (it stands up over its line by a pixel or so and no more: six rows of top are to be seen over every front)
        float tone = Of(i, row, 876);
        if (pv < top)
        {
            float cap = Math.Min(1.6f, m.Cap + Of(i, row, 873, -0.9f, 0.9f) + 0.8f * Waver(px / 3.5f, row * 2.0f, 874));
            if (pv < top - cap) return;
            c.Set(at, px - left < 0.7f && !endWest ? GroovePart : CapPart, m.Out.From, Of(i, row, 877, -0.10f, 0.10f), -3.2f, tone);
            return;
        }

        // The groove to either side: open, or no more than a line, some only below and some only above.
        float cleftWest = m.Cleft * Of(i, row, 878, 0.6f, 1.25f), cleftEast = m.Cleft * Of(i + 1, row, 878, 0.6f, 1.25f), ownWest = Of(i, row, 879), ownEast = Of(i + 1, row, 879);
        bool Shut(float chance) => chance < m.Closed || chance < m.Closed + 0.2f && pv > FrontHigh * 0.6f || chance > 0.85f && pv < FrontHigh * 0.4f;
        bool shutWest = Shut(ownWest) || lone || run.Wide < 36 && from - run.West < 9, shutEast = Shut(ownEast) || lone || run.Wide < 36 && run.East - to < 9;
        float west = px - left, east = right - px;
        if (!endWest && !shutWest && west < cleftWest * 0.5f || !endEast && !shutEast && east < cleftEast * 0.5f)
        {
            c.Set(at, GroovePart, 0, 0, 0, tone);
            return;
        }

        float stands = Of(i, row, 891, m.Out), sideWest = endWest ? CornerSide : Of(i, row, 892, m.Side), sideEast = endEast ? CornerSide : Of(i, row, 893, m.Side);
        (sideWest, sideEast) = (Math.Min(sideWest, wide * 0.42f), Math.Min(sideEast, wide * 0.42f));
        if (shutWest && !endWest) sideWest *= 1.3f;
        if (shutEast && !endEast) sideEast *= 1.3f;
        const float low = 0.5f;
        float steepWest = (stands - low) / (sideWest + 0.01f), steepEast = (stands - low) / (sideEast + 0.01f), ridge = from + wide * Of(i, row, 894, 0.30f, 0.70f);
        float turnWest = Of(i, row, 895, 0, m.Ridge), turnEast = Of(i, row, 896, 0.04f, m.Ridge * 1.2f), lean = Of(i, row, 897, -0.08f, 0.05f);

        // Which of its pieces: some are broken across, once or twice, and what is below stands out, or less far.
        int breaks = Of(i, row, 898) >= m.Cracks ? 0 : Of(i, row, 899) < m.Cracks * 0.55f ? 2 : 1, piece = 0;
        float lift = 0, off = 99;
        for (int k = 0; k < breaks; k++)
        {
            float y = breaks == 1 ? Of(i, row, 900, FrontHigh * 0.28f, FrontHigh * 0.74f) : k == 0 ? Of(i, row, 900, FrontHigh * 0.20f, FrontHigh * 0.40f) : Of(i, row, 901, FrontHigh * 0.55f, FrontHigh * 0.80f);
            y += Of(i, row, 902 + k, -0.32f, 0.32f) * (px - middle) + 0.7f * Waver(px / 2.6f, i * 3.0f + k, 904);
            if (pv < y) continue;
            piece = k + 1;
            bool over = Of(i, row, 905 + k) < m.Hangs;
            lift += over ? -m.Ledge * 0.7f : m.Ledge * Of(i, row, 907 + k, 0.6f, 1.2f);
            off = over ? y - pv : pv - y;
        }
        if (piece > 0)
        {
            int broken = row * 7 + piece;
            (turnWest, turnEast, lean) = (Of(i, broken, 895, 0, m.Ridge), Of(i, broken, 896, 0.04f, m.Ridge * 1.2f), Of(i, broken, 897, -0.08f, 0.05f));
            ridge += Of(i, broken, 894, -0.12f, 0.12f) * wide;
            tone = Math.Clamp(tone + Of(i, broken, 876, -0.22f, 0.22f), 0, 0.999f);
        }

        // Its face, with an edge down it, and its sides.
        float z = stands - (px < ridge ? turnWest * (ridge - px) : turnEast * (px - ridge)) - lean * (pv - FrontHigh * 0.5f), faceEast = px < ridge ? -turnWest : turnEast, faceSouth = lean;
        if (low + west * steepWest is var onWest && onWest < z) (z, faceEast, faceSouth) = (onWest, -steepWest, 0);
        if (low + east * steepEast is var onEast && onEast < z) (z, faceEast, faceSouth) = (onEast, steepEast, 0);
        // The corner of a wall is worn: beyond its side it turns once more, half as much, before it faces us.
        if (endWest && west >= sideWest && west < sideWest + CornerTurn) faceEast = -0.55f;
        else if (endEast && east >= sideEast && east < sideEast + CornerTurn) faceEast = 0.55f;
        if (off is >= 0 and < 1.7f) (faceSouth, z) = (-1.25f, z - (1.7f - off) * 0.6f);
        else if (off is < 0 and > -1.2f) z -= 0.8f;
        if (pv - top < 1.1f) (faceSouth, faceEast) = (-1.05f, faceEast * 0.6f);
        z = Math.Max(0.35f, z + lift);

        float sticks = 0.25f;
        if (Foremost(stuck, px, pv, ref sticks, out float stoneEast, out float stoneSouth) is >= 0 and var stone) c.Set(at, StuckPart, z + sticks, stoneEast, stoneSouth, stuck[stone].Tone);
        else c.Set(at, BlockPart, z, faceEast, faceSouth, tone);
    }
}
