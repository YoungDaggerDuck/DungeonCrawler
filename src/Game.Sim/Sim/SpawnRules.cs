// The spawn table, resolved once as the session is made (decision 0062): every name a line gives looked up (the
// creature, the felt biome, the grounds, the wall beside, the structure kind), and anything that will not do refused
// with a sentence, as the world's tables are (Game.Gen's BiomeRules). The director reads only what this holds.
//
// Refused: a name not answered; a group whose least is above its most, or whose most is above Spawning.GroupMostOf;
// a roll, a cap or a crowd under 1; a creature wider than a tile (the director checks a place as one tile); a line of a
// place (its biome a biome of places) that names no ground, since its grounds are what the director aims at (decision
// 0074); a line with a most at a place (PlaceMost) whose biome names no structure, whose breadth is the reach it counts
// over (review 2); and any light whose lit reach is a chunk or more, since the simulation's light reads only the 3 × 3 chunks
// round a tile (Census.Lit, decision 0061).

using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Game.Sim;

public sealed class SpawnRules
{
    /// <summary>The lines, in the order of the table: the order the director takes them in.</summary>
    public IReadOnlyList<SpawnLine> All { get; }

    public SpawnRules(WorldTables tables, BiomeRules biomes)
    {
        RefuseLightsPastAChunk(Tiles.All);
        var all = new List<SpawnLine>();
        foreach (SpawnRule rule in tables.Spawns)
        {
            string line = $"The line of '{rule.Creature}' in '{(rule.Biome.Length == 0 ? "any biome" : rule.Biome)}'";
            if (Creatures.Named(rule.Creature) is not { } creature || creature.Id == Creatures.None) throw Refused($"{line} names a creature there is none of.");
            RefuseWiderThanATile(creature);
            (ushort with, ushort last) = (Creatures.None, Creatures.None);
            if (rule.With.Length > 0)
            {
                if (Creatures.Named(rule.With) is not { } along || along.Critter != creature.Critter) throw Refused($"{line} brings '{rule.With}' along, which is no creature of its own sort.");
                RefuseWiderThanATile(along);
                if (rule.WithLeast < 1 || rule.WithLeast > rule.WithMost || rule.WithMost + rule.GroupMost > Spawning.GroupMostOf) throw Refused($"{line} brings from {rule.WithLeast} to {rule.WithMost} along, the least first, and {Spawning.GroupMostOf} with its own at the most.");
                with = along.Id;
                if (rule.Last.Length > 0) last = Creatures.Named(rule.Last) is { } end && end.Critter == creature.Critter ? end.Id : throw Refused($"{line} has '{rule.Last}' for the last of them, which is no creature of its own sort.");
            }
            int biome = -1;
            if (rule.Biome.Length > 0 && (biome = biomes.IndexOf(rule.Biome)) < 0) throw Refused($"{line} names a biome there is none of.");
            var on = new List<ushort>();
            foreach (string ground in rule.On)
            {
                if (Tiles.Named(ground) is not { Layer: TileLayer.Ground } kind || kind.Id == Tiles.None) throw Refused($"{line} stands on '{ground}', which is no ground.");
                on.Add(kind.Id);
            }
            ushort beside = Tiles.None;
            if (rule.Beside.Length > 0)
            {
                if (Tiles.Named(rule.Beside) is not { Layer: TileLayer.Wall } wall) throw Refused($"{line} comes beside '{rule.Beside}', which is no wall.");
                beside = wall.Id;
            }
            int structure = -1;
            if (rule.Structure.Length > 0)
            {
                for (int i = 0; i < tables.Structures.Count && structure < 0; i++)
                    if (tables.Structures[i].Name == rule.Structure) structure = i;
                if (structure < 0) throw Refused($"{line} comes inside '{rule.Structure}', which is no structure.");
            }
            if (rule.GroupLeast < 1 || rule.GroupLeast > rule.GroupMost || rule.GroupMost > Spawning.GroupMostOf)
                throw Refused($"{line} comes in groups of 1 to {Spawning.GroupMostOf}, the least first, not {rule.GroupLeast} to {rule.GroupMost}.");
            if (rule.OneIn < 1 || rule.Cap < 1 || rule.Crowd < 1) throw Refused($"{line} comes one in at least 1, with a cap and a crowd of at least 1.");
            if (rule.PlaceMost < 0 || rule.PlaceMost > rule.Cap) throw Refused($"{line} keeps at most 0 (no bound) to its cap of its kind round a place, not {rule.PlaceMost}.");
            if (rule.Beyond < 0 || rule.Inside < 0 || (rule.Inside > 0 && rule.Inside < rule.Beyond)) throw Refused($"{line} comes beyond and inside distances from the centre that leave room.");
            if (!double.IsFinite(rule.After) || rule.After < 0) throw Refused($"{line} comes after a time of play that is not under 0.");
            bool ofPlace = biome >= 0 && biomes.Biomes[biome].OfPlaces;
            if (ofPlace && on.Count == 0) throw Refused($"{line} is a line of a place and names the grounds it stands on: they are what the director aims at.");
            int placeReach = 0;
            if (rule.PlaceMost > 0)
            {
                StructureKind? place = tables.Structures.FirstOrDefault(k => k.Name == rule.Biome);
                if (place == null) throw Refused($"{line} keeps at most {rule.PlaceMost} of its kind at a place, and its biome names no structure whose breadth is the place's.");
                placeReach = StructureRules.Across(place);
            }
            all.Add(new SpawnLine
            {
                Rule = rule, Creature = creature.Id, With = with, Last = last, Biome = biome, On = [.. on], Beside = beside, Structure = structure, Small = creature.Small, Golden = creature.Golden.Length == 0 ? Creatures.None : Creatures.Named(creature.Golden)?.Id ?? throw Refused($"{line} brings a creature that is golden as '{creature.Golden}', which is no creature."), Critter = creature.Critter, OfPlace = ofPlace,
                PlaceReach = placeReach,
            });
        }
        All = all;
    }

    /// <summary>Refuses, with a sentence, any light of these tiles whose lit reach is a chunk or more.</summary>
    public static void RefuseLightsPastAChunk(IEnumerable<TileKind> tiles)
    {
        foreach (TileKind tile in tiles)
            if (tile.Light is { } light && light.Reach * LightKind.LitShare >= Chunk.Size)
                throw Refused(string.Create(System.Globalization.CultureInfo.InvariantCulture,
                    $"The light of '{tile.Name}' lights {light.Reach * LightKind.LitShare:0.#} tiles, and a light may light less than a chunk ({Chunk.Size})."));
    }

    /// <summary>Refuses, with a sentence, a creature wider than a tile: the director checks a place as one tile.</summary>
    public static void RefuseWiderThanATile(CreatureKind creature)
    {
        if (creature.Radius > 0.5) throw Refused($"The creature '{creature.Name}' is wider than a tile, and the director places a creature on one tile.");
    }

    static InvalidOperationException Refused(string sentence) => new($"The spawn table will not do: {sentence}");
}
