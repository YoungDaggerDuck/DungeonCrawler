// Where a torn map says a chest lies (Kit.Map.cs, decision 0236), in tiles, and whether the ground there has been marked: the tile is settled once the world there is made.

namespace Game.Sim;

public readonly record struct BuriedAt(int X, int Y, bool Marked);
