// The JSON of what a save holds beside tiles (engine guide §8.9: small state is JSON, and every field has a
// default): the player, each creature and each drop, as objects with one field to a number. Kinds of item
// and creature go by name, never by id, so that ids can change between versions. Doubles are written in the
// shortest form that reads back to the same bits.
//
// Reading goes through JsonFields: a field that is missing or wrong gives its default, and is noted. A thing
// whose kind is not known any more is left out, and that is noted too. WorldJson.cs puts these together into
// world.json; a chunk put away keeps its creatures and drops as Things.

using System.Globalization;
using System.Text.Json;
using Engine.Platform;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Saves;

public static class ThingsJson
{
    /// <summary>Writes a number, or 0 if it is not finite: JSON has no such numbers, and none should be there.</summary>
    public static void Number(Utf8JsonWriter w, string name, double value) => w.WriteNumber(name, double.IsFinite(value) ? value : 0);

    static string NameOf<T>(T value) where T : struct, Enum => value.ToString().ToLowerInvariant();

    static T EnumOf<T>(JsonFields f, string name, T fallback) where T : struct, Enum
    {
        string text = f.Text(name, NameOf(fallback));
        if (Enum.TryParse(text, ignoreCase: true, out T value) && Enum.IsDefined(value)) return value;
        f.Notes.Lost($"{f.Where}.{name} was '{text}', which is not one");
        return fallback;
    }

    // ---- Creatures ----

    public static void WriteMob(Utf8JsonWriter w, Mob mob)
    {
        w.WriteStartObject();
        w.WriteNumber("id", mob.Id);
        w.WriteString("kind", mob.Kind.Name);
        Being(w, mob);
        w.WriteString("state", NameOf(mob.State));
        Number(w, "stateTime", mob.StateTime);
        Number(w, "rest", mob.Rest);
        w.WriteStartObject("wander");
        Number(w, "x", mob.Wander.X);
        Number(w, "y", mob.Wander.Y);
        Number(w, "for", mob.Wander.For);
        w.WriteEndObject();
        Number(w, "unseen", mob.Unseen);
        w.WriteStartObject("strike");
        Number(w, "x", mob.Strike.X);
        Number(w, "y", mob.Strike.Y);
        w.WriteBoolean("lunged", mob.Strike.Lunged);
        w.WriteBoolean("landed", mob.Strike.Landed);
        w.WriteEndObject();
        w.WriteBoolean("roaming", mob.Roaming);
        w.WriteNumber("farFor", mob.FarFor);
        if (mob.Held > 0) Number(w, "held", mob.Held);
        if (mob.Leafy > 0) Number(w, "leafy", mob.Leafy);
        if (mob.Leafy > 0 && mob.Iced) w.WriteBoolean("iced", true);
        if (mob.VenomedFor > 0) Number(w, "venomedFor", mob.VenomedFor);
        if (mob.Fury > 0) Number(w, "fury", mob.Fury);
        if (mob.BoundFor > 0) Number(w, "boundFor", mob.BoundFor);
        if (mob.ChilledFor > 0) Number(w, "chilledFor", mob.ChilledFor);
        if (mob.BlinkRest > 0) Number(w, "blinkRest", mob.BlinkRest);
        if (mob.Slipping > 0) Number(w, "slipping", mob.Slipping);
        if (mob.Upward) w.WriteBoolean("upward", true);
        if (mob.Out > 0) Number(w, "out", mob.Out);
        if (mob.Stunned) w.WriteBoolean("stunned", true);
        if (mob.Kind.Tether > 0 || mob.Kind.Sinks || mob.Kind.Fancies != Fancy.None) { Number(w, "rootX", mob.Root.X); Number(w, "rootY", mob.Root.Y); }
        if (mob.Kind.Moves.Length > 0)
        {
            // Which of the things it can do it is at, and which it did last (decision 0263).
            w.WriteNumber("move", mob.Move);
            w.WriteNumber("before", mob.Before);
        }
        if (mob.Mustered > 0) w.WriteNumber("mustered", mob.Mustered);
        if (mob.StungFor > 0)
        {
            Number(w, "stungFor", mob.StungFor);
            w.WriteNumber("stings", mob.Stings);
        }
        if (!mob.Kind.Critter)
        {
            // What it is at in a fight (decision 0171).
            w.WriteStartObject("mind");
            w.WriteString("is", NameOf(mob.Mind.Is));
            Number(w, "for", mob.Mind.For);
            w.WriteNumber("way", mob.Mind.Way);
            Number(w, "off", mob.Mind.Off);
            w.WriteNumber("struck", mob.Struck);
            w.WriteNumber("taken", mob.Taken);
            w.WriteBoolean("met", mob.Met);
            w.WriteBoolean("heels", mob.Heels);
            w.WriteBoolean("roused", mob.Roused);
            Number(w, "turned", mob.SinceTurn);
            w.WriteEndObject();
        }
        if (mob.Kind.Hops != null)
        {
            w.WriteStartObject("hop");
            Number(w, "for", mob.Hop.For);
            Number(w, "x", mob.Hop.X);
            Number(w, "y", mob.Hop.Y);
            if (mob.Zig != 1) w.WriteNumber("zig", mob.Zig);
            w.WriteEndObject();
        }
        if (mob.Kind.Hops != null || mob.Grip != 0) w.WriteNumber("grip", mob.Grip);
        if (mob.Lived > 0) Number(w, "lived", mob.Lived);
        if (mob.Kind.Heaps | mob.Kind.Mends | mob.Kind.Horn && (mob.State == MobState.Fallen || mob.Spent || mob.CalledBy != 0 || mob.Calling != 0))
        {
            // One of bones (decision 0256): how it lies, or who called it up; and whom a goblin helps, or that it has blown its horn (decision 0257).
            w.WriteStartObject("bones");
            w.WriteBoolean("lit", mob.Lit);
            Number(w, "up", mob.Up);
            w.WriteBoolean("spent", mob.Spent);
            w.WriteNumber("calledBy", mob.CalledBy);
            w.WriteNumber("calling", mob.Calling);
            w.WriteEndObject();
        }
        if (mob.OfWater) w.WriteBoolean("ofWater", true);
        if (mob.Camp > 0)
        {
            // Which of the raven thieves it is (decision 0216).
            w.WriteNumber("camp", mob.Camp);
            w.WriteNumber("post", mob.Post);
            if (mob.Asleep) w.WriteBoolean("asleep", true);
            if (mob.Inside) w.WriteBoolean("inside", true);
            if (mob.Perched) w.WriteBoolean("perched", true);
            if (mob.Purse > 0) w.WriteNumber("purse", mob.Purse);
        }
        w.WriteEndObject();
    }

