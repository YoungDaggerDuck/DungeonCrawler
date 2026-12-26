// What somebody may have to sell at the tavern (decision 0146): a line of TavernWares.cs. How many they bring is drawn anew each time they come.

namespace Game.Content;

/// <param name="Item">The item, by its name.</param>
/// <param name="Price">What one of it costs, in coins.</param>
/// <param name="Least">The fewest and the most they bring of it.</param>
/// <param name="Of">How likely they are to have it at all, of ten.</param>
public sealed record TavernWare(string Item, int Price, int Least, int Most, int Of = 10);
