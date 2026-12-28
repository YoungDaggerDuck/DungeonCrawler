// A line of the table of ores, resolved (BiomeRules.cs, decision 0187): its tiles by number and the salts it draws with, worked out once from its OreKind.

using Game.Content;

namespace Game.Gen;

/// <summary>Ore in one rock: `Lumps` are the small, the middling and the great, or none.</summary>
public sealed record OreRule(OreKind Kind, ushort Rock, ushort Vein, ushort Floor, ushort[] Lumps, int VeinSalt, int LumpSalt);
