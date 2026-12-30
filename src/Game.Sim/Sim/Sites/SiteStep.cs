// A stone in the water that somebody has stepped on (Sites.Steps.cs; decision 0230): which, by its tile, and for how long that is ago, in seconds.

namespace Game.Sim;

public readonly record struct SiteStep(int X, int Y, double For);
