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

    /// <summary>A coal out of the tongs of a goblin of the ash, turning over as it flies: how many pictures of it there are, and one of them, about its middle.</summary>
    public const int CoalFrames = 4;

    static readonly string[][] coalRows =
    [
        [".kryk.", "kryYrk", "ryYyrk", "krryrk", ".kkkk."],
        [".kkrk.", "krryyk", "kryYyr", "kkryrk", ".kkkk."],
        [".kkkk.", "krrrrk", "kryYyk", "rryYyr", ".krrk."],
        [".kkkk.", "krryrk", "ryYyrk", "kyyrrk", ".krkk."],
    ];

    public static Picture Coal(int frame)
    {
        PixelCanvas coal = Sprites.Sprite(coalRows[frame], new Pal { { 'k', "#5a3430" }, { 'r', "#d8502c" }, { 'y', "#ff9a3c" }, { 'Y', "#fff0a8" } }), glow = Sprites.Sprite(coalRows[frame], new Pal { { 'r', "#d8502c" }, { 'y', "#ff9a3c" }, { 'Y', "#fff0a8" }, { 'k', "#00000000" } });
        return new Picture(coal, coal.Width / 2, coal.Height / 2, glow) { ShadowWidth = 5 };
    }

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
    public static Picture Hex(int frame, bool green = false)
    {
        // (A witch's is green.)
        PixelCanvas light = Sprites.Sprite(hexRows[frame], green ? new Pal { { 't', "#14784c" }, { 'T', "#28ac64" }, { 'g', "#5cda84" }, { 'G', "#b4f8bc" }, { 'W', "#ffffff" } } : new Pal { { 't', "#14787c" }, { 'T', "#26a8a2" }, { 'g', "#58d4c4" }, { 'G', "#a0f0de" }, { 'W', "#ffffff" } });
        return new Picture(light, light.Width / 2, light.Height / 2, light) { ShadowWidth = 6 };
    }
}
