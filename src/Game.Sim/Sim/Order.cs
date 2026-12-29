// An order: what the interface asks of the session, beside the player's intents (PlayerInput.cs). Orders are
// queued (Orders.cs) and carried out at the start of the next tick, in the order given, so that what a click
// does is decided by the simulation's own steps and the same orders at the same ticks play out the same.
// Like intents they are input: never saved and never hashed. Tests write them directly.

namespace Game.Sim;

/// <param name="Kind">What is asked.</param>
/// <param name="Slot">The slot of the bag it is about, or the hotbar's slot for a swap's other side (Other).</param>
/// <param name="Other">For a swap, the slot of the hotbar.</param>
/// <param name="Right">For a click, the right button; for a throw, one alone.</param>
/// <param name="Text">For a command, the line typed.</param>
/// <param name="Recipe">For a making, the recipe's place in the table (Game.Content's Recipes).</param>
/// <param name="Times">For a making, how many times over.</param>
public readonly record struct Order(OrderKind Kind, int Slot = -1, int Other = -1, bool Right = false, string Text = "", int Recipe = -1, int Times = 0)
{
    /// <summary>A click on a slot of the bag.</summary>
    public static Order Click(int slot, bool right = false) => new(OrderKind.Click, slot, Right: right);

    /// <summary>Shift and a click: a stack moved between the hotbar and the rest of the bag.</summary>
    public static Order QuickMove(int slot) => new(OrderKind.QuickMove, slot);

    /// <summary>A number key over a slot: that slot swapped with a slot of the hotbar.</summary>
    public static Order Swap(int slot, int hotbarSlot) => new(OrderKind.Swap, slot, hotbarSlot);

    /// <summary>A click outside the bag with a stack lifted: all of it thrown, or one.</summary>
    public static Order Throw(bool one = false) => new(OrderKind.Throw, Right: one);

    /// <summary>The lifted stack put back, as the bag closes.</summary>
    public static Order PutBack() => new(OrderKind.PutBack);

    /// <summary>A line of the developer's console.</summary>
    public static Order Command(string line) => new(OrderKind.Command, Text: line);

    /// <summary>A recipe made so many times over, as many of them as can be.</summary>
    public static Order Craft(int recipe, int times = 1) => new(OrderKind.Craft, Recipe: recipe, Times: times);

    /// <summary>One of the things that can be said to whoever the player talks with at the tavern (decision 0145), by its place among them; −1 for goodbye, whatever there is to say.</summary>
    public static Order Say(int choice) => new(OrderKind.Say, choice);

    /// <summary>So many of a ware bought from whoever the player trades with (decision 0146), by its place on the shelf; so many of what is in a slot sold; and the shelf left for all else there is to say.</summary>
    public static Order Buy(int ware, int count = 1) => new(OrderKind.Buy, ware, count);
    public static Order Sell(int slot, int count) => new(OrderKind.Sell, slot, count);
    public static Order LeaveShelf() => new(OrderKind.LeaveShelf);

    /// <summary>A note on the tavern's board taken on, or given up again (decision 0147), by the place it is pinned at.</summary>
    public static Order Promise(int place) => new(OrderKind.Promise, place);

    /// <summary>With a chest open (decision 0169): everything out of it, everything into it, only what it has some of, it put in order, and it shut.</summary>
    public static Order TakeAll() => new(OrderKind.TakeAll);
    public static Order PutAll() => new(OrderKind.PutAll);
    public static Order PutAlike() => new(OrderKind.PutAlike);
    public static Order SortChest() => new(OrderKind.SortChest);
    public static Order ShutChest() => new(OrderKind.ShutChest);

    /// <summary>What the rows of the bag hold put into the chests nearby that hold some of the same already (decision 0208).</summary>
    public static Order PutAway() => new(OrderKind.PutAway);

    /// <summary>A logo laid into the lid of the chest that is open (decision 0207), by its number (Game.Content's Logos), or 0 for none.</summary>
    public static Order Logo(int logo) => new(OrderKind.Logo, logo);

    /// <summary>True for an order that only moves stacks within the bag and the chest that is open: what the interface's preview shows.</summary>
    public bool MovesInTheBag => Kind is OrderKind.Click or OrderKind.QuickMove or OrderKind.Swap or OrderKind.PutBack or OrderKind.Throw
        or OrderKind.TakeAll or OrderKind.PutAll or OrderKind.PutAlike or OrderKind.SortChest;
}
