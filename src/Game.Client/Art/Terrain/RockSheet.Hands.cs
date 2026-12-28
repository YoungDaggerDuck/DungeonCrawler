// The sheets of the rocks that are painted as one rock (the hub is RockSheet.cs), number by number as the mock-ups have them that the owner chose from (tools/mockups/deepwall.py: `cracked`, `sandstone`; marblecaves.py: `wall`). Each says of a place how much
// lighter or darker the rock is there, in tones, and what else is told of it; what is top and what front, and where the rock ends, is no part of it.

namespace Game.Art.Terrain;

public sealed partial class RockSheet
{
    Told[] Paint() => Hand switch
    {
        RockHand.Cracked => PaintCracked(),
        RockHand.Banded => PaintBanded(crack: 1.55, lip: 0.75),
        _ => PaintShards(),
    };

    // A place moved a little, so that an edge between two pieces is not quite straight.
    (double X, double Y) Moved(double x, double y, double by, int salt)
    {
        Weave w = Woven;
        return (x + by * w.Bit(x, y, 9, salt) + 0.45 * by * w.Bit(x, y, 4, salt + 1), y + by * w.Bit(x, y, 9, salt + 2) + 0.45 * by * w.Bit(x, y, 4, salt + 3));
    }

    // A joint or a crack, drawn as one is: a pixel of dark, and on the side that looks to the light a pixel of light beside it.
    static double Seam(double t, double edge, double lit, bool open, double deep, double lip = 1.15, double wide = 0.72)
    {
        if (!open) return t;
        if (edge < wide) return Math.Min(t, 0.3) - deep;
        return edge < wide + 1.05 && lit > 0.08 ? Math.Max(t, 0) + lip + 0.25 : t;
    }

    static double Lit(double wayX, double wayY) => -(0.6 * wayX + 0.8 * wayY);

    // The way a place of a piece faces: aslant as the piece lies, by two numbers of its own, `lies` at the most; and within `broad` pixels of its edge down toward the next piece, `falls` at the most.
    static (double East, double South) Faces(in Piece p, double lies, double broad, double falls, double wayX, double wayY, double edge)
    {
        double down = edge < broad ? falls * (1 - edge / broad) : 0;
        return (2 * lies * (Piece.Number(p.Own, 11) - 0.5) + down * wayX, 1.4 * lies * (Piece.Number(p.Own, 12) - 0.5) + down * wayY);
    }

    static sbyte Part(double way) => (sbyte)Math.Clamp((int)Math.Round(way * 100), -100, 100);

    static Told[] Each(Func<int, int, Told> told)
    {
        var sheet = new Told[Across * Across];
        Parallel.For(0, Across, y =>
        {
            for (int x = 0; x < Across; x++) sheet[y * Across + x] = told(x, y);
        });
        return sheet;
    }

    Told[] PaintCracked()
    {
        Weave w = Woven;
        PieceField great = PieceField.Upright(w, 101, 27, 0.95, 1.08), small = PieceField.Upright(w, 121, 9, 0.9), hewn = PieceField.Upright(w, 141, 12, 0.95, 1.25);
        return Each((x, y) =>
        {
            (double gx, double gy) = Moved(x, y, 3.0, 106);
            Piece p = great.At(gx, gy);
            bool open = p.Pair() < 0.86;
            double near = 1 - Math.Clamp(p.Edge / (3 + 7 * w.Field(x, y, 19, 117)), 0, 1), t = 0.55 * (p.Own - 0.5) + 0.35 * w.Bit(x, y, 18, 112), own = p.Own, along = p.U, splitE = 0, splitS = 0;
            if (near > 0.02 && open && w.Field(x, y, 21, 118) > 0.46)
            {
                (double sx, double sy) = Moved(x, y, 1.0, 126);
                Piece s = small.At(sx, sy);
                t = Seam(t + 1.5 * (s.Own - 0.5), s.Edge, Lit(s.DirX, s.DirY), s.Pair() < 0.80, 1.7, 0.85, 0.6);
                (own, along) = (s.Own, s.U);
                (splitE, splitS) = Faces(s, 0.42, 1.6, 0.4, s.DirX, s.DirY, s.Edge);
            }
            else
            {
                // A great plate is not smooth: it broke along flats, each a little aslant, with no line between them.
                (double hx, double hy) = Moved(x, y, 1.4, 146);
                Piece h = hewn.At(hx, hy);
                t += 0.9 * (Piece.Number(h.Own, 2) - 0.5) + (h.Edge < 0.7 && Lit(h.DirX, h.DirY) > 0.35 && h.Pair() < 0.5 ? 0.5 : 0);
                (splitE, splitS) = Faces(h, 0.34, 1, 0, 0, 0, 9);
            }
            t = Seam(t, p.Edge, Lit(p.DirX, p.DirY), open, 1.85);
            double k = Piece.Number(p.Own, 1);
            (double e, double s2) = Faces(p, 0.20, 3.4, open ? 0.62 : 0.25, p.DirX, p.DirY, p.Edge);
            return new Told((float)t, (byte)(k < 0.55 ? 0 : k < 0.82 ? 1 : 2), (float)own, p.Edge < 0.72 && open, (float)along, Part(e + splitE), Part(s2 + splitS));
        });
    }

