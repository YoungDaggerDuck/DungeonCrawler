// The notice board of the tavern (Tavern.cs is the hub; decision 0147; the owner, 24 December 2026: "Actual lively NPCs", "quests"): what those who are there ask for (TavernWishes.cs), on notes that are pinned up each morning. The player reads them with E or a click on the board and says of up to three at once that
// they will do it. What was asked for is given to whoever asked, by talking with them; for one who has gone, or is not in just then, Holger takes it and pays what they left with him, so that nothing anybody did is ever for nothing.

using Engine;
using Game.Content;
using Game.Gen;

namespace Game.Sim;

public sealed partial class Tavern
{
    /// <summary>How many notes the board has room for; how many the player may do at once; the hour new ones are pinned up; and for how many days somebody asks for nothing more once they were helped.</summary>
    public const int Places = 6, AtOnce = 3, PinsAt = 7, RestsFor = 2;

    /// <summary>How far off a place may be that somebody asks about, in tiles; and for how many of them on the way there is a coin more.</summary>
    public const int FarthestAsked = 480, TilesACoin = 18;

    /// <summary>How many ticks after they are due the notes hang: long enough for the plots round the tavern to be planned a few ticks apart (Generation.ForeseeAround), so that no tick has to plan them all to say where a place lies.</summary>
    public const int PinsAfter = 480;

    /// <summary>The notes there are, those the player has taken on among them.</summary>
    public IReadOnlyList<TavernNote> Notes => State is { } st ? st.Notes : none;
    static readonly TavernNote[] none = [];   // asked for each frame, wherever one is

    /// <summary>True while the player reads the board.</summary>
    public bool Reading => State is { You.Page: TavernPage.Board };

    // Every morning: down with what nobody has taken on and whose time is over, and up with something new.
    void Pin(TavernState st)
    {
        double hours = Hours;
        for (int k = st.Notes.Count - 1; k >= 0; k--)
            if (!st.Notes[k].Taken && hours >= st.Notes[k].Until) st.Notes.RemoveAt(k);
        int day = (int)Math.Floor((hours - PinsAt) / 24);
        if (st.Pinned >= day) return;
        if (st.PinsIn == 0) st.PinsIn = PinsAfter;
        s.Generation?.ForeseeAround(Plots.Of(st.X + AmberhollowPlan.Wide / 2), Plots.Of(st.Y + AmberhollowPlan.High / 2), FarthestAsked / Plots.Size);
        if (--st.PinsIn > 0) return;
        st.Pinned = day;
        int open = 0;
        foreach (TavernNote note in st.Notes) open += note.Taken ? 0 : 1;
        int want = st.Chance.Between(3, 5);
        for (int tries = 0; tries < 24 && open < want && st.Notes.Count < Places; tries++) open += PinOne(st, hours) ? 1 : 0;
    }

    // Somebody who will be there tomorrow, and has not been helped these last days, pins up something they have not asked for lately. It says whether there is a note more: nobody may be free to, or what they thought of is asked for already, or too far off.
    bool PinOne(TavernState st, double hours)
    {
        Folk who = Folk.None;
        int n = 0;
        foreach (FolkKind kind in Folks.All)
        {
            if (kind.Sort == FolkSort.Stranger || Walks(kind.Who) || kind.Sort == FolkSort.Traveller && !(Bed(st, kind.Who) is { } stay && stay.From <= hours && stay.Until > hours + 20)) continue;
            if (st.Tie(kind.Who) is { Helped: > 0 } tie && DayNo - tie.HelpedOn < RestsFor || Asks(st, kind.Who)) continue;
            if (st.Chance.Below(++n) == 0) who = kind.Who;
        }
        if (who == Folk.None) return false;
        ReadOnlySpan<TavernWish> theirs = TavernWishes.Of(who);
        TavernTie between = st.TieOf(who);
        if (between.Asked == (1u << theirs.Length) - 1) between.Asked = 0;
        int chosen = -1;
        n = 0;
        for (int k = 0; k < theirs.Length; k++)
            if ((between.Asked & 1u << k) == 0 && st.Chance.Below(++n) == 0) chosen = k;
        between.Asked |= 1u << chosen;
        TavernWish wish = theirs[chosen];
        // Two notes that ask for the same would be two too many.
        foreach (TavernNote note in st.Notes)
            if (note.Wish.Kind == wish.Kind && note.Wish.What == wish.What) return false;

        int count = st.Chance.Between(wish.Least, wish.Most), coins = (wish.Pays * count + wish.Least / 2) / wish.Least;
        (int X, int Y, int Wide, int High) at = default;
        if (wish.Kind == TavernWishKind.Visit)
        {
            if (Lies(st, wish.What, out int far) is not { } laid) return false;
            (at, coins) = ((laid.X, laid.Y, laid.Width, laid.Height), coins + far / TilesACoin);
        }
        // The first place that is free, but not always the same one.
        int place = st.Chance.Below(Places);
        while (st.Notes.Exists(note => note.Place == place)) place = (place + 1) % Places;
        st.Notes.Add(new TavernNote { Wish = wish, Place = place, Count = count, Coins = coins, Until = Bed(st, who)?.Until ?? hours + 40, At = at });
        return true;
    }

