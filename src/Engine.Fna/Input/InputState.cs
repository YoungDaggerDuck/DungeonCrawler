// What the hardware did (engine guide §9): the first of input's three steps. It is read once a frame, and says
// of each key and button whether it is down, went down this frame, or was let go this frame; where the
// pointer is; how far the wheel turned; and what a gamepad's sticks and buttons are doing.
//
// It knows nothing of what any of it means: the game's Controls and interface decide that. When the window is
// not the one in front, everything counts as let go.
//
// A frame of input is plain data (InputFrame.cs), so tests feed frames in with no window at all. Read() makes
// one from the real hardware through FNA, with what was typed: FNA raises each character as it comes
// (TextInputEXT), and they are gathered until the frame is read.
//
// A press of a mouse button shorter than a frame still counts (guide §9): FNA raises each button going down
// (Mouse.ClickedEXT), and a button that went down since the last frame counts as down for this one, even if it
// was let go again before the frame was read. A key has no such event in FNA, only its state each frame, so a
// key pressed and let go within one frame is lost; what is typed is not, since text comes as events
// (decision 0028).
//
// A key or a button held repeats (guide §9): Repeated is true on the frame it goes down, and then once each
// thirtieth of a second after it has been held for 0.45 s; Repeats counts them, so that a frame longer than a
// thirtieth of a second loses none. That needs the frame's length, so Feed and Read take it. Text typed repeats
// at the system's own rate, as in any field where one types (decision 0030).

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Engine.Input;

public sealed class InputState
{
    /// <summary>Under this, a stick counts as at rest.</summary>
    public const double DeadZone = 0.22;

    /// <summary>A key held this long, in seconds, begins to repeat, this many times a second.</summary>
    public const double RepeatAfter = 0.45, RepeatsPerSecond = 30;

    InputFrame now = new(), before = new();

    // How long each key and button now down has been held, including this frame, and before this frame.
    readonly Dictionary<Keys, (double Now, double Before)> keysHeld = [];
    readonly Dictionary<Buttons, (double Now, double Before)> buttonsHeld = [];

    // What FNA has raised as typed since the last frame was read, and the mouse's buttons that went down since then.
    readonly System.Text.StringBuilder typing = new();
    bool listening;
    int wentDown;

    /// <summary>Takes in this frame's input, and how long the frame was in seconds. What was "now" becomes "before".</summary>
    public void Feed(InputFrame frame, double seconds = 1.0 / 60)
    {
        before = now;
        now = frame;
        // Nothing here is made anew a frame (decision 0028): a set read as it is, a dictionary kept in place, and no
        // set gone through when no key is down (going through one by its interface would make its enumerator).
        if (now.Keys is HashSet<Keys> set)
            foreach (Keys key in set) Hold(keysHeld, key, seconds);
        else if (now.Keys.Count > 0)
            foreach (Keys key in now.Keys) Hold(keysHeld, key, seconds);
        // Removing while going through a dictionary is allowed in .NET.
        foreach (Keys key in keysHeld.Keys)
            if (!now.Keys.Contains(key)) keysHeld.Remove(key);
        foreach (Buttons button in PadButtonsKnown)
            if ((now.PadButtons & button) != 0) Hold(buttonsHeld, button, seconds);
            else buttonsHeld.Remove(button);
    }

    // Keeps how long a thing held has been held: from 0 on the frame it went down.
    static void Hold<T>(Dictionary<T, (double Now, double Before)> held, T thing, double seconds) where T : notnull =>
        held[thing] = held.TryGetValue(thing, out var was) ? (was.Now + seconds, was.Now) : (0, -1);

