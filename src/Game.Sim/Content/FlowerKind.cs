// One flower of Agnete's green book (Flowers.cs; decision 0158).

namespace Game.Content;

/// <param name="Is">Which it is.</param>
/// <param name="Name">What a save calls it, and the item it is held up as when it is found.</param>
/// <param name="Title">What the book calls it.</param>
/// <param name="Hint">What stands on its empty page, in Agnete's hand.</param>
/// <param name="Says">What stands beside it once it is pressed there.</param>
/// <param name="Home">What is said of one in a pot, to set down where one lives.</param>
public sealed record FlowerKind(Flower Is, string Name, string Title, string Hint, string Says, string Home);
