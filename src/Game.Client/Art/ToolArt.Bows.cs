// A bow in use, seen from its side (decision 0198): its string to the archer and its belly away, and the arrow on it. The wood hardly gives, its tips a pixel; the string does the stretching (the owner, 29 December 2026: "Looks like wood/bow stretches more than the string though! Have string
// stretch more and wood only a tiny bit"). Both are drawn pointing to the right and turned round the hand that holds the bow, sixteen ways, as every tool is (ToolArt.cs). How far behind that hand the string lies, at rest and drawn, is the measure the explorer's other hand is posed by
// (STRING and DRAWN in tools/mockups/explorer.py): change both.

using Engine.Graphics;
using Game.Content;
using Game.Sim;

namespace Game.Art;

public static partial class ToolArt
{
    /// <summary>How far behind the hand that holds a bow its string is held, laid on and drawn, in pixels.</summary>
    public const double StringRests = 5.4, StringDrawn = 11;

    // The bow with its string at rest, and drawn; the grip is 'y', the string 's'.
    static readonly string[] BowRests =
    [
        "llr.....",
        "s.pr....",
        "s..pr...",
        "s...pr..",
        "s...pr..",
        "s....pr.",
        "s....yy.",
        "s....yy.",
        "s....yo.",
        "s....pr.",
        "s...pr..",
        "s...pr..",
        "s..pr...",
        "s.pr....",
        "llr.....",
    ];
    static readonly string[] BowDrawn =
    [
        ".....llr.....",
        "....s..pr....",
        "...s....pr...",
        "...s.....pr..",
        "..s......pr..",
        ".s........pr.",
        ".s........yy.",
        "s.........yy.",
        ".s........yo.",
        ".s........pr.",
        "..s......pr..",
        "...s.....pr..",
        "...s....pr...",
        "....s..pr....",
        ".....llr.....",
    ];

    // A goblin's, out of whatever branch there was (decision 0284): no two of its bends are alike, and a twig has been left on it, 't'.
    static readonly string[] CrookedRests =
    [
        "llr.....",
        "s.pr.t..",
        "s..prt..",
        "s..pr...",
        "s...pr..",
        "s...prr.",
        "s....yy.",
        "s....yy.",
        "s....yo.",
        "s....pr.",
        "s...prr.",
        "s..pr...",
        "s..pr...",
        "s.ppr...",
        "lllr....",
    ];
    static readonly string[] CrookedDrawn =
    [
        ".....llr.....",
        "....s..pr.t..",
        "...s....prt..",
        "...s....pr...",
        "..s......pr..",
        ".s.......prr.",
        ".s........yy.",
        "s.........yy.",
        ".s........yo.",
        ".s........pr.",
        "..s......prr.",
        "...s....pr...",
        "...s....pr...",
        "....s..ppr...",
        ".....lllr....",
    ];
    static Pal CrookedTones() => new() { { 'l', "#d2bd8a" }, { 'r', "#7a673e" }, { 'p', "#b39a5e" }, { 's', "#dcd6c4" }, { 'y', "#c0473f" }, { 'o', "#8e3431" }, { 't', "#8a7646" } };

    // A short one, its tips of copper; and one of bone, as thick as it takes to be a bow (decision 0285).
    static readonly string[] ShortRests = ["........", "........", "llr.....", "s.ppr...", "s...pr..", "s...ppr.", "s....yy.", "s....yy.", "s....yo.", "s...ppr.", "s...pr..", "s.ppr...", "llr.....", "........", "........"];
    static readonly string[] ShortDrawn =
    [
        ".............", ".............", ".....llr.....", "....s..ppr...", "..s......pr..", ".s.......ppr.", ".s........yy.", "s.........yy.", ".s........yo.", ".s.......ppr.", "..s......pr..", "....s..ppr...", ".....llr.....", ".............", ".............",
    ];
    static Pal ShortTones() => new() { { 'l', "#f4a878" }, { 'r', "#7a4028" }, { 'p', "#b8643c" }, { 's', "#e8e0cc" }, { 'y', "#dc8c54" }, { 'o', "#964f30" } };
    static readonly string[] BoneRests = ["llr.....", "slpr....", "s.ppr...", "s..ppr..", "s..ppr..", "s...ppr.", "s....yy.", "s....yy.", "s....yo.", "s...ppr.", "s..ppr..", "s..ppr..", "s.ppr...", "slpr....", "llr....."];
    static readonly string[] BoneDrawn =
    [
        ".....llr.....", "....slppr....", "...s...ppr...", "...s....ppr..", "..s.....ppr..", ".s.......ppr.", ".s........yy.", "s.........yy.", ".s........yo.", ".s.......ppr.", "..s.....ppr..", "...s....ppr..", "...s...ppr...", "....slppr....", ".....llr.....",
    ];
    static Pal BoneTones() => new() { { 'l', "#fff8e6" }, { 'r', "#9a8c72" }, { 'p', "#dccdaa" }, { 's', "#f6f2e6" }, { 'y', "#8c5a3c" }, { 'o', "#5e3c2a" } };