    static bool Asks(TavernState st, Folk who)
    {
        foreach (TavernNote note in st.Notes)
            if (note.Wish.Who == who) return true;
        return false;
    }

    /// <summary>The nearest place of a kind to the tavern, by its structure's name, and one that has a tile of a kind if that is said; nothing if there is none near enough, or the tavern is not found yet.</summary>
    public Laid? Lies(string name, ushort with = Tiles.None) => State is { } st ? Lies(st, name, out _, with) : null;

    /// <summary>What a note the player has taken on asks for, as the corner of the screen shows it.</summary>
    public Pledge PledgeOf(TavernNote note) => new(note.Wish.Title, note.Wish.Kind switch { TavernWishKind.Bring => ErrandKind.Bring, TavernWishKind.Slay => ErrandKind.Slay, _ => ErrandKind.Visit }, note.Wish.What, Has(note), note.Count, TakenBy(note), note.At, Ready(note), note.Wish.Who);

    // The nearest place of a kind to the tavern, of all that generation has laid: nothing if none is near enough to send anybody to. Looked for outwards plot by plot, so that no more of the world is planned for it than must be.
    Laid? Lies(TavernState st, string name, out int far, ushort with = Tiles.None)
    {
        far = 0;
        if (s.Generation?.Plan is not { } plan) return null;
        int kind = plan.Structures.IndexOf(name);
        if (kind < 0) return null;
        int cx = st.X + AmberhollowPlan.Wide / 2, cy = st.Y + AmberhollowPlan.High / 2;
        Laid? best = null;
        long least = (long)FarthestAsked * FarthestAsked;
        foreach (Laid laid in plan.Placed) Weigh(laid);
        foreach (Laid laid in plan.Landmarks.Everywhere()) Weigh(laid);
        int px = Plots.Of(cx), py = Plots.Of(cy);
        for (int ring = 0; ring * Plots.Size <= FarthestAsked; ring++)
        {
            // Whatever lies in this ring of plots is at the least so far off.
            long nearest = Math.Max(0, (ring - 1) * Plots.Size);
            if (nearest * nearest > least) break;
            for (int j = -ring; j <= ring; j++)
                for (int i = -ring; i <= ring; i += Math.Abs(j) == ring ? 1 : 2 * ring)
                    foreach (Laid laid in plan.PlacedIn((px + i) * Plots.Size, (py + j) * Plots.Size, (px + i + 1) * Plots.Size - 1, (py + j + 1) * Plots.Size - 1)) Weigh(laid);
        }
        far = (int)Math.Sqrt(least);
        return best;

        void Weigh(Laid laid)
        {
            if (laid.Kind != kind) return;
            long dx = laid.Go.X - cx, dy = laid.Go.Y - cy, d = dx * dx + dy * dy;
            if (d >= least && !(best == null && d == least)) return;
            if (with != Tiles.None && !laid.Has(with)) return;
            (least, best) = (d, laid);
        }
    }

