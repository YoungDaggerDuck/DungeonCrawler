// A roof that will not hold for ever (Sites.Roof.cs; decision 0231): over which room, by the tile in its middle; how much of what holds it up has been taken; and for how long it has been giving way, in seconds, below nought while it holds.

namespace Game.Sim;

public readonly record struct SiteRoof(int X, int Y, int Taken, double Gives);

/// <summary>A stone on its way down from it: where it will strike, in art pixels, and for how long it has been coming, in seconds (below nought: not yet).</summary>
public readonly record struct SiteStone(double X, double Y, double For);
