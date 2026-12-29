// A cart that is moving, in a save (decision 0214): `ride` in world.json, left out while none is.

using System.Text.Json;
using Engine.Platform;
using Game.Sim;

namespace Game.Saves;

static class RidingJson
{
    public static void Write(Utf8JsonWriter w, Riding riding)
    {
        RidingKept kept = riding.Keep();
        if (kept.Ride is not { } r) return;
        w.WriteStartObject("ride");
        w.WriteNumber("x", r.X);
        w.WriteNumber("y", r.Y);
        w.WriteNumber("in", r.In);
        w.WriteNumber("out", r.Out);
        ThingsJson.Number(w, "along", r.Along);
        ThingsJson.Number(w, "speed", r.Speed);
        ThingsJson.Number(w, "for", r.For);
        if (r.Ridden) w.WriteBoolean("ridden", true);
        if (r.Stands) w.WriteBoolean("stands", true);
        if (kept.Over.Length > 0) w.WriteString("over", string.Join(',', kept.Over));
        w.WriteEndObject();
    }

    public static RidingKept Read(JsonFields f)
    {
        f.OnlyKnown("x", "y", "in", "out", "along", "speed", "for", "ridden", "stands", "over");
        var ride = new Ride
        {
            X = f.Whole("x", 0), Y = f.Whole("y", 0), In = f.Whole("in", 0) & 3, Out = f.Whole("out", 0) & 3, Along = Math.Max(0, f.Number("along", 8)), Speed = Math.Max(0, f.Number("speed", 0)), For = Math.Max(0, f.Number("for", 0)),
            Ridden = f.Flag("ridden", false), Stands = f.Flag("stands", false),
        };
        return new RidingKept(ride, [.. f.Text("over", "").Split(',', StringSplitOptions.RemoveEmptyEntries).Select(static id => int.TryParse(id, out int of) ? of : 0)]);
    }
}