    /// <summary>
    /// Reads the hardware, and how long the frame was. If the window is not active, everything counts as let
    /// go, and nothing typed is kept.
    /// </summary>
    public void Read(bool active, double seconds = 1.0 / 60)
    {
        if (!listening)
        {
            TextInputEXT.TextInput += typed => typing.Append(typed);
            Mouse.ClickedEXT += button => wentDown |= 1 << button;
            listening = true;
        }
        // The two frames this fills in turn, with a set of keys each: never the one being compared against.
        InputFrame frame = ReferenceEquals(now, readFrames[0]) ? readFrames[1] : readFrames[0];
        HashSet<Keys> keysDown = ReferenceEquals(frame, readFrames[0]) ? readKeys[0] : readKeys[1];
        keysDown.Clear();
        if (!active)
        {
            typing.Clear();
            wentDown = 0;
            frame.Set(keysDown, now.MouseX, now.MouseY, false, false, false, now.Wheel, false, 0, 0, 0, 0, 0, 0, "");
            Feed(frame, seconds);
            return;
        }
        KeyboardState keys = Keyboard.GetState();
        MouseState mouse = Mouse.GetState();
        GamePadState pad = GamePad.GetState(PlayerIndex.One, GamePadDeadZone.None);
        foreach (Keys key in KeysKnown)
            if (keys.IsKeyDown(key)) keysDown.Add(key);
        Buttons buttons = 0;
        if (pad.IsConnected)
            foreach (Buttons button in PadButtonsKnown)
                if (pad.IsButtonDown(button)) buttons |= button;
        frame.Set(keysDown, mouse.X, mouse.Y,
            // FNA counts SDL's buttons from 0: the left, the middle, the right.
            mouse.LeftButton == ButtonState.Pressed || (wentDown & 1) != 0,
            mouse.RightButton == ButtonState.Pressed || (wentDown & 4) != 0,
            mouse.MiddleButton == ButtonState.Pressed || (wentDown & 2) != 0, mouse.ScrollWheelValue,
            pad.IsConnected, pad.ThumbSticks.Left.X, -pad.ThumbSticks.Left.Y, pad.ThumbSticks.Right.X, -pad.ThumbSticks.Right.Y,
            pad.Triggers.Right, buttons, typing.Length == 0 ? "" : typing.ToString());
        Feed(frame, seconds);
        typing.Clear();
        wentDown = 0;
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

    /// <summary>The right trigger counts as held when pulled further than this.</summary>
    public const double TriggerAt = 0.5;

    /// <summary>True while the right trigger is pulled further than TriggerAt.</summary>
    public bool TriggerHeld => now.RightTrigger > TriggerAt;

    public bool Down(Buttons button) => (now.PadButtons & button) != 0;
    public bool Pressed(Buttons button) => (now.PadButtons & button) != 0 && (before.PadButtons & button) == 0;
    public bool Released(Buttons button) => (now.PadButtons & button) == 0 && (before.PadButtons & button) != 0;

    /// <summary>What was typed this frame, as it prints, with the keys that edit text as FNA's characters (InputFrame.Typed).</summary>
    public string Typed => now.Typed;

    /// <summary>True on the frame a key goes down, and then once each repeat while it is held (RepeatAfter, RepeatsPerSecond).</summary>
    public bool Repeated(Keys key) => Repeats(key) > 0;

    /// <summary>The same for a button of the gamepad.</summary>
    public bool Repeated(Buttons button) => Repeats(button) > 0;

    /// <summary>
    /// How many times a key held counts this frame: once on the frame it goes down, then once for each repeat
    /// that fell within the frame, so that a slow frame loses none (more than one only below 30 frames a second).
    /// </summary>
    public int Repeats(Keys key) => keysHeld.TryGetValue(key, out var held) ? Count(held) : 0;

    /// <summary>The same for a button of the gamepad.</summary>
    public int Repeats(Buttons button) => buttonsHeld.TryGetValue(button, out var held) ? Count(held) : 0;

    // Down this frame, or the repeats that fell between the time held before this frame and now.
    static int Count((double Now, double Before) held) =>
        held.Before < 0 ? 1 : (int)Math.Min(int.MaxValue, RepeatsBy(held.Now) - RepeatsBy(held.Before));

    // How many repeats there have been by a time held: none before RepeatAfter, then one each 1/30 s from it.
    static long RepeatsBy(double held) => held < RepeatAfter - 1e-9 ? 0 : (long)Math.Floor((held - RepeatAfter + 1e-9) * RepeatsPerSecond) + 1;

    // The keys there are, gone through each frame to read which are down without the array FNA would make.
    static readonly Keys[] KeysKnown = [.. Enum.GetValues<Keys>().Where(k => k != Keys.None).Distinct()];

    // The window's own two frames and their sets of keys, filled in turn (Read).
    readonly InputFrame[] readFrames = [new(), new()];
    readonly HashSet<Keys>[] readKeys = [[], []];

    // The buttons whose repeats are kept: a pad's own buttons, each a flag of its own.
    static readonly Buttons[] PadButtonsKnown = [.. Enum.GetValues<Buttons>().Where(b => b != 0 && ((int)b & ((int)b - 1)) == 0)];
}