    // The pixel in the hand, and the row the arrow lies on.
    const double RestsX = 6, DrawnX = 11, BowY = 7.5;
    const int ArrowRow = 6;

    // An arrow, from its feathers to its point.
    static readonly string[] ArrowRows =
    [
        "ff.......h..",
        ".wwwwwwwwwhh",
        "ff.......h..",
    ];

    // What an arrow is of: its feathers and its shaft, and the head by the bow it is shot with.
    // (Of bone all of it is bone: decision 0256.)
    static Pal ArrowTones(int metal) => new() { { 'f', metal is OfBone or OfIce ? "#8fb0d8" : "#efe6d2" }, { 'w', metal == OfBone ? "#eedfbc" : "#c4935a" }, { 'h', metal switch { 0 => "#ec8d4c", 1 => "#f0cf72", 2 => "#aab0c2", 3 => "#d4f0ff", OfBone => "#fffaea", OfIce => "#8fe0ff", _ => "#dcdde8" } } };

    /// <summary>What an arrow of bone, and a bone archer's rib, is of, among the metals.</summary>
    public const int OfBone = 4;

    /// <summary>And what one with cold at its tip is of (decision 0282).</summary>
    public const int OfIce = 5;

    static int MetalOf(ushort bow) => Items.ArmOf(bow) is (_, var metal) ? (int)metal : -1;

    /// <summary>A bow in a hand, pointing a way, with its string as it is just then. The pixel in the hand is the picture's Middle.</summary>
    public static PixelCanvas Bow(ushort item, int way, BowString is_)
    {
        bool drawn = is_ == BowString.Drawn;
        string[] rows = item == Items.CrookedBow ? drawn ? CrookedDrawn : CrookedRests : item == Items.ShortBow ? drawn ? ShortDrawn : ShortRests : item == Items.BoneBow ? drawn ? BoneDrawn : BoneRests : drawn ? BowDrawn : BowRests;
        double handX = drawn ? DrawnX : RestsX;
        // Room to the right for the arrow, which reaches past the hand.
        var plain = new PixelCanvas(20, rows.Length);
        plain.DrawImage(Sprites.Sprite(rows, TonesOf(item)), 0, 0);
        // Just let go its middle is a pixel past where it rests.
        if (is_ == BowString.Loosed)
            for (int y = 4; y <= 10; y++)
            {
                plain.SetPixel(1, y, plain.GetPixel(0, y));
                plain.SetPixel(0, y, default);
            }
        if (is_ is BowString.Nocked or BowString.Drawn) plain.DrawImage(Sprites.Sprite(ArrowRows, ArrowTones(MetalOf(item))), 0, ArrowRow);
        return Round(plain, handX, BowY, BowPoints, way);
    }

    /// <summary>Which of the sixteen ways somebody points a bow who looks some way, at one of the five that are to that side (FigurePose.Nock, Aim).</summary>
    public static int BowWay(Heading heading, int place) => (heading switch { Heading.East => 0, Heading.South => 4, Heading.West => 8, _ => 12 } + place - BowPlaces / 2 + Ways) % Ways;

    /// <summary>How many of the ways are to a side.</summary>
    public const int BowPlaces = 5;

    /// <summary>Where the other hand is, at the string, from the one that holds the bow, in one of the poses of shooting; null in any other.</summary>
    public static (double X, double Y)? StringHand(Heading heading, FigurePose pose)
    {
        if (pose is < FigurePose.Nock or > FigurePose.Aim4) return null;
        double turn = BowWay(heading, (pose - FigurePose.Nock) % BowPlaces) * 2 * Math.PI / Ways, back = pose < FigurePose.Aim ? StringRests : StringDrawn;
        return (-back * Math.Cos(turn), -back * Math.Sin(turn));
    }

    /// <summary>An arrow in flight, pointing one of the sixteen ways, about its own middle.</summary>
    public static PixelCanvas Arrow(int metal, int way) => Round(Sprites.Sprite(ArrowRows, ArrowTones(metal)), ArrowRows[0].Length / 2.0, 1.5, BowPoints, way, ArrowSide);

    /// <summary>The side of an arrow's picture; it is about its middle pixel.</summary>
    public const int ArrowSide = 15;
}
