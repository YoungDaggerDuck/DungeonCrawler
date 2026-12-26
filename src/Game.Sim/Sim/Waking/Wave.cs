// One line of the floor's blocks sent up by the waking stone (Waking.Hunger.cs; decision 0122): the two signs of the lock it runs between, by their places in the round, and the seconds since
// they began to flash. Which tiles it raises is worked out from the two (Waking.LineOf), and how many are up from the seconds.

namespace Game.Sim;

/// <param name="From">The sign it begins at.</param>
/// <param name="To">The sign it ends at.</param>
/// <param name="For">Seconds since they began to flash.</param>
/// <param name="Risen">How many of its tiles have had their turn so far.</param>
/// <param name="Up">Which of them came up, a bit for each: not where something stood in the way.</param>
public readonly record struct Wave(int From, int To, double For, int Risen, int Up)
{
    /// <summary>Whether the tile at a place along it came up.</summary>
    public bool Rose(int i) => (Up >> i & 1) != 0;
}
