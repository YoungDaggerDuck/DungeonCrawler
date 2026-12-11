// Everything the hardware is doing at one moment, as plain data (engine guide §9): a frame of input. The window
// makes one from the real hardware (InputState.Read); tests make their own and feed them in, with no window.

using Microsoft.Xna.Framework.Input;

namespace Engine.Input;

/// <summary>Everything the hardware is doing at one moment.</summary>
public sealed record InputFrame
{
    /// <summary>The keys down. A frame with none shares one empty set, so that making a frame makes no set.</summary>
    public IReadOnlySet<Keys> Keys { get; init; } = System.Collections.Frozen.FrozenSet<Keys>.Empty;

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

    /// <summary>
    /// What was typed this frame, as it prints, in the order typed. Keys that edit text come as characters too,
    /// as FNA sends them: 8 Backspace, 127 Delete, 2 Home, 3 End, 9 Tab, 13 Enter, 22 a paste (Ctrl and V).
    /// Printing characters come only while text input is on (TextInputEXT.StartTextInput).
    /// </summary>
    public string Typed { get; init; } = "";
}
