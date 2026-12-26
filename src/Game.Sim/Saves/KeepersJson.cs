// The keepers' house in a save, while somebody is at it (decision 0126): world.json's `keepers`. What has been done there for good is in the tiles. WorldJson.cs puts it into the file; Keepers.Resume puts it back.

using System.Text.Json;
using Engine.Platform;
using Game.Sim;

namespace Game.Saves;

static class KeepersJson
{
    public static void Write(Utf8JsonWriter w, HouseState st)
    {
        w.WriteStartObject("keepers");
        w.WriteNumber("homeX", st.HomeX);
        w.WriteNumber("homeY", st.HomeY);
        ThingsJson.Number(w, "runs", st.Runs);
        ThingsJson.Number(w, "sinks", st.Sinks);
        ThingsJson.Number(w, "awake", st.Awake);
        w.WriteEndObject();
    }

    public static HouseState? Read(JsonFields f)
    {
        f.OnlyKnown("homeX", "homeY", "runs", "sinks", "awake");
        if (f.Has("homeX") && f.Has("homeY"))
            return new HouseState { HomeX = f.Whole("homeX", 0), HomeY = f.Whole("homeY", 0), Runs = Math.Max(0, f.Number("runs", 0)), Sinks = Math.Max(0, f.Number("sinks", 0)), Awake = Math.Max(0, f.Number("awake", 0)) };
        f.Notes.Lost($"{f.Where} did not say where the house is, and was left out");
        return null;
    }
}
