// What somebody has thrown into a hot spring (Sites.Bath.cs): onto which tile, what it leans to (Brews.Savour), and for how many seconds the water keeps its colour yet.

using Game.Content;

namespace Game.Sim;

public sealed record SiteSteep(int X, int Y, MealKind What, double Left);
