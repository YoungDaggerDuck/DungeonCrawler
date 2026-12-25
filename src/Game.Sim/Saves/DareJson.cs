// The fight with the Stranger in a save (decision 0149): world.json's `dare`, there only while there is one, one field to a number as everything else is. WorldJson.cs puts it into the file; Dare.Resume puts it back.
//
// Read, every number is held to what it may be, so that a file changed by hand gives a fight that can go on.

using System.Text.Json;
using Engine.Platform;
using Game.Sim;

namespace Game.Saves;

static class DareJson
{
    static readonly string[] numbers = ["for", "since", "rest", "near", "side", "wayX", "wayY", "fromX", "fromY", "toX", "toY", "dives", "away", "x", "y", "vx", "vy", "health", "line", "safeFor", "flashFor"];

    public static void Write(Utf8JsonWriter w, DareState st)
    {
        w.WriteStartObject("dare");
        w.WriteString("act", st.Act.ToString().ToLowerInvariant());
        w.WriteString("heading", st.Him.Heading.ToString().ToLowerInvariant());
        w.WriteNumber("times", st.Times);
        w.WriteNumber("part", st.Part);
        w.WriteNumber("turn", st.Turn);
        w.WriteNumber("again", st.Again);
        w.WriteNumber("mugs", st.Mugs);
        if (st.Landed) w.WriteBoolean("landed", true);
        double[] all = [st.For, st.Since, st.Rest, st.Near, st.Side, st.WayX, st.WayY, st.FromX, st.FromY, st.ToX, st.ToY, st.Dives, st.Away, st.Him.Body.X, st.Him.Body.Y, st.Him.Body.VX, st.Him.Body.VY, st.Him.Health, st.Him.Line, st.Him.SafeFor, st.Him.FlashFor];
        for (int k = 0; k < all.Length; k++) ThingsJson.Number(w, numbers[k], all[k]);
        w.WriteStartArray("ravens");
        foreach (Raven r in st.Ravens)
        {
            w.WriteStartObject();
            w.WriteNumber("number", r.Number);
            if (r.Eyes) w.WriteBoolean("eyes", true);
            w.WriteString("act", r.Act.ToString().ToLowerInvariant());
            ThingsJson.Number(w, "for", r.For);
            ThingsJson.Number(w, "x", r.Body.X);
            ThingsJson.Number(w, "y", r.Body.Y);
            ThingsJson.Number(w, "vx", r.Body.VX);
            ThingsJson.Number(w, "vy", r.Body.VY);
            ThingsJson.Number(w, "wayX", r.WayX);
            ThingsJson.Number(w, "wayY", r.WayY);
            ThingsJson.Number(w, "safeFor", r.SafeFor);
            if (r.Landed) w.WriteBoolean("landed", true);
            w.WriteEndObject();
        }
        w.WriteEndArray();
        w.WriteStartArray("quills");
        foreach (Quill q in st.Quills)
        {
            w.WriteStartObject();
            w.WriteString("act", q.Act.ToString().ToLowerInvariant());
            ThingsJson.Number(w, "for", q.For);
            ThingsJson.Number(w, "x", q.X);
            ThingsJson.Number(w, "y", q.Y);
            ThingsJson.Number(w, "wayX", q.WayX);
            ThingsJson.Number(w, "wayY", q.WayY);
            ThingsJson.Number(w, "left", q.Left);
            if (q.Landed) w.WriteBoolean("landed", true);
            if (q.Flung) w.WriteBoolean("flung", true);
            w.WriteEndObject();
        }
        w.WriteEndArray();
        if (st.Shower >= 0) w.WriteNumber("shower", st.Shower);
        if (st.ShowerFor > 0) ThingsJson.Number(w, "showerFor", st.ShowerFor);
        if (st.Storm) w.WriteBoolean("storm", true);
        w.WriteStartArray("strokes");
        foreach (Stroke k in st.Strokes)
        {
            w.WriteStartObject();
            ThingsJson.Number(w, "fromX", k.FromX);
            ThingsJson.Number(w, "fromY", k.FromY);
            ThingsJson.Number(w, "bendX", k.BendX);
            ThingsJson.Number(w, "bendY", k.BendY);
            ThingsJson.Number(w, "toX", k.ToX);
            ThingsJson.Number(w, "toY", k.ToY);
            ThingsJson.Number(w, "for", k.For);
            w.WriteEndObject();
        }
        w.WriteEndArray();
        w.WriteStartArray("shades");
        foreach (Shade e in st.Shades)
        {
            w.WriteStartObject();
            w.WriteNumber("number", e.Number);
            ThingsJson.Number(w, "x", e.X);
            ThingsJson.Number(w, "y", e.Y);
            ThingsJson.Number(w, "wayX", e.WayX);
            ThingsJson.Number(w, "wayY", e.WayY);
            ThingsJson.Number(w, "fromX", e.FromX);
            ThingsJson.Number(w, "fromY", e.FromY);
            ThingsJson.Number(w, "toX", e.ToX);
            ThingsJson.Number(w, "toY", e.ToY);
            if (e.Gone) w.WriteBoolean("gone", true);
            if (e.Landed) w.WriteBoolean("landed", true);
            w.WriteEndObject();
        }
        w.WriteEndArray();
        if (st.Mug is { } mug)
        {
            w.WriteStartObject("mug");
            ThingsJson.Number(w, "fromX", mug.FromX);
            ThingsJson.Number(w, "fromY", mug.FromY);
            ThingsJson.Number(w, "x", mug.X);
            ThingsJson.Number(w, "y", mug.Y);
            ThingsJson.Number(w, "for", mug.For);
            w.WriteEndObject();
        }
        w.WriteEndObject();
    }

