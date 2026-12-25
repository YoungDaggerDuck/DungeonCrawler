// A place of the world the player has found, for their map (Chart.cs, decision 0155): which kind of place it is, by its name in Structures.cs, and where it lies, in tiles.

namespace Game.Sim;

public readonly record struct ChartPlace(string Name, int X, int Y, int Wide, int High)
{
    /// <summary>The tile its picture stands on.</summary>
    public (int X, int Y) Middle => (X + Wide / 2, Y + High / 2);
}
