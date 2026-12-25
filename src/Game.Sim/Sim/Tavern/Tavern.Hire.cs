// Hiring somebody at the tavern, and talking with them on the way (Tavern.cs is the hub; decision 0148). Whoever has a line in Content/Friends.cs is asked in the talk window whether they will come along, and for how many days; from then on they are no guest but walk with the player (Company.cs), and are talked to wherever that is: with E
// while the pointer is on them. Their bed stays theirs, so that they are at the tavern again when their time is up.

using Game.Content;

namespace Game.Sim;

public sealed partial class Tavern
{
    static readonly string[] forDays = ["For one day", "For two days", "For three days"];

    /// <summary>True for whoever walks with the player now.</summary>
    public bool Walks(Folk who) => who != Folk.None && s.Company.With is { } f && f.Kind.Who == who;

    /// <summary>Where somebody the player talks with is, in art pixels of the world: a guest of the house, or whoever walks with them; nothing if nowhere.</summary>
    (double X, double Y)? Where(TavernState st, Folk who) => Walks(who) ? (s.Company.With!.Body.X, s.Company.With.Body.Y) : Find(who) is { } g ? (st.X * TS + g.X, st.Y * TS + g.Y) : null;

    // What one can say to whoever may be hired: on the page for it.
    void ForHire(TavernState st, FriendKind hand, int coins)
    {
        if (s.Company.With == null)
            for (int n = 1; n <= Friends.MostDays; n++) choices.Add(new(TavernAnswer.Days, forDays[n - 1], n * hand.Price, n, coins >= n * hand.Price));
        choices.Add(new(TavernAnswer.Back, s.Company.With == null ? "Another time" : "I see"));
    }

    // And to whoever walks with the player.
    void OnTheWay(TavernState st, Friend friend, int coins)
    {
        choices.Add(new(TavernAnswer.Days, "Stay a day more", friend.Kind.Price, 1, coins >= friend.Kind.Price && friend.Until - Hours <= 24 * (Friends.MostDays - 1)));
        bool sits = friend.Act == FriendAct.Sits;
        if (!sits) choices.Add(friend.Act == FriendAct.Waits ? new(TavernAnswer.Wait, "Come along again") : new(TavernAnswer.Wait, "Wait here for me"));
        if (sits && Plays(st, friend.Kind.Who)) choices.Add(new(TavernAnswer.Play, "A game of dice"));
        choices.Add(new(TavernAnswer.Part, "We part here"));
        choices.Add(new(TavernAnswer.Bye, sits ? "Cheers" : "On we go"));
    }

    // They come along: from where they are, and with a word about it.
    void Hire(TavernState st, FriendKind hand, int days)
    {
        double until = Hours + 24 * days;
        if (s.Company.With is { } friend)
        {
            (friend.Until, friend.Warned) = (friend.Until + 24 * days, false);
            st.You.Says = hand.Hired;
            return;
        }
        Guest g = Find(hand.Who)!;
        (double x, double y) = (st.X * TS + g.X, st.Y * TS + g.Y);
        if (g.There && g.Spot >= 0 && AmberhollowPlan.Spots[g.Spot] is { Sits: true } seat) (x, y) = ((st.X + seat.FromX + 0.5) * TS, (st.Y + seat.FromY + 0.5) * TS);
        s.Company.Join(hand, x, y, until, st.Chance.NextUInt());
        st.People.Remove(g);
        // Their bed is kept for them, and a night after.
        for (int k = 0; k < st.Stays.Count; k++)
            if (st.Stays[k].Who == hand.Who) st.Stays[k] = st.Stays[k] with { Until = Math.Max(st.Stays[k].Until, Math.Floor(until / 24) * 24 + 24 + 10) };
        (st.You.Page, st.You.Says) = (TavernPage.Talk, hand.Hired);
    }

    // What they tell on the way, one story after the other.
    static string OnTheWayTells(Friend friend)
    {
        string[] talks = friend.Kind.Talks;
        uint all = (1u << talks.Length) - 1;
        if ((friend.Told & all) == all) friend.Told = 0;
        int k = 0;
        while ((friend.Told & 1u << k) != 0) k++;
        friend.Told |= 1u << k;
        return talks[k];
    }

    /// <summary>True where whoever walks with the player has only to stay to be at home: in the hollow, while a bed there is theirs, or at the player's table.</summary>
    internal bool IsHome(Friend friend) => State is { } st && Within(st, 2) && (Home(st, friend.Kind.Who, Hours) || Find(friend.Kind.Who) != null);

    /// <summary>Whoever walked with the player is a guest again, from where they stand: they have come back with them.</summary>
    internal bool TakesBack(Friend friend)
    {
        if (State is not { } st) return false;
        // Whoever sat with the player sits on.
        if (Find(friend.Kind.Who) is { } sat)
        {
            sat.Stays = sat.For + st.Chance.Between(20.0, 60.0);
            return true;
        }
        if (!IsHome(friend)) return false;
        TavernSpot foot = AmberhollowPlan.Spots[road];
        int tx = Engine.Num.FloorToInt(friend.Body.X / TS) - st.X, ty = Engine.Num.FloorToInt(friend.Body.Y / TS) - st.Y;
        var g = new Guest { Who = friend.Kind.Who, X = friend.Body.X - st.X * TS, Y = friend.Body.Y - st.Y * TS, Way = SpotWay.South, GoalX = foot.FromX, GoalY = foot.FromY, BackX = (tx + 0.5) * TS, BackY = (ty + 0.5) * TS };
        st.People.Add(g);
        Next(st, g);
        return true;
    }

    // Away from the house E is for whoever walks with the player only while the pointer is on them and nothing is the matter: a click there digs, builds and strikes as ever.
    TavernUse Met(TavernState st, in PlayerInput input)
    {
        if (Talking || !s.Player.Alive || s.Giving.Now != null || s.Blushgrove.Holds || s.Blushgrove.Chosen.Spot != GroveSpot.None || s.Company.With is not { Alive: true, After: 0 } f || f.Act is not (FriendAct.Follows or FriendAct.Waits)) return default;
        double dx = f.Body.X - s.Player.Body.X, dy = f.Body.Y - s.Player.Body.Y;
        if (dx * dx + dy * dy > CounterReach * CounterReach || Math.Abs(input.AimX - f.Body.X) > 10 || input.AimY > f.Body.Y + 4 || input.AimY < f.Body.Y - 34) return default;
        return new TavernUse(TavernThing.Person, (int)f.Kind.Who, f.Body.X, f.Body.Y, 18, 34);
    }
}
