// The place of five fires in a save (Sim/Vigils, decision 0226): `vigils` in world.json, for one where a fire burns. That a bowl is burnt out, and that the chest is open, are their tiles.

using System.Text.Json;
using Engine.Platform;
using Game.Content;
using Game.Sim;

namespace Game.Saves;

static class VigilsJson
{
    public static void Write(Utf8JsonWriter w, IReadOnlyList<Vigil> all)
    {
        if (!all.Any(static v => v.Busy)) return;
        w.WriteStartArray("vigils");
        foreach (Vigil v in all)
        {
            if (!v.Busy) continue;
            w.WriteStartObject();
            w.WriteNumber("x", v.X);
            w.WriteNumber("y", v.Y);
            for (int k = 0; k < v.Burns.Length; k++) if (v.Burns[k] >= 0) ThingsJson.Number(w, "burns" + k, v.Burns[k]);
            if (v.Opening >= 0) ThingsJson.Number(w, "opening", v.Opening);
            if (v.Away > 0) ThingsJson.Number(w, "away", v.Away);
            if (v.Coming.Count > 0)
            {
                w.WriteStartArray("coming");
                foreach ((ushort kind, double left, int fire) in v.Coming)
                {
                    w.WriteStartObject();
                    w.WriteString("kind", Creatures.Of(kind).Name);
                    ThingsJson.Number(w, "in", left);
                    w.WriteNumber("fire", fire);
                    w.WriteEndObject();
                }
                w.WriteEndArray();
            }
            w.WriteEndObject();
        }
        w.WriteEndArray();
    }

    public static Vigil[] Read(JsonFields world)
    {
        var all = new List<Vigil>();
        foreach (JsonFields f in world.List("vigils"))
        {
            f.OnlyKnown("x", "y", "burns0", "burns1", "burns2", "burns3", "burns4", "opening", "away", "coming");
            var v = new Vigil { X = f.Whole("x", 0), Y = f.Whole("y", 0), Here = true, Opening = f.Has("opening") ? Math.Max(0, f.Number("opening", 0)) : -1, Away = Math.Max(0, f.Number("away", 0)) };
            for (int k = 0; k < v.Burns.Length; k++) if (f.Has("burns" + k)) v.Burns[k] = Math.Max(0, f.Number("burns" + k, 0));
            if (f.Has("coming"))
                foreach (JsonFields c in f.List("coming"))
                {
                    c.OnlyKnown("kind", "in", "fire");
                    if (Creatures.Named(c.Text("kind", "")) is { } kind) v.Coming.Add((kind.Id, c.Number("in", 0), Math.Clamp(c.Whole("fire", 0), 0, VigilPlan.Fires.Length - 1)));
                }
            all.Add(v);
        }
        return [.. all];
    }
}
