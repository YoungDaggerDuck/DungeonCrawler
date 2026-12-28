// How natural rock stands in the ground (decision 0190). The hub is TerrainPainter.cs; the rock itself is in TerrainPainter.Walls.cs.
//
// The owner, 28 December 2026, of the first new walls: "none of them really stand nice on the ground". Their feet were a line along the tiles, and they were as light as the floor. On the picture he had sent the floor gets darker toward a wall over some pixels, before it and nowhere else, and the wall's own
// foot goes in and out, block by block. So:
//
//   the foot     of each block lies at a depth of its own (FootAt), and the ground's own floor shows past it
//   the ground   before a front is darker toward it, in four steps over some six pixels, all along that uneven line. It is the ground itself, whatever it is and whatever lies on it, with less light on it: a share of its colour
//   in the sun   rock throws its shade the way everything there does, to the right and a little up, some ten pixels long (decision 0072's day stands still in the sky, before what one looks at and to its left)
//
// Nothing else is painted round rock: the owner saw at once that a soft dark ring "radiates". What a lamp's light does behind rock is the light's own (Rendering/Lamplight.cs). What is built keeps the shade it has always had (Shadow, TerrainPainter.Ground.cs).

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    // How light the ground is before a front, by how far it is from its foot: up to so many pixels, so much.
    static readonly (float Far, float Light)[] footSteps = [(1.5f, 0.50f), (2.8f, 0.68f), (4.6f, 0.83f), (6.8f, 0.93f)];

    // How far to either side a place feels a foot, and how far down.
    const int FootSide = 5, FootReachDown = 8, NoFoot = -99;
    const float PastTheEnd = 2.6f;

    // How long rock's shade is in the sun, and which way the sun stands. How much of each colour is left in it is the ground's own (GroundLook.Sunless).
    const int SunLong = 10;
    const float SunEast = -0.928f, SunSouth = 0.371f;

    /// <summary>True for a wall of natural rock that shows a front.</summary>
    static bool NaturalFront(in Around a, int tx, int ty) => a.IsFaced(tx, ty) && TerrainLooks.Wall(a.Wall(tx, ty)).Natural;

    // Where the front of a wall ends in the ground, for each pixel along it: how many pixels under its tile's own south side, or over it if under 0.
    static void FootAt(in Around a, int tx, int ty, Span<int> foot)
    {
        ushort wall = a.Wall(tx, ty);
        WallLook look = TerrainLooks.Wall(wall);
        int first = tx * TS;
        if (look.Mass is { } m)
        {
            RockRun run = RunOf(a, tx, ty, m);
            bool lone = run.Wide < 20;
            Span<HewnStone> space = stackalloc HewnStone[4];
            ReadOnlySpan<HewnStone> sunk = space[..SunkStones(m.Sunk, m.Large, ty, run, first, first + TS, space)];
            for (int lx = 0; lx < TS; lx++)
            {
                float px = first + lx + 0.5f;
                int i = (int)MathF.Floor(px / m.Pitch) - 2;
                float west = 0, east = 0;
                for (int k = 0; k < 5; k++, i++)
                {
                    (west, east) = (GrooveAt(m, i, ty, FrontHigh - 1), GrooveAt(m, i + 1, ty, FrontHigh - 1));
                    if (px >= west && px < east) break;
                }
                if (lone) (i, west, east) = ((int)MathF.Floor((run.West + run.East) * 0.5f / m.Pitch), run.West, run.East);
                foot[lx] = Math.Max((int)MathF.Round(FootOf(m, i, ty, px, Math.Max(west, run.West), Math.Min(east, run.East)) - FrontHigh), SunkAt(sunk, px));
            }
            return;
        }
        if (look.Drips is { } drips)
        {
            for (int lx = 0; lx < TS; lx++) foot[lx] = (int)MathF.Round(DripFoot(drips, ty, first + lx + 0.5f) - FrontHigh);
            return;
        }
        if (look.Cobbles is { } cobbles)
        {
            RockRun run = RunOf(a, tx, ty, cobbles);
            for (int lx = 0; lx < TS; lx++) foot[lx] = (int)MathF.Round(CobbleFoot(cobbles, ty, first + lx + 0.5f, run) - FrontHigh);
            return;
        }
        if (look.Columns != null)
        {
            // The two rows of columns nearest: each foot comes down in a point, as the head over it does (Column).
            for (int lx = 0; lx < TS; lx++)
            {
                float end = NoFoot;
                for (int i = 2 * tx - 1; i <= 2 * tx + 2; i++)
                {
                    float u = MathF.Abs(first + lx + 0.5f - (i * ColumnStep + ColumnStep / 2));
                    if (u >= 5 || a.Wall(i >> 1, ty) != wall) continue;
                    end = Math.Max(end, ((i & 1) != 0 ? 0 : -ColumnStep / 2) - (u < 2.4f ? 0 : (u - 2.4f) * 1.55f));
                }
                foot[lx] = (int)MathF.Round(end);
            }
            return;
        }
        // Rock that is one, and slate: each piece ends where it ends, and a corner is off.
        var corner = RockCorner.Of(a, tx, ty);
        for (int lx = 0; lx < TS; lx++)
        {
            float from = corner.From(first + lx + 0.5f, out int side);
            foot[lx] = PieceFoot(look, first + lx, ty) - (look.Rock != null ? (int)MathF.Round(corner.Up(from, side)) : from < 1 ? 2 : from < 2 ? 1 : 0);
        }
    }

    // Where a piece of rock that is one, or a plate at the foot of slate, ends: a pixel or two over its tile's south side, or on it. Marble lies on its floor as it was cut, all along one line.
    static int PieceFoot(WallLook look, int wx, int ty)
    {
        double own;
        if (look.Rock is { } sheet)
        {
            if (sheet.Hand is RockHand.Shards) return 0;
            own = sheet.At(wx, ty * TS + TS - 3).Between(71.3, 0, sheet.Hand is RockHand.Banded ? 0.7 : 1);
        }
        else
        {
            int bed = SlateLook.BedAt(wx, TS - 2, ty);
            own = Hash.Hash2(SlateLook.PieceAt(wx, bed).Piece, bed, 0x5141);
        }
        return own < 0.36 ? 0 : own < 0.74 ? -1 : -2;
    }

    // How far under the tile's south side a stone half sunk before the wall goes, at a place along it.
    static int SunkAt(ReadOnlySpan<HewnStone> sunk, float px)
    {
        for (int down = Look.FootOver; down > -4 && sunk.Length > 0; down--)
            foreach (HewnStone stone in sunk)
                if (stone.Stands(px, FrontHigh + down - 0.5f, out _, out _) > 0.15f) return down;
        return NoFoot;
    }

    // Lays less light on the ground before the fronts of natural rock, and where the sun does not come past it. `pixels` starts at the rectangle's first.
    static void FootShade(in Around a, int tx0, int ty0, int tx1, int ty1, Span<uint> pixels, int stride)
    {
        Span<int> foot = stackalloc int[3 * TS], one = stackalloc int[TS];
        for (int ty = ty0; ty <= ty1; ty++)
            for (int tx = tx0; tx <= tx1; tx++)
            {
                bool wall = a.IsWall(tx, ty);
                if (a.Wall(tx, ty) == Unknown) continue;
                // The fronts whose feet lie along this tile: its own south side, if it is a wall, else its north side.
                int row = wall ? ty : ty - 1;
                bool any = false;
                foot.Fill(NoFoot);
                for (int k = -1; k <= 1; k++)
                {
                    if (!NaturalFront(a, tx + k, row)) continue;
                    FootAt(a, tx + k, row, one);
                    one.CopyTo(foot[((k + 1) * TS)..]);
                    any = true;
                }
                ushort ground = wall ? a.Ground(tx, ty + 1) : a.Ground(tx, ty);
                var (hueR, hueG, hueB, deep) = ground == Tiles.None ? (1, 1, 1, 1) : TerrainLooks.Ground(ground).Foot;
                bool sun = !wall && SunOn(a.Ground(tx, ty)) && NearRock(a, tx, ty);
                // Where rock stands back from its tile's side the ground shows beside it: on the side away from the sun it lies in the same shade, or a lit line ran between the two.
                bool beside = wall && !a.IsWall(tx + 1, ty) && SunOn(a.Ground(tx + 1, ty)) && TerrainLooks.Wall(a.Wall(tx, ty)).Natural;
                var (sunR, sunG, sunB) = sun ? TerrainLooks.Ground(ground).Sunless : beside ? TerrainLooks.Ground(a.Ground(tx + 1, ty)).Sunless : (1, 1, 1);
                if (!any && !sun && !beside) continue;
                Span<uint> tile = pixels[((ty - ty0) * TS * stride + (tx - tx0) * TS)..];
                for (int ly = 0; ly < TS; ly++)
                {
                    // How far this row lies under the line the feet are told from.
                    int down = wall ? ly - TS : ly;
                    if (!sun && !beside && (down < -7 || down > FootReachDown + Look.FootOver)) continue;
                    for (int lx = 0; lx < TS; lx++)
                    {
                        float light = 1;
                        if (any && down >= -7 && down <= FootReachDown + Look.FootOver)
                        {
                            float least = 100, across = foot[TS + lx] == NoFoot ? PastTheEnd : 1; // (past the end of a front its shade is soon gone, or it smears along the floor)
                            for (int dx = -FootSide; dx <= FootSide; dx++)
                            {
                                int f = foot[TS + lx + dx];
                                if (f == NoFoot) continue;
                                int dy = down - f + 1;
                                if (dy >= 1 && dx * dx * across + dy * dy < least) least = dx * dx * across + dy * dy;
                            }
                            if (least < 100)
                            {
                                float far = MathF.Sqrt(least) + 1.1f * Waver((tx * TS + lx) / 5.0f, (ty * TS + ly) / 5.0f, 0x9A12);
                                foreach ((float upTo, float left) in footSteps)
                                {
                                    if (far >= upTo) continue;
                                    light = left;
                                    break;
                                }
                            }
                        }
                        if (light < 1) light = 1 - (1 - light) * deep;
                        float lean = 1.7f * (1 - light), r = light * (1 + lean * (hueR - 1)), g = light * (1 + lean * (hueG - 1)), b = light * (1 + lean * (hueB - 1));
                        float share = sun ? SunBehind(a, tx, ty, lx, ly) : beside && lx >= TS / 2 ? 1 : 0;
                        if (share > 0) (r, g, b) = (r * (1 - share * (1 - sunR)), g * (1 - share * (1 - sunG)), b * (1 - share * (1 - sunB)));
                        if (r >= 1 && g >= 1 && b >= 1) continue;
                        ref uint pixel = ref tile[ly * stride + lx];
                        pixel = (uint)((pixel & 255) * r + 0.5f) | (uint)((pixel >> 8 & 255) * g + 0.5f) << 8 | (uint)((pixel >> 16 & 255) * b + 0.5f) << 16 | pixel & 0xFF000000;
                    }
                }
            }
    }

    // Whether the sun itself comes to a ground: it is open to the sky, and that sky is no dim one, nor the still light of a hall of marble, which comes from nowhere (Daylight.InHall, OnBorder).
    static bool SunOn(ushort ground) => ground != Tiles.None && Tiles.IsSky[ground] && !Tiles.IsHall(ground) && ground != Tiles.SilverGrass && !Tiles.IsLagoon(ground);

    static bool NearRock(in Around a, int tx, int ty)
    {
        for (int j = 0; j <= 1; j++)
            for (int i = -1; i <= 0; i++)
                if ((i != 0 || j != 0) && a.Wall(tx + i, ty + j) is var wall && wall is not (Tiles.None or Unknown) && TerrainLooks.Wall(wall).Natural) return true;
        return false;
    }

    // How much of the sun rock takes from a place, from 0 to 1: whether any stands on the way to it, and a little less at the end of the shade and along its sides.
    static float SunBehind(in Around a, int tx, int ty, int lx, int ly)
    {
        int hits = 0;
        foreach (float aside in (ReadOnlySpan<float>)[-0.8f, 0, 0.8f])
            for (float q = 1; q <= SunLong; q++)
            {
                float x = lx + 0.5f + SunEast * q - SunSouth * aside, y = ly + 0.5f + SunSouth * q + SunEast * aside;
                int nx = tx + (int)MathF.Floor(x / TS), ny = ty + (int)MathF.Floor(y / TS);
                if ((nx == tx && ny == ty) || a.Wall(nx, ny) is not (not Tiles.None and var wall) || wall == Unknown || !TerrainLooks.Wall(wall).Natural) continue;
                hits++;
                break;
            }
        return hits / 3f;
    }
}
