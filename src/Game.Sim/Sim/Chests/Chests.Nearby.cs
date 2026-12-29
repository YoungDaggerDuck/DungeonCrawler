// The chests nearby (Chests.cs is the hub; decision 0208): what the player keeps in chests within fourteen tiles of them, about as far as they see to either side, is at hand without a lid being lifted. What the bag holds is put away at a stroke, into those that hold some of the same already, never out of the hotbar, which is what the player has in their hands; and whatever is made takes what the
// bag has too little of out of them. A chest given something, or taken from so, opens by itself and shuts again, so that one sees where a thing went or came from. Not one nobody has opened, nor one with something in it still of what it was found with: those are not the player's yet.

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Chests
{
    /// <summary>How far from the player the foot of a chest may be for it to be nearby, in art pixels: fourteen tiles.</summary>
    public const double Nearby = 14 * TS;

    /// <summary>In ticks, for whoever shows it: how long what goes to or from a chest waits for its lid, how long after one another things go, of which so many do and all others with the last, and how long each takes. A chest opens as the first of what it gets sets out, and shuts once the last is there.</summary>
    public const int TossWaits = 7, TossApart = 4, TossMost = 12, TossTakes = 20;

    readonly List<((int X, int Y) At, Chest Has, double Gap)> near = [];
    readonly List<(int X, int Y, long From, long Until)> fed = [];
    readonly int[] stock = new int[Items.Count];
    long stocked = -1;

    /// <summary>Raised as something goes between the player and a chest by itself, for the client to show: what, from where to where in art pixels, and the how many-th of this stroke it is.</summary>
    public event Action<Toss>? Tossed;

    /// <summary>How many chests nearby hold something of the player's.</summary>
    public int NearbyCount
    {
        get
        {
            Take();
            return near.Count;
        }
    }

    /// <summary>How many of an item lie in the chests nearby. It is counted once a tick, or anew after something was moved here.</summary>
    public int Stock(ushort item)
    {
        Take();
        return stock[item];
    }

    // The chests nearby, the nearest first, and what is in them.
    void Take()
    {
        if (stocked == s.TickNo) return;
        stocked = s.TickNo;
        near.Clear();
        Array.Clear(stock);
        foreach (((int X, int Y) at, Chest has) in all)
        {
            if (has.Shines || has.IsEmpty) continue;
            (double fx, double fy) = FootOf(at.X, at.Y);
            double dx = fx - s.Player.Body.X, dy = fy - s.Player.Body.Y, gap = dx * dx + dy * dy;
            if (gap > Nearby * Nearby || !Tiles.IsChest[s.World.GetTile(TileLayer.Object, at.X, at.Y)]) continue;
            near.Add((at, has, gap));
            foreach (ItemStack stack in has.Slots) stock[stack.Item] += stack.Count;
        }
        stock[Items.None] = 0;
        // (Two that are as near go by their place: the table they are kept in has no order to count on.)
        near.Sort(static (a, b) => a.Gap != b.Gap ? a.Gap.CompareTo(b.Gap) : a.At.Y != b.At.Y ? a.At.Y.CompareTo(b.At.Y) : a.At.X.CompareTo(b.At.X));
    }

    /// <summary>Puts what the rows of the bag hold into the chests nearby that hold some of the same already, each thing into the nearest that does and has room, and says how much went where.</summary>
    public void PutAway()
    {
        stocked = -1; // (a move in an open chest may have come before it in this tick)
        Take();
        Bag bag = s.Player.Bag;
        int things = 0, chests = 0, flights = 0;
        foreach (((int X, int Y) at, Chest has, _) in near)
        {
            int first = flights;
            for (int i = Bag.Hotbar; i < Bag.Slots; i++)
            {
                ItemStack stack = bag[i];
                if (stack.IsEmpty || !has.Holds(stack.Item)) continue;
                int left = has.PutIn(stack), went = stack.Count - left;
                if (went == 0) continue;
                bag.Put(i, stack.With(left));
                things += went;
                Fly(stack.Item, at, toChest: true, flights++);
            }
            if (flights == first) continue;
            chests++;
            Feed(at, first, flights - 1);
        }
        stocked = -1;
        if (things > 0) s.Note(new Note(NoteKind.Told, $"Put {things} {(things == 1 ? "thing" : "things")} into {(chests == 1 ? "a chest" : $"{chests} chests")}"));
        else s.Note(new Note(NoteKind.Told, near.Count == 0 ? "No chest near" : "No chest near holds any of that"));
    }

    /// <summary>Takes so many of an item out of the chests nearby, the nearest first, the last slots of each first. It gives back how many it found.</summary>
    internal int TakeOut(ushort item, int count)
    {
        stocked = -1;
        Take();
        int taken = 0;
        for (int k = 0; k < near.Count && taken < count; k++)
        {
            ((int X, int Y) at, Chest has, _) = near[k];
            int before = taken;
            for (int i = has.Slots.Length - 1; i >= 0 && taken < count; i--)
            {
                if (has.Slots[i].IsEmpty || has.Slots[i].Item != item) continue;
                int takes = Math.Min(count - taken, has.Slots[i].Count);
                has.Slots[i] = has.Slots[i].With(has.Slots[i].Count - takes);
                taken += takes;
            }
            if (taken == before) continue;
            Fly(item, at, toChest: false, flown);
            Feed(at, flown, flown++);
            if (has.IsEmpty && Open != at) all.Remove(at);
        }
        stocked = -1;
        return taken;
    }

    // How many things a making has taken out of chests in this tick: they fly one after another.
    int flown;

    void Fly(ushort item, (int X, int Y) at, bool toChest, int nth)
    {
        if (Tossed == null) return;
        (double fx, double fy) = FootOf(at.X, at.Y);
        double x = s.Player.Body.X, y = s.Player.Body.Y;
        Tossed(toChest ? new Toss(item, x, y, fx, fy, nth, Back: false) : new Toss(item, fx, fy, x, y, nth, Back: true));
    }

    // Its lid goes up as the first of what goes to it or from it in this stroke sets out, and down again once the last is there. (One the player stands at is open already.)
    void Feed((int X, int Y) at, int first, int last)
    {
        if (Open == at) return;
        long from = s.TickNo + TossApart * Math.Min(first, TossMost), until = s.TickNo + TossWaits + TossApart * Math.Min(last, TossMost) + TossTakes + 2;
        shutting.Remove(at);
        int k = fed.FindIndex(f => (f.X, f.Y) == at);
        if (k >= 0) fed[k] = (at.X, at.Y, Math.Min(from, fed[k].From), until);
        else fed.Add((at.X, at.Y, from, until));
    }

    // Lids that go up by themselves, and once their time is up are left to go down as any other.
    void StepFed()
    {
        flown = 0;
        for (int k = fed.Count - 1; k >= 0; k--)
        {
            (int x, int y, long from, long until) = fed[k];
            if (s.TickNo < from || s.World.ChunkAt(x, y) == null) continue;
            ushort tile = s.World.GetTile(TileLayer.Object, x, y);
            if (!Tiles.IsChest[tile] || Open == (x, y))
            {
                fed.RemoveAt(k);
                continue;
            }
            int lid = LidAt(s.World, x, y);
            (double fx, double fy) = FootOf(x, y);
            if (s.TickNo < until)
            {
                if (s.TickNo == from) s.Sounds.At(Cues.LidUp, fx, fy, 0.7);
                if (lid < Tiles.LidOpen && s.TickNo % LidStep == 0) Lid(x, y, tile, lid + 1, shines: false);
                continue;
            }
            fed.RemoveAt(k);
            shutting.Add((x, y));
            s.Sounds.At(Cues.LidDown, fx, fy, 0.7);
        }
    }
}