    /// <summary>
    /// A creature as a save holds it, not yet in the world. Nothing if its kind is not known any more. One with
    /// no number of its own is given the next.
    /// </summary>
    public static Mob? ReadMob(JsonFields f, Func<int> nextId)
    {
        f.OnlyKnown("rootX", "rootY", "out", "stunned", "move", "before", "mustered", "upward", "blinkRest", "slipping", "inside", "perched", "bones", "fury", "ofWater", "leafy", "iced", "venomedFor", "stungFor", "stings", "boundFor", "id", "kind", "x", "y", "vx", "vy", "heading", "health", "safeFor", "flashFor", "state", "stateTime", "rest", "wander", "unseen", "strike", "roaming", "farFor", "held", "camp", "post", "asleep", "purse", "mind", "hop", "grip", "lived", "ofEmber");
        string kindName = f.Text("kind", "");
        if (Creatures.Named(kindName) is not { } kind)
        {
            f.Notes.Lost($"{f.Where} was a creature of the kind '{kindName}', which is not known any more, and was left out");
            return null;
        }
        int id = f.Whole("id", 0);
        if (id <= 0)
        {
            id = nextId();
            f.Notes.Lost($"{f.Where} had no number of its own, and was given {id}");
        }
        Mob mob = Mobs.Make(id, kind, f.Number("x", 0), f.Number("y", 0));
        mob.Body.VX = f.Number("vx", 0);
        mob.Body.VY = f.Number("vy", 0);
        mob.Health = Math.Clamp(f.Number("health", kind.Health), 0, kind.Health);
        mob.Resume(EnumOf(f, "heading", Heading.South), Math.Max(0, f.Number("safeFor", 0)), Math.Max(0, f.Number("flashFor", 0)));
        mob.Resume(EnumOf(f, "state", MobState.Idle), Math.Max(0, f.Number("stateTime", 0)), Math.Max(-60, f.Number("rest", 0)));
        JsonFields wander = f.Object("wander");
        mob.Wander = (wander.Number("x", 0), wander.Number("y", 0), wander.Number("for", 0));
        mob.Unseen = f.Number("unseen", 0);
        JsonFields strike = f.Object("strike");
        mob.Strike = (strike.Number("x", 0), strike.Number("y", 0), strike.Flag("lunged", false), strike.Flag("landed", false));
        mob.Roaming = f.Flag("roaming", false);
        mob.FarFor = Math.Max(0, f.Whole("farFor", 0));
        if (f.Has("camp")) (mob.Camp, mob.Post, mob.Asleep, mob.Purse) = (Math.Max(0, f.Whole("camp", 0)), Math.Clamp(f.Whole("post", 0), 0, 31), f.Flag("asleep", false), Math.Max(0, f.Whole("purse", 0)));
        if (f.Has("camp")) (mob.Inside, mob.Perched) = (f.Has("inside") && f.Flag("inside", false), f.Has("perched") && f.Flag("perched", false));
        // (Each is written only of one that is so.)
        mob.OfWater = f.Has("ofWater") && f.Flag("ofWater", false);
        if (f.Has("bones") && kind.Heaps | kind.Mends | kind.Horn)
        {
            JsonFields bones = f.Object("bones");
            bones.OnlyKnown("lit", "up", "spent", "calledBy", "calling");
            (mob.Lit, mob.Up, mob.Spent, mob.CalledBy, mob.Calling) = (bones.Flag("lit", false), Math.Clamp(bones.Number("up", -1), -1, Heap.StirsFor + Heap.RisesFor), bones.Flag("spent", false), Math.Max(0, bones.Whole("calledBy", 0)), Math.Max(0, bones.Whole("calling", 0)));
        }
        mob.Held = f.Has("held") ? Math.Max(0, f.Number("held", 0)) : 0;
        mob.Fury = f.Has("fury") ? Math.Clamp(f.Number("fury", 0), 0, 60) : 0;
        mob.Leafy = f.Has("leafy") ? Math.Clamp(f.Number("leafy", 0), 0, 60) : 0;
        mob.Iced = f.Has("iced") && f.Flag("iced", false);
        mob.VenomedFor = f.Has("venomedFor") ? Math.Clamp(f.Number("venomedFor", 0), 0, 60) : 0;
        if (f.Has("upward")) mob.Upward = f.Flag("upward", false);
        if (f.Has("out")) mob.Out = Math.Clamp(f.Number("out", 0), 0, Rousing.OutFor);
        if (f.Has("rootX") && f.Has("rootY")) mob.Root = (f.Number("rootX", mob.Body.X), f.Number("rootY", mob.Body.Y));
        if (f.Has("stunned")) mob.Stunned = f.Flag("stunned", false);
        if (f.Has("move")) (mob.Move, mob.Before) = (Math.Clamp(f.Whole("move", -1), -1, kind.Moves.Length - 1), f.Has("before") ? Math.Clamp(f.Whole("before", -1), -1, kind.Moves.Length - 1) : -1);
        if (f.Has("mustered")) mob.Mustered = Math.Clamp(f.Whole("mustered", 0), 0, kind.Musters.Length);
        if (f.Has("blinkRest")) mob.BlinkRest = Math.Clamp(f.Number("blinkRest", 0), 0, 30);
        if (f.Has("slipping")) mob.Slipping = Math.Clamp(f.Number("slipping", 0), 0, Slip.Lasts);
        if (f.Has("boundFor")) mob.BoundFor = Math.Clamp(f.Number("boundFor", 0), 0, 30);
        if (f.Has("chilledFor")) mob.ChilledFor = Math.Clamp(f.Number("chilledFor", 0), 0, 30);
        if (f.Has("stungFor")) (mob.StungFor, mob.Stings) = (Math.Clamp(f.Number("stungFor", 0), 0, FeatKinds.StungFor), Math.Clamp(f.Whole("stings", 1), 1, FeatKinds.StungMost));
        if (f.Has("mind"))
        {
            JsonFields mind = f.Object("mind");
            mind.OnlyKnown("is", "for", "way", "off", "struck", "taken", "met", "heels", "roused", "turned");
            mob.Mind = (EnumOf(mind, "is", Ploy.Comes), mind.Number("for", 0), mind.Whole("way", 1) < 0 ? -1 : 1, Math.Clamp(mind.Number("off", 0), 0, 20));
            (mob.Struck, mob.Taken) = (Math.Clamp(mind.Whole("struck", 0), 0, 9), Math.Clamp(mind.Whole("taken", 0), 0, 99));
            mob.SinceTurn = Math.Clamp(mind.Number("turned", 1), 0, 1);
            (mob.Met, mob.Heels, mob.Roused) = (mind.Flag("met", false), mind.Flag("heels", false), mind.Flag("roused", false));
        }
        if (f.Has("hop"))
        {
            JsonFields hop = f.Object("hop");
            hop.OnlyKnown("for", "x", "y", "zig");
            mob.Zig = hop.Whole("zig", 1) < 0 ? -1 : 1;
            mob.Hop = (hop.Number("for", -1), hop.Number("x", 0), hop.Number("y", 0));
        }
        if (f.Has("lived")) mob.Lived = Math.Max(0, f.Number("lived", 0));
        if (f.Has("grip")) mob.Grip = Math.Max(0, f.Whole("grip", 0));
        return mob;
    }

