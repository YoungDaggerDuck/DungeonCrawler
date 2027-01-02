// The player's own beds, and what they left where they fell, in a save (decisions 0209 and 0210): `rest` in world.json, left out by whoever never slept in one, and `packs`, left out where there are none: each by its place, with its slots as a chest's are written. A stack of an item that is not known any more is let go, and noted.

using System.Text.Json;
using Engine.Platform;
using Game.Content;
using Game.Sim;

namespace Game.Saves;

static class RestJson
{
    public static void Write(Utf8JsonWriter w, Rest rest, Packs packs)
    {
        RestKept kept = rest.Keep();
        if (kept != RestKept.None)
        {
            w.WriteStartObject("rest");
            if (kept.Slept > 0) ThingsJson.Number(w, "slept", kept.Slept);
            if (kept.SleepsFor >= 0)
            {
                ThingsJson.Number(w, "sleepsFor", kept.SleepsFor);
                w.WriteNumber("bedX", kept.Bed.X);
                w.WriteNumber("bedY", kept.Bed.Y);
            }
            if (kept.Wakes is { } wakes)
            {
                w.WriteStartObject("wakes");
                w.WriteNumber("x", wakes.X);
                w.WriteNumber("y", wakes.Y);
                ThingsJson.Number(w, "standX", wakes.StandX);
                ThingsJson.Number(w, "standY", wakes.StandY);
                w.WriteEndObject();
            }
            w.WriteEndObject();
        }
        if (packs.All.Count == 0) return;
        w.WriteStartArray("packs");
        foreach (Pack pack in packs.All)
        {
            w.WriteStartObject();
            w.WriteNumber("id", pack.Id);
            ThingsJson.Number(w, "x", pack.X);
            ThingsJson.Number(w, "y", pack.Y);
            ChestsJson.WriteSlots(w, pack.Slots);
            w.WriteEndObject();
        }
        w.WriteEndArray();
    }

    public static RestKept Read(JsonFields f)
    {
        f.OnlyKnown("slept", "sleepsFor", "bedX", "bedY", "wakes");
        (int, int, double, double)? wakes = null;
        if (f.Has("wakes"))
        {
            JsonFields g = f.Object("wakes");
            g.OnlyKnown("x", "y", "standX", "standY");
            wakes = (g.Whole("x", 0), g.Whole("y", 0), g.Number("standX", 0), g.Number("standY", 0));
        }
        // (Up again, there is no bed one lies in.)
        double sleepsFor = f.Number("sleepsFor", -1);
        return new RestKept(sleepsFor < 0 ? (0, 0) : (f.Whole("bedX", 0), f.Whole("bedY", 0)), sleepsFor < 0 ? -1 : sleepsFor, Math.Max(0, f.Number("slept", 0)), wakes);
    }

    public static IReadOnlyList<Pack> ReadPacks(JsonFields f)
    {
        var all = new List<Pack>();
        foreach (JsonFields g in f.List("packs"))
        {
            g.OnlyKnown("id", "x", "y", "slots");
            var pack = new Pack { Id = g.Whole("id", all.Count + 1), X = g.Number("x", 0), Y = g.Number("y", 0) };
            ChestsJson.ReadSlots(g, pack.Slots, "what was left where the player fell");
            if (!pack.IsEmpty) all.Add(pack);
        }
        return all;
    }
}
