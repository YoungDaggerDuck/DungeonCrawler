// The places the player has found and the marks they have set on their map (Sim/Chart.cs, decision 0155), in world.json: `chart`. The tiles they have seen are in a file of their own (ChartFile.cs).

using System.Text.Json;
using Engine.Platform;
using Game.Sim;

namespace Game.Saves;

static class ChartJson
{
    public static void Write(Utf8JsonWriter w, Chart chart)
    {
        w.WriteStartObject("chart");
        Places("places", chart.Places);
        if (chart.Told.Count > 0) Places("told", chart.Told);
        w.WriteStartArray("marks");
        foreach ((int x, int y) in chart.Marks)
        {
            w.WriteStartObject();
            w.WriteNumber("x", x);
            w.WriteNumber("y", y);
            w.WriteEndObject();
        }
        w.WriteEndArray();
        w.WriteEndObject();

        void Places(string name, IReadOnlyList<ChartPlace> all)
        {
            w.WriteStartArray(name);
            foreach (ChartPlace place in all)
            {
                w.WriteStartObject();
                w.WriteString("name", place.Name);
                w.WriteNumber("x", place.X);
                w.WriteNumber("y", place.Y);
                w.WriteNumber("wide", place.Wide);
                w.WriteNumber("high", place.High);
                w.WriteEndObject();
            }
            w.WriteEndArray();
        }
    }

    static List<ChartPlace> PlacesOf(JsonFields f, string name)
    {
        var places = new List<ChartPlace>();
        if (!f.Has(name)) return places;
        foreach (JsonFields g in f.List(name))
        {
            g.OnlyKnown("name", "x", "y", "wide", "high");
            var place = new ChartPlace(g.Text("name", ""), g.Whole("x", 0), g.Whole("y", 0), Math.Max(1, g.Whole("wide", 1)), Math.Max(1, g.Whole("high", 1)));
            if (place.Name.Length > 0 && !places.Contains(place)) places.Add(place);
        }
        return places;
    }

    public static (List<ChartPlace> Places, List<(int X, int Y)> Marks, List<ChartPlace> Told) Read(JsonFields f)
    {
        f.OnlyKnown("places", "marks", "told");
        List<ChartPlace> places = PlacesOf(f, "places"), told = PlacesOf(f, "told");
        told.RemoveAll(places.Contains);
        var marks = new List<(int, int)>();
        foreach (JsonFields g in f.List("marks"))
        {
            g.OnlyKnown("x", "y");
            if (marks.Count < Chart.MarksMost) marks.Add((g.Whole("x", 0), g.Whole("y", 0)));
        }
        return (places, marks, told);
    }
}
