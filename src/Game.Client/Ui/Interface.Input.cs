// The interface acting on a frame's input (Interface.cs is the hub), before anything else (engine guide §7, §9):
// it opens and shuts windows, turns clicks and the gamepad's buttons over itself into orders, edits the line
// being typed, and pauses. It gives back what it took (Taken), which the controls then leave alone.
//
//   Escape     shuts the chat, else the bag (what is lifted goes back), else ends the pause, else pauses
//   B          the same, but never pauses;  Start pauses from anywhere, or ends the pause
//   Tab, I     open or shut the bag;  Back on the gamepad the same
//   C          opens or shuts the crafting window, with the bag;  E at a workbench opens it (Interface.Crafting.cs)
//   Enter      opens the chat, and sends what was typed;  the / key opens it with a / begun
//
// A press belongs to where it began: one that began over the interface, or while a window is open, never
// reaches the world, even dragged out over it; one that began in the world keeps using until it is let go,
// even over the hotbar. Clicks on slots, shift and a click, a number key over a slot, a click outside the bag
// with a stack lifted, and the gamepad's A, X and Y are orders (Game.Sim's Order.cs).

using Engine.Input;
using Game.Sim;
using Microsoft.Xna.Framework.Input;

namespace Game.Ui;

public sealed partial class Interface
{
    static readonly Keys[] NumberKeys = [Keys.D1, Keys.D2, Keys.D3, Keys.D4, Keys.D5, Keys.D6, Keys.D7, Keys.D8, Keys.D9, Keys.D0];

    // Whether the left and the right buttons' presses began over the interface, and the slot the left one began on.
    bool leftOurs, rightOurs;
    int pressedSlot = -1;

    // False until the first frame of a world is seen: a button already down then was pressed for something else.
    bool begun;

    /// <summary>
    /// Acts on a frame's input, `seconds` long. `clipboard` reads the system's clipboard for a paste. It gives
    /// back what it took of the input.
    /// </summary>
    public Taken Update(InputState input, double seconds, Func<string>? clipboard = null)
    {
        (PauseBegan, SizeChanged) = (false, false);
        Age(seconds);
        if (session == null) return Taken.None;
        if (!begun)
        {
            // A button already down as the world begins was pressed for something else (the title's Continue, say):
            // it is the interface's until it is let go, so that it never reaches the world.
            begun = true;
            leftOurs = input.Down(MouseButton.Left);
            rightOurs = input.Down(MouseButton.Right);
        }
        NoteDevice(input);
        Player player = session.Player;
        Taken taken = Taken.None;

        if (!player.Alive && Open.HasFlag(Open.Bag)) ShutBag(); // dying shuts the bag, and what was lifted goes back

        // Escape, B and Start: what is on top first.
        if (input.Pressed(Buttons.Start))
        {
            if (Paused) EndPause();
            else BeginPause();
        }
        else if (input.Pressed(Keys.Escape))
        {
            taken |= Taken.Keyboard;
            if (Paused) EndPause();
            else if (Chat.IsOpen) ShutChat();
            else if (Open.HasFlag(Open.Bag)) ShutBag();
            else BeginPause();
        }
        else if (input.Pressed(Buttons.B))
        {
            if (Paused) EndPause();
            else if (Open.HasFlag(Open.Bag)) ShutBag();
        }

        if (Paused)
        {
            PauseInput(input);
            ReleaseWorldPresses(input);
            return Taken.Pointer | Taken.Keyboard | Taken.Numbers | Taken.Wheel | Taken.Pad;
        }

        // The chat: while it is open, every key is the line's.
        if (Chat.IsOpen)
        {
            ChatInput(input, clipboard);
            ReleaseWorldPresses(input);
            return taken | Taken.Keyboard | Taken.Pointer | Taken.Numbers | Taken.Wheel;
        }
        if (input.Pressed(Keys.Enter) || input.Pressed(Keys.OemQuestion) || input.Pressed(Keys.Divide))
        {
            OpenChat(input.Pressed(Keys.Enter) ? "" : "/");
            return taken | Taken.Keyboard | Taken.Pointer;
        }

        // The crafting window, and the bag.
        taken |= CraftingKeys(input, player);
        if (input.Pressed(Keys.Tab) || input.Pressed(Keys.I) || input.Pressed(Buttons.Back))
        {
            if (Open.HasFlag(Open.Bag)) ShutBag();
            else if (player.Alive) OpenBag();
        }
        Bag bag = ShownBag();
        // A stack lifted while the bag is shut goes back: on shutting it, once a world is opened, after dying.
        if (!Open.HasFlag(Open.Bag) && !bag.Lifted.IsEmpty && !session.Orders.Waiting.Any(o => o.Kind == OrderKind.PutBack))
            session.Orders.Add(Order.PutBack());

        Hover = Layout.At(input.MouseX, input.MouseY, Open);
        taken |= PointerInput(input, bag);
        if (Open.HasFlag(Open.Bag)) taken |= PadInput(input) | Taken.Pointer | Taken.Pad;
        return taken;
    }

