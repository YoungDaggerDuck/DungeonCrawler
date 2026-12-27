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

    /// <summary>Lays what lies loose on a tile, from the tiles west and east of it and the walls of those north and south, as the passes before left them.</summary>
    public static void Apply(Plan plan, int x, int y, ref Cell cell, in Cell west, in Cell east, ushort north, ushort south)
    {
        if (!Bare(cell)) return;
        Litter[] rules = plan.Rules.Biomes[cell.Biome.Biome].Loose;
        // Things two tiles long, which come first: its west piece here and its east on the next tile, or its east here.
        foreach (Litter rule in rules)
        {
            if (rule.East == Tiles.None) break;
            if (cell.Ground != rule.Ground) continue;
            bool begins = ((x + Hash.Below(0, y, plan.Seed ^ rule.Salt ^ PairSalt, 2)) & 1) == 0;
            ref readonly Cell other = ref begins ? ref east : ref west;
            if (!Bare(other) || other.Ground != rule.Ground || other.Biome.Biome != cell.Biome.Biome || !Rolls(plan, rule, begins ? x : x - 1, y)) continue;
            cell.Object = begins ? rule.Object : rule.East;
            return;
        }
        foreach (Litter rule in rules)
        {
            if (rule.East != Tiles.None || (rule.Ground != Tiles.None && cell.Ground != rule.Ground)) continue;
            bool where = rule.Where switch
            {
                LooseWhere.Beside => west.Wall == rule.Beside || east.Wall == rule.Beside || north == rule.Beside || south == rule.Beside,
                LooseWhere.AwayFromWalls => west.Wall == Tiles.None && east.Wall == Tiles.None && north == Tiles.None && south == Tiles.None,
                _ => true,
            };
            if (!where || !Rolls(plan, rule, x, y)) continue;
            cell.Object = rule.Object;
            return;
        }
    }

    // True for a tile something may lie loose on: open ground with nothing on it, not laid as it is written, and no valley's (what is strewn there is the valley's own).
    static bool Bare(in Cell cell) => !cell.Laid && !cell.Vale && cell.Ground != Tiles.None && cell.Wall == Tiles.None && cell.Object == Tiles.None;

    // A rule's roll at a tile; and, by handfuls, only in the squares its chance picks.
    static bool Rolls(Plan plan, Litter rule, int x, int y) =>
        Hash.Below(x, y, plan.Seed ^ rule.Salt, rule.OneIn) == 0 &&
        (rule.ClumpOneIn <= 0 || Hash.Below(Num.FloorDiv(x, rule.ClumpAcross), Num.FloorDiv(y, rule.ClumpAcross), plan.Seed ^ rule.ClumpSalt ^ ClumpSalt, rule.ClumpOneIn) == 0);
}
