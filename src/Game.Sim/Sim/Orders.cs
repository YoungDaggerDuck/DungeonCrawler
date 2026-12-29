// The orders the interface gives (Order.cs), queued and carried out at the start of the next tick, in the
// order given (engine guide §9: the interface acts on input first, and the simulation decides). A frame at more
// than sixty a second may run no tick, so the interface reads the bag as the waiting orders will leave it
// (Preview), and what the player sees is what the next tick makes true.
//
// A move in the bag is the bag's (Bag.Moves.cs). A throw takes the lifted stack out of the bag and throws it
// (Drops.Throw). Putting back lays what finds no room at the player's feet. A making is crafting's
// (Crafting.cs): the preview shows it too, since whether it can be made is decided by the bag, by where the
// player stands and by crafting's level (how far off a station may be), none of which a tick changes before the
// orders are carried out: a making's experience is given once all of them are done (Crafting.Settle). A command is the console's
// (Commands.cs). Orders are input, like intents: never saved and never hashed.

namespace Game.Sim;

public sealed class Orders(GameSession s)
{
    readonly List<Order> waiting = [];

    /// <summary>The orders not yet carried out, in the order given.</summary>
    public IReadOnlyList<Order> Waiting => waiting;

    /// <summary>Queues an order for the start of the next tick.</summary>
    public void Add(Order order) => waiting.Add(order);

    /// <summary>True if an order of this kind is waiting.</summary>
    public bool Waits(OrderKind kind)
    {
        foreach (Order order in waiting)
            if (order.Kind == kind) return true;
        return false;
    }

    /// <summary>Carries out every order waiting, in the order given, and forgets them.</summary>
    public void Step()
    {
        if (waiting.Count == 0) return;
        // An order may give another (a command's reply does not), so the list is taken before it is read.
        Order[] now = [.. waiting];
        waiting.Clear();
        foreach (Order order in now) CarryOut(order);
        s.Crafting.Settle();
    }

    /// <summary>
    /// The bag as the orders waiting will leave it: the bag itself if none of them moves or makes anything in it,
    /// else a copy, the bag itself untouched. Either is only to be read. A making is foreseen exactly (Crafting
    /// .MakeInto on the copy). A command is not foreseen: what it gives or takes shows from the tick that carries
    /// it out, since it may do anything to the session.
    /// </summary>
    public Bag Preview(Bag bag)
    {
        Bag? copy = null;
        foreach (Order order in waiting)
        {
            if (order.MovesInTheBag) Move(copy ??= bag.Copy(), order);
            else if (order.Kind == OrderKind.Craft) s.Crafting.MakeInto(copy ??= bag.Copy(), order.Recipe, order.Times, real: false);
        }
        return copy ?? bag;
    }

    void CarryOut(Order order)
    {
        Bag bag = s.Player.Bag;
        switch (order.Kind)
        {
            case OrderKind.Throw:
                s.Drops.Throw(bag.TakeLifted(order.Right));
                break;
            case OrderKind.PutBack:
                ItemStack left = bag.PutBack();
                if (!left.IsEmpty) s.Drops.Spawn(left.Item, left.Count, s.Player.Body.X, s.Player.Body.Y);
                break;
            case OrderKind.Command:
                s.Commands.Run(order.Text);
                break;
            case OrderKind.Craft:
                s.Crafting.MakeInto(bag, order.Recipe, order.Times, real: true);
                break;
            case OrderKind.Buy:
                s.Tavern.Buy(order.Slot, order.Other);
                break;
            case OrderKind.Sell:
                s.Tavern.Sell(order.Slot, order.Other);
                break;
            case OrderKind.Promise:
                s.Tavern.Promise(order.Slot);
                break;
            case OrderKind.LeaveShelf:
                s.Tavern.LeaveShelf();
                break;
            case OrderKind.ShutChest:
                s.Chests.Shut();
                break;
            case OrderKind.Logo:
                s.Chests.Mark(order.Slot);
                break;
            case OrderKind.PutAway:
                s.Chests.PutAway();
                break;
            case OrderKind.Say when order.Slot < 0:
                s.Tavern.Part();
                break;
            case OrderKind.Say:
                s.Tavern.Say(order.Slot);
                break;
            default:
                Move(bag, order);
                break;
        }
    }

    // A move within a bag, the real one or a copy: what is thrown or finds no room only leaves it.
    static void Move(Bag bag, Order order)
    {
        switch (order.Kind)
        {
            case OrderKind.Click: bag.Click(order.Slot, order.Right); break;
            case OrderKind.QuickMove: bag.QuickMove(order.Slot); break;
            case OrderKind.Swap: bag.SwapWithHotbar(order.Slot, order.Other); break;
            case OrderKind.PutBack: bag.PutBack(); break;
            case OrderKind.Throw: bag.TakeLifted(order.Right); break;
            case OrderKind.TakeAll: bag.TakeAll(); break;
            case OrderKind.PutAll or OrderKind.PutAlike: bag.PutAll(alike: order.Kind == OrderKind.PutAlike); break;
            case OrderKind.SortChest: bag.SortChest(); break;
        }
    }
}
