// The pictures of what is thrown and shot of the rare things creatures leave (decision 0284), to the right and to the left, or turned round as they fly; and the embers that go round somebody. Made once, when the first of them is asked for (ArtLibrary.Rares).

using Engine.Graphics;

namespace Game.Art;

public sealed class RareArt
{
    /// <summary>What points where it flies: to the right, and to the left; the rest of the way it is turned as it is drawn (Mover.Turn).</summary>
    public PixelCanvas[] Dart { get; } = Both(ItemArt.RavenDart());
    public PixelCanvas[] Icicle { get; } = Both(ItemArt.Icicle());
    public PixelCanvas[] Spear { get; } = Both(ItemArt.EelSpearOut());
    public PixelCanvas[] Needle { get; } = Both(ItemArt.NeedleOut());
    public PixelCanvas[] Bolt { get; } = Both(ItemArt.BoneBolt());

    /// <summary>What turns over as it flies, eight pictures of one time round: a hatchet; petals, two of them by turns; and a flask of each of the six brews, one after the other (Shots.Rares.cs).</summary>
    public PixelCanvas[] Hatchet { get; } = Turning(ItemArt.IceHatchet(), 23);
    public PixelCanvas[] Petals { get; } = [.. Turning(ItemArt.PetalOne(), 11), .. Turning(ItemArt.PetalTwo(), 11)];
    public PixelCanvas[][] Flasks { get; } =
    [
        Turning(ItemArt.Flask("#c8401c", "#f28a30", "#ffe07a"), 19), Turning(ItemArt.Flask("#3f86c8", "#86cdf4", "#e8faff"), 19), Turning(ItemArt.Flask("#5c3a9e", "#9468d8", "#d4b4ff"), 19),
        Turning(ItemArt.Flask("#3c7a3a", "#62b84a", "#b4f088"), 19), Turning(ItemArt.Flask("#40364e", "#786a90", "#d85ad0"), 19), Turning(ItemArt.Flask("#b0741c", "#eab83c", "#fff09a"), 19),
    ];

    /// <summary>A small anchor with its crown to each of the sixteen ways, its ring to whoever threw it; about its own middle.</summary>
    public PixelCanvas[] Anchor { get; } = [.. Enumerable.Range(0, ToolArt.Ways).Select(static way => ToolArt.Round(ItemArt.AnchorAndChain(), 7.51, 8.51, 4, way, 23))];

    static readonly string[][] bones = [["ab.ab", "bcccb", "b..bd"], ["ab", "bc", ".b", "bc", "ab"], [".ab.", "abcb", "bcdd", ".dd."]];

    /// <summary>Small bones off a club: two of them, and a piece of somebody's back.</summary>
    public PixelCanvas[] Bones { get; } = [.. bones.Select(static rows => Sprites.Sprite(rows, new Pal { { 'a', "#fff8e6" }, { 'b', "#efe0c0" }, { 'c', "#d8c4a0" }, { 'd', "#a8947e" } }))];

    static readonly string[][] shards = [[".aa...", "aabc..", "accbb.", ".bdcbe", "..bee."], ["..ab.", ".adcb", "aacbe", ".bee."], ["aab", "acb", ".be"], ["aaa.", "bdcb", ".bee"]];

    /// <summary>Pieces of a vase with gold in its seams; and the vase as it was.</summary>
    public PixelCanvas[] Shards { get; } = [.. shards.Select(static rows => Sprites.Sprite(rows, new Pal { { 'a', "#ffffff" }, { 'b', "#cfe0f6" }, { 'c', "#5f8fe0" }, { 'd', "#f2c94e" }, { 'e', "#8ba6cf" } }))];
    public PixelCanvas Vase { get; } = ItemArt.GluedVase();

    static readonly string[][] flames =
    [
        ["..a..", ".ab..", ".bbb.", "abccb", "bcddb", ".bcb."],
        ["...a.", ".bb..", ".bcb.", "bbccb", "bcddb", ".bcb."],
        [".a...", "..ba.", ".bbb.", "abccb", "bcddb", ".bcb."],
    ];

    /// <summary>An ember, burning in three pictures.</summary>
    public PixelCanvas[] Ember { get; } = [.. flames.Select(static rows => Sprites.Sprite(rows, new Pal { { 'a', "#c8401c" }, { 'b', "#f07a28" }, { 'c', "#ffc04a" }, { 'd', "#fff2b0" } }))];

    static PixelCanvas[] Both(PixelCanvas right) => [right, Sprites.Mirrored(right)];

    static PixelCanvas[] Turning(PixelCanvas of, int side)
    {
        var all = new PixelCanvas[8];
        for (int k = 0; k < all.Length; k++) all[k] = ToolArt.Round(of, of.Width / 2.0 + 0.01, of.Height / 2.0 + 0.01, 0, 2 * k, side);
        return all;
    }

    static readonly Rgba[] stone = [Rgba.Hex("#4a4858"), Rgba.Hex("#62606e"), Rgba.Hex("#7e7c88"), Rgba.Hex("#9c9aa2"), Rgba.Hex("#bab8bc"), Rgba.Hex("#d6d4d4")];

    /// <summary>Somebody as a statue of themselves: what is light of them is light stone, and what is dark dark.</summary>
    public static PixelCanvas OfStone(PixelCanvas of)
    {
        var picture = new PixelCanvas(of.Width, of.Height);
        for (int y = 0; y < of.Height; y++)
            for (int x = 0; x < of.Width; x++)
                if (of.GetPixel(x, y) is { A: > 0 } tone) picture.SetPixel(x, y, stone[Math.Clamp((int)((0.299 * tone.R + 0.587 * tone.G + 0.114 * tone.B) / 255 * 7.2), 0, stone.Length - 1)]);
        return picture;
    }
}
