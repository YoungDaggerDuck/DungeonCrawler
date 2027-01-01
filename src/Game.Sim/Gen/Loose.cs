// Generation's sixth pass (ChunkGen.cs, decision 0045): what lies loose on open ground, by the loose rules of the
// tile's biome (BiomeRules.cs), from the tile's ground and the walls of the four tiles beside it, as the passes
// before left them. It is the one pass that reads past its tile, by one (ChunkGen.Apron). Nothing lies loose
// where something is already, on a pit, or inside a footprint laid as it is written (the start room's).
//
// A rule applies when its condition and its roll both pass, and the first of the biome's rules that does wins.
// Each draws from a salt of its own, by integer hash only.
//
// A thing two tiles long (decision 0164: a crag in the shallows) is a rule with an east piece. Its west piece lies only
// on every other tile of a row (which, a hash of the row says), so that no two overlap, where the rule's roll passes at
// that tile and both tiles are bare ground of the rule's own in the one biome; and the tile east of it is its east
// piece, by the same questions asked of the same two tiles. Such rules come first, so nothing else is laid in their way.

using Engine;
using Game.Content;

namespace Game.Gen;

public static class Loose
{
    /// <summary>What a rule's salt is mixed with for the roll of its squares, so that it is not the roll of its tiles; and for which tiles of a row a thing two tiles long begins on.</summary>
    const int ClumpSalt = 0x5C1A, PairSalt = 0x2B0B;

    /// <summary>What a rule's salt is mixed with for where in its square one stands that keeps apart from the next (LooseRule.Apart), across and down.</summary>
    const int ApartSalt = 0x6D31, ApartSaltDown = 0x6D32;

    /// <summary>Lays what lies loose on a tile, from the four tiles beside it, as the passes before left them.</summary>
    public static void Apply(Plan plan, int x, int y, ref Cell cell, in Cell west, in Cell east, in Cell north, in Cell south)
    {
        InTheIce(plan, x, y, ref cell, south);
        if (!Bare(cell)) return;
        // What a border has of its own lies there before what the land does whose floor it is (decision 0173).
        if (cell.Biome.Border != 0 && Lays(plan, plan.Rules.Borders[cell.Biome.Border - 1].Loose, x, y, ref cell, west, east, north, south)) return;
        Lays(plan, plan.Rules.Biomes[cell.Biome.On].Loose, x, y, ref cell, west, east, north, south);
    }

    static bool Lays(Plan plan, Litter[] rules, int x, int y, ref Cell cell, in Cell west, in Cell east, in Cell north, in Cell south)
    {
        // Things two tiles long, which come first: its west piece here and its east on the next tile, or its east here.
        foreach (Litter rule in rules)
        {
            if (rule.East == Tiles.None) break;
            if (cell.Ground != rule.Ground) continue;
            bool begins = ((x + Hash.Below(0, y, plan.Seed ^ rule.Salt ^ PairSalt, 2)) & 1) == 0;
            ref readonly Cell other = ref begins ? ref east : ref west;
            if (!Bare(other) || other.Ground != rule.Ground || other.Biome.Biome != cell.Biome.Biome || other.Biome.Border != cell.Biome.Border || !Rolls(plan, rule, begins ? x : x - 1, y)) continue;
            if (rule.Blocks && (cell.Planned || other.Planned)) continue; // a way that was planned is not stood in
            byte state = begins ? cell.Biome.State : other.Biome.State;
            if (!Warm(rule, state) || Math.Min(cell.Biome.Inside, other.Biome.Inside) < rule.Past) continue;
            cell.Object = begins ? rule.Object : rule.East;
            if (Tiles.IsBroad[rule.Object]) cell.ObjectState = Tiles.PartState(rule.Object, begins ? 0 : 1, 0, Basalt.Green(state));
            return true;
        }
        foreach (Litter rule in rules)
        {
            if (rule.East != Tiles.None || (rule.Ground != Tiles.None && cell.Ground != rule.Ground)) continue;
            bool where = rule.Where switch
            {
                LooseWhere.Beside => Tiles.RockOf(west.Wall) == rule.Beside || Tiles.RockOf(east.Wall) == rule.Beside || Tiles.RockOf(north.Wall) == rule.Beside || Tiles.RockOf(south.Wall) == rule.Beside, // (rock with ore in it is that rock)
                LooseWhere.AwayFromWalls => west.Wall == Tiles.None && east.Wall == Tiles.None && north.Wall == Tiles.None && south.Wall == Tiles.None,
                LooseWhere.AtWater => Of(west, rule.Beside) || Of(east, rule.Beside) || Of(north, rule.Beside) || Of(south, rule.Beside),
                LooseWhere.AtShore => !(Of(west, cell.Ground) && Of(east, cell.Ground) && Of(north, cell.Ground) && Of(south, cell.Ground)),
                LooseWhere.Within => Of(west, cell.Ground) && Of(east, cell.Ground) && Of(north, cell.Ground) && Of(south, cell.Ground),
                _ => true,
            };
            if (!where || cell.Biome.Inside < rule.Past || rule.OffWays && cell.Planned || !Rolls(plan, rule, x, y) || (rule.Blocks && cell.Planned && cell.Biome.Border != 0) || !Warm(rule, cell.Biome.State)) continue;
            cell.Object = rule.Coloured ? (ushort)(rule.Object + Tiles.UnderglowHue(x, y)) : rule.Object;
            if (Tiles.OfColumns(rule.Object)) cell.ObjectState = Tiles.PartState(rule.Object, 0, 0, Basalt.Green(cell.Biome.State));
            return true;
        }
        return false;
    }

