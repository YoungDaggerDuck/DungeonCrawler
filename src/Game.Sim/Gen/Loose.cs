// Generation's sixth pass (ChunkGen.cs, decision 0045): what lies loose on open ground, by the loose rules of the
// tile's biome (BiomeRules.cs), from the tile's ground and the walls of the four tiles beside it, as the passes
// before left them. It is the one pass that reads past its tile, by one (ChunkGen.Apron). Nothing lies loose
// where something is already, on a pit, or inside a footprint laid as it is written (the start room's).
//
// A rule applies when its condition and its roll both pass, and the first of the biome's rules that does wins.
// Each draws from a salt of its own, by integer hash only.

using Engine;
using Game.Content;

namespace Game.Gen;

public static class Loose
{
    /// <summary>What a rule's salt is mixed with for the roll of its squares, so that it is not the roll of its tiles.</summary>
    const int ClumpSalt = 0x5C1A;

    /// <summary>Lays what lies loose on a tile, from the walls of the four tiles beside it.</summary>
    public static void Apply(Plan plan, int x, int y, ref Cell cell, ushort west, ushort east, ushort north, ushort south)
    {
        if (cell.Laid || cell.Ground == Tiles.None || cell.Wall != Tiles.None || cell.Object != Tiles.None) return;
        foreach (Litter rule in plan.Rules.Biomes[cell.Biome.Biome].Loose)
        {
            if (rule.Ground != Tiles.None && cell.Ground != rule.Ground) continue;
            bool where = rule.Where switch
            {
                LooseWhere.Beside => west == rule.Beside || east == rule.Beside || north == rule.Beside || south == rule.Beside,
                LooseWhere.AwayFromWalls => west == Tiles.None && east == Tiles.None && north == Tiles.None && south == Tiles.None,
                _ => true,
            };
            if (!where || Hash.Below(x, y, plan.Seed ^ rule.Salt, rule.OneIn) != 0) continue;
            // By handfuls: only in the squares its own chance picks.
            if (rule.ClumpOneIn > 0 && Hash.Below(Num.FloorDiv(x, rule.ClumpAcross), Num.FloorDiv(y, rule.ClumpAcross), plan.Seed ^ rule.Salt ^ ClumpSalt, rule.ClumpOneIn) != 0) continue;
            cell.Object = rule.Object;
            return;
        }
    }
}
