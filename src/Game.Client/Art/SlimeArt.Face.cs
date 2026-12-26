// What is on a slime (SlimeArt.cs is the hub): what grows on its head, what is in its body, and its face. Eyes are tall and
// dark with one glint, which is lit; the ember's are two slanting flames, straight on its crust, and the bone slime's face is a
// skull in the jelly.

using Engine.Graphics;

namespace Game.Art;

public static partial class SlimeArt
{
    static readonly Rgba Eye = Rgba.Hex("#231a38"), Shine = Rgba.Hex("#ffffff");

    static readonly IReadOnlyDictionary<char, Rgba> SproutPal = new Pal { { 'r', "#2a6a34" }, { 's', "#4fa23c" }, { 't', "#9ad44c" }, { 'u', "#c8ec70" } };
    static readonly string[] Sprout = ["tt...uu", "tss.tss", ".tsssr.", "...s...", "...r..."];

    static readonly IReadOnlyDictionary<char, Rgba> FlowerPal = new Pal { { 'w', "#d8c4e6" }, { 'W', "#fffaff" }, { 'y', "#ffd95a" }, { 'Y', "#f0962c" }, { 's', "#3f9a4a" } };
    static readonly string[] Flower = ["..WW...", ".WWWW..", "WWyyWWw", "WWyYWWw", ".wWWww.", "..ws...", "...s..."];

    static readonly IReadOnlyDictionary<char, Rgba> SkullPal = new Pal { { 'k', "#2a1c44" }, { 'v', "#b9a6c8" }, { 'w', "#fff8ee" }, { 'R', "#ff5a7a" } };
    static readonly string[] Skull = ["..wwww..", ".wwwwwv.", "wwwwwwwv", "wkkwwkkv", "wkRwwRkv", "wwwkkwwv", ".vwwwwv.", ".w.w.wv."];
    static readonly string[] SkullOpen = ["..wwww..", ".wwwwwv.", "wwwwwwwv", "wkkwwkkv", "wkRwwRkv", "wwwkkwwv", ".vkkkkv.", ".vkkkkv.", ".wvwvwv."];
    static readonly string[] SkullLow = ["wwwwwwwv", "wkkwwkkv", "wkRwwRkv"];

    static readonly IReadOnlyDictionary<char, Rgba> FirePal = new Pal { { 'o', "#e0481c" }, { 'y', "#f98a26" }, { 'Y', "#ffd04a" }, { 'W', "#fff8c8" } };
    static readonly string[][] Flames =
    [
        ["...y....", "..yy.y..", ".yYy.yy.", ".yYYyYyo", "oYWYYWyo", ".oYWWYo."],
        ["..y..y..", "..yy.yy.", ".oYyyYy.", "oyYYYYyo", "oYWWYWYo", ".oYWWYo."],
        [".y...y..", ".yy.yy..", ".yYyYYy.", "oyYYYYyo", "oYYWWYYo", ".oYWWYo."],
    ];

    static readonly Rgba[] Molten = Tones("#c23c18", "#f47a22", "#ffc43e", "#fff3b0");

    // Where the ember's crust is cracked: from here to there, across and up from its middle.
    static readonly (double X0, double Y0, double X1, double Y1)[] Cracks =
    [
        (-0.05, 0.9, -0.3, 0.45), (-0.3, 0.45, -0.95, 0.2), (0.35, 0.8, 0.5, 0.42), (0.5, 0.42, 0.98, 0.2), (-0.7, -0.35, -0.95, -0.8),
        (-0.7, -0.35, -1.0, -0.2), (0.02, -0.5, -0.15, -1.0), (0.7, -0.4, 0.62, -1.0), (0.7, -0.4, 1.0, -0.25),
    ];

    sealed partial class Easel
    {
        // A picture in rows with its top left at a place; within the body alone, off its edge, if it is asked for.
        void Rows(string[] rows, IReadOnlyDictionary<char, Rgba> pal, int x0, int topRow, bool within = false, bool lit = false)
        {
            for (int j = 0; j < rows.Length; j++)
                for (int i = 0; i < rows[j].Length; i++)
                {
                    char ch = rows[j][i];
                    if (ch == '.') continue;
                    (int x, int v) = (x0 + i, topRow - j);
                    if (within && (!on.TryGetValue((x, v), out var p) || p.Edge)) continue;
                    At(x, v, pal[ch], lit || ch == 'R');
                }
        }

        public void PaintCarried()
        {
            int left = off > 0 ? 1 : 0;
            if (sort == Sort.Ember) PaintCracks();
            if (sort == Sort.Puddle && high > 6)
            {
                // Bubbles rising in it.
                for (int i = 0; i < 3; i++)
                {
                    int v = (int)((t * 0.35 + i * high / 3.0) % high), x = FloorDiv(new[] { -3, 2, 4 }[i] * wide, 18);
                    if (on.TryGetValue((x, v), out var p) && p.A < 0.8 && !p.Edge) At(x, v, tone[i == 0 ? 4 : 3]);
                }
            }
            if (sort is Sort.Moss or Sort.Petal && wide < 26)
            {
                (string[] rows, IReadOnlyDictionary<char, Rgba> pal) = sort == Sort.Moss ? (Sprout, SproutPal) : (Flower, FlowerPal);
                int sway = (t % 8) switch { 2 or 3 => 1, 6 or 7 => -1, _ => 0 };
                for (int j = 0; j < rows.Length; j++)
                    Rows([rows[j]], pal, headX - rows[j].Length / 2 + (j < rows.Length - 3 ? sway : 0) - left, top + rows.Length - 1 - j);
            }
            if (sort == Sort.Ember && high > 5) Rows(Flames[t % 3], FirePal, headX - 4, top + 4, lit: true);
        }