    // What every being has beside its kind: where it is, how fast it goes, which way it faces, how it is.
    static void Being(Utf8JsonWriter w, Being being)
    {
        Number(w, "x", being.Body.X);
        Number(w, "y", being.Body.Y);
        Number(w, "vx", being.Body.VX);
        Number(w, "vy", being.Body.VY);
        w.WriteString("heading", NameOf(being.Heading));
        Number(w, "health", being.Health);
        Number(w, "safeFor", being.SafeFor);
        Number(w, "flashFor", being.FlashFor);
    }

    static double[] ReadDraughts(JsonFields f)
    {
        f.OnlyKnown([.. Enumerable.Range(1, Draughts.Count - 1).Select(static k => ((Draught)k).ToString().ToLowerInvariant())]);
        var left = new double[Draughts.Count];
        for (int k = 1; k < left.Length; k++) if (((Draught)k).ToString().ToLowerInvariant() is var name && f.Has(name)) left[k] = Math.Clamp(f.Number(name, 0), 0, 600);
        return left;
    }

    static double[] ReadAiling(JsonFields f)
    {
        f.OnlyKnown(Ailments.Names[1..]);
        var left = new double[Ailments.Count];
        for (int k = 1; k < left.Length; k++) if (f.Has(Ailments.Names[k])) left[k] = Math.Clamp(f.Number(Ailments.Names[k], 0), 0, Ailments.Longest);
        return left;
    }

