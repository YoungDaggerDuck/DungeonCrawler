// What falling costs (decision 0210; the owner, 29 December 2026, of three ways: "Bag waits where you fell"): what was in the three rows of the player's bag lies where they fell, in a rucksack with a lantern beside it, until they come and take it with E, or with a click on it. What they wear and what is in the hotbar stays with them. It waits for ever,
// and nothing else takes it; whoever falls again before they were there leaves another. It is no tile and no drop: nothing breaks it, buries it or carries it off, and it is there whether the part of the world it stands in is or not. The map shows each.
//
// Whoever falls in the hall of the Sleepy Mole, against the Stranger, is carried upstairs with all they had.

using Game.Content;

namespace Game.Sim;

public sealed class Packs(GameSession session)
{
    /// <summary>From how far off one is taken up with E, in art pixels.</summary>
    public const double Reach = 32;

    readonly GameSession s = session;
    readonly List<Pack> all = [];

    /// <summary>All there are, the oldest first.</summary>
    public IReadOnlyList<Pack> All => all;

    /// <summary>Raised as something goes from one back into the bag, for the client to show.</summary>
    public event Action<Toss>? Tossed;

    int lastId;

    /// <summary>The player has just fallen: what was in the rows of their bag stays here.</summary>
    internal void Leaves()
    {
        if (s.Dare.On) return;
        Bag bag = s.Player.Bag;
        bag.PutBack();
        var pack = new Pack { Id = ++lastId, X = s.Player.Body.X, Y = s.Player.Body.Y };
        for (int i = 0; i < Pack.Room; i++)
        {
            pack.Slots[i] = bag[Bag.Hotbar + i];
            bag.Put(Bag.Hotbar + i, ItemStack.Empty);
        }
        if (pack.IsEmpty) return;
        all.Add(pack);
        s.Note(new Note(NoteKind.Told, "Your bag lies where you fell"));
    }

    internal void Offers(ref Wild.Search look)
    {
        foreach (Pack pack in all) look.Offer(WildThing.Pack, pack.Id, pack.X, pack.Y, 28, 28, Reach);
    }

    /// <summary>Takes up what is in one, each thing into the slot it was in, or wherever there is room; what finds none stays in it. It says whether there is such a one.</summary>
    public bool Use(int id)
    {
        if (all.Find(p => p.Id == id) is not { } pack) return false;
        Bag bag = s.Player.Bag;
        int things = 0;
        for (int i = 0; i < Pack.Room; i++)
        {
            ItemStack stack = pack.Slots[i];
            if (stack.IsEmpty) continue;
            int left = 0;
            if (bag[Bag.Hotbar + i].IsEmpty) bag.Put(Bag.Hotbar + i, stack);
            else left = bag.Add(stack.Item, stack.Count);
            if (left == stack.Count) continue;
            pack.Slots[i] = stack.With(left);
            Tossed?.Invoke(new Toss(stack.Item, pack.X, pack.Y, s.Player.Body.X, s.Player.Body.Y, things++, Back: true));
        }
        s.Sounds.At(things > 0 ? Cues.PackTaken : Cues.LidDown, pack.X, pack.Y);
        if (pack.IsEmpty)
        {
            all.Remove(pack);
            s.Note(new Note(NoteKind.Told, "You have it all again"));
        }
        else s.Note(new Note(NoteKind.Told, "Your bag is too full for the rest"));
        return true;
    }

    // ---- what is kept ----

    internal void Resume(IReadOnlyList<Pack> kept)
    {
        all.AddRange(kept);
        foreach (Pack pack in kept) lastId = Math.Max(lastId, pack.Id);
    }

    internal ulong Mixed(ulong h)
    {
        foreach (Pack pack in all)
        {
            h = Hashing.Mix(Hashing.Mix(Hashing.Mix(h, (ulong)(uint)pack.Id), pack.X), pack.Y);
            foreach (ItemStack stack in pack.Slots) h = Hashing.Mix(h, ((ulong)stack.Item << 32) | (uint)stack.Count);
        }
        return h;
    }
}
