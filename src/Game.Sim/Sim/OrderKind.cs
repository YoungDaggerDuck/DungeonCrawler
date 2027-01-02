// What an order (Order.cs) asks of the session: a move in the bag, a throw, putting a lifted stack back, a
// making by a recipe, what is done with a chest that is open, or a line of the developer's console.

namespace Game.Sim;

public enum OrderKind
{
    /// <summary>A click on a slot, by the left button or the right (Bag.Click).</summary>
    Click,

    /// <summary>A stack moved between the hotbar and the rest of the bag (Bag.QuickMove).</summary>
    QuickMove,

    /// <summary>A slot swapped with a slot of the hotbar (Bag.SwapWithHotbar).</summary>
    Swap,

    /// <summary>The lifted stack, or one of it, thrown ahead of the player (Drops.Throw).</summary>
    Throw,

    /// <summary>The lifted stack put back into the bag, what finds no room laid at the player's feet (Bag.PutBack).</summary>
    PutBack,

    /// <summary>A line typed into the developer's console (Commands.Run).</summary>
    Command,

    /// <summary>A recipe made, so many times over (Crafting.MakeInto).</summary>
    Craft,

    /// <summary>Something said to whoever the player talks with (Tavern.Say).</summary>
    Say,

    /// <summary>A ware bought, something of theirs sold (Tavern.Buy, Tavern.Sell), and the trade over.</summary>
    Buy, Sell, LeaveShelf,

    /// <summary>A note on the tavern's board taken on, or given up again (Tavern.Promise).</summary>
    Promise,

    /// <summary>With a chest open (Bag.Chest.cs): everything out of it, everything in, only what it has some of, it put in order; and it shut (Chests.Shut).</summary>
    TakeAll, PutAll, PutAlike, SortChest, ShutChest,

    /// <summary>What the bag holds put into the chests nearby that hold some of the same.</summary>
    PutAway,

    /// <summary>A logo laid into the lid of the chest that is open, or taken out of it again.</summary>
    Logo,
}