    // ---- Drops ----

    public static void WriteDrop(Utf8JsonWriter w, Drop drop)
    {
        w.WriteStartObject();
        w.WriteNumber("id", drop.Id);
        w.WriteString("item", Items.Of(drop.Item).Name);
        w.WriteNumber("count", drop.Count);
        Number(w, "x", drop.Body.X);
        Number(w, "y", drop.Body.Y);
        Number(w, "vx", drop.Body.VX);
        Number(w, "vy", drop.Body.VY);
        Number(w, "h", drop.H);
        Number(w, "vh", drop.VH);
        Number(w, "age", drop.Age);
        Number(w, "takenAfter", drop.TakenAfter);
        w.WriteEndObject();
    }

    /// <summary>A drop as a save holds it, not yet in the world. Nothing if its item is not known any more, or none are left of it.</summary>
    public static Drop? ReadDrop(JsonFields f, Func<int> nextId)
    {
        f.OnlyKnown("id", "item", "count", "x", "y", "vx", "vy", "h", "vh", "age", "takenAfter");
        string itemName = f.Text("item", "");
        if (Items.Named(itemName) is not { } item || item.Id == Items.None)
        {
            f.Notes.Lost($"{f.Where} was a drop of '{itemName}', which is not known any more, and was left out");
            return null;
        }
        int count = f.Whole("count", 1);
        if (count <= 0)
        {
            f.Notes.Lost($"{f.Where} held {count} of '{itemName}', and was left out");
            return null;
        }
        int id = f.Whole("id", 0);
        if (id <= 0)
        {
            id = nextId();
            f.Notes.Lost($"{f.Where} had no number of its own, and was given {id}");
        }
        Drop drop = Drops.Make(id, item.Id, count, f.Number("x", 0), f.Number("y", 0), f.Number("vx", 0), f.Number("vy", 0));
        drop.H = Math.Max(0, f.Number("h", 0));
        drop.VH = f.Number("vh", 0);
        drop.Age = Math.Max(0, f.Number("age", 0));
        drop.TakenAfter = Math.Max(0, f.Number("takenAfter", Drops.TakenAfter));
        return drop;
    }

    // ---- The player ----

