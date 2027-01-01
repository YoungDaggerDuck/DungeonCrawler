// What belongs to the wraiths and is drawn apart from them (decision 0274): a cold flame on the floor and a ball of it in the air, an icicle that flies, and the small moths a moth cloak is made of. Each is few pixels in few tones, a picture or four of it, made once.

using Engine;
using Engine.Graphics;

namespace Game.Art;

public sealed class HauntArt
{
    /// <summary>How many pictures a flame has, and a ball of it; and a moth.</summary>
    public const int FlameFrames = 4, BallFrames = 4, MothFrames = 3;

    static readonly string[][] flames =
    [
        ["...b....", "...b....", "..bc....", "..bcb...", ".bbwcb..", ".bcwwcb.", "abcwwcba", "abbccbba", ".aabbaa."],
        ["....b...", "...bb...", "...cb...", "..bcb.b.", ".bcwcbb.", ".bcwwcb.", "abcwwcba", "abbccbba", ".aabbaa."],
        ["........", "....b...", ".b..cb..", ".b.bcb..", ".bbcwcb.", "bbcwwcb.", "abcwwcba", "abbccbba", ".aabbaa."],
        ["..b.....", "..bb....", "..bcb...", ".bbcb...", ".bcwcb..", ".bcwwcb.", "abcwwcba", "abbccbba", ".aabbaa."],
    ];

    static readonly string[][] balls =
    [
        ["....b....", "..bbcb...", ".bccwcbb.", ".bcwwwcb.", "bccwwwccb", ".bcwwwcba", ".bbcwccb.", "..abbcba.", "....aa..."],
        ["...bb....", "..bccbb..", ".bcwwccb.", "bbcwwwcb.", ".bcwwwccb", ".bccwwcb.", "abbcwcb..", "..abbba..", "...a....."],
        [".....b...", "..bbbcb..", "..bcwccb.", ".bcwwwcbb", ".bcwwwcb.", "bccwwwcb.", ".bbcwcba.", "..bbcba..", "...aa...."],
        ["...b.....", "..bcbbb..", ".bbcwccb.", ".bcwwwcb.", "bbcwwwcb.", ".bcwwwccb", "..bcwcbb.", ".abbbba..", "....a...."],
    ];

    static readonly string[][] moths = [["bb...bb", "bob.bob", ".bbdbb.", "..cdc..", "...d..."], [".......", "bbbdbbb", "cobdboc", ".ccdcc.", "...d..."], [".......", "...d...", ".bbdbb.", "bobdbob", "cb...bc"]];

    readonly Picture[] flame = new Picture[FlameFrames], ball = new Picture[BallFrames];
    readonly PixelCanvas[] moth = new PixelCanvas[2 * MothFrames], needle = new PixelCanvas[ToolArt.Ways];

    public HauntArt()
    {
        for (int k = 0; k < FlameFrames; k++) flame[k] = Of(flames[k], true);
        for (int k = 0; k < BallFrames; k++) ball[k] = Of(balls[k], false);
        for (int k = 0; k < moth.Length; k++) moth[k] = Sprites.Sprite(moths[k % MothFrames], k < MothFrames ? new Pal { { 'b', "#b88a5c" }, { 'c', "#8f6c56" }, { 'd', "#5a3e3c" }, { 'o', "#ffd868" } } : new Pal { { 'b', "#f2e4c4" }, { 'c', "#cfae86" }, { 'd', "#8f6c56" }, { 'o', "#e6953c" } });
        PixelCanvas plain = Sprites.Sprite(["...w...", "...w...", "..cwb..", "..cwb..", "..cwb..", "..cbb..", "...b...", "...a..."], new Pal { { 'w', "#ffffff" }, { 'c', "#bcf0fa" }, { 'b', "#5cb4de" }, { 'a', "#3c86c4" } });
        for (int way = 0; way < ToolArt.Ways; way++) needle[way] = ToolArt.Round(plain, 3.5, 4, ToolArt.UpPoints, way, 15);
    }

    /// <summary>A heart that has come out of somebody (decision 0275), about its middle.</summary>
    public PixelCanvas Heart { get; } = Sprites.Sprite([".hh...rr.", "hwwh.rrrr", "hwhhrrrrd", "hhhrrrrrd", ".hrrrrrd.", "..rrrrd..", "...rrd...", "....d...."], new Pal { { 'w', "#fff2e6" }, { 'h', "#ff8f88" }, { 'r', "#e63a4c" }, { 'd', "#9c1e3c" } });

    // Ice that breaks out of the floor: a tall spike, and two lower ones.
    static readonly string[][] spikes =
    [
        ["...w...", "...w...", "..wc...", "..wcb..", "..wcb..", "..ccb..", ".wccba.", ".wcbba.", ".wcbba.", ".ccbba.", "wccbba.", "wcbbbaa", "wcbbaaa"],
        ["....w..", "...wc..", "...wc..", "..wccb.", "..wcb..", "..ccb..", ".wcbba.", ".wcbba.", "wccbba.", "wcbbaa."],
        ["..w....", "..wc...", ".wcb...", ".wcb...", ".ccba..", ".wcbb..", "wcbba..", "wcbbaa."],
    ];
    readonly PixelCanvas[] spike = [.. spikes.Select(static rows => Sprites.Sprite(rows, new Pal { { 'w', "#ffffff" }, { 'c', "#c4effa" }, { 'b', "#78c4e8" }, { 'a', "#3f86c4" } }))];
    public PixelCanvas Spike(int which) => spike[which % spikes.Length];

    static Picture Of(string[] rows, bool stands)
    {
        PixelCanvas canvas = Sprites.Sprite(rows, new Pal { { 'a', "#2660cc" }, { 'b', "#4aa4ee" }, { 'c', "#98e6fd" }, { 'w', "#f2feff" } });
        return new Picture(canvas, canvas.Width / 2, stands ? canvas.Height : canvas.Height / 2, canvas);
    }

    /// <summary>A cold flame, on its foot; and a ball of it, about its middle. Both shine.</summary>
    public Picture Flame(int frame) => flame[frame & 3];
    public Picture Ball(int frame) => ball[frame & 3];

    /// <summary>A small moth with its wings up, level or down: a brown one or a pale one.</summary>
    public PixelCanvas Moth(int frame, bool pale) => moth[frame % MothFrames + (pale ? MothFrames : 0)];

    /// <summary>An icicle that flies a way, one of ToolArt.Ways.</summary>
    public PixelCanvas Needle(int way) => needle[way];
}
