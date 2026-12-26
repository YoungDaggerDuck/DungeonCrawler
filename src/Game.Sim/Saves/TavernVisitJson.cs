// The player's own part at the tavern in a save (decision 0145): `you` and `ties` in world.json's `tavern` (TavernJson.cs). What is left out has its default; a place that is none, somebody who is nobody, and a talk with them are left out.

using System.Text.Json;
using Engine.Platform;
using Game.Content;
using Game.Sim;

namespace Game.Saves;

static class TavernVisitJson
{
    public static void Write(Utf8JsonWriter w, TavernState st)
    {
        TavernVisit you = st.You;
        w.WriteStartObject("you");
        w.WriteNumber("seat", you.Seat);
        ThingsJson.Number(w, "seatFor", you.SeatFor);
        ThingsJson.Number(w, "outFor", you.OutFor);
        ThingsJson.Number(w, "fromX", you.FromX);
        ThingsJson.Number(w, "fromY", you.FromY);
        w.WriteNumber("before", (int)you.Before);
        w.WriteNumber("left", you.Left);
        ThingsJson.Number(w, "takesFor", you.TakesFor);
        w.WriteNumber("ordered", (int)you.Ordered);
        ThingsJson.Number(w, "waits", you.Waits);
        ThingsJson.Number(w, "askedFor", you.AskedFor);
        w.WriteNumber("treated", you.Treated);
        w.WriteString("with", you.With.ToString());
        w.WriteNumber("page", (int)you.Page);
        w.WriteString("says", you.Says);
        ThingsJson.Number(w, "talksFor", you.TalksFor);
        if (you.Stood) w.WriteBoolean("stood", true);
        ThingsJson.Number(w, "roomUntil", you.RoomUntil);
        ThingsJson.Number(w, "sleepsFor", you.SleepsFor);
        ThingsJson.Number(w, "cheersFor", you.CheersFor);
        w.WriteNumber("patted", you.Patted);
        if (you.Dice is { } dice)
        {
            w.WriteStartObject("dice");
            w.WriteNumber("stake", dice.Stake);
            w.WriteNumber("yours", dice.Yours);
            w.WriteNumber("theirs", dice.Theirs);
            w.WriteNumber("pot", dice.Pot);
            w.WriteBoolean("mine", dice.Mine);
            w.WriteNumber("face", dice.Face);
            w.WriteNumber("before", (long)dice.Before);
            w.WriteNumber("step", (int)dice.Step);
            ThingsJson.Number(w, "for", dice.For);
            ThingsJson.Number(w, "thinks", dice.Thinks);
            w.WriteEndObject();
        }
        if (you.Gives.Count > 0)
        {
            w.WriteStartArray("gives");
            foreach ((ushort item, int count) in you.Gives)
            {
                w.WriteStartObject();
                w.WriteString("item", Items.Of(item).Name);
                w.WriteNumber("count", count);
                w.WriteEndObject();
            }
            w.WriteEndArray();
        }
        // What is told of an errand just now (decision 0156).
        if (you.Page is TavernPage.Errand or TavernPage.Thanks)
        {
            w.WriteString("line", ErrandLines.All[you.Line].Name);
            w.WriteNumber("leaf", you.Leaf);
        }
        w.WriteEndObject();
        w.WriteStartArray("ties");
        foreach (FolkKind kind in Folks.All)
        {
            if (st.Tie(kind.Who) is not { } tie) continue;
            w.WriteStartObject();
            w.WriteString("who", kind.Who.ToString());
            w.WriteNumber("met", tie.Met);
            w.WriteNumber("day", tie.Day);
            w.WriteNumber("heard", (long)tie.Heard);
            w.WriteNumber("helped", tie.Helped);
            w.WriteNumber("helpedOn", tie.HelpedOn);
            w.WriteNumber("asked", (long)tie.Asked);
            // Whoever has played dice with them (decision 0150).
            if (tie.Played > 0)
            {
                w.WriteNumber("played", tie.Played);
                w.WriteNumber("beaten", tie.Beaten);
                w.WriteNumber("lost", tie.Lost);
                w.WriteNumber("lostOn", tie.LostOn);
            }
            w.WriteEndObject();
        }
        w.WriteEndArray();
    }

