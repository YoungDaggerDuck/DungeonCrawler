// The tavern in a save, once somebody has been there (decision 0141): world.json's `tavern`. Its lamps are tiles, and in the chunks. WorldJson.cs puts it into the file; Tavern.Resume puts it back. People are named, places are by their number in
// AmberhollowPlan.Spots, which changes only with a new version of what generation makes; a number that is none of them leaves whoever said it to begin again from the road. What is left out has its default.

using System.Text.Json;
using Engine;
using Engine.Platform;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Saves;

static class TavernJson
{
    public static void Write(Utf8JsonWriter w, TavernState st)
    {
        w.WriteStartObject("tavern");
        w.WriteNumber("x", st.X);
        w.WriteNumber("y", st.Y);
        ThingsJson.Number(w, "slept", st.Slept);
        w.WriteNumber("seed", (long)st.Seed);
        w.WriteNumber("chance", (long)st.Chance.State);
        w.WriteNumber("day", st.Day);
        if (st.Plays) w.WriteBoolean("plays", true);
        ThingsJson.Number(w, "playsFor", st.PlaysFor);
        ThingsJson.Number(w, "strangerBack", st.StrangerBack);
        // What there has been between him and the player (decision 0149).
        if (st.Dared > 0)
        {
            ThingsJson.Number(w, "strangerStays", st.StrangerStays);
            w.WriteNumber("dared", st.Dared);
            if (st.Cloaked) w.WriteBoolean("cloaked", true);
            w.WriteNumber("hinted", st.Hinted);
            w.WriteNumber("hintedOf", st.HintedOf);
        }
        if (st.Carried) w.WriteBoolean("carried", true);
        TavernVisitJson.Write(w, st);
        TavernVisitJson.Shelves(w, st);
        TavernNotesJson.Write(w, st);
        w.WriteStartArray("stalls");
        foreach (Folk keeps in st.Stalls)
        {
            w.WriteStartObject();
            w.WriteString("who", keeps.ToString());
            w.WriteEndObject();
        }
        w.WriteEndArray();
        w.WriteStartArray("stays");
        foreach (Stay stay in st.Stays)
        {
            w.WriteStartObject();
            w.WriteString("who", stay.Who.ToString());
            ThingsJson.Number(w, "from", stay.From);
            ThingsJson.Number(w, "until", stay.Until);
            w.WriteNumber("bed", stay.Bed);
            w.WriteEndObject();
        }
        w.WriteEndArray();
        w.WriteStartArray("people");
        foreach (Guest g in st.People)
        {
            w.WriteStartObject();
            w.WriteString("who", g.Who.ToString());
            ThingsJson.Number(w, "x", g.X);
            ThingsJson.Number(w, "y", g.Y);
            w.WriteNumber("way", (int)g.Way);
            w.WriteNumber("step", (int)g.Step);
            w.WriteNumber("spot", g.Spot);
            w.WriteNumber("goalX", g.GoalX);
            w.WriteNumber("goalY", g.GoalY);
            ThingsJson.Number(w, "toX", g.ToX);
            ThingsJson.Number(w, "toY", g.ToY);
            w.WriteNumber("toWay", (int)g.ToWay);
            ThingsJson.Number(w, "backX", g.BackX);
            ThingsJson.Number(w, "backY", g.BackY);
            ThingsJson.Number(w, "for", g.For);
            ThingsJson.Number(w, "stays", g.Stays);
            ThingsJson.Number(w, "walked", g.Walked);
            w.WriteNumber("before", (int)g.Before);
            ThingsJson.Number(w, "lasts", g.Lasts);
            ThingsJson.Number(w, "waits", g.Waits);
            w.WriteNumber("carries", g.Carries);
            w.WriteString("serves", g.Serves.ToString());
            if (g.Going) w.WriteBoolean("going", true);
            if (g.ForYou) w.WriteBoolean("forYou", true);
            w.WriteNumber("last", (int)g.Last);
            w.WriteNumber("last2", (int)g.Before2);
            ThingsJson.Number(w, "pushes", g.Pushes);
            w.WriteNumber("nearest", g.Nearest);
            if (g.Hide >= 0) w.WriteNumber("hide", g.Hide);
            w.WriteEndObject();
        }
        w.WriteEndArray();
        w.WriteEndObject();
    }

