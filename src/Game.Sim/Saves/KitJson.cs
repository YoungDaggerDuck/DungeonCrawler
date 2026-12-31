// What has come of the useful things out of the lands' chests, in a save (decision 0236): `kit` in world.json, left out while it is nothing.

using System.Text.Json;
using Engine.Platform;
using Game.Sim;

namespace Game.Saves;

static class KitJson
{
    public static void Write(Utf8JsonWriter w, Kit kit)
    {
        KitKept kept = kit.Keep();
        if (kept.Straw.Count == 0 && kept.Wren == null && kept.Bridge == null && kept.Buried.Count == 0 && kept.Cranes.Count == 0) return;
        w.WriteStartObject("kit");
        if (kept.Straw.Count > 0)
        {
            w.WriteStartArray("straw");
            foreach ((double x, double y, double health, double left) in kept.Straw)
            {
                w.WriteStartObject();
                ThingsJson.Number(w, "x", x);
                ThingsJson.Number(w, "y", y);
                ThingsJson.Number(w, "health", health);
                ThingsJson.Number(w, "left", left);
                w.WriteEndObject();
            }
            w.WriteEndArray();
        }
        if (kept.Wren is { } wren)
        {
            w.WriteStartObject("wren");
            ThingsJson.Number(w, "x", wren.X);
            ThingsJson.Number(w, "y", wren.Y);
            ThingsJson.Number(w, "vx", wren.VX);
            ThingsJson.Number(w, "vy", wren.VY);
            ThingsJson.Number(w, "left", wren.Left);
            ThingsJson.Number(w, "up", wren.Up);
            ThingsJson.Number(w, "since", wren.Since);
            w.WriteNumber("after", wren.After);
            w.WriteEndObject();
        }
        if (kept.Bridge is { } b)
        {
            w.WriteStartObject("bridge");
            w.WriteNumber("x", b.X);
            w.WriteNumber("y", b.Y);
            w.WriteNumber("wayX", b.WayX);
            w.WriteNumber("wayY", b.WayY);
            w.WriteNumber("laid", b.Laid);
            w.WriteNumber("long", b.Long);
            ThingsJson.Number(w, "since", b.Since);
            w.WriteEndObject();
        }
        if (kept.Buried.Count > 0)
        {
            w.WriteStartArray("buried");
            foreach (BuriedAt at in kept.Buried)
            {
                w.WriteStartObject();
                w.WriteNumber("x", at.X);
                w.WriteNumber("y", at.Y);
                if (at.Marked) w.WriteBoolean("marked", true);
                w.WriteEndObject();
            }
            w.WriteEndArray();
        }
        if (kept.Cranes.Count > 0)
        {
            ThingsJson.Number(w, "cranesRest", kept.CranesRest);
            w.WriteStartArray("cranes");
            foreach (PaperCrane c in kept.Cranes)
            {
                w.WriteStartObject();
                w.WriteNumber("place", c.Place);
                ThingsJson.Number(w, "x", c.X);
                ThingsJson.Number(w, "y", c.Y);
                ThingsJson.Number(w, "h", c.H);
                ThingsJson.Number(w, "since", c.Since);
                // (Of one that dives: how far it has come, at whom, from where and to where.)
                if (c.Dives >= 0)
                {
                    ThingsJson.Number(w, "dives", c.Dives);
                    w.WriteNumber("after", c.After);
                    ThingsJson.Number(w, "fromX", c.FromX);
                    ThingsJson.Number(w, "fromY", c.FromY);
                    ThingsJson.Number(w, "fromH", c.FromH);
                    ThingsJson.Number(w, "toX", c.ToX);
                    ThingsJson.Number(w, "toY", c.ToY);
                }
                w.WriteEndObject();
            }
            w.WriteEndArray();
        }
        w.WriteEndObject();
    }

