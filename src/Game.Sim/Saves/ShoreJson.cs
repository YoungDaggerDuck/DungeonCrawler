// What the shore remembers, in a save (decision 0168): `shore` in world.json, left out while there is nothing to it. The treasures that have been dealt out, by the names of their items; the crosses the player has been told of; the squares of the shore that have been taken from, each with the tick it was, how
// often the sea has brought it something since, and whether that lies there; the chests that are being opened; and a chart that is still being drawn. What cannot be read of it is left out.

using System.Text.Json;
using Engine.Platform;
using Game.Content;
using Game.Sim;

namespace Game.Saves;

static class ShoreJson
{
    public static void Write(Utf8JsonWriter w, Shore shore)
    {
        ShoreKept kept = shore.Keep();
        if (kept.Dealt.Count == 0 && kept.Crosses.Count == 0 && kept.Taken.Count == 0 && kept.Opening.Count == 0 && kept.Chart == null) return;
        w.WriteStartObject("shore");
        w.WriteStartArray("dealt");
        foreach (string name in kept.Dealt) w.WriteStringValue(name);
        w.WriteEndArray();
        w.WriteStartArray("crosses");
        foreach ((int x, int y) in kept.Crosses) Place(w, x, y, null);
        w.WriteEndArray();
        w.WriteStartArray("taken");
        foreach (ShoreTaken t in kept.Taken)
            Place(w, t.X, t.Y, () =>
            {
                if (t.Lies == FindLies.Shallows) w.WriteBoolean("wet", true);
                w.WriteNumber("at", t.At);
                if (t.Times > 0) w.WriteNumber("times", t.Times);
                if (t.Back) w.WriteBoolean("back", true);
            });
        w.WriteEndArray();
        w.WriteStartArray("opening");
        foreach (ShoreChest c in kept.Opening) Place(w, c.X, c.Y, () => w.WriteNumber("for", c.For));
        w.WriteEndArray();
        if (kept.Chart is { } chart)
        {
            w.WritePropertyName("chart");
            Place(w, chart.X, chart.Y, () => w.WriteNumber("row", chart.Row));
        }
        w.WriteEndObject();
    }

    static void Place(Utf8JsonWriter w, int x, int y, Action? more)
    {
        w.WriteStartObject();
        w.WriteNumber("x", x);
        w.WriteNumber("y", y);
        more?.Invoke();
        w.WriteEndObject();
    }

    public static ShoreKept Read(JsonFields f)
    {
        f.OnlyKnown("dealt", "crosses", "taken", "opening", "chart");
        var dealt = new List<string>();
        foreach (string name in f.Texts("dealt"))
            if (Items.Named(name) == null) f.Notes.Lost($"{f.Where} had dealt out '{name}', which there is not, and that was left out");
            else if (!dealt.Contains(name)) dealt.Add(name);
        var crosses = new List<(int, int)>();
        foreach (JsonFields g in f.List("crosses"))
        {
            g.OnlyKnown("x", "y");
            (int, int) at = (g.Whole("x", 0), g.Whole("y", 0));
            if (!crosses.Contains(at)) crosses.Add(at);
        }
        var taken = new Dictionary<(int, int, FindLies), ShoreTaken>();
        foreach (JsonFields g in f.List("taken"))
        {
            g.OnlyKnown("x", "y", "wet", "at", "times", "back");
            var t = new ShoreTaken(g.Whole("x", 0), g.Whole("y", 0), g.Flag("wet", false) ? FindLies.Shallows : FindLies.Sand, Math.Max(-1, g.Long("at", -1)), Math.Clamp(g.Whole("times", 0), 0, 1_000_000), g.Flag("back", false));
            taken[(t.X, t.Y, t.Lies)] = t;
        }
        var opening = new List<ShoreChest>();
        foreach (JsonFields g in f.List("opening"))
        {
            g.OnlyKnown("x", "y", "for");
            opening.Add(new ShoreChest { X = g.Whole("x", 0), Y = g.Whole("y", 0), For = Math.Clamp(g.Whole("for", 0), 0, Shore.EmptyAt) });
        }
        ShoreChart? chart = null;
        if (f.Has("chart"))
        {
            JsonFields g = f.Object("chart");
            g.OnlyKnown("x", "y", "row");
            chart = new ShoreChart(g.Whole("x", 0), g.Whole("y", 0), Math.Clamp(g.Whole("row", 0), -Shore.ChartReach, Shore.ChartReach + 1));
        }
        return new ShoreKept(dealt, crosses, [.. taken.Values], opening, chart);
    }
}
