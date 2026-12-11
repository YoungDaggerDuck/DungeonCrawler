// Tests of the interface through the window's own frame (tests/Support/Hands.cs), as a player plays: a press
// belongs to where it began; with the bag open the mouse is the interface's and the keys still walk; Escape
// shuts the topmost thing and then pauses; the bag worked by clicking, dragging, shift, number keys, the right
// button and throwing; the chat and the console; pausing; the gamepad; and the notes.

using Engine;
using Engine.Graphics;
using Engine.Platform;
using Game.Art;
using Engine.Testing;
using Game.Client;
using Game.Content;
using Game.Saves;
using Game.Sim;
using Game.Ui;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class InterfaceTests
{
    const int TS = World.TS;

    static Hands NewHands() => new(NewGame.Start(1));

    [Test]
    public static void APressBelongsToWhereItBegan()
    {
        Hands h = NewHands();
        (int ex, int ey) = EarthNearStart(h);
        Check.That(h.WalkTo(ex + 0.5, ey + 1.6), "The player walks up to some earth.");
        // The pick is in the first slot; begun over the hotbar's first slot and dragged onto the earth, the
        // press holds the slot and digs nothing.
        Rect first = h.Layout.Slots[0];
        h.PointAtScreen(first.CenterX, first.CenterY).Button().Frame();
        Check.Equal(0, h.Player.Slot, "A press on a slot of the hotbar holds it.");
        h.PointAtTile(ex, ey).For(1);
        h.Button(false).Frame();
        Check.That(h.Session.Digging.Count == 0 && h.World.GetTile(TileLayer.Wall, ex, ey) == Tiles.EarthWall, "Dragged out over the earth, the press that began on the hotbar struck nothing.");

        // Begun in the world, it digs, and keeps using when the pointer passes over the hotbar.
        h.PointAtTile(ex, ey).Button().For(0.2);
        Check.That(h.Session.Digging.Count > 0, "Begun over the earth, a press strikes it.");
        h.PointAtScreen(first.CenterX, first.CenterY).For(0.1);
        Check.That(h.Session.Input.UseHeld, "And still uses over the hotbar until it is let go.");
        h.Button(false).Frame();
        Check.That(!h.Session.Input.UseHeld, "And not after.");
    }

    static (int X, int Y) EarthNearStart(Hands h)
    {
        for (int r = 1; r < 12; r++)
            for (int y = -r; y <= r; y++)
                for (int x = -r; x <= r; x++)
                    if (h.World.GetTile(TileLayer.Wall, x, y) == Tiles.EarthWall && h.World.IsOpen(x, y + 1)) return (x, y);
        throw new InvalidOperationException("There is no earth near the start.");
    }

    [Test]
    public static void WithTheBagOpenTheMouseIsTheInterfacesAndTheKeysStillWalk()
    {
        Hands h = NewHands();
        h.Hold(Items.WoodPick).Tap(Keys.Tab);
        Check.That(h.Interface.Open.HasFlag(Open.Bag), "Tab opens the bag.");
        double x = h.Player.Body.X;
        h.Down(Keys.D).For(0.5).Up(Keys.D).For(0.3);
        Check.That(h.Player.Body.X > x + 10, "With the bag open, the walking keys still walk.");
        (int ex, int ey) = EarthNearStart(h);
        Check.That(h.WalkTo(ex + 0.5, ey + 1.6), "And walk up to some earth.");
        h.PointAtTile(ex, ey).Button().For(0.6).Button(false).Frame();
        Check.Equal(0, h.Session.Digging.Count, "A press over the earth with the bag open strikes nothing.");
        h.Tap(Keys.I);
        Check.That(!h.Interface.Open.HasFlag(Open.Bag), "I shuts it again.");
        h.PointAtTile(ex, ey).Button().For(0.6).Button(false).Frame();
        Check.That(h.Session.Digging.Count > 0, "And with it shut, the same press strikes the earth.");
    }

    [Test]
    public static void EscapeShutsWhatIsOnTopThenPauses()
    {
        Hands h = NewHands();
        h.Tap(Keys.Tab).Tap(Keys.Escape);
        Check.Equal(Open.None, h.Interface.Open, "Escape shuts the bag.");
        h.Tap(Keys.Enter);
        Check.Equal(Open.Chat, h.Interface.Open, "Enter opens the chat.");
        h.Tap(Keys.Escape);
        Check.Equal(Open.None, h.Interface.Open, "Escape shuts the chat.");
        h.Tap(Keys.Escape);
        Check.That(h.Interface.Paused, "With nothing open, Escape pauses.");
        h.Tap(Keys.Escape);
        Check.That(!h.Interface.Paused, "And again, it goes on.");
    }

    [Test]
    public static void TheBagIsWorkedByClicking()
    {
        Hands h = NewHands();
        Layout l = h.Layout;
        h.Tap(Keys.Tab);
        // Torches are in slot 1: lifted by a click, put down in the bag by another.
        h.ClickAt(l.Slots[1]);
        Check.Equal(new ItemStack(Items.Torch, 8), h.Player.Bag.Lifted, "A click lifts the torches.");
        h.ClickAt(l.Slots[15]);
        Check.That(h.Player.Bag[15] == new ItemStack(Items.Torch, 8) && h.Player.Bag.Lifted.IsEmpty, "A click on an empty slot of the bag puts them there.");

        // Dragged: pressed on one slot, let go on another.
        h.PointAtScreen(l.Slots[15].CenterX, l.Slots[15].CenterY).Button().Frame();
        h.PointAtScreen(l.Slots[27].CenterX, l.Slots[27].CenterY).Frame();
        h.Button(false).Frame().Frame();
        Check.That(h.Player.Bag[27] == new ItemStack(Items.Torch, 8) && h.Player.Bag[15].IsEmpty && h.Player.Bag.Lifted.IsEmpty, "Pressed on a slot and let go on another, the stack is dragged there.");

        // The right button lifts half; another right click puts one.
        h.ClickAt(l.Slots[27], right: true);
        Check.That(h.Player.Bag.Lifted == new ItemStack(Items.Torch, 4) && h.Player.Bag[27].Count == 4, "A right click lifts half.");
        h.ClickAt(l.Slots[28], right: true);
        Check.That(h.Player.Bag[28] == new ItemStack(Items.Torch, 1) && h.Player.Bag.Lifted.Count == 3, "Another puts one down.");
        h.ClickAt(l.Slots[27]);
        Check.That(h.Player.Bag[27].Count == 7 && h.Player.Bag.Lifted.IsEmpty, "A left click puts the rest onto their kind.");

        // Shift and a click moves a stack across; a number key over a slot swaps it with the hotbar.
        h.ClickAt(l.Slots[27], shift: true);
        Check.That(h.Player.Bag[1] == new ItemStack(Items.Torch, 7) && h.Player.Bag[27].IsEmpty, "Shift and a click moves the stack from the bag into the hotbar's first empty slot.");
        h.PointAtScreen(l.Slots[28].CenterX, l.Slots[28].CenterY).Tap(Keys.D5);
        Check.That(h.Player.Bag[4] == new ItemStack(Items.Torch, 1) && h.Player.Bag[28].IsEmpty, "5 over a slot swaps it with the hotbar's fifth.");
        Check.Equal(0, h.Player.Slot, "And does not hold the fifth.");

        // A click outside the bag with a stack lifted throws it; shutting the bag puts back what is lifted.
        h.ClickAt(l.Slots[4]);
        h.PointAtScreen(l.Width / 2, l.Height / 4).Click();
        Check.That(h.Session.Drops.All.Any(d => d.Item == Items.Torch && d.Count == 1) && h.Player.Bag.Lifted.IsEmpty, "Clicked outside the bag, the lifted torch is thrown.");
        h.ClickAt(l.Slots[1]);
        h.Tap(Keys.Tab).Frame();
        Check.That(h.Player.Bag[1] == new ItemStack(Items.Torch, 7) && h.Player.Bag.Lifted.IsEmpty, "Shut with a stack lifted, the bag puts it back where it came from.");
        Check.Equal(8, h.Player.Bag.CountOf(Items.Torch) + h.Session.Drops.All.Where(d => d.Item == Items.Torch).Sum(d => d.Count), "Not one torch was made or lost.");
    }

    [Test]
    public static void TheChatSendsCommandsAndKeepsTheKeys()
    {
        Hands h = NewHands();
        double x = h.Player.Body.X;
        h.Tap(Keys.Enter).Down(Keys.D).Type("d").For(0.5).Up(Keys.D);
        Check.That(Math.Abs(h.Player.Body.X - x) < 0.5, "While the chat is typed into, the walking keys type and the player stands still.");
        Check.Equal("d", h.Interface.Chat.Line.Text, "What was typed is in the line.");
        h.Type("\b/give stone 5");
        Check.Equal("/give stone 5", h.Interface.Chat.Line.Text, "Backspace takes a character out.");
        h.Tap(Keys.Enter).Frame();
        Check.Equal(5, h.Player.Bag.CountOf(Items.Stone), "Sent, the command gave the stone.");
        Check.That(!h.Interface.Chat.IsOpen, "And the chat shut.");
        Check.That(h.Interface.Chat.Log.Any(l => l.Text == "/give stone 5") && h.Interface.Chat.Log.Any(l => l.Text == "Gave 5 stone." && l.Answer == NoteKind.Reply), "The log holds the command and its answer.");

        h.Tap(Keys.Enter).Tap(Keys.Up);
        Check.Equal("/give stone 5", h.Interface.Chat.Line.Text, "Up brings back the line sent before.");
        h.Tap(Keys.Escape).Tap(Keys.Enter).Type("/he\t");
        Check.Equal("/help", h.Interface.Chat.Line.Text, "Tab completes a command's name.");
        h.Type("\b\b\b\b\b/give mo\t");
        Check.Equal("/give moss", h.Interface.Chat.Line.Text, "And an item's.");
        h.Clipboard = "/find start\nsecond line";
        h.Type(new string(LineEditor.Backspace, 20) + LineEditor.Paste).Tap(Keys.Enter).Frame();
        Check.That(h.Interface.Chat.Log.Any(l => l.Answer == NoteKind.Found && l.Text.StartsWith("The start is")), "A paste puts the clipboard's first line in, and it is sent.");
        Check.That(h.Interface.Marked != null, "What was found is marked.");

        h.Say("hello there");
        Check.That(h.Interface.Chat.Log.Any(l => l.Text == "You: hello there" && l.Answer == null), "Words that are no command are only said.");
        h.Tap(Keys.OemQuestion);
        Check.That(h.Interface.Chat.IsOpen && h.Interface.Chat.Line.Text == "/", "The / key opens the chat with a / begun.");
    }

    [Test]
    public static void PausingStopsTheTicksAndSavesOnce()
    {
        using var temp = new TempFolder("pause");
        var storage = new Storage(temp.Folder);
        using OpenedWorld opened = SavedGame.Begin(storage, 1, "w");
        var h = new Hands(opened.Session, saving: opened.Saving);
        h.For(0.5);
        Settle(opened.Saving);
        int finished = opened.Saving.Finished;
        h.Tap(Keys.Escape);
        Check.That(h.Interface.Paused, "Escape pauses.");
        long atPause = h.Session.TickNo;
        h.For(2);
        Check.Equal(atPause, h.Session.TickNo, "While paused, no tick runs.");
        Settle(opened.Saving);
        Check.Equal(finished + 1, opened.Saving.Finished, "The world was saved as the game paused.");
        Check.That(opened.Saving.Last is { Done: true }, $"And the save was written whole: {opened.Saving.Last?.Problem}");
        h.For(1);
        Settle(opened.Saving);
        Check.Equal(finished + 1, opened.Saving.Finished, "And only once.");

        // The menu still answers while paused: the interface larger, then smaller, then go on.
        Layout l = h.Layout;
        int scale = l.Scale;
        h.ClickAt(l.PauseButtons[1]);
        Check.That(h.Interface.SizeChanged || h.Interface.SizeSetting == 1, "Interface larger raises the setting.");
        Check.Equal(Math.Min(Layout.Fits(l.Width, l.Height), scale + 1), h.Layout.Scale, "And the interface is a step larger, as far as it fits.");
        h.ClickAt(h.Layout.PauseButtons[2]);
        Check.Equal(scale, h.Layout.Scale, "Smaller brings it back.");
        h.ClickAt(h.Layout.PauseButtons[0]);
        Check.That(!h.Interface.Paused, "Go on ends the pause.");
        Check.Equal(atPause + 2, h.Session.TickNo, "And the ticks go on, one a frame from the click on, with none caught up for the time paused.");
        h.Tap(Keys.Escape).ClickAt(h.Layout.PauseButtons[Array.FindIndex(PauseMenu.Choices, c => c.Choice == PauseChoice.SaveAndQuit)]);
        Check.That(h.Interface.QuitAsked, "Save and quit asks the window to close, saving.");

        Hands unsaved = NewHands();
        unsaved.Tap(Keys.Escape);
        Check.That(unsaved.Playing.Notices.Showing.Contains(Playing.NotKept), "Pausing a world that is never saved says so.");
    }

    [Test]
    public static void APlaceFoundIsMarkedWhereItIsDrawnAndHeldStillWhilePaused()
    {
        Hands h = NewHands();
        h.Say("/find stone wall").Frame();
        Check.That(h.Interface.Marked is { } m && h.World.IsWall(m.X, m.Y), "A stone wall was found and marked.");
        (int x, int y) = h.Interface.Marked!.Value;
        Rect at = h.Interface.MarkAt(h.View)!.Value;
        int s = h.View.S;
        Check.Equal((double)h.View.TileY(y) - Look.TopRise * s - 2 * s, at.Y, "A wall's mark is round its top, TopRise up the screen from its square, where it is drawn.");
        Check.Equal((x, y), h.View.TileAt(h.World, at.CenterX, at.CenterY), "So the middle of the mark is that wall, as the pointer finds it there.");

        h.Tap(Keys.Escape).For(Interface.MarkShown + 1);
        Check.That(h.Interface.MarkAt(h.View) == null, "Paused, the mark is not drawn under the veil.");
        Check.That(h.Interface.Marked != null, "And its time does not run while paused.");
        h.Tap(Keys.Escape).Frame();
        Check.That(h.Interface.MarkAt(h.View) != null, "It shows again as the game goes on.");
        h.For(Interface.MarkShown);
        Check.That(h.Interface.Marked == null, "Its ten seconds run out in play.");
    }

    [Test]
    public static void ALongLineTypedShowsThePartAboutTheCaretWithinItsField()
    {
        var lettering = new Lettering(Tests.Engine.TextTests.Tiny);
        var editor = new LineEditor();
        var fit = new LineFit();
        string words = string.Concat(Enumerable.Repeat("/give stone 5 and more words ", 8));
        editor.Type(words, () => "", _ => []);
        const int s = 2;
        double room = 120 * s;
        string typed = editor.Text;
        Check.Equal(LineEditor.Longest, typed.Length, "A line typed is kept to the longest a line may be.");
        (string part, double caret) = fit.Fit(lettering, editor, room, s);
        Check.That(lettering.Measure(part, s) <= room + 0.5 && part.Length > 0 && typed.EndsWith(part, StringComparison.Ordinal),
            $"With the caret at the end of a long line, its end shows, and no wider than the field ({lettering.Measure(part, s)} of {room}).");
        Check.Near(lettering.Measure(part, s), caret, 1, "The caret is at the end of what shows.");
        editor.Type(LineEditor.Home.ToString(), () => "", _ => []);
        (part, caret) = fit.Fit(lettering, editor, room, s);
        Check.That(typed.StartsWith(part, StringComparison.Ordinal) && part.Length > 0 && part.Length < typed.Length && lettering.Measure(part, s) <= room + 0.5,
            "With the caret at the start, the start shows, and what is after it stops at the field's edge: none spills past it.");
        Check.Equal(0.0, caret, "And the caret is at the field's left.");
        for (int i = 0; i < 40; i++) editor.Move(1);
        (part, caret) = fit.Fit(lettering, editor, room, s);
        Check.That(lettering.Measure(part, s) <= room + 0.5 && caret <= room && caret > 0, "In the middle, the caret shows inside the field.");
    }

    [Test]
    public static void AChoiceOfSizeThatWouldChangeNothingDoesNothing()
    {
        // At the least window the interface is already as large as fits: "larger" can do nothing, and says so.
        var h = new Hands(NewGame.Start(1), wide: Layout.LeastWidth, high: Layout.LeastHeight);
        h.Tap(Keys.Escape);
        int scale = h.Layout.Scale;
        Check.That(!PauseView.Does(h.Layout, 1) && PauseView.Does(h.Layout, 2), "Interface larger is drawn as doing nothing; smaller is not.");
        h.ClickAt(h.Layout.PauseButtons[1]);
        Check.That(h.Interface.SizeSetting == 0 && !h.Interface.SizeChanged && h.Layout.Scale == scale, "Clicked, it changes neither the setting nor the scale.");
        h.ClickAt(h.Layout.PauseButtons[2]);
        Check.That(h.Interface.SizeSetting == -1 && h.Layout.Scale == scale - 1, "Smaller makes it smaller.");
        Check.That(!PauseView.Does(h.Layout, 2), "And then can go no smaller.");
        h.ClickAt(h.Layout.PauseButtons[2]);
        Check.Equal(-1, h.Interface.SizeSetting, "So clicked again, it keeps the setting where the scale last changed.");
        h.ClickAt(h.Layout.PauseButtons[1]);
        Check.That(h.Interface.SizeSetting == 0 && h.Layout.Scale == scale, "Larger brings it back at once.");
    }

    [Test]
    public static void APauseWhileASaveIsBeingWrittenSavesWhenItHasFinished()
    {
        using var temp = new TempFolder("pause-busy");
        var storage = new Storage(temp.Folder);
        // The hold is made before the world, so that it is put away after it: the world, let go, waits for the
        // save the hold has let go of, and only then is the hold put away, failing checks or not.
        using var hold = new ManualResetEventSlim(false);
        using OpenedWorld opened = SavedGame.Begin(storage, 1, "w");
        var h = new Hands(opened.Session, saving: opened.Saving);
        h.For(0.5);
        Settle(opened.Saving);
        int finished = opened.Saving.Finished;

        // A save held on the worker, so that it is surely still being written as the game pauses. Whatever the
        // checks find, the hold is let go before the world is, or letting the world go would wait for it for ever.
        opened.Saving.HoldWrites = hold;
        try
        {
            Check.That(h.Playing.Save(), "A save is begun, as every 45 s of play begins one.");
            Check.That(opened.Saving.Busy, "Held, it is still being written.");
            h.Down(Keys.Escape).Frame().Up(Keys.Escape).Frame();
            Check.That(h.Interface.Paused, "The game pauses while it is written.");
            Check.That(h.Playing.SaveWaits, "The save wanted on pausing waits for the one being written: it is not skipped.");
            h.For(0.5);
            Check.That(h.Playing.SaveWaits && opened.Saving.Finished == finished, "It waits as long as that one is written, paused as the game is.");
        }
        finally
        {
            opened.Saving.HoldWrites = null;
            hold.Set();
        }

        // Let go, the save written finishes, and the pause's is begun after it.
        Settle(opened.Saving);
        h.Frame();
        Settle(opened.Saving);
        Check.That(!h.Playing.SaveWaits, "Once the save being written has finished, the one wanted on pausing is begun.");
        Check.Equal(finished + 2, opened.Saving.Finished, "Two saves were written: the one being written, and the pause's after it; none was skipped.");
        h.Tap(Keys.Escape);
        Check.That(!h.Interface.Paused, "And the game goes on.");
    }

    // Waits for a save being written, and puts it into effect.
    static void Settle(Saving saving)
    {
        while (saving.Busy) Thread.Sleep(2);
        saving.Poll();
    }

    [Test]
    public static void TheGearPageSwapsToTheSkillsByATabOrAShoulder()
    {
        Hands h = NewHands();
        h.Tap(Keys.Tab).Frame();
        Layout l = h.Layout;
        Check.That(h.Interface.Open.HasFlag(Open.Bag) && !h.Interface.SkillsPage, "The bag opens on the gear.");
        Rect headSlot = l.Slots[Bag.FirstGear];
        Check.Equal(Spot.Slot(Bag.FirstGear), l.At(headSlot.CenterX, headSlot.CenterY, h.Interface.Open), "The gear's slots can be pointed at.");

        h.ClickAt(l.Tabs[1]);
        Check.That(h.Interface.SkillsPage && h.Interface.Open.HasFlag(Open.Skills), "A click on the second tab shows the skills.");
        Check.That(l.At(headSlot.CenterX, headSlot.CenterY, h.Interface.Open).Kind != SpotKind.Slot, "Where the gear was, no slot can be clicked while the skills show.");
        h.ClickAt(l.Tabs[0]);
        Check.That(!h.Interface.SkillsPage, "A click on the first shows the gear again.");

        h.Press(Buttons.LeftShoulder);
        Check.That(h.Interface.SkillsPage, "The gamepad's left shoulder swaps to the skills.");
        h.Press(Buttons.LeftShoulder);
        Check.That(!h.Interface.SkillsPage, "And swaps back (the right one goes to and from the crafting window).");
        h.Tap(Keys.Tab).Frame();
        Check.That(!h.Interface.Open.HasFlag(Open.Bag) && !h.Interface.Open.HasFlag(Open.Skills), "Shut, neither page is open.");
    }

    [Test]
    public static void TheGamepadWorksTheBag()
    {
        Hands h = NewHands();
        h.Press(Buttons.Back);
        Check.That(h.Interface.Open.HasFlag(Open.Bag) && h.Interface.Focus == Spot.Slot(h.Player.Slot), "Back opens the bag, with the focus on the slot held.");
        Check.That(h.Interface.PadLast, "And the focus is shown, the pointer hidden.");
        h.Press(Buttons.DPadRight);
        Check.Equal(Spot.Slot(1), h.Interface.Focus, "The d-pad moves the focus along the row.");
        h.Press(Buttons.A);
        Check.Equal(new ItemStack(Items.Torch, 8), h.Player.Bag.Lifted, "A lifts the torches.");
        h.Press(Buttons.DPadUp);
        Check.Equal(Spot.Slot(31), h.Interface.Focus, "Up from the hotbar is the bag's bottom row, in the same column.");
        h.Press(Buttons.X);
        Check.That(h.Player.Bag[31] == new ItemStack(Items.Torch, 1) && h.Player.Bag.Lifted.Count == 7, "X puts one down.");
        h.Press(Buttons.DPadDown).Press(Buttons.A);
        Check.That(h.Player.Bag[1].Count == 7 && h.Player.Bag.Lifted.IsEmpty, "A puts the rest back down.");
        h.Press(Buttons.Y);
        Check.That(h.Player.Bag[1].IsEmpty && h.Player.Bag[31].Count == 8, "Y moves the stack into the bag, onto its kind.");
        int held = h.Player.Slot;
        h.Press(Buttons.RightShoulder).Press(Buttons.RightShoulder).Press(Buttons.LeftShoulder).Press(Buttons.LeftShoulder);
        Check.Equal(held, h.Player.Slot, "While the bag is open, the shoulders leave the slot held alone.");
        Check.That(h.Interface.Crafting && h.Interface.Focus.Kind == SpotKind.Slot, "The right shoulder went to the crafting window and back to the slot it left.");
        h.Press(Buttons.DPadUp).Press(Buttons.A);
        Check.Equal(8, h.Player.Bag.Lifted.Count, "Lifted again from the bag.");
        h.Press(Buttons.Start);
        Check.That(h.Interface.Paused && h.Interface.Open.HasFlag(Open.Bag), "Start pauses, with the bag still open under the menu.");
        h.Press(Buttons.Start);
        h.Press(Buttons.B).Frame();
        Check.That(!h.Interface.Open.HasFlag(Open.Bag) && h.Player.Bag[31] == new ItemStack(Items.Torch, 8) && h.Player.Bag.Lifted.IsEmpty, "B shuts the bag and puts back what was lifted, where it came from.");
        h.PointAtScreen(10, 10).Frame().PointAtScreen(30, 30).Frame();
        Check.That(!h.Interface.PadLast, "Once the mouse moves, the pointer is shown again.");
    }

    [Test]
    public static void ALevelGainedIsShownAmongTheNotes()
    {
        Hands h = NewHands();
        h.For(0.2);
        h.Player.Train(Skill.Digging, Skills.ExperienceFor(2));
        h.Frame();
        NoteLine? line = h.Interface.Notes.Lines.FirstOrDefault(n => n.Kind == NoteKind.LevelUp);
        Check.That(line != null, "A level gained is among the notes the heads-up display shows.");
        (string text, Rgba colour) = NotesView.Said(line!);
        Check.Equal("Digging is now level 2.", text, "It says the skill and the level.");
        Check.Equal(InterfaceArt.Gain, colour, "In the tone of a gain, neither the letters' nor a warning's.");
        Check.That(InterfaceArt.Gain != InterfaceArt.Letters && InterfaceArt.Gain != InterfaceArt.Warning, "That tone is its own.");
        h.For(Notes.Shown + 0.5);
        Check.That(h.Interface.Notes.Lines.All(n => n.Kind != NoteKind.LevelUp), "And it fades as the other notes do.");
    }

    [Test]
    public static void NotesAddUpAndFadeOnRealTime()
    {
        var notes = new Notes();
        notes.Take(new Note(NoteKind.Took, Item: Items.Earth, Count: 2));
        notes.Tick(1);
        notes.Take(new Note(NoteKind.Took, Item: Items.Earth, Count: 3));
        Check.That(notes.Lines.Count == 1 && notes.Lines[0].Count == 5, "Earth taken up a moment apart is one line: +5.");
        notes.Tick(Notes.AddsWithin + 0.5);
        notes.Take(new Note(NoteKind.Took, Item: Items.Earth, Count: 1));
        Check.That(notes.Lines.Count == 2 && notes.Lines[0].Count == 1, "Taken up long after, it is a line of its own.");
        for (int i = 0; i < 30; i++) notes.Take(new Note(NoteKind.NoRoom, Item: Items.Stone, Count: 4));
        Check.Equal(1, notes.Lines.Count(l => l.Kind == NoteKind.NoRoom), "No room, said every tick, is shown once.");
        notes.Take(new Note(NoteKind.Reply, "Gave 1 torch."));
        Check.That(notes.Lines.All(l => l.Kind != NoteKind.Reply), "The console's answers are the chat's, not the column's.");
        Check.Equal(1.0, Notes.Fade(notes.Lines[0]), "A new line is shown whole.");
        notes.Tick(Notes.Shown - 0.5);
        Check.That(Notes.Fade(notes.Lines[0]) is > 0.4 and < 0.6, "Half a second before it goes, it is half faded.");
        notes.Tick(1);
        Check.Equal(0, notes.Lines.Count, "Then it is gone.");
    }

    [Test]
    public static void WhatIsHeldIsNamedForAMomentWhenItChanges()
    {
        Hands h = NewHands();
        h.Frame();
        h.Tap(Hands.SlotKeys[1]).Frame();
        Check.That(h.Interface.HeldName == "Torch" && h.Interface.HeldFor > 1.5, "Holding the torches names them.");
        h.For(Interface.HeldShown);
        Check.Equal(0.0, h.Interface.HeldFor, "A moment later the name is gone.");
    }

    [Test]
    public static void TimePassingRunsExtraTicksAFrame()
    {
        Hands h = NewHands();
        h.Say("/time pass 30s");
        long before = h.Session.TickNo;
        int frames = 0;
        while (h.Session.Passing > 0 && frames < 100) { h.Frame(); frames++; }
        Check.That(frames <= 4, $"Thirty seconds pass in a few frames ({frames}), at most {Playing.MostPassingTicks} ticks a frame.");
        Check.That(h.Session.TickNo - before >= 30 * 60, "And thirty seconds of ticks ran.");
    }
}
