// The stars out of Villads' staff (decision 0148): five points, yellow, in four turns of a wobble, large and small.

using Engine;
using Engine.Graphics;

namespace Game.Art;

public static class StarArt
{
    static readonly IReadOnlyDictionary<char, Rgba> tones = new Dictionary<char, Rgba> { ['d'] = Rgba.Hex("#b8742a"), ['y'] = Rgba.Hex("#f0b43c"), ['Y'] = Rgba.Hex("#ffd95a"), ['W'] = Rgba.Hex("#fffbd0") };

    public static PixelCanvas Of(bool large, int turn) => Sprites.Sprite(large ? Large(turn) : Small(turn), tones);

    static string[] Large(int turn) => (turn & 3) switch
    {
        0 => ["....WY....", "....WYy...", "...WWYy...", "WWWWWYYyyy", ".WWWYYYyd.", "..WYYYyd..", "..WYYyyd..", ".WYYydyyd.", ".Yyd..dyd.", ".yd....dd."],
        1 => ["......WY..", ".....WYy..", "WWW.WWYy..", ".WWWWYYyy.", "..WWYYYyyy", "..WYYYydd.", ".WYYYyd...", ".WYydyyd..", "WYyd.dyyd.", ".dd...dd.."],
        2 => ["....WY....", "...WWYy...", "...WYYy...", ".WWWYYYyy.", "WWWWYYYyyy", ".yYYYYyyd.", "..WYYyyd..", "..WYyyyd..", "..Yyddyd..", "..yd..dd.."],
        _ => ["..WY......", "..WYy.....", "..WYYy.WYY", ".WWYYYYYy.", "WWWYYYyy..", ".yyYYYyd..", "...WYYyyd.", "..WYydyyd.", ".WYyd.dyyd", "..dd...dd."],
    };

    static string[] Small(int turn) => (turn & 1) switch
    {
        0 => ["..W...", "..WY..", "WWYYyy", ".WYyd.", ".Yyyd.", ".y..d."],
        _ => ["...W..", "W.WY..", ".WYYyy", ".YYyd.", "WYdyy.", ".d..d."],
    };
}
