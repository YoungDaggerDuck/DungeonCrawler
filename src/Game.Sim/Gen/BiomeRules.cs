// The world's tables resolved for generation (decision 0046): every name a biome or a zone gives is looked up once,
// when a plan is made, and a name that is not answered is refused with a sentence. Each rule's salt is worked out
// here: the table's own if it gives one, else the hash of its role name ("mossdeep.open", "hollows.loose.roots"),
// so that no two rules share one. The passes read only what this holds. A biome's light and its native creature, what
// a structure's 'L' and 'C' are laid as, are resolved here and nowhere else; so is how it is felt (decision 0060),
// which the simulation reads.
//
// The zones are taken in the order of the table: the first begins at the centre and is the first area, whose
// chambers and passages the plan lays out, out to Plan.Radius; each other begins where the one before ends, and
// only the last may go on without end. Every zone has a biome, and every biome a zone but a biome of places (decision
// 0073), of no zone, which is felt and never on the map: it has a felt line gated by the ground underfoot and no rule
// of generation at all.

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
        var vales = new Dictionary<string, ValeRule>();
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
            // An island (decision 0160): its lands are its biomes with rock; its beach and its sea are named by its shape.
            int[] lands = [], landShares = [], far = [], isles = [], isleShallows = [], isleStrands = [];
            (int Beach, int Shallows, int Shelf)[] farShores = [];
            int strand = -1;
            ushort coast = Tiles.None;
            (int, double)[] sea = [];
            int[] flat = [.. own.Where(b => tables.Biomes[b].Flat)];
            if (zone.Island is { } island)
            {
                if (zone.Outer != Zone.Endless) throw Refused($"The zone '{zone.Name}' is an island and its sea: it goes on without end.");
                int Flat(string name, string what)
                {
                    int b = Array.FindIndex(flat, f => tables.Biomes[f].Name == name);
                    return b < 0 ? throw Refused($"The island of the zone '{zone.Name}' names '{name}' as {what}, which is no biome of it with no rock.") : flat[b];
                }
                // Its far lands and its isles are named by its shape too (decisions 0271 and 0272): every other biome of it with rock shares the rest.
                int Land(string name, string what)
                {
                    int b = Array.FindIndex(own, o => !tables.Biomes[o].Flat && tables.Biomes[o].Name == name);
                    return b < 0 ? throw Refused($"The island of the zone '{zone.Name}' names '{name}' as {what}, which is no biome of it with rock.") : own[b];
                }
                far = [.. island.Far.Select(f => Land(f.Biome, "a far land"))];
                isles = [.. island.Isles.Select(i => Land(i.Biome, "an isle"))];
                if (far.Concat(isles).Distinct().Count() != far.Length + isles.Length) throw Refused($"Each far land and each isle of the zone '{zone.Name}' is a biome of its own.");
                if (island.Far.Any(f => f.Share <= 0) || island.Far.Sum(f => f.Share) > 0.6 || island.FarFrom < island.HomeLand + 64 || island.FarApart < 96) throw Refused($"The far lands of the zone '{zone.Name}' are each more than nothing of the island and all of them no more than six tenths, past its sure land round home, and 96 tiles apart or more.");
                if (island.Isles.Any(i => i.Across < 120 || i.Count < 1 || i.Off < 60 || i.Beach < 0)) throw Refused($"The isles of the zone '{zone.Name}' are each at least 120 tiles across, with 60 of sea round them or more.");
                lands = [.. own.Where(b => !tables.Biomes[b].Flat && !far.Contains(b) && !isles.Contains(b))];
                if (lands.Length == 0) throw Refused($"The island of the zone '{zone.Name}' has at least one land: a biome with rock.");
                landShares = [.. lands.Select(b => tables.Biomes[b].Share)];
                strand = Flat(island.Strand, "its beach");
                sea = [.. island.Sea.Select(k => (Flat(k.Biome, "a kind of its sea"), k.To))];
                if (sea.Length == 0 || sea[^1].Item2 < IslandShape.Endless) throw Refused($"The sea of the zone '{zone.Name}' has at least one kind, and its last goes on without end.");
                for (int k = 1; k < sea.Length; k++)
                    if (sea[k].Item2 <= sea[k - 1].Item2 || sea[k - 1].Item2 <= 0) throw Refused($"The kinds of the sea of the zone '{zone.Name}' end each further from the shore than the one before.");
                isleStrands = [.. island.Isles.Select(i => i.Strand.Length == 0 ? strand : Flat(i.Strand, "an isle's beach"))];
                isleShallows = [.. island.Isles.Select(i => i.Shallows.Length == 0 ? sea[0].Item1 : Flat(i.Shallows, "an isle's shallows"))];
                if (island.Far.Any(f => (f.Shore.Length > 0) != (f.Shallows.Length > 0) || (f.Shore.Length > 0) != (f.Shelf.Length > 0) || f.Shore.Length > 0 && (sea.Length < 2 || f.Meets < 8 || f.ShoreOut < f.Meets)))
                    throw Refused($"A far land of the zone '{zone.Name}' with a shore of its own names its beach, its shallows and its shelf, and keeps farther off sand than it runs into the land beside it.");
                farShores = [.. island.Far.Select(f => f.Shore.Length == 0 ? (-1, -1, -1) : (Flat(f.Shore, "a far land's beach"), Flat(f.Shallows, "its shallows"), Flat(f.Shelf, "its shelf")))];
                if (flat.Any(f => f != strand && !isleShallows.Contains(f) && !isleStrands.Contains(f) && !farShores.Any(s => s.Beach == f || s.Shallows == f || s.Shelf == f) && !sea.Any(k => k.Item1 == f)) || sea.Any(k => k.Item1 == strand) || sea.Select(k => k.Item1).Distinct().Count() != sea.Length)
                    throw Refused($"Every biome with no rock of the zone '{zone.Name}' is its beach or one kind of its sea, each once.");
                if (island.Across < 600 || island.FewestLobes < 0 || island.MostLobes < island.FewestLobes || island.Lands.Scale <= 0 || island.Lands.Octaves < 1 || island.BeltLeast <= 0 || island.BeltMost < island.BeltLeast)
                    throw Refused($"The island of the zone '{zone.Name}' is at least 600 tiles across, with lobes from none up, and a field for its lands.");
                if (island.Rock.Length > 0)
                {
                    if (Tiles.Named(island.Rock) is not { Layer: TileLayer.Wall, Built: false } rock) throw Refused($"The island of the zone '{zone.Name}' names '{island.Rock}' as the rock of its coast, which is no rock.");
                    if (island.RockLeast < 0 || island.RockMost < island.RockLeast || island.RockOut < 0 || island.RockyCloses <= 0) throw Refused($"The rock of the coast of the zone '{zone.Name}' goes in from no tiles up, at the most no less than at the least, and its caves close over more than none.");
                    coast = rock.Id;
                }
            }
            else if (flat.Length > 0) throw Refused($"The biome '{tables.Biomes[flat[0]].Name}' has no rock, which only a biome of an island may be: the zone '{zone.Name}' is none.");
            zones.Add(new ZoneRule(zone, inner, zone.Outer, zone.Closing, zone.Rounds, own, [.. own.Select(b => tables.Biomes[b].Share)], ways) { Lands = lands, LandShares = landShares, Far = far, Isles = isles, IsleShallows = isleShallows, IsleStrands = isleStrands, FarShores = farShores, AnyFarShore = farShores.Any(s => s.Beach >= 0), Strand = strand, Sea = sea, CoastWall = coast, CoastGround = coast == Tiles.None ? Tiles.None : Tiles.Named(Tiles.Of(coast).Under)!.Id });
            inner = zone.Outer;
        }
        if (zones.Count == 0 || !zones[^1].Endless) throw Refused("The last zone goes on without end.");

        foreach (BiomeKind kind in tables.Biomes)
        {
            if (kind.Zone.Length == 0)
            {
                biomes.Add(OfPlaces(kind, tables));
                continue;
            }
            int zone = zones.FindIndex(z => z.Kind.Name == kind.Zone);
            if (zone < 0) throw Refused($"The biome '{kind.Name}' is in the zone '{kind.Zone}', which the world's shape does not have.");
            if (kind.Flat && (kind.Wall.Length > 0 || kind.Ground.Length == 0 || kind.SeamWall.Length > 0 || kind.Seam != null || kind.PatchGround.Length > 0 || kind.Patch != null || kind.Open != null || kind.Pits != null || kind.Hollows != null || kind.Native.Length > 0))
                throw Refused($"The biome '{kind.Name}' has no rock: it names its ground, and what lies loose on it, and nothing else of generation.");
            if (!kind.Flat && (kind.Wall.Length == 0 || kind.Ground.Length == 0)) throw Refused($"The biome '{kind.Name}' of the zone '{kind.Zone}' names its rock and its ground.");
            if (kind.Share < 1) throw Refused($"The biome '{kind.Name}' has a share of at least 1.");
            var roles = new HashSet<string>();
            Field? Resolve(NoiseRule? rule, string role)
            {
                if (rule == null) return null;
                if (rule.Scale <= 0 || rule.Octaves < 1) throw Refused($"The {role} of the biome '{kind.Name}' has a scale over 0 and at least one octave.");
                int salt = SaltOf(rule.Salt, kind.Name, role, roles);
                salts.Add(($"{kind.Name}.{role}", salt, rule.Octaves));
                return new Field(rule.Scale, rule.Octaves, rule.Threshold, salt, rule.Ridged, rule.Turned, rule.Ridges);
            }

            ushort wall = kind.Flat ? Tiles.None : Tile(kind.Wall, TileLayer.Wall, kind.Name, "wall");
            ushort seamWall = 0;
            if ((kind.SeamWall.Length > 0) != (kind.Seam != null)) throw Refused($"The biome '{kind.Name}' names a seam's wall and its rule together, or neither.");
            if (kind.Seam != null) seamWall = Tile(kind.SeamWall, TileLayer.Wall, kind.Name, "seam's wall");
            ushort patch = 0;
            if ((kind.PatchGround.Length > 0) != (kind.Patch != null)) throw Refused($"The biome '{kind.Name}' names a patch's ground and its rule together, or neither.");
            if (kind.Patch != null) patch = Tile(kind.PatchGround, TileLayer.Ground, kind.Name, "patch's ground");

            var grounds = new List<(GroundPatch Kind, Patch Rule)>();
            foreach (GroundPatch more in kind.Grounds)
            {
                if (kind.Flat != more.Past > 0 || more.Within is not 0 and < 12) throw Refused($"The biome '{kind.Name}' has more grounds if it has rock, or some tiles in if it is a beach, and a water of it is cut into pieces of 12 tiles or more.");
                if ((more.Where == null) != (more.Goes.Length > 0)) throw Refused($"The ground '{more.Ground}' of the biome '{kind.Name}' lies by a field of its own, or goes on from a land before it.");
                if (more.Goes.Length > 0)
                {
                    ushort goes = Tile(more.Ground, TileLayer.Ground, kind.Name, "more ground");
                    Patch[] there = [.. biomes.Where(b => b.Kind.Name == more.Goes).SelectMany(b => b.Grounds).Where(g => g.Ground == goes)];
                    if (there.Length == 0 || !kind.Flat) throw Refused($"The ground '{more.Ground}' of the beach '{kind.Name}' goes on from '{more.Goes}', which comes before it and has such a ground.");
                    grounds.AddRange(there.Select(t => (more, t with { Past = more.Past, Thins = more.Thins })));
                    continue;
                }
                Field where = Resolve(more.Where, $"ground.{more.Ground}")!;
                if (more.With.Length > 0)
                {
                    int with = grounds.FindIndex(g => g.Kind.Ground == more.With);
                    if (with < 0) throw Refused($"The ground '{more.Ground}' of the biome '{kind.Name}' lies by the field of '{more.With}', which is none that comes before it.");
                    where = grounds[with].Rule.Where with { Threshold = more.Where!.Threshold };
                }
                grounds.Add((more, new Patch(Tile(more.Ground, TileLayer.Ground, kind.Name, "more ground"), where, more.Under, more.Within, more.Past, more.Thins)));
            }

            Litter[] loose = Litters($"the biome '{kind.Name}'", kind.Name, kind.Loose, roles, salts);
            ushort native = Creatures.None;
            if (kind.Native.Length > 0)
            {
                if (Creatures.Named(kind.Native) is not { } creature || creature.Id == Creatures.None) throw Refused($"The biome '{kind.Name}' names the native creature '{kind.Native}', which there is none of.");
                native = creature.Id;
            }

            if (kind.Hollows is { } hollows)
            {
                if (zone == 0 || kind.Open == null) throw Refused($"The biome '{kind.Name}' has hollows, which only a biome with open ground past the first area may have.");
                if (hollows.Count < 0 || hollows.Smallest < 1 || hollows.Largest < hollows.Smallest || hollows.Largest > Plots.Size / 4 || hollows.PatchOneIn < 0)
                    throw Refused($"The hollows of the biome '{kind.Name}' are at least none, and from 1 tile across to no more than {Plots.Size / 4}, the smallest first.");
            }

            Feeling? felt = kind.Felt is { } feltRule ? Felt(kind, feltRule, tables) : null;

            biomes.Add(new BiomeRule
            {
                Kind = kind, Zone = zone, Flat = kind.Flat,
                Wall = wall, WallGround = kind.Flat ? Tile(kind.Ground, TileLayer.Ground, kind.Name, "ground") : kind.Under.Length > 0 ? Tile(kind.Under, TileLayer.Ground, kind.Name, "ground under its rock") : UnderOf(wall, kind.Name),
                SeamWall = seamWall, SeamGround = seamWall == 0 ? Tiles.None : UnderOf(seamWall, kind.Name), Seam = Resolve(kind.Seam, "seam"),
                Ground = Tile(kind.Ground, TileLayer.Ground, kind.Name, "ground"), PatchGround = patch, Patch = Resolve(kind.Patch, "patch"),
                Open = Resolve(kind.Open, "open"), Breaks = Resolve(kind.Breaks, "breaks"), Pits = Resolve(kind.Pits, "pits"),
                Grounds = [.. grounds.Select(g => g.Rule)],
                Loose = loose, Hollows = kind.Hollows,
                Light = loose.FirstOrDefault(l => Tiles.Of(l.Object).Light != null)?.Object ?? Tiles.Torch,
                // The one place a structure's 'C' is resolved to a creature (decision 0062).
                Native = native,
                Felt = felt,
                Vale = Vale(tables, kind, vales),
            });
        }
        // The rules counted near a place read one square for all of them (Game.Sim's Felt): one reach.
        if (biomes.Select(b => b.Felt).Where(f => f?.Over == FeltOver.Near).Select(f => f!.Reach).Distinct().Count() > 1)
            throw Refused("Every biome felt near a place is felt within the same reach: one square of tiles is read for all of them.");
        Zones = zones;
        Biomes = biomes;
        Borders = BordersOf(tables, zones, salts);
        between = new int[biomes.Count, biomes.Count];
        for (int a = 0; a < biomes.Count; a++)
            for (int b = 0; b < biomes.Count; b++) between[a, b] = -1;
        for (int i = 0; i < Borders.Count; i++) (between[Borders[i].Damp, Borders[i].Dry], between[Borders[i].Dry, Borders[i].Damp]) = (i, i);
        Ores = Resolved(tables.Ores, salts);
        Salts = salts;
    }

    // What a biome or a border lays loose, resolved: each rule with a salt of its own. Refused with a sentence.
    static Litter[] Litters(string who, string name, LooseRule[] rules, HashSet<string> roles, List<(string, int, int)> salts)
    {
        var loose = new List<Litter>();
        foreach (LooseRule rule in rules)
        {
            ushort obj = Tile(rule.Object, TileLayer.Object, name, "loose object");
            bool broad = Tiles.Of(obj).Wide == 2 && Tiles.Of(obj).Deep == 1;
            if (Tiles.IsBroad[obj] && !broad) throw Refused($"The loose rule of {who} for '{rule.Object}' names a thing of one tile, or of two in a row.");
            if (rule.HeatFrom < 0 || rule.HeatTo > Basalt.MostHeat || rule.HeatTo < rule.HeatFrom) throw Refused($"The loose rule of {who} for '{rule.Object}' lies where the ground is from 0 to {Basalt.MostHeat} hot, the least first.");
            ushort ground = rule.Ground.Length == 0 ? Tiles.None : Tile(rule.Ground, TileLayer.Ground, name, "loose object's ground");
            if ((rule.Where is LooseWhere.Beside or LooseWhere.AtWater) != (rule.Beside.Length > 0)) throw Refused($"A loose rule of {who} names the wall or the water it lies beside exactly when it lies beside one.");
            if (rule.Where is LooseWhere.AtShore or LooseWhere.Within && ground == Tiles.None) throw Refused($"The loose rule of {who} for '{rule.Object}' names the ground at whose edge, or within which, it lies.");
            ushort beside = rule.Where switch { LooseWhere.Beside => Tile(rule.Beside, TileLayer.Wall, name, "loose object's wall"), LooseWhere.AtWater => Tile(rule.Beside, TileLayer.Ground, name, "loose object's water"), _ => Tiles.None };
            if (rule.Apart is 1 or < 0 || rule.InWith.Length > 0 && rule.In == null) throw Refused($"The loose rule of {who} for '{rule.Object}' stands apart in squares of 2 tiles or more, and lies in another rule's drifts by a threshold of its own.");
            Field? drifts = null;
            if (rule.In is { } field)
            {
                if (field.Scale <= 0 || field.Octaves < 1) throw Refused($"The drifts of '{rule.Object}' of {who} have a scale over 0 and at least one octave.");
                string role = $"loose.{rule.Object}.in";
                int fieldSalt = SaltOf(field.Salt, name, role, roles);
                salts.Add(($"{name}.{role}", fieldSalt, field.Octaves));
                drifts = new Field(field.Scale, field.Octaves, field.Threshold, fieldSalt, field.Ridged, field.Turned);
            }
            if (rule.OneIn < 1) throw Refused($"A loose rule of {who} lies one in at least 1.");
            int salt = SaltOf(rule.Salt, name, $"loose.{rule.Object}", roles);
            salts.Add(($"{name}.loose.{rule.Object}", salt, 1));
            if (rule.ClumpOneIn < 0 || (rule.ClumpOneIn > 0 && rule.ClumpAcross < 1)) throw Refused($"A loose rule of {who} that lies by handfuls names squares of at least a tile, one in at least 1.");
            // A thing two tiles long (decision 0164): its pieces count on from its west end, it names its ground and lies anywhere, and it comes before the biome's rules for things of one tile.
            ushort east = Tiles.None;
            if (rule.East.Length > 0 || broad)
            {
                east = broad ? obj : Tile(rule.East, TileLayer.Object, name, "loose object's east piece");
                if (broad ? rule.East.Length > 0 : Tiles.Of(obj).Piece != 0 || Tiles.Of(east).Piece != 1) throw Refused($"The loose rule of {who} for '{rule.Object}' and '{rule.East}' names a thing's west piece and its east, in that order.");
                if (ground == Tiles.None || rule.Where != LooseWhere.Anywhere) throw Refused($"The loose rule of {who} for '{rule.Object}', a thing two tiles long, names its ground and lies anywhere.");
                if (loose.Exists(l => l.East == Tiles.None)) throw Refused($"The loose rule of {who} for '{rule.Object}', a thing two tiles long, comes before its rules for things of one tile.");
            }
            loose.Add(new Litter(obj, ground, rule.Where, beside, rule.OneIn, salt) { In = drifts, Apart = rule.Apart, OffWays = rule.OffWays, Coloured = rule.Coloured, ClumpAcross = rule.ClumpAcross, ClumpOneIn = rule.ClumpOneIn, Past = rule.Past, East = east, HeatFrom = rule.HeatFrom, HeatTo = rule.HeatTo });
        }
        // What lies in another rule's drifts reads that rule's field by its own threshold; what shares another's squares takes that rule's salt for them.
        for (int i = 0; i < rules.Length; i++)
        {
            LooseRule rule = rules[i];
            if (rule.InWith.Length > 0)
                loose[i] = Array.FindIndex(rules, r => r.Object == rule.InWith && r.In != null && r.InWith.Length == 0) is var of and >= 0 ? loose[i] with { In = loose[of].In! with { Threshold = rule.In!.Threshold } }
                    : throw Refused($"The loose rule of {who} for '{rule.Object}' lies in the drifts of '{rule.InWith}', which has none of its own.");
            if (rule.ApartWith.Length > 0)
                loose[i] = Array.FindIndex(rules, r => r.Object == rule.ApartWith && r.Apart > 0 && r.ApartWith.Length == 0) is var with_ and >= 0 && rules[with_].Apart == rule.Apart ? loose[i] with { ApartSalt = loose[with_].Salt }
                    : throw Refused($"The loose rule of {who} for '{rule.Object}' shares the squares of '{rule.ApartWith}', which has none of its own as broad.");
        }
        // What lies in handfuls with another rule's takes that rule's salt for its squares.
        for (int i = 0; i < rules.Length; i++)
        {
            LooseRule rule = rules[i];
            if (rule.ClumpsWith.Length == 0) continue;
            int with = Array.FindIndex(rules, r => r.Object == rule.ClumpsWith && r.ClumpOneIn > 0 && r.ClumpsWith.Length == 0);
            if (rule.ClumpOneIn <= 0 || with < 0 || rules[with].ClumpAcross != rule.ClumpAcross)
                throw Refused($"The loose rule of {who} for '{rule.Object}' lies in handfuls with '{rule.ClumpsWith}', which no rule of the biome lays by handfuls of its own in squares as broad.");
            loose[i] = loose[i] with { ClumpSalt = loose[with].Salt };
        }
        return [.. loose];
    }

    // The borders of the island's lands (decision 0173): each between two of its lands, each pair once.
    List<BorderRule> BordersOf(WorldTables tables, List<ZoneRule> zones, List<(string, int, int)> salts)
    {
        var made = new List<BorderRule>();
        foreach (BorderKind kind in tables.Borders)
        {
            string who = $"the border '{kind.Name}'";
            int Land(string name)
            {
                int b = IndexOf(name);
                return b >= 0 && zones.Exists(z => Array.IndexOf(z.Lands, b) >= 0 || Array.IndexOf(z.Far, b) >= 0) ? b : throw Refused($"{Upper(who)} lies between '{name}' and another land, and that is no land of an island.");
            }
            (int damp, int dry) = (Land(kind.Damp), Land(kind.Dry));
            if (damp == dry || made.Exists(m => (m.Damp == damp && m.Dry == dry) || (m.Damp == dry && m.Dry == damp))) throw Refused($"{Upper(who)} lies between two lands, which no other border does.");
            if (kind.Share is < 0 or > 1 || kind.Broad is <= 0 or > 1 || kind.Paved is < 0 or > 1 || kind.Across < 8 || kind.Opens < 0) throw Refused($"{Upper(who)} has shares from 0 to 1, stretches of at least 8 tiles, and opens the caves by nothing or more.");
            ushort wall = Tile(kind.Wall, TileLayer.Wall, kind.Name, "wall");
            int Salt(string role)
            {
                int salt = Hash.Text($"{kind.Name}.{role}");
                salts.Add(($"{kind.Name}.{role}", salt, role == "heats" ? 2 : 1));
                return salt;
            }
            made.Add(new BorderRule
            {
                Kind = kind, Damp = damp, Dry = dry, Wall = wall, WallGround = UnderOf(wall, kind.Name), Ground = Tile(kind.Ground, TileLayer.Ground, kind.Name, "ground"),
                Stretches = Salt("stretches"), Edges = Salt("edges"), Patches = Salt("patches"), Heats = Salt("heats"), Loose = Litters(who, kind.Name, kind.Loose, [], salts),
            });
        }
        return made;
    }

    static string Upper(string who) => char.ToUpperInvariant(who[0]) + who[1..];

    /// <summary>What the borders of the island's lands have of their own (decision 0173).</summary>
    public IReadOnlyList<BorderRule> Borders { get; }

    // By two lands, the place in Borders of the one between them, and −1 for none.
    readonly int[,] between;

    /// <summary>The border between two lands, whichever way round, or nothing if it has nothing of its own.</summary>
    public BorderRule? BorderOf(int land, int other) => between[land, other] is var i and >= 0 ? Borders[i] : null;

    /// <summary>A border's place in the rules.</summary>
    public int BorderIndex(BorderRule border) => between[border.Damp, border.Dry];

    // The kind of valley a biome names, resolved once for all the biomes that name it (decision 0165): its bands' grounds, what its way is worn to, what each letter of its legend lays, and its rule as a ringed place's
    // for the strewing. Refused with a sentence: a name that is no kind, a band or a way that is no letter of its legend or lays more than ground, a last band that is not 0 deep.
    static ValeRule? Vale(WorldTables tables, BiomeKind biome, Dictionary<string, ValeRule> made)
    {
        if (biome.Vale.Length == 0) return null;
        if (made.TryGetValue(biome.Vale, out ValeRule? rule)) return rule;
        ValeKind? kind = tables.Vales.FirstOrDefault(v => v.Name == biome.Vale) ?? throw Refused($"The biome '{biome.Name}' names the kind of valley '{biome.Vale}', which there is none of.");
        if (biome.Flat) throw Refused($"The biome '{biome.Name}' has no rock: no valley opens in it.");
        var lays = new Dictionary<char, (ushort Ground, ushort Object)>();
        foreach (StructureLetter letter in kind.Legend)
        {
            (ushort ground, ushort wall, ushort thing) = Letters.Lay(letter.Letter, null, kind.Legend)!.Value;
            if (wall != Tiles.None || ground == Tiles.None) throw Refused($"The letter '{letter.Letter}' of the valley '{kind.Name}' lays ground, and a thing on it or none: a valley has no rock.");
            lays[letter.Letter] = (ground, thing);
        }
        if (kind.Bands.Length == 0 || kind.Bands[^1].Deep != 0 || kind.Bands[..^1].Any(b => b.Deep < 1)) throw Refused($"The valley '{kind.Name}' has bands from its edge in, each a tile deep at the least, and the last, 0 deep, its ground under the sky.");
        foreach (RingBand band in kind.Bands)
            if (!lays.TryGetValue(band.Letter, out var laid) || laid.Object != Tiles.None) throw Refused($"The band '{band.Letter}' of the valley '{kind.Name}' is a letter of its legend that lays ground alone.");
        ushort way = Tiles.None;
        if (kind.Way != '\0')
        {
            if (!lays.TryGetValue(kind.Way, out var worn) || worn.Object != Tiles.None || Tiles.NoFooting(worn.Ground)) throw Refused($"The way of the valley '{kind.Name}' is worn to a letter of its legend that lays ground feet stand on, alone.");
            way = worn.Ground;
        }
        foreach (RingStrewn strewn in kind.Strewn)
            foreach (char letter in strewn.Rows.Length > 0 ? string.Concat(strewn.Rows) : strewn.Letter.ToString())
                if (letter != Letters.Keep && !lays.ContainsKey(letter)) throw Refused($"The valley '{kind.Name}' strews the letter '{letter}', which is none of its legend.");
        GirdleRule? rock = null;
        if (kind.Girdle is { } girdle && ((rock = GirdleRule.Of(girdle)) == null || kind.Bands.Sum(b => b.Deep) + girdle.Most > Vales.TellsTo))
            throw Refused($"The valley '{kind.Name}' has rock of its own along it: a wall, and a ground blown over its floor or none, and its rim and that together no more than {Vales.TellsTo} tiles.");
        var ringed = new RingedRule { Bands = kind.Bands, Strewn = kind.Strewn, Pool = kind.Pool, Patches = kind.Patches };
        return made[biome.Vale] = new ValeRule(kind, ringed, [.. kind.Bands.Select(b => lays[b.Letter].Ground)], [.. kind.Bands.Select(b => b.Deep)], way, lays) { Girdle = rock };
    }

    // A biome's felt line resolved: its tiles and weights, its score and rank, and, if it is gated, its grounds underfoot
    // and how far round a place it counts.
    static Feeling Felt(BiomeKind kind, FeltRule rule, WorldTables tables)
    {
        var feltTiles = new List<ushort>();
        var weights = new List<int>();
        foreach ((string name, int weight) in rule.Counts)
        {
            if (Tiles.Named(name) is not { } counted || counted.Id == Tiles.None) throw Refused($"The biome '{kind.Name}' is felt from '{name}', which is no tile.");
            if (feltTiles.Contains(counted.Id)) throw Refused($"The biome '{kind.Name}' is felt from '{name}' twice.");
            if (weight < 1) throw Refused($"The biome '{kind.Name}' is felt from '{name}' with a weight of at least 1, not {weight}.");
            feltTiles.Add(counted.Id);
            weights.Add(weight);
            // Rock with ore in it is that rock to whoever stands by it (decision 0187).
            for (ushort vein = Tiles.StoneCopper; vein < Tiles.LumpFirst; vein++)
                if (Tiles.RockOf(vein) == counted.Id)
                {
                    feltTiles.Add(vein);
                    weights.Add(weight);
                }
        }
        if (feltTiles.Count == 0) throw Refused($"The biome '{kind.Name}' is felt from at least one tile.");
        if (rule.AtLeast < 1) throw Refused($"The biome '{kind.Name}' is felt at a score of at least 1, not {rule.AtLeast}.");
        if ((rule.Over == FeltOver.Near) != (rule.Reach != 0) || rule.Reach is < 0 or > 15)
            throw Refused($"The biome '{kind.Name}' is felt near a place within a reach of 1 to 15 tiles, and only then names a reach ({rule.Reach}).");
        bool[]? underfoot = null;
        if (rule.Underfoot.Length > 0)
        {
            underfoot = new bool[Tiles.Count];
            foreach (string ground in rule.Underfoot)
                underfoot[Tile(ground, TileLayer.Ground, kind.Name, "ground it is felt on")] = true;
        }
        int unless = -1;
        if (rule.Unless.Length > 0)
        {
            for (int b = 0; b < tables.Biomes.Count; b++)
                if (tables.Biomes[b].Name == rule.Unless && tables.Biomes[b].Zone.Length > 0) unless = b;
            if (unless < 0) throw Refused($"The biome '{kind.Name}' is not felt where the map says '{rule.Unless}', which is no biome of the map.");
        }
        return new Feeling([.. feltTiles], [.. weights], rule.AtLeast, rule.Rank, rule.Over) { Underfoot = underfoot, Reach = rule.Reach, Unless = unless };
    }

    // A biome of places (decision 0073): no zone, so no map has it; felt only, by a line gated by its ground underfoot;
    // and nothing of generation, which never reads it.
    static BiomeRule OfPlaces(BiomeKind kind, WorldTables tables)
    {
        string name = $"The biome of places '{kind.Name}'";
        if (kind.Felt is not { } rule || rule.Underfoot.Length == 0)
            throw Refused($"{name} has a felt line gated by the ground underfoot: it is felt on a place's own ground and nowhere else.");
        if (kind.Wall.Length > 0 || kind.Ground.Length > 0 || kind.SeamWall.Length > 0 || kind.Seam != null || kind.PatchGround.Length > 0 || kind.Patch != null ||
            kind.Open != null || kind.Pits != null || kind.Loose.Length > 0 || kind.Hollows != null || kind.Share != 1 || kind.Native.Length > 0)
            throw Refused($"{name} has no rule of generation (rock, ground, seam, patch, open, pits, loose, hollows, a share, a native): no map has it.");
        return new BiomeRule { Kind = kind, Zone = -1, Wall = Tiles.None, WallGround = Tiles.None, Ground = Tiles.None, Felt = Felt(kind, rule, tables) };
    }

    /// <summary>The ores of the tables, in their order (decision 0187); and by tile, those that lie in a rock and the one whose lumps come up through a floor.</summary>
    public IReadOnlyList<OreRule> Ores { get; }
    public ReadOnlySpan<OreRule> OresIn(ushort rock) => oresIn[rock];
    public OreRule? OreUnder(ushort ground) => oreUnder[ground];
    readonly OreRule[]?[] oresIn = new OreRule[]?[Tiles.Count];
    readonly OreRule?[] oreUnder = new OreRule?[Tiles.Count];

    OreRule[] Resolved(IReadOnlyList<OreKind> kinds, List<(string, int, int)> salts)
    {
        var ores = new OreRule[kinds.Count];
        for (int k = 0; k < ores.Length; k++)
        {
            OreKind kind = kinds[k];
            string who = $"The ore in '{(kind.Rock.Length > 0 ? kind.Rock : kind.Floor)}'", name = kind.Rock.Length > 0 ? kind.Rock : kind.Floor;
            // (The first ore of a rock draws with the rock's own name, as it did when each had one alone; any other with its own.)
            if (kind.Rock.Length > 0 && kinds.Take(k).Any(other => other.Rock == kind.Rock)) name = kind.Vein;
            ushort Named(string name, TileLayer layer, string what) => Tiles.Named(name) is { } tile && tile.Layer == layer && tile.Id != Tiles.None ? tile.Id : throw Refused($"{who} names '{name}' as {what}, which is none.");
            bool inRock = kind.Rock.Length > 0;
            if (inRock != kind.Vein.Length > 0 || inRock != kind.VeinOneIn > 0 || !inRock && kind.Floor.Length == 0) throw Refused($"{who} names a rock, that rock with ore in it and how often it runs together, or none of them and a floor.");
            ushort rock = inRock ? Named(kind.Rock, TileLayer.Wall, "its rock") : Tiles.None;
            ushort[] veins = inRock ? [.. kind.OrElse.Prepend(kind.Vein).Select(wall => Named(wall, TileLayer.Wall, "that rock with ore in it"))] : [];
            if (inRock && Array.Find(veins, vein => Tiles.RockOf(vein) != rock) is var stray and not Tiles.None) throw Refused($"{who} is the wall '{Tiles.Of(stray).Name}', which is ore in another rock.");
            if (kind.Least < 1 || kind.Most < kind.Least || kind.Most > Veins.Longest) throw Refused($"{who} runs in one square in so many, in veins of 1 to {Veins.Longest} blocks, the least first.");
            if (kind.Floor.Length > 0 != kind.Lump.Length > 0 || kind.Floor.Length > 0 != kind.LumpsOneIn > 0) throw Refused($"{who} names the floor its lumps come up through, the lumps and how often together, or none of them.");
            ushort floor = kind.Floor.Length > 0 ? Named(kind.Floor, TileLayer.Ground, "the floor of its lumps") : Tiles.None;
            ushort[] lumps = floor == Tiles.None ? [] : [.. new[] { "small", "middling", "great" }.Select(size => Named($"{kind.Lump}-{size}", TileLayer.Object, "a lump"))];
            (string Role, int Salt) runs = ($"ores.{name}.veins", Hash.Text($"ores.{name}.veins")), lies = ($"ores.{name}.lumps", Hash.Text($"ores.{name}.lumps"));
            salts.Add((runs.Role, runs.Salt, 1));
            salts.Add((lies.Role, lies.Salt, 1));
            ores[k] = new OreRule(kind, rock, veins, floor, lumps, runs.Salt, lies.Salt);
            if (floor != Tiles.None && oreUnder[floor] != null) throw Refused($"{who} is not the only one under its floor.");
            if (inRock) oresIn[rock] = [.. oresIn[rock] ?? [], ores[k]];
            if (floor != Tiles.None) oreUnder[floor] = ores[k];
        }
        return ores;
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
