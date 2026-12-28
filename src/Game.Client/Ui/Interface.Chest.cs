// The window of a chest, as the interface works it (Interface.cs is the hub; decision 0169). It is open for as long as the session says that the player can reach into a chest (Game.Sim's Chests.Shown), and the bag's own window with it: it comes as a lid goes up, whether E or a click opened it, and goes as the lid goes down. E, Escape, Tab and the gamepad's B shut both; walking
// off does too. What is done with its slots is what is done with the bag's, by the same clicks and the same orders (Interface.Input.cs), since they are numbered on from them; shift and a click, or the gamepad's Y, sends a stack across. Its buttons are orders for the whole of it, and R takes everything out.

using Engine.Input;
using Game.Content;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Game.Ui;

public sealed partial class Interface
{
    // Whether the chest the session shows is on the screen, and whether it was left here and has not shut yet.
    bool atChest, leftChest;

    /// <summary>True while the window of a chest is open, over the bag.</summary>
    public bool AtChest => atChest && (open & Open.Bag) != 0;

    /// <summary>How long it has been open, in seconds; and whether nobody had looked into that chest before.</summary>
    public double ChestFor { get; private set; }
    public bool ChestIsNew { get; private set; }

    // Which kind of chest it is: kept, so that it is drawn as it was until its window is gone.
    ushort chestKind;

    // The window comes and goes with the lid.
    void FollowChest(double seconds)
    {
        Chests chests = session!.Chests;
        if (!Paused) ChestFor += seconds;
        if (leftChest)
        {
            if (!chests.Shown) leftChest = false;
            return;
        }
        if (chests.Shown && !atChest && chests.Open is { } at)
        {
            if (Chat.IsOpen) ShutChat();
            (atChest, ChestFor, ChestIsNew, chestKind) = (true, 0, chests.First, session.World.GetTile(TileLayer.Object, at.X, at.Y));
            open = open & ~Open.Crafting | Open.Bag;
            Focus = Spot.Slot(Bag.FirstChest);
            Relayout();
        }
        else if (!chests.Shown && atChest)
        {
            atChest = false;
            open &= ~(Open.Bag | Open.Crafting);
            Relayout();
        }
    }

    // Its window is left: the lid goes down at the next tick.
    void LeaveChest()
    {
        if (!atChest) return;
        (atChest, leftChest) = (false, true);
        session!.Orders.Add(Order.ShutChest());
    }

    void ChestPress(int button)
    {
        Sound(UiSounds.Click);
        session!.Orders.Add((ChestButton)button switch
        {
            ChestButton.TakeAll => Order.TakeAll(),
            ChestButton.PutAll => Order.PutAll(),
            ChestButton.Alike => Order.PutAlike(),
            _ => Order.SortChest(),
        });
    }

    // E shuts it, as it opened it; R takes everything; the gamepad's shoulders go between the chest and the bag, and its A presses the button it is on. It gives back what it took.
    Taken ChestKeys(InputState input)
    {
        if (input.Pressed(Keys.E))
        {
            ShutBag();
            return Taken.Interact;
        }
        if (input.Pressed(Keys.R)) ChestPress((int)ChestButton.TakeAll);
        return Taken.None;
    }

    void ChestShoulders(InputState input)
    {
        if (!input.Pressed(Buttons.LeftShoulder) && !input.Pressed(Buttons.RightShoulder)) return;
        bool inBag = Focus.Kind == SpotKind.Slot && !Bag.IsChest(Focus.Index);
        if (inBag) slotLeft = Focus;
        Focus = inBag ? Spot.Slot(Bag.FirstChest) : slotLeft;
    }
}
