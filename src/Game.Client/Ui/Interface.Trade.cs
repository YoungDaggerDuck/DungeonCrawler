// The window for trading, as the interface works it (Interface.cs is the hub; decision 0146). It is open while the session says that somebody shows the player what they have (Game.Sim's Tavern.Shelf). A click on a ware or on something in the bag shows it on the card; a second click on it, the right button, or
// one of the card's buttons buys or sells it, and each is an order. "That is all", Escape and the gamepad's B go back to all else there is to say.

using Engine.Input;
using Game.Sim;
using Microsoft.Xna.Framework.Input;

namespace Game.Ui;

public sealed partial class Interface
{
    /// <summary>True while the window for trading is open.</summary>
    public bool Trading => session?.Tavern.Shelf != null;

    /// <summary>What the card speaks of: a ware, or a slot of the bag.</summary>
    public Spot Looked { get; private set; } = Spot.Ware(0);

    bool traded;

    // What was clicked last: a second click on it buys or sells, a first one on what the card shows of itself does not.
    Spot clicked = Spot.World;

    Taken TradeInput(InputState input)
    {
        TavernShelf shelf = session!.Tavern.Shelf!;
        Bag bag = ShownBag();
        if (!traded) (traded, Looked, Focus, clicked) = (true, Spot.Ware(0), Spot.Ware(0), Spot.World);
        Hover = Layout.At(input.MouseX, input.MouseY, Open);
        MoveFocus(input);
        if (PadLast && Focus.Kind is SpotKind.Ware or SpotKind.Slot) Looked = Focus;

        bool left = input.Pressed(MouseButton.Left), right = input.Pressed(MouseButton.Right), a = input.Pressed(Buttons.A), e = input.Pressed(Keys.E) || input.Pressed(Keys.Enter);
        Spot on = a ? Focus : Hover;
        if (left || right || a)
        {
            if (on.Kind == SpotKind.TradeButton) Presses(on.Index);
            else if (on.Kind is SpotKind.Ware or SpotKind.Slot && TradeView.ItemOf(shelf, bag, on) != Game.Content.Items.None)
            {
                bool again = clicked == on || a && Looked == on;
                (Looked, clicked) = (on, on);
                if (right || again) Presses(0);
                else Sound(UiSounds.Click);
            }
        }
        else if (e) Presses(0);
        return Taken.Pointer | Taken.Numbers | Taken.Wheel | Taken.Pad | Taken.Interact;

        void Presses(int button)
        {
            Sound(UiSounds.Click);
            if (button == Layout.EnoughButton)
            {
                session!.Orders.Add(Order.LeaveShelf());
                return;
            }
            if (!TradeView.Offer(shelf, bag, bag.CountInSlots(Game.Content.Items.Coin), Looked, button, out int count, out _, out bool can)) return;
            if (Looked.Kind == SpotKind.Ware) session!.Orders.Add(Order.Buy(Looked.Index, count));
            else if (can) session!.Orders.Add(Order.Sell(Looked.Index, count));
        }
    }

    // Which of the card's buttons is lit: the one under the pointer, or under the gamepad's focus.
    int LitButton => PadLast ? Focus.Kind == SpotKind.TradeButton ? Focus.Index : -1 : Hover.Kind == SpotKind.TradeButton ? Hover.Index : -1;
}
