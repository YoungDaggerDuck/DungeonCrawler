// A sea chart that has been unrolled (Shore.Calls.cs; decision 0168): the tile it was unrolled on, and which row of what it shows goes on the player's map next.

namespace Game.Sim;

public sealed record ShoreChart(int X, int Y, int Row);
