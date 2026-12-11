// What the world's one door says when a tile changes: the place, and the tile and its state before and after.

using Game.Content;

namespace Game.Worlds;

public readonly record struct TileChange(TileLayer Layer, int X, int Y, ushort Before, byte StateBefore, ushort After, byte StateAfter);
