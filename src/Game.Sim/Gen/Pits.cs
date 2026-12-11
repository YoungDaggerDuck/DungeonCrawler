// Generation's fourth pass (ChunkGen.cs, decision 0045): a few pits, where the ground is gone. A pit is dug only
// where the cave is open by its own noise: never on a planned way, never within three tiles of the start room.
// A planned torch is laid after this (Lay.cs), on its own floor, so a torch beats a pit.

using Engine;

namespace Game.Gen;

public static class Pits
{
    /// <summary>Digs a pit at a tile of the cave's own open ground where the pit noise is high.</summary>
    public static void Apply(Plan plan, int x, int y, ref Cell cell)
    {
        if (!cell.Open || cell.Planned || Plan.NearStart(x, y, 3)) return;
        if (Noise.Fbm(x / 6.0, y / 6.0, plan.Seed ^ 0x9175, 2) > 0.74) cell.Ground = 0;
    }
}
