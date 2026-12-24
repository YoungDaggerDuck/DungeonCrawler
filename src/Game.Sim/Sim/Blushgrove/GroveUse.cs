// One thing one can use in the Blushgrove, as it can be used now (Blushgrove.Uses.cs finds them; GroveSpot.cs says what there is).

namespace Game.Sim;

/// <summary>One of them, as it can be used now: which, where its foot is in the world's art pixels, and how broad and how high it is seen, for a click on the thing itself.</summary>
public readonly record struct GroveUse(GroveSpot Spot, int Index, double X, double Y, double Wide, double High);