    public static void WritePlayer(Utf8JsonWriter w, PlayerState p, (double X, double Y) wake)
    {
        w.WriteStartObject("player");
        Number(w, "x", p.X);
        Number(w, "y", p.Y);
        Number(w, "vx", p.VX);
        Number(w, "vy", p.VY);
        w.WriteString("heading", NameOf(p.Heading));
        Number(w, "health", p.Health);
        Number(w, "safeFor", p.SafeFor);
        Number(w, "flashFor", p.FlashFor);
        w.WriteNumber("slot", p.Slot);
        Number(w, "wait", p.Wait);
        Number(w, "sinceUse", p.SinceUse);
        Number(w, "deadFor", p.DeadFor);
        w.WriteNumber("deaths", p.Deaths);
        Number(w, "wakeX", wake.X);
        Number(w, "wakeY", wake.Y);
        w.WriteStartArray("slots");
        for (int i = 0; i < p.Slots.Length; i++)
        {
            if (p.Slots[i].IsEmpty) continue;
            w.WriteStartObject();
            w.WriteNumber("slot", i);
            w.WriteString("item", Items.Of(p.Slots[i].Item).Name);
            w.WriteNumber("count", p.Slots[i].Count);
            w.WriteEndObject();
        }
        w.WriteEndArray();
        Number(w, "glow", p.Glow);
        w.WriteStartObject("skills");
        foreach ((Skill skill, string name, _, _) in Skills.All) w.WriteNumber(name, p.Experience[(int)skill]);
        w.WriteEndObject();
        Number(w, "walked", p.Walked);
        if (!p.Lifted.IsEmpty)
        {
            w.WriteStartObject("lifted");
            w.WriteString("item", Items.Of(p.Lifted.Item).Name);
            w.WriteNumber("count", p.Lifted.Count);
            w.WriteNumber("from", p.LiftedFrom);
            w.WriteEndObject();
        }
        if (p.Swing is { } swing)
        {
            w.WriteStartObject("swing");
            w.WriteString("blow", swing.Blow?.Name ?? "");
            w.WriteNumber("harm", swing.Harm);
            Number(w, "dirX", swing.DirX);
            Number(w, "dirY", swing.DirY);
            if (swing.Tile is { } tile)
            {
                w.WriteNumber("tileX", tile.X);
                w.WriteNumber("tileY", tile.Y);
            }
            Number(w, "in", swing.In);
            // Of a blade on its way (decision 0246): said only where it is not what it begins as.
            if (swing.Side != 1) w.WriteNumber("side", swing.Side);
            if (swing.Met >= 0) Number(w, "met", swing.Met);
            if (swing.Came) w.WriteBoolean("came", true);
            if (swing.Hits is { } hits)
            {
                w.WriteStartArray("hits");
                foreach (int hit in hits) w.WriteStringValue(hit.ToString(CultureInfo.InvariantCulture));
                w.WriteEndArray();
            }
            w.WriteEndObject();
        }
        if (p.HeldSince is { } since) w.WriteNumber("heldSince", since);
        if (p.HeldFloor) w.WriteBoolean("heldFloor", true);
        if (p.InRow > 0)
        {
            w.WriteNumber("inRow", p.InRow);
            w.WriteString("rowOf", Items.Of(p.RowOf).Name);
        }
        if (p.HeldSpent) w.WriteBoolean("heldSpent", true);
        if (p.DrawnFor > 0) Number(w, "drawnFor", p.DrawnFor);
        if (p.SwallowedBy != 0) w.WriteNumber("swallowedBy", p.SwallowedBy);
        if (p.Hearts != 0) w.WriteNumber("hearts", p.Hearts);
        if (p.Mending != 0) Number(w, "mending", p.Mending);
        if (p.RingMending != 0) Number(w, "ringMending", p.RingMending);
        if (p.Home is { } home)
        {
            Number(w, "homeX", home.X);
            Number(w, "homeY", home.Y);
        }
        if (p.Fed != 0) Number(w, "fed", p.Fed);
        if (p.Quick != 0) Number(w, "quick", p.Quick);
        if (p.Sore != 0) Number(w, "sore", p.Sore);
        if (p.MealFor != 0)
        {
            w.WriteString("meal", p.Meal.ToString().ToLowerInvariant());
            Number(w, "mealFor", p.MealFor);
        }
        if (p.Draughts is { } drunk)
        {
            // What of the draughts out of the lands' chests works yet, by name (decision 0236).
            w.WriteStartObject("draughts");
            for (int k = 1; k < drunk.Length; k++) if (drunk[k] > 0) Number(w, ((Draught)k).ToString().ToLowerInvariant(), drunk[k]);
            w.WriteEndObject();
        }
        if (p.Ailing is { } ailing)
        {
            // What ails them yet, by name (decision 0256).
            w.WriteStartObject("ailing");
            for (int k = 1; k < ailing.Length; k++) if (ailing[k] > 0) Number(w, Ailments.Names[k], ailing[k]);
            w.WriteEndObject();
        }
        if (p.StillFor > 0) Number(w, "stillFor", p.StillFor);
        if (p.RunFor > 0) Number(w, "runFor", p.RunFor);
        if (p.LastDry is { } dry)
        {
            Number(w, "dryX", dry.X);
            Number(w, "dryY", dry.Y);
        }
        if (p.RavensRest != 0) Number(w, "ravensRest", p.RavensRest);
        // On a hook (decision 0211).
        if (p.GoingRest != 0) Number(w, "goingRest", p.GoingRest);
        foreach ((string name, Going going) in new[] { ("going", p.Going), ("second", p.Second) })
        {
            if (going.Kind == GoingKind.None) continue;
            w.WriteStartObject(name);
            w.WriteString("kind", going.Kind.ToString().ToLowerInvariant());
            double[] numbers = [going.Since, going.Lasts, going.FromX, going.FromY, going.ToX, going.ToY, going.AtX, going.AtY];
            for (int k = 0; k < numbers.Length; k++) Number(w, goingNumbers[k], numbers[k]);
            w.WriteEndObject();
        }
        if (p.RavensSince is { } ravens)
        {
            Number(w, "ravensSince", ravens);
            Number(w, "ravensFromX", p.RavensFrom.X);
            Number(w, "ravensFromY", p.RavensFrom.Y);
            Number(w, "ravensToX", p.RavensTo.X);
            Number(w, "ravensToY", p.RavensTo.Y);
        }
        w.WriteEndObject();
    }