    public static KitKept Read(JsonFields f)
    {
        f.OnlyKnown("straw", "wren", "bridge", "buried", "cranes", "cranesRest");
        var straw = new List<(double, double, double, double)>();
        if (f.Has("straw"))
            foreach (JsonFields g in f.List("straw"))
            {
                g.OnlyKnown("x", "y", "health", "left");
                if (straw.Count < Kit.MostStraw) straw.Add((g.Number("x", 0), g.Number("y", 0), Math.Clamp(g.Number("health", StrawMan.Straw), 1, StrawMan.Straw), Math.Clamp(g.Number("left", 1), 0, StrawMan.StandsFor)));
            }
        Wren? wren = null;
        if (f.Has("wren"))
        {
            JsonFields g = f.Object("wren");
            g.OnlyKnown("x", "y", "vx", "vy", "left", "up", "since", "after");
            wren = new Wren
            {
                X = g.Number("x", 0), Y = g.Number("y", 0), PreviousX = g.Number("x", 0), PreviousY = g.Number("y", 0), VX = g.Number("vx", 0), VY = g.Number("vy", 0),
                Left = Math.Clamp(g.Number("left", 0), 0, Kit.WrenStays), Up = Math.Clamp(g.Number("up", 0), 0, Kit.WrenUp), Since = Math.Max(0, g.Number("since", 0)), After = Math.Max(0, g.Whole("after", 0)),
            };
        }
        RollingBridge? bridge = null;
        if (f.Has("bridge"))
        {
            JsonFields g = f.Object("bridge");
            g.OnlyKnown("x", "y", "wayX", "wayY", "laid", "long", "since");
            int wayX = Math.Clamp(g.Whole("wayX", 0), -1, 1);
            bridge = new RollingBridge(g.Whole("x", 0), g.Whole("y", 0), wayX, wayX != 0 ? 0 : g.Whole("wayY", 1) < 0 ? -1 : 1, Math.Clamp(g.Whole("laid", 0), 0, Kit.BridgeLong), Math.Clamp(g.Whole("long", 1), 1, Kit.BridgeLong), Math.Clamp(g.Number("since", 0), 0, Kit.EachRolls));
        }
        var buried = new List<BuriedAt>();
        if (f.Has("buried"))
            foreach (JsonFields g in f.List("buried"))
            {
                g.OnlyKnown("x", "y", "marked");
                buried.Add(new BuriedAt(g.Whole("x", 0), g.Whole("y", 0), g.Has("marked") && g.Flag("marked", false)));
            }
        var cranes = new List<PaperCrane>();
        if (f.Has("cranes"))
            foreach (JsonFields g in f.List("cranes"))
            {
                g.OnlyKnown("place", "x", "y", "h", "since", "dives", "after", "fromX", "fromY", "fromH", "toX", "toY");
                int place = g.Whole("place", 0);
                if (place is < 0 or >= Kit.MostCranes || cranes.Exists(c => c.Place == place)) continue;
                (double x, double y, double h) = (g.Number("x", 0), g.Number("y", 0), Math.Clamp(g.Number("h", Kit.RingHigh), 0, 200));
                bool dives = g.Has("dives");
                cranes.Add(new PaperCrane
                {
                    Place = place, X = x, Y = y, H = h, PreviousX = x, PreviousY = y, PreviousH = h, Since = Math.Clamp(g.Number("since", 0), 0, Kit.CranesStay),
                    Dives = dives ? Math.Clamp(g.Number("dives", 0), 0, Kit.DiveLasts) : -1, After = dives ? g.Whole("after", 0) : 0,
                    FromX = dives ? g.Number("fromX", x) : 0, FromY = dives ? g.Number("fromY", y) : 0, FromH = dives ? g.Number("fromH", h) : 0, ToX = dives ? g.Number("toX", x) : 0, ToY = dives ? g.Number("toY", y) : 0,
                });
            }
        return new KitKept(straw, wren, bridge, buried) { Cranes = cranes, CranesRest = f.Has("cranesRest") ? Math.Clamp(f.Number("cranesRest", 0), 0, Kit.DivesApart) : 0 };
    }
}
