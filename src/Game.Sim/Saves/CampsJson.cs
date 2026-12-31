// The camps in a save (Sim/Camps, decisions 0216 and 0258): `camps` in world.json, from the first tick of a world that has clearings for them.

using System.Text.Json;
using Engine.Platform;
using Game.Content;
using Game.Sim;

namespace Game.Saves;

static class CampsJson
{
    public static void Write(Utf8JsonWriter w, Camps camps)
    {
        CampsKept kept = camps.Keep();
        if (!kept.Begun) return;
        w.WriteStartObject("camps");
        w.WriteStartArray("all");
        foreach (Camp c in kept.All)
        {
            w.WriteStartObject();
            w.WriteString("shape", c.Layout.Name);
            w.WriteNumber("x", c.X);
            w.WriteNumber("y", c.Y);
            if (c.NearHome) w.WriteBoolean("nearHome", true);
            if (c.Folk != CampFolk.Ravens) w.WriteString("folk", c.Folk.ToString());
            if (c.Land != CampLand.Moss) w.WriteString("land", c.Land.ToString());
            if (c.Since is { } since) ThingsJson.Number(w, "since", since);
            if (c.Beaten is { } beaten) ThingsJson.Number(w, "beaten", beaten);
            if (c.Left is { } left) ThingsJson.Number(w, "left", left);
            ThingsJson.Number(w, "seen", c.Seen);
            w.WriteNumber("stage", c.Stage);
            w.WriteNumber("alive", c.Alive);
            if (c.Here) w.WriteBoolean("here", true);
            if (c.Angry) w.WriteBoolean("angry", true);
            if (c.Captive > 0) w.WriteNumber("captive", c.Captive);
            if (c.Alarm > 0) ThingsJson.Number(w, "alarm", c.Alarm);
            if (c.Rings > 0) ThingsJson.Number(w, "rings", c.Rings);
            if (c.Lured > 0) ThingsJson.Number(w, "lured", c.Lured);
            if (c.Dims > 0) ThingsJson.Number(w, "dims", c.Dims);
            w.WriteEndObject();
        }
        w.WriteEndArray();
        if (kept.Settles.Count > 0) w.WriteString("settles", string.Join(' ', kept.Settles.Select(v => (v.Ashore ? "s" : v.Folk == CampFolk.Goblins ? "g" : "") + v.At.ToString("R", System.Globalization.CultureInfo.InvariantCulture))));
        if (kept.Seized > 0) w.WriteNumber("seized", kept.Seized);
        if (kept.Captains > 0) w.WriteNumber("captains", kept.Captains);
        if (kept.Freed is { } f)
        {
            w.WriteStartObject("freed");
            w.WriteNumber("camp", f.Camp);
            w.WriteNumber("what", f.What);
            WalkerJson.Write(w, "self", f.Self);
            ThingsJson.Number(w, "for", f.For);
            if (f.Leaves) w.WriteBoolean("leaves", true);
            ThingsJson.Number(w, "dx", f.DX);
            ThingsJson.Number(w, "dy", f.DY);
            w.WriteNumber("met", f.Met);
            w.WriteEndObject();
        }
        w.WriteEndObject();
    }

    public static CampsKept Read(JsonFields f)
    {
        f.OnlyKnown("all", "settles", "seized", "freed", "captains");
        var all = new List<Camp>();
        foreach (JsonFields g in f.List("all"))
        {
            g.OnlyKnown("shape", "x", "y", "nearHome", "folk", "land", "since", "beaten", "left", "seen", "stage", "alive", "here", "angry", "captive", "alarm", "rings", "lured", "dims");
            all.Add(new Camp
            {
                Number = all.Count + 1, X = g.Whole("x", 0), Y = g.Whole("y", 0), Shape = Math.Max(0, CampPlan.Of(g.Text("shape", ""))), NearHome = g.Flag("nearHome", false),
                Folk = g.Has("folk") && Enum.TryParse(g.Text("folk", ""), out CampFolk folk) ? folk : CampFolk.Ravens, Land = g.Has("land") && Enum.TryParse(g.Text("land", ""), out CampLand land) ? land : CampLand.Moss,
                Since = g.Has("since") ? g.Number("since", 0) : null, Beaten = g.Has("beaten") ? g.Number("beaten", 0) : null, Left = g.Has("left") ? g.Number("left", 0) : null, Seen = g.Number("seen", 0), Stage = Math.Clamp(g.Whole("stage", 0), 0, CampPlan.Stages),
                Alive = Math.Max(0, g.Whole("alive", 0)), Here = g.Flag("here", false), Angry = g.Flag("angry", false), Captive = g.Has("captive") ? Math.Clamp(g.Whole("captive", 0), 0, 2) : 0,
                Alarm = N(g, "alarm"), Rings = N(g, "rings"), Lured = N(g, "lured"), Dims = N(g, "dims"),
            });
        }
        var settles = new List<(double, CampFolk, bool)>();
        if (f.Has("settles"))
            foreach (string at in f.Text("settles", "").Split(' ', StringSplitOptions.RemoveEmptyEntries))
                if (double.TryParse(at.AsSpan(at[0] is 'g' or 's' ? 1 : 0), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double hour)) settles.Add((hour, at[0] is 'g' or 's' ? CampFolk.Goblins : CampFolk.Ravens, at[0] == 's'));
        Freed? freed = null;
        if (f.Has("freed"))
        {
            JsonFields g = f.Object("freed");
            g.OnlyKnown("camp", "what", "self", "for", "leaves", "dx", "dy", "met");
            freed = new Freed { Camp = g.Whole("camp", 0), What = Math.Clamp(g.Whole("what", 1), 1, 2), Self = WalkerJson.Read(g.Object("self")), For = Math.Max(0, g.Number("for", 0)), Leaves = g.Flag("leaves", false), DX = g.Number("dx", 0), DY = g.Number("dy", 0), Met = Math.Max(0, g.Whole("met", 0)) };
        }
        return new CampsKept(true, all, settles, freed, f.Has("seized") ? Math.Clamp(f.Whole("seized", 0), 0, 2) : 0) { Captains = f.Has("captains") ? Math.Max(0, f.Whole("captains", 0)) : 0 };
    }

    static double N(JsonFields g, string name) => g.Has(name) ? Math.Max(0, g.Number(name, 0)) : 0;
}