    /// <summary>
    /// The player as a save holds them, and where they wake. What is missing is as a new player's would be,
    /// at the place they wake. A stack of an item not known any more is let go, and noted.
    /// </summary>
    public static (PlayerState State, (double X, double Y) Wake) ReadPlayer(JsonFields f, (double X, double Y) wakeByDefault)
    {
        f.OnlyKnown("inRow", "rowOf", "draughts", "ailing", "dryX", "dryY", "going", "second", "goingRest", "sore", "stillFor", "runFor", "x", "y", "vx", "vy", "heading", "health", "safeFor", "flashFor", "slot", "wait", "sinceUse", "deadFor", "deaths", "wakeX", "wakeY", "slots", "lifted", "swing", "glow", "skills", "walked", "heldSince", "heldFloor", "heldSpent", "drawnFor", "swallowedBy", "hearts", "mending", "ringMending", "homeX", "homeY", "fed", "quick", "meal", "mealFor", "ravensRest", "ravensSince", "ravensFromX", "ravensFromY", "ravensToX", "ravensToY");
        (double X, double Y) wake = (f.Number("wakeX", wakeByDefault.X), f.Number("wakeY", wakeByDefault.Y));
        var slots = new ItemStack[Bag.AllSlots];
        Array.Fill(slots, ItemStack.Empty);
        // Something worn where it is not worn now (its kind's Wear changed since) is kept, not let go: put among
        // what is carried once every slot is read, or at the player's feet if there is no room.
        var misplaced = new List<(ItemStack Stack, string Said)>();
        foreach (JsonFields s in f.List("slots"))
        {
            s.OnlyKnown("slot", "item", "count");
            int slot = s.Whole("slot", -1);
            string itemName = s.Text("item", "");
            int count = s.Whole("count", 1);
            if (slot < 0 || slot >= slots.Length) s.Notes.Lost($"{s.Where} was for the slot {slot}, which there is not, and its {count} of '{itemName}' were let go");
            else if (Items.Named(itemName) is not { } item || item.Id == Items.None) s.Notes.Lost($"{s.Where} held '{itemName}', which is not known any more, and was let go");
            else if (count <= 0) s.Notes.Lost($"{s.Where} held {count} of '{itemName}', and was let go");
            else if (!Bag.Fits(slot, new ItemStack(item.Id, count)))
            {
                if (count > item.Stack) s.Notes.Lost($"{s.Where} held {count} of '{itemName}', more than a stack of {item.Stack}: the rest were let go");
                misplaced.Add((new ItemStack(item.Id, Math.Min(count, item.Stack)), $"{s.Where} held '{itemName}' in the gear slot {slot}, which it is not worn in"));
            }
            else
            {
                if (count > item.Stack) s.Notes.Lost($"{s.Where} held {count} of '{itemName}', more than a stack of {item.Stack}: the rest were let go");
                slots[slot] = new ItemStack(item.Id, Math.Min(count, item.Stack));
            }
        }
        var loose = new List<ItemStack>();
        foreach ((ItemStack stack, string said) in misplaced)
        {
            ItemStack left = Carried(slots, stack);
            if (left.IsEmpty) f.Notes.Put($"{said}: it was put among what is carried");
            else
            {
                loose.Add(left);
                f.Notes.Put($"{said}: with no room among what is carried, {(left.Count == stack.Count ? "it was" : $"{left.Count} of it were")} laid at the player's feet");
            }
        }
        // A stack lifted out of the bag when it was saved: the interface puts it back once the world is open.
        ItemStack lifted = ItemStack.Empty;
        int liftedFrom = -1;
        if (f.Has("lifted"))
        {
            JsonFields l = f.Object("lifted");
            l.OnlyKnown("item", "count", "from");
            string itemName = l.Text("item", "");
            int count = l.Whole("count", 1);
            if (Items.Named(itemName) is not { } item || item.Id == Items.None) l.Notes.Lost($"{l.Where} held '{itemName}', which is not known any more, and was let go");
            else if (count <= 0) l.Notes.Lost($"{l.Where} held {count} of '{itemName}', and was let go");
            else
            {
                if (count > item.Stack) l.Notes.Lost($"{l.Where} held {count} of '{itemName}', more than a stack of {item.Stack}: the rest were let go");
                lifted = new ItemStack(item.Id, Math.Min(count, item.Stack));
                liftedFrom = l.Whole("from", 0);
            }
        }
        Swing? swing = null;
        if (f.Has("swing"))
        {
            JsonFields sw = f.Object("swing");
            sw.OnlyKnown("blow", "harm", "dirX", "dirY", "tileX", "tileY", "in", "side", "met", "came", "hits");
            string blowName = sw.Text("blow", "");
            BlowKind? blow = blowName.Length == 0 ? null : Blows.Named(blowName);
            if (blowName.Length > 0 && blow == null) sw.Notes.Lost($"{sw.Where} was a blow '{blowName}', which is not known any more");
            (int X, int Y)? tile = sw.Has("tileX") || sw.Has("tileY") ? (sw.Whole("tileX", 0), sw.Whole("tileY", 0)) : null;
            swing = new Swing(blow, sw.Whole("harm", 0), sw.Number("dirX", 0), sw.Number("dirY", 0), tile, Math.Max(0, sw.Number("in", 0)))
            {
                Side = sw.Whole("side", 1) < 0 ? -1 : 1, Met = Math.Max(-1, sw.Number("met", -1)), Came = sw.Flag("came", false),
                Hits = sw.Texts("hits") is { Count: > 0 } hits ? [.. hits.Select(static id => int.TryParse(id, NumberStyles.Integer, CultureInfo.InvariantCulture, out int number) ? number : 0).Where(static id => id != 0)] : null,
            };
        }
        // The tick a hold of use began: none, if the save does not say (decision 0066).
        long? heldSince = f.Has("heldSince") ? Math.Max(0, f.Long("heldSince", 0)) : null;
        // Glow, experience in each skill, and how far walked: a save from before them is full, untrained, and has walked none.
        var experience = new int[Skills.All.Length];
        if (f.Has("skills"))
        {
            JsonFields sk = f.Object("skills");
            sk.OnlyKnown([.. Skills.All.Select(k => k.Name)]);
            foreach ((Skill skill, string name, _, _) in Skills.All) experience[(int)skill] = Math.Max(0, sk.Whole(name, 0));
        }
        var state = new PlayerState
        {
            X = f.Number("x", wake.X), Y = f.Number("y", wake.Y), VX = f.Number("vx", 0), VY = f.Number("vy", 0),
            Heading = EnumOf(f, "heading", Heading.South), Health = f.Number("health", Player.MostHealth),
            SafeFor = Math.Max(0, f.Number("safeFor", 0)), FlashFor = Math.Max(0, f.Number("flashFor", 0)),
            Slot = f.Whole("slot", 0), Wait = Math.Max(0, f.Number("wait", 0)), SinceUse = f.Number("sinceUse", 10),
            DeadFor = Math.Max(0, f.Number("deadFor", 0)), Deaths = Math.Max(0, f.Whole("deaths", 0)), Slots = slots, Loose = [.. loose],
            Lifted = lifted, LiftedFrom = liftedFrom, Swing = swing,
            Glow = Math.Clamp(f.Number("glow", GlowStore.Most), 0, GlowStore.Most), Experience = experience,
            Walked = Math.Clamp(f.Number("walked", 0), 0, World.TS), HeldSince = heldSince, HeldFloor = f.Has("heldFloor") && f.Flag("heldFloor", false),
            InRow = f.Has("inRow") ? Math.Clamp(f.Whole("inRow", 0), 0, 2) : 0, RowOf = f.Has("rowOf") ? Items.Named(f.Text("rowOf", ""))?.Id ?? Items.None : Items.None, HeldSpent = f.Has("heldSpent") && f.Flag("heldSpent", false),
            DrawnFor = f.Has("drawnFor") ? Math.Clamp(f.Number("drawnFor", 0), 0, 3600) : 0,
            SwallowedBy = f.Has("swallowedBy") ? Math.Max(0, f.Whole("swallowedBy", 0)) : 0,
            Hearts = f.Has("hearts") ? Math.Clamp(f.Whole("hearts", 0), 0, Player.MostGiven) : 0, Mending = f.Has("mending") ? Math.Max(0, f.Number("mending", 0)) : 0,
            RingMending = f.Has("ringMending") ? Math.Clamp(f.Number("ringMending", 0), 0, 1) : 0, Home = f.Has("homeX") && f.Has("homeY") ? (f.Number("homeX", wake.X), f.Number("homeY", wake.Y)) : null, Fed = f.Has("fed") ? Math.Max(0, f.Number("fed", 0)) : 0, Quick = f.Has("quick") ? Math.Max(0, f.Number("quick", 0)) : 0,
            Meal = f.Has("meal") ? WakingJson.Named(f, "meal", MealKind.None) : MealKind.None, MealFor = f.Has("mealFor") ? Math.Max(0, f.Number("mealFor", 0)) : 0, Sore = f.Has("sore") ? Math.Clamp(f.Number("sore", 0), 0, Player.SoreFor) : 0,
            GoingRest = f.Has("goingRest") ? Math.Clamp(f.Number("goingRest", 0), 0, 10) : 0, Going = f.Has("going") ? ReadGoing(f.Object("going")) : default, Second = f.Has("second") ? ReadGoing(f.Object("second")) : default,
            StillFor = f.Has("stillFor") ? Math.Clamp(f.Number("stillFor", 0), 0, 10) : 0,
            RunFor = f.Has("runFor") ? Math.Clamp(f.Number("runFor", 0), 0, Player.FliesAfter) : 0,
            Draughts = f.Has("draughts") ? ReadDraughts(f.Object("draughts")) : null, Ailing = f.Has("ailing") ? ReadAiling(f.Object("ailing")) : null, LastDry = f.Has("dryX") && f.Has("dryY") ? (f.Number("dryX", wake.X), f.Number("dryY", wake.Y)) : null,
            RavensRest = f.Has("ravensRest") ? Math.Clamp(f.Number("ravensRest", 0), 0, 10) : 0, RavensSince = f.Has("ravensSince") ? Math.Max(0, f.Number("ravensSince", 0)) : null,
            RavensFrom = (f.Has("ravensFromX") ? f.Number("ravensFromX", wake.X) : 0, f.Has("ravensFromY") ? f.Number("ravensFromY", wake.Y) : 0), RavensTo = (f.Has("ravensToX") ? f.Number("ravensToX", wake.X) : 0, f.Has("ravensToY") ? f.Number("ravensToY", wake.Y) : 0),
        };
        return (state, wake);
    }

