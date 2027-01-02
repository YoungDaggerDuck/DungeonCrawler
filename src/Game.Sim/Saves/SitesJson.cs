// What the sites have under way, in a save (decision 0213): `sites` in world.json, left out while it is nothing.

using System.Text.Json;
using Engine.Platform;
using Game.Sim;

namespace Game.Saves;

static class SitesJson
{
    public static void Write(Utf8JsonWriter w, Sites sites)
    {
        SitesKept kept = sites.Keep();
        if (kept.IsNone) return;
        w.WriteStartObject("sites");
        if (kept.Stirred > 0) ThingsJson.Number(w, "stirred", kept.Stirred);
        if (kept.WadesFor > 0) ThingsJson.Number(w, "wadesFor", kept.WadesFor);
        if (kept.Fuses.Count > 0)
        {
            w.WriteStartArray("fuses");
            foreach ((int x, int y, long at) in kept.Fuses)
            {
                w.WriteStartObject();
                w.WriteNumber("x", x);
                w.WriteNumber("y", y);
                w.WriteNumber("at", at);
                w.WriteEndObject();
            }
            w.WriteEndArray();
        }
        w.WriteEndObject();
    }

    public static SitesKept Read(JsonFields f)
    {
        f.OnlyKnown("stirred", "wadesFor", "fuses");
        var fuses = new List<(int, int, long)>();
        if (f.Has("fuses"))
            foreach (JsonFields g in f.List("fuses"))
            {
                g.OnlyKnown("x", "y", "at");
                fuses.Add((g.Whole("x", 0), g.Whole("y", 0), g.Long("at", 0)));
            }
        return new SitesKept(fuses, f.Has("stirred") ? Math.Max(0, f.Number("stirred", 0)) : 0, f.Has("wadesFor") ? Math.Max(0, f.Number("wadesFor", 0)) : 0);
    }
}
