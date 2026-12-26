// The fight with the waking stone in a save (decision 0122): world.json's `waking`, there only while the stone is awake or stirring, one field to a number as everything else is. What the fight has
// done to the world is in the tiles. WorldJson.cs puts it into the file; Waking.Resume puts it back.
//
// Read, every number is held to what it may be, so that a file changed by hand gives a fight that can go on.

using System.Text.Json;
using Engine.Platform;
using Game.Sim;
using Game.Worlds;

namespace Game.Saves;

static class WakingJson
{
    static readonly string[] Numbers = ["for", "x", "y", "lift", "fromX", "fromY", "toX", "toY", "mask", "lit", "dark", "rest"];
    static readonly string[] HandNumbers = ["for", "x", "y", "up", "fromX", "fromY", "fromUp", "cuff"];

    public static void Write(Utf8JsonWriter w, WakingState st)
    {
        w.WriteStartObject("waking");
        w.WriteNumber("homeX", st.HomeX);
        w.WriteNumber("homeY", st.HomeY);
        w.WriteNumber("times", st.Times);
        w.WriteString("act", st.Act.ToString().ToLowerInvariant());
        w.WriteString("after", st.After.ToString().ToLowerInvariant());
        w.WriteNumber("turn", st.Turn);
        w.WriteNumber("hand", st.Hand);
        double[] numbers = [st.For, st.X, st.Y, st.Lift, st.FromX, st.FromY, st.ToX, st.ToY, st.Mask, st.Lit, st.Dark, st.Rest];
        for (int i = 0; i < numbers.Length; i++) ThingsJson.Number(w, Numbers[i], numbers[i]);
        w.WriteStartArray("hands");
        foreach (StoneHand hand in st.Hands)
        {
            w.WriteStartObject();
            w.WriteString("act", hand.Act.ToString().ToLowerInvariant());
            w.WriteNumber("tileX", hand.TileX);
            w.WriteNumber("tileY", hand.TileY);
            w.WriteNumber("again", hand.Again);
            double[] own = [hand.For, hand.X, hand.Y, hand.Up, hand.FromX, hand.FromY, hand.FromUp, hand.Cuff];
            for (int i = 0; i < own.Length; i++) ThingsJson.Number(w, HandNumbers[i], own[i]);
            w.WriteEndObject();
        }
        w.WriteEndArray();
        w.WriteStartArray("swells");
        foreach (Swell swell in st.Swells)
        {
            w.WriteStartObject();
            ThingsJson.Number(w, "x", swell.X);
            ThingsJson.Number(w, "y", swell.Y);
            ThingsJson.Number(w, "radius", swell.Radius);
            ThingsJson.Number(w, "most", swell.Most);
            ThingsJson.Number(w, "grows", swell.Grows);
            w.WriteNumber("level", swell.Level);
            w.WriteEndObject();
        }
        w.WriteEndArray();
        w.WriteStartArray("waves");
        foreach (Wave wave in st.Waves)
        {
            w.WriteStartObject();
            w.WriteNumber("from", wave.From);
            w.WriteNumber("to", wave.To);
            ThingsJson.Number(w, "for", wave.For);
            w.WriteNumber("risen", wave.Risen);
            w.WriteNumber("up", wave.Up);
            w.WriteEndObject();
        }
        w.WriteEndArray();
        w.WriteEndObject();
    }

