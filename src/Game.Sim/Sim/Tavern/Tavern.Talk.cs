// Talking at the tavern (Tavern.cs is the hub; decision 0145; the owner: "Can chat, some want to trade, some can be paid to follow you and help you in battle"). E or a click on somebody begins it: they stop at what they are doing and say something, and there are up to
// five things to answer, which are worked out from who they are and how things stand (Choose). The interface shows both and gives the answer as an order (Order.Say). It is over when one says goodbye, or walks away. What they say is in TavernTalk.With.cs.

using Game.Content;

namespace Game.Sim;

public sealed partial class Tavern
{
    /// <summary>What a bed for the night costs, and a round for the whole house, in coins: proposed, the owner's to judge.</summary>
    public const int BedPrice = 6, RoundPrice = 20;

    /// <summary>For how long the house drinks to whoever gave a round, in seconds; and from how far off, in pixels, a talk is over.</summary>
    public const double CheersLast = 6, Parts = 96;

    readonly List<TavernChoice> choices = [];

    /// <summary>How many things there may be to say at once: what the window has room for.</summary>
    public const int MostChoices = 5;

    // How what was asked for is handed over: to whoever asked, by its kind; and to Holger for somebody else.
    static readonly string[] Done = ["What you asked for", "They will not come back", "I have been there"];
    static readonly string[] ForWhom = [.. Enum.GetValues<Folk>().Select(static who => "This is for " + Folks.Of(who).Name)];

    /// <summary>What the player can say just now, in order; empty while they talk with nobody.</summary>
    public IReadOnlyList<TavernChoice> Choices => choices;

    bool Talk(TavernState st, Folk who)
    {
        if (TavernTalk.With(who) is not { } words || Where(st, who) == null) return false;
        Guest? guest = Find(who);
        TavernVisit you = st.You;
        TavernTie tie = st.TieOf(who);
        (you.With, you.TalksFor, you.Stood) = (who, 0, false);
        // Whoever has come to ask what it is to be goes straight to the slate.
        bool asks = guest is { ForYou: true } && you.Ordered == TavernServed.None && who is Folk.Liv or Folk.Holger;
        (you.Page, you.Says) = asks ? (TavernPage.Menu, One(st, TavernTalk.Slate)) : (TavernPage.Talk, Walks(who) ? OnTheWayTells(s.Company.With!) : who == Folk.Stranger ? HeSays(st) : Hails(who) is { } hail ? hail : tie.Met == 0 ? words.Meets : One(st, words.Greets));
        (tie.Met, tie.Day) = (tie.Met + 1, DayNo);
        Choose(st);
        return true;
    }

    /// <summary>Ends the talk, or shuts the board.</summary>
    public void Part()
    {
        if (State is { } st) Part(st);
    }

    void Part(TavernState st)
    {
        TavernVisit you = st.You;
        // What they were given meanwhile comes to their hand now, one thing after the other: the first of each to be held up, the rest of it beside it.
        if (you.Gives.Count > 0)
        {
            (double x, double y) = Where(st, you.With) ?? (s.Player.Body.X, s.Player.Body.Y - 12);
            foreach ((ushort item, int count) in you.Gives)
            {
                s.Giving.Give(item, x, y);
                if (count > 1 && s.Player.Bag.Add(item, count - 1) is > 0 and var over) s.Drops.Burst(item, over, x, y);
            }
            you.Gives.Clear();
        }
        // A game that is left is lost.
        (you.With, you.Page, you.Says, you.TalksFor, you.Dice) = (Folk.None, TavernPage.Talk, "", 0, null);
    }

    // One tick of a talk: it ends if either of them has gone, and as soon as the player means to walk, once they have stood still in it.
    void Converse(TavernState st, in PlayerInput input, double dt)
    {
        if (!Talking) return;
        TavernVisit you = st.You;
        you.TalksFor += dt;
        bool walks = Math.Abs(input.MoveX) + Math.Abs(input.MoveY) > 0.3;
        if (!walks) you.Stood = true;
        (double X, double Y)? other = you.With == Folk.None ? null : Where(st, you.With);
        bool gone = you.With != Folk.None && (other is not var (ox, oy) || Math.Abs(ox - s.Player.Body.X) + Math.Abs(oy - s.Player.Body.Y) > Parts), them = Walks(you.With);
        // Nobody gets up from a game by leaning on a key: it is given up in so many words.
        if (gone || !s.Player.Alive || !Here && !them || them && (s.Company.With!.After != 0 || !s.Company.With.Alive) || walks && you.Stood && you.Dice is null or { Step: DiceStep.Over })
        {
            Part(st);
            return;
        }
        Playing(st, dt);
        Choose(st);
    }

