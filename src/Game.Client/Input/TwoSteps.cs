// Whether one way is walked twice, quickly (decision 0149): two taps of a walking key within a moment of play, or the left stick pushed out twice the same way. Whoever wears the Stranger's cloak goes that way as ravens (Game.Sim's Player.Ravens.cs), which is all it is for; Controls.cs asks it once a frame.

using Engine.Input;
using Microsoft.Xna.Framework.Input;

namespace Game.Input;

sealed class TwoSteps
{
    /// <summary>How long after the first of two taps the second still counts, in seconds of play; and how far out the stick is pushed for a tap, and how far back it comes between two.</summary>
    const double Within = 0.28, Out = 0.75, Back = 0.35;

    static readonly (Keys Key, int Way)[] Ways = [(Keys.A, 0), (Keys.Left, 0), (Keys.D, 1), (Keys.Right, 1), (Keys.W, 2), (Keys.Up, 2), (Keys.S, 3), (Keys.Down, 3)];

    int last = -1;
    double at;
    bool pushed;

    /// <summary>True in the frame in which a way is begun for the second time. keys: whether the keyboard is the world's this frame; the stick as it is; now: the session's clock.</summary>
    public bool Seen(InputState input, bool keys, double stickX, double stickY, double now)
    {
        bool twice = false;
        if (keys)
            foreach ((Keys key, int way) in Ways)
                if (input.Pressed(key)) twice |= Begun(way, now);
        double far = Math.Sqrt(stickX * stickX + stickY * stickY);
        if (!pushed && far >= Out)
        {
            pushed = true;
            twice |= Begun(4 + (Math.Abs(stickX) > Math.Abs(stickY) ? stickX > 0 ? 1 : 0 : stickY > 0 ? 3 : 2), now);
        }
        else if (pushed && far <= Back) pushed = false;
        return twice;
    }

    bool Begun(int way, double now)
    {
        bool twice = way == last && now - at <= Within && now >= at;
        (last, at) = (twice ? -1 : way, now);
        return twice;
    }
}
