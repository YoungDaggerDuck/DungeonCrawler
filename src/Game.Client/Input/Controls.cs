// What the hardware's input means now (engine guide §9): the second of input's three steps. It turns keys, the
// mouse and a gamepad into the player's intents, which are all the simulation reads (Game.Sim's PlayerInput).
//
//   walk        W A S D or the arrow keys; the left stick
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

using Engine.Input;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Game.Input;

public sealed class Controls
{
    static readonly Keys[] SlotKeys = [Keys.D1, Keys.D2, Keys.D3, Keys.D4, Keys.D5, Keys.D6, Keys.D7, Keys.D8, Keys.D9, Keys.D0];

    bool stickAims;
    double stickX, stickY = 1;

    /// <summary>True while the right stick is what aims: the client then has no pointer to show a mark under.</summary>
    public bool StickAims => stickAims;

    /// <summary>
    /// Writes this frame's input into the session's intents. `overInterface` is true when the pointer is
    /// over something of the interface that took the click: then use does not reach the world.
    /// </summary>
    public void Frame(InputState input, in View view, GameSession session, bool overInterface = false)
    {
        ref PlayerInput intents = ref session.Input;

        // Walking: keys give a whole step each way; the stick gives as much as it is pushed.
        double x = 0, y = 0;
        if (input.Down(Keys.A) || input.Down(Keys.Left)) x -= 1;
        if (input.Down(Keys.D) || input.Down(Keys.Right)) x += 1;
        if (input.Down(Keys.W) || input.Down(Keys.Up)) y -= 1;
        if (input.Down(Keys.S) || input.Down(Keys.Down)) y += 1;
        (double sx, double sy) = input.LeftStick;
        if (x == 0 && y == 0) (x, y) = (sx, sy);
        (intents.MoveX, intents.MoveY) = (x, y);

        // Aiming.
        (double rx, double ry) = input.RightStick;
        if (rx != 0 || ry != 0)
        {
            stickAims = true;
            (stickX, stickY) = (rx, ry);
        }
        else if (input.MouseMoved || input.Pressed(MouseButton.Left) || input.Pressed(MouseButton.Right)) stickAims = false;

        Player player = session.Player;
        if (stickAims)
        {
            // From the player out along the stick, as far as it is pushed, up to their reach.
            double reach = Player.Reach - World.TS / 2.0;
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

        bool use = (!overInterface && input.Down(MouseButton.Left)) || input.RightTrigger > 0.5;
        if (use && !intents.UseHeld) intents.UsePressed = true;
        intents.UseHeld = use;
        intents.SecondHeld = !overInterface && input.Down(MouseButton.Right);
        if (input.Pressed(Keys.E) || input.Pressed(Buttons.A)) intents.InteractPressed = true;

        // The hotbar: a number key holds that slot; the wheel and the shoulders step from the one held.
        for (int i = 0; i < SlotKeys.Length; i++)
            if (input.Pressed(SlotKeys[i])) intents.Slot = i;
        int step = -input.WheelNotches;
        if (input.Pressed(Buttons.RightShoulder)) step++;
        if (input.Pressed(Buttons.LeftShoulder)) step--;
        if (step != 0) intents.Slot = (((intents.Slot ?? player.Slot) + step) % Hotbar.Slots + Hotbar.Slots) % Hotbar.Slots;
    }
}