    public static TavernVisit Read(JsonFields f)
    {
        if (!f.Has("you")) return new TavernVisit();
        JsonFields g = f.Object("you");
        g.OnlyKnown("seat", "seatFor", "outFor", "fromX", "fromY", "before", "left", "takesFor", "ordered", "waits", "askedFor", "treated", "with", "page", "says", "talksFor", "stood", "roomUntil", "sleepsFor", "cheersFor", "patted", "gives", "dice", "line", "leaf");
        int seat = g.Whole("seat", -1);
        Folk with = Folks.Named(g.Text("with", "None"));
        bool sits = seat >= 0 && seat < AmberhollowPlan.Spots.Length && (AmberhollowPlan.Spots[seat].Sits || seat == Tavern.Bedside), talks = with != Folk.None && TavernTalk.With(with) != null;
        var page = (TavernPage)Math.Clamp(g.Whole("page", 0), 0, (int)TavernPage.Thanks);
        int line = Errands.IndexOf(g.Text("line", ""));
        if (page is TavernPage.Errand or TavernPage.Thanks && line < 0) page = TavernPage.Talk;
        var you = new TavernVisit
        {
            Seat = sits ? seat : -1, SeatFor = Math.Max(0, g.Number("seatFor", 0)), OutFor = sits ? g.Number("outFor", -1) : -1, FromX = g.Number("fromX", 0), FromY = g.Number("fromY", 0),
            Before = sits ? Served(g, "before") : TavernServed.None, Left = Math.Clamp(g.Whole("left", 0), 0, TavernDish.Times), TakesFor = g.Number("takesFor", -1),
            Ordered = Served(g, "ordered"), Waits = Math.Max(0, g.Number("waits", 0)), AskedFor = g.Number("askedFor", 0), Treated = g.Whole("treated", 0),
            With = talks ? with : Folk.None, Page = page, Line = Math.Max(0, line), Leaf = Math.Clamp(g.Whole("leaf", 0), 0, 9), Says = g.Text("says", ""), TalksFor = Math.Max(0, g.Number("talksFor", 0)), Stood = g.Has("stood") && g.Flag("stood", false),
            RoomUntil = Math.Max(0, g.Number("roomUntil", 0)), SleepsFor = sits ? g.Number("sleepsFor", -1) : -1, CheersFor = g.Number("cheersFor", 0), Patted = g.Whole("patted", 0),
            Dice = Dice(g, talks),
        };
        if (g.Has("gives"))
            foreach (JsonFields given in g.List("gives"))
            {
                given.OnlyKnown("item", "count");
                if (Items.Named(given.Text("item", "")) is { } item) you.Gives.Add((item.Id, Math.Clamp(given.Whole("count", 1), 1, 99)));
                else given.Notes.Lost($"{given.Where} was no item, and was left out");
            }
        return you;
    }

    // A game of dice under way, while its page is open; a number that cannot be is as near to it as one can be.
    static DiceGame? Dice(JsonFields g, bool talks)
    {
        if (!talks || !g.Has("dice") || g.Whole("page", 0) != (int)TavernPage.Dice) return null;
        JsonFields d = g.Object("dice");
        d.OnlyKnown("stake", "yours", "theirs", "pot", "mine", "face", "before", "step", "for", "thinks");
        return new DiceGame
        {
            Stake = Math.Clamp(d.Whole("stake", 0), 0, 999), Yours = Math.Clamp(d.Whole("yours", 0), 0, TavernDice.Wins), Theirs = Math.Clamp(d.Whole("theirs", 0), 0, TavernDice.Wins), Pot = Math.Clamp(d.Whole("pot", 0), 0, TavernDice.Wins - 1),
            Mine = d.Flag("mine", true), Face = Math.Clamp(d.Whole("face", 0), 0, TavernDice.Most), Before = unchecked((uint)(long)Math.Clamp(d.Number("before", 0), 0, uint.MaxValue)), Step = (DiceStep)Math.Clamp(d.Whole("step", 0), 0, (int)DiceStep.Over),
            For = Math.Max(0, d.Number("for", 0)), Thinks = Math.Max(0, d.Number("thinks", 0)),
        };
    }

