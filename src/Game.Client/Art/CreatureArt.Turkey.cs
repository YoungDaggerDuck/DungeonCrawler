// The owner's licensed turkey (decision 0099; docs/art/licensed/03-turkey.png, written as code by
// tools/mockups/export_turkey.py into CreatureArt.Turkey.g.cs, never edited by hand). Ten frames in each facing: six of it
// standing (frame 0 still; 0 to 5 its display, the tail fanned and the head bobbing as it gobbles), four of it walking. The
// rest of CreatureArt is in CreatureArt.cs.

using Engine.Graphics;

namespace Game.Art;

public static partial class CreatureArt
{
    const int TurkeyFrames = 10, TurkeyWalkFrom = 6;

    // How long a walking frame lasts, in seconds; how often a standing turkey displays, and how long its display takes.
    const double TurkeyStepEvery = 0.16, TurkeyDisplayEvery = 6.5, TurkeyDisplayFor = 1.2;

    /// <summary>
    /// A turkey's frame at a time of the clock, out of step with the next by its id: walking, its four steps in turn;
    /// standing, still, but once in a while its display, the six standing frames in turn. Nothing is kept.
    /// </summary>
    static int TurkeyFrameAt(double clock, int id, bool moving)
    {
        if (moving) return TurkeyWalkFrom + ((int)Math.Floor(clock / TurkeyStepEvery + id * 0.37) & 3);
        double into = Fraction(clock / TurkeyDisplayEvery + id * 0.61) * TurkeyDisplayEvery;
        return into < TurkeyDisplayFor ? Math.Min(TurkeyWalkFrom - 1, (int)(into / TurkeyDisplayFor * TurkeyWalkFrom)) : 0;
    }

    /// <summary>The turkey in a facing and a frame, standing on its picture's lowest row, with a creature's oval shadow.</summary>
    static Picture Turkey(Facing facing, int frame)
    {
        bool walking = frame >= TurkeyWalkFrom;
        string[][] frames = (facing, walking) switch
        {
            (Facing.Front, false) => TurkeyStandFront,
            (Facing.Side, false) => TurkeyStandSide,
            (_, false) => TurkeyStandBack,
            (Facing.Front, true) => TurkeyWalkFront,
            (Facing.Side, true) => TurkeyWalkSide,
            _ => TurkeyWalkBack,
        };
        string[] rows = frames[walking ? frame - TurkeyWalkFrom : frame];
        PixelCanvas colour = Sprites.Sprite(rows, TurkeyPal);
        return new Picture(colour, colour.Width / 2, colour.Height) { ShadowWidth = 12 };
    }
}
