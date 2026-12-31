// The interface acting on a frame's input (Interface.cs is the hub), before anything else (engine guide §7, §9):
// it opens and shuts windows, turns clicks and the gamepad's buttons over itself into orders, edits the line
// being typed, and pauses. It gives back what it took (Taken), which the controls then leave alone.
//
//   Escape     ends the pause, else shuts the chat, else the bag (what is lifted goes back), else says goodbye, or turns from the board, else pauses
//   B          the same, but never pauses;  Start pauses from anywhere, or ends the pause
//   Tab, I, C  open or shut the bag, with crafting and all else beside it;  Back on the gamepad the same
//   M          takes out the map or puts it away (Interface.Map.cs);  the left stick pressed down the same
//   J          takes out the page behind it, of what people have asked for (Interface.Book.cs)
//   E at a workbench, or another station, opens the bag with what is made there (Interface.Crafting.cs)
//   Enter      opens the chat, and sends what was typed;  the / key opens it with a / begun
//   E at a chest opens it, and its window with the bag;  E again shuts both;  R takes everything out of it (Interface.Chest.cs)
//   a tab      shows the gear or the skills beside the bag;  the gamepad's left shoulder swaps them (the right
//              one goes to and from the recipes)
//
// A press belongs to where it began: one that began over the interface, or while a window is open, never
// reaches the world, even dragged out over it; one that began in the world keeps using until it is let go,
// even over the hotbar. One held as a window opens is the interface's from then until it is let go, so that it
// does not come back to the world as the window shuts; the right trigger the same. While the chat is typed
// into, the gamepad is the chat's too, and the player stands still. Clicks on slots, shift and a click, a
// number key over a slot, a click outside the bag with a stack lifted, and the gamepad's A, X and Y are orders
// (Game.Sim's Order.cs). A stack lifted while the bag is shut is put back at once, whatever else is open.

using Engine.Input;
using Game.Sim;
using Microsoft.Xna.Framework.Input;

namespace Game.Ui;

public sealed partial class Interface
{
    static readonly Keys[] NumberKeys = [Keys.D1, Keys.D2, Keys.D3, Keys.D4, Keys.D5, Keys.D6, Keys.D7, Keys.D8, Keys.D9, Keys.D0];

    // Whether the presses of the left and the right buttons, and of the right trigger, are the interface's; and
    // the slot the left one began on.
    bool leftOurs, rightOurs, triggerOurs;
    int pressedSlot = -1;

    // False until the first frame of a world is seen: a button already down then was pressed for something else.
    bool begun;

    /// <summary>
    /// Acts on a frame's input, `seconds` long. `clipboard` reads the system's clipboard for a paste. It gives
    /// back what it took of the input.
    /// </summary>
    public Taken Update(InputState input, double seconds, Func<string>? clipboard = null)
    {
        (PauseBegan, SizeChanged, VolumeChanged, ListChanged) = (false, false, false, false);
        Age(seconds);
        if (session == null) return Taken.None;
        Place.Frame(seconds, session);
        Bosses.Read(session, Still ? 0 : seconds);
        if (!begun)
        {
            // A button already down as the world begins was pressed for something else (the title's Continue, say):
            // it is the interface's until it is let go, so that it never reaches the world.
            begun = true;
            leftOurs = input.Down(MouseButton.Left);
            rightOurs = input.Down(MouseButton.Right);
        }
        NoteDevice(input);
        // A window open as the frame began counts as open for it, even if this frame's press shut it: the press
        // that clicked "Go on" is the interface's, and never reaches the world as the pause ends.
        bool wasOpen = Open != Open.None;
        Taken taken = Act(input, seconds, clipboard);

        // A mouse button or the trigger held while a window is open is the interface's until it is let go, each
        // on its own: the right held through a window keeps the right from the world, not the left.
        bool open = wasOpen || Open != Open.None;
        leftOurs = input.Down(MouseButton.Left) && (leftOurs || open);
        rightOurs = input.Down(MouseButton.Right) && (rightOurs || open);
        triggerOurs = input.TriggerHeld && (triggerOurs || open);
        if (leftOurs) taken |= Taken.LeftButton;
        if (rightOurs) taken |= Taken.RightButton;
        if (triggerOurs) taken |= Taken.Trigger;
        return taken;
    }

