// A part of a fence's picture (ObjectArt.Fences.cs, decision 0110): rows of letters, and where the first of them lies,
// counted from the top left of the fence's own tile. A row may lie over the tile north of it or run on into the one south.

namespace Game.Art;

public sealed record FencePart(int X, int Y, string[] Rows);