    /// <summary>The player says of a note that they will do it, or that they will not after all. It says whether anything came of it.</summary>
    public bool Promise(int place)
    {
        if (State is not { } st || !Reading || st.Notes.Find(n => n.Place == place) is not { } note) return false;
        if (!note.Taken && Following(st) >= AtOnce) return false;
        (note.Taken, note.Done) = (!note.Taken, 0);
        s.Sounds.At(Cues.NoteTaken, s.Player.Body.X, s.Player.Body.Y);
        return true;
    }

    /// <summary>How many notes the player has taken on.</summary>
    public static int Following(TavernState st)
    {
        int many = 0;
        foreach (TavernNote note in st.Notes) many += note.Taken ? 1 : 0;
        return many;
    }

    /// <summary>How much of what a note asks for there is so far: in the bag, struck down, or seen.</summary>
    public int Has(TavernNote note) => note.Wish.Kind == TavernWishKind.Bring ? s.Player.Bag.CountInSlots(Items.Named(note.Wish.What)!.Id) : note.Done;

    /// <summary>True once all of it is there.</summary>
    public bool Ready(TavernNote note) => note.Taken && Has(note) >= note.Count;

    /// <summary>Who takes it: whoever asked for it, as long as they are about these days; else Holger.</summary>
    public Folk TakenBy(TavernNote note) => State is { } st && (Folks.Of(note.Wish.Who).Sort != FolkSort.Traveller || Bed(st, note.Wish.Who) is { } stay && stay.Until > Hours) ? note.Wish.Who : Folk.Holger;

    // Which of the notes that are done somebody takes from the player as they talk: their own first, and Holger for anybody who is not there. −1 for none.
    int Takes(TavernState st, Folk who)
    {
        for (int k = 0; k < st.Notes.Count; k++)
            if (st.Notes[k].Wish.Who == who && Ready(st.Notes[k])) return k;
        if (who == Folk.Holger)
            for (int k = 0; k < st.Notes.Count; k++)
                if (Ready(st.Notes[k]) && Find(st.Notes[k].Wish.Who) is not { There: true }) return k;
        return -1;
    }

    // It is handed over, and paid for.
    void HandOver(TavernState st, TavernNote note)
    {
        TavernVisit you = st.You;
        Bag bag = s.Player.Bag;
        if (note.Wish.Kind == TavernWishKind.Bring) bag.TakeOut(Items.Named(note.Wish.What)!.Id, note.Count, s.Player.Slot);
        int over = bag.Add(Items.Coin, note.Coins);
        if (over > 0) s.Drops.Burst(Items.Coin, over, s.Player.Body.X, s.Player.Body.Y);
        s.Sounds.At(Cues.CoinsPaid, s.Player.Body.X, s.Player.Body.Y);
        Tell(TavernMoment.Paid, s.Player.Body.X, s.Player.Body.Y, Math.Min(9, note.Coins));
        TavernTie tie = st.TieOf(note.Wish.Who);
        (tie.Helped, tie.HelpedOn) = (tie.Helped + 1, DayNo);
        you.Says = you.With == note.Wish.Who ? note.Wish.Thanks : One(st, TavernWishes.Kept);
        // What they give with it comes to the hand when the talk is over, so that it can be looked at.
        if (note.Wish.Gift.Length > 0) you.Gives.Add((Items.Named(note.Wish.Gift)!.Id, note.Wish.Gifts));
        st.Notes.Remove(note);
    }

    /// <summary>A creature has been struck down by the player, or by whoever walks with them.</summary>
    internal void Fell(CreatureKind kind)
    {
        if (State is not { } st) return;
        foreach (TavernNote note in st.Notes)
            if (note.Taken && note.Wish.Kind == TavernWishKind.Slay && note.Done < note.Count && note.Wish.What == kind.Name) note.Done++;
    }

    // Three times a second: whether the player stands where somebody wanted to know about.
    void Sees(TavernState st)
    {
        if (st.Notes.Count == 0 || s.TickNo % 20 != 0) return;
        int px = Num.FloorToInt(s.Player.Body.X / TS), py = Num.FloorToInt(s.Player.Body.Y / TS);
        foreach (TavernNote note in st.Notes)
            if (note.Taken && note.Done == 0 && note.Wish.Kind == TavernWishKind.Visit && px >= note.At.X && py >= note.At.Y && px < note.At.X + note.At.Wide && py < note.At.Y + note.At.High) note.Done = 1;
    }
}
