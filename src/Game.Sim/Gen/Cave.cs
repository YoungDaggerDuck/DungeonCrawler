// Generation's second pass (ChunkGen.cs, decision 0045): the cave's own rock, from noise by position and the
// tile's biome (BiomeRules.cs). A tile's rock is the biome's wall and the ground under it, or its seam's where the
// seam's field is over its threshold; its floor is the biome's ground, or a patch of another. Where the biome's
// open rule holds, the tile is its floor instead; a biome with no open rule is solid. In a zone's closing edge
// nothing opens.
//
// The first biome's numbers are version 3's, and its fields are worked out as version 3 worked them out: a scale
// is divided by, never multiplied by its inverse, so that every machine gets the same bits.

using Game.Content;

namespace Game.Gen;

public static class Cave
{
    /// <summary>The cave's rock and floor at a tile, and whether its biome's noise leaves it open.</summary>
    public static void Apply(Plan plan, int x, int y, ref Cell cell)
    {
        int seed = plan.Seed;
        BiomeRule biome = plan.Rules.Biomes[cell.Biome.Biome];
        ZoneRule zone = plan.Rules.Zones[cell.Biome.Zone];

        bool seam = biome.Seam is { } seams && seams.Over(x, y, seed);
        (cell.Ground, cell.Wall) = seam ? (biome.SeamGround, biome.SeamWall) : (biome.WallGround, biome.Wall);
        cell.Floor = biome.Patch is { } patch && patch.Over(x, y, seed) ? biome.PatchGround : biome.Ground;

        // Near the outer edge of a zone that closes, the rock closes in, so that nothing open touches what is beyond.
        long far2 = (long)x * x + (long)y * y;
        cell.Closing = zone.Closing > 0 && far2 >= (long)(zone.Outer - zone.Closing) * (zone.Outer - zone.Closing);
        if (!cell.Closing && biome.Open is { } open && open.Margin(x, y, seed) > 0) cell.OpenOnto(cell.Floor);
    }
}
