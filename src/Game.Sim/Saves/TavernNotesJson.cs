// The notes on the tavern's board in a save (decision 0147): `notes` in world.json's `tavern` (TavernJson.cs). A wish is named; one there is no longer is left out, with a word about it.

using System.Text.Json;
using Engine.Platform;
using Game.Content;
using Game.Sim;

namespace Game.Saves;

static class TavernNotesJson
{
    public static void Write(Utf8JsonWriter w, TavernState st)
    {
        w.WriteNumber("pinned", st.Pinned);
        w.WriteNumber("pinsIn", st.PinsIn);
        w.WriteStartArray("notes");
        foreach (TavernNote note in st.Notes)
        {
            w.WriteStartObject();
            w.WriteString("wish", note.Wish.Name);
            w.WriteNumber("place", note.Place);
            w.WriteNumber("count", note.Count);
            w.WriteNumber("coins", note.Coins);
            ThingsJson.Number(w, "until", note.Until);
            if (note.Wish.Kind == TavernWishKind.Visit)
            {
                w.WriteNumber("x", note.At.X);
                w.WriteNumber("y", note.At.Y);
                w.WriteNumber("wide", note.At.Wide);
                w.WriteNumber("high", note.At.High);
            }
            if (note.Taken) w.WriteBoolean("taken", true);
            w.WriteNumber("done", note.Done);
            w.WriteEndObject();
        }
        w.WriteEndArray();
    }

    public static void Read(JsonFields f, TavernState st)
    {
        st.Pinned = f.Whole("pinned", TavernState.Never);
        st.PinsIn = Math.Clamp(f.Whole("pinsIn", 0), 0, Tavern.PinsAfter);
        foreach (JsonFields g in f.List("notes"))
        {
            g.OnlyKnown("wish", "place", "count", "coins", "until", "x", "y", "wide", "high", "taken", "done");
            string name = g.Text("wish", "");
            int place = g.Whole("place", -1);
            if (TavernWishes.Named(name) is not { } wish || place < 0 || place >= Tavern.Places || st.Notes.Exists(n => n.Place == place))
            {
                g.Notes.Lost($"{g.Where} asked for '{name}' at {place}, which nobody does, and was left out");
                continue;
            }
            st.Notes.Add(new TavernNote
            {
                Wish = wish, Place = place, Count = Math.Max(1, g.Whole("count", wish.Least)), Coins = Math.Max(1, g.Whole("coins", wish.Pays)), Until = g.Number("until", 0),
                At = (g.Whole("x", 0), g.Whole("y", 0), Math.Max(0, g.Whole("wide", 0)), Math.Max(0, g.Whole("high", 0))), Taken = g.Has("taken") && g.Flag("taken", false), Done = Math.Max(0, g.Whole("done", 0)),
            });
        }
    }
}
