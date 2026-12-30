// What the sites have under way, in a save (decision 0213): `sites` in world.json, left out while it is nothing.

using System.Text.Json;
using Engine.Platform;
using Game.Content;
using Game.Sim;

namespace Game.Saves;

static class SitesJson
{
    public static void Write(Utf8JsonWriter w, Sites sites)
    {
        SitesKept kept = sites.Keep();
        if (kept.IsNone) return;
        w.WriteStartObject("sites");
        if (kept.Stirred > 0) ThingsJson.Number(w, "stirred", kept.Stirred);
        if (kept.Bath is { } bath)
        {
            w.WriteStartObject("bath");
            double[] numbers = [bath.X, bath.Y, bath.FromX, bath.FromY, bath.For, bath.OutFor];
            for (int k = 0; k < numbers.Length; k++) ThingsJson.Number(w, bathNumbers[k], numbers[k]);
            w.WriteEndObject();
        }
        if (kept.Fuses.Count > 0)
        {
            w.WriteStartArray("fuses");
            foreach ((int x, int y, long at) in kept.Fuses)
            {
                w.WriteStartObject();
                w.WriteNumber("x", x);
                w.WriteNumber("y", y);
                w.WriteNumber("at", at);
                w.WriteEndObject();
            }
            w.WriteEndArray();
        }
        if (kept.Bounces > 0)
        {
            w.WriteNumber("bounces", kept.Bounces);
            ThingsJson.Number(w, "landedFor", kept.LandedFor);
        }
        if (kept.Stepped.Count > 0)
        {
            w.WriteStartArray("stepped");
            foreach (SiteStep step in kept.Stepped)
            {
                w.WriteStartObject();
                w.WriteNumber("x", step.X);
                w.WriteNumber("y", step.Y);
                ThingsJson.Number(w, "for", step.For);
                w.WriteEndObject();
            }
            w.WriteEndArray();
        }
        if (kept.Bells.Count > 0)
        {
            w.WriteStartArray("bells");
            foreach (SiteBell bell in kept.Bells)
            {
                w.WriteStartObject();
                w.WriteNumber("x", bell.X);
                w.WriteNumber("y", bell.Y);
                ThingsJson.Number(w, "for", bell.For);
                w.WriteEndObject();
            }
            w.WriteEndArray();
        }
        if (kept.Swarm is { } bees)
        {
            w.WriteStartObject("swarm");
            ThingsJson.Number(w, "x", bees.X);
            ThingsJson.Number(w, "y", bees.Y);
            ThingsJson.Number(w, "left", bees.Left);
            ThingsJson.Number(w, "next", bees.Next);
            w.WriteEndObject();
        }
        if (kept.Roofs.Count > 0)
        {
            w.WriteStartArray("roofs");
            foreach (SiteRoof roof in kept.Roofs)
            {
                w.WriteStartObject();
                w.WriteNumber("x", roof.X);
                w.WriteNumber("y", roof.Y);
                w.WriteNumber("taken", roof.Taken);
                ThingsJson.Number(w, "gives", roof.Gives);
                w.WriteEndObject();
            }
            w.WriteEndArray();
        }
        if (kept.Falling.Count > 0)
        {
            w.WriteStartArray("falling");
            foreach (SiteStone stone in kept.Falling)
            {
                w.WriteStartObject();
                ThingsJson.Number(w, "x", stone.X);
                ThingsJson.Number(w, "y", stone.Y);
                ThingsJson.Number(w, "for", stone.For);
                w.WriteEndObject();
            }
            w.WriteEndArray();
        }
        if (kept.Steeps.Count > 0)
        {
            w.WriteStartArray("steeps");
            foreach (SiteSteep steep in kept.Steeps)
            {
                w.WriteStartObject();
                w.WriteNumber("x", steep.X);
                w.WriteNumber("y", steep.Y);
                w.WriteString("what", steep.What.ToString());
                ThingsJson.Number(w, "left", steep.Left);
                w.WriteEndObject();
            }
            w.WriteEndArray();
        }
        w.WriteEndObject();
    }

