// The spawn table (decision 0062): every name a line gives is answered, and a table that will not do is refused, as
// the session is made, with a sentence that says what is wrong. A line of a place names its grounds (decision 0074).

using Engine.Graphics;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;

namespace Tests.Game;

public static class SpawnTableTests
{
    [Test]
    public static void EveryNameInTheSpawnTableIsAnswered()
    {
        var biomes = new BiomeRules(WorldTables.Game);
        var rules = new SpawnRules(WorldTables.Game, biomes);
        Check.Equal(Spawns.All.Length, rules.All.Count, "Every line of the spawn table is resolved.");
        for (int i = 0; i < Spawns.All.Length; i++)
        {
            SpawnRule rule = Spawns.All[i];
            SpawnLine line = rules.All[i];
            Check.Equal(rule.Creature, Creatures.Of(line.Creature).Name, $"Line {i} brings the creature it names.");
            Check.Equal(rule.Biome, line.Biome < 0 ? "" : biomes.Biomes[line.Biome].Kind.Name, $"Line {i} comes in the biome it names.");
            Check.That(line.On.Select(t => Tiles.Of(t).Name).SequenceEqual(rule.On), $"Line {i} stands on the grounds it names.");
        }
        string[] lands = [.. rules.All.Where(l => !l.OfPlace).Select(l => l.Biome < 0 ? "" : biomes.Biomes[l.Biome].Kind.Name).Distinct()];
        foreach (string land in new[] { "hollows", "mossdeep", "cinderways", "strand" }) Check.That(lands.Contains(land), $"There is a line for what comes in the {land}.");
        string[] places = ["meadow", "grove", "pond", "skywell", "forest", "blushgrove", "silverlea", "warmwater"];
        foreach (string place in places)
        {
            // (What comes to a place and is no critter, the petal slime and the living plants, has a purse and a cap as the others have: decisions 0114 and 0266.)
            SpawnLine[] of = [.. rules.All.Where(l => l.Biome == biomes.IndexOf(place) && l.Critter && !l.Small)]; // (insects have a round and a purse of their own: decision 0270)
            Check.That(of.Length >= 1 && of.All(l => l.OfPlace && l.Critter && l.On.Length > 0), $"The {place} has a line or more, each of a place, bringing a critter on grounds it names.");
            Check.Equal(SpawnLight.Any, of[0].Light, $"The {place}'s critters may come on a lit tile: a place under the sky is lit all over.");
            Check.That(of[0].After >= 120, $"The {place}'s critters keep the two minutes of calm.");
            Check.Equal(Spawning.MostCritters, of[0].Cap, $"The {place}'s cap is the critters' whole purse, so no other place's critters shut its line.");
        }
        foreach (SpawnLine l in rules.All)
            Check.That(l.OfPlace == (places.Contains(l.Rule.Biome) || l.Rule.Biome is "slate-hollows" or "deeprock-hollows" or "temple" or "white-marble" or "rose-marble" or "navy-marble") && l.Critter == Creatures.Of(l.Creature).Critter,
                $"Only the lines of places are of places, and a line is a critter's where its creature is one ({l.Rule.Creature} in '{l.Rule.Biome}').");
    }

    [Test]
    public static void ASpawnTableThatWillNotDoIsRefusedWithASentence()
    {
        SpawnRule good = new() { Creature = "mossback", Biome = "mossdeep", On = ["loam"], OneIn = 10, Cap = 2 };
        var biomes = new BiomeRules(WorldTables.Game);
        _ = new SpawnRules(WorldTables.Game with { Spawns = [good] }, biomes);

        void Refused(SpawnRule rule, string says)
        {
            string? sentence = null;
            try { _ = new SpawnRules(WorldTables.Game with { Spawns = [good, rule] }, biomes); }
            catch (InvalidOperationException e) { sentence = e.Message; }
            Check.That(sentence != null && sentence.StartsWith("The spawn table will not do: ", StringComparison.Ordinal) && sentence.Contains(says, StringComparison.Ordinal),
                $"A line that {says} is refused with a sentence: {sentence ?? "(none)"}");
        }
        Refused(good with { Creature = "dragon" }, "names a creature there is none of");
        Refused(good with { Creature = "none" }, "names a creature there is none of");
        Refused(good with { Biome = "swamp" }, "names a biome there is none of");
        Refused(good with { On = ["loam", "cheese"] }, "stands on 'cheese', which is no ground");
        Refused(good with { On = ["mossrock-wall"] }, "stands on 'mossrock-wall', which is no ground");
        Refused(good with { Beside = "loam" }, "comes beside 'loam', which is no wall");
        Refused(good with { Structure = "castle" }, "comes inside 'castle', which is no structure");
        Refused(good with { GroupLeast = 3, GroupMost = 2 }, "comes in groups of 1 to 8");
        Refused(good with { GroupLeast = 0 }, "comes in groups of 1 to 8");
        Refused(good with { GroupMost = Spawning.GroupMostOf + 1 }, "comes in groups of 1 to 8");
        Refused(good with { OneIn = 0 }, "comes one in at least 1");
        Refused(good with { Cap = 0 }, "with a cap and a crowd of at least 1");
        Refused(good with { Crowd = 0 }, "with a cap and a crowd of at least 1");
        Refused(good with { Beyond = 50, Inside = 40 }, "that leave room");
        Refused(good with { After = -1 }, "time of play");
        Refused(new() { Creature = "motewing", Biome = "meadow", OneIn = 2, Cap = 12 }, "is a line of a place and names the grounds it stands on");
        _ = new SpawnRules(WorldTables.Game with { Spawns = [good, new() { Creature = "motewing", Biome = "meadow", On = ["sky-grass"], OneIn = 2, Cap = 12 }] }, biomes);

        // A creature wider than a tile, and a light that lights a chunk or more, are refused too.
        string? wide = null;
        try { SpawnRules.RefuseWiderThanATile(new CreatureKind { Id = 99, Name = "boulder", Title = "Boulder", Radius = 0.75 }); }
        catch (InvalidOperationException e) { wide = e.Message; }
        Check.Equal("The spawn table will not do: The creature 'boulder' is wider than a tile, and the director places a creature on one tile.", wide,
            "A creature wider than a tile is refused.");
        // (But for the queen of the petal slimes, whom nobody places: she comes when she is called.)
        foreach (CreatureKind kind in Creatures.All)
            if (kind.Id != Creatures.PetalQueen) SpawnRules.RefuseWiderThanATile(kind);
        string? far = null;
        try { SpawnRules.RefuseLightsPastAChunk([new TileKind { Id = 99, Name = "sun", Title = "Sun", Layer = TileLayer.Object, Light = new LightKind(30, new Rgba(255, 255, 255)) }]); }
        catch (InvalidOperationException e) { far = e.Message; }
        Check.Equal("The spawn table will not do: The light of 'sun' lights 18 tiles, and a light may light less than a chunk (16).", far,
            "A light whose lit reach is a chunk or more is refused: the simulation's light reads the 3 × 3 chunks round a tile.");
        SpawnRules.RefuseLightsPastAChunk(Tiles.All);
    }
}
