// What goes with the strokes of some swords (decision 0244; SwingPainter.cs is the hub): stars that stand on Starfall's trail; and the flames that stand up from the Fifth Ember (the owner, of three ways it might burn, 30 December 2026: "Fire 3"), upright on the
// screen whichever way it points, as a branch burns.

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
    static readonly (double Along, int Ahead)[] stand = [(9, 0), (14, 5), (19, 2), (24, 7), (28.5, 4), (32.5, 1)];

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
