// The world's tables resolved for generation (decision 0046): every name a biome or a zone gives is looked up once,
// when a plan is made, and a name that is not answered is refused with a sentence. Each rule's salt is worked out
// here: the table's own if it gives one, else the hash of its role name ("mossdeep.open", "hollows.loose.roots"),
// so that no two rules share one. The passes read only what this holds. A biome's light and its native creature, what
// a structure's 'L' and 'C' are laid as, are resolved here and nowhere else; so is how it is felt (decision 0060),
// which the simulation reads.
//
// The zones are taken in the order of the table: the first begins at the centre and is the first area, whose
// chambers and passages the plan lays out, out to Plan.Radius; each other begins where the one before ends, and
// only the last may go on without end. Every zone has a biome, and every biome a zone.

using Engine;
using Game.Content;

namespace Game.Gen;

public sealed class BiomeRules
{
    public IReadOnlyList<ZoneRule> Zones { get; }
    public IReadOnlyList<BiomeRule> Biomes { get; }

    /// <summary>Every salt a rule of the tables draws with, by its role name, with the octaves of noise drawn with it.</summary>
    public IReadOnlyList<(string Role, int Salt, int Octaves)> Salts { get; }

    public BiomeRules(WorldTables tables)
    {
        var salts = new List<(string, int, int)>();
        var zones = new List<ZoneRule>();
        var biomes = new List<BiomeRule>();
        var names = new HashSet<string>();
        foreach (BiomeKind kind in tables.Biomes)
            if (!names.Add(kind.Name)) throw Refused($"Two biomes are named '{kind.Name}'.");

        int inner = 0;
        for (int z = 0; z < tables.Zones.Count; z++)
        {
            Zone zone = tables.Zones[z];
            if (z == 0 && zone.Outer != Plan.Radius) throw Refused($"The first zone, '{zone.Name}', is the first area: it ends at {Plan.Radius} tiles, not {zone.Outer}.");
            if (zone.Outer <= inner) throw Refused($"The zone '{zone.Name}' ends at {zone.Outer} tiles, which is not past where it begins ({inner}).");
            if (z > 0 && tables.Zones[z - 1].Outer == Zone.Endless) throw Refused($"The zone '{zone.Name}' comes after one without end.");
            if (zone.Rounds < 1 || zone.Closing < 0) throw Refused($"The zone '{zone.Name}' goes round at least once, and closes in no fewer than 0 tiles.");
            int[] own = [.. Enumerable.Range(0, tables.Biomes.Count).Where(b => tables.Biomes[b].Zone == zone.Name)];
            if (own.Length == 0) throw Refused($"No biome fills the zone '{zone.Name}'.");
            Field? ways = null;
            if (zone.Ways is { } rule)
            {
                if (rule.Scale <= 0 || rule.Octaves < 1) throw Refused($"The ways of the zone '{zone.Name}' have a scale over 0 and at least one octave.");
                int salt = rule.Salt ?? Hash.Text($"{zone.Name}.ways");
                salts.Add(($"{zone.Name}.ways", salt, rule.Octaves));
                ways = new Field(rule.Scale, rule.Octaves, rule.Threshold, salt, rule.Ridged);
            }
            zones.Add(new ZoneRule(zone, inner, zone.Outer, zone.Closing, zone.Rounds, own, [.. own.Select(b => tables.Biomes[b].Share)], ways));
            inner = zone.Outer;
        }
        if (zones.Count == 0 || !zones[^1].Endless) throw Refused("The last zone goes on without end.");

        foreach (BiomeKind kind in tables.Biomes)
        {
            int zone = zones.FindIndex(z => z.Kind.Name == kind.Zone);
            if (zone < 0) throw Refused($"The biome '{kind.Name}' is in the zone '{kind.Zone}', which the world's shape does not have.");
            if (kind.Share < 1) throw Refused($"The biome '{kind.Name}' has a share of at least 1.");
            var roles = new HashSet<string>();
            Field? Resolve(NoiseRule? rule, string role)
            {
                if (rule == null) return null;
                if (rule.Scale <= 0 || rule.Octaves < 1) throw Refused($"The {role} of the biome '{kind.Name}' has a scale over 0 and at least one octave.");
                int salt = SaltOf(rule.Salt, kind.Name, role, roles);
                salts.Add(($"{kind.Name}.{role}", salt, rule.Octaves));
                return new Field(rule.Scale, rule.Octaves, rule.Threshold, salt, rule.Ridged);
            }

            ushort wall = Tile(kind.Wall, TileLayer.Wall, kind.Name, "wall");
            ushort seamWall = 0;
            if ((kind.SeamWall.Length > 0) != (kind.Seam != null)) throw Refused($"The biome '{kind.Name}' names a seam's wall and its rule together, or neither.");
            if (kind.Seam != null) seamWall = Tile(kind.SeamWall, TileLayer.Wall, kind.Name, "seam's wall");
            ushort patch = 0;
            if ((kind.PatchGround.Length > 0) != (kind.Patch != null)) throw Refused($"The biome '{kind.Name}' names a patch's ground and its rule together, or neither.");
            if (kind.Patch != null) patch = Tile(kind.PatchGround, TileLayer.Ground, kind.Name, "patch's ground");

            var loose = new List<Litter>();
            foreach (LooseRule rule in kind.Loose)
            {
                ushort obj = Tile(rule.Object, TileLayer.Object, kind.Name, "loose object");
                ushort ground = rule.Ground.Length == 0 ? Tiles.None : Tile(rule.Ground, TileLayer.Ground, kind.Name, "loose object's ground");
                if ((rule.Where == LooseWhere.Beside) != (rule.Beside.Length > 0)) throw Refused($"A loose rule of the biome '{kind.Name}' names the wall it lies beside exactly when it lies beside one.");
                ushort beside = rule.Where == LooseWhere.Beside ? Tile(rule.Beside, TileLayer.Wall, kind.Name, "loose object's wall") : Tiles.None;
                if (rule.OneIn < 1) throw Refused($"A loose rule of the biome '{kind.Name}' lies one in at least 1.");
                int salt = SaltOf(rule.Salt, kind.Name, $"loose.{rule.Object}", roles);
                salts.Add(($"{kind.Name}.loose.{rule.Object}", salt, 1));
                loose.Add(new Litter(obj, ground, rule.Where, beside, rule.OneIn, salt));
            }
            var life = new List<Living>();
            foreach (LifeRule rule in kind.Life)
            {
                if (Creatures.Named(rule.Creature) is not { } creature) throw Refused($"The biome '{kind.Name}' names the creature '{rule.Creature}', which there is none of.");
                if (rule.OneIn < 1) throw Refused($"A life rule of the biome '{kind.Name}' lives one in at least 1.");
                int salt = SaltOf(rule.Salt, kind.Name, $"life.{rule.Creature}", roles);
                salts.Add(($"{kind.Name}.life.{rule.Creature}", salt, 1));
                life.Add(new Living(creature.Id, rule.OneIn, salt));
            }

            if (kind.Hollows is { } hollows)
            {
                if (zone == 0 || kind.Open == null) throw Refused($"The biome '{kind.Name}' has hollows, which only a biome with open ground past the first area may have.");
                if (hollows.Count < 0 || hollows.Smallest < 1 || hollows.Largest < hollows.Smallest || hollows.Largest > Plots.Size / 4 || hollows.PatchOneIn < 0)
                    throw Refused($"The hollows of the biome '{kind.Name}' are at least none, and from 1 tile across to no more than {Plots.Size / 4}, the smallest first.");
            }

            Feeling? felt = null;
            if (kind.Felt is { } feltRule)
            {
                var feltTiles = new List<ushort>();
                var weights = new List<int>();
                foreach ((string name, int weight) in feltRule.Counts)
                {
                    if (Tiles.Named(name) is not { } counted || counted.Id == Tiles.None) throw Refused($"The biome '{kind.Name}' is felt from '{name}', which is no tile.");
                    if (feltTiles.Contains(counted.Id)) throw Refused($"The biome '{kind.Name}' is felt from '{name}' twice.");
                    if (weight < 1) throw Refused($"The biome '{kind.Name}' is felt from '{name}' with a weight of at least 1, not {weight}.");
                    feltTiles.Add(counted.Id);
                    weights.Add(weight);
                }
                if (feltTiles.Count == 0) throw Refused($"The biome '{kind.Name}' is felt from at least one tile.");
                if (feltRule.AtLeast < 1) throw Refused($"The biome '{kind.Name}' is felt at a score of at least 1, not {feltRule.AtLeast}.");
                felt = new Feeling([.. feltTiles], [.. weights], feltRule.AtLeast, feltRule.Rank, feltRule.Over);
            }

            biomes.Add(new BiomeRule
            {
                Kind = kind, Zone = zone,
                Wall = wall, WallGround = UnderOf(wall, kind.Name),
                SeamWall = seamWall, SeamGround = seamWall == 0 ? Tiles.None : UnderOf(seamWall, kind.Name), Seam = Resolve(kind.Seam, "seam"),
                Ground = Tile(kind.Ground, TileLayer.Ground, kind.Name, "ground"), PatchGround = patch, Patch = Resolve(kind.Patch, "patch"),
                Open = Resolve(kind.Open, "open"), Pits = Resolve(kind.Pits, "pits"),
                Loose = [.. loose], Life = [.. life], Hollows = kind.Hollows,
                Light = loose.FirstOrDefault(l => Tiles.Of(l.Object).Light != null)?.Object ?? Tiles.Torch,
                // A biome's native creature is the one its first life rule puts there (interim, decision 0049): the one
                // place a structure's 'C' is resolved to a creature, which milestone 14 changes here.
                Native = life.Count > 0 ? life[0].Creature : (ushort)0,
                Felt = felt,
            });
        }
        Zones = zones;
        Biomes = biomes;
        Salts = salts;
    }

