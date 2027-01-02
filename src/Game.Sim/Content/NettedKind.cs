// An insect or a small animal as it is once it is in a net (decision 0270): a line of Netted.cs. Creatures.Small.cs says how it lives.

namespace Game.Content;

/// <param name="Creature">Which it is, by name; what it is in the bag has the same with "caught-" before it.</param>
/// <param name="Title">What it is called.</param>
/// <param name="Plural">And more than one of them.</param>
/// <param name="Worth">What one of them is worth, in tenths of a coin, as everything is (ItemKind.Worth).</param>
/// <param name="Hint">Where somebody would look for it, for the page of one not caught yet.</param>
/// <param name="Says">What Linnea has written about it.</param>
/// <param name="Golden">True for one of the golden ones, which the book does not count on.</param>
public sealed record NettedKind(string Creature, string Title, string Plural, int Worth, string Hint, string Says, bool Golden = false);