    public static DareState? Read(JsonFields f)
    {
        f.OnlyKnown(["act", "heading", "times", "part", "turn", "again", "mugs", "landed", "ravens", "quills", "strokes", "shades", "shower", "showerFor", "storm", "mug", .. numbers]);
        if (!f.Has("x") || !f.Has("y"))
        {
            f.Notes.Lost($"{f.Where} did not say where he was, and he sits at his table");
            return null;
        }
        double most = Dare.HoldsAll;
        double x = f.Number("x", 0), y = f.Number("y", 0);
        var him = new Stranger { Id = -2, Side = Side.Wild, MaxHealth = most, Health = Math.Clamp(f.Number("health", most), 1, most), HurtRadius = Dare.HurtRadius, Line = Math.Clamp(f.Number("line", 0), 0, most) };
        him.StandAt(x, y);
        (him.Body.VX, him.Body.VY) = (f.Number("vx", 0), f.Number("vy", 0));
        him.Resume(WakingJson.Named(f, "heading", Heading.South), Math.Max(0, f.Number("safeFor", 0)), Math.Max(0, f.Number("flashFor", 0)));
        var st = new DareState
        {
            Act = WakingJson.Named(f, "act", DareAct.Hovers), Him = him, Times = Math.Clamp(f.Whole("times", 0), 0, 999), Part = Math.Clamp(f.Whole("part", 0), 0, Dare.Parts - 1), Turn = Math.Clamp(f.Whole("turn", 0), 0, 9999), Again = Math.Clamp(f.Whole("again", 0), -1, 12),
            Mugs = Math.Clamp(f.Whole("mugs", 0), 0, Dare.Parts), Landed = f.Has("landed") && f.Flag("landed", false),
            For = Math.Max(0, f.Number("for", 0)), Since = Math.Max(0, f.Number("since", 0)), Rest = Math.Max(0, f.Number("rest", 0)), Near = Math.Max(0, f.Number("near", 0)), Side = f.Number("side", 1) < 0 ? -1 : 1, WayX = f.Number("wayX", 0), WayY = f.Number("wayY", 1),
            FromX = f.Number("fromX", x), FromY = f.Number("fromY", y), ToX = f.Number("toX", x), ToY = f.Number("toY", y), Dives = Math.Max(0, f.Number("dives", 0)), Away = Math.Max(0, f.Number("away", 0)),
        };
        foreach (JsonFields g in f.List("ravens"))
        {
            g.OnlyKnown("number", "eyes", "act", "for", "x", "y", "vx", "vy", "wayX", "wayY", "safeFor", "landed");
            bool eyes = g.Has("eyes") && g.Flag("eyes", false);
            int number = Math.Clamp(g.Whole("number", 0), 0, 63);
            var raven = new Raven
            {
                Id = -10 - number, Number = number, Eyes = eyes, Side = Side.Wild, Health = 1, MaxHealth = 1, HurtRadius = eyes ? Dare.EyesHurt : Dare.RavenHurt, SafeFor = Math.Max(0, g.Number("safeFor", 0)),
                Act = WakingJson.Named(g, "act", RavenAct.Rounds), For = Math.Max(0, g.Number("for", 0)), WayX = g.Number("wayX", 0), WayY = g.Number("wayY", 0), Landed = g.Has("landed") && g.Flag("landed", false), Body = new Body { HalfW = 3, HalfH = 3 },
            };
            raven.StandAt(g.Number("x", x), g.Number("y", y));
            (raven.Body.VX, raven.Body.VY) = (g.Number("vx", 0), g.Number("vy", 0));
            st.Ravens.Add(raven);
        }
        foreach (JsonFields g in f.List("quills"))
        {
            g.OnlyKnown("act", "for", "x", "y", "wayX", "wayY", "left", "landed", "flung");
            double qx = g.Number("x", x), qy = g.Number("y", y);
            st.Quills.Add(new Quill { Act = WakingJson.Named(g, "act", QuillAct.Stands), For = Math.Max(0, g.Number("for", 0)), X = qx, Y = qy, PreviousX = qx, PreviousY = qy, WayX = g.Number("wayX", 0), WayY = g.Number("wayY", 1), Left = Math.Clamp(g.Number("left", 0), 0, 400), Landed = g.Has("landed") && g.Flag("landed", false), Flung = g.Has("flung") && g.Flag("flung", false) });
        }
        (st.Shower, st.ShowerFor, st.Storm) = (Math.Clamp(f.Whole("shower", -1), -1, 20), Math.Max(0, f.Number("showerFor", 0)), f.Has("storm") && f.Flag("storm", false));
        foreach (JsonFields g in f.List("strokes"))
        {
            g.OnlyKnown("fromX", "fromY", "bendX", "bendY", "toX", "toY", "for");
            st.Strokes.Add(new Stroke { FromX = g.Number("fromX", x), FromY = g.Number("fromY", y), BendX = g.Number("bendX", x), BendY = g.Number("bendY", y), ToX = g.Number("toX", x), ToY = g.Number("toY", y), For = Math.Max(0, g.Number("for", 0)) });
        }
        foreach (JsonFields g in f.List("shades"))
        {
            g.OnlyKnown("number", "x", "y", "wayX", "wayY", "fromX", "fromY", "toX", "toY", "gone", "landed");
            double ex = g.Number("x", x), ey = g.Number("y", y);
            st.Shades.Add(new Shade
            {
                Number = Math.Clamp(g.Whole("number", 0), 0, 2), X = ex, Y = ey, PreviousX = ex, PreviousY = ey, WayX = g.Number("wayX", 0), WayY = g.Number("wayY", 1), FromX = g.Number("fromX", ex), FromY = g.Number("fromY", ey), ToX = g.Number("toX", ex), ToY = g.Number("toY", ey),
                Gone = g.Has("gone") && g.Flag("gone", false), Landed = g.Has("landed") && g.Flag("landed", false),
            });
        }
        if (f.Has("mug"))
        {
            JsonFields g = f.Object("mug");
            g.OnlyKnown("fromX", "fromY", "x", "y", "for");
            st.Mug = new ThrownMug { FromX = g.Number("fromX", x), FromY = g.Number("fromY", y), X = g.Number("x", x), Y = g.Number("y", y), For = Math.Max(0, g.Number("for", 0)) };
        }
        // A flock with nobody in it who is him would never come together again.
        if (st.Act is DareAct.Flocks or DareAct.Falls or DareAct.Mends && !st.Ravens.Exists(static r => r.Eyes)) (st.Act, st.For) = (DareAct.Hovers, 0);
        // And what is under way needs what it is under way with.
        if (st.Act == DareAct.Splits && st.Shades.Count != 3 || st.Act == DareAct.Writes && st.Strokes.Count == 0)
        {
            st.Shades.Clear();
            (st.Act, st.For) = (DareAct.Hovers, 0);
        }
        return st;
    }
}