    /// <summary>The place in the tables of the biome of this name, or -1 if there is none.</summary>
    public int IndexOf(string name)
    {
        for (int i = 0; i < Biomes.Count; i++)
            if (Biomes[i].Kind.Name == name) return i;
        return -1;
    }

    // The salt a rule gives, or the hash of its role name; a second rule of one role in a biome takes ".2", and so on.
    static int SaltOf(int? given, string biome, string role, HashSet<string> roles)
    {
        string name = role;
        for (int n = 2; !roles.Add(name); n++) name = $"{role}.{n}";
        return given ?? Hash.Text($"{biome}.{name}");
    }

    // A tile named by a rule: it must be there, and of the layer the rule puts it in.
    static ushort Tile(string name, TileLayer layer, string biome, string what)
    {
        if (Tiles.Named(name) is not { } kind) throw Refused($"The {what} of the biome '{biome}' is '{name}', which is no tile.");
        if (kind.Layer != layer) throw Refused($"The {what} of the biome '{biome}' is '{name}', which is not of the {layer.ToString().ToLowerInvariant()} layer.");
        return kind.Id;
    }

    // The ground under a wall: that wall's own (TileKind.Under).
    static ushort UnderOf(ushort wall, string biome)
    {
        TileKind kind = Tiles.Of(wall);
        return Tile(kind.Under, TileLayer.Ground, biome, $"ground under '{kind.Name}'");
    }

    static InvalidOperationException Refused(string sentence) => new($"The world's tables will not do: {sentence}");
}
