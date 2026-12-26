// The open ground round a structure (decision 0053, the owner's asking): a structure stands in ground that looks lived
// in, never sealed in the rock. Before each of its doors whose way out is ground that opens there is a clearing: an
// open blob round the tile Step out of the door, and a smaller lobe beside it, a step further out and to one side,
// the side hashed from the door. And round it, a few bays: hollows against its edge, one to so many tiles of it, each
// at a place along the edge hashed from the structure, a tile or two out and a few tiles across, so that they touch it
// in a few places and the rock comes up to it between them; never a strip along a whole side. The Ways pass opens
// both where it opens the plan's or the plot's chambers and hollows, their edges wandered by the same noise, so none
// is a disc. A structure is laid over them; they open only its '?' that reach its edge, never a pocket it walls in
// (Laid.Hugs, Laid.Shuts). Caves and passages may come near it without joining it: what joins it is a passage, if one
// goes clear (Joining.cs), and else it stands behind rock that a pick of its time breaks.
//
// The numbers are by feel (docs/work/m13-structures/owner.md): the owner may change them.

using Engine;

namespace Game.Gen;

public static class Clearing
{
    /// <summary>How far out of a door the middle of its clearing is, and the clearing's radius.</summary>
    public const int Step = 3, Radius = 3;

    /// <summary>How much further out the lobe's middle is, how far to one side, and its radius.</summary>
    public const int LobeFurther = 1, LobeAside = 2, LobeRadius = 2;

    /// <summary>
    /// A bay to so many tiles of a structure's edge (one at least); how far out of the edge its middle is, at least and
    /// at most; and its radius, at least and at most.
    /// </summary>
    public const int BayEvery = 24, BayNearest = 1, BayFarthest = 2, BaySmallest = 2, BayLargest = 3;

    /// <summary>The farthest a bay reaches past a structure's edge, as far as it can wander, in tiles, across or down.</summary>
    public const int AroundReach = BayFarthest + BayLargest + 2;

    /// <summary>
    /// The bays round a rectangle of tiles, from (x, y), so wide and high: spread along its edge, each at a place hashed
    /// with the salt, a tile or two out, of a radius of two or three. One number is hashed for the rectangle, then each
    /// bay's place, distance out and radius from its index and a role of their own, so no two of them read the same bits
    /// (milestone 13's last review; generation version 60).
    /// </summary>
    public static List<Chamber> BaysOf(int x, int y, int width, int height, int salt)
    {
        int edge = 2 * (width + height), count = Math.Max(1, edge / BayEvery), stretch = edge / count;
        int own = unchecked((int)Hash.Bits(x, y, salt));
        var bays = new List<Chamber>(count);
        for (int i = 0; i < count; i++)
        {
            int along = i * stretch + Hash.Below(i, 0, own, stretch);
            int out_ = BayNearest + Hash.Below(i, 1, own, BayFarthest - BayNearest + 1);
            int radius = BaySmallest + Hash.Below(i, 2, own, BayLargest - BaySmallest + 1);
            // Along the top edge, then down the east, back along the bottom and up the west.
            (int bx, int by) = along < width ? (x + along, y - out_)
                : along < width + height ? (x + width - 1 + out_, y + along - width)
                : along < 2 * width + height ? (x + width - 1 - (along - width - height), y + height - 1 + out_)
                : (x - out_, y + height - 1 - (along - 2 * width - height));
            bays.Add(new Chamber(bx, by, radius, false));
        }
        return bays;
    }

    /// <summary>The clearing before a door: its blob and its lobe, the lobe's side from a hash of the door and a salt.</summary>
    public static (Chamber Blob, Chamber Lobe) Before(Door door, int salt)
    {
        (int x, int y) = door.Out(Step);
        int side = Hash.Below(door.X, door.Y, salt, 2) * 2 - 1;
        // A step to one side of the way out: across if it goes down, down if it goes across.
        (int ax, int ay) = (door.Dy * side, door.Dx * side);
        (int lx, int ly) = door.Out(Step + LobeFurther);
        return (new Chamber(x, y, Radius, false), new Chamber(lx + ax * LobeAside, ly + ay * LobeAside, LobeRadius, false));
    }

    /// <summary>
    /// True if a door's way out and the middle of its clearing are ground that opens there, as the caller says: the
    /// tiles out to Step, and every tile round the middle. The rest of the clearing opens where it may.
    /// </summary>
    public static bool Fit(Door door, Func<int, int, bool> ground)
    {
        for (int step = 1; step < Step; step++)
        {
            (int x, int y) = door.Out(step);
            if (!ground(x, y)) return false;
        }
        (int mx, int my) = door.Out(Step);
        for (int dy = -1; dy <= 1; dy++)
            for (int dx = -1; dx <= 1; dx++)
                if (!ground(mx + dx, my + dy)) return false;
        return true;
    }

    /// <summary>The clearings before every door of a structure whose clearing fits, in the order of its doors, blob then lobe.</summary>
    public static void Add(Laid laid, Func<int, int, bool> ground, int salt, List<Chamber> clearings)
    {
        foreach (Door door in laid.Doors)
        {
            if (!Fit(door, ground)) continue;
            (Chamber blob, Chamber lobe) = Before(door, salt);
            clearings.Add(blob);
            clearings.Add(lobe);
        }
    }
}
