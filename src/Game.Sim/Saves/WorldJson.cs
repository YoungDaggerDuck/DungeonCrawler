// world.json: a world's small state (engine guide §8.9: small state is JSON, and every field has a default).
// It holds what is not tiles: the seed, the clocks, the session's random state and the numbers it gives out,
// which chunks were in the world, and the player, the creatures and the drops that were in it, in the order
// they are stepped. The tiles are in region files (RegionFile.cs), and so are the creatures and drops of
// chunks put away. Its "save" number says which region files belong with it (decision 0024).
//
// Writing happens on the main thread, from the session as it stands; reading gives a SavedWorld that
// SavedGame.cs puts into a new session. A world is read only by the version of the game that began it: of
// this format, begun with this version of generation (decision 0050). A file of another format, or of a world
// begun with another generation, is refused with AnotherVersionException and left as it is: it is an earlier
// or a later game's, not a damaged one.

using System.Text.Json;
using Engine.Platform;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Game.Saves;

public static class WorldJson
{
    /// <summary>
    /// The format written, and the only one read: one earlier or later is another version's, and is not read
    /// (decision 0050). 1: before milestone 12. 2: begunWith is required, and must be this game's generation.
    /// 3: chunks keep their timers, in region files of format 2 (milestone 15, decision 0065).
    /// </summary>
    public const int Format = 3;

    /// <summary>How many stirs of fresh luck are kept, the newest (decision 0064).</summary>
    public const int StirsKept = 64;

    /// <summary>world.json's bytes for a session as it stands now, with the stirs of its openings.</summary>
    public static byte[] Write(GameSession s, int save, int begunWith, string begun, IReadOnlyList<Stir>? stirs = null)
    {
        using var stream = new MemoryStream();
        using (var w = new Utf8JsonWriter(stream, new JsonWriterOptions { Indented = true }))
        {
            w.WriteStartObject();
            w.WriteNumber("format", Format);
            w.WriteNumber("save", save);
            w.WriteNumber("seed", s.World.Seed);
            w.WriteNumber("begunWith", begunWith);
            w.WriteString("begun", begun);
            ThingsJson.Number(w, "clock", s.Clock);
            w.WriteNumber("tick", s.TickNo);
            ThingsJson.Number(w, "passing", s.Passing);
            w.WriteNumber("random", s.Random.State);
            w.WriteNumber("nextMob", s.Mobs.NextId);
            w.WriteNumber("nextDrop", s.Drops.NextId);
            w.WriteNumber("nextShot", s.Flight.NextId);

            // In order of place, so that the same world writes the same file.
            w.WriteStartArray("loaded");
            foreach (var (cx, cy) in s.World.Chunks.Select(c => (c.Cx, c.Cy)).OrderBy(c => c.Cy).ThenBy(c => c.Cx))
            {
                w.WriteStartObject();
                w.WriteNumber("x", cx);
                w.WriteNumber("y", cy);
                w.WriteEndObject();
            }
            w.WriteEndArray();

            ThingsJson.WritePlayer(w, s.Player.Keep(), s.Player.Wake);
            w.WriteStartArray("mobs");
            foreach (Mob mob in s.Mobs.All) ThingsJson.WriteMob(w, mob);
            w.WriteEndArray();
            w.WriteStartArray("drops");
            foreach (Drop drop in s.Drops.All) ThingsJson.WriteDrop(w, drop);
            w.WriteEndArray();
            // The stone that is awake (decision 0122), while one is.
            if (s.Waking.State is { } waking) WakingJson.Write(w, waking);
            // The whale of a Starwell, while somebody is there (decision 0125).
            if (s.Starwell.State is { } well) StarwellJson.Write(w, well);
            // The keepers' house, while somebody is there (decision 0126).
            if (s.Keepers.State is { } house) KeepersJson.Write(w, house);
            // The Blushgrove, once somebody has been there (decision 0137), and what is being given to the player (decision 0138).
            if (s.Blushgrove.State is { } grove) GroveJson.Write(w, grove);
            if (s.Tavern.State is { } tavern) TavernJson.Write(w, tavern);
            if (s.Dare.State is { } dare) DareJson.Write(w, dare);
            if (s.Company.With is { } friend) FriendJson.Write(w, friend);
            if (s.Giving.All.Count > 0) GroveJson.WriteGiven(w, s.Giving.All);
            // What people have asked for, one thing after another (decision 0156).
            ErrandsJson.Write(w, s.Errands);
            AnglingJson.Write(w, s.Angling);
            HerbalJson.Write(w, s.Herbal);
            ShoreJson.Write(w, s.Shore);
            ChestsJson.Write(w, s.Chests);
            RestJson.Write(w, s.Rest, s.Packs);
            TrinketsJson.Write(w, s.Trinkets);
            KitJson.Write(w, s.Kit);
            SitesJson.Write(w, s.Sites);
            HermitJson.Write(w, s.Hermit.State);
            CampsJson.Write(w, s.Camps);
            GulpJson.Write(w, s.Gulps.State);
            WatchersJson.Write(w, s.Watchers);
            ChimesJson.Write(w, s.Chimes.State);
            VigilsJson.Write(w, s.Vigils.All);
            YesterdayJson.Write(w, s.Yesterdays.All);
            DrownedJson.Write(w, s.Drowned.All);
            OldShellJson.Write(w, s.OldShells.All);
            RidingJson.Write(w, s.Riding);
            // The places on the player's map and their own marks (decision 0155); the tiles are in map.bin.
            ChartJson.Write(w, s.Chart);
            // The openings' stirs of fresh luck: not what decides what comes next (the random state is), but what
            // plays a session again.
            w.WriteStartArray("stirs");
            foreach (Stir stir in stirs ?? [])
            {
                w.WriteStartObject();
                w.WriteNumber("save", stir.Save);
                w.WriteNumber("tick", stir.Tick);
                w.WriteNumber("stir", stir.Value);
                w.WriteEndObject();
            }
            w.WriteEndArray();
            w.WriteEndObject();
        }
        return stream.ToArray();
    }

