// The flowers of the green book that are out in the world, in a save (decision 0158): `flowers` in world.json, an entry for each that an errand asks for now (Herbal.Grows). One is named; what cannot be read of it is as at its beginning, and one that is no flower is left out with a word: it is given a place anew.

using System.Text.Json;
using Engine.Platform;
using Game.Content;
using Game.Sim;

namespace Game.Saves;

static class HerbalJson
{
    public static void Write(Utf8JsonWriter w, Herbal herbal)
    {
        w.WriteStartArray("flowers");
        foreach (FlowerState f in herbal.Grows)
        {
            w.WriteStartObject();
            w.WriteString("flower", f.Kind.Name);
            if (f.Stands)
            {
                w.WriteBoolean("stands", true);
                ThingsJson.Number(w, "x", f.X);
                ThingsJson.Number(w, "y", f.Y);
                w.WriteString("act", f.Act.ToString().ToLowerInvariant());
                ThingsJson.Number(w, "for", f.For);
                ThingsJson.Number(w, "open", f.Open);
                ThingsJson.Number(w, "homeX", f.HomeX);
                ThingsJson.Number(w, "homeY", f.HomeY);
                w.WriteNumber("count", f.Count);
                w.WriteNumber("song", f.Song);
                w.WriteNumber("heard", f.Heard);
                w.WriteNumber("way", f.Way);
                ThingsJson.Number(w, "fast", f.Fast);
                w.WriteNumber("last", f.Last);
                ThingsJson.Number(w, "since", f.Since);
            }
            w.WriteEndObject();
        }
        w.WriteEndArray();
    }

    public static IReadOnlyList<FlowerState> Read(JsonFields f)
    {
        var read = new List<FlowerState>();
        foreach (JsonFields g in f.List("flowers"))
        {
            g.OnlyKnown("flower", "stands", "x", "y", "act", "for", "open", "homeX", "homeY", "count", "song", "heard", "way", "fast", "last", "since");
            string name = g.Text("flower", "");
            if (Flowers.Named(name) is not { } kind || read.Exists(q => q.Kind == kind))
            {
                g.Notes.Lost($"{g.Where} was of a flower called '{name}', which there is not, and was left out");
                continue;
            }
            if (!g.Has("stands") || !g.Flag("stands", false) || !g.Has("x") || !g.Has("y"))
            {
                read.Add(new FlowerState { Kind = kind });
                continue;
            }
            double x = g.Number("x", 0), y = g.Number("y", 0);
            read.Add(new FlowerState
            {
                Kind = kind, Stands = true, X = x, Y = y, Act = WakingJson.Named(g, "act", FlowerAct.Rests), For = Math.Max(0, g.Number("for", 0)), Open = Math.Clamp(g.Number("open", 0), 0, 1), HomeX = g.Number("homeX", x), HomeY = g.Number("homeY", y),
                Count = Math.Clamp(g.Whole("count", 0), 0, 99), Song = g.Whole("song", 0) & 0xFFFFFF, Heard = Math.Clamp(g.Whole("heard", 0), 0, 12), Way = g.Whole("way", 1) < 0 ? -1 : 1, Fast = Math.Clamp(g.Number("fast", 0), 0, 400),
                Last = Math.Clamp(g.Whole("last", -1), -1, Herbal.Lilies - 1), Since = Math.Clamp(g.Number("since", 9), 0, 9),
            });
        }
        return read;
    }
}
