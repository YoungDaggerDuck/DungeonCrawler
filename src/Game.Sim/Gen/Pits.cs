// Generation's fourth pass (ChunkGen.cs, decision 0045): a few pits, where the ground is gone, where the tile's
// biome's pit field is over its threshold. A pit is dug only where the cave is open by its own noise: never on a
// planned way, never within three tiles of the start room. A planned torch is laid after this (Lay.cs), on its
// own floor, so a torch beats a pit.

namespace Game.Gen;

public static class Pits
{
    /// <summary>Digs a pit at a tile of the cave's own open ground where its biome's pit field is high.</summary>
    public static void Apply(Plan plan, int x, int y, ref Cell cell)
    {
        if (!cell.Open || cell.Planned || Plan.NearStart(x, y, 3)) return;
        if (cell.Biome.Border != 0) return; // none in what a border has of its own
        if (plan.Rules.Biomes[cell.Biome.Biome].Pits is { } pits && pits.Over(x, y, plan.Seed)) cell.Ground = 0;
    }
}
