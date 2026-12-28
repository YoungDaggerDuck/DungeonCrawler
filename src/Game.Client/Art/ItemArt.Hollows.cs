// What the hollows of the harder rock give (milestone 25, Game.Content's Items.Hollows.cs), as it lies in the bag. What stands or lies in the world has its own picture there (ObjectArt.Hollows.cs) and shows one of its designs here; pearls, gems, an opal and a rolled
// frond are drawn for the bag. ItemArt.cs is the hub.

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ItemArt
{
    static PixelCanvas? OfHollows(ushort item)
    {
        if (item == Items.CavePearl) return Toned(PearlRows, Pearly);
        if (item == Items.Dewleaf) return Shown(RimDrawings.Dewleaf[2]);
        if (item == Items.Cupleaf) return Shown(RimDrawings.Cupleaf[1]);
        if (item == Items.CoralCup) return Shown(RimDrawings.Coral[1]);
        if (item == Items.Curlfern) return Toned(CurlRows, Rolled);
        if (item == Items.StoneShell) return Shown(SlateDrawings.Shells[1]);
        if (item == Items.OpalShell) return Shown(SlateDrawings.Opals[3]);
        if (item == Items.StonePrint) return PrintIcon();
        if (item == Items.GreatFossil) return Shown(SlateDrawings.Great[0]);
        if (item == Items.Stonewood) return Shown(SlateDrawings.Lengths[4]);
        if (item == Items.Opal) return Toned(OpalRows, Opaline);
        if (item == Items.StonewoodFloor) return BuiltIcons.Floor(Tiles.StonewoodFloor);
        if (item == Items.StonewoodWall) return BuiltIcons.Wall(Tiles.StonewoodWall);
        if (Of(item, Items.CrystalFirst) is { } crystal) return Shown((crystal switch { 0 => GemDrawings.SmallRose, 1 => GemDrawings.SmallViolet, 2 => GemDrawings.SmallAqua, _ => GemDrawings.SmallGold })[2]);
        if (Of(item, Items.GemFirst) is { } gem) return Toned(GemRows, gem switch { 0 => Rosy, 1 => Violet, 2 => Watery, _ => Golden });
        if (Of(item, Items.StoneFlowerFirst) is { } flower) return Shown((flower switch { 0 => GemDrawings.FlowerRose, 1 => GemDrawings.FlowerViolet, 2 => GemDrawings.FlowerAqua, _ => GemDrawings.FlowerGold })[1]);
        return null;
    }

    static int? Of(ushort item, ushort first) => item >= first && item < first + Hues.Count ? item - first : null;

    // A thing as it is in the world, no larger than a slot shows: what is over that of its foot is left out.
    static PixelCanvas Shown(Drawing drawn)
    {
        PixelCanvas whole = drawn.Colour();
        if (whole.Height <= Widest && whole.Width <= Widest) return whole;
        int wide = Math.Min(whole.Width, Widest), high = Math.Min(whole.Height, Widest), left = (whole.Width - wide) / 2, top = (whole.Height - high) / 2;
        var icon = new PixelCanvas(wide, high);
        icon.DrawImage(whole, -left, -top);
        return icon;
    }

    const int Widest = 18;

    // Rows of digits, each a tone of a row of them.
    static PixelCanvas Toned(string[] rows, string tones)
    {
        Rgba[] row = [.. tones.Split(' ').Select(Rgba.Hex)];
        var icon = new PixelCanvas(rows[0].Length, rows.Length);
        for (int y = 0; y < rows.Length; y++)
            for (int x = 0; x < rows[y].Length; x++)
                if (rows[y][x] is not '.' and var c) icon.SetPixel(x, y, row[c - '0']);
        return icon;
    }

    const string Pearly = "#4f7480 #86a9ac #c0d9d2 #ecf7ec #ffffff", Rolled = "#57202c #83323a #b5523f #de8350 #f7b878 #28566f #62a3a8 #9fcec5";
    const string Rosy = "#5a1a44 #86265c #b43c74 #dc628c #f492a6 #ffc4c4 #fff0e6", Violet = "#331c5c #4c2b85 #6d44b0 #9468d4 #b993ee #dcc2ff #f8efff", Watery = "#0f3a5a #145a7e #1f86a4 #3fb4c2 #7cdcd8 #b8f6ea #f2fffa", Golden = "#6a2a12 #96461a #c46c22 #ea9a36 #fcc65c #ffe69a #fffbe0";
    const string Opaline = "#28508f #3585b0 #5fbcc0 #a4e4cc #7a68c8 #b092de #e4b8e0 #ffffff";

    static readonly string[] PearlRows = ["..2233..", ".233432.", "23344332", "23433332", "22333322", "12233221", ".112221.", "..0110.."];

    static readonly string[] GemRows =
    [
        "...445566...",
        "..34455666..",
        ".3344556655.",
        "333333444444",
        "112223334433",
        ".1122233443.",
        "..11223334..",
        "...112233...",
        "....1122....",
        ".....11.....",
    ];

    static readonly string[] OpalRows =
    [
        ".......22.",
        ".....2233.",
        "...112337.",
        "..4412333.",
        ".44556331.",
        ".4556621..",
        "04455621..",
        "0044521...",
        ".00441....",
        "00........",
        "0.........",
    ];

    static readonly string[] CurlRows =
    [
        "...3333.....",
        "..322223....",
        ".32.44.23...",
        ".32.4223....",
        ".32..33.....",
        "..322.......",
        "...321..6...",
        "...321.676..",
        ".6.321676...",
        "6765321.....",
        ".6765215....",
        "..5551155...",
    ];

    // A leaf of slate with a frond pressed in it.
    static PixelCanvas PrintIcon()
    {
        PixelCanvas icon = Toned(
        [
            "..444443333...",
            ".34333333333..",
            ".333533333332.",
            "4335333533332.",
            "3335335333332.",
            "33335533353332",
            "33533555333322",
            "3355553333332.",
            "33333555533322",
            ".3353533333332",
            ".3335333333322",
            ".333533333322.",
            "..2222222222..",
            "...1111111....",
        ], "#1b2333 #283347 #38465c #4d5f76 #697e93 #b6c8cf");
        return icon;
    }
}
