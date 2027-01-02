// The slime that ate a chest in a save (Sim/Gulps, decision 0218): `gulp` in world.json, while somebody is near one.

using System.Text.Json;
using Engine.Platform;
using Game.Sim;

namespace Game.Saves;

static class GulpJson
{
    public static void Write(Utf8JsonWriter w, GulpState? state)
    {
        if (state is not { } st) return;
        w.WriteStartObject("gulp");
        w.WriteNumber("x", st.X);
        w.WriteNumber("y", st.Y);
        ThingsJson.Number(w, "health", st.Self.Health);
        if (st.Self.SafeFor > 0) ThingsJson.Number(w, "safeFor", st.Self.SafeFor);
        if (st.Self.FlashFor > 0) ThingsJson.Number(w, "flashFor", st.Self.FlashFor);
        w.WriteString("act", st.Act.ToString());
        ThingsJson.Number(w, "for", st.For);
        ThingsJson.Number(w, "rest", st.Rest);
        ThingsJson.Number(w, "near", st.Near);
        ThingsJson.Number(w, "alone", st.Alone);
        w.WriteNumber("budded", st.Budded);
        w.WriteNumber("spits", st.Spits);
        if (st.Loose)
        {
            w.WriteNumber("gone", st.Gone);
            w.WriteNumber("hops", st.Hops);
            w.WriteNumber("tugs", st.Tugs);
            w.WriteNumber("shape", st.Shape);
            foreach ((string name, double value) in (ReadOnlySpan<(string, double)>)[("atX", st.AtX), ("atY", st.AtY), ("leapsFromX", st.FromX), ("leapsFromY", st.FromY), ("leapsToX", st.ToX), ("leapsToY", st.ToY), ("had", st.Had), ("tugged", st.Tugged)])
                ThingsJson.Number(w, name, value);
        }
        if (st.InAir.Count > 0)
        {
            w.WriteStartArray("inAir");
            foreach (Spat spat in st.InAir)
            {
                w.WriteStartObject();
                w.WriteNumber("what", spat.What);
                ThingsJson.Number(w, "fromX", spat.FromX);
                ThingsJson.Number(w, "fromY", spat.FromY);
                ThingsJson.Number(w, "toX", spat.ToX);
                ThingsJson.Number(w, "toY", spat.ToY);
                ThingsJson.Number(w, "for", spat.For);
                w.WriteEndObject();
            }
            w.WriteEndArray();
        }
        w.WriteEndObject();
    }

    public static GulpState Read(JsonFields f)
    {
        f.OnlyKnown("x", "y", "health", "safeFor", "flashFor", "act", "for", "rest", "near", "alone", "budded", "spits", "inAir", "gone", "hops", "tugs", "shape", "atX", "atY", "leapsFromX", "leapsFromY", "leapsToX", "leapsToY", "had", "tugged");
        GulpState st = Gulps.Again(f.Whole("x", 0), f.Whole("y", 0), f.Number("health", Gulps.Holds));
        (st.Self.SafeFor, st.Self.FlashFor) = (Math.Max(0, f.Number("safeFor", 0)), Math.Max(0, f.Number("flashFor", 0)));
        (st.Act, st.For, st.Rest, st.Near, st.Alone) = (Enum.TryParse(f.Text("act", ""), out GulpAct act) ? act : GulpAct.Sleeps, f.Number("for", 0), f.Number("rest", 0), f.Number("near", 0), f.Number("alone", 0));
        (st.Budded, st.Spits) = (Math.Max(0, f.Whole("budded", 0)), Math.Max(0, f.Whole("spits", 0)));
        if (f.Has("atX"))
        {
            (st.Loose, st.Gone, st.Hops, st.Tugs, st.Shape) = (true, Math.Max(0, f.Whole("gone", 0)), Math.Max(0, f.Whole("hops", 0)), Math.Max(0, f.Whole("tugs", 0)), f.Whole("shape", 0));
            (st.AtX, st.AtY, st.FromX, st.FromY) = (f.Number("atX", 0), f.Number("atY", 0), f.Number("leapsFromX", 0), f.Number("leapsFromY", 0));
            (st.ToX, st.ToY, st.Had, st.Tugged) = (f.Number("leapsToX", 0), f.Number("leapsToY", 0), f.Number("had", 0), f.Number("tugged", 0));
        }
        if (!f.Has("inAir")) return st;
        foreach (JsonFields g in f.List("inAir"))
        {
            g.OnlyKnown("what", "fromX", "fromY", "toX", "toY", "for");
            st.InAir.Add(new Spat { What = Math.Max(0, g.Whole("what", 0)), FromX = g.Number("fromX", 0), FromY = g.Number("fromY", 0), ToX = g.Number("toX", 0), ToY = g.Number("toY", 0), For = Math.Max(0, g.Number("for", 0)) });
        }
        return st;
    }
}
