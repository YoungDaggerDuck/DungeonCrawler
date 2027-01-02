// What the rare things the player wears have still to wait for, and what of them is under way (Trinkets.Rares.cs, decision 0284): a part of what a save holds of their trinkets.

namespace Game.Sim;

/// <param name="Vase">How long until a glued vase is whole again, in seconds; 0 while it is.</param>
/// <param name="Hop">How long until they hop out of a shot's way again.</param>
/// <param name="Rime">How long until cold goes out from them again.</param>
/// <param name="Known">For how long yet the dead know them for who they are, whatever they wear.</param>
/// <param name="Sack">For how long they have walked since there was a coin in the sack.</param>
/// <param name="Strokes">How many strokes of a powder pick have met something since it last went off.</param>
/// <param name="InJar">They are in the jar.</param>
public readonly record struct TrinketWaits(double Vase, double Hop, double Rime, double Known, double Sack, int Strokes, bool InJar);
