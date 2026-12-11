// Objects: what is placed on the ground and stands there. Each is a small picture with hard edges, anchored
// at the middle of the south edge of its tile, which is its base line (engine guide §5.5).
//
// A torch's flame is drawn from the clock (engine guide §5.10): it has a few frames, and which one shows
// comes from the time and the torch's place, so a thousand torches flicker out of step and nothing is stored.

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static class ObjectArt
{
    public const int TorchFrames = 4;

    /// <summary>A standing torch: a stake with an iron cup. Its flame is its glow picture.</summary>
    public static Picture Torch(int frame)
    {
        Rgba[] f = Palette.Flame, w = Palette.Wood, m = Palette.Metal;
        var pal = new Pal
        {
            { 'W', f[5] }, { 'Y', f[4] }, { 'y', f[3] }, { 'o', f[2] }, { 'r', f[1] },
            { 'b', w[1] }, { 'B', w[2] }, { 'l', w[3] }, { 'n', m[1] }, { 'm', m[2] }, { 'M', m[3] }, { 'G', m[4] },
        };
        string[][] flames =
        [
            ["...y...", "..yYy..", "..yWy..", ".oyWyo.", ".oYWYo.", ".royor.", "..rrr.."],
            ["..y....", "..yY...", "..yWy..", ".oyWYo.", ".oYWyo.", ".royor.", "..rrr.."],
            ["...y...", "...Yy..", "..yWy..", ".oYWyo.", ".oyWYo.", ".roYor.", "..rrr.."],
            ["....y..", "...Yy..", "..yWy..", ".oyWyo.", ".oYWYo.", ".royor.", "..rrr.."],
        ];
        string[] stand =
        [
            "mGMMMmn",
            ".mMMmn.",
            "..mMn..",
            "..bBl..",
            "..bBl..",
            "..bBl..",
            "..bBl..",
            "..bBl..",
            "..bBl..",
            ".bbBll.",
        ];
        string[] flame = flames[frame % TorchFrames];
        var colour = new PixelCanvas(7, flame.Length - 1 + stand.Length);
        Sprites.Stamp(colour, stand, pal, 0, flame.Length - 1);
        var glow = new PixelCanvas(colour.Width, colour.Height);
        Sprites.Stamp(colour, flame, pal, 0, 0);
        Sprites.Stamp(glow, flame, pal, 0, 0);
        return new Picture(colour, 3, colour.Height + 3, glow) { ShadowWidth = 9 };
    }

    /// <summary>A length of fence: a post and two rails that run on into the tiles either side. It is low.</summary>
    public static Picture Fence()
    {
        Rgba[] w = Palette.Wood;
        var pal = new Pal { { 'b', w[1] }, { 'B', w[2] }, { 'l', w[3] }, { 'L', w[4] }, { 'G', w[5] } };
        string[] rows =
        [
            "......bGLb......",
            "......bLlb......",
            "LLLLLLbLlbLLLLLL",
            "llllllbLlbllllll",
            "BBBBBBbBlbBBBBBB",
            "......bBlb......",
            "LLLLLLbLlbLLLLLL",
            "llllllbLlbllllll",
            "BBBBBBbBlbBBBBBB",
            "......bBlb......",
            "......bBBb......",
        ];
        PixelCanvas colour = Sprites.Sprite(rows, pal);
        return new Picture(colour, 8, colour.Height + 3);
    }

    /// <summary>The picture of an object by its kind. A torch is given its frame.</summary>
    public static Picture Paint(ushort kind, int frame) => kind switch
    {
        Tiles.Torch => Torch(frame),
        Tiles.Fence => Fence(),
        _ => throw new ArgumentException($"There is no picture for the object '{Tiles.Of(kind).Name}'."),
    };

    /// <summary>How many frames an object's picture has: one unless it moves by the clock.</summary>
    public static int Frames(ushort kind) => kind == Tiles.Torch ? TorchFrames : 1;
}