    // Everything that can be said now, on the page that is open.
    void Choose(TavernState st)
    {
        choices.Clear();
        TavernVisit you = st.You;
        if (you.With == Folk.None) return;
        int coins = s.Player.Bag.Coins;
        switch (you.Page)
        {
            case TavernPage.Menu:
                foreach (TavernDish stands in TavernDish.All)
                {
                    TavernDish dish = TavernDish.Of(stands.Served, Soup)!;
                    int price = OnTheHouse(st, dish) ? 0 : dish.Price;
                    choices.Add(new(TavernAnswer.Dish, dish.Title, price, (int)dish.Served, coins >= price));
                }
                choices.Add(new(TavernAnswer.Back, "Nothing, thank you"));
                return;
            case TavernPage.Trade:
                return;
            case TavernPage.Hire:
                ForHire(st, Friends.Of(you.With)!, coins);
                return;
            case TavernPage.Dice:
                ForDice(st, coins);
                return;
            case TavernPage.Errand:
                ForErrand(you);
                return;
            case TavernPage.Thanks:
                choices.Add(new(TavernAnswer.On, "Go on"));
                return;
        }
        // What they have on their mind, and what they are waiting for, first of all.
        AddErrands(you.With);
        // What was asked for comes before anything else there is to say.
        int done = Takes(st, you.With);
        choices.Add(done < 0 ? new(TavernAnswer.Chat, Walks(you.With) ? "How is it going?" : "Tell me something") : new(TavernAnswer.Deliver, st.Notes[done].Wish.Who == you.With ? Done[(int)st.Notes[done].Wish.Kind] : ForWhom[(int)st.Notes[done].Wish.Who], Index: done));
        if (Walks(you.With))
        {
            OnTheWay(st, s.Company.With!, coins);
            return;
        }
        switch (you.With)
        {
            case Folk.Holger:
                choices.Add(new(TavernAnswer.Menu, "Something to eat or drink"));
                choices.Add(st.You.RoomUntil > Hours ? new(TavernAnswer.Room, "Where is my bed?") : new(TavernAnswer.Room, "A bed for the night", BedPrice, Can: coins >= BedPrice));
                choices.Add(new(TavernAnswer.Round, "A round for all", RoundPrice, Can: coins >= RoundPrice && you.CheersFor <= 0));
                break;
            case Folk.Liv or Folk.Berit:
                choices.Add(new(TavernAnswer.Menu, "Something to eat or drink"));
                break;
            case Folk.Linnea when s.Nets.New() >= 0:
                choices.Insert(0, new(TavernAnswer.Shows, "Look what I caught"));
                break;
        }
        if (Friends.Of(you.With) != null) choices.Add(new(TavernAnswer.Hire, "Come along with me"));
        if (Deals(you.With)) choices.Add(new(TavernAnswer.Trade, "What do you have?"));
        if (Plays(st, you.With)) choices.Add(new(TavernAnswer.Play, "A game of dice"));
        choices.Add(new(TavernAnswer.Bye, "Goodbye"));
        // There is room for so many, and what they tell of themselves can wait.
        if (choices.Count > MostChoices) choices.RemoveAll(static c => c.Answer == TavernAnswer.Chat);
    }

