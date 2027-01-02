// The firefly of the jar while it is out (Trinkets.Hand.cs; decision 0211): where it is, in art pixels; for how long it has been out; whether there is anything it leads to, and the tile that stands on; and whether it is there.

namespace Game.Sim;

public readonly record struct Firefly(double X, double Y, double For, bool Leads, int TileX, int TileY, bool There);
