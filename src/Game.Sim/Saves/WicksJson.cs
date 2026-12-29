// The light thieves in a save (Sim/Wicks, decision 0217): `wicks` in world.json, from when somebody has come near a den of theirs.

using System.Text.Json;
using Engine.Platform;
using Game.Content;
using Game.Sim;

namespace Game.Saves;

static class WicksJson
{
    public static void Write(Utf8JsonWriter w, Wicks wicks)
    {
        WicksKept kept = wicks.Keep();
        if (kept.Dens.Length == 0 && kept.Friend == null) return;
        w.WriteStartObject("wicks");
        w.WriteStartArray("dens");
        foreach (WickDen d in kept.Dens)
        {
            w.WriteStartObject();
            w.WriteNumber("x", d.X);
            w.WriteNumber("y", d.Y);
            if (d.Here) w.WriteBoolean("here", true);
            if (d.Taken > 0) w.WriteNumber("taken", d.Taken);
            if (d.Gifts > 0) w.WriteNumber("gifts", d.Gifts);
            if (d.Gave > 0) w.WriteNumber("gave", d.Gave);
            if (d.Owes) w.WriteBoolean("owes", true);
            if (d.Cheer > 0) ThingsJson.Number(w, "cheer", d.Cheer);
            ThingsJson.Number(w, "next", d.Next);
            if (d.Quiet > 0) ThingsJson.Number(w, "quiet", d.Quiet);
            w.WriteStartArray("folk");
            foreach (Wick k in d.Folk)
            {
                w.WriteStartObject();
                WalkerJson.Write(w, "self", k.Self);
                w.WriteString("act", k.Act.ToString());
                ThingsJson.Number(w, "for", k.For);
                ThingsJson.Number(w, "stays", k.Stays);
                w.WriteNumber("spot", k.Spot);
                if (k.Torch) w.WriteBoolean("torch", true);
                if (k.AtX != 0 || k.AtY != 0)
                {
                    w.WriteNumber("atX", k.AtX);
                    w.WriteNumber("atY", k.AtY);
                }
                if (k.Thing >= 0) w.WriteNumber("thing", k.Thing);
                w.WriteEndObject();
            }
            w.WriteEndArray();
            w.WriteEndObject();
        }
        w.WriteEndArray();
        if (kept.Friend is { } f)
        {
            w.WriteStartObject("friend");
            WalkerJson.Write(w, "self", f.Self);
            ThingsJson.Number(w, "until", f.Until);
            if (f.Leaves > 0) ThingsJson.Number(w, "leaves", f.Leaves);
            w.WriteEndObject();
        }
        w.WriteEndObject();
    }

    public static WicksKept Read(JsonFields f)
    {
        f.OnlyKnown("dens", "friend");
        var dens = new List<WickDen>();
        foreach (JsonFields g in f.List("dens"))
        {
            g.OnlyKnown("x", "y", "here", "taken", "gifts", "gave", "owes", "cheer", "next", "quiet", "folk");
            var d = new WickDen
            {
                X = g.Whole("x", 0), Y = g.Whole("y", 0), Here = g.Flag("here", false), Taken = Math.Max(0, g.Whole("taken", 0)), Gifts = Math.Max(0, g.Whole("gifts", 0)), Gave = Math.Clamp(g.Whole("gave", 0), 0, 3), Owes = g.Flag("owes", false),
                Cheer = Math.Max(0, g.Number("cheer", 0)), Next = g.Number("next", 0), Quiet = g.Number("quiet", 0),
            };
            foreach (JsonFields k in g.List("folk"))
            {
                k.OnlyKnown("self", "act", "for", "stays", "spot", "torch", "atX", "atY", "thing");
                d.Folk.Add(new Wick
                {
                    Self = WalkerJson.Read(k.Object("self")), Act = Enum.TryParse(k.Text("act", ""), out WickAct act) ? act : WickAct.Rests, For = k.Number("for", 0), Stays = k.Number("stays", 0), Spot = Math.Clamp(k.Whole("spot", 0), 0, WickPlan.Spots.Length - 1),
                    Torch = k.Flag("torch", false), AtX = k.Whole("atX", 0), AtY = k.Whole("atY", 0), Thing = Math.Clamp(k.Whole("thing", -1), -1, 2),
                });
            }
            dens.Add(d);
        }
        WickFriend? friend = null;
        if (f.Has("friend"))
        {
            JsonFields g = f.Object("friend");
            g.OnlyKnown("self", "until", "leaves");
            friend = new WickFriend { Self = WalkerJson.Read(g.Object("self")), Until = g.Number("until", 0), Leaves = Math.Max(0, g.Number("leaves", 0)) };
        }
        return new WicksKept([.. dens], friend);
    }
}