    Taken Act(InputState input, double seconds, Func<string>? clipboard)
    {
        Player player = session!.Player;
        Taken taken = Taken.None;

        FollowChest(seconds);
        if (!player.Alive && (Open & Open.Bag) != 0) ShutBag(); // dying shuts the bag, and what was lifted goes back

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
            else if (MapOpen) ShutMap();
            else if (Chat.IsOpen) ShutChat();
            else if (AtChest && Layout.PicksLogo) PickLogo(false);
            else if ((Open & Open.Bag) != 0) ShutBag();
            else if (Talks || Trading || Reads) EndTalk();
            else BeginPause();
        }
        else if (input.Pressed(Buttons.B))
        {
            if (Paused) EndPause();
            else if (MapOpen) ShutMap();
            else if (Chat.IsOpen) ShutChat();
            else if (AtChest && Layout.PicksLogo) PickLogo(false);
            else if ((Open & Open.Bag) != 0) ShutBag();
            else if (Talks || Trading || Reads) EndTalk();
        }
        PutBackIfShut();

        if (Paused)
        {
            PauseInput(input);
            return Taken.Pointer | Taken.Keyboard | Taken.Numbers | Taken.Wheel | Taken.Pad | Taken.Sticks;
        }

        // The map: M or the left stick pressed down takes it out and puts it away; J the same with the page of what people have asked for.
        BookPage? page = input.Pressed(Keys.M) && !Chat.IsOpen || input.Pressed(Buttons.LeftStick) ? BookPage.Map : input.Pressed(Keys.J) && !Chat.IsOpen ? BookPage.Errands : null;
        if (page is { } opens && player.Alive && !Talks && !Trading && !Reads)
        {
            if (MapOpen && Page == opens) ShutMap();
            else if (MapOpen) TurnTo(opens);
            else
            {
                if (Chat.IsOpen) ShutChat();
                OpenBook(opens);
            }
            return taken | Taken.Keyboard | Taken.Pointer | Taken.Pad | Taken.Sticks;
        }
        if (MapOpen) return taken | BookInput(input, seconds);

        // The chat: while it is open, every key is the line's, and the gamepad's too.
        if (Chat.IsOpen)
        {
            ChatInput(input, clipboard);
            Hover = Layout.At(input.MouseX, input.MouseY, Open) is { Kind: SpotKind.ChatField } field ? field : Spot.World;
            return taken | Taken.Keyboard | Taken.Pointer | Taken.Numbers | Taken.Wheel | Taken.Pad | Taken.Sticks;
        }
        if (input.Pressed(Keys.Enter) || input.Pressed(Keys.OemQuestion) || input.Pressed(Keys.Divide))
        {
            OpenChat(input.Pressed(Keys.Enter) ? "" : "/");
            Hover = Spot.World;
            return taken | Taken.Keyboard | Taken.Pointer | Taken.Pad | Taken.Sticks;
        }

        // Whoever talks with somebody has no bag open, and looks at nothing else.
        if (Talks || Trading || Reads)
        {
            if ((open & Open.Bag) != 0) ShutBag();
            Relayout();
            return taken | (Trading ? TradeInput(input) : Reads ? BoardInput(input) : TalkInput(input));
        }
        (traded, readBefore) = (false, false);

        // What the bag holds put away into the chests nearby, wherever one stands (decision 0208).
        if (input.Pressed(Keys.Q) && player.Alive) PutAway();

        // A chest's window, a station, and the bag.
        if (AtChest) taken |= ChestKeys(input);
        taken |= StationKeys(input, player);
        if (input.Pressed(Keys.Tab) || input.Pressed(Keys.I) || input.Pressed(Keys.C) || input.Pressed(Buttons.Back))
        {
            if ((Open & Open.Bag) != 0) ShutBag();
            else if (player.Alive) OpenBag();
        }
        PutBackIfShut();
        Bag bag = ShownBag();

