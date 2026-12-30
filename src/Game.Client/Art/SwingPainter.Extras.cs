// What goes with the arcs of some swords (decision 0244; SwingPainter.cs is the hub): stars that stand on Starfall's; the four stones of Old Stone's Tooth, which its light throws out along the way the blade points, the farthest of them last; and the flames that stand up from the Fifth Ember while it is held (the owner's choice of
// three ways it might burn, 30 December 2026: "Fire 3"), upright on the screen whichever way it points, as a branch burns.

using Engine.Graphics;

namespace Game.Art;

public sealed partial class SwingPainter
{
    static readonly uint White = Rgba.White.Packed, Gold = Rgba.Hex("#ffeeaa").Packed, OldGold = Rgba.Hex("#ffd678").Packed;

    // Where stars stand on an arc, in degrees from where one aims; more of them on one that goes all the way round.
    static readonly double[] starsAt = [-58, -14, 26, 66], starsRound = [-90, -40, 10, 60, 110, 160, 205];

    void Stars(int cx, int cy, double aim, int side, double tail, double head, double reach, double gone)
    {
        double[] all = head > 120 ? starsRound : starsAt;
        for (int k = 0; k < all.Length; k++)
        {
            if (all[k] <= tail + 6 || all[k] >= head - 2) continue;
            double r = reach - (k & 3) switch { 0 => 5, 1 => 2, 2 => 7, _ => 3 };
            (double sin, double cos) = Math.SinCos((aim + side * all[k]) * Math.PI / 180);
            Star(cx + r * cos, cy + r * sin, (k & 1) == 1 && gone < 0.55 ? 2 : 1, (k & 1) == 1 ? Gold : White, (k & 1) == 1 ? OldGold : White);
        }
    }

    // A star of four points, so many pixels long each; a larger one is soft between them.
    void Star(double x, double y, int points, uint tone, uint soft)
    {
        (int mx, int my) = (Far + (int)Math.Round(x), Far + (int)Math.Round(y));
        for (int k = -points; k <= points; k++)
        {
            Dot(mx + k, my, tone);
            Dot(mx, my + k, tone);
        }
        if (points < 2) return;
        for (int dy = -1; dy <= 1; dy += 2)
            for (int dx = -1; dx <= 1; dx += 2) Dot(mx + dx, my + dy, soft);
    }

    // ---- stones on a line of light ----

    // How far out each is as it lies in the sword, and as far as it is thrown (the last as far as the blow reaches, but for three); their shapes, each a run of corners about its middle; and their tones, dark to light.
    static readonly double[] own = [16, 25, 33, 41], thrown = [18, 29, 39.5, 0];
    static readonly (double X, double Y)[][] rocks =
    [
        [(-4, -1.5), (-1.5, -4), (2.5, -3.6), (4.2, -0.6), (3.2, 3), (-0.6, 4.2), (-3.6, 2.4)], [(-3.4, -2.4), (0.4, -3.8), (3.6, -1.8), (3.4, 2), (0.2, 3.6), (-3.2, 2)],
        [(-3, -1.2), (-0.6, -3.2), (2.8, -2.2), (3, 1.6), (0, 3.1), (-2.6, 1.8)], [(-3.6, -1), (-1, -4.6), (2.2, -3), (3.4, 0.6), (1, 3.8), (-2.6, 2.6)],
    ];
    static readonly uint[] rockTones = [.. "3d3955 6d6890 9d98b8 d6d2e6 ffffff".Split(' ').Select(static t => Rgba.Hex("#" + t).Packed)];

    /// <summary>The four stones, along the way the blade points (`on`, in degrees from where one aims): `out_` is how far they have been thrown, from 0, as they lie in the sword, to 1; `lags` by how many degrees the last is behind the first.</summary>
    public void Stones(SwingLook look, double x, double y, double aim, int side, double on, double out_, double lags, double reach)
    {
        (double cx, double cy) = (Math.Round(x), Math.Round(y));
        Bounds(cx - reach - 6, cy - reach - 6, cx + reach + 6, cy + reach + 6);
        Span<(double X, double Y)> at = stackalloc (double, double)[5];
        (double sin, double cos) = Math.SinCos((aim + side * on) * Math.PI / 180);
        at[0] = (cx + 8 * cos, cy + 8 * sin);
        for (int k = 0; k < 4; k++)
        {
            double far = k == 3 ? reach - 3 : thrown[k], r = own[k] + (far - own[k]) * out_;
            (sin, cos) = Math.SinCos((aim + side * (on - lags * Math.Pow(k / 3.0, 1.3))) * Math.PI / 180);
            at[k + 1] = (cx + r * cos, cy + r * sin);
        }
        // The light they hang on: white, and mint beside it.
        for (int soft = 1; soft >= 0; soft--)
            for (int k = 0; k < 4; k++)
            {
                (double X, double Y) from = at[k], to = at[k + 1];
                int many = (int)Math.Max(Math.Abs(to.X - from.X), Math.Abs(to.Y - from.Y)) + 1;
                for (int q = 0; q <= many; q++)
                {
                    int px = Far + (int)Math.Floor(from.X + (to.X - from.X) * q / many), py = Far + (int)Math.Floor(from.Y + (to.Y - from.Y) * q / many);
                    if (soft == 0) Dot(px, py, look.Tones[4]);
                    else
                    {
                        Dot(px + 1, py, look.Tones[2]);
                        Dot(px - 1, py, look.Tones[2]);
                        Dot(px, py + 1, look.Tones[2]);
                        Dot(px, py - 1, look.Tones[2]);
                    }
                }
            }
        for (int k = 0; k < 4; k++) Stone(at[k + 1].X, at[k + 1].Y, k, (on * 1.4 + 70 * k) * Math.PI / 180);
        Settle(cy);
    }

