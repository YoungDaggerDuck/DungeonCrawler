// Tests of whose a press is (decision 0028), played with the test hands through the window's own frame: a
// press held as a window opens is the interface's until it is let go, so that it never comes back to the world
// as the window shuts; the chat takes the gamepad and the sticks while it is typed into; and on a screen faster
// than the ticks, clicks, a drag and a bag shut, opened and shut again between two ticks lose nothing.

using Engine;
using Engine.Testing;
using Game.Content;
using Game.Sim;
using Game.Ui;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class PressTests
{
    static Hands NewHands() => new(NewGame.Start(1));

    // Some earth near the start, with open ground south of it to stand on.
    static (int X, int Y) EarthNearStart(Hands h)
    {
        for (int r = 1; r < 12; r++)
            for (int y = -r; y <= r; y++)
                for (int x = -r; x <= r; x++)
                    if (h.World.GetTile(TileLayer.Wall, x, y) == Tiles.EarthWall && h.World.IsOpen(x, y + 1)) return (x, y);
        throw new InvalidOperationException("There is no earth near the start.");
    }

    // How many times the earth has been struck: each strike sounds.
    static int Strikes(Hands h) => h.Sounds.Count(s => s.StartsWith("dig-", StringComparison.Ordinal) || s.StartsWith("break-", StringComparison.Ordinal));

    [Test]
    public static void AButtonHeldAsAWindowOpensDoesNotDigWhenItShuts()
    {
        Hands h = NewHands();
        (int ex, int ey) = EarthNearStart(h);
        Check.That(h.WalkTo(ex + 0.5, ey + 1.6), "The player walks up to some earth.");
        h.PointAtTile(ex, ey).Button().For(0.5);
        Check.That(Strikes(h) > 0, "Held over the earth, the left button digs.");

        // The bag opened and shut with the button held all the while: the world does not get the press back.
        h.Tap(Keys.Tab).For(0.2).Tap(Keys.Tab);
        int struck = Strikes(h);
        h.For(1);
        Check.Equal(struck, Strikes(h), "Held through the bag opening and shutting, the button does not dig again.");
        Check.That(!h.Session.Input.UseHeld, "It is not the world's until it is let go.");
        h.Button(false).Frame().Button().For(0.5);
        Check.That(Strikes(h) > struck, "Let go and pressed again, it digs.");

        // The same for the chat, and for pausing.
        h.Tap(Keys.Enter).For(0.1).Tap(Keys.Escape);
        struck = Strikes(h);
        h.For(1);
        Check.Equal(struck, Strikes(h), "Held through the chat opening and shutting, it does not dig again.");
        h.Button(false).Frame().Button().For(0.3);
        h.Tap(Keys.Escape);
        Check.That(h.Interface.Paused, "Escape pauses with the button held.");
        h.For(0.2).Tap(Keys.Escape);
        struck = Strikes(h);
        h.For(1);
        Check.Equal(struck, Strikes(h), "Held through a pause, it does not dig when the game goes on.");
        h.Button(false).Frame();
    }

    [Test]
    public static void TheTriggerHeldAsAWindowOpensDoesNotDigWhenItShuts()
    {
        Hands h = NewHands();
        (int ex, int ey) = EarthNearStart(h);
        Check.That(h.WalkTo(ex + 0.5, ey + 1.6), "The player walks up to some earth.");
        h.PointAtTile(ex, ey).For(0.1).Trigger(1).For(0.5);
        Check.That(Strikes(h) > 0, "Pulled while the pointer is on the earth, the right trigger digs.");
        h.Press(Buttons.Back).For(0.2).Press(Buttons.Back);
        Check.That(!h.Interface.Open.HasFlag(Open.Bag), "Back opened the bag and shut it again.");
        int struck = Strikes(h);
        h.For(1);
        Check.Equal(struck, Strikes(h), "Held through the bag, the trigger does not dig again.");
        h.Trigger(0).Frame().Trigger(1).For(0.5);
        Check.That(Strikes(h) > struck, "Let go and pulled again, it digs.");
    }

    [Test]
    public static void TheChatTakesTheGamepadAndThePlayerStandsStill()
    {
        Hands h = NewHands();
        h.For(0.3);
        h.Tap(Keys.Enter);
        Check.That(h.Interface.Chat.IsOpen, "Enter opens the chat.");
        double x = h.Player.Body.X, y = h.Player.Body.Y;
        h.LeftStick(1, 0).RightStick(0, 1).Trigger(1).For(0.6);
        Check.That(Math.Abs(h.Player.Body.X - x) < 0.5 && Math.Abs(h.Player.Body.Y - y) < 0.5, "While the chat is typed into, the left stick does not walk.");
        Check.That(!h.Session.Input.UseHeld && h.Session.Input.MoveX == 0, "Nor does the trigger use, and no walking is asked for.");
        h.Press(Buttons.A);
        Check.That(h.Interface.Chat.IsOpen, "A, which uses the world, does nothing to the chat.");
        h.Press(Buttons.B);
        Check.That(!h.Interface.Chat.IsOpen, "B shuts the chat, as Escape does.");
        h.For(0.5);
        Check.That(h.Player.Body.X > x + 10, "Shut, the stick walks again.");
        Check.That(!h.Session.Input.UseHeld, "But the trigger pulled while the chat was open is not the world's until it is let go.");
        h.LetGo().Frame();
    }

    [Test]
    public static void OnAScreenFasterThanTheTicksNothingIsLostOrDoneTwice()
    {
        Hands h = NewHands();
        h.FrameSeconds = 1.0 / 144;
        Layout l = h.Layout;
        h.Say("/give stone 40").For(0.1);
        int stone = h.Player.Bag.SlotOf(Items.Stone);
        h.Tap(Keys.Tab).For(0.1);

        // Two clicks between two ticks: lifted, then put down, both carried out in the order given.
        long tick = h.Session.TickNo;
        h.ClickAt(l.Slots[stone]).ClickAt(l.Slots[25]);
        Check.That(h.Session.TickNo - tick <= 2, $"The two clicks took no more than two ticks ({h.Session.TickNo - tick}).");
        h.For(0.05);
        Check.That(h.Player.Bag[25] == new ItemStack(Items.Stone, 40) && h.Player.Bag[stone].IsEmpty && h.Player.Bag.Lifted.IsEmpty,
            "Clicked twice between ticks, the stone was lifted and put down.");

        // A drag, a frame at a time at 144 a second.
        h.PointAtScreen(l.Slots[25].CenterX, l.Slots[25].CenterY).Button().Frame();
        h.PointAtScreen(l.Slots[32].CenterX, l.Slots[32].CenterY).Frame();
        h.Button(false).Frame().For(0.05);
        Check.That(h.Player.Bag[32] == new ItemStack(Items.Stone, 40) && h.Player.Bag[25].IsEmpty && h.Player.Bag.Lifted.IsEmpty,
            "Dragged from one slot to another, the stone moved.");

        // Lifted, and the bag shut, opened and shut again before a tick ran: put back once, and nothing lost.
        h.ClickAt(l.Slots[32]);
        tick = h.Session.TickNo;
        h.Tap(Keys.Tab).Tap(Keys.Tab).Tap(Keys.Tab);
        Check.That(h.Session.TickNo - tick <= 3, $"The bag was shut, opened and shut within three ticks ({h.Session.TickNo - tick}).");
        Check.That(h.Session.Orders.Waiting.Count(o => o.Kind == OrderKind.PutBack) <= 1, "And at most one putting back waits.");
        h.For(0.1);
        Check.That(h.Player.Bag[32] == new ItemStack(Items.Stone, 40) && h.Player.Bag.Lifted.IsEmpty, "The stone went back where it was lifted from.");
        Check.Equal(40, h.Player.Bag.CountOf(Items.Stone) + h.Session.Drops.All.Where(d => d.Item == Items.Stone).Sum(d => d.Count), "Not one stone was made or lost.");
    }
}
