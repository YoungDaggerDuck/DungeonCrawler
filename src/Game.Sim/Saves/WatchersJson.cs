// The watchers in a save (Sim/Watchers, decision 0239): `watchers` in world.json, for each of their halls somebody is near or has woken. What each of them is, where it stands, and which creature it is while it is up; which of their chests are open and which lamps burn, the tiles say.

using System.Text.Json;
using Engine.Platform;
using Game.Content;
using Game.Sim;

namespace Game.Saves;

static class WatchersJson
{
    public static void Write(Utf8JsonWriter w, Watchers watchers)
    {
        WatchHall[] halls = watchers.Keep();
        if (!Array.Exists(halls, h => h.Here || h.Pairs > 0)) return;
        w.WriteStartArray("watchers");
        foreach (WatchHall hall in halls)
        {
            if (!hall.Here && hall.Pairs == 0) continue;
            w.WriteStartObject();
            w.WriteNumber("x", hall.X);
            w.WriteNumber("y", hall.Y);
            w.WriteBoolean("here", hall.Here);
            ThingsJson.Number(w, "empty", hall.Empty);
            w.WriteNumber("pairs", hall.Pairs);
            ThingsJson.Number(w, "since", hall.Since);
            w.WriteStartArray("folk");
            foreach (Watcher k in hall.Folk)
            {
                w.WriteStartObject();
                ThingsJson.Number(w, "x", k.X);
                ThingsJson.Number(w, "y", k.Y);
                w.WriteString("looks", k.Looks.ToString());
                w.WriteString("is", k.Is.ToString());
                ThingsJson.Number(w, "for", k.For);
                if (k.Mob != 0) w.WriteNumber("mob", k.Mob);
                if (k.Health != 0) ThingsJson.Number(w, "health", k.Health);
                if (k.Down) w.WriteBoolean("down", true);
                if (k.Struck) w.WriteBoolean("struck", true);
                w.WriteEndObject();
            }
            w.WriteEndArray();
            w.WriteEndObject();
        }
        w.WriteEndArray();
    }

    public static WatchHall[] Read(IEnumerable<JsonFields> list)
    {
        var halls = new List<WatchHall>();
        foreach (JsonFields g in list)
        {
            g.OnlyKnown("x", "y", "here", "empty", "pairs", "since", "folk");
            var hall = new WatchHall { X = g.Whole("x", 0), Y = g.Whole("y", 0), Here = g.Flag("here", false), Empty = Math.Max(0, g.Number("empty", 0)), Pairs = Math.Clamp(g.Whole("pairs", 0), 0, WatcherPlan.Posts.Length / 2), Since = Math.Max(0, g.Number("since", 0)) };
            foreach (JsonFields k in g.List("folk"))
            {
                k.OnlyKnown("x", "y", "looks", "is", "for", "mob", "health", "down", "struck");
                hall.Folk.Add(new Watcher
                {
                    X = k.Number("x", 0), Y = k.Number("y", 0), Looks = Enum.TryParse(k.Text("looks", ""), out SpotWay looks) ? looks : SpotWay.South, Is = Enum.TryParse(k.Text("is", ""), out WatcherIs now) ? now : WatcherIs.Stone,
                    For = k.Number("for", 0), Mob = k.Has("mob") ? k.Whole("mob", 0) : 0, Health = k.Has("health") ? k.Number("health", 0) : 0, Down = k.Has("down") && k.Flag("down", false), Struck = k.Has("struck") && k.Flag("struck", false),
                });
            }
            // One that lost some of its own begins afresh.
            if (hall.Folk.Count == WatcherPlan.Posts.Length) halls.Add(hall);
        }
        return [.. halls];
    }
}