    // One of the stones, turned as it flies; its light side stays above, and it has a rim of its own darkest tone.
    void Stone(double x, double y, int which, double turn)
    {
        const int Wide = 15;
        (double sin, double cos) = Math.SinCos(turn);
        (double X, double Y)[] shape = rocks[which];
        Span<(double X, double Y)> corners = stackalloc (double, double)[shape.Length];
        for (int k = 0; k < shape.Length; k++) corners[k] = (x + shape[k].X * cos - shape[k].Y * sin, y + shape[k].X * sin + shape[k].Y * cos);
        int left = (int)Math.Floor(x) - 7, top = (int)Math.Floor(y) - 7;
        Span<bool> full = stackalloc bool[Wide * Wide];
        for (int j = 0; j < Wide; j++)
            for (int i = 0; i < Wide; i++)
            {
                int many = 0;
                for (int k = 0; k < 16; k++) if (Within(corners, left + i + (k % 4 + 0.5) / 4, top + j + (k / 4 + 0.5) / 4)) many++;
                full[j * Wide + i] = many >= 8;
            }
        for (int j = 0; j < Wide; j++)
            for (int i = 0; i < Wide; i++)
            {
                bool here = full[j * Wide + i], rim = !here && (i > 0 && full[j * Wide + i - 1] || i + 1 < Wide && full[j * Wide + i + 1] || j > 0 && full[(j - 1) * Wide + i] || j + 1 < Wide && full[(j + 1) * Wide + i]);
                if (!here && !rim) continue;
                double lit = (left + i + 0.5 - x) * 0.5 + (top + j + 0.5 - y);
                Dot(Far + left + i, Far + top + j, rockTones[rim ? 0 : lit < -3.3 ? 4 : lit < -1.9 ? 3 : lit < 0.8 ? 2 : 1]);
            }
    }

    // Whether a place is in a shape that has no bay: on the same side of all its edges.
    static bool Within(ReadOnlySpan<(double X, double Y)> shape, double x, double y)
    {
        bool left = false, right = false;
        for (int k = 0; k < shape.Length; k++)
        {
            (double X, double Y) a = shape[k], b = shape[(k + 1) % shape.Length];
            double cross = (b.X - a.X) * (y - a.Y) - (b.Y - a.Y) * (x - a.X);
            if (cross > 0) left = true;
            if (cross < 0) right = true;
        }
        return !(left && right);
    }

    // ---- a blade that burns ----

    // How often a second a flame goes on to its next moment, and its eight moments: it grows, comes loose and goes out. Its foot is the middle of its last row.
    const double FlameRate = 14;
    static readonly string[][] flames =
    [
        ["..2..", ".232.", ".343."], ["..2..", ".23..", ".232.", "23432", ".343."], ["..1..", "..2..", ".22..", ".232.", "12332", "23432", ".343."], [".1...", ".12..", "..22.", ".232.", ".2332", "12332", "23432", ".343."],
        ["..1..", ".12..", ".22..", "..22.", ".232.", ".2332", ".1331", "..33.", ".343."], ["..1..", ".12..", ".232.", ".232.", "..2..", ".....", "..2..", ".232.", ".343."],
        [".1...", ".12..", "..2..", ".....", ".....", ".....", ".....", "..2..", ".333."], ["..1..", ".....", ".....", ".....", ".....", ".....", ".....", ".....", "..3.."],
    ];
    static readonly uint[] flameTones = [.. "8a1c22 cc3420 f4681e ffa030 ffd860 fff4bc".Split(' ').Select(static t => Rgba.Hex("#" + t).Packed)];

    // Where along the blade each stands, from the hand, and how far ahead of the first it is in its life.
    static readonly (double Along, int Ahead)[] stand = [(13, 0), (19, 5), (25, 2), (31, 7), (37, 4), (43, 1), (48, 6)];

    /// <summary>The flames that stand on a blade held there, which points so many degrees round, at a time in seconds. They are laid before the sword is, which hides their feet.</summary>
    public void Flames(double x, double y, double degrees, double clock)
    {
        (double sin, double cos) = Math.SinCos(degrees * Math.PI / 180);
        int now = (int)Math.Floor(clock * FlameRate);
        Span<uint> blade = Blade.Edit(), glow = BladeGlow.Edit();
        for (int k = 0; k < stand.Length; k++)
        {
            (double along, int ahead) = stand[k];
            string[] rows = flames[((now + ahead) % flames.Length + flames.Length) % flames.Length];
            bool turned = (k & 1) == 1;
            double aside = turned ? 1.6 : -1.6;
            int left = Far + (int)Math.Round(Math.Round(x) + along * cos - sin * aside * 1.7) - 2, top = Far + (int)Math.Round(Math.Round(y) + along * sin - Math.Abs(cos) * 1.2 + cos * aside * 0.3) - rows.Length + 1;
            for (int j = 0; j < rows.Length; j++)
                for (int i = 0; i < 5; i++)
                {
                    char letter = rows[j][turned ? 4 - i : i];
                    (int px, int py) = (left + i, top + j);
                    if (letter == '.' || px < 0 || py < 0 || px >= Side || py >= Side || InRock(px, py)) continue;
                    blade[py * Side + px] = glow[py * Side + px] = flameTones[letter - '0'];
                }
        }
    }
}
