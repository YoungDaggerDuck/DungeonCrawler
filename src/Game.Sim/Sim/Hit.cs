// A hit, as it is handed to Fighting.Land (engine guide §8.5): how much harm, which way and how hard it pushes,
// and who did it. Blows, shots and bursts all make one. HitLanded is what is raised when one lands.

using Game.Content;

namespace Game.Sim;

/// <param name="Harm">Before armour and chance.</param>
/// <param name="PushX">The speed added to the target, in art pixels a second.</param>
/// <param name="By">Who did it. A shot's hits are its owner's.</param>
/// <param name="Slight">True for a small harm that comes again and again, as fire's does: it gives no moment of safety, or standing in a fire would keep off a blow (decision 0114).</param>
/// <param name="Breaks">True for one that puts off a blow somebody is making ready (decision 0171): something heavy, in hand.</param>
/// <param name="Deep">True for one in the back, by what goes deeper there (decision 0196).</param>
/// <param name="Within">True for harm that is in somebody already, fire or poison (decision 0256): neither armour nor a moment of safety keeps it off.</param>
/// <param name="Ails">What it leaves in the player, and for how many seconds (decision 0256).</param>
/// <param name="Flies">True for one out of the air, from a shot: it reaches whoever is up in a tower, and nothing else does (decision 0258).</param>
/// <param name="Cracks">True for a pick's: it cracks what is brittle (decision 0265).</param>
/// <param name="Cleaves">True for one to which armour, a shield and a shell are nothing (decision 0284).</param>
public readonly record struct Hit(double Harm, double PushX, double PushY, Being? By, bool Slight = false, bool Breaks = false, bool Deep = false, bool Within = false, Ailment Ails = Ailment.None, double AilsFor = 0, bool Flies = false, bool Cracks = false, bool Cleaves = false);

/// <summary>Raised once for every hit that lands. The number that floats up, the sound and the loot of what dies all listen to it.</summary>
/// <param name="Deep">It went deep, in a back; it put off the blow the target was making ready; it glanced off and did no harm: the client shows each (decision 0196).</param>
public readonly record struct HitLanded(Being Target, Being? By, double Harm, bool Killed, bool Deep = false, bool PutOff = false);
