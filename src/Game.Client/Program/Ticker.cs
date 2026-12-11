// The fixed tick (engine guide §7): real time comes in by the frame, and the simulation goes out in whole
// ticks. Players and tests run the very same steps, whatever the frame rate.
//
// A long frame is cut short: the game slows, it never spirals. What is left over between ticks is `Between`,
// from 0 to 1, and everything that moves is drawn that far from where it was a tick ago to where it is now.

using Game.Sim;

namespace Game.Client;

public sealed class Ticker
{
    /// <summary>The most real time one frame may add, in seconds.</summary>
    public const double LongestFrame = 0.1;

    double waiting;

    /// <summary>How far the present is from the last tick to the next, from 0 up to 1.</summary>
    public double Between => waiting / GameSession.Tick;

    /// <summary>Takes in a frame's real time and gives back how many ticks are due.</summary>
    public int Advance(double frameSeconds)
    {
        waiting = Math.Min(waiting + Math.Max(0, frameSeconds), LongestFrame);
        int due = 0;
        // A tick is due once less than a thousandth of one is missing, so that sixty frames of a sixtieth
        // of a second are sixty ticks, and not fifty-nine by the last bit of a sum.
        while (waiting >= GameSession.Tick * 0.999)
        {
            waiting = Math.Max(0, waiting - GameSession.Tick);
            due++;
        }
        return due;
    }
}