        static int FloorDiv(int a, int b) => (int)Math.Floor(a / (double)b);

        void PaintCracks()
        {
            int first = 1 + t / 2 % 2;
            foreach ((double x0, double y0, double x1, double y1) in Cracks)
                for (int k = 0; k <= 32; k++)
                {
                    double a = x0 + (x1 - x0) * k / 32, b = y0 + (y1 - y0) * k / 32;
                    (int x, int v) = ((int)Math.Floor(a * half + (off > 0 ? 0 : 0.5)), (int)((b / 2 + 0.5) * high));
                    if (on.TryGetValue((x, v), out var p)) At(x, v, p.Edge ? Molten[0] : Molten[first + ((k + t) % 9 > 2 ? 0 : 1)], lit: true);
                }
        }

        public void PaintFace()
        {
            if (facing == Facing.Back || mood == SlimeMood.None) return;
            bool turned = facing == Facing.Side;
            int middle = head is { } h ? (int)Math.Round(h.X) + 1 : headX + (turned ? (int)Math.Round(wide * 0.17) : 0) - (off > 0 ? 1 : 0);
            int level = head is { } at ? (int)Math.Round(at.V + (leap == SlimePose.Fall ? -0.6 : 0.3)) : (int)Math.Round(high * (foot == Foot.Drop ? 0.62 : 0.44));
            if (sort == Sort.Bone) PaintSkull(middle + (turned ? 1 : 0), level);
            else if (sort == Sort.Ember && mood != SlimeMood.Shut && high > 6) PaintFire(middle, level + 2, turned || head != null);
            else PaintEyes(middle, level, turned);
        }

        void PaintSkull(int x, int level)
        {
            string[] rows = mood == SlimeMood.Gape ? SkullOpen : Skull;
            if (mood == SlimeMood.Shut) rows = [.. rows.Select(r => r.Replace('R', 'k'))];
            if (high >= 9) Rows(rows, SkullPal, x - 3, Math.Min(top - 1, level + 5), within: true);
            else Rows(SkullLow, SkullPal, x - 3, Math.Min(top - 1, 3), within: true);
        }

        // Two slanting eyes of white fire, straight on its own crust: only the cracks that would touch them go.
        void PaintFire(int x, int from, bool turned)
        {
            (int X, string[] Rows)[] eyes = turned
                ? [(x - 2, ["W..", "WW.", ".Wy"]), (x + 2, [".W", "WW"])]
                : [(x - 4, ["W...", "WWW.", ".WWy"]), (x + 2, ["...W", ".WWW", "yWW."])];
            foreach ((int ex, string[] rows) in eyes)
                for (int j = -1; j <= rows.Length; j++)
                    for (int i = -1; i <= rows[0].Length; i++)
                    {
                        (int u, int v) = (ex + i, from - j);
                        if (!on.TryGetValue((u, v), out var p) || p.Edge || !Molten.Contains(colour.GetPixel(OX + u, OY - 1 - v))) continue;
                        At(u, v, tone[p.Tone < 5 ? p.Tone : 2]);
                    }
            foreach ((int ex, string[] rows) in eyes) Rows(rows, FirePal, ex, from, within: true, lit: true);
            if (mood == SlimeMood.Gape) Rows(["yYYy", "oYYo"], FirePal, x - 1, from - 4, within: true, lit: true);
        }

        void PaintEyes(int x, int level, bool turned)
        {
            bool small = wide < 15, low = small || head != null, angry = mood is SlimeMood.Angry or SlimeMood.Gape;
            int gap = head != null ? 1 : Math.Max(2, (int)Math.Round(wide * 0.17));
            if (turned && head == null) gap = Math.Max(2, gap - 1);
            if (mood == SlimeMood.Shut || high <= 6)
            {
                // Shut, or too flat for more: two short lines, and two pixels under them for a mouth.
                for (int side = -1; side <= 1; side += 2)
                {
                    int from = side < 0 ? x + 1 - gap - 2 : x + gap;
                    for (int i = 0; i < 3; i++) At(from + i, Math.Max(1, level), Eye);
                }
                if (high > 6) { At(x, level - 2, Eye); At(x + 1, level - 2, Eye); }
                return;
            }
            int tall = low ? 3 : 4, foot = level - 1 - (low ? 0 : 1) + (small ? 1 : 0);
            for (int side = -1; side <= 1; side += 2)
            {
                // The far one of a face turned aside is a pixel wide.
                int across = turned && side > 0 ? 1 : 2;
                int from = turned ? x + 2 * side : side < 0 ? x - gap : x + gap;
                for (int j = 0; j < tall; j++)
                    for (int i = 0; i < across; i++)
                    {
                        int inner = side < 0 ? i : 1 - i;
                        if (angry && j == tall - 1 && (inner == 1 || across == 1)) continue;
                        At(from + i, foot + j, Eye);
                    }
                if (across == 2) At(from + (!angry || side < 0 ? 0 : 1), foot + tall - 1, Shine, lit: true);
            }
            int mouth = foot - 1;
            if (mouth <= 0) return;
            if (mood == SlimeMood.Gape)
            {
                for (int j = 0; j < 3; j++)
                    for (int i = -1; i < 3; i++) At(x + i, mouth - j, Eye);
            }
            else if (!small)
            {
                At(x + (turned ? 1 : 0), mouth, tone[0]);
                At(x + 1, mouth, tone[0]);
            }
        }
    }
}
