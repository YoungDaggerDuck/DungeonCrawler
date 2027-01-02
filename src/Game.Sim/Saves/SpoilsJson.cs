// How often each kind of creature has fallen in vain, in a save (Sim/Spoils.cs, decision 0254): `spoils` in world.json, and for the rare things of Rares.cs (decision 0284) `rares`, each left out while there is nothing to say.

using System.Text.Json;
using Engine.Platform;
using Game.Sim;

namespace Game.Saves;

static class SpoilsJson
{
    public static void Write(Utf8JsonWriter w, Spoils spoils)
    {
        Write(w, "spoils", spoils.InVain);
        Write(w, "rares", spoils.Seldomly);
    }

    static void Write(Utf8JsonWriter w, string name, IReadOnlyDictionary<string, int> all)
    {
        if (all.Count == 0) return;
        w.WriteStartArray(name);
        foreach ((string kind, int fell) in all)
        {
            w.WriteStartObject();
            w.WriteString("kind", kind);
            w.WriteNumber("fell", fell);
            w.WriteEndObject();
        }
        w.WriteEndArray();
    }

    public static (string Kind, int Fell)[] Read(JsonFields world, string name)
    {
        var all = new List<(string, int)>();
        foreach (JsonFields f in world.List(name))
        {
            f.OnlyKnown("kind", "fell");
            all.Add((f.Text("kind", ""), Math.Max(0, f.Whole("fell", 0))));
        }
        return [.. all];
    }
}