    public static TavernState? Read(JsonFields f)
    {
        f.OnlyKnown("x", "y", "slept", "seed", "chance", "day", "plays", "playsFor", "strangerBack", "strangerStays", "dared", "cloaked", "hinted", "hintedOf", "carried", "stalls", "stays", "people", "you", "ties", "shelves", "pinned", "notes");
        if (!f.Has("x") || !f.Has("y"))
        {
            f.Notes.Lost($"{f.Where} did not say where the tavern is, and was left out");
            return null;
        }
        var st = new TavernState
        {
            X = f.Whole("x", 0), Y = f.Whole("y", 0), Slept = Math.Max(0, f.Number("slept", 0)), Seed = Chance(f, "seed"), Chance = new Mulberry32(Chance(f, "chance")), Day = f.Whole("day", TavernState.Never),
            Plays = f.Has("plays") && f.Flag("plays", false), PlaysFor = Math.Max(0, f.Number("playsFor", 0)), StrangerBack = Math.Max(0, f.Number("strangerBack", 0)),
            StrangerStays = f.Has("strangerStays") ? Math.Max(0, f.Number("strangerStays", 0)) : 0, Dared = f.Has("dared") ? Math.Clamp(f.Whole("dared", 0), 0, 9999) : 0, Cloaked = f.Has("cloaked") && f.Flag("cloaked", false),
            Hinted = f.Has("hinted") ? Math.Clamp(f.Whole("hinted", 0), 0, 9999) : 0, HintedOf = f.Has("hintedOf") ? Math.Clamp(f.Whole("hintedOf", 0), 0, TavernTalk.Hidden.Length - 1) : 0, Carried = f.Has("carried") && f.Flag("carried", false),
            You = TavernVisitJson.Read(f),
        };
        TavernVisitJson.Ties(f, st);
        TavernVisitJson.Shelves(f, st);
        TavernNotesJson.Read(f, st);
        // Whose things lie on the stalls: none, in a save from before anybody laid theirs out.
        if (f.Has("stalls") && f.List("stalls") is { } stalls)
            for (int k = 0; k < Math.Min(stalls.Count, st.Stalls.Length); k++)
            {
                stalls[k].OnlyKnown("who");
                if (Who(stalls[k], "who") is var keeps && Tavern.Sells(keeps) && Array.IndexOf(st.Stalls, keeps) < 0) st.Stalls[k] = keeps;
            }
        foreach (JsonFields g in f.List("stays"))
        {
            g.OnlyKnown("who", "from", "until", "bed");
            var stay = new Stay(Who(g, "who"), g.Number("from", 0), g.Number("until", 0), g.Whole("bed", -1));
            if (stay.Who != Folk.None && stay.Bed >= 0 && stay.Bed < AmberhollowPlan.Spots.Length && AmberhollowPlan.Spots[stay.Bed].Kind == TavernSpotKind.Bed) st.Stays.Add(stay);
            else g.Notes.Lost($"{g.Where} was a bed for nobody, or none, and was left out");
        }
        foreach (JsonFields g in f.List("people"))
        {
            g.OnlyKnown("who", "x", "y", "way", "step", "spot", "goalX", "goalY", "toX", "toY", "toWay", "backX", "backY", "for", "stays", "walked", "before", "lasts", "waits", "carries", "serves", "going", "forYou", "last", "last2", "pushes", "nearest", "hide");
            Folk who = Who(g, "who");
            int spot = g.Whole("spot", -1), goalX = g.Whole("goalX", 0), goalY = g.Whole("goalY", 0);
            // Where they are on their way to is a tile one walks on, or the one before a place of theirs, which may be at the foot of something.
            if (who == Folk.None || spot >= AmberhollowPlan.Spots.Length || !TavernMap.Walks(goalX, goalY) && !(spot >= 0 && AmberhollowPlan.Spots[spot] is var there && there.FromX == goalX && there.FromY == goalY))
            {
                g.Notes.Lost($"{g.Where} was nobody, or nowhere, and was left out");
                continue;
            }
            st.People.Add(new Guest
            {
                Who = who, X = Within(g, "x", AmberhollowPlan.Wide), Y = Within(g, "y", AmberhollowPlan.High), Way = Way(g, "way"), Step = (GuestStep)Math.Clamp(g.Whole("step", 0), 0, (int)GuestStep.Settles), Spot = Math.Max(-1, spot), GoalX = goalX, GoalY = goalY,
                ToX = Within(g, "toX", AmberhollowPlan.Wide), ToY = Within(g, "toY", AmberhollowPlan.High), ToWay = Way(g, "toWay"), BackX = Within(g, "backX", AmberhollowPlan.Wide), BackY = Within(g, "backY", AmberhollowPlan.High), For = Math.Max(0, g.Number("for", 0)),
                Stays = Math.Max(0, g.Number("stays", 0)), Walked = Math.Max(0, g.Number("walked", 0)), Before = (TavernServed)Math.Clamp(g.Whole("before", 0), 0, (int)TavernServed.Tea), Lasts = g.Number("lasts", 0), Waits = Math.Max(0, g.Number("waits", 0)),
                Carries = Math.Clamp(g.Whole("carries", 0), 0, Tavern.OnTheTray), Serves = Who(g, "serves"), Going = g.Has("going") && g.Flag("going", false), ForYou = g.Has("forYou") && g.Flag("forYou", false), Last = Kind(g, "last"), Hide = g.Has("hide") ? Math.Clamp(g.Whole("hide", -1), -1, TavernHides.All.Count - 1) : -1, Before2 = Kind(g, "last2"), Pushes = g.Number("pushes", 0),
                Nearest = g.Has("nearest") ? Math.Clamp(g.Whole("nearest", TavernMap.Never), 0, TavernMap.Never) : TavernMap.Never,
            });
        }
        return st;
    }

    static Folk Who(JsonFields f, string name) => Folks.Named(f.Text(name, "None"));
    static uint Chance(JsonFields f, string name) => unchecked((uint)(long)Math.Clamp(f.Number(name, 1), 0, uint.MaxValue));
    static SpotWay Way(JsonFields f, string name) => (SpotWay)Math.Clamp(f.Whole(name, 0), 0, (int)SpotWay.West);
    static TavernSpotKind Kind(JsonFields f, string name) => (TavernSpotKind)Math.Clamp(f.Whole(name, 0), 0, (int)TavernSpotKind.Road);
    static double Within(JsonFields f, string name, int tiles) => Math.Clamp(f.Number(name, 0), 0, tiles * World.TS - 0.001);
}
