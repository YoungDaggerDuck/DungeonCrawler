// What the player's trinkets have under way, in a save (decision 0211): `trinkets` in world.json, left out while it is nothing.

using System.Text.Json;
using Engine.Platform;
using Game.Sim;

namespace Game.Saves;

static class TrinketsJson
{
    public static void Write(Utf8JsonWriter w, Trinkets trinkets)
    {
        TrinketsKept kept = trinkets.Keep();
        if (kept == TrinketsKept.None) return;
        w.WriteStartObject("trinkets");
        if (kept.Counted != 0) w.WriteNumber("counted", kept.Counted);
        if (kept.HeldUpOn >= 0) w.WriteNumber("heldUpOn", kept.HeldUpOn);
        if (kept.RingsFor >= 0)
        {
            ThingsJson.Number(w, "ringsFor", kept.RingsFor);
            ThingsJson.Number(w, "rungX", kept.RungAt.X);
            ThingsJson.Number(w, "rungY", kept.RungAt.Y);
        }
        if (kept.Fly is { } fly)
        {
            w.WriteStartObject("fly");
            ThingsJson.Number(w, "x", fly.X);
            ThingsJson.Number(w, "y", fly.Y);
            ThingsJson.Number(w, "for", fly.For);
            if (fly.Leads)
            {
                w.WriteNumber("tileX", fly.TileX);
                w.WriteNumber("tileY", fly.TileY);
                if (fly.There) w.WriteBoolean("there", true);
            }
            w.WriteEndObject();
        }
        w.WriteEndObject();
    }

    public static TrinketsKept Read(JsonFields f)
    {
        f.OnlyKnown("counted", "heldUpOn", "ringsFor", "rungX", "rungY", "fly");
        Firefly? fly = null;
        if (f.Has("fly"))
        {
            JsonFields g = f.Object("fly");
            g.OnlyKnown("x", "y", "for", "tileX", "tileY", "there");
            bool leads = g.Has("tileX") && g.Has("tileY");
            fly = new Firefly(g.Number("x", 0), g.Number("y", 0), Math.Max(0, g.Number("for", 0)), leads, leads ? g.Whole("tileX", 0) : 0, leads ? g.Whole("tileY", 0) : 0, g.Has("there") && g.Flag("there", false));
        }
        double rings = f.Has("ringsFor") ? f.Number("ringsFor", -1) : -1;
        return new TrinketsKept(f.Has("counted") ? Math.Clamp(f.Whole("counted", 0), 0, Trinkets.EchoesEvery - 1) : 0, f.Has("heldUpOn") ? Math.Max(-1, f.Whole("heldUpOn", -1)) : -1, rings,
            rings >= 0 ? (f.Number("rungX", 0), f.Number("rungY", 0)) : (0, 0), fly);
    }
}