    // True where the ground is as hot as a rule asks.
    static bool Warm(Litter rule, byte state) => Basalt.Heat(state) is var heat && heat >= rule.HeatFrom && heat <= rule.HeatTo;

    // True for a tile something may lie loose on: open ground with nothing on it, not laid as it is written, and no valley's (what is strewn there is the valley's own).
    static bool Bare(in Cell cell) => !cell.Laid && !cell.Vale && cell.Ground != Tiles.None && cell.Wall == Tiles.None && cell.Object == Tiles.None;

    static bool Of(in Cell beside, ushort ground) => beside.Wall == Tiles.None && beside.Ground == ground;

    // What is frozen in a wall of ice that one can look into: open ground lies south of it (decision 0271).
    static void InTheIce(Plan plan, int x, int y, ref Cell cell, in Cell south)
    {
        if (cell.Wall != Tiles.IceWall || cell.WallState != 0 || cell.Laid || south.Wall != Tiles.None || Hash.Below(x, y, plan.Seed ^ Parts.InIce, InIce.OneIn) != 0) return;
        cell.WallState = InIce.Drawn(Hash.Below(y, x, plan.Seed ^ Parts.InIceKind, InIce.Shares));
    }

    // A rule's roll at a tile; by handfuls, only in the squares its chance picks; in drifts, only where its field is high; and of what stands apart, only on the one tile of its square.
    static bool Rolls(Plan plan, Litter rule, int x, int y) =>
        (rule.Apart == 0 || Stands(plan, rule, x, y)) &&
        Hash.Below(x, y, plan.Seed ^ rule.Salt, rule.OneIn) == 0 &&
        (rule.In is not { } drifts || drifts.Over(x, y, plan.Seed)) &&
        (rule.ClumpOneIn <= 0 || Hash.Below(Num.FloorDiv(x, rule.ClumpAcross), Num.FloorDiv(y, rule.ClumpAcross), plan.Seed ^ rule.ClumpSalt ^ ClumpSalt, rule.ClumpOneIn) == 0);

    static bool Stands(Plan plan, Litter rule, int x, int y)
    {
        int cx = Num.FloorDiv(x, rule.Apart), cy = Num.FloorDiv(y, rule.Apart), salt = plan.Seed ^ rule.ApartSalt;
        return x - cx * rule.Apart == Hash.Below(cx, cy, salt ^ ApartSalt, rule.Apart - 1) && y - cy * rule.Apart == Hash.Below(cx, cy, salt ^ ApartSaltDown, rule.Apart - 1);
    }
}
