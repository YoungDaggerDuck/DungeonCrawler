// How often each kind of creature has fallen in vain, in a save (Sim/Spoils.cs, decision 0254): `spoils` in world.json, left out while there is nothing to say.

using System.Text.Json;
using Engine.Platform;
using Game.Sim;

namespace Game.Saves;

static class SpoilsJson
{
    public static void Write(Utf8JsonWriter w, Spoils spoils)
    {
        if (spoils.InVain.Count == 0) return;
        w.WriteStartArray("spoils");
        foreach ((string kind, int fell) in spoils.InVain)
        {
            w.WriteStartObject();
            w.WriteString("kind", kind);
            w.WriteNumber("fell", fell);
            w.WriteEndObject();
        }
        w.WriteEndArray();
    }

    public static (string Kind, int Fell)[] Read(JsonFields world)
    {
        var all = new List<(string, int)>();
        foreach (JsonFields f in world.List("spoils"))
        {
            f.OnlyKnown("kind", "fell");
            all.Add((f.Text("kind", ""), Math.Max(0, f.Whole("fell", 0))));
        }
        return [.. all];
    }
}
