// A life rule, resolved for generation (BiomeRules.cs): the creature, how often and its salt, worked out once
// from its LifeRule.

namespace Game.Gen;

public sealed record Living(ushort Creature, int OneIn, int Salt);
