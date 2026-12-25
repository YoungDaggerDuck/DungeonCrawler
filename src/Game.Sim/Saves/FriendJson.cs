// Whoever walks with the player in a save (decision 0148): `friend` in world.json, all of Game.Sim's Friend. Somebody nobody can hire any longer is left out, with a word about it.

using System.Text.Json;
using Engine;
using Engine.Platform;
using Game.Content;
using Game.Sim;

namespace Game.Saves;

static class FriendJson
{
    public static void Write(Utf8JsonWriter w, Friend f)
    {
        w.WriteStartObject("friend");
        w.WriteString("who", f.Kind.Who.ToString().ToLowerInvariant());
        w.WriteNumber("chance", f.Chance.State);
        ThingsJson.Number(w, "x", f.Body.X);
        ThingsJson.Number(w, "y", f.Body.Y);
        ThingsJson.Number(w, "vx", f.Body.VX);
        ThingsJson.Number(w, "vy", f.Body.VY);
        w.WriteString("heading", f.Heading.ToString().ToLowerInvariant());
        ThingsJson.Number(w, "health", f.Health);
        ThingsJson.Number(w, "safeFor", f.SafeFor);
        ThingsJson.Number(w, "flashFor", f.FlashFor);
        ThingsJson.Number(w, "until", f.Until);
        if (f.Warned) w.WriteBoolean("warned", true);
        w.WriteString("act", f.Act.ToString().ToLowerInvariant());
        ThingsJson.Number(w, "for", f.For);
        ThingsJson.Number(w, "rest", f.Rest);
        w.WriteNumber("after", f.After);
        ThingsJson.Number(w, "calm", f.Calm);
        ThingsJson.Number(w, "wayX", f.WayX);
        ThingsJson.Number(w, "wayY", f.WayY);
        if (f.Landed) w.WriteBoolean("landed", true);
        w.WriteNumber("spell", f.Spell);
        ThingsJson.Number(w, "walked", f.Walked);
        ThingsJson.Number(w, "stuck", f.Stuck);
        ThingsJson.Number(w, "nextWords", f.NextWords);
        ThingsJson.Number(w, "nextCall", f.NextCall);
        w.WriteNumber("told", (long)f.Told);
        Steps(w, "trail", f.Trail);
        Steps(w, "back", f.Back);
        w.WriteEndObject();
    }

    public static Friend? Read(JsonFields f)
    {
        f.OnlyKnown("who", "chance", "x", "y", "vx", "vy", "heading", "health", "safeFor", "flashFor", "until", "warned", "act", "for", "rest", "after", "calm", "wayX", "wayY", "landed", "spell", "walked", "stuck", "nextWords", "nextCall", "told", "trail", "back");
        string name = f.Text("who", "");
        if (!Enum.TryParse(name, true, out Folk who) || Friends.Of(who) is not { } kind)
        {
            f.Notes.Lost($"{f.Where} was '{name}', whom nobody can hire, and is at home");
            return null;
        }
        double x = f.Number("x", 0), y = f.Number("y", 0);
        var friend = new Friend
        {
            Id = -1, Kind = kind, Side = Side.Player, MaxHealth = kind.Health, Health = Math.Clamp(f.Number("health", kind.Health), 0, kind.Health), Armour = kind.Armour, HurtRadius = Company.HurtRadius, Chance = new Mulberry32(f.Bits("chance", 1)),
            Until = f.Number("until", 0), Warned = f.Flag("warned", false), Act = Enum.TryParse(f.Text("act", "follows"), true, out FriendAct act) ? act : FriendAct.Follows, For = Math.Max(0, f.Number("for", 0)),
            Rest = Math.Max(0, f.Number("rest", 0)), After = f.Whole("after", 0), Calm = Math.Max(0, f.Number("calm", 0)), WayX = f.Number("wayX", 0), WayY = f.Number("wayY", 1), Landed = f.Flag("landed", false),
            Spell = Math.Clamp(f.Whole("spell", 0), 0, 4), Walked = f.Number("walked", 0), Stuck = Math.Max(0, f.Number("stuck", 0)), NextWords = f.Number("nextWords", 0), NextCall = f.Number("nextCall", 0), Told = (uint)Math.Clamp(f.Whole("told", 0), 0, 0xFFFFFF),
            Body = new Body { X = x, Y = y, VX = f.Number("vx", 0), VY = f.Number("vy", 0), HalfW = Company.HalfW, HalfH = Company.HalfH },
        };
        friend.Resume(Enum.TryParse(f.Text("heading", "south"), true, out Heading heading) ? heading : Heading.South, Math.Max(0, f.Number("safeFor", 0)), Math.Max(0, f.Number("flashFor", 0)));
        friend.Begun(x, y);
        Steps(f, "trail", friend.Trail, Company.StepsKept);
        Steps(f, "back", friend.Back, Company.BackKept);
        return friend;
    }

    // Steps as one list of numbers, each two of them a place.
    static void Steps(Utf8JsonWriter w, string name, List<(int X, int Y)> steps)
    {
        w.WriteStartArray(name);
        foreach ((int x, int y) in steps)
        {
            w.WriteStartObject();
            w.WriteNumber("x", x);
            w.WriteNumber("y", y);
            w.WriteEndObject();
        }
        w.WriteEndArray();
    }

    static void Steps(JsonFields f, string name, List<(int X, int Y)> into, int most)
    {
        foreach (JsonFields g in f.List(name))
        {
            g.OnlyKnown("x", "y");
            if (into.Count < most) into.Add((g.Whole("x", 0), g.Whole("y", 0)));
        }
    }
}