    static readonly string[] goingNumbers = ["since", "lasts", "fromX", "fromY", "toX", "toY", "atX", "atY"];

    static Going ReadGoing(JsonFields f)
    {
        f.OnlyKnown(["kind", .. goingNumbers]);
        double N(int k) => f.Number(goingNumbers[k], 0);
        return new Going(WakingJson.Named(f, "kind", GoingKind.None), Math.Max(0, N(0)), Math.Clamp(N(1), 0, 5), N(2), N(3), N(4), N(5), N(6), N(7));
    }

    // ---- What stands in a chunk put away ----

    /// <summary>The JSON kept with a chunk put away: its creatures and drops, in the order they were stepped. Nothing if there are none.</summary>
    public static byte[] Things(IReadOnlyList<Mob> mobs, IReadOnlyList<Drop> drops)
    {
        if (mobs.Count == 0 && drops.Count == 0) return [];
        using var stream = new MemoryStream();
        using (var w = new Utf8JsonWriter(stream))
        {
            w.WriteStartObject();
            w.WriteStartArray("mobs");
            foreach (Mob mob in mobs) WriteMob(w, mob);
            w.WriteEndArray();
            w.WriteStartArray("drops");
            foreach (Drop drop in drops) WriteDrop(w, drop);
            w.WriteEndArray();
            w.WriteEndObject();
        }
        return stream.ToArray();
    }

