// The pictures of what the arms for every way of fighting throw and shoot (decision 0285), to the right and to the left or turned round as they fly; bubbles, lights, and a whirl of sand, which are painted here. Made once, when the first of them is asked for (ArtLibrary.Arsenal).

using Engine.Graphics;

namespace Game.Art;

public sealed class ArsenalArt
{
    /// <summary>What points where it flies: to the right, and to the left; the rest of the way it is turned as it is drawn (Mover.Turn).</summary>
    public PixelCanvas[] GlassKnife { get; } = Both(ItemArt.GlassKnifeOne());
    public PixelCanvas[] IronBolt { get; } = Both(ItemArt.IronBoltOne());
    public PixelCanvas[] RepeaterBolt { get; } = Both(ItemArt.RepeaterBoltOne());
    public PixelCanvas[] Javelin { get; } = Both(ItemArt.SteelJavelinOne());
    public PixelCanvas[] SteelArrow { get; } = Both(ItemArt.SteelArrowOut());
    public PixelCanvas[] FireArrow { get; } = Both(ItemArt.FireArrowOut());
    public PixelCanvas[] FeatherArrow { get; } = Both(ItemArt.FeatherArrowOut());

    /// <summary>What turns over as it flies, eight pictures of one time round.</summary>
    public PixelCanvas[] SharpStone { get; } = Turning(ItemArt.SharpStoneOne(), 9);
    public PixelCanvas[] SlungStone { get; } = Turning(ItemArt.SlungStoneOne(), 11);
    public PixelCanvas[] IronStar { get; } = Turning(ItemArt.IronStarOne(), 11);
    public PixelCanvas[] Disc { get; } = Turning(ItemArt.LodestoneDiscOne(), 15);
    public PixelCanvas[] Glaive { get; } = Turning(ItemArt.SteelGlaiveOne(), 19);
    public PixelCanvas[] ThunderStone { get; } = Turning(ItemArt.ThunderStoneOne(), 9);

    /// <summary>One of the three weights of a bola.</summary>
    public PixelCanvas Weight { get; } = ItemArt.BolaBall();

    static readonly string[] light = ["..a..", ".aba.", "abcba", ".aba.", "..a.."], orb = ["..aaa..", ".abbba.", "abccbba", "abcbbba", "abbbbba", ".abbba.", "..aaa.."];

    /// <summary>A small light, large and small by turns.</summary>
    public PixelCanvas[] Light { get; } = [Sprites.Sprite(light, LightTones()), Sprites.Sprite([".a.", "aca", ".a."], LightTones())];
    static Pal LightTones() => new() { { 'a', "#8fd84c" }, { 'b', "#d8f870" }, { 'c', "#ffffff" } };

    /// <summary>The five colours out of an opal: red, blue, green, gold and violet, as Shots.Arsenal.cs has them.</summary>
    public PixelCanvas[] Opal { get; } = [.. Opals.Select(static t => Sprites.Sprite(orb, new Pal { { 'a', t[0] }, { 'b', t[1] }, { 'c', t[2] } }))];

    /// <summary>Their tones, from the rim inward.</summary>
    public static string[][] Opals => [["#c8384c", "#ff8a8a", "#fff0ec"], ["#3a78d0", "#8ad0ff", "#f0fbff"], ["#3a9c4c", "#8af09a", "#f0fff0"], ["#c8902c", "#ffe07a", "#fffbe8"], ["#7a3cc0", "#c89aff", "#f8f0ff"]];

    /// <summary>Bubbles of three sizes.</summary>
    public PixelCanvas[] Bubbles { get; } = [Bubble(3.6), Bubble(4.6), Bubble(5.6)];

    /// <summary>A whirl of sand, going round in eight pictures; it stands on the last row.</summary>
    public PixelCanvas[] Whirl { get; } = [.. Enumerable.Range(0, 8).Select(Whirled)];

    static PixelCanvas[] Both(PixelCanvas right) => [right, Sprites.Mirrored(right)];

