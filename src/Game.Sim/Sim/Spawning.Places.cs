// Where the spawn director may bring a creature (Spawning.cs is the hub): a place in the band round the player, in the
// world, open to feet and clear of bodies; and the line that comes there, the first in table order whose conditions
// hold at the place and whose roll passes. A line whose conditions fail draws nothing. The conditions are the felt
// biome (Felt), the ground, a wall among the eight round, the light (Census.Lit), the distance from the world's
// centre, the time of play, the structure the place is inside (Plan.StructureAt), the line's cap of roaming creatures
// of its kind, the room left in its purse (critters have their own, decision 0074), its crowd of creatures of its
// sort round the place (critters for a critter's line, every other creature for any other), and for a line of a place
// the most of its kind roaming at the place (PlaceMost: on the line's grounds within its PlaceReach, the place's whole
// breadth).

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Spawning
{
    // In the band: no nearer than Near and no farther than Far from the player's tile, across or down.
    static bool InBand(int x, int y, int px, int py)
    {
        int far = Math.Max(Math.Abs(x - px), Math.Abs(y - py));
        return far >= Near && far <= Far;
    }

    // In the world, where feet can stand, and no body over it.
    bool Standable(int x, int y)
    {
        if (s.World.ChunkAt(x, y) == null || Body.Blocked(s.World, x, y)) return false;
        double x0 = x * World.TS, y0 = y * World.TS, x1 = x0 + World.TS, y1 = y0 + World.TS;
        IReadOnlyList<Mob> all = s.Mobs.All;
        for (int i = 0; i < all.Count; i++)
        {
            Body body = all[i].Body;
            if (body.X + body.HalfW > x0 && body.X - body.HalfW < x1 && body.Y + body.HalfH > y0 && body.Y - body.HalfH < y1) return false;
        }
        return true;
    }

    // The line that comes at a place: the first whose conditions hold and whose roll passes, or none.
    SpawnLine? Choose(int x, int y, bool small)
    {
        IReadOnlyList<SpawnLine> lines = s.SpawnRules.All;
        for (int i = 0; i < lines.Count; i++)
        {
            SpawnLine line = lines[i];
            if (line.Small != small || !Holds(line, x, y)) continue;
            if (s.Random.Below(line.OneIn) == 0) return line;
        }
        return null;
    }

    // Whether a line's conditions hold at a place: everything but its roll. It draws nothing.
    bool Holds(SpawnLine line, int x, int y)
    {
        if (!Ready(line)) return false;
        return Fits(line, x, y) && Crowded(x, y, line.Critter, line.Small) < line.Crowd && (line.PlaceMost == 0 || AtPlace(line, x, y) < line.PlaceMost)
            && (line.Rule.AtLeast == 0 || GroundNear(line, x, y) >= line.Rule.AtLeast) && (!line.Rule.ByAChest || AChestNear(x, y));
    }

    // How many tiles of a line's grounds the census counts in the chunks within the line's PlaceReach of a place: how
    // broad the place there is, about (SpawnRule.AtLeast).
    int GroundNear(SpawnLine line, int x, int y)
    {
        int count = 0;
        int cx0 = Num.FloorDiv(x - line.PlaceReach, Chunk.Size), cx1 = Num.FloorDiv(x + line.PlaceReach, Chunk.Size);
        int cy0 = Num.FloorDiv(y - line.PlaceReach, Chunk.Size), cy1 = Num.FloorDiv(y + line.PlaceReach, Chunk.Size);
        for (int cy = cy0; cy <= cy1; cy++)
            for (int cx = cx0; cx <= cx1; cx++)
            {
                if (s.Census.Counted(cx, cy) is not { } counts) continue;
                foreach (ushort ground in line.On) count += counts[ground];
            }
        return count;
    }

    // Whether what a line asks of a tile holds there: its felt biome, its ground, a wall beside, its light, its
    // distance from the centre and its structure.
    bool Fits(SpawnLine line, int x, int y)
    {
        if (line.On.Length > 0 && Array.IndexOf(line.On, s.World.GetTile(TileLayer.Ground, x, y)) < 0) return false;
        if (s.World.GetTile(TileLayer.Floor, x, y) != Tiles.None) return false; // nothing comes of itself onto a floor laid (decision 0109)
        if (line.Biome >= 0 && (line.Small ? FeltAshore(x, y) : s.Felt.At(x, y)) != line.Biome) return false;
        if (line.Beside != Tiles.None && !Beside(line.Beside, x, y)) return false;
        if (line.Light != SpawnLight.Any && s.Census.Lit(x, y) != (line.Light == SpawnLight.Lit)) return false;
        long far2 = (long)x * x + (long)y * y;
        if (far2 < (long)line.Beyond * line.Beyond || (line.Inside > 0 && far2 > (long)line.Inside * line.Inside)) return false;
        if (line.Structure >= 0 && (s.Generation.Plan is not { } plan || plan.StructureAt(x, y) != line.Structure)) return false;
        return true;
    }

    // True if a wall of a kind stands in one of the eight tiles round a place.
    bool Beside(ushort wall, int x, int y)
    {
        for (int j = -1; j <= 1; j++)
            for (int i = -1; i <= 1; i++)
                if ((i != 0 || j != 0) && Tiles.RockOf(s.World.GetTile(TileLayer.Wall, x + i, y + j)) == wall) return true;
        return false;
    }

    // How many roaming creatures of a line's kind stand on its own grounds within its PlaceReach of a place, across or
    // down: the line's count against its PlaceMost. The reach is the breadth of the place, so every one on the place
    // counts wherever the try is; one of another place on other grounds (a grove's wings on its petalfall, by a meadow)
    // does not (review 2, S1).
    int AtPlace(SpawnLine line, int x, int y)
    {
        int count = 0;
        IReadOnlyList<Mob> all = s.Mobs.All;
        for (int i = 0; i < all.Count; i++)
        {
            if (!all[i].Roaming || all[i].Kind.Id != line.Creature) continue;
            int mx = Num.FloorToInt(all[i].Body.X / World.TS), my = Num.FloorToInt(all[i].Body.Y / World.TS);
            if (Math.Max(Math.Abs(mx - x), Math.Abs(my - y)) > line.PlaceReach) continue;
            if (Creatures.Of(line.Creature).Fancies != Fancy.None || Array.IndexOf(line.On, s.World.GetTile(TileLayer.Ground, mx, my)) >= 0) count++; // (small wings are over any ground for a moment: decision 0270)
        }
        return count;
    }

    // How many creatures of a sort, guardians too, stand within CrowdReach of a place, across or down: critters, or every
    // creature that is not one.
    int Crowded(int x, int y, bool critters, bool small)
    {
        int count = 0;
        IReadOnlyList<Mob> all = s.Mobs.All;
        for (int i = 0; i < all.Count; i++)
        {
            if (all[i].Kind.Critter != critters || all[i].Kind.Small != small) continue;
            int mx = Num.FloorToInt(all[i].Body.X / World.TS), my = Num.FloorToInt(all[i].Body.Y / World.TS);
            if (Math.Max(Math.Abs(mx - x), Math.Abs(my - y)) <= CrowdReach) count++;
        }
        return count;
    }
}