    static readonly string[] bathNumbers = ["x", "y", "fromX", "fromY", "for", "outFor"];

    public static SitesKept Read(JsonFields f)
    {
        f.OnlyKnown("stirred", "bath", "fuses", "steeps", "bounces", "landedFor", "stepped", "roofs", "falling", "swarm", "bells");
        SiteBath? bath = null;
        if (f.Has("bath"))
        {
            JsonFields b = f.Object("bath");
            b.OnlyKnown(bathNumbers);
            double N(int k) => b.Number(bathNumbers[k], 0);
            bath = new SiteBath(N(0), N(1), N(2), N(3), Math.Max(0, N(4)), N(5));
        }
        var fuses = new List<(int, int, long)>();
        if (f.Has("fuses"))
            foreach (JsonFields g in f.List("fuses"))
            {
                g.OnlyKnown("x", "y", "at");
                fuses.Add((g.Whole("x", 0), g.Whole("y", 0), g.Long("at", 0)));
            }
        var steeps = new List<SiteSteep>();
        if (f.Has("steeps"))
            foreach (JsonFields g in f.List("steeps"))
            {
                g.OnlyKnown("x", "y", "what", "left");
                if (Enum.TryParse(g.Text("what", ""), out MealKind what) && what != MealKind.None) steeps.Add(new SiteSteep(g.Whole("x", 0), g.Whole("y", 0), what, Math.Max(0, g.Number("left", 0))));
            }
        var stepped = new List<SiteStep>();
        if (f.Has("stepped"))
            foreach (JsonFields g in f.List("stepped"))
            {
                g.OnlyKnown("x", "y", "for");
                stepped.Add(new SiteStep(g.Whole("x", 0), g.Whole("y", 0), Math.Max(0, g.Number("for", 0))));
            }
        var roofs = new List<SiteRoof>();
        if (f.Has("roofs"))
            foreach (JsonFields g in f.List("roofs"))
            {
                g.OnlyKnown("x", "y", "taken", "gives");
                roofs.Add(new SiteRoof(g.Whole("x", 0), g.Whole("y", 0), Math.Clamp(g.Whole("taken", 0), 0, 999), g.Number("gives", -1)));
            }
        var falling = new List<SiteStone>();
        if (f.Has("falling"))
            foreach (JsonFields g in f.List("falling"))
            {
                g.OnlyKnown("x", "y", "for");
                falling.Add(new SiteStone(g.Number("x", 0), g.Number("y", 0), g.Number("for", 0)));
            }
        return new SitesKept(bath, fuses, f.Has("stirred") ? Math.Max(0, f.Number("stirred", 0)) : 0) { Steeps = steeps, Bounces = Math.Max(0, f.Whole("bounces", 0)), LandedFor = Math.Clamp(f.Number("landedFor", 99), 0, 99), Stepped = stepped, Roofs = roofs, Falling = falling, Swarm = Swarmed(f), Bells = Rung(f) };
    }

    static SiteSwarm? Swarmed(JsonFields f)
    {
        if (!f.Has("swarm")) return null;
        JsonFields g = f.Object("swarm");
        g.OnlyKnown("x", "y", "left", "next");
        return new SiteSwarm(g.Number("x", 0), g.Number("y", 0), Math.Clamp(g.Number("left", 0), 0, Sites.SwarmFor), Math.Max(0, g.Number("next", 0)));
    }

    static List<SiteBell> Rung(JsonFields f)
    {
        var bells = new List<SiteBell>();
        if (f.Has("bells"))
            foreach (JsonFields g in f.List("bells"))
            {
                g.OnlyKnown("x", "y", "for");
                bells.Add(new SiteBell(g.Whole("x", 0), g.Whole("y", 0), Math.Max(0, g.Number("for", 0))));
            }
        return bells;
    }
}
