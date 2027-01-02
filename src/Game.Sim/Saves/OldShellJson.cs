// The old shells in a save (Sim/OldShell, decision 0241): `oldShells` in world.json, for those that have been knocked on.

using System.Text.Json;
using Engine.Platform;
using Game.Sim;

namespace Game.Saves;

static class OldShellJson
{
    public static void Write(Utf8JsonWriter w, IReadOnlyList<OldShell> all)
    {
        if (!all.Any(static o => o.Told)) return;
        w.WriteStartArray("oldShells");
        foreach (OldShell o in all)
        {
            if (!o.Told) continue;
            w.WriteStartObject();
            w.WriteNumber("x", o.X);
            w.WriteNumber("y", o.Y);
            ThingsJson.Number(w, "atX", o.AtX);
            ThingsJson.Number(w, "atY", o.AtY);
            w.WriteNumber("way", (int)o.Way);
            w.WriteNumber("act", (int)o.Act);
            ThingsJson.Number(w, "since", o.Since);
            if (o.Knocked > 0) w.WriteNumber("knocked", o.Knocked);
            if (o.Leant > 0) ThingsJson.Number(w, "leant", o.Leant);
            if (o.Settled) w.WriteBoolean("settled", true);
            if (o.Full > 0) ThingsJson.Number(w, "full", o.Full);
            if (o.Trips > 0) w.WriteNumber("trips", o.Trips);
            if (o.Ridden) w.WriteBoolean("ridden", true);
            if (o.RiddenFor > 0) ThingsJson.Number(w, "riddenFor", o.RiddenFor);
            if (o.Here) w.WriteBoolean("here", true);
            if (o.Walked > 0) ThingsJson.Number(w, "walked", o.Walked);
            if (o.Goal is { } goal)
            {
                w.WriteNumber("goalX", goal.X);
                w.WriteNumber("goalY", goal.Y);
            }
            if (o.Route.Count > 0)
            {
                w.WriteNumber("along", o.Along);
                w.WriteString("route", string.Join(' ', o.Route.Select(static r => $"{r.X} {r.Y}")));
            }
            w.WriteEndObject();
        }
        w.WriteEndArray();
    }

    public static OldShell[] Read(JsonFields world)
    {
        var all = new List<OldShell>();
        foreach (JsonFields f in world.List("oldShells"))
        {
            f.OnlyKnown("x", "y", "atX", "atY", "way", "act", "since", "knocked", "leant", "settled", "full", "trips", "ridden", "riddenFor", "here", "walked", "goalX", "goalY", "along", "route");
            double ax = f.Number("atX", 0), ay = f.Number("atY", 0);
            var o = new OldShell
            {
                X = f.Whole("x", 0), Y = f.Whole("y", 0), AtX = ax, AtY = ay, PreviousX = ax, PreviousY = ay, Way = (Heading)Math.Clamp(f.Whole("way", 0), 0, 3), Act = (ShellAct)Math.Clamp(f.Whole("act", 0), 0, (int)ShellAct.Lies), Since = Math.Max(0, f.Number("since", 0)),
                Knocked = Math.Clamp(f.Whole("knocked", 0), 0, OldShells.Knocks), Leant = Math.Max(0, f.Number("leant", 0)), Settled = f.Flag("settled", false), Full = Math.Max(0, f.Number("full", 0)), Trips = Math.Max(0, f.Whole("trips", 0)), Ridden = f.Flag("ridden", false), RiddenFor = Math.Max(0, f.Number("riddenFor", 0)), Here = f.Flag("here", false), Walked = Math.Max(0, f.Number("walked", 0)),
                Goal = f.Has("goalX") ? (f.Whole("goalX", 0), f.Whole("goalY", 0)) : null, Along = Math.Max(0, f.Whole("along", 0)),
            };
            string[] route = f.Text("route", "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
            for (int k = 0; k + 1 < route.Length; k += 2)
                if (int.TryParse(route[k], System.Globalization.NumberStyles.AllowLeadingSign, System.Globalization.CultureInfo.InvariantCulture, out int x) && int.TryParse(route[k + 1], System.Globalization.NumberStyles.AllowLeadingSign, System.Globalization.CultureInfo.InvariantCulture, out int y)) o.Route.Add((x, y));
            o.Along = Math.Min(o.Along, o.Route.Count);
            all.Add(o);
        }
        return [.. all];
    }
}