    /// <summary>
    /// The creatures and drops kept with a chunk, not yet in the world. It throws InvalidDataException if the
    /// bytes are not a JSON object; what is wrong inside one is noted.
    /// </summary>
    public static (List<Mob> Mobs, List<Drop> Drops) ReadThings(byte[] json, JsonNotes notes, string where, Func<int> nextMob, Func<int> nextDrop)
    {
        if (json.Length == 0) return ([], []);
        JsonFields f = JsonFields.Parse(json, notes, where);
        f.OnlyKnown("mobs", "drops");
        var mobs = new List<Mob>();
        foreach (JsonFields m in f.List("mobs"))
            if (ReadMob(m, nextMob) is { } mob) mobs.Add(mob);
        var drops = new List<Drop>();
        foreach (JsonFields d in f.List("drops"))
            if (ReadDrop(d, nextDrop) is { } drop) drops.Add(drop);
        return (mobs, drops);
    }

    // Puts a stack among what is carried (the bag's forty slots), onto stacks of its kind first, then into the
    // first empty slot, as the bag takes things up; gives back what found no room.
    static ItemStack Carried(ItemStack[] slots, ItemStack stack)
    {
        int left = stack.Count, most = Items.Of(stack.Item).Stack;
        for (int i = 0; i < Bag.Slots && left > 0; i++)
            if (!slots[i].IsEmpty && slots[i].Item == stack.Item && slots[i].Count < most)
            {
                int moved = Math.Min(left, most - slots[i].Count);
                slots[i] = slots[i].With(slots[i].Count + moved);
                left -= moved;
            }
        for (int i = 0; i < Bag.Slots && left > 0; i++)
            if (slots[i].IsEmpty)
            {
                int moved = Math.Min(left, most);
                slots[i] = new ItemStack(stack.Item, moved);
                left -= moved;
            }
        return left == 0 ? ItemStack.Empty : stack.With(left);
    }
}