        Hover = Layout.At(input.MouseX, input.MouseY, Open);
        taken |= PointerInput(input, bag);
        if ((Open & Open.Bag) != 0) taken |= PadInput(input) | Taken.Pointer | Taken.Pad;
        GoOnMaking(input, seconds);
        return taken;
    }

    // A stack lifted while the bag is shut goes back at the next tick: on shutting it, once a world is opened,
    // after dying, whatever else is open.
    void PutBackIfShut()
    {
        if ((Open & Open.Bag) == 0 && !session!.Player.Bag.Lifted.IsEmpty && !session.Orders.Waits(OrderKind.PutBack))
            session.Orders.Add(Order.PutBack());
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
        [Buttons.A, Buttons.B, Buttons.X, Buttons.Y, Buttons.Back, Buttons.Start, Buttons.DPadUp, Buttons.DPadDown, Buttons.DPadLeft, Buttons.DPadRight, Buttons.LeftShoulder, Buttons.RightShoulder, Buttons.LeftStick];

    Taken PointerInput(InputState input, Bag bag)
    {
        bool bagOpen = (Open & Open.Bag) != 0, shift = input.Down(Keys.LeftShift) || input.Down(Keys.RightShift);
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

        // Whose a press is from here on is kept by Update.
        Taken taken = bagOpen ? Taken.Pointer : Taken.None;

        // A number key over a slot of the open bag swaps it with that slot of the hotbar.
        if (bagOpen && Hover.Kind == SpotKind.Slot)
        {
            for (int n = 0; n < NumberKeys.Length; n++)
                if (input.Pressed(NumberKeys[n])) session!.Orders.Add(Order.Swap(Hover.Index, n));
            taken |= Taken.Numbers;
        }
        if (bagOpen && Hover.IsInterface) taken |= Taken.Wheel;
        // The wheel over the recipes scrolls them, a row a notch.
        if (Crafting && Layout.RecipesPanel.Contains(input.MouseX, input.MouseY) && input.WheelNotches != 0)
            Layout.RecipeTop -= input.WheelNotches;
        // And over a chest that has more rows than are seen, those (decision 0207).
        if (AtChest && Layout.ChestPanel.Contains(input.MouseX, input.MouseY) && input.WheelNotches != 0)
            Layout.ChestTop -= input.WheelNotches;
        return taken;
    }

    void LeftPress(Bag bag, bool shift)
    {
        bool bagOpen = (Open & Open.Bag) != 0;
        if (Hover.Kind == SpotKind.ChestButton) ChestPress(Hover.Index);
        else if (Hover.Kind == SpotKind.ChestLogo) PickLogo(!Layout.PicksLogo);
        else if (Hover.Kind == SpotKind.Logo) ChooseLogo(Hover.Index);
        if (Hover.Kind is SpotKind.Tab or SpotKind.Slot or SpotKind.Recipe or SpotKind.CraftFold or SpotKind.CraftSort || (bagOpen && Hover.Kind == SpotKind.World && !bag.Lifted.IsEmpty))
            Sound(UiSounds.Click);
        if (Hover.Kind == SpotKind.PutAway) PutAway();
        if (Hover.Kind == SpotKind.Tab) SkillsPage = Hover.Index == 1;
        else if (Hover.Kind == SpotKind.Slot)
        {
            if (!bagOpen) session!.Input.Slot = Hover.Index; // a slot of the hotbar is held
            else session!.Orders.Add(shift ? Order.QuickMove(Hover.Index) : Order.Click(Hover.Index));
        }
        else if (bagOpen && Hover.Kind == SpotKind.World && !bag.Lifted.IsEmpty) session!.Orders.Add(Order.Throw());
        else if (Hover.Kind is SpotKind.Recipe or SpotKind.CraftFold or SpotKind.CraftSort) CraftingClick(Hover, five: shift);
    }

    void PutAway()
    {
        Sound(UiSounds.Click);
        session!.Orders.Add(Order.PutAway());
    }

    void RightPress(Bag bag)
    {
        if (Hover.Kind == SpotKind.Slot || (Hover.Kind == SpotKind.World && !bag.Lifted.IsEmpty)) Sound(UiSounds.Click);
        if (Hover.Kind == SpotKind.Slot) session!.Orders.Add(Order.Click(Hover.Index, right: true));
        else if (Hover.Kind == SpotKind.World && !bag.Lifted.IsEmpty) session!.Orders.Add(Order.Throw(one: true));
    }

    // The gamepad in the open bag: the d-pad moves the focus, A clicks, X clicks with the right button, Y moves a stack across.
    Taken PadInput(InputState input)
    {
        Spot was = Focus;
        if (AtChest) ChestShoulders(input);
        else ShoulderFocus(input);
        MoveFocus(input);
        // A recipe the focus moves to is scrolled into the rows shown; the wheel may scroll it out of them again.
        if (Focus != was && Focus.Kind == SpotKind.Recipe) Layout.ShowRecipe(Focus.Index);
        if (Focus != was && Focus.Kind == SpotKind.Slot) Layout.ShowSlot(Focus.Index);
        if (Focus.Kind is SpotKind.Recipe or SpotKind.CraftFold or SpotKind.CraftSort)
        {
            CraftingPad(input);
            return Taken.Pad;
        }
        if (Focus.Kind == SpotKind.ChestButton && input.Pressed(Buttons.A)) ChestPress(Focus.Index);
        else if (Focus.Kind == SpotKind.PutAway && input.Pressed(Buttons.A)) PutAway();
        else if (Focus.Kind == SpotKind.ChestLogo && input.Pressed(Buttons.A)) PickLogo(!Layout.PicksLogo);
        else if (Focus.Kind == SpotKind.Logo && input.Pressed(Buttons.A)) ChooseLogo(Focus.Index);
        if (Focus.Kind != SpotKind.Slot) return Taken.Pad;
        if (input.Pressed(Buttons.A) || input.Pressed(Buttons.X) || input.Pressed(Buttons.Y)) Sound(UiSounds.Click);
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
        // A volume goes down with the right button, or X; left and right over it move it either way, to its ends.
        else if (input.Pressed(MouseButton.Right) && Hover.Kind == SpotKind.PauseButton) Choose(Hover.Index, -1);
        else if (input.Pressed(Buttons.X) && Focus.Kind == SpotKind.PauseButton) Choose(Focus.Index, -1);
        else if (Focus.Kind == SpotKind.PauseButton && IsVolume(Focus.Index))
        {
            int way = input.Repeated(Keys.Right) || input.Repeated(Buttons.DPadRight) ? 1 : input.Repeated(Keys.Left) || input.Repeated(Buttons.DPadLeft) ? -1 : 0;
            if (way != 0) Choose(Focus.Index, way, wrap: false);
        }
    }

    static bool IsVolume(int button) => PauseMenu.Choices[button].Choice is PauseChoice.Music or PauseChoice.Sounds;

    // A button chosen; a volume's moved a step either way, round from its loudest to silence and back, or not past its ends.
    void Choose(int button, int way = 1, bool wrap = true)
    {
        if (way < 0 && !IsVolume(button)) return;
        Sound(UiSounds.Click);
        switch (PauseMenu.Choices[button].Choice)
        {
            case PauseChoice.Music:
                MusicLevel = Stepped(MusicLevel, way, wrap);
                VolumeChanged = true;
                break;
            case PauseChoice.Sounds:
                SoundLevel = Stepped(SoundLevel, way, wrap);
                VolumeChanged = true;
                break;
            case PauseChoice.GoOn:
                EndPause();
                break;
            case PauseChoice.Larger or PauseChoice.Smaller:
                // The next setting that changes the scale: a choice that would change nothing does nothing, and is drawn so.
                int setting = Layout.NextSetting(PauseMenu.Choices[button].Choice == PauseChoice.Larger ? 1 : -1);
                if (setting != SizeSetting) (SizeSetting, SizeChanged) = (setting, true);
                Layout = Made(Layout.Width, Layout.Height);
                break;
            case PauseChoice.LeaveToTitle:
                LeaveAsked = true;
                break;
            case PauseChoice.SaveAndQuit:
                QuitAsked = true;
                break;
        }
    }

    static int Stepped(int level, int way, bool wrap) =>
        wrap ? (level + way + PauseMenu.Loudest + 1) % (PauseMenu.Loudest + 1) : Math.Clamp(level + way, 0, PauseMenu.Loudest);

    void ChatInput(InputState input, Func<string>? clipboard)
    {
        LineEditor line = Chat.Line;
        line.Type(input.Typed, clipboard ?? (() => ""), complete);
        line.Move(input.Repeats(Keys.Right) - input.Repeats(Keys.Left));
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

    // Opens the bag, with all that stands round it: beside it what can be made where the player stands, or what is made at these stations alone (a bit each, Crafting.StationsNear).
    void OpenBag(uint stations = 0)
    {
        LeaveChest();
        Sound(UiSounds.Open);
        open |= Open.Bag;
        OpenRecipes(stations);
    }

    void ShutBag()
    {
        if ((open & Open.Bag) != 0 && !atChest) Sound(UiSounds.Shut); // (a chest's lid is heard)
        LeaveChest();
        open &= ~Open.Bag;
        Relayout();
    }

    void OpenChat(string begun)
    {
        ShutBag();
        Chat.Open(begun);
        open |= Open.Chat;
    }

    void ShutChat()
    {
        Chat.Shut();
        open &= ~Open.Chat;
    }

    void BeginPause()
    {
        Sound(UiSounds.Open);
        open |= Open.Paused;
        PauseBegan = true;
        Focus = Spot.PauseButton(0);
    }

    void EndPause()
    {
        Sound(UiSounds.Shut);
        open &= ~Open.Paused;
        Focus = Spot.Slot(session?.Player.Slot ?? 0);
    }
}
