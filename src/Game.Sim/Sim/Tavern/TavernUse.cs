// One thing at the tavern as it can be used just now (TavernThing.cs says what there is, Tavern.Uses.cs finds them): which of its kind it is (a person by their number, a seat by its place in AmberhollowPlan.Spots), where its foot is in the world, and how
// large it is seen: for a pointer, and for the line of light round it.

namespace Game.Sim;

public readonly record struct TavernUse(TavernThing Thing, int Index, double X, double Y, double Wide, double High);
