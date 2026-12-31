// The bag's moves (Bag.cs is the hub): one table of rules for what a click on a slot does, by the left button
// or the right, with a stack lifted or not, and the few other moves the interface asks for. Each is carried out
// at the start of a tick as an order (Orders.cs), and each only moves stacks: no move makes or loses an item.
//
//   nothing lifted, a stack in the slot      left: lift all of it        right: lift half, rounded up
//   nothing lifted, an empty slot            nothing                     nothing
//   a stack lifted, an empty slot            put all of it down          put one down
//   a stack lifted, the same kind, room      put as many as fit          put one down
//   a stack lifted, the same kind, full      swap                        nothing
//   a stack lifted, another kind             swap                        swap
//
// Moving a stack between the hotbar and the rest of the bag (shift and a click), swapping a slot with a slot
// of the hotbar (a number key over it), putting a lifted stack back, and taking what is lifted out to throw it
// are below the table. The gear slots (Bag.cs) keep the same table, but take only what is worn there: a click
// that would put anything else into one does nothing; so do the small ones, for arrows and bullets and for coins (Bag.Purse.cs). Shift and a click puts a thing to wear into an empty
// gear slot of its own, and takes what is worn back into the bag. While a chest is open its slots are numbered on from
// the gear's and take part in every move here (Bag.Chest.cs).

using Game.Content;

namespace Game.Sim;

public sealed partial class Bag
{
    /// <summary>A click on a slot, by the left button or the right, as the table above says.</summary>
    public void Click(int slot, bool right)
    {
        if (!Has(slot)) return;
        ItemStack here = At(slot);
        // A coin put down among the coins is changed with them, whichever of their slots it is put on (Bag.Purse.cs).
        if (IsCoin(slot) && !Lifted.IsEmpty && Money.Of(Lifted.Item) is > 0 and var worth)
        {
            int coins = right ? 1 : Lifted.Count;
            Lift(Lifted.With(Lifted.Count - coins + Earn(worth * coins) / worth), LiftedFrom);
            return;
        }
        if (!Fits(slot, Lifted)) return; // a gear slot takes only what is worn there, a small one only what is of its sort
        if (Lifted.IsEmpty)
        {
            if (here.IsEmpty) return;
            int lift = right ? (here.Count + 1) / 2 : here.Count;
            At(slot) = here.With(here.Count - lift);
            Lift(here.With(lift), slot);
            return;
        }
        if (here.IsEmpty)
        {
            int put = right ? 1 : Lifted.Count;
            At(slot) = Lifted.With(put);
            Lift(Lifted.With(Lifted.Count - put), LiftedFrom);
            return;
        }
        if (here.Item == Lifted.Item)
        {
            int room = here.Most - here.Count;
            if (room > 0)
            {
                int put = Math.Min(room, right ? 1 : Lifted.Count);
                At(slot) = here.With(here.Count + put);
                Lift(Lifted.With(Lifted.Count - put), LiftedFrom);
                return;
            }
            if (right) return;
        }
        // Another kind, or the same kind with no room and the left button: the two change places.
        At(slot) = Lifted;
        Lift(here, slot);
    }

