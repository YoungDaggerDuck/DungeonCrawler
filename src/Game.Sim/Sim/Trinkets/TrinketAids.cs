// What the useful things for iron and steel keep from one tick to the next (Trinkets.Aids.cs, decision 0286): a part of what a save holds of the player's trinkets.

namespace Game.Sim;

/// <param name="Straight">For how long they have gone straight on, in seconds, as far as it matters to a runner's belt.</param>
/// <param name="WayX">And which way: a step of one, or nothing while they stand.</param>
/// <param name="WayY">The same, down.</param>
/// <param name="Blows">How many blows have come to a kite shield since the last that did nothing.</param>
/// <param name="Gulped">How many gulps are gone out of their flask.</param>
/// <param name="Clean">For how long yet nothing burns or poisons them, in seconds.</param>
public readonly record struct TrinketAids(double Straight, double WayX, double WayY, int Blows, int Gulped, double Clean);
