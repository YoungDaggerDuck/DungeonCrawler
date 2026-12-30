// The drowned rooms in a save (Sim/Drowned, decision 0228): `drowned` in world.json, for those where something has been done.

using System.Text.Json;
using Engine.Platform;
using Game.Content;
using Game.Sim;

namespace Game.Saves;

static class DrownedJson
{
    public static void Write(Utf8JsonWriter w, IReadOnlyList<DrownedRoom> all)
    {
        if (!all.Any(static r => r.Told)) return;
        w.WriteStartArray("drowned");
        foreach (DrownedRoom r in all)
        {
            if (!r.Told) continue;
            w.WriteStartObject();
            w.WriteNumber("x", r.X);
            w.WriteNumber("y", r.Y);
            if (r.Here) w.WriteBoolean("here", true);
            if (r.Phase != DrownedPhase.Full) w.WriteNumber("phase", (int)r.Phase);
            if (r.Since != 0) ThingsJson.Number(w, "since", r.Since);
            if (r.Level != 1) ThingsJson.Number(w, "level", r.Level);
            if (r.Broken != 0) w.WriteNumber("broken", r.Broken);
            if (r.Slimes != DrownedPlan.Slimes.Length) w.WriteNumber("slimes", r.Slimes);
            if (r.Turns != 0) w.WriteNumber("turns", r.Turns);
            if (r.Gives >= 0) ThingsJson.Number(w, "gives", r.Gives);
            if (r.Strewn) w.WriteBoolean("strewn", true);
            if (r.FishOn >= 0) w.WriteNumber("fishOn", r.FishOn);
            w.WriteEndObject();
        }
        w.WriteEndArray();
    }

    public static DrownedRoom[] Read(JsonFields world)
    {
        var all = new List<DrownedRoom>();
        foreach (JsonFields f in world.List("drowned"))
        {
            f.OnlyKnown("x", "y", "here", "phase", "since", "level", "broken", "slimes", "turns", "gives", "strewn", "fishOn");
            all.Add(new DrownedRoom
            {
                X = f.Whole("x", 0), Y = f.Whole("y", 0), Here = f.Flag("here", false), Phase = (DrownedPhase)Math.Clamp(f.Whole("phase", 0), 0, 4), Since = Math.Max(0, f.Number("since", 0)), Level = Math.Clamp(f.Number("level", 1), 0, 1),
                Broken = f.Whole("broken", 0), Slimes = Math.Clamp(f.Whole("slimes", DrownedPlan.Slimes.Length), 0, DrownedPlan.Slimes.Length), Turns = Math.Clamp(f.Whole("turns", 0), 0, Drowned.LidTurns), Gives = f.Has("gives") ? Math.Max(0, f.Number("gives", 0)) : -1,
                Strewn = f.Flag("strewn", false), FishOn = f.Whole("fishOn", -1),
            });
        }
        return [.. all];
    }
}
