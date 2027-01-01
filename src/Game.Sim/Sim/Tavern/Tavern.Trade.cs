// Buying and selling at the tavern (Tavern.cs is the hub; decision 0146; the owner: "some want to trade", "trading UI"). Whoever trades has a shelf of things for as long as they stay, drawn from what is theirs (TavernWares.cs); they buy whatever is worth anything (ItemKind.Worth), and for one
// thing they are after they pay double. Everything is paid in coins, which are an item like any other.

using Engine;
using Game.Content;

namespace Game.Sim;

public sealed partial class Tavern
{
    /// <summary>True for somebody who trades.</summary>
    public static bool Trades(Folk who) => TavernWares.Of(who).Length > 0;

    /// <summary>True if they would just now: Agnete has nothing to sell until her book is full, and then what she has learnt from it (decision 0158).</summary>
    public bool Deals(Folk who) => Trades(who) && (who != Folk.Agnete || s.Errands[ErrandLines.GreenBook].Over);

    /// <summary>The shelf of whoever the player trades with; nothing while they do not.</summary>
    public TavernShelf? Shelf => State is { You: { With: not Folk.None, Page: TavernPage.Trade } you } st ? ShelfOf(st, you.With) : null;

    TavernShelf ShelfOf(TavernState st, Folk who)
    {
        double since = Bed(st, who)?.From ?? DayNo * 24;
        TavernShelf? shelf = null;
        for (int k = st.Shelves.Count - 1; k >= 0; k--)
        {
            if (st.Shelves[k].Who != who) continue;
            if (st.Shelves[k].Since == since) shelf = st.Shelves[k];
            else st.Shelves.RemoveAt(k);
        }
        if (shelf != null) return shelf;
        // Its own chance, from the world's number and the stay: whenever it is first looked at, it is the same shelf.
        var chance = new Mulberry32(st.Seed ^ (uint)who * 0x9E3779B1u ^ (uint)(long)Math.Floor(since * 16));
        shelf = new TavernShelf { Who = who, Since = since, Wants = who == Folk.Linnea ? (ushort)(Items.FirstNetted + chance.Below(Netted.Plain)) : Items.Named(TavernWares.Wanted[chance.Below(TavernWares.Wanted.Length)])!.Id };
        foreach (TavernWare ware in TavernWares.Of(who))
            if (chance.Below(10) < ware.Of && shelf.Wares.Count < TavernWares.Most) shelf.Wares.Add((Items.Named(ware.Item)!.Id, ware.Price, chance.Between(ware.Least, ware.Most)));
        st.Shelves.Add(shelf);
        return shelf;
    }

    /// <summary>What whoever the player trades with gives for so many of an item, in whole coins.</summary>
    public static int Gives(TavernShelf shelf, ushort item, int count, double more = 0) => (int)(count * Items.Of(item).Worth * (item == shelf.Wants ? 2 : 1) * (1 + more) / 10 + 1e-9);

    /// <summary>The same, to the player as they are: a string of pearls about their neck is worth something to whoever trades (decision 0168).</summary>
    public int GivesPlayer(TavernShelf shelf, ushort item, int count) => Gives(shelf, item, count, s.Player.Bag.Shore.Sells);

    /// <summary>The fewest of an item they give a coin for, or 0 if they give nothing for it.</summary>
    public static int LeastOf(TavernShelf shelf, ushort item)
    {
        int worth = Items.Of(item).Worth * (item == shelf.Wants ? 2 : 1);
        return worth <= 0 ? 0 : (10 + worth - 1) / worth;
    }

    /// <summary>The player has seen enough of a shelf: back to all else there is to say.</summary>
    public void LeaveShelf()
    {
        if (State is not { You: { Page: TavernPage.Trade } you } st || TavernTalk.With(you.With) is not { } words) return;
        (you.Page, you.Says, you.TalksFor) = (TavernPage.Talk, One(st, words.Greets), 0);
        Choose(st);
    }

    /// <summary>One of a ware is bought, or so many. It says whether any was.</summary>
    public bool Buy(int ware, int count = 1)
    {
        if (State is not { } st || Shelf is not { } shelf || ware < 0 || ware >= shelf.Wares.Count) return false;
        (ushort item, int price, int left) = shelf.Wares[ware];
        Bag bag = s.Player.Bag;
        bool any = false;
        for (int k = 0; k < count && left > 0; k++)
        {
            if (bag.Coins < price)
            {
                if (!any) st.You.Says = TavernWares.TooDear;
                break;
            }
            // The coins first, since they may leave the slot it needs.
            bag.Pay(price);
            if (bag.Add(item, 1) > 0)
            {
                bag.Earn(price);
                if (!any) st.You.Says = TavernWares.NoRoom;
                break;
            }
            (left, any) = (left - 1, true);
        }
        shelf.Wares[ware] = (item, price, left);
        st.You.TalksFor = 0;
        if (!any) return false;
        st.You.Says = One(st, TavernWares.Bought);
        s.Sounds.At(Cues.CoinsPaid, s.Player.Body.X, s.Player.Body.Y);
        Tell(TavernMoment.Pays, s.Player.Body.X, s.Player.Body.Y, Math.Min(9, price));
        return true;
    }

    /// <summary>So many of what is in a slot of the bag are sold. It says whether any were.</summary>
    public bool Sell(int slot, int count)
    {
        if (State is not { } st || Shelf is not { } shelf || slot < 0 || slot >= Bag.AllSlots || Bag.IsGear(slot) || s.Player.Bag[slot] is not { IsEmpty: false } stack || Money.Is(stack.Item)) return false;
        count = Math.Min(count, stack.Count);
        int coins = GivesPlayer(shelf, stack.Item, count);
        st.You.TalksFor = 0;
        if (coins <= 0)
        {
            st.You.Says = TavernWares.NotThat;
            return false;
        }
        Bag bag = s.Player.Bag;
        bag.Take(slot, count);
        s.Drops.Coins(bag.Earn(coins), s.Player.Body.X, s.Player.Body.Y);
        st.You.Says = One(st, TavernWares.Sold);
        s.Sounds.At(Cues.CoinsPaid, s.Player.Body.X, s.Player.Body.Y);
        Tell(TavernMoment.Paid, s.Player.Body.X, s.Player.Body.Y, Math.Min(9, coins));
        return true;
    }
}
