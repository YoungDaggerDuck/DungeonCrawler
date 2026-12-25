// The eyes of somebody who is under a table in the dark (decision 0149): that is all there is to see of them. They look straight out, to one side and the other, and shut.

using Engine;
using Engine.Graphics;

namespace Game.Art;

public static class EyesArt
{
    static readonly IReadOnlyDictionary<char, Rgba> tones = new Dictionary<char, Rgba> { ['w'] = Rgba.Hex("#fbf3e0"), ['g'] = Rgba.Hex("#c9b8a4"), ['p'] = Rgba.Hex("#3a2440"), ['s'] = Rgba.Hex("#6a4a44") };

    /// <summary>0 straight out, 1 to the left, 2 to the right, 3 shut.</summary>
    public static PixelCanvas Of(int looks) => Sprites.Sprite(looks switch
    {
        0 => ["ww.ww", "wp.pw", "gg.gg"],
        1 => ["ww.ww", "pw.pw", "gg.gg"],
        2 => ["ww.ww", "wp.wp", "gg.gg"],
        _ => [".....", "ss.ss", "....."],
    }, tones);
}
