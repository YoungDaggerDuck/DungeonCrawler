// One thing somebody of the tavern may ask for on the board (decision 0147): a line of TavernWishes.cs.

namespace Game.Content;

/// <param name="Name">What a save calls it.</param>
/// <param name="Who">Whose wish it is.</param>
/// <param name="Kind">What is asked for.</param>
/// <param name="What">Which item, which creature, or which place (a structure), by its name.</param>
/// <param name="Least">How many of it at the least; 1 for a place.</param>
/// <param name="Most">How many at the most.</param>
/// <param name="Pays">What they give for the least of it, in coins; for more in proportion, and for a place more the further off it is.</param>
/// <param name="Title">What stands at the head of the note; {0} is how many, as a word.</param>
/// <param name="Words">What they have written.</param>
/// <param name="Thanks">What they say when it is done, a sign of how before it, as everything that is said here.</param>
/// <param name="Gift">An item they give with it, by its name; none if it is empty.</param>
/// <param name="Gifts">How many of that.</param>
/// <param name="Sketch">What is drawn on it instead of a picture of what is asked for.</param>
public sealed record TavernWish(string Name, Folk Who, TavernWishKind Kind, string What, int Least, int Most, int Pays, string Title, string Words, string Thanks, string Gift = "", int Gifts = 1, TavernSketch Sketch = TavernSketch.None);