    /// <summary>The player says one of the things they can say. It says whether that was so.</summary>
    public bool Say(int choice)
    {
        if (State is not { } st || !Talking || choice < 0 || choice >= choices.Count || !choices[choice].Can) return false;
        TavernChoice said = choices[choice];
        TavernVisit you = st.You;
        Bag bag = s.Player.Bag;
        switch (said.Answer)
        {
            case TavernAnswer.Bye:
                Part(st);
                return true;
            case TavernAnswer.Back:
                (you.Says, you.Page, you.Dice) = (you.Page == TavernPage.Dice ? TavernDice.Another : One(st, TavernTalk.With(you.With)!.Greets), TavernPage.Talk, null);
                break;
            case TavernAnswer.Play:
                OpenDice(st);
                break;
            case TavernAnswer.Stake:
                Pay(said.Price);
                Begin(st, said.Index);
                break;
            case TavernAnswer.Throw when you.Dice is { } thrown:
                Throw(st, thrown);
                Choose(st);
                return true;
            case TavernAnswer.Keep when you.Dice is { } kept:
                s.Sounds.At(Cues.PegsSet, s.Player.Body.X, s.Player.Body.Y);
                Say(st, DiceMoment.YouKeep);
                Turns(st, kept, kept.Pot);
                break;
            case TavernAnswer.Chat:
                you.Says = Walks(you.With) ? OnTheWayTells(s.Company.With!) : you.With == Folk.Stranger ? HeTells(st) : Tells(st, you.With);
                break;
            case TavernAnswer.Hire:
                (you.Page, you.Says) = (TavernPage.Hire, s.Company.With is { } already ? $"With {Folks.Of(already.Kind.Who).Name} there too? One of us is quite enough." : Friends.Of(you.With)!.Asked);
                break;
            case TavernAnswer.Days:
                Pay(said.Price);
                Hire(st, Friends.Of(you.With)!, said.Index);
                break;
            case TavernAnswer.Wait:
                s.Company.Wait(s.Company.With!.Act != FriendAct.Waits);
                Part(st);
                return true;
            case TavernAnswer.Part:
                Part(st);
                s.Company.Go();
                return true;
            case TavernAnswer.Errand or TavernAnswer.On or TavernAnswer.Yes or TavernAnswer.Later or TavernAnswer.About or TavernAnswer.Hand:
                SayOfErrand(st, said);
                break;
            case TavernAnswer.Deliver:
                if (Takes(st, you.With) is >= 0 and var done) HandOver(st, st.Notes[done]);
                break;
            case TavernAnswer.Menu:
                (you.Page, you.Says) = (TavernPage.Menu, One(st, TavernTalk.Slate));
                break;
            case TavernAnswer.Shows:
                Draws(st);
                break;
            case TavernAnswer.Trade:
                (you.Page, you.Says) = (TavernPage.Trade, One(st, TavernWares.Shows));
                break;
            case TavernAnswer.Dish:
                Orders_(st, (TavernServed)said.Index, said.Price);
                break;
            case TavernAnswer.Room when said.Price == 0:
                you.Says = TavernTalk.HasBed;
                break;
            case TavernAnswer.Room:
                Pay(said.Price);
                you.RoomUntil = (Math.Floor((Hours - 12) / 24) + 1) * 24 + 12;
                you.Says = TavernTalk.Bed;
                break;
            case TavernAnswer.Round:
                Pay(said.Price);
                (you.CheersFor, you.Says) = (CheersLast, TavernTalk.ARound);
                foreach (Guest g in st.People)
                    if (g.There && g.Spot >= 0 && AmberhollowPlan.Spots[g.Spot].Tabled && g.Who != Folk.Stranger) (g.Before, g.Lasts, g.Waits) = (TavernServed.Mug, st.Chance.Between(30.0, 50.0), 0);
                Tell(TavernMoment.Cheers, s.Player.Body.X, s.Player.Body.Y);
                break;
        }
        you.TalksFor = 0;
        Choose(st);
        return true;

        void Pay(int coins)
        {
            if (coins <= 0) return;
            bag.Pay(coins);
            s.Sounds.At(Cues.CoinsPaid, s.Player.Body.X, s.Player.Body.Y);
            Tell(TavernMoment.Pays, s.Player.Body.X, s.Player.Body.Y, coins);
        }

        void Orders_(TavernState st, TavernServed served, int price)
        {
            if (you.Ordered != TavernServed.None) you.Says = TavernTalk.Already;
            else if (you.Seat >= 0 && !Nothing(you.Before)) you.Says = TavernTalk.Full;
            else
            {
                Pay(price);
                if (price == 0) you.Treated = DayNo;
                you.Ordered = served;
                you.Says = price == 0 ? TavernTalk.OnTheHouse : One(st, you.Seat >= 0 && AmberhollowPlan.Spots[you.Seat].Tabled ? TavernTalk.Ordered : TavernTalk.OrderedStanding);
                // Whoever stood there to ask is off to fetch it.
                foreach (Guest g in st.People)
                    if (g.ForYou) (g.ForYou, g.Stays) = (false, Math.Min(g.Stays, g.For + 0.4));
            }
            you.Page = TavernPage.Talk;
        }
    }

    // The first mug or cup of each day.
    bool OnTheHouse(TavernState st, TavernDish dish) => st.You.Treated != DayNo && dish.Served is (TavernServed.Mug or TavernServed.Tea);

    // Something they have not told yet, any of it; and when all is told, it begins again.
    static string Tells(TavernState st, Folk who)
    {
        string[] chats = TavernTalk.With(who)!.Chats;
        TavernTie tie = st.TieOf(who);
        uint all = chats.Length == 32 ? uint.MaxValue : (1u << chats.Length) - 1;
        if ((tie.Heard & all) == all) tie.Heard = 0;
        int n = 0, chosen = 0;
        for (int k = 0; k < chats.Length; k++)
            if ((tie.Heard & 1u << k) == 0 && chats[k] != st.You.Says && st.Chance.Below(++n) == 0) chosen = k;
        tie.Heard |= 1u << chosen;
        return chats[chosen];
    }

    static string One(TavernState st, string[] of) => of[st.Chance.Below(of.Length)];
}
