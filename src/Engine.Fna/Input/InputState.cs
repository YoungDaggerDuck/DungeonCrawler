// What the hardware did (engine guide §9): the first of input's three steps. It is read once a frame, and says
// of each key and button whether it is down, went down this frame, or was let go this frame; where the
// pointer is; how far the wheel turned; and what a gamepad's sticks and buttons are doing.
//
// It knows nothing of what any of it means: the game's Controls decides that. When the window is not the one
// in front, everything counts as let go.
//
// A frame of input is plain data (InputFrame), so tests feed frames in with no window at all. Read() makes
// one from the real hardware through FNA.

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Engine.Input;

public enum MouseButton
{
    Left,
    Right,
    Middle,
}

/// <summary>Everything the hardware is doing at one moment.</summary>
public sealed record InputFrame
{
    public IReadOnlySet<Keys> Keys { get; init; } = new HashSet<Keys>();

    /// <summary>The pointer, in window pixels.</summary>
    public int MouseX { get; init; }
    public int MouseY { get; init; }

    public bool LeftButton { get; init; }
    public bool RightButton { get; init; }
    public bool MiddleButton { get; init; }

    /// <summary>The wheel's running total, as the hardware counts it: 120 a notch, growing as it turns away from the hand.</summary>
    public int Wheel { get; init; }

    public bool PadConnected { get; init; }

    /// <summary>The sticks, each from −1 to 1, with down the screen positive as everywhere else here.</summary>
    public double LeftX { get; init; }
    public double LeftY { get; init; }
    public double RightX { get; init; }
    public double RightY { get; init; }

    public double RightTrigger { get; init; }
    public Buttons PadButtons { get; init; }
}

public sealed class InputState
{
    /// <summary>Under this, a stick counts as at rest.</summary>
    public const double DeadZone = 0.22;

    InputFrame now = new(), before = new();

    /// <summary>Takes in this frame's input. What was "now" becomes "before".</summary>
    public void Feed(InputFrame frame)
    {
        before = now;
        now = frame;
    }

    /// <summary>Reads the hardware. If the window is not active, everything counts as let go.</summary>
    public void Read(bool active)
    {
        if (!active)
        {
            Feed(new InputFrame { MouseX = now.MouseX, MouseY = now.MouseY, Wheel = now.Wheel });
            return;
        }
        KeyboardState keys = Keyboard.GetState();
        MouseState mouse = Mouse.GetState();
        GamePadState pad = GamePad.GetState(PlayerIndex.One, GamePadDeadZone.None);
        Buttons buttons = 0;
        if (pad.IsConnected)
            foreach (Buttons button in Enum.GetValues<Buttons>())
                if (pad.IsButtonDown(button)) buttons |= button;
        Feed(new InputFrame
        {
            Keys = new HashSet<Keys>(keys.GetPressedKeys()),
            MouseX = mouse.X, MouseY = mouse.Y,
            LeftButton = mouse.LeftButton == ButtonState.Pressed, RightButton = mouse.RightButton == ButtonState.Pressed,
            MiddleButton = mouse.MiddleButton == ButtonState.Pressed, Wheel = mouse.ScrollWheelValue,
            PadConnected = pad.IsConnected,
            LeftX = pad.ThumbSticks.Left.X, LeftY = -pad.ThumbSticks.Left.Y,
            RightX = pad.ThumbSticks.Right.X, RightY = -pad.ThumbSticks.Right.Y,
            RightTrigger = pad.Triggers.Right, PadButtons = buttons,
        });
    }

    public bool Down(Keys key) => now.Keys.Contains(key);
    public bool Pressed(Keys key) => now.Keys.Contains(key) && !before.Keys.Contains(key);
    public bool Released(Keys key) => !now.Keys.Contains(key) && before.Keys.Contains(key);

    public int MouseX => now.MouseX;
    public int MouseY => now.MouseY;

    /// <summary>True if the pointer moved this frame.</summary>
    public bool MouseMoved => now.MouseX != before.MouseX || now.MouseY != before.MouseY;

    static bool Button(InputFrame frame, MouseButton button) => button switch
    {
        MouseButton.Left => frame.LeftButton,
        MouseButton.Right => frame.RightButton,
        _ => frame.MiddleButton,
    };

    public bool Down(MouseButton button) => Button(now, button);
    public bool Pressed(MouseButton button) => Button(now, button) && !Button(before, button);
    public bool Released(MouseButton button) => !Button(now, button) && Button(before, button);

    /// <summary>How many notches the wheel turned this frame: positive away from the hand.</summary>
    public int WheelNotches => (now.Wheel - before.Wheel) / 120;

    public bool PadConnected => now.PadConnected;

    static (double X, double Y) Stick(double x, double y)
    {
        double length = Math.Sqrt(x * x + y * y);
        if (length < DeadZone) return (0, 0);
        // From the edge of the dead zone to the rim, so that a stick eases in and does not jump.
        double scaled = Math.Min(1, (length - DeadZone) / (1 - DeadZone));
        return (x / length * scaled, y / length * scaled);
    }

    /// <summary>The sticks, with the dead zone taken out: (0, 0) at rest, a length of 1 at the rim, down the screen positive.</summary>
    public (double X, double Y) LeftStick => Stick(now.LeftX, now.LeftY);
    public (double X, double Y) RightStick => Stick(now.RightX, now.RightY);

    public double RightTrigger => now.RightTrigger;

    public bool Down(Buttons button) => (now.PadButtons & button) != 0;
    public bool Pressed(Buttons button) => (now.PadButtons & button) != 0 && (before.PadButtons & button) == 0;
}
