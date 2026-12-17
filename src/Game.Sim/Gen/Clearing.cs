// The open ground round a structure (decision 0053, the owner's asking): a structure stands in ground that looks lived
// in, never sealed in the rock. Before each of its doors whose way out is ground that opens there is a clearing: an
// open blob round the tile Step out of the door, and a smaller lobe beside it, a step further out and to one side,
// the side hashed from the door; and round everything it writes, the ground is open for Around tiles on the mean, in
// long bays and stretches where the rock comes up to it.
// The Ways pass opens both where it opens the plan's or the plot's chambers and hollows, their edges wandered by the
// same noise, so neither is ever a disc nor a frame. A structure is laid over its own clearings, which open only its
// '?' and the cave round it. Caves and passages may come near it without joining it: what joins it is a passage, if
// one goes clear (Joining.cs), and else it stands behind rock that a pick of its time breaks.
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
    /// How far round what a structure writes the ground is open, on the mean; how much more or less in long bays, by
    /// a noise of so many tiles a wave, before the wander moves it a little more: so in places the rock comes up to
    /// its walls, and in others it stands back four tiles.
    /// </summary>
    public const double Around = 1.5, Bays = 1.5, BayWavelength = 8;

    /// <summary>The farthest from what it writes that the open ground round a structure reaches, in tiles, across or down.</summary>
    public const int AroundReach = 5;

    /// <summary>How far round what a structure writes the ground is open at a tile, its edge moved by so much wander (Laid.Hugs).</summary>
    public static double AroundAt(Plan plan, int x, int y, double wander) =>
        Around + wander + Bays * (Noise.VNoise(x / BayWavelength, y / BayWavelength, plan.Seed ^ Parts.ClearingBays) - 0.5) * 2;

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
