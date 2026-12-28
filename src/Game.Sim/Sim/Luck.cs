// Luck in the session's chance, in one place: how many of a thing come when a line gives a range (a group, a yield),
// drawn only when there is a range, so that a line of one draws nothing; the salt of a chain of growth's lots; and fresh
// luck stirred into the
// session's random state as a world is opened (decision 0064). A stir reaches the session's chance alone, never the
// plan's generators, so the world's layout never moves.

using Engine;

namespace Game.Sim;

public static class Luck
{
    /// <summary>The salt a stir is mixed in with.</summary>
    public const int StirSalt = 0x5717;

    /// <summary>
    /// The salt the next lot of a chain of growth is made from the last with (Growth, decision 0065): a firing draws no
    /// chance, so a chain that fires as its chunk comes back fires as it would have near.
    /// </summary>
    public const int ChainSalt = 0xC4A1;

    /// <summary>A random state with a stir mixed in: for a given stir, each state gives another.</summary>
    public static uint Stirred(uint state, uint stir) => Hash.Bits(unchecked((int)state), unchecked((int)stir), StirSalt);

    /// <summary>One time in so many: drawn from the session's chance only when it is not every time, nor never.</summary>
    public static bool One(Mulberry32 random, int oneIn) => oneIn == 1 || (oneIn > 1 && random.Below(oneIn) == 0);

    /// <summary>A count from least to most, both kept: drawn from the session's chance only when they differ.</summary>
    public static int Count(Mulberry32 random, int least, int most) => most <= least ? least : random.Between(least, most);
}