    /// <summary>
    /// Moves a stack from the hotbar into the rest of the bag, or from the rest of the bag into the hotbar:
    /// onto stacks of its kind first, in the order of the slots, then into the first empty slot. What does not
    /// fit stays. With a stack lifted, it is a plain click of the left button. While a chest is open it goes between the
    /// chest and the bag instead, either way.
    /// </summary>
    public void QuickMove(int slot)
    {
        if (!Has(slot)) return;
        if (!Lifted.IsEmpty)
        {
            Click(slot, false);
            return;
        }
        ItemStack moving = At(slot);
        if (moving.IsEmpty) return;
        if (IsGear(slot) || IsChest(slot))
        {
            // Taken off, or out of the chest: into the bag, as anything taken up goes. (First out of where it is, since coins may come back to the same slot.)
            At(slot) = ItemStack.Empty;
            At(slot) = moving.With(Add(moving.Item, moving.Count));
            return;
        }
        if (AtChest)
        {
            slots[slot] = moving.With(Chest.PutIn(chest!, moving));
            return;
        }
        Wear wear = Items.Of(moving.Item).Wear;
        if (wear != Wear.None)
        {
            // Put on: into the first empty gear slot it is worn in, if there is one.
            for (int g = FirstGear; g < PastGear; g++)
            {
                if (GearWear[g - FirstGear] != wear || !slots[g].IsEmpty) continue;
                slots[g] = moving.With(1);
                slots[slot] = moving.With(moving.Count - 1);
                return;
            }
        }
        // Coins that lie in the rows go to the others; arrows and bullets to their own slots, and from there into the rows.
        if (slot < Slots && Money.Is(moving.Item))
        {
            slots[slot] = ItemStack.Empty;
            slots[slot] = moving.With(Add(moving.Item, moving.Count));
            return;
        }
        if (IsCoin(slot)) return;
        int left = moving.Count;
        if (slot < Slots && Items.Of(moving.Item).LoadFor.Length > 0 && AddLoads(moving.Item, AddLoads(moving.Item, left, empty: false), empty: true) is var rest && rest < left)
        {
            slots[slot] = moving.With(rest);
            return;
        }
        (int from, int to) = IsHotbar(slot) || IsLoad(slot) ? (Hotbar, Slots) : (0, Hotbar);
        for (int i = from; i < to && left > 0; i++)
        {
            if (slots[i].IsEmpty || slots[i].Item != moving.Item) continue;
            int fits = Math.Min(left, slots[i].Most - slots[i].Count);
            if (fits <= 0) continue;
            slots[i] = slots[i].With(slots[i].Count + fits);
            left -= fits;
        }
        for (int i = from; i < to && left > 0; i++)
        {
            if (!slots[i].IsEmpty) continue;
            int fits = Math.Min(left, moving.Most);
            slots[i] = moving.With(fits);
            left -= fits;
        }
        slots[slot] = moving.With(left);
    }

    /// <summary>Swaps a slot with a slot of the hotbar: a number key pressed with the pointer over a slot. Nothing while a stack is lifted.</summary>
    public void SwapWithHotbar(int slot, int hotbarSlot)
    {
        if (!Has(slot) || !IsHotbar(hotbarSlot) || slot == hotbarSlot || !Lifted.IsEmpty) return;
        if (!Fits(slot, slots[hotbarSlot])) return; // nothing goes into a gear slot that is not worn there
        (At(slot), slots[hotbarSlot]) = (slots[hotbarSlot], At(slot));
    }

    /// <summary>
    /// Puts the lifted stack back: into the slot it came from if that is empty or holds its kind with room,
    /// then as anything picked up goes in (Add). It gives back what found no room, for the caller to lay on
    /// the ground; the bag lifts nothing after.
    /// </summary>
    public ItemStack PutBack()
    {
        ItemStack lifted = Lifted;
        int from = LiftedFrom;
        Lift(ItemStack.Empty, -1);
        if (lifted.IsEmpty) return ItemStack.Empty;
        int left = lifted.Count;
        if (Has(from) && Fits(from, lifted) && (At(from).IsEmpty || At(from).Item == lifted.Item))
        {
            int has = At(from).IsEmpty ? 0 : At(from).Count, fits = Math.Min(left, (IsGear(from) ? 1 : lifted.Most) - has);
            if (fits > 0)
            {
                At(from) = lifted.With(has + fits);
                left -= fits;
            }
        }
        return lifted.With(Add(lifted.Item, left));
    }

    /// <summary>Takes all of the lifted stack, or one of it, out of the bag to be thrown. It gives back what was taken.</summary>
    public ItemStack TakeLifted(bool one)
    {
        if (Lifted.IsEmpty) return ItemStack.Empty;
        int taken = one ? 1 : Lifted.Count;
        ItemStack thrown = Lifted.With(taken);
        Lift(Lifted.With(Lifted.Count - taken), LiftedFrom);
        return thrown;
    }

    // Lifts a stack, from a slot; lifting nothing forgets where from.
    void Lift(ItemStack stack, int from)
    {
        Lifted = stack.IsEmpty ? ItemStack.Empty : stack;
        LiftedFrom = Lifted.IsEmpty ? -1 : from;
    }
}