    // The last way the player reached for: the gamepad's buttons, or the mouse and the keys.
    void NoteDevice(InputState input)
    {
        if (input.MouseMoved || input.Pressed(MouseButton.Left) || input.Pressed(MouseButton.Right) || input.Typed.Length > 0
            || input.Pressed(Keys.Tab) || input.Pressed(Keys.I) || input.Pressed(Keys.Escape) || input.Pressed(Keys.Enter))
            PadLast = false;
        foreach (Buttons button in PadButtons)
            if (input.Pressed(button)) PadLast = true;
    }

    static readonly Buttons[] PadButtons =
        [Buttons.A, Buttons.B, Buttons.X, Buttons.Y, Buttons.Back, Buttons.Start, Buttons.DPadUp, Buttons.DPadDown, Buttons.DPadLeft, Buttons.DPadRight, Buttons.LeftShoulder, Buttons.RightShoulder];

    Taken PointerInput(InputState input, Bag bag)
    {
        bool bagOpen = Open.HasFlag(Open.Bag), shift = input.Down(Keys.LeftShift) || input.Down(Keys.RightShift);
        if (input.Pressed(MouseButton.Left))
        {
            leftOurs = bagOpen || Hover.IsInterface;
            pressedSlot = Hover.Kind == SpotKind.Slot ? Hover.Index : -1;
            if (leftOurs) LeftPress(bag, shift);
        }
        if (input.Pressed(MouseButton.Right))
        {
            rightOurs = bagOpen || Hover.IsInterface;
            if (rightOurs && bagOpen) RightPress(bag);
        }
        // Let go over another slot than it was pressed on, with a stack lifted: it was dragged there.
        if (input.Released(MouseButton.Left) && leftOurs && bagOpen && pressedSlot >= 0 && Hover.Kind == SpotKind.Slot
            && Hover.Index != pressedSlot && !bag.Lifted.IsEmpty)
            session!.Orders.Add(Order.Click(Hover.Index));

        Taken taken = Taken.None;
        if (bagOpen || (leftOurs && (input.Down(MouseButton.Left) || input.Released(MouseButton.Left)))
            || (rightOurs && (input.Down(MouseButton.Right) || input.Released(MouseButton.Right))))
            taken |= Taken.Pointer;
        if (!input.Down(MouseButton.Left)) leftOurs = false;
        if (!input.Down(MouseButton.Right)) rightOurs = false;

        // A number key over a slot of the open bag swaps it with that slot of the hotbar.
        if (bagOpen && Hover.Kind == SpotKind.Slot)
        {
            for (int n = 0; n < NumberKeys.Length; n++)
                if (input.Pressed(NumberKeys[n])) session!.Orders.Add(Order.Swap(Hover.Index, n));
            taken |= Taken.Numbers;
        }
        if (bagOpen && Hover.IsInterface) taken |= Taken.Wheel;
        return taken;
    }

    void LeftPress(Bag bag, bool shift)
    {
        bool bagOpen = Open.HasFlag(Open.Bag);
        if (Hover.Kind == SpotKind.Slot)
        {
            if (!bagOpen) session!.Input.Slot = Hover.Index; // a slot of the hotbar is held
            else session!.Orders.Add(shift ? Order.QuickMove(Hover.Index) : Order.Click(Hover.Index));
        }
        else if (bagOpen && Hover.Kind == SpotKind.World && !bag.Lifted.IsEmpty) session!.Orders.Add(Order.Throw());
        else if (Hover.Kind is SpotKind.Recipe or SpotKind.MakeButton) CraftingClick(Hover);
    }

    void RightPress(Bag bag)
    {
        if (Hover.Kind == SpotKind.Slot) session!.Orders.Add(Order.Click(Hover.Index, right: true));
        else if (Hover.Kind == SpotKind.World && !bag.Lifted.IsEmpty) session!.Orders.Add(Order.Throw(one: true));
    }

    // The gamepad in the open bag: the d-pad moves the focus, A clicks, X clicks with the right button, Y moves a stack across.
    Taken PadInput(InputState input)
    {
        ShoulderFocus(input);
        MoveFocus(input);
        if (Focus.Kind is SpotKind.Recipe or SpotKind.MakeButton)
        {
            CraftingPad(input);
            return Taken.Pad;
        }
        if (Focus.Kind != SpotKind.Slot) return Taken.Pad;
        if (input.Pressed(Buttons.A)) session!.Orders.Add(Order.Click(Focus.Index));
        if (input.Pressed(Buttons.X)) session!.Orders.Add(Order.Click(Focus.Index, right: true));
        if (input.Pressed(Buttons.Y)) session!.Orders.Add(Order.QuickMove(Focus.Index));
        return Taken.Pad;
    }

