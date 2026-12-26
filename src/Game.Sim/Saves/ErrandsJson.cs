// The lines of errands in a save (decision 0156): `errands` in world.json, an entry for every line that has been begun. A line is named, and its errand is its place in it; a line there is no longer is left out, with a word about it.

using System.Text.Json;
using Engine.Platform;
using Game.Content;
using Game.Sim;

namespace Game.Saves;

/// <summary>One line as a save holds it.</summary>
public readonly record struct SavedErrand(string Line, int Step, bool Taken, int Done, IReadOnlyList<ErrandPlace> Places, bool Shown);

static class ErrandsJson
{
    public static void Write(Utf8JsonWriter w, Errands errands)
    {
        w.WriteStartArray("errands");
        foreach (ErrandState line in errands.Lines)
        {
            if (line is { Step: 0, Taken: false }) continue;
            w.WriteStartObject();
            w.WriteString("line", line.Line.Name);
            w.WriteNumber("step", line.Step);
            if (line.Taken) w.WriteBoolean("taken", true);
            if (line.Done != 0) w.WriteNumber("done", line.Done);
            if (line.Places.Length > 0)
            {
                w.WriteStartArray("places");
                foreach (ErrandPlace place in line.Places)
                {
                    w.WriteStartObject();
                    w.WriteNumber("x", place.At.X);
                    w.WriteNumber("y", place.At.Y);
                    w.WriteNumber("wide", place.At.Wide);
                    w.WriteNumber("high", place.At.High);
                    if (place.Met) w.WriteBoolean("met", true);
                    if (place.Spot is { } spot)
                    {
                        w.WriteNumber("spotX", spot.X);
                        w.WriteNumber("spotY", spot.Y);
                        if (place.Dug > 0) w.WriteNumber("dug", place.Dug);
                    }
                    w.WriteEndObject();
                }
                w.WriteEndArray();
            }
            if (!line.Shown) w.WriteBoolean("shown", false);
            w.WriteEndObject();
        }
        w.WriteEndArray();
    }

    public static IReadOnlyList<SavedErrand> Read(JsonFields f)
    {
        var read = new List<SavedErrand>();
        foreach (JsonFields g in f.List("errands"))
        {
            g.OnlyKnown("line", "step", "taken", "done", "places", "shown");
            string name = g.Text("line", "");
            if (ErrandLines.Named(name) == null || read.Exists(q => q.Line == name))
            {
                g.Notes.Lost($"{g.Where} was of a line called '{name}', which there is not, and was left out");
                continue;
            }
            var places = new List<ErrandPlace>();
            if (g.Has("places"))
                foreach (JsonFields p in g.List("places"))
                {
                    p.OnlyKnown("x", "y", "wide", "high", "met", "spotX", "spotY", "dug");
                    places.Add(new ErrandPlace((p.Whole("x", 0), p.Whole("y", 0), Math.Max(0, p.Whole("wide", 0)), Math.Max(0, p.Whole("high", 0))), p.Has("met") && p.Flag("met", false),
                        p.Has("spotX") && p.Has("spotY") ? (p.Whole("spotX", 0), p.Whole("spotY", 0)) : null, p.Has("dug") ? Math.Clamp(p.Whole("dug", 0), 0, Errands.Digs) : 0));
                }
            read.Add(new SavedErrand(name, Math.Max(0, g.Whole("step", 0)), g.Has("taken") && g.Flag("taken", false), g.Has("done") ? g.Whole("done", 0) : 0,
                places, !g.Has("shown") || g.Flag("shown", true)));
        }
        return read;
    }
}
