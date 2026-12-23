// A figure's walk (decision 0113): four steps, by the player's own stride (Player.Stride), never by the clock. A foot comes down
// as a stride begins, heard as it does; through the second half of the stride the body passes over it, a pixel up; then the
// other foot. From the front and the back the foot behind is seen shorter; from the side the legs part and the arm swings.
//
// The scene lifts the whole picture that pixel as the body passes (Scene.cs), so a step of passing has legs a pixel longer,
// down to the ground. FigureArt.cs is the hub.

using Engine.Graphics;

namespace Game.Art;

public static partial class FigureArt
{
    /// <summary>The steps of a walk: 0 and 2 a foot down, 1 and 3 the passing after each.</summary>
    public const int Steps = 4;

    static readonly FigurePart[] WalkFront =
    [
        new(4, 18, ["pPp..Ppq", "pPp..KJj", "KJK..jjj", "KKj....."]),
        new(4, 18, ["pPp..Ppq", "pPp..Ppq", "pPp..Ppq", "KJK..JKj", "KKj..KKj"]),
        new(4, 18, ["pPp..Ppq", "KJK..Ppq", "jjj..JKj", ".....KKj"]),
        new(4, 18, ["pPp..Ppq", "pPp..Ppq", "pPp..Ppq", "KJK..JKj", "KKj..KKj"]),
    ];

    static readonly FigurePart[] WalkSide =
    [
        new(3, 18, ["...pPPq...", "..qpq.PPp.", "jjKq..KJJ.", ".jj...KJJK"]),
        new(5, 18, [".pPPq.", ".pPPq.", ".pPqq.", ".KJKj.", ".KJJKj"]),
        new(3, 18, ["...pPPq...", "..PPp.qpq.", ".JJK..qKj.", ".KJJ..jKjj"]),
        new(5, 18, [".pPPq.", ".pPPq.", ".qqPp.", ".jKJK.", ".jKJJK"]),
    ];

    /// <summary>A figure at one step of its walk.</summary>
    public static PixelCanvas Walking(FigureLook look, Facing facing, int step)
    {
        step &= Steps - 1;
        FigurePart legs = facing == Facing.Side ? WalkSide[step] : WalkFront[step];
        // An arm goes forward with the other side's foot.
        return Put(look, facing, legs, step == 2 ? 1 : 0, step == 0 ? 1 : 0, step switch { 0 => 2, 2 => -2, _ => 0 });
    }
}