    static PixelCanvas[] Turning(PixelCanvas of, int side)
    {
        var all = new PixelCanvas[8];
        for (int k = 0; k < all.Length; k++) all[k] = ToolArt.Round(of, of.Width / 2.0 + 0.01, of.Height / 2.0 + 0.01, 0, 2 * k, side);
        return all;
    }

    // A skin of light: bright where it faces the light, a second small gleam across from it, and nothing in the middle.
    static PixelCanvas Bubble(double r)
    {
        int side = (int)Math.Ceiling(2 * r) + 1;
        if (side % 2 == 0) side++;
        var picture = new PixelCanvas(side, side);
        double m = side / 2.0;
        for (int y = 0; y < side; y++)
            for (int x = 0; x < side; x++)
            {
                double dx = x + 0.5 - m, dy = y + 0.5 - m, far = Math.Sqrt(dx * dx + dy * dy), faces = far < 0.01 ? 0 : (-0.62 * dx - 0.78 * dy) / far;
                if (far <= r && far > r - 1.15) picture.SetPixel(x, y, Rgba.Hex(faces > 0.55 ? "#ffffff" : faces > -0.2 ? "#bfe9ff" : faces > -0.75 ? "#7fc4ec" : "#a9a4f4"));
                else if (far <= r - 1.15 && far > r - 2.3 && faces > 0.86) picture.SetPixel(x, y, Rgba.Hex("#eaf8ff"));
                else if (far <= r - 1.15 && far > r - 2.3 && faces < -0.93) picture.SetPixel(x, y, Rgba.Hex("#d6ccff"));
            }
        return picture;
    }

    // A funnel of sand: seven rounds of it one over another, each broader than the one under it and a little to a side, as it sways; each light toward the light and dark on its far side, with a short wall at its near edge, a streak of light that goes round it and a dark wake behind that. One looks a little into
    // the highest. (tools/mockups: tried by itself on sand and in a cave until it was seen on both.)
    static PixelCanvas Whirled(int frame)
    {
        const int Wide = 23, High = 26, Rounds = 7;
        string[] tones = ["#7d5a3a", "#a47a4c", "#c99b60", "#e3c080", "#f6e0a8", "#fff6d6"];
        var picture = new PixelCanvas(Wide, High);
        for (int k = 0; k < Rounds; k++)
        {
            double up = k / (Rounds - 1.0), rx = 1.6 + 7.4 * Math.Pow(up, 1.15), ry = Math.Max(1.1, rx * 0.34), cy = High - 2.2 - (High - 7.4) * up, cx = Wide / 2.0 + (1.5 - 0.7 * up) * Math.Sin(k * 1.15 + frame * Math.PI / 4);
            for (int y = 0; y < High; y++)
                for (int x = 0; x < Wide; x++)
                {
                    double u = (x + 0.5 - cx) / rx, v = (y + 0.5 - cy) / ry, above = (y - 0.5 - cy) / ry;
                    double tone;
                    if (u * u + v * v <= 1)
                    {
                        tone = 3.3 - 1.9 * Math.Max(0, u - 0.05) - 2 * Math.Max(0, -u - 0.7);
                        double streak = Math.Atan2(v, u) / (2 * Math.PI) - frame / 8.0 + k * 0.31;
                        streak -= Math.Floor(streak);
                        tone += v <= -0.15 ? -1.1 : streak < 0.16 ? 1.5 : streak > 0.84 ? -0.9 : 0;
                        if (k == Rounds - 1 && u * u / 0.5476 + (v + 0.05) * (v + 0.05) / 0.3844 < 1) tone = 0.5 + 0.66 * (u + 1);
                    }
                    else if (Math.Abs(u) <= 1 && above > 0 && u * u + above * above <= 1) tone = 1.6 - 1.2 * Math.Max(0, u);
                    else continue;
                    picture.SetPixel(x, y, Rgba.Hex(tones[Math.Clamp((int)Math.Round(tone), 0, tones.Length - 1)]));
                }
        }
        return picture;
    }
}
