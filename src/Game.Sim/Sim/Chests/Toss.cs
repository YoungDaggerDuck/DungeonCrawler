// Something on its way between the player and a chest nearby by itself (Chests.Nearby.cs; decision 0208), for the client to show (Rendering/Scene.Tosses.cs): in the simulation it is there already.

namespace Game.Sim;

/// <param name="Item">What flies; how many of it is not seen.</param>
/// <param name="FromX">Where from, and to where, in art pixels: at the player's feet, and at the foot of the chest.</param>
/// <param name="Nth">The how many-th of its stroke it is: they fly one after another.</param>
/// <param name="Back">True if it comes out of a chest.</param>
public readonly record struct Toss(ushort Item, double FromX, double FromY, double ToX, double ToY, int Nth, bool Back);
