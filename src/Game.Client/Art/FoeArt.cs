// What the enemies of the wide world let fly that is no arrow (decision 0256): a hexer's light, cold and round, that flickers as it goes. Its trail is the scene's (Scene.Foes.cs).

using Engine.Graphics;

namespace Game.Art;

public static class FoeArt
{
    /// <summary>How many pictures of it there are.</summary>
    public const int HexFrames = 3;

    static readonly string[][] hexRows =
    [
        ["...tt....", "..tTTt...", ".tTgGTt..", "tTgGWGTt.", "tTGWWGgTt", ".tTGGgTt.", "..tTTTt..", "...ttt..."],
        ["....tt...", "...tTTt..", "..tTGgTt.", ".tTGWGgTt", "tTgGWWGTt", ".tTgGGTt.", "..tTTTt..", "...ttt..."],
        ["...ttt...", "..tTTTt..", ".tTgGgTt.", "tTgGWGgTt", "tTGWWGgTt", ".tTgGgTt.", "..tTTt...", "...tt...."],
    ];

    /// <summary>A small flame on somebody who burns: how many pictures of it there are, and one of them, from its foot up.</summary>
    public const int LickFrames = 3;

    static readonly string[][] lickRows =
    [
        ["..r..", "..rr.", ".ror.", "rroor", "royor", "ryYyr", ".rYr."],
        ["...r.", ".r.r.", ".rrr.", ".roor", "rroor", "royYr", ".ryr."],
        [".r...", ".rr..", ".rorr", "rooor", "royor", "rYyr.", ".rYr."],
    ];

    public static Picture Lick(int frame)
    {
        PixelCanvas flame = Sprites.Sprite(lickRows[frame], new Pal { { 'r', "#e0601e" }, { 'o', "#ff8a2c" }, { 'y', "#ffc65a" }, { 'Y', "#fff0a8" } });
        return new Picture(flame, flame.Width / 2, flame.Height, flame);
    }

    /// <summary>One of its three pictures, about its middle; all of it shines.</summary>
    public static Picture Hex(int frame)
    {
        PixelCanvas light = Sprites.Sprite(hexRows[frame], new Pal { { 't', "#14787c" }, { 'T', "#26a8a2" }, { 'g', "#58d4c4" }, { 'G', "#a0f0de" }, { 'W', "#ffffff" } });
        return new Picture(light, light.Width / 2, light.Height / 2, light) { ShadowWidth = 6 };
    }
}
