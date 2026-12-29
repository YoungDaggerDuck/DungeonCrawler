// What lies in the world's chests, in a save (decision 0169): `chests` in world.json, left out while there is nothing in any. Each that has something in it by its tile, with its slots as the player's are written, and whether what it was found with is still in it; the one that is open, since when, and whether for the first time; and those whose lids
// are going down, or that stand open by themselves from a tick until another (`fed`, decision 0208). A stack of an item that is not known any more is let go, and noted.

using System.Text.Json;
using Engine.Platform;
using Game.Content;
using Game.Sim;

namespace Game.Saves;

static class ChestsJson
{
    public static void Write(Utf8JsonWriter w, Chests chests)
    {
        ChestsKept kept = chests.Keep();
        if (kept.All.Count == 0 && kept.Open == null && kept.Shutting.Count == 0 && kept.Fed.Count == 0 && kept.Opened.Count == 0) return;
        w.WriteStartObject("chests");
        w.WriteStartArray("all");
        foreach (((int x, int y), Chest chest) in kept.All)
        {
            w.WriteStartObject();
            w.WriteNumber("x", x);
            w.WriteNumber("y", y);
            if (chest.Shines) w.WriteBoolean("shines", true);
            if (chest.Slots.Length != Bag.ChestSlots) w.WriteNumber("room", chest.Slots.Length);
            WriteSlots(w, chest.Slots);
            w.WriteEndObject();
        }
        w.WriteEndArray();
        if (kept.Open is { } open)
        {
            w.WriteStartObject("open");
            w.WriteNumber("x", open.X);
            w.WriteNumber("y", open.Y);
            w.WriteNumber("since", open.Since);
            if (open.First) w.WriteBoolean("first", true);
            w.WriteEndObject();
        }
        w.WriteStartArray("shutting");
        foreach ((int x, int y) in kept.Shutting)
        {
            w.WriteStartObject();
            w.WriteNumber("x", x);
            w.WriteNumber("y", y);
            w.WriteEndObject();
        }
        w.WriteEndArray();
        // Those of the lands and the shore that have been opened (decision 0212).
        if (kept.Opened.Count > 0)
        {
            w.WriteStartArray("opened");
            foreach ((int x, int y) in kept.Opened)
            {
                w.WriteStartObject();
                w.WriteNumber("x", x);
                w.WriteNumber("y", y);
                w.WriteEndObject();
            }
            w.WriteEndArray();
        }
        if (kept.Fed.Count > 0)
        {
            w.WriteStartArray("fed");
            foreach ((int x, int y, long from, long until) in kept.Fed)
            {
                w.WriteStartObject();
                w.WriteNumber("x", x);
                w.WriteNumber("y", y);
                w.WriteNumber("from", from);
                w.WriteNumber("until", until);
                w.WriteEndObject();
            }
            w.WriteEndArray();
        }
        w.WriteEndObject();
    }

    // What lies in slots, whosever they are (RestJson.cs has some too).
    internal static void WriteSlots(Utf8JsonWriter w, ItemStack[] slots)
    {
        w.WriteStartArray("slots");
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].IsEmpty) continue;
            w.WriteStartObject();
            w.WriteNumber("slot", i);
            w.WriteString("item", Items.Of(slots[i].Item).Name);
            w.WriteNumber("count", slots[i].Count);
            w.WriteEndObject();
        }
        w.WriteEndArray();
    }

    internal static void ReadSlots(JsonFields g, ItemStack[] slots, string of)
    {
        foreach (JsonFields s in g.List("slots"))
        {
            s.OnlyKnown("slot", "item", "count");
            int slot = s.Whole("slot", -1), count = s.Whole("count", 1);
            string name = s.Text("item", "");
            if (slot < 0 || slot >= slots.Length) s.Notes.Lost($"{s.Where} was for the slot {slot} of {of}, which there is not, and its {count} of '{name}' were let go");
            else if (Items.Named(name) is not { } item || item.Id == Items.None) s.Notes.Lost($"{s.Where} held '{name}', which is not known any more, and was let go");
            else if (count <= 0) s.Notes.Lost($"{s.Where} held {count} of '{name}', and was let go");
            else
            {
                if (count > item.Stack) s.Notes.Lost($"{s.Where} held {count} of '{name}', more than a stack of {item.Stack}: the rest were let go");
                slots[slot] = new ItemStack(item.Id, Math.Min(count, item.Stack));
            }
        }
    }

    public static ChestsKept Read(JsonFields f)
    {
        f.OnlyKnown("all", "open", "shutting", "fed", "opened");
        var all = new Dictionary<(int, int), Chest>();
        foreach (JsonFields g in f.List("all"))
        {
            g.OnlyKnown("x", "y", "shines", "room", "slots");
            var chest = new Chest(g.Has("room") ? g.Whole("room", Bag.ChestSlots) : Bag.ChestSlots) { Shines = g.Flag("shines", false) };
            ReadSlots(g, chest.Slots, "a chest");
            all[(g.Whole("x", 0), g.Whole("y", 0))] = chest;
        }
        (int, int, long, bool)? open = null;
        if (f.Has("open"))
        {
            JsonFields g = f.Object("open");
            g.OnlyKnown("x", "y", "since", "first");
            open = (g.Whole("x", 0), g.Whole("y", 0), Math.Max(0, g.Long("since", 0)), g.Flag("first", false));
        }
        var shutting = new List<(int, int)>();
        foreach (JsonFields g in f.List("shutting"))
        {
            g.OnlyKnown("x", "y");
            shutting.Add((g.Whole("x", 0), g.Whole("y", 0)));
        }
        var fed = new List<(int, int, long, long)>();
        if (f.Has("fed"))
            foreach (JsonFields g in f.List("fed"))
            {
                g.OnlyKnown("x", "y", "from", "until");
                fed.Add((g.Whole("x", 0), g.Whole("y", 0), g.Long("from", 0), g.Long("until", 0)));
            }
        var opened = new List<(int, int)>();
        if (f.Has("opened"))
            foreach (JsonFields g in f.List("opened"))
            {
                g.OnlyKnown("x", "y");
                opened.Add((g.Whole("x", 0), g.Whole("y", 0)));
            }
        return new ChestsKept([.. all.Select(c => (c.Key, c.Value))], open, shutting, fed, opened);
    }
}