    Told[] PaintBanded(double crack, double lip)
    {
        // The bands: nine of them to the east and thirty-six down come round again as one goes a sheet's breadth, so that the sheet fits itself.
        const int east = 9, down = 36;
        const double broad = 5.0, stepX = broad * east / Across, stepY = broad * down / Across;
        Weave w = Woven;
        PieceField pieces = PieceField.Upright(w, 201, 30, 0.92);
        var told = new Piece[Across * Across];
        var way = new double[Across * Across];
        Parallel.For(0, Across, y =>
        {
            for (int x = 0; x < Across; x++)
            {
                (double mx, double my) = Moved(x, y, 2.2, 206);
                Piece p = told[y * Across + x] = pieces.At(mx, my);
                way[y * Across + x] = y * stepY + x * stepX + 7.4 * 2 * (w.Field(x, y, 34, 34 / 1.2, 211) - 0.5) + 1.1 * w.Bit(x, y, 12, 212) + 5.2 * (p.Own - 0.5);
            }
        });
        double Way(int x, int y)
        {
            int wx = Weave.Wrap(x, Across), wy = Weave.Wrap(y, Across);
            return way[wy * Across + wx] + (x - wx) * stepX + (y - wy) * stepY;
        }
        ReadOnlySpan<(double At, double Tone, int K, double Share)> lines = [(0.0, 1.5, 1, 0.9), (1.05, -0.9, 2, 0.6), (2.0, 0.95, 3, 0.7), (3.0, -0.9, 4, 0.5), (3.9, 0.9, 5, 0.55)];
        (double At, double Tone, int K, double Share)[] thin = lines.ToArray();
        return Each((x, y) =>
        {
            Piece p = told[y * Across + x];
            double here = way[y * Across + x], sx = (Way(x + 1, y) - Way(x - 1, y)) / 2, sy = (Way(x, y + 1) - Way(x, y - 1)) / 2, steep = Math.Sqrt(sx * sx + sy * sy) + 0.06, a = here - broad * Math.Floor(here / broad);
            int band = Weave.Wrap((int)Math.Floor(here / broad), east);
            double t = 1.7 * (Engine.Hash.Hash2(band, 3, Salt + 213) - 0.5);
            foreach ((double at, double tone, int k, double share) in thin)
                if (Math.Abs(a - at - 0.55 * steep) < 0.52 * steep && Engine.Hash.Hash2(band, k, Salt + 214) < share) t += tone;
            bool open = p.Pair() < 0.62;
            t = Seam(t, p.Edge, Lit(p.DirX, p.DirY), open, crack, lip, 0.66);
            double q = Engine.Hash.Hash2(band, 7, Salt + 215);
            // Each band is a layer that wind has rounded: its upper side looks up, its lower down.
            double bent = 0.34 * Math.Cos(2 * Math.PI * a / broad);
            (double e, double s) = Faces(p, 0.16, 2.6, open ? 0.55 : 0.2, p.DirX, p.DirY, p.Edge);
            return new Told((float)t, (byte)(q < 0.40 ? 0 : q < 0.74 ? 1 : 2), (float)p.Own, p.Edge < 0.66 && open, (float)p.U, Part(e - bent * sx / steep), Part(s - bent * sy / steep));
        });
    }

    Told[] PaintShards()
    {
        Weave w = Woven;
        // Long shards that lie aslant: fourteen cells to the east and sixteen up, ten and twenty-three down.
        var shards = new PieceField(w, 301, 19.0, 0.92, 14, 10, -16, 23);
        byte[] veins = MarbleVeins.Draw(w, 351, fine: true);
        ReadOnlySpan<double> strength = [0, 0.55, 1.05, 1.7];
        double[] dark = strength.ToArray();
        return Each((x, y) =>
        {
            Piece p = shards.At(x, y);
            (double wayX, double wayY, double scale) = shards.OnSheet(p.DirX, p.DirY);
            double edge = p.Edge / scale, lit = Lit(wayX, wayY), t = Math.Round(2.9 * (Piece.Number(p.Own, 7) - 0.5)) * 0.62;
            if (edge > 1.0) t += (LightVeins ? 1 : -1) * dark[veins[y * Across + x]];
            if (edge < 0.95 && lit > 0.10) t = p.Pair() < 0.72 ? 2.7 : Math.Max(t, 0) + 1.0;
            else if (edge < 0.95 && lit < -0.10) t -= 1.15;
            (double e, double s) = Faces(p, 0.44, 1.2, 0.35, wayX, wayY, edge);
            return new Told((float)t, (byte)(Piece.Number(p.Own, 6) < 0.66 ? 0 : 1), (float)p.Own, false, (float)p.U, Part(e), Part(s));
        });
    }
}
