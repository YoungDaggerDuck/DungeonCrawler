// A group (Spawning.cs is the hub): how many come together, and where those beside the first stand. The count is drawn
// from the line's range (Luck.Count, no draw for a line of one) and cut to the room left by its cap, by its purse (Most,
// or MostCritters for a critter's line), by its crowd, and for a line of a place by its PlaceMost; the first passed all three, so at least it comes. The others stand on members' tiles: those reached from the
// place by a 4-connected flood over tiles feet can enter within GroupReach across and down, so in the place's own room,
// sharing its answer to the home; each in the band, in the world, open, with no body on it, and holding everything the
// line asks of a tile (its felt biome at its own chunk, ground, wall beside, light, distance from the centre,
// structure). Each is drawn from those left in reading order, with no draw where one is left. If fewer tiles fit than
// were drawn for, fewer come. Its buffers are kept.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Spawning
{
    /// <summary>How far from the place, across or down, the rest of a group may stand.</summary>
    public const int GroupReach = 2;

    const int GroupSide = 2 * GroupReach + 1;

    readonly int[] groupStamps = new int[GroupSide * GroupSide];
    readonly int[] groupQueue = new int[GroupSide * GroupSide];
    readonly (int X, int Y)[] memberTiles = new (int, int)[GroupSide * GroupSide];
    int groupStamp;

    // The line's creatures, the first at the place and the rest beside it.
    void Bring(SpawnLine line, int x, int y, int px, int py)
    {
        int crowd = Crowded(x, y, line.Critter, line.Small);
        int count = Luck.Count(s.Random, line.GroupLeast, line.GroupMost);
        count = Math.Min(count, Math.Min(line.Cap - roaming[line.Creature], Math.Min(Room(line), line.Crowd - crowd)));
        if (line.PlaceMost > 0) count = Math.Min(count, line.PlaceMost - AtPlace(line, x, y));
        Put(line.Creature, x, y);
        // And those who come along with it (decision 0256), as many as the purse has room for.
        int along = line.With == Creatures.None ? 0 : Math.Clamp(Room(line) - count, 0, Luck.Count(s.Random, line.Rule.WithLeast, line.Rule.WithMost));
        if (count + along <= 1) return;
        int left = MembersTiles(line, x, y, px, py);
        for (int m = 1; m < count + along && left > 0; m++)
        {
            int pick = left == 1 ? 0 : s.Random.Below(left);
            Put(m < count ? line.Creature : line.Last != Creatures.None && along >= line.Rule.WithLeast && m == count + along - 1 ? line.Last : line.With, memberTiles[pick].X, memberTiles[pick].Y);
            Array.Copy(memberTiles, pick + 1, memberTiles, pick, left - pick - 1);
            left--;
        }
    }

    void Put(ushort creature, int x, int y)
    {
        // (Once in very many it is the same in gold: decision 0270. Chance is asked only for one that could be.)
        if (Creatures.Of(creature).Golden is { Length: > 0 } golden && IsGolden()) creature = Creatures.Named(golden)!.Id;
        s.Mobs.Spawn(creature, (x + 0.5) * World.TS, (y + 0.5) * World.TS, roaming: true);
        Came++;
    }

    // The tiles the rest of a group may stand on, in reading order: how many there are.
    int MembersTiles(SpawnLine line, int x, int y, int px, int py)
    {
        if (++groupStamp == int.MaxValue)
        {
            Array.Clear(groupStamps);
            groupStamp = 1;
        }
        int head = 0, tail = 0, middle = GroupReach * GroupSide + GroupReach;
        groupStamps[middle] = groupStamp;
        groupQueue[tail++] = middle;
        while (head < tail)
        {
            int at = groupQueue[head++];
            int lx = at % GroupSide, ly = at / GroupSide;
            for (int k = 0; k < 4; k++)
            {
                int nx = lx + (k == 0 ? 1 : k == 1 ? -1 : 0), ny = ly + (k == 2 ? 1 : k == 3 ? -1 : 0);
                if (nx < 0 || nx >= GroupSide || ny < 0 || ny >= GroupSide || groupStamps[ny * GroupSide + nx] == groupStamp) continue;
                if (line.Small ? !Airy(line, x + nx - GroupReach, y + ny - GroupReach) : Body.Blocked(s.World, x + nx - GroupReach, y + ny - GroupReach)) continue;
                groupStamps[ny * GroupSide + nx] = groupStamp;
                groupQueue[tail++] = ny * GroupSide + nx;
            }
        }
        int found = 0;
        for (int i = 0; i < GroupSide * GroupSide; i++)
        {
            if (i == middle || groupStamps[i] != groupStamp) continue;
            int tx = x + i % GroupSide - GroupReach, ty = y + i / GroupSide - GroupReach;
            if (InBand(tx, ty, px, py) && (line.Small ? Airy(line, tx, ty) : Standable(tx, ty)) && Fits(line, tx, ty)) memberTiles[found++] = (tx, ty);
        }
        return found;
    }
}
