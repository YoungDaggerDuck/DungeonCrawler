// What the hardware's input means now (engine guide §9): the second of input's three steps. It turns keys, the
// mouse and a gamepad into the player's intents, which are all the simulation reads (Game.Sim's PlayerInput).
//
//   walk        W A S D or the arrow keys; the left stick
//   dash        the same way twice, quickly (TwoSteps.cs), for whoever wears what lets them (decision 0149)
//   aim         the pointer; or the right stick, which aims from the player out to their reach
//   use         the left mouse button; the right trigger
//   second use  the right mouse button
//   interact    E; the A button
//   hotbar      1 to 9 and 0; the wheel; the shoulder buttons
//
// Keys go by their place on the keyboard, so W A S D is the same four keys on every layout.
//
// A press is kept until a step has seen it: Frame only ever adds presses to the intents, and the session
// spends them when it steps. Whichever of the pointer and the right stick moved last is the one that aims.
//
// The interface acts on input first (Game.Ui's Interface), and says what it took (Taken): the mouse's buttons
// while a press of them is its own or a window is open, every key while the chat is typed into, the number
// keys over a slot of the open bag, the wheel over a window, the gamepad's buttons while the bag or the chat is
// open, the sticks while the chat is, and the right trigger while a pull of it is its own. What it took is left
// alone here; the aim still follows the pointer, and with the bag open the sticks still walk and aim.

using Engine.Input;
using Game.Content;
using Game.Rendering;
using Game.Sim;
using Game.Ui;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Game.Input;

public sealed class Controls
{
    static readonly Keys[] SlotKeys = [Keys.D1, Keys.D2, Keys.D3, Keys.D4, Keys.D5, Keys.D6, Keys.D7, Keys.D8, Keys.D9, Keys.D0];

    readonly TwoSteps twoSteps = new();
    bool stickAims;
    double stickX, stickY = 1;

    /// <summary>True while the right stick is what aims: the client then has no pointer to show a mark under.</summary>
    public bool StickAims => stickAims;

    /// <summary>How far it is pushed and which way, while it aims.</summary>
    public (double X, double Y) Stick => (stickX, stickY);

    /// <summary>Writes this frame's input into the session's intents, leaving alone what the interface took.</summary>
    public void Frame(InputState input, in View view, GameSession session, Taken taken = Taken.None)
    {
        ref PlayerInput intents = ref session.Input;
        bool keys = (taken & Taken.Keyboard) == 0, pad = (taken & Taken.Pad) == 0;
        bool left = (taken & (Taken.Pointer | Taken.LeftButton)) == 0, right = (taken & (Taken.Pointer | Taken.RightButton)) == 0;

        // Walking: keys give a whole step each way; the stick gives as much as it is pushed.
        double x = 0, y = 0;
        if (keys && (input.Down(Keys.A) || input.Down(Keys.Left))) x -= 1;
        if (keys && (input.Down(Keys.D) || input.Down(Keys.Right))) x += 1;
        if (keys && (input.Down(Keys.W) || input.Down(Keys.Up))) y -= 1;
        if (keys && (input.Down(Keys.S) || input.Down(Keys.Down))) y += 1;
        (double sx, double sy) = (taken & Taken.Sticks) != 0 ? (0, 0) : input.LeftStick;
        if (x == 0 && y == 0) (x, y) = (sx, sy);
        (intents.MoveX, intents.MoveY) = (x, y);
        if (twoSteps.Seen(input, keys, sx, sy, session.Clock)) intents.Dashes = true;

        // Aiming.
        (double rx, double ry) = (taken & Taken.Sticks) != 0 ? (0, 0) : input.RightStick;
        if (rx != 0 || ry != 0)
        {
            stickAims = true;
            (stickX, stickY) = (rx, ry);
        }
        else if (input.MouseMoved || input.Pressed(MouseButton.Left) || input.Pressed(MouseButton.Right)) stickAims = false;

        Player player = session.Player;
        if (stickAims)
        {
            // From the player out along the stick, as far as it is pushed, up to their reach; or as far as a rod in hand throws.
            double rod = player.Held.IsEmpty ? 0 : session.Angling.Throws(Items.Of(player.Held.Item));
            double reach = rod > 0 ? rod * World.TS : session.Player.Reaches - World.TS / 2.0;
            (intents.AimX, intents.AimY) = (player.Body.X + stickX * reach, player.Body.Y + stickY * reach);
        }
        else
        {
            // The tile the pointer is on, which for a wall's cap is the wall south of where it is drawn.
            (int tx, int ty) = view.TileAt(session.World, input.MouseX, input.MouseY);
            (double gx, double gy) = view.GroundAt(input.MouseX, input.MouseY);
            bool onThatTile = gx >= tx * World.TS && gx < (tx + 1) * World.TS && gy >= ty * World.TS && gy < (ty + 1) * World.TS;
            (intents.AimX, intents.AimY) = onThatTile ? (gx, gy) : ((tx + 0.5) * World.TS, (ty + 0.5) * World.TS);
        }

        bool use = (left && input.Down(MouseButton.Left)) || (pad && (taken & Taken.Trigger) == 0 && input.TriggerHeld);
        if (use && !intents.UseHeld) intents.UsePressed = true;
        intents.UseHeld = use;
        intents.SecondHeld = right && input.Down(MouseButton.Right);
        if ((taken & Taken.Interact) == 0 && ((keys && input.Pressed(Keys.E)) || (pad && input.Pressed(Buttons.A)))) intents.InteractPressed = true;

        // The hotbar: a number key holds that slot; the wheel and the shoulders step from the one held.
        if (keys && (taken & Taken.Numbers) == 0)
            for (int i = 0; i < SlotKeys.Length; i++)
                if (input.Pressed(SlotKeys[i])) intents.Slot = i;
        int step = (taken & Taken.Wheel) != 0 ? 0 : -input.WheelNotches;
        if (pad && input.Pressed(Buttons.RightShoulder)) step++;
        if (pad && input.Pressed(Buttons.LeftShoulder)) step--;
        if (step != 0) intents.Slot = (((intents.Slot ?? player.Slot) + step) % Bag.Hotbar + Bag.Hotbar) % Bag.Hotbar;
    }
}
