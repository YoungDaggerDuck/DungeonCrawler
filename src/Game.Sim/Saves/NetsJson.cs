// What has been caught with a net, in a save (decision 0270): world.json's `netted`, a list of one object to a page of Linnea's book, by the creature's name.

using System.Text.Json;
using Engine.Platform;
using Game.Content;
using Game.Sim;

namespace Game.Saves;

static class NetsJson
{
    public static void Write(Utf8JsonWriter w, Nets nets)
    {
        if (nets.Kinds == 0) return;
        w.WriteStartArray("netted");
        for (int k = 0; k < Netted.Count; k++)
        {
            if (nets.Caught(k) == 0 && !nets.Drawn(k)) continue;
            w.WriteStartObject();
            w.WriteString("creature", Netted.All[k].Creature);
            w.WriteNumber("count", nets.Caught(k));
            if (nets.Drawn(k)) w.WriteBoolean("drawn", true);
            w.WriteEndObject();
        }
        w.WriteEndArray();
    }

    public static IReadOnlyList<(int Page, int Count, bool Drawn)> Read(JsonFields f)
    {
        var netted = new List<(int, int, bool)>();
        foreach (JsonFields g in f.List("netted"))
        {
            g.OnlyKnown("creature", "count", "drawn");
            if (Netted.PageOf(g.Text("creature", "")) is >= 0 and var page) netted.Add((page, Math.Max(0, g.Whole("count", 0)), g.Has("drawn") && g.Flag("drawn", false)));
            else g.Notes.Lost($"{g.Where} was nothing a net holds, and was left out");
        }
        return netted;
    }
}
