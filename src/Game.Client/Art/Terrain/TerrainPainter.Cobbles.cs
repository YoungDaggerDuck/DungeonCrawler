// Rock that is boulders in rows (decision 0190; CobbleLook.cs says what they are like). The walls' hub is TerrainPainter.Walls.cs, and how a carved front becomes a picture is in TerrainPainter.Carving.cs. The lab it was drawn in is
// tools/mockups/relief (kinds.c, `ledges`).
//
// Each row stands out farther than the one over it, so that its upper side is seen; a boulder of one row lies over the joint between two of the next. Every boulder is told by its place along the world.

using Engine;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    // Where a row of boulders is parted: the i-th line between two.
    static float CobbleAt(CobbleLook k, int i, int line, int row)
    {
        float pitch = k.Pitch * (row == 0 ? 1 : 0.92f);
        return (i + 0.5f * (row & 1) + Of(i, line, 3001, -k.Stray, k.Stray)) * pitch;
    }

    // The boulder at a place along a row, and where it begins and ends.
    static int CobbleOf(CobbleLook k, float px, int line, int row, in RockRun run, out float west, out float east)
    {
        int i = (int)MathF.Floor(px / (k.Pitch * (row == 0 ? 1 : 0.92f))) - 2;
        (west, east) = (0, 0);
        for (int n = 0; n < 5; n++, i++)
        {
            (west, east) = (CobbleAt(k, i, line, row), CobbleAt(k, i + 1, line, row));
            if (px >= west && px < east) break;
        }
        (west, east) = (Math.Max(west, run.West), Math.Min(east, run.East));
        return i;
    }

    // How far down a boulder's upper edge lies at a place along it.
    static float CobbleEdge(CobbleLook k, int i, int line, int row, int ty, float px, float west, float east) => row == 0
        ? Of(i, line, 3014, -k.Tall, k.Tall * 0.35f) + 0.6f * Waver(px / 4.0f, line * 3.7f, 3013)
        : FrontHigh * (row + Of(ty, row, 3010, -0.10f, 0.10f)) / k.Rows + Of(i, line, 3011, -k.Uneven, k.Uneven) + Of(i, line, 3012, -0.05f, 0.05f) * (px - (west + east) / 2) + 0.45f * k.Uneven * Waver(px / 5.0f, line * 3.7f, 3013);

    // How deep the lowest row goes into the ground at a place along it, in pixels down from the front's top line.
    static float CobbleFoot(CobbleLook k, int ty, float px, in RockRun run)
    {
        int row = k.Rows - 1, line = ty * 8 + row, i = CobbleOf(k, px, line, row, run, out float west, out float east);
        float edge = Math.Min(px - west, east - px);
        return FrontHigh + Of(i, line, 3015, -k.Foot, k.Foot * 0.4f) + 0.7f * Waver(px / 3.0f, line * 3.7f, 3016) - (edge < 1 ? 2 : edge < 2 ? 0.8f : 0);
    }

    static void CarveCobbles(in Around a, int tx, int ty, CobbleLook k, in Carving c)
    {
        RockRun run = RunOf(a, tx, ty, k);
        int first = tx * TS - CarveSide;
        Span<float> edges = stackalloc float[k.Rows], wests = stackalloc float[k.Rows], easts = stackalloc float[k.Rows];
        Span<int> which = stackalloc int[k.Rows];
        for (int u = 0; u < CarveWide; u++)
        {
            float px = first + u + 0.5f;
            if (px < run.West || px >= run.East) continue;
            for (int row = 0; row < k.Rows; row++)
            {
                int line = ty * 8 + row, i = which[row] = CobbleOf(k, px, line, row, run, out wests[row], out easts[row]);
                float near = Math.Min(px - wests[row], easts[row] - px);
                edges[row] = CobbleEdge(k, i, line, row, ty, px, wests[row], easts[row]) + (near < 1.2f ? 1 : 0) + (run.FreeWest && px - run.West < 1.2f || run.FreeEast && run.East - px < 1.2f ? 1.2f : 0);
            }
            float foot = CobbleFoot(k, ty, px, run);
            bool endWest = run.FreeWest && px - run.West < 3, endEast = run.FreeEast && run.East - px < 3;
            for (int v = -CarveOver; v < CarveHigh - CarveOver; v++)
            {
                float pv = v + 0.5f;
                int row = k.Rows - 1;
                while (row >= 0 && pv < edges[row]) row--;
                if (row < 0 || row == k.Rows - 1 && pv > foot) continue;
                int at = (v + CarveOver) * CarveWide + u, i = which[row], line = ty * 8 + row;
                float wide = easts[row] - wests[row], across = (px - (wests[row] + easts[row]) / 2) / (wide * 0.5f + 0.01f), down = pv - edges[row], tone = Of(i, line, 3018), stands = 2.5f + row * 1.6f;
                float ledge = (row == 0 ? 1 : k.Ledge * Of(i, line, 3019, 0.7f, 1.3f)) + k.Arc * MathF.Sqrt(Math.Max(0, 1 - across * across));
                if (down < ledge)
                {
                    c.Set(at, BlockPart, stands - (row > 0 && down < 0.9f ? 1.2f : 0), 0.35f * across, -1.35f, tone);
                    continue;
                }
                // The joint to either side of it.
                float west = px - wests[row], east = easts[row] - px;
                if (west < 0.6f && wests[row] > run.West + 0.01f || east < 0.6f && easts[row] < run.East - 0.01f)
                {
                    c.Set(at, GroovePart, 0, 0, 0, tone);
                    continue;
                }
                float sideWest = Math.Min(k.Side * Of(i, line, 3021, 0.7f, 1.4f), wide * 0.4f), sideEast = Math.Min(k.Side * Of(i, line, 3022, 0.7f, 1.4f), wide * 0.4f);
                float faceEast = Of(i, line, 3023, -0.10f, 0.10f) + k.Round * (across < -0.62f ? -0.95f : across < -0.22f ? -0.42f : across < 0.22f ? 0 : across < 0.62f ? 0.42f : 0.95f), faceSouth = 0.03f;
                if (west < sideWest || endWest) (faceEast, stands) = (-k.Turn, stands - 0.5f);
                else if (east < sideEast || endEast) (faceEast, stands) = (k.Turn, stands - 0.5f);
                // Dark right over the next row, and at the foot.
                float under = row < k.Rows - 1 ? edges[row + 1] - pv : 99;
                if (under < k.Under) (faceSouth, stands) = (0.75f, stands - 1);
                else if (under < k.Under + 1.4f) faceSouth = 0.30f;
                else if (row == k.Rows - 1 && FrontHigh - pv < 1.6f) faceSouth = 0.35f;
                c.Set(at, BlockPart, stands, faceEast, faceSouth, tone);
            }
        }
    }
}
