// The rock round a place, resolved (Content's Girdle, Girdles.cs): its wall, the ground under that, and what the wind lays over it.

using Game.Content;

namespace Game.Gen;

public sealed record GirdleRule(Girdle Kind, ushort Wall, ushort Ground, ushort Blown);
