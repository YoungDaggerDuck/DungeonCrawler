// A lit, closed home (Spawning.cs is the hub): nothing comes in a place the player has walled in and lit. Once a line
// has won at a place, the tiles feet can reach from it are flooded, 4-connected as bodies move, so that two walls
// meeting only at their corners keep it in. It has not closed if it passes HomeMost tiles, goes more than HomeReach
// tiles across or down from the place, or comes to a tile in no chunk (the world goes on there). If it closes and a
// tile in it holds something that gives light, the place is a lit, closed home, and nothing comes. A fence stops feet,
// so a fence is a door that holds. The beat ends at its first flood, whatever it found. Its buffers are kept, so a
// flood allocates nothing.

using Game.Content;

namespace Game.Sim;

public sealed partial class Spawning
{
    /// <summary>The most tiles a home may have, and the farthest across or down from the place it may reach.</summary>
    public const int HomeMost = 2048, HomeReach = 48;

    const int HomeSide = 2 * HomeReach + 1;

    // A stamp for each tile of the square round the place, and the tiles waiting, as places in that square.
    readonly int[] homeStamps = new int[HomeSide * HomeSide];
    readonly int[] homeQueue = new int[HomeMost];
    int homeStamp;

    /// <summary>A counter for tests, a session's own: places flooded to see whether they were in a home.</summary>
    public int Flooded { get; private set; }

    // True if a place is in a lit, closed home.
    bool InLitHome(int x, int y)
    {
        Flooded++;
        if (++homeStamp == int.MaxValue)
        {
            Array.Clear(homeStamps);
            homeStamp = 1;
        }
        int head = 0, tail = 0;
        homeStamps[HomeReach * HomeSide + HomeReach] = homeStamp;
        homeQueue[tail++] = HomeReach * HomeSide + HomeReach;
        bool lit = false;
        while (head < tail)
        {
            int at = homeQueue[head++];
            int tx = x + at % HomeSide - HomeReach, ty = y + at / HomeSide - HomeReach;
            if (Tiles.Of(s.World.GetTile(TileLayer.Object, tx, ty)).Light != null) lit = true;
            for (int k = 0; k < 4; k++)
            {
                int nx = tx + (k == 0 ? 1 : k == 1 ? -1 : 0), ny = ty + (k == 2 ? 1 : k == 3 ? -1 : 0);
                int lx = nx - x + HomeReach, ly = ny - y + HomeReach;
                bool inside = lx >= 0 && lx < HomeSide && ly >= 0 && ly < HomeSide;
                if (inside && homeStamps[ly * HomeSide + lx] == homeStamp) continue;
                if (s.World.ChunkAt(nx, ny) == null) return false;
                if (Body.Blocked(s.World, nx, ny)) continue;
                if (!inside || tail == HomeMost) return false;
                homeStamps[ly * HomeSide + lx] = homeStamp;
                homeQueue[tail++] = ly * HomeSide + lx;
            }
        }
        return lit;
    }
}
