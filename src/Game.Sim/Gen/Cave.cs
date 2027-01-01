// Generation's second pass (ChunkGen.cs, decision 0045): the cave's own rock, from noise by position and the
// tile's biome (BiomeRules.cs). A tile's rock is the biome's wall and the ground under it, or its seam's where the
// seam's field is over its threshold; its floor is the biome's ground, or a patch of another: the kinds switch at
// the border. Where the biome's open rule holds, the tile is its floor instead, and near a border the openness of
// the two biomes blends; a biome with no open rule is solid, and counts as rock by a margin of 1 in a blend. In
// a zone's closing edge nothing opens. A biome with no rock at all, a beach or a sea (decision 0160), is all its
// ground; a land's caves blend toward it as toward open ground, so that the rock breaks up as it nears a beach.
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
        if (biome.Flat)
        {
            // A beach, a sea (decision 0160): no rock, every tile its ground.
            cell.Floor = biome.Ground;
            // (On a far land's own shore lies some of what that land is of: snow on its black sand.)
            foreach (Patch more in biome.Grounds)
                if (cell.Biome.Inside >= more.Past && more.Lies(x, y, seed))
                {
                    (cell.Floor, cell.Patch) = (more.Ground, more.Ground);
                    break;
                }
            cell.OpenOnto(cell.Floor);
            // Rock of the coast that stands in the sea (decision 0163), on the sea's own ground.
            if (cell.Biome.Coast != 0) (cell.Wall, cell.Open) = (plan.Rules.Zones[cell.Biome.Zone].CoastWall, false);
            return;
        }

        // Where two lands run into each other a tile's rock may be of the one and its floor of the other (decision 0173).
        BiomeRule rock = plan.Rules.Biomes[cell.Biome.Of], under = plan.Rules.Biomes[cell.Biome.On];
        bool seam = rock.Seam is { } seams && seams.Over(x, y, seed);
        (cell.Ground, cell.Wall) = seam ? (rock.SeamGround, rock.SeamWall) : (rock.WallGround, rock.Wall);
        cell.Floor = !cell.Biome.Strewn && under.Patch is { } patch && patch.Over(x, y, seed) ? under.PatchGround : under.Ground;
        // (Nor do the more grounds of a far land, its ice or its pools, lie in the belt: decision 0271.)
        if (!cell.Biome.Strewn)
            foreach (Patch more in under.Grounds)
                if (more.Lies(x, y, seed))
                {
                    (cell.Floor, cell.Patch) = (more.Ground, more.Ground);
                    break;
                }
        // And along stretches of such a border the rock is the border's own, and most of the floor.
        if (cell.Biome.Border != 0)
        {
            BorderRule border = plan.Rules.Borders[cell.Biome.Border - 1];
            (cell.Ground, cell.Wall, seam) = (border.WallGround, border.Wall, false);
            if (cell.Biome.Paved) cell.Floor = border.Ground;
        }
        // Near the water the land's rock is the coast's own, weathered pale, and its floor sand (decision 0163): the beach's own sand, open to the sky, for the first tiles from the water, so that the rock there stands
        // in the day and a cave that comes out by the sea has a pocket of sand in the sun at its mouth; then the same sand under the land's roof. A seam shows through the rock as anywhere.
        if (cell.Biome.Coast != 0)
        {
            ZoneRule zone = plan.Rules.Zones[cell.Biome.Zone];
            ushort sand = cell.Biome.Coast == BiomeMap.CoastOpen ? plan.Rules.Biomes[zone.Strand].Ground : zone.CoastGround;
            (cell.Floor, cell.Ground) = (sand, sand);
            if (!seam) cell.Wall = zone.CoastWall;
        }

        // Near the outer edge of a zone that closes, the rock closes in, so that nothing open touches what is beyond.
        cell.Closing = cell.Biome.Closing;
        if (cell.Closing || Margin(plan, x, y, cell.Biome) is not { } margin) return;
        if (margin > 0) cell.OpenOnto(cell.Floor);
    }

    /// <summary>What a biome with no rock counts as where a land's caves blend toward it: open, so that rock breaks up toward a beach.</summary>
    public const double TowardFlat = 0.3;

    /// <summary>
    /// How far a tile is open by its biome's noise: open where it is over 0. Near a border between biomes the margins
    /// of the two blend, so that a cavern narrows into the other biome's tunnels rather than meeting a wall; a biome
    /// with no open rule counts as -1 there. Nothing for a tile of a biome with no open rule.
    /// </summary>
    public static double? Margin(Plan plan, int x, int y, BiomeAt at)
    {
        if (plan.Rules.Biomes[at.Cave].Margin(x, y, plan.Seed) is not { } margin) return null;
        if (at.Weight > 0)
        {
            // (Toward solid rock, BiomeMap.Solid, as toward a biome with no open rule.)
            BiomeRule? over = at.Other == BiomeMap.Solid ? null : plan.Rules.Biomes[at.Other];
            double weight = at.Weight, other = over == null ? -1 : over.Flat ? TowardFlat : over.Margin(x, y, plan.Seed) ?? -1;
            margin = (1 - weight) * margin + weight * other;
        }
        return margin + at.Room; // (more open where a border has something of its own)
    }
}
