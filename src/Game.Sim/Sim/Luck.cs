// Luck in the session's chance, in one place: how many of a thing come when a line gives a range (a group, later a
// yield), drawn only when there is a range, so that a line of one draws nothing.

using Engine;

namespace Game.Sim;

public static class Luck
{
    /// <summary>A count from least to most, both kept: drawn from the session's chance only when they differ.</summary>
    public static int Count(Mulberry32 random, int least, int most) => most <= least ? least : random.Between(least, most);
}
