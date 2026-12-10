// A hit, as it is handed to Fighting.Land (engine guide §8.5): how much harm, which way and how hard it pushes,
// and who did it. Blows, shots and bursts all make one. HitLanded is what is raised when one lands.

namespace Game.Sim;

/// <param name="Harm">Before armour and chance.</param>
/// <param name="PushX">The speed added to the target, in art pixels a second.</param>
/// <param name="By">Who did it. A shot's hits are its owner's.</param>
public readonly record struct Hit(double Harm, double PushX, double PushY, Being? By);

/// <summary>Raised once for every hit that lands. The number that floats up, the sound and the loot of what dies all listen to it.</summary>
public readonly record struct HitLanded(Being Target, Being? By, double Harm, bool Killed);
