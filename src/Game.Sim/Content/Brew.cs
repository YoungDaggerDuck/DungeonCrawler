// What came of three things in the hermit's kettle (Brews.cs; decision 0215): what it looks like, what it does to whoever drinks it and for how many seconds, and what he says to it.

namespace Game.Content;

public readonly record struct Brew(int Look, MealKind Meal, double For, string Says);
