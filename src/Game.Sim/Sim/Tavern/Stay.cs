// A bed taken at the tavern (decision 0141): who, from when until when, in hours since the first midnight, and which bed, by its place in AmberhollowPlan.Spots. TavernState holds them; Tavern.Days.cs says who comes. Saved and hashed.

using Game.Content;

namespace Game.Sim;

public readonly record struct Stay(Folk Who, double From, double Until, int Bed);