    void MoveFocus(InputState input)
    {
        IReadOnlyList<Spot> focusable = Layout.Focusable(Open);
        (int dx, int dy) = input.Repeated(Buttons.DPadUp) ? (0, -1) : input.Repeated(Buttons.DPadDown) ? (0, 1)
            : input.Repeated(Buttons.DPadLeft) ? (-1, 0) : input.Repeated(Buttons.DPadRight) ? (1, 0) : (0, 0);
        if (Paused && (dx, dy) == (0, 0))
            (dx, dy) = input.Repeated(Keys.Up) ? (0, -1) : input.Repeated(Keys.Down) ? (0, 1) : (0, 0);
        if ((dx, dy) != (0, 0)) Focus = Navigation.Next(Focus, dx, dy, Layout, focusable);
        else if (!focusable.Contains(Focus) && focusable.Count > 0) Focus = focusable[0];
    }

    void PauseInput(InputState input)
    {
        Hover = Layout.At(input.MouseX, input.MouseY, Open);
        if (Hover.Kind == SpotKind.PauseButton && (input.MouseMoved || input.Pressed(MouseButton.Left))) Focus = Hover;
        MoveFocus(input);
        if (input.Pressed(MouseButton.Left) && Hover.Kind == SpotKind.PauseButton) Choose(Hover.Index);
        else if ((input.Pressed(Buttons.A) || input.Pressed(Keys.Enter)) && Focus.Kind == SpotKind.PauseButton) Choose(Focus.Index);
    }

    void Choose(int button)
    {
        switch (PauseMenu.Choices[button].Choice)
        {
            case PauseChoice.GoOn:
                EndPause();
                break;
            case PauseChoice.Larger or PauseChoice.Smaller:
                int setting = Math.Clamp(SizeSetting + (PauseMenu.Choices[button].Choice == PauseChoice.Larger ? 1 : -1), -Layout.MostSize, Layout.MostSize);
                if (setting != SizeSetting) (SizeSetting, SizeChanged) = (setting, true);
                Layout = Layout.For(Layout.Width, Layout.Height, SizeSetting, Crafting);
                break;
            case PauseChoice.LeaveToTitle:
                LeaveAsked = true;
                break;
            case PauseChoice.SaveAndQuit:
                QuitAsked = true;
                break;
        }
    }

    void ChatInput(InputState input, Func<string>? clipboard)
    {
        LineEditor line = Chat.Line;
        line.Type(input.Typed, clipboard ?? (() => ""), Commands.Complete);
        if (input.Repeated(Keys.Left)) line.Move(-1);
        if (input.Repeated(Keys.Right)) line.Move(1);
        if (input.Pressed(Keys.Up)) line.Recall(-1);
        if (input.Pressed(Keys.Down)) line.Recall(1);
        if (!input.Pressed(Keys.Enter)) return;
        string said = line.Send().Trim();
        ShutChat();
        if (said.Length == 0) return;
        if (said.StartsWith('/'))
        {
            Chat.Add(said, null, Clock);
            session!.Orders.Add(Order.Command(said));
        }
        else Chat.Add("You: " + said, null, Clock);
    }

    // While a window is open, no press reaches the world, and any it held is let go.
    void ReleaseWorldPresses(InputState input)
    {
        if (input.Pressed(MouseButton.Left)) leftOurs = true;
        if (input.Pressed(MouseButton.Right)) rightOurs = true;
        if (!input.Down(MouseButton.Left)) leftOurs = false;
        if (!input.Down(MouseButton.Right)) rightOurs = false;
    }

    void OpenBag()
    {
        Open |= Open.Bag;
        Focus = Spot.Slot(session?.Player.Slot ?? 0);
    }

    void ShutBag()
    {
        Open &= ~(Open.Bag | Open.Crafting);
        Relayout();
    }

    void OpenChat(string begun)
    {
        ShutBag();
        Chat.Open(begun);
        Open |= Open.Chat;
    }

    void ShutChat()
    {
        Chat.Shut();
        Open &= ~Open.Chat;
    }

    void BeginPause()
    {
        Open |= Open.Paused;
        PauseBegan = true;
        Focus = Spot.PauseButton(0);
    }

    void EndPause()
    {
        Open &= ~Open.Paused;
        Focus = Spot.Slot(session?.Player.Slot ?? 0);
    }
}
