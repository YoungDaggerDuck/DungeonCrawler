// A great bell that has been rung (Sites.Bell.cs; decision 0234): the tile it hangs over, and how long ago that is, in seconds.

namespace Game.Sim;

public readonly record struct SiteBell(int X, int Y, double For);
