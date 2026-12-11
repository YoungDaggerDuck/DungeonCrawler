// Generation's second pass (ChunkGen.cs, decision 0045): the cave's own rock, from noise by position and the
// tile's biome (BiomeRules.cs). A tile's rock is the biome's wall and the ground under it, or its seam's where the
// seam's field is over its threshold; its floor is the biome's ground, or a patch of another: the kinds switch at
// the border. Where the biome's open rule holds, the tile is its floor instead, and near a border the openness of
// the two biomes blends; a biome with no open rule is solid, and counts as rock by a margin of 1 in a blend. In
// a zone's closing edge nothing opens.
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

        bool seam = biome.Seam is { } seams && seams.Over(x, y, seed);
        (cell.Ground, cell.Wall) = seam ? (biome.SeamGround, biome.SeamWall) : (biome.WallGround, biome.Wall);
        cell.Floor = biome.Patch is { } patch && patch.Over(x, y, seed) ? biome.PatchGround : biome.Ground;

        // Near the outer edge of a zone that closes, the rock closes in, so that nothing open touches what is beyond.
        cell.Closing = cell.Biome.Closing;
        if (cell.Closing || biome.Open is not { } open) return;
        // Open where the field is under the threshold: its margin over 0. Near a border between biomes the margins
        // of the two blend, so that a cavern narrows into the other biome's tunnels rather than meeting a wall.
        double margin = open.Margin(x, y, seed);
        if (cell.Biome.Weight > 0)
        {
            double weight = cell.Biome.Weight, other = plan.Rules.Biomes[cell.Biome.Other].Open is { } across ? across.Margin(x, y, seed) : -1;
            margin = (1 - weight) * margin + weight * other;
        }
        if (margin > 0) cell.OpenOnto(cell.Floor);
    }
}
