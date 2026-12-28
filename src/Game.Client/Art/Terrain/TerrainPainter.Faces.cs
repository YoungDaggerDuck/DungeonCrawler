// The front of rock made of stones: mossy rock, rimstone, basalt, the coast's rock and the rest. The walls' hub is TerrainPainter.Walls.cs; how a front that is carved becomes a picture is in TerrainPainter.Carving.cs.
//
// A face is a few large lumps with dark gaps between them. The lumps come from the wall's place in the world, so they run on from one face into the next with no seam, and a row of walls never repeats. Every kind of such a wall is laid on the same lumps, and a lump is of the kind of wall that stands where its
// middle is: where two kinds meet, the lumps of the one lie among the lumps of the other, and the line between them is the gap between two stones.
//
// They are the lumps the game has had from the first, and the owner had them kept when stone and dirt were drawn anew (28 December 2026: "and for all but dirt and rock leverage old style a lot!!"). What is new is that they are carved (decision 0190): what was painted light over a lump's upper left turns that
// way now, what was painted dark over its lower part looks down, and so the side the torch is on is the light one. And they stand in the ground: each lump at the foot goes its own depth into it, its corners off, and a stone here and there sits half sunk before them.

using Engine;
using Engine.Graphics;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    /// <summary>The size of a lump of a face, in art pixels: the same for every kind of wall, so that kinds can share lumps.</summary>
    const int LumpWidth = 15, LumpHeight = 15;

    // How a lump is shaped: how much its upper corners look up and to their side, how much its lower part looks down, how much its brim looks up; how uneven the brims are, lump by lump; and how much deeper one goes into the ground than the next.
    const float LumpUp = 0.55f, LumpDown = 0.75f, LumpSide = 0.40f, LumpBrim = 0.9f, LumpTall = 2.0f, LumpFoot = 2.0f;

    // The share of places before such rock where a stone sits half sunk in the ground, and how large those are.
    const float SunkShare = 0.30f, SunkLarge = 1.3f;

    // The lump at a place of a face: its middle, its chance, and how far the place is from the line between it and the next, in pixels.
    readonly record struct Lump(int X, int Y, uint Bits, float Far)
    {
        /// <summary>In the gap between two lumps, which is the pixels within a pixel of that line, so it is two pixels wide and widens where three lumps meet.</summary>
        public bool Gap => Far < 1;
    }

    static void CarveStones(in Around a, int tx, int ty, ushort own, in Carving c)
    {
        int salt = Hash.Mix(ty, 0xFACE), phase = Hash.Below(ty, 0, 0xFA5E, LumpHeight), first = tx * TS - CarveSide;
        RockRun run = RunOf(a, tx, ty, null);
        Span<HewnStone> space = stackalloc HewnStone[4];
        ReadOnlySpan<HewnStone> sunk = space[..SunkStones(SunkShare, SunkLarge, ty, run, first, first + CarveWide, space)];
        for (int u = 0; u < CarveWide; u++)
        {
            int x = first + u, at0 = Num.FloorDiv(x, TS);
            if (!a.IsFaced(at0, ty) || !TerrainLooks.Wall(a.Wall(at0, ty)).OfStones && at0 != tx) continue;
            float west = a.IsWall(at0 - 1, ty) ? 99 : x + 0.5f - at0 * TS, east = a.IsWall(at0 + 1, ty) ? 99 : (at0 + 1) * TS - x - 0.5f, end = Math.Min(west, east);
            for (int v = -CarveOver; v < CarveHigh - CarveOver; v++)
            {
                int at = (v + CarveOver) * CarveWide + u;
                float stands = 0.15f, pv = v + 0.5f;
                if (Foremost(sunk, x + 0.5f, pv, ref stands, out float outEast, out float outSouth) is >= 0 and var stone)
                {
                    (outEast, outSouth) = Flattened(outEast, outSouth);
                    c.Set(at, own, SunkPart, 4 + stands, outEast, outSouth, sunk[stone].Tone);
                    continue;
                }
                if (v < -2 || v >= FrontHigh + 1) continue;
                Lump lump = LumpAt(a, ty, x, v - Look.FrontRise + phase, salt);
                float near = lump.Far, up = Of((int)(lump.Bits & 0xFFFF), ty, 1402, -LumpTall, LumpTall * 0.4f) + (near < 2.5f ? (2.5f - near) * 0.6f : 0) + (end < 2.5f ? (2.5f - end) * 0.9f : 0);
                float foot = StonesFoot(ty, lump, end);
                if (pv < up || pv > foot) continue;
                // A lump is of the kind of wall whose face its middle is on.
                int home = Num.FloorDiv(lump.X, TS);
                ushort whose = home != tx && a.IsFaced(home, ty) && TerrainLooks.Wall(a.Wall(home, ty)).OfStones ? a.Wall(home, ty) : own;
                float tone = ((lump.Bits >> 16) % 7) switch { 0 => 0.17f, 5 or 6 => 0.83f, _ => 0.5f };
                if (lump.Gap)
                {
                    c.Set(at, whose, GroovePart, 0, 0, 0, tone);
                    continue;
                }
                int across = x - lump.X, down = v - Look.FrontRise + phase - lump.Y;
                (float faceEast, float faceSouth) = pv - up < 1.2f ? (0, -LumpBrim)
                    : 2 * (across + 2 * down) < -LumpWidth ? (-LumpSide, -LumpUp)
                    : 2 * (-across + 2 * down) < -LumpWidth ? (LumpSide, -LumpUp)
                    : down * 3 > LumpHeight ? (across > 3 ? 0.25f : across < -3 ? -0.25f : 0, LumpDown) : (0, 0);
                if (west < 2) faceEast = -1;
                else if (east < 2) faceEast = 1;
                c.Set(at, whose, BlockPart, 2 + Math.Min(near, 2), faceEast, faceSouth, tone);
            }
        }
    }

    // How light the pale stone is that a joint of a face has grown shut with, in stretches of the wall; -1 where it is open.
    static int GrownShut(int sx, int sy)
    {
        double much = 0.72 * Noise.VNoise(sx / 40.0, sy / 31.0, 0x9C71) + 0.28 * Noise.VNoise(sx / 15.0, sy / 15.0, 0x9C72) - 0.46;
        return much <= 0 ? -1 : Math.Clamp((int)Math.Round(1.5 + 1.7 * Math.Min(1, much / 0.05) + 1.8 * (Noise.VNoise(sx / 3.4, sy / 3.4, 0x9C73) - 0.5)), 1, 5);
    }

    // The lump at a place on a face.
    //
    // Lumps are the cells round points scattered one to a square of a grid, each row of squares set half a square along from the last, as stones are laid. A place belongs to the nearest point.
    //
    // A lump has its middle on a face of this row of walls: a point that falls on open ground, past the end of the wall, makes no lump, and the lumps beside it fill its place. So the end of a wall is the rounded side of whole lumps and never a lump cut through, and a block alone has a few lumps of its own.
    static Lump LumpAt(in Around a, int ty, int x, int y, int salt)
    {
        const int lw = LumpWidth, lh = LumpHeight, jitterX = lw / 2 - 2, jitterY = lh / 2 - 2;
        int row = Num.FloorDiv(y, lh);
        int d1 = int.MaxValue, d2 = int.MaxValue, x1 = 0, y1 = 0, x2 = 0, y2 = 0;
        uint h1 = 0;
        for (int j = row - 1; j <= row + 1; j++)
        {
            int along = (j & 1) != 0 ? lw / 2 : 0;
            int column = Num.FloorDiv(x - along, lw);
            for (int i = column - 1; i <= column + 1; i++)
            {
                uint h = Hash.Bits(i, j, salt);
                int px = i * lw + along + lw / 2 + (int)((h & 0xFF) * (uint)(2 * jitterX + 1) >> 8) - jitterX;
                int py = j * lh + lh / 2 + (int)(((h >> 8) & 0xFF) * (uint)(2 * jitterY + 1) >> 8) - jitterY;
                if (!a.IsFaced(Num.FloorDiv(px, TS), ty)) continue;
                int dx = x - px, dy = y - py, d = dx * dx + dy * dy;
                if (d < d1)
                {
                    (d2, x2, y2) = (d1, x1, y1);
                    (d1, x1, y1, h1) = (d, px, py, h);
                }
                else if (d < d2) (d2, x2, y2) = (d, px, py);
            }
        }
        // No point falls on this wall at all: it is one lump.
        if (d1 == int.MaxValue) return new Lump(x, y, 7u << 16, 99);
        // How far the place is from the line between its lump and the next, in pixels, is (d2 − d1) / 2D, where D is how far apart the two points are.
        if (d2 == int.MaxValue) return new Lump(x1, y1, h1, 99);
        float ex = x2 - x1, ey = y2 - y1;
        return new Lump(x1, y1, h1, (d2 - d1) / (2 * MathF.Sqrt(ex * ex + ey * ey)));
    }
}
