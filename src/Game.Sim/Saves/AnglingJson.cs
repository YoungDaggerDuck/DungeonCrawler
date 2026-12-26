// The line in the water and what has been caught, in a save (decision 0157): world.json's `angling`. The line is there only while it is out, one field to a number as everything else is; the catch is a list, a kind of fish by its name with how many and the longest. A line that could not be is in again.

using System.Text.Json;
using Engine.Platform;
using Game.Content;
using Game.Sim;

namespace Game.Saves;

/// <summary>What a save holds of fishing.</summary>
public sealed record SavedAngling(AnglingState? Line, IReadOnlyList<(FishKind Kind, int Count, int Best)> Caught, Tackle Tackle)
{
    public static readonly SavedAngling None = new(null, [], Tackle.None);
}

static class AnglingJson
{
    public static void Write(Utf8JsonWriter w, Angling angling)
    {
        w.WriteStartObject("angling");
        w.WriteStartArray("caught");
        foreach (FishKind kind in (ReadOnlySpan<FishKind>)[.. Fishes.All, Fishes.Grandfather])
        {
            (int count, int best) = angling.Caught(kind);
            if (count == 0) continue;
            w.WriteStartObject();
            w.WriteString("fish", kind.Name);
            w.WriteNumber("count", count);
            w.WriteNumber("best", best);
            w.WriteEndObject();
        }
        w.WriteEndArray();
        if (angling.Tackle != Tackle.None)
        {
            // Each by the item that it was given as.
            w.WriteStartArray("tackle");
            foreach (ItemKind item in Items.All)
                if (item.Tackle != Tackle.None && angling.Has(item.Tackle)) w.WriteStringValue(item.Name);
            w.WriteEndArray();
        }
        if (angling.State is { } st)
        {
            w.WriteStartObject("line");
            w.WriteString("act", st.Act.ToString().ToLowerInvariant());
            w.WriteString("rod", Items.Of(st.Rod).Name);
            ThingsJson.Number(w, "for", st.For);
            ThingsJson.Number(w, "next", st.Next);
            ThingsJson.Number(w, "toX", st.ToX);
            ThingsJson.Number(w, "toY", st.ToY);
            ThingsJson.Number(w, "bankX", st.BankX);
            ThingsJson.Number(w, "bankY", st.BankY);
            ThingsJson.Number(w, "x", st.X);
            ThingsJson.Number(w, "y", st.Y);
            w.WriteString("water", st.Water.ToString().ToLowerInvariant());
            if (st.Fish is { } fish)
            {
                w.WriteString("fish", fish.Name);
                ThingsJson.Number(w, "long", st.Long);
            }
            if (st.Thing != Items.None)
            {
                w.WriteString("thing", Items.Of(st.Thing).Name);
                w.WriteNumber("count", st.Count);
            }
            w.WriteNumber("nibbles", st.Nibbles);
            ThingsJson.Number(w, "far", st.Far);
            ThingsJson.Number(w, "tight", st.Tight);
            if (st.Fighting) w.WriteBoolean("fighting", true);
            if (st.Leaping) w.WriteBoolean("leaping", true);
            w.WriteNumber("fought", st.Fought);
            w.WriteNumber("dived", st.Dived);
            w.WriteNumber("side", st.Side);
            ThingsJson.Number(w, "aside", st.Aside);
            if (st.Stood) w.WriteBoolean("stood", true);
            w.WriteEndObject();
        }
        w.WriteEndObject();
    }

    public static SavedAngling Read(JsonFields f)
    {
        f.OnlyKnown("caught", "tackle", "line");
        var caught = new List<(FishKind, int, int)>();
        foreach (JsonFields g in f.List("caught"))
        {
            g.OnlyKnown("fish", "count", "best");
            if (Fishes.Named(g.Text("fish", "")) is { } kind) caught.Add((kind, Math.Max(0, g.Whole("count", 0)), Math.Max(0, g.Whole("best", 0))));
            else g.Notes.Lost($"{g.Where} was no fish, and was left out");
        }
        var tackle = Tackle.None;
        if (f.Has("tackle"))
            foreach (string name in f.Texts("tackle"))
                if (Items.Named(name) is { Tackle: not Tackle.None } item) tackle |= item.Tackle;
                else f.Notes.Lost($"{f.Where}'s tackle '{name}' is none, and was left out");
        return new SavedAngling(f.Has("line") ? Line(f.Object("line")) : null, caught, tackle);
    }

    static AnglingState? Line(JsonFields g)
    {
        g.OnlyKnown("act", "rod", "for", "next", "toX", "toY", "bankX", "bankY", "x", "y", "water", "fish", "long", "thing", "count", "nibbles", "far", "tight", "fighting", "leaping", "fought", "dived", "side", "aside", "stood");
        if (Items.Named(g.Text("rod", "")) is not { Rod: > 0 } rod || !g.Has("toX") || !g.Has("toY")) return null;
        double toX = g.Number("toX", 0), toY = g.Number("toY", 0);
        FishKind? fish = g.Has("fish") ? Fishes.Named(g.Text("fish", "")) : null;
        ushort thing = g.Has("thing") ? Items.Named(g.Text("thing", ""))?.Id ?? Items.None : Items.None;
        var act = WakingJson.Named(g, "act", AngleAct.ComesIn);
        // With nothing on it, it comes in.
        if (act is AngleAct.Fights or AngleAct.Lands && fish == null && thing == Items.None) act = AngleAct.ComesIn;
        return new AnglingState
        {
            Act = act, Rod = rod.Id, For = Math.Max(0, g.Number("for", 0)), Next = g.Number("next", 0), ToX = toX, ToY = toY, BankX = g.Number("bankX", toX), BankY = g.Number("bankY", toY), X = g.Number("x", toX), Y = g.Number("y", toY),
            Water = WakingJson.Named(g, "water", FishWater.Pool), Fish = fish, Long = Math.Clamp(g.Has("long") ? g.Number("long", 0) : 0, 0, 400), Thing = thing, Count = Math.Clamp(g.Has("count") ? g.Whole("count", 1) : 0, 0, 99), Nibbles = Math.Clamp(g.Whole("nibbles", 0), 0, 9),
            Far = Math.Clamp(g.Number("far", 1), -1, 2), Tight = Math.Clamp(g.Number("tight", 0), 0, 1), Fighting = g.Has("fighting") && g.Flag("fighting", false), Leaping = g.Has("leaping") && g.Flag("leaping", false), Fought = Math.Max(0, g.Whole("fought", 0)), Dived = Math.Max(0, g.Whole("dived", 0)),
            Side = g.Whole("side", 1) < 0 ? -1 : 1, Aside = Math.Clamp(g.Number("aside", 0), -60, 60), Stood = g.Has("stood") && g.Flag("stood", false),
        };
    }
}