    /// <summary>
    /// Reads world.json's bytes. It throws InvalidDataException if they are not a JSON object or do not say,
    /// as whole numbers, their format, the generation the world was begun with (begunWith), which world (seed)
    /// and which save (save) they are; AnotherVersionException if another version of the game wrote them or
    /// began the world. Anything else wrong is noted and given its default. Its plan is made from the game's tables,
    /// or, for a test, from tables of its own: a world played by other tables is another game.
    /// </summary>
    public static SavedWorld Read(byte[] bytes, WorldTables? tables = null)
    {
        var notes = new JsonNotes();
        JsonFields f = JsonFields.Parse(bytes, notes, "world");
        // Which version of the game it is comes first: a world opens only in the version that began it.
        int format = f.Required("format");
        if (format != Format)
            throw new AnotherVersionException(format > Format, $"world.json is of format {format}, and this version of the game reads only {Format}");
        int begunWith = f.Required("begunWith");
        if (begunWith != Plan.GenVersion)
            throw new AnotherVersionException(begunWith > Plan.GenVersion, $"the world was begun with generation {begunWith}, and this version of the game makes generation {Plan.GenVersion}");
        f.OnlyKnown("chart", "shore", "chests", "rest", "packs", "trinkets", "kit", "sites", "hermit", "camps", "gulp", "watchers", "chimes", "vigils", "yesterday", "drowned", "oldShells", "errands", "angling", "flowers", "format", "save", "seed", "begunWith", "begun", "clock", "tick", "passing", "random", "nextMob", "nextDrop", "nextShot", "loaded", "player", "mobs", "drops", "tavern", "dare", "friend", "waking", "starwell", "keepers", "grove", "given", "stirs");
        // Which world it is, and which save, it cannot do without: a file that does not say both is taken for
        // unreadable, and the copy kept before it is read, rather than open another world or trust no region.
        int seed = f.Required("seed"), save = f.Required("save");
        if (save < 0) throw new InvalidDataException($"world.save is {save}, and a save's number is never below 0");

        var loaded = new List<(int, int)>();
        foreach (JsonFields c in f.List("loaded"))
        {
            c.OnlyKnown("x", "y");
            if (c.Has("x") && c.Has("y")) loaded.Add((c.Whole("x", 0), c.Whole("y", 0)));
            else notes.Lost($"{c.Where} did not say where the chunk was");
        }

        var stirs = new List<Stir>();
        foreach (JsonFields st in f.List("stirs"))
        {
            st.OnlyKnown("save", "tick", "stir");
            if (st.Has("stir")) stirs.Add(new Stir(Math.Max(0, st.Whole("save", 0)), Math.Max(0, st.Long("tick", 0)), st.Bits("stir", 0)));
            else notes.Lost($"{st.Where} did not say the stir");
        }
        if (stirs.Count > StirsKept) stirs.RemoveRange(0, stirs.Count - StirsKept);

        int nextMob = Math.Max(1, f.Whole("nextMob", 1)), nextDrop = Math.Max(1, f.Whole("nextDrop", 1));
        // A thing with no number of its own is given one past every number given out.
        var mobs = new List<Mob>();
        foreach (JsonFields m in f.List("mobs"))
            if (ThingsJson.ReadMob(m, () => nextMob++) is { } mob) mobs.Add(mob);
        var drops = new List<Drop>();
        foreach (JsonFields d in f.List("drops"))
            if (ThingsJson.ReadDrop(d, () => nextDrop++) is { } drop) drops.Add(drop);
        if (mobs.Count > 0) nextMob = Math.Max(nextMob, mobs.Max(m => m.Id) + 1);
        if (drops.Count > 0) nextDrop = Math.Max(nextDrop, drops.Max(d => d.Id) + 1);

        // The world's plan comes from its seed. A player who does not say where they wake, wakes where a new
        // player of this world would.
        var plan = new Plan(seed, tables);
        (PlayerState player, (double X, double Y) wake) = ThingsJson.ReadPlayer(f.Object("player"),
            ((plan.Start.X + 0.5) * World.TS, (plan.Start.Y + 0.5) * World.TS));
        return new SavedWorld
        {
            Plan = plan, Save = save, Seed = seed, BegunWith = begunWith,
            Begun = f.Text("begun", ""), Clock = Math.Max(0, f.Number("clock", 0)), Tick = Math.Max(0, f.Long("tick", 0)),
            Passing = Math.Clamp(f.Number("passing", 0), 0, Commands.MostPassing),
            Random = f.Bits("random", 0), NextMob = nextMob, NextDrop = nextDrop, NextShot = Math.Max(1, f.Whole("nextShot", 1)),
            Loaded = loaded, Player = player, Wake = wake, Mobs = mobs, Drops = drops, Waking = f.Has("waking") ? WakingJson.Read(f.Object("waking")) : null,
            Starwell = f.Has("starwell") ? StarwellJson.Read(f.Object("starwell")) : null, Keepers = f.Has("keepers") ? KeepersJson.Read(f.Object("keepers")) : null,
            Errands = f.Has("errands") ? ErrandsJson.Read(f) : [], Angling = f.Has("angling") ? AnglingJson.Read(f.Object("angling")) : SavedAngling.None, Flowers = f.Has("flowers") ? HerbalJson.Read(f) : [],
            Chart = f.Has("chart") ? ChartJson.Read(f.Object("chart")) : ([], [], []), Shore = f.Has("shore") ? ShoreJson.Read(f.Object("shore")) : ShoreKept.None,
            Chests = f.Has("chests") ? ChestsJson.Read(f.Object("chests")) : ChestsKept.None,
            Rest = f.Has("rest") ? RestJson.Read(f.Object("rest")) : RestKept.None, Packs = f.Has("packs") ? RestJson.ReadPacks(f) : [],
            Trinkets = f.Has("trinkets") ? TrinketsJson.Read(f.Object("trinkets")) : TrinketsKept.None,
            Kit = f.Has("kit") ? KitJson.Read(f.Object("kit")) : null,
            Camps = f.Has("camps") ? CampsJson.Read(f.Object("camps")) : CampsKept.None,
            OldShells = f.Has("oldShells") ? OldShellJson.Read(f) : [],
            Drowned = f.Has("drowned") ? DrownedJson.Read(f) : [],
            Yesterdays = f.Has("yesterday") ? YesterdayJson.Read(f) : [],
            Vigils = f.Has("vigils") ? VigilsJson.Read(f) : [],
            Chimes = f.Has("chimes") ? ChimesJson.Read(f.Object("chimes")) : null,
            Watchers = f.Has("watchers") ? WatchersJson.Read(f.Object("watchers")) : ([], 0, 1),
            Gulp = f.Has("gulp") ? GulpJson.Read(f.Object("gulp")) : null,
            Hermit = f.Has("hermit") ? HermitJson.Read(f.Object("hermit")) : null,
            Sites = f.Has("sites") ? SitesJson.Read(f.Object("sites")) : SitesKept.None,
            Riding = f.Has("ride") ? RidingJson.Read(f.Object("ride")) : RidingKept.None,
            Grove = f.Has("grove") ? GroveJson.Read(f.Object("grove")) : null, Tavern = f.Has("tavern") ? TavernJson.Read(f.Object("tavern")) : null, Dare = f.Has("dare") ? DareJson.Read(f.Object("dare")) : null, Friend = f.Has("friend") ? FriendJson.Read(f.Object("friend")) : null, Given = f.Has("given") ? GroveJson.ReadGiven(f) : [], Stirs = stirs, Notes = notes,
        };
    }
}