    public static void Ties(JsonFields f, TavernState st)
    {
        foreach (JsonFields g in f.List("ties"))
        {
            g.OnlyKnown("who", "met", "day", "heard", "helped", "helpedOn", "asked", "played", "beaten", "lost", "lostOn");
            Folk who = Folks.Named(g.Text("who", "None"));
            if (who == Folk.None)
            {
                g.Notes.Lost($"{g.Where} was nobody of the tavern, and was left out");
                continue;
            }
            TavernTie tie = st.TieOf(who);
            (tie.Met, tie.Day, tie.Heard, tie.Helped) = (Math.Max(0, g.Whole("met", 0)), g.Whole("day", 0), unchecked((uint)(long)Math.Clamp(g.Number("heard", 0), 0, uint.MaxValue)), Math.Max(0, g.Whole("helped", 0)));
            if (g.Has("played")) (tie.Played, tie.Beaten, tie.Lost, tie.LostOn) = (Math.Max(0, g.Whole("played", 0)), Math.Max(0, g.Whole("beaten", 0)), Math.Max(0, g.Whole("lost", 0)), g.Whole("lostOn", 0));
            (tie.HelpedOn, tie.Asked) = (g.Whole("helpedOn", 0), unchecked((uint)(long)Math.Clamp(g.Number("asked", 0), 0, uint.MaxValue)));
        }
    }

    public static void Shelves(Utf8JsonWriter w, TavernState st)
    {
        w.WriteStartArray("shelves");
        foreach (TavernShelf shelf in st.Shelves)
        {
            w.WriteStartObject();
            w.WriteString("who", shelf.Who.ToString());
            ThingsJson.Number(w, "since", shelf.Since);
            w.WriteString("wants", Items.Of(shelf.Wants).Name);
            w.WriteStartArray("wares");
            foreach ((ushort item, int price, int left) in shelf.Wares)
            {
                w.WriteStartObject();
                w.WriteString("item", Items.Of(item).Name);
                w.WriteNumber("price", price);
                w.WriteNumber("left", left);
                w.WriteEndObject();
            }
            w.WriteEndArray();
            w.WriteEndObject();
        }
        w.WriteEndArray();
    }

    public static void Shelves(JsonFields f, TavernState st)
    {
        foreach (JsonFields g in f.List("shelves"))
        {
            g.OnlyKnown("who", "since", "wants", "wares");
            Folk who = Folks.Named(g.Text("who", "None"));
            if (!Tavern.Trades(who))
            {
                g.Notes.Lost($"{g.Where} was the shelf of nobody who trades, and was left out");
                continue;
            }
            var shelf = new TavernShelf { Who = who, Since = g.Number("since", 0), Wants = Items.Named(g.Text("wants", ""))?.Id ?? Items.None };
            foreach (JsonFields ware in g.List("wares"))
            {
                ware.OnlyKnown("item", "price", "left");
                if (Items.Named(ware.Text("item", "")) is { } item && shelf.Wares.Count < TavernWares.Most) shelf.Wares.Add((item.Id, Math.Max(1, ware.Whole("price", 1)), Math.Max(0, ware.Whole("left", 0))));
                else ware.Notes.Lost($"{ware.Where} was no item, and was left out");
            }
            st.Shelves.Add(shelf);
        }
    }

    static TavernServed Served(JsonFields f, string name) => (TavernServed)Math.Clamp(f.Whole(name, 0), 0, (int)TavernServed.Tea);
}
