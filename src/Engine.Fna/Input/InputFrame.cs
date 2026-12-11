// Everything the hardware is doing at one moment, as plain data (engine guide §9): a frame of input. The window
// makes one from the real hardware (InputState.Read); tests make their own and feed them in, with no window.
//
// Made with an initialiser it is as good as fixed. The window's own reading fills two of them in turn (Set), so
// that reading the hardware makes nothing new a frame (decision 0028): the one filled is never the one an
// InputState is still comparing against.

using System.Collections.Frozen;
using Microsoft.Xna.Framework.Input;

namespace Engine.Input;

/// <summary>Everything the hardware is doing at one moment.</summary>
public sealed record InputFrame
{
    IReadOnlySet<Keys> keys = FrozenSet<Keys>.Empty;
    int mouseX, mouseY, wheel;
    bool leftButton, rightButton, middleButton, padConnected;
    double leftX, leftY, rightX, rightY, rightTrigger;
    Buttons padButtons;
    string typed = "";

    /// <summary>The keys down. A frame with none shares one empty set, so that making a frame makes no set.</summary>
    public IReadOnlySet<Keys> Keys { get => keys; init => keys = value; }

    /// <summary>The pointer, in window pixels.</summary>
    public int MouseX { get => mouseX; init => mouseX = value; }
    public int MouseY { get => mouseY; init => mouseY = value; }

    public bool LeftButton { get => leftButton; init => leftButton = value; }
    public bool RightButton { get => rightButton; init => rightButton = value; }
    public bool MiddleButton { get => middleButton; init => middleButton = value; }

    /// <summary>The wheel's running total, as the hardware counts it: 120 a notch, growing as it turns away from the hand.</summary>
    public int Wheel { get => wheel; init => wheel = value; }

    public bool PadConnected { get => padConnected; init => padConnected = value; }

    /// <summary>The sticks, each from −1 to 1, with down the screen positive as everywhere else here.</summary>
    public double LeftX { get => leftX; init => leftX = value; }
    public double LeftY { get => leftY; init => leftY = value; }
    public double RightX { get => rightX; init => rightX = value; }
    public double RightY { get => rightY; init => rightY = value; }

    public double RightTrigger { get => rightTrigger; init => rightTrigger = value; }
    public Buttons PadButtons { get => padButtons; init => padButtons = value; }

    /// <summary>
    /// What was typed this frame, as it prints, in the order typed. Keys that edit text come as characters too,
    /// as FNA sends them: 8 Backspace, 127 Delete, 2 Home, 3 End, 9 Tab, 13 Enter, 22 a paste (Ctrl and V).
    /// Printing characters come only while text input is on (TextInputEXT.StartTextInput).
    /// </summary>
    public string Typed { get => typed; init => typed = value; }

    // Fills this frame in place, for the window's own reading (InputState.Read), which keeps two and fills them in
    // turn. Nothing else changes a frame once made.
    internal void Set(IReadOnlySet<Keys> keysDown, int x, int y, bool left, bool right, bool middle, int wheelTotal,
        bool connected, double lx, double ly, double rx, double ry, double trigger, Buttons buttons, string text)
    {
        (keys, mouseX, mouseY, leftButton, rightButton, middleButton, wheel) = (keysDown, x, y, left, right, middle, wheelTotal);
        (padConnected, leftX, leftY, rightX, rightY, rightTrigger, padButtons, typed) = (connected, lx, ly, rx, ry, trigger, buttons, text);
    }
}
