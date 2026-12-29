// Something that stands in a raven camp (CampPlan.cs; decision 0216): which tile, the west end of its front row, in tiles from the camp's corner, and from which stage of the camp it is there.

namespace Game.Content;

public readonly record struct CampThing(string Tile, int X, int Y, int Stage);
