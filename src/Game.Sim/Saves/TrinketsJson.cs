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
        if (kept.Waits != default)
        {
            TrinketWaits waits = kept.Waits;
            w.WriteStartObject("waits");
            if (waits.Vase > 0) ThingsJson.Number(w, "vase", waits.Vase);
            if (waits.Hop > 0) ThingsJson.Number(w, "hop", waits.Hop);
            if (waits.Rime > 0) ThingsJson.Number(w, "rime", waits.Rime);
            if (waits.Known > 0) ThingsJson.Number(w, "known", waits.Known);
            if (waits.Sack > 0) ThingsJson.Number(w, "sack", waits.Sack);
            if (waits.Strokes > 0) w.WriteNumber("strokes", waits.Strokes);
            if (waits.InJar) w.WriteBoolean("inJar", true);
            w.WriteEndObject();
        }
        if (kept.Aids != default)
        {
            TrinketAids aids = kept.Aids;
            w.WriteStartObject("aids");
            if (aids.Straight > 0) ThingsJson.Number(w, "straight", aids.Straight);
            if (aids.WayX != 0) ThingsJson.Number(w, "wayX", aids.WayX);
            if (aids.WayY != 0) ThingsJson.Number(w, "wayY", aids.WayY);
            if (aids.Blows > 0) w.WriteNumber("blows", aids.Blows);
            if (aids.Gulped > 0) w.WriteNumber("gulped", aids.Gulped);
            if (aids.Clean > 0) ThingsJson.Number(w, "clean", aids.Clean);
            w.WriteEndObject();
        }
        w.WriteEndObject();
    }

    public static TrinketsKept Read(JsonFields f)
    {
        f.OnlyKnown("counted", "heldUpOn", "ringsFor", "rungX", "rungY", "fly", "waits", "aids");
        Firefly? fly = null;
        if (f.Has("fly"))
        {
            JsonFields g = f.Object("fly");
            g.OnlyKnown("x", "y", "for", "tileX", "tileY", "there");
            bool leads = g.Has("tileX") && g.Has("tileY");
            fly = new Firefly(g.Number("x", 0), g.Number("y", 0), Math.Max(0, g.Number("for", 0)), leads, leads ? g.Whole("tileX", 0) : 0, leads ? g.Whole("tileY", 0) : 0, g.Has("there") && g.Flag("there", false));
        }
        TrinketWaits waits = default;
        if (f.Has("waits"))
        {
            JsonFields g = f.Object("waits");
            g.OnlyKnown("vase", "hop", "rime", "known", "sack", "strokes", "inJar");
            double Left(string name, double most) => g.Has(name) ? Math.Clamp(g.Number(name, 0), 0, most) : 0;
            waits = new TrinketWaits(Left("vase", Trinkets.VaseMends), Left("hop", Trinkets.HopsEvery), Left("rime", Trinkets.RimesEvery), Left("known", Trinkets.KnownFor), Left("sack", Trinkets.SackEvery), g.Has("strokes") ? Math.Clamp(g.Whole("strokes", 0), 0, 99) : 0,
                g.Has("inJar") && g.Flag("inJar", false));
        }
        TrinketAids aids = default;
        if (f.Has("aids"))
        {
            JsonFields g = f.Object("aids");
            g.OnlyKnown("straight", "wayX", "wayY", "blows", "gulped", "clean");
            double Of(string name, double least, double most) => g.Has(name) ? Math.Clamp(g.Number(name, 0), least, most) : 0;
            aids = new TrinketAids(Of("straight", 0, Trinkets.RaceMost / Trinkets.RaceGains), Of("wayX", -1, 1), Of("wayY", -1, 1), g.Has("blows") ? Math.Clamp(g.Whole("blows", 0), 0, Trinkets.BlocksEvery - 1) : 0, g.Has("gulped") ? Math.Clamp(g.Whole("gulped", 0), 0, 99) : 0, Of("clean", 0, 60));
        }
        double rings = f.Has("ringsFor") ? f.Number("ringsFor", -1) : -1;
        return new TrinketsKept(f.Has("counted") ? Math.Clamp(f.Whole("counted", 0), 0, Trinkets.EchoesEvery - 1) : 0, f.Has("heldUpOn") ? Math.Max(-1, f.Whole("heldUpOn", -1)) : -1, rings,
            rings >= 0 ? (f.Number("rungX", 0), f.Number("rungY", 0)) : (0, 0), fly, waits, aids);
    }
}
