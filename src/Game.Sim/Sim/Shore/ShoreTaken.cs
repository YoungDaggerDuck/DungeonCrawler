// A square of the shore whose find the player has taken (Shore.Washes.cs; decision 0168; the squares are Game.Gen's Washed): on which tick (−1 if nothing comes there again), how often the sea has brought it something since, and whether that lies there now.

using Game.Content;

namespace Game.Sim;

public sealed record ShoreTaken(int X, int Y, FindLies Lies, long At, int Times = 0, bool Back = false);
