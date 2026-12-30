// A way over the water of a natural place, from its shore to the island in it (RingedRule.Crossing, decision 0230): stones to step on, say. Gen/Forms/Crossing.cs lays it.

namespace Game.Content;

/// <param name="Letter">What it is laid of, a tile each.</param>
/// <param name="Over">What it is laid over: the water.</param>
/// <param name="Island">What it leads to: a letter on the island.</param>
/// <param name="Least">How many tiles of it there are to be, at the least and at the most: of all the ways ashore the one nearest to a number between. It winds, so it is longer than it would have to be.</param>
public sealed record RingCrossing(char Letter, char Over, char Island, int Least, int Most);
