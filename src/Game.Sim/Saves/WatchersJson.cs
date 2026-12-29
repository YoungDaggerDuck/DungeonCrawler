// The watchers in a save (Sim/Watchers, decision 0219): `watchers` in world.json, while somebody is near a hall of theirs. Where they stand and what each is about to do; which of their chests are open, the chests' own tiles say.

using System.Text.Json;
using Engine.Platform;
using Game.Content;
using Game.Sim;

namespace Game.Saves;

static class WatchersJson
{
    public static void Write(Utf8JsonWriter w, Watchers watchers)
    {
        (WatchHall[] halls, double gazeX, double gazeY) = watchers.Keep();
        if (!Array.Exists(halls, h => h.Here)) return;
        w.WriteStartObject("watchers");
        ThingsJson.Number(w, "gazeX", gazeX);
        ThingsJson.Number(w, "gazeY", gazeY);
        w.WriteStartArray("halls");
        foreach (WatchHall hall in halls)
        {
            if (!hall.Here) continue;
            w.WriteStartObject();
            w.WriteNumber("x", hall.X);
            w.WriteNumber("y", hall.Y);
            ThingsJson.Number(w, "empty", hall.Empty);
            w.WriteStartArray("folk");
            foreach (Watcher k in hall.Folk)
            {
                w.WriteStartObject();
                w.WriteNumber("x", k.X);
                w.WriteNumber("y", k.Y);
                w.WriteNumber("fromX", k.FromX);
                w.WriteNumber("fromY", k.FromY);
                ThingsJson.Number(w, "gone", k.Gone);
                w.WriteString("looks", k.Looks.ToString());
                if (k.Pose > 0) w.WriteNumber("pose", k.Pose);
                ThingsJson.Number(w, "rest", k.Rest);
                if (k.Near > 0) ThingsJson.Number(w, "near", k.Near);
                if (k.Seen) w.WriteBoolean("seen", true);
                w.WriteEndObject();
            }
            w.WriteEndArray();
            w.WriteEndObject();
        }
        w.WriteEndArray();
        w.WriteEndObject();
    }

    public static (WatchHall[] Halls, double GazeX, double GazeY) Read(JsonFields f)
    {
        f.OnlyKnown("gazeX", "gazeY", "halls");
        var halls = new List<WatchHall>();
        foreach (JsonFields g in f.List("halls"))
        {
            g.OnlyKnown("x", "y", "empty", "folk");
            var hall = new WatchHall { X = g.Whole("x", 0), Y = g.Whole("y", 0), Here = true, Empty = Math.Max(0, g.Number("empty", 0)) };
            foreach (JsonFields k in g.List("folk"))
            {
                k.OnlyKnown("x", "y", "fromX", "fromY", "gone", "looks", "pose", "rest", "near", "seen");
                hall.Folk.Add(new Watcher
                {
                    X = k.Whole("x", 0), Y = k.Whole("y", 0), FromX = k.Whole("fromX", 0), FromY = k.Whole("fromY", 0), Gone = Math.Clamp(k.Number("gone", 1), 0, 1),
                    Looks = Enum.TryParse(k.Text("looks", ""), out SpotWay looks) ? looks : SpotWay.South, Pose = Math.Clamp(k.Whole("pose", 0), 0, 2), Rest = k.Number("rest", 0), Near = Math.Max(0, k.Number("near", 0)), Seen = k.Flag("seen", false),
                });
            }
            // One that lost some of its own begins afresh.
            if (hall.Folk.Count == WatcherPlan.Posts.Length) halls.Add(hall);
        }
        return ([.. halls], f.Number("gazeX", 0), f.Number("gazeY", 1));
    }
}
