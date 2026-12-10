// Input's three steps (engine guide §9): what the hardware did (InputState), what that means now (Controls),
// and the intents the simulation reads (PlayerInput). And the fixed tick (§7), and the hotbar's layout.
// Frames of input are fed in as plain data, so none of this needs a window.

using Engine;
using Engine.Input;
using Engine.Testing;
using Game.Client;
using Game.Content;
using Game.Gen;
using Game.Input;
using Game.Rendering;
using Game.Sim;
using Game.Ui;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class ControlsTests
{
    const int TS = World.TS;

    static readonly TextMap Room = new(
        "########",
        "#......#",
        "#..@...#",
        "#...e..#",
        "#......#",
        "########");

    // The view of a window 384 by 288 at scale 3, its corner on the world's corner: the map fills it.
    static readonly View Window = new(8 * TS * 3, 6 * TS * 3, 3, 0, 0);

    static InputFrame Frame(Keys[]? keys = null, int x = 0, int y = 0, bool left = false, bool right = false, int wheel = 0) =>
        new() { Keys = new HashSet<Keys>(keys ?? []), MouseX = x, MouseY = y, LeftButton = left, RightButton = right, Wheel = wheel };

    [Test]
    public static void KeysWalkAndThePointerAims()
    {
        var play = new Play(Room);
        var input = new InputState();
        var controls = new Controls();

        input.Feed(Frame([Keys.W, Keys.D], x: 5 * TS * 3 + 6, y: 1 * TS * 3 + 9));
        controls.Frame(input, Window, play.Session);
        Check.Equal(1.0, play.Session.Input.MoveX, "D walks east.");
        Check.Equal(-1.0, play.Session.Input.MoveY, "W walks north.");
        Check.Near(5 * TS + 2, play.Session.Input.AimX, 1e-9, "The aim is the ground under the pointer.");
        Check.Near(1 * TS + 3, play.Session.Input.AimY, 1e-9, "Down the screen too.");

        input.Feed(Frame([Keys.Left, Keys.Down]));
        controls.Frame(input, Window, play.Session);
        Check.That(play.Session.Input.MoveX == -1 && play.Session.Input.MoveY == 1, "The arrow keys walk too.");
        input.Feed(Frame([Keys.A, Keys.D]));
        controls.Frame(input, Window, play.Session);
        Check.Equal(0.0, play.Session.Input.MoveX, "Two opposite keys held cancel.");
    }

    [Test]
    public static void PointingAtAWallsCapAimsAtTheWall()
    {
        var play = new Play(Room);
        var input = new InputState();
        var controls = new Controls();
        // The wall at (4, 3) has open ground south of it: its cap lies over the foot of the tile (4, 2).
        input.Feed(Frame(x: 4 * TS * 3 + 20, y: (3 * TS - 2) * 3));
        controls.Frame(input, Window, play.Session);
        Check.Equal(4, Num.FloorToInt(play.Session.Input.AimX / TS), "The aim is in the wall's column.");
        Check.Equal(3, Num.FloorToInt(play.Session.Input.AimY / TS), "And in the wall's row, though the pointer is over the tile north of it.");
    }

    [Test]
    public static void APressIsKeptUntilAStepHasSeenIt()
    {
        var play = new Play(Room).Give(Items.Torch, 2).Hold(Items.Torch);
        play.Step(GameSession.Tick);
        var input = new InputState();
        var controls = new Controls();
        int x = 4 * TS * 3 + 20, y = 1 * TS * 3 + 20;

        // The button goes down and up again within two frames, with no tick between them.
        input.Feed(Frame(x: x, y: y, left: true));
        controls.Frame(input, Window, play.Session);
        input.Feed(Frame(x: x, y: y));
        controls.Frame(input, Window, play.Session);
        Check.That(play.Session.Input.UsePressed, "The press is still there for the step that comes next.");
        Check.That(!play.Session.Input.UseHeld, "Though the button is no longer held.");
        play.Session.Step();
        Check.That(!play.Session.Input.UsePressed, "A step spends it.");

        input.Feed(Frame([Keys.E]));
        controls.Frame(input, Window, play.Session);
        input.Feed(Frame());
        controls.Frame(input, Window, play.Session);
        Check.That(play.Session.Input.InteractPressed, "Interact is kept the same way.");
    }

    [Test]
    public static void NumberKeysTheWheelAndAClickChooseTheSlot()
    {
        var play = new Play(Room);
        var input = new InputState();
        var controls = new Controls();

        input.Feed(Frame([Keys.D4]));
        controls.Frame(input, Window, play.Session);
        play.Session.Step();
        Check.Equal(3, play.Player.Slot, "The key 4 holds the fourth slot.");
        input.Feed(Frame([Keys.D0]));
        controls.Frame(input, Window, play.Session);
        play.Session.Step();
        Check.Equal(9, play.Player.Slot, "The key 0 holds the tenth.");

        input.Feed(Frame(wheel: -120));
        controls.Frame(input, Window, play.Session);
        play.Session.Step();
        Check.Equal(0, play.Player.Slot, "The wheel turned towards the hand steps on one slot, round from the last to the first.");
        input.Feed(Frame(wheel: 120));
        controls.Frame(input, Window, play.Session);
        play.Session.Step();
        Check.Equal(8, play.Player.Slot, "Turned two notches away, it steps back two.");

        // A click on the hotbar holds that slot and does not reach the world.
        HotbarLayout layout = HotbarLayout.For(Window.Width, Window.Height, Window.S);
        Rect sixth = layout.Slots[5];
        int cx = (int)sixth.CenterX, cy = (int)sixth.CenterY;
        Check.Equal(5, layout.SlotAt(cx, cy), "The layout finds the slot under a point.");
        Check.That(layout.Covers(cx, cy), "And says the point is the interface's.");
        input.Feed(Frame(wheel: 120, x: cx, y: cy, left: true));
        controls.Frame(input, Window, play.Session, overInterface: true);
        Check.That(!play.Session.Input.UseHeld && !play.Session.Input.UsePressed, "A click over the interface is not a use in the world.");
    }

    [Test]
    public static void TheHotbarIsCentredAlongTheFootOfTheWindowOnItsOwnGrid()
    {
        foreach ((int w, int h, int s) in new[] { (1280, 720, 3), (1920, 1080, 4), (641, 363, 2) })
        {
            HotbarLayout layout = HotbarLayout.For(w, h, s);
            Check.Equal(Hotbar.Slots, layout.Slots.Length, "There is a place for each slot.");
            double left = layout.Slots[0].X, right = w - layout.Slots[^1].Right;
            Check.That(Math.Abs(left - right) <= s, $"At {w} by {h} the row is centred, to within a pixel of its art ({left} and {right}).");
            Check.Near(h - HotbarLayout.Foot * s, layout.Slots[0].Bottom, 1e-9, "It sits a little above the foot of the window.");
            foreach (Rect slot in layout.Slots)
            {
                Check.Equal(0.0, slot.X % s, "Every slot starts on a whole pixel of the interface's art.");
                Check.Equal((double)HotbarLayout.SlotSize * s, slot.W, "Every slot is as wide as its picture, scaled.");
            }
            Check.Equal(-1, layout.SlotAt(2, 2), "A point far from the row is over no slot.");
        }
    }

    [Test]
    public static void TheRightStickAimsFromThePlayerUntilThePointerMoves()
    {
        var play = new Play(Room);
        var input = new InputState();
        var controls = new Controls();
        input.Feed(new InputFrame { PadConnected = true, RightX = 1, RightY = 0, LeftX = 0.1, LeftY = -0.9 });
        controls.Frame(input, Window, play.Session);
        Check.That(controls.StickAims, "A pushed right stick takes the aim.");
        Check.Near(play.Player.Body.X + Player.Reach - TS / 2.0, play.Session.Input.AimX, 1e-6, "Pushed right to the rim, it aims east at the edge of reach.");
        Check.Near(play.Player.Body.Y, play.Session.Input.AimY, 1e-6, "And level with the player.");
        Check.That(play.Session.Input.MoveY < -0.8 && play.Session.Input.MoveX is > 0 and < 0.2, "The left stick walks, as far each way as it is pushed.");

        // At rest the stick keeps the last aim; a moved pointer takes it back.
        input.Feed(new InputFrame { PadConnected = true });
        controls.Frame(input, Window, play.Session);
        Check.That(controls.StickAims, "A stick at rest still aims where it last pointed.");
        input.Feed(new InputFrame { MouseX = (2 * TS + 5) * 3, MouseY = (3 * TS + 4) * 3 }); // open floor
        controls.Frame(input, Window, play.Session);
        Check.That(!controls.StickAims, "Moving the pointer takes the aim back.");
        Check.Near(2 * TS + 5, play.Session.Input.AimX, 1e-9, "And the aim is under the pointer again.");

        input.Feed(new InputFrame { PadConnected = true, RightTrigger = 0.9, PadButtons = Buttons.RightShoulder });
        controls.Frame(input, Window, play.Session);
        Check.That(play.Session.Input.UseHeld && play.Session.Input.UsePressed, "The right trigger is use.");
        Check.Equal(1, play.Session.Input.Slot, "The right shoulder steps on a slot.");
    }

    [Test]
    public static void AStickHasADeadZoneAndALostWindowLetsEverythingGo()
    {
        var input = new InputState();
        input.Feed(new InputFrame { LeftX = 0.1, LeftY = 0.1 });
        Check.Equal((0.0, 0.0), input.LeftStick, "A stick barely off its rest counts as at rest.");
        input.Feed(new InputFrame { LeftX = 1, LeftY = 0 });
        Check.Near(1, input.LeftStick.X, 1e-9, "At the rim it is 1.");
        input.Feed(new InputFrame { LeftX = InputState.DeadZone + (1 - InputState.DeadZone) / 2 });
        Check.Near(0.5, input.LeftStick.X, 1e-9, "Half way from the dead zone to the rim it is a half.");

        input.Feed(Frame([Keys.W], left: true));
        Check.That(input.Down(Keys.W) && input.Pressed(Keys.W) && input.Pressed(MouseButton.Left), "A key and a button that have just gone down are down and pressed.");
        input.Feed(Frame([Keys.W], left: true));
        Check.That(input.Down(Keys.W) && !input.Pressed(Keys.W), "Held for a second frame, they are down and no longer pressed.");
        input.Read(active: false);
        Check.That(!input.Down(Keys.W) && input.Released(Keys.W) && input.Released(MouseButton.Left), "When the window is not the one in front, everything counts as let go.");
    }

    [Test]
    public static void TheSameSecondIsSixtyTicksAtAnyFrameRate()
    {
        foreach (int rate in new[] { 30, 60, 144, 500 })
        {
            var ticker = new Ticker();
            int ticks = 0;
            for (int frame = 0; frame < rate; frame++)
            {
                ticks += ticker.Advance(1.0 / rate);
                Check.That(ticker.Between is >= 0 and < 1, "What is left between ticks is less than a tick.");
            }
            Check.That(Math.Abs(ticks - 60) <= 1, $"A second of frames at {rate} a second is sixty ticks ({ticks}).");
        }
        var slow = new Ticker();
        Check.Equal(6, slow.Advance(3.0), "A frame of three seconds is cut to a tenth of one: the game slows, it never spirals.");
        Check.Equal(0, new Ticker().Advance(-1), "Time never runs backwards.");
    }

    [Test]
    public static void TheSceneShowsTheSessionBetweenItsTicks()
    {
        var art = new global::Game.Art.ArtLibrary();
        var play = new Play(Room).Give(Items.WoodPick).Hold(Items.WoodPick);
        var scene = new Scene(art);
        play.Walk(1, 0).PointAt(4, 3).Step(0.5);
        double before = play.Player.PreviousX, now = play.Player.Body.X;
        Check.That(now > before, "The player has moved in the last tick.");

        scene.Build(play.Session, 0.25);
        Check.Near(before + (now - before) * 0.25, scene.PlayerX, 1e-9, "A quarter of the way to the next tick, the player is drawn a quarter of the way along.");
        Check.That(ReferenceEquals(scene.Movers[0].Picture, scene.Figure(Heading.East)), "Walking east, the figure is its side.");
        Check.Near(play.Player.Body.Y + play.Player.Body.HalfH, scene.Movers[0].Y, 1e-9, "The figure stands on the south edge of its feet.");
        Check.Equal(1, scene.Lights.Count, "The player carries a light.");
        Check.That(scene.Marks.Any(m => ReferenceEquals(m.Picture, art.TargetMark(global::Game.Art.Look.BlockHigh)) && m.Y == 3 * TS - global::Game.Art.Look.TopRise),
            "The wall aimed at, within reach, is marked: round its top and its face, from where its top is drawn.");
        Check.That(!ReferenceEquals(scene.Figure(Heading.East), scene.Figure(Heading.West)), "Facing west is the side mirrored.");

        play.Walk(0, 0).Use().Step(0.1);
        scene.Build(play.Session, 0);
        Check.That(scene.Marks.Any(m => ReferenceEquals(m.Picture, art.Cracks(1))), "A wall that has been struck shows cracks.");
        play.Session.Drops.Spawn(Items.Earth, 1, 2.5 * TS, 1.5 * TS);
        scene.Build(play.Session, 0);
        Check.Equal(2, scene.Movers.Count, "A drop on the ground is drawn.");
        Check.That(ReferenceEquals(scene.Movers[1].Picture, art.Item(Items.Earth)), "As its item's picture.");

        foreach (ItemKind item in Items.All.Skip(1))
            Check.That(art.Item(item.Id).Width is > 0 and <= HotbarLayout.SlotSize - 2, $"The item '{item.Name}' has a picture that fits a slot.");
        foreach (CreatureKind creature in Creatures.All.Skip(1))
            foreach (global::Game.Art.Facing facing in Enum.GetValues<global::Game.Art.Facing>())
                Check.That(art.Creature(creature.Id, facing).Width > 0, $"The creature '{creature.Name}' has a picture facing {facing}.");

        Mob mob = play.Spawn(Creatures.Mossback, 5.5, 4.5);
        play.Session.Flight.Loose(Shots.Named("arrow")!, play.Player, 2 * TS, 4 * TS, 1, 0);
        scene.Build(play.Session, 0);
        Check.That(scene.Movers.Any(m => m.Order == 3 && m.Id == mob.Id), "A creature is drawn.");
        Check.That(scene.Movers.Any(m => m.Order == 5 && ReferenceEquals(m.Picture, art.Arrow(0))), "A shot flying east is drawn as an arrow pointing east.");
    }
}
