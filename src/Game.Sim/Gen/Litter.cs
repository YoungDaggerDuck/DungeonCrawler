// A loose rule, resolved for generation (BiomeRules.cs): the object, the ground it lies on (0 for any), where it
// lies, the wall it lies beside, how often and its salt, worked out once from its LooseRule.

using Game.Content;

namespace Game.Gen;

public sealed record Litter(ushort Object, ushort Ground, LooseWhere Where, ushort Beside, int OneIn, int Salt);