    public static WakingState? Read(JsonFields f)
    {
        f.OnlyKnown(["homeX", "homeY", "times", "act", "after", "turn", "hand", "hands", "swells", "waves", .. Numbers]);
        if (!f.Has("homeX") || !f.Has("homeY"))
        {
            f.Notes.Lost($"{f.Where} did not say where the stone sleeps, and was left out");
            return null;
        }
        double homeX = (f.Whole("homeX", 0) + 0.5) * World.TS, homeY = (f.Whole("homeY", 0) + 1.0) * World.TS;
        var st = new WakingState
        {
            HomeX = f.Whole("homeX", 0), HomeY = f.Whole("homeY", 0), Times = Math.Clamp(f.Whole("times", 0), 0, 255),
            Act = Named(f, "act", StoneAct.Fists), After = Named(f, "after", StoneAct.Fists), Turn = Math.Max(0, f.Whole("turn", 0)), Hand = Math.Clamp(f.Whole("hand", 0), 0, 1),
            For = Math.Max(0, f.Number("for", 0)), X = f.Number("x", homeX), Y = f.Number("y", homeY), Lift = Math.Max(0, f.Number("lift", 0)),
            FromX = f.Number("fromX", homeX), FromY = f.Number("fromY", homeY), ToX = f.Number("toX", homeX), ToY = f.Number("toY", homeY),
            Mask = Math.Clamp(f.Number("mask", Waking.Pieces * Waking.PieceHolds), 0, Waking.Pieces * Waking.PieceHolds),
            Lit = Math.Clamp(f.Number("lit", 0), 0, Waking.Ring.Length), Dark = Math.Clamp(f.Number("dark", 0), 0, 1), Rest = Math.Max(0, f.Number("rest", 0)),
        };
        (st.PreviousX, st.PreviousY, st.PreviousLift) = (st.X, st.Y, st.Lift);
        int k = 0;
        foreach (JsonFields h in f.List("hands"))
        {
            h.OnlyKnown(["act", "tileX", "tileY", "again", .. HandNumbers]);
            if (k == st.Hands.Length) break;
            StoneHand hand = st.Hands[k++];
            hand.Act = Named(h, "act", HandAct.Rests);
            (hand.TileX, hand.TileY, hand.Again) = (h.Whole("tileX", 0), h.Whole("tileY", 0), Math.Clamp(h.Whole("again", 0), 0, 3));
            (hand.For, hand.X, hand.Y, hand.Up) = (Math.Max(0, h.Number("for", 0)), h.Number("x", st.X), h.Number("y", st.Y), Math.Max(0, h.Number("up", 0)));
            (hand.FromX, hand.FromY, hand.FromUp, hand.Cuff) = (h.Number("fromX", st.X), h.Number("fromY", st.Y), h.Number("fromUp", 0), Math.Clamp(h.Number("cuff", Waking.CuffHolds), 0, Waking.CuffHolds));
            (hand.PreviousX, hand.PreviousY, hand.PreviousUp) = (hand.X, hand.Y, hand.Up);
        }
        foreach (JsonFields w in f.List("swells"))
        {
            w.OnlyKnown("x", "y", "radius", "most", "grows", "level");
            st.Swells.Add(new Swell(w.Number("x", 0), w.Number("y", 0), Math.Clamp(w.Number("radius", 0), 0, 24), Math.Clamp(w.Number("most", 0), 0, 24), Math.Max(0, w.Number("grows", 0)), Math.Clamp(w.Whole("level", 0), 0, Content.Moss.Most)));
        }
        foreach (JsonFields w in f.List("waves"))
        {
            w.OnlyKnown("from", "to", "for", "risen", "up");
            int from = Math.Clamp(w.Whole("from", 0), 0, Waking.Ring.Length - 1), to = Math.Clamp(w.Whole("to", 12), 0, 2 * Waking.Ring.Length - 1);
            st.Waves.Add(new Wave(from, to, Math.Max(0, w.Number("for", 0)), Math.Max(0, w.Whole("risen", 0)), Math.Max(0, w.Whole("up", 0))));
        }
        return st;
    }

    internal static T Named<T>(JsonFields f, string name, T fallback) where T : struct, Enum
    {
        string text = f.Text(name, fallback.ToString());
        if (Enum.TryParse(text, ignoreCase: true, out T value) && Enum.IsDefined(value)) return value;
        f.Notes.Lost($"{f.Where}.{name} was '{text}', which is not one");
        return fallback;
    }
}
