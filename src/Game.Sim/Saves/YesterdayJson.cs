// The houses of yesterday in a save (Sim/Yesterday, decision 0227): `yesterday` in world.json, for those where something has been done.

using System.Text.Json;
using Engine.Platform;
using Game.Sim;

namespace Game.Saves;

static class YesterdayJson
{
    public static void Write(Utf8JsonWriter w, IReadOnlyList<YesterHouse> all)
    {
        if (!all.Any(static h => h.Told)) return;
        w.WriteStartArray("yesterday");
        foreach (YesterHouse h in all)
        {
            if (!h.Told) continue;
            w.WriteStartObject();
            w.WriteNumber("x", h.X);
            w.WriteNumber("y", h.Y);
            if (h.Here) w.WriteBoolean("here", true);
            if (h.Carried) w.WriteBoolean("carried", true);
            if (h.Emptied) w.WriteBoolean("emptied", true);
            if (h.Ate) w.WriteBoolean("ate", true);
            if (h.Known) w.WriteBoolean("known", true);
            if (h.Open > 0) ThingsJson.Number(w, "open", h.Open);
            if (h.Waves >= 0) ThingsJson.Number(w, "waves", h.Waves);
            if (h.Dark > 0) ThingsJson.Number(w, "dark", h.Dark);
            w.WriteEndObject();
        }
        w.WriteEndArray();
    }

    public static YesterHouse[] Read(JsonFields world)
    {
        var all = new List<YesterHouse>();
        foreach (JsonFields f in world.List("yesterday"))
        {
            f.OnlyKnown("x", "y", "here", "carried", "emptied", "ate", "known", "open", "waves", "dark");
            all.Add(new YesterHouse
            {
                X = f.Whole("x", 0), Y = f.Whole("y", 0), Here = f.Flag("here", false), Carried = f.Flag("carried", false), Emptied = f.Flag("emptied", false), Ate = f.Flag("ate", false), Known = f.Flag("known", false),
                Open = Math.Clamp(f.Number("open", 0), 0, 1), Waves = f.Has("waves") ? Math.Max(0, f.Number("waves", 0)) : -1, Dark = Math.Max(0, f.Number("dark", 0)),
            });
        }
        return [.. all];
    }
}
