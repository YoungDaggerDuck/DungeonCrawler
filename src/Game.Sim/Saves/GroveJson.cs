// The Blushgrove in a save, once somebody has been there (decision 0137): world.json's `grove`; and what was being given to the player as it was written (decision 0138): its `given`. What is lit, picked and opened there is in the tiles.
// WorldJson.cs puts both into the file; Blushgrove.Resume and Giving.Resume put them back. What is left out has its default.

using System.Text.Json;
using Engine.Platform;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Saves;

static class GroveJson
{
    public static void Write(Utf8JsonWriter w, GroveState st)
    {
        w.WriteStartObject("grove");
        w.WriteNumber("x", st.X);
        w.WriteNumber("y", st.Y);
        w.WriteNumber("gave", st.Gave);
        if (st.Told) w.WriteBoolean("told", true);
        w.WriteNumber("man", (int)st.Man);
        w.WriteNumber("manFrom", (int)st.ManFrom);
        ThingsJson.Number(w, "manGone", st.ManGone);
        ThingsJson.Number(w, "manFor", st.ManFor);
        w.WriteNumber("tea", st.Tea);
        ThingsJson.Number(w, "teaFor", st.TeaFor);
        if (st.Evening) w.WriteBoolean("evening", true);
        ThingsJson.Number(w, "dusk", st.Dusk);
        ThingsJson.Number(w, "dayFor", st.DayFor);
        if (st.Flame) w.WriteBoolean("flame", true);
        if (st.Boats) w.WriteBoolean("boats", true);
        ThingsJson.Number(w, "boatsFor", st.BoatsFor);
        if (st.Papers) w.WriteBoolean("papers", true);
        ThingsJson.Number(w, "crumbsFor", st.CrumbsFor);
        w.WriteNumber("tune", st.Tune);
        ThingsJson.Number(w, "tuneFor", st.TuneFor);
        w.WriteNumber("sits", st.Sits);
        ThingsJson.Number(w, "sitsFor", st.SitsFor);
        ThingsJson.Number(w, "fromX", st.FromX);
        ThingsJson.Number(w, "fromY", st.FromY);
        ThingsJson.Number(w, "outFor", st.OutFor);
        w.WriteNumber("fox", st.Fox);
        ThingsJson.Number(w, "foxFor", st.FoxFor);
        ThingsJson.Number(w, "foxX", st.FoxX);
        ThingsJson.Number(w, "foxY", st.FoxY);
        ThingsJson.Number(w, "foxToX", st.FoxToX);
        ThingsJson.Number(w, "foxToY", st.FoxToY);
        if (st.FoxWest) w.WriteBoolean("foxWest", true);
        ThingsJson.Number(w, "wakesFor", st.WakesFor);
        w.WriteEndObject();
    }

    public static GroveState? Read(JsonFields f)
    {
        f.OnlyKnown("x", "y", "gave", "told", "man", "manFrom", "manGone", "manFor", "tea", "teaFor", "evening", "dusk", "dayFor", "flame", "boats", "boatsFor", "papers", "crumbsFor", "tune", "tuneFor", "sits", "sitsFor", "fromX", "fromY", "outFor", "fox", "foxFor", "foxX", "foxY",
            "foxToX", "foxToY", "foxWest", "wakesFor");
        if (!f.Has("x") || !f.Has("y"))
        {
            f.Notes.Lost($"{f.Where} did not say where the Blushgrove is, and was left out");
            return null;
        }
        GroveSeat Seat(string name) => (GroveSeat)Math.Clamp(f.Whole(name, 0), 0, (int)GroveSeat.Table);
        double Past(string name) => Math.Max(0, f.Number(name, 0));
        bool Is(string name) => f.Has(name) && f.Flag(name, false);
        return new GroveState
        {
            X = f.Whole("x", 0), Y = f.Whole("y", 0), Gave = f.Whole("gave", 0) & 127, Told = Is("told"), Man = Seat("man"), ManFrom = Seat("manFrom"), ManGone = Past("manGone"), ManFor = Past("manFor"),
            Tea = Math.Clamp(f.Whole("tea", 0), 0, 3), TeaFor = Past("teaFor"), Evening = Is("evening"), Dusk = Math.Clamp(f.Number("dusk", 0), 0, 1), DayFor = Past("dayFor"), Flame = Is("flame"), Boats = Is("boats"), BoatsFor = Past("boatsFor"), Papers = Is("papers"),
            CrumbsFor = f.Number("crumbsFor", -1), Tune = Math.Clamp(f.Whole("tune", 0), 0, Blushgrove.TheTune.Length), TuneFor = Past("tuneFor"), Sits = Math.Clamp(f.Whole("sits", 0), 0, 2), SitsFor = Past("sitsFor"), FromX = f.Number("fromX", 0), FromY = f.Number("fromY", 0),
            OutFor = f.Number("outFor", -1), Fox = Math.Clamp(f.Whole("fox", 0), 0, 3), FoxFor = Past("foxFor"), FoxX = Within(f.Number("foxX", 0), BlushgrovePlan.Wide), FoxY = Within(f.Number("foxY", 0), BlushgrovePlan.High), FoxToX = Within(f.Number("foxToX", 0), BlushgrovePlan.Wide),
            FoxToY = Within(f.Number("foxToY", 0), BlushgrovePlan.High), FoxWest = Is("foxWest"), WakesFor = f.Number("wakesFor", -1),
        };
    }

    // The fox is never further off than the place is wide.
    static double Within(double pixel, int tiles) => Math.Clamp(pixel, 0, tiles * World.TS - 1);

    public static void WriteGiven(Utf8JsonWriter w, IReadOnlyList<Given> all)
    {
        w.WriteStartArray("given");
        foreach (Given given in all)
        {
            w.WriteStartObject();
            w.WriteString("item", Items.Of(given.Item).Name);
            ThingsJson.Number(w, "fromX", given.FromX);
            ThingsJson.Number(w, "fromY", given.FromY);
            ThingsJson.Number(w, "for", given.For);
            w.WriteEndObject();
        }
        w.WriteEndArray();
    }

    public static List<Given> ReadGiven(JsonFields world)
    {
        var all = new List<Given>();
        foreach (JsonFields f in world.List("given"))
        {
            f.OnlyKnown("item", "fromX", "fromY", "for");
            if (Items.Named(f.Text("item", "")) is { Id: not Items.None } kind) all.Add(new Given { Item = kind.Id, FromX = f.Number("fromX", 0), FromY = f.Number("fromY", 0), For = Math.Max(0, f.Number("for", 0)) });
            else f.Notes.Lost($"{f.Where} named nothing there is, and was left out");
        }
        return all;
    }
}
