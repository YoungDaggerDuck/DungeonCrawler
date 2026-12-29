// The veins of marble as the owner draws them (decision 0180; tools/mockups/marbletile.py, `net`). He drew a white tile and said "they should be drawn so they blend nicely" and "no this one obviously has too much shading that we don't need".
//
// What makes his tile marble and not strokes on white: its strokes belong together. They run on in lines aslant, a little more than a tile from each other, broken all the time; where one is strong it is two or three pixels thick, dark ones together in it,
// plain ones about them, a faint rim; from it a second leaves in a Y and often reaches the next. And in the stone itself there is nothing. They go over the edges of tiles, and nothing tells where a tile is.
//
// They are drawn on a sheet that fits itself on every side (Weave.cs): a line in lengths, each begun at a point of a lattice that lies the way the veins run, and told by that point alone.

using Engine;

namespace Game.Art.Terrain;

static class MarbleVeins
{
    // The way they run: up to the east, by about a third of a right angle.
    const double Way = -0.60;

    /// <summary>How strong a vein is at each pixel of a sheet: 0 none, 1 faint, 2 plain, 3 dark. `fine`: those of a wall, nearer each other and shorter; else those of a floor.</summary>
    public static byte[] Draw(Weave weave, int salt, bool fine)
    {
        int across = weave.Across;
        var sheet = new byte[across * across];
        // The lattice they begin on, in whole cells to a sheet's breadth (PieceField has the same): three lengths to the east and two up, and nine or ten lines down.
        (int a, int b, int c, int d) = fine ? (3, -2, 10, 14) : (3, -2, 9, 13);
        int det = a * d - b * c;
        double k = (double)across / det, length = across / Math.Sqrt(a * a + b * b), apart = across / Math.Sqrt(c * c + d * d);
        (double sin, double cos) = Math.SinCos(Way);
        for (int j = 0; j < 40; j++)
            for (int i = -20; i < 20; i++)
            {
                // Each cell once: the one whose corner lies on the sheet itself.
                int nx = d * i - b * j, ny = -c * i + a * j;
                if (nx < 0 || nx >= det || ny < 0 || ny >= det) continue;
                var luck = new Mulberry32(Hash.Bits(nx, ny, weave.Salt + salt));
                double u = i + 0.2 * luck.Next() - 0.1, v = j + 0.5 + 0.68 * (luck.Next() - 0.5), x = (d * u - b * v) * k, y = (-c * u + a * v) * k;
                Line(sheet, across, luck, x, y, length, -x * sin + y * cos, apart, fine);
            }
        return sheet;
    }

    // A number about nought, most of them small.
    static double About(Mulberry32 luck, double wide) => wide * (luck.Next() + luck.Next() + luck.Next() + luck.Next() - 2) * 1.73;

    // One length of a line: strokes and gaps, that keep to their own way and stray into no other's for long.
    static void Line(byte[] sheet, int across, Mulberry32 luck, double x, double y, double length, double lane, double apart, bool fine)
    {
        (double sin, double cos) = Math.SinCos(Way);
        (double weakest, double strongest) = fine ? (0.30, 0.95) : (0.36, 1.10);
        double thick = fine ? 1.0 : 1.2, links = fine ? 0.55 : 0.62, a = Way + About(luck, 0.10), mood = luck.Between(0.75, 1.15);
        for (double gone = 0; gone < length;)
        {
            int n = luck.Between(fine ? 8 : 12, fine ? 21 : 35);
            var points = Walk(luck, x, y, a, n, 0.42);
            double power = Math.Min(1.12, luck.Between(weakest, strongest) * mood);
            Stroke(sheet, across, luck, points, power, thick);
            if (luck.Next() < links && n > 6)
            {
                (double fx, double fy) = points[(int)(luck.Between(0.2, 0.8) * n)];
                double turn = luck.Between(0.7, 1.7) * (luck.Next() < 0.55 ? 1 : -1);
                Stroke(sheet, across, luck, Walk(luck, fx, fy, a + turn, luck.Between(4, 13), 0.5), 0.86 * power, 0.8 * thick);
            }
            int gap = luck.Between(2, fine ? 7 : 6);
            (x, y) = (points[^1].X + gap * Math.Cos(a), points[^1].Y + gap * Math.Sin(a) + luck.Between(-1.5, 1.5));
            gone += n + gap;
            double off = -x * sin + y * cos - lane;
            a = Way + Math.Clamp(-0.02 * off, -0.25, 0.25) + About(luck, 0.10);
        }
    }

    // A way, a pixel a step: it leans one way for a while and then another, and is crooked in itself.
    static (double X, double Y)[] Walk(Mulberry32 luck, double x, double y, double a, int n, double sway)
    {
        var points = new (double X, double Y)[Math.Max(2, n)];
        double turn = 0, lean = 0;
        for (int k = 0; k < points.Length; k++)
        {
            if (k % 6 == 0) lean = luck.Between(-sway, sway);
            turn += (lean - turn) * 0.3;
            double way = a + turn + (k % 2 == 0 ? luck.Between(-0.42, 0.42) : 0);
            (x, y) = (x + Math.Cos(way), y + Math.Sin(way));
            points[k] = (x, y);
        }
        return points;
    }

    // One stroke along a way: strong and thick in its middle or toward one end, thin where it begins and stops.
    static void Stroke(byte[] sheet, int across, Mulberry32 luck, (double X, double Y)[] points, double power, double thick)
    {
        int n = points.Length;
        double middle = luck.Between(0.25, 0.75);
        (int, int)? last = null;
        for (int k = 0; k < n; k++)
        {
            (int x, int y) = ((int)Math.Floor(points[k].X), (int)Math.Floor(points[k].Y));
            double full = Math.Max(0, 1 - Math.Abs(k / Math.Max(1.0, n - 1) - middle) / 0.70), strong = power * (0.35 + 0.75 * full) * luck.Between(0.86, 1.14), wide = thick * (0.2 + full) * power;
            if (last == (x, y)) continue;
            int level = strong > 0.78 ? 3 : strong > 0.46 ? 2 : 1;
            Dab(sheet, across, x, y, level);
            if (level == 3 && wide > 0.55) Dab(sheet, across, x + 1, y, luck.Next() < 0.45 ? 3 : 2);
            if (wide > 0.45 && luck.Next() < 0.85) Dab(sheet, across, x, y + 1, Math.Max(1, level - 1));
            if (wide > 0.80 && luck.Next() < 0.70) Dab(sheet, across, x, y - 1, Math.Max(1, level - 1));
            if (wide > 0.62 && luck.Next() < 0.55) Dab(sheet, across, x - 1, y + 1, 1);
            if (wide > 0.95 && luck.Next() < 0.55) Dab(sheet, across, x + 1, y - 1, 1);
            last = (x, y);
        }
    }

    static void Dab(byte[] sheet, int across, int x, int y, int level)
    {
        ref byte at = ref sheet[Weave.Wrap(y, across) * across + Weave.Wrap(x, across)];
        if (at < level) at = (byte)level;
    }
}
