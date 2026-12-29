// What ore is made into (milestone 26, decision 0189; Items.cs is the hub, and has their numbers): bars, out of the furnace, and the furnace and the anvil themselves, to be set down wherever one likes.

namespace Game.Content;

public static partial class Items
{
    static ItemKind[] OfTheOres() =>
    [
        new() { Id = CopperBar, Name = "copper-bar", Title = "Copper bar", Worth = 35 },
        new() { Id = BronzeBar, Name = "bronze-bar", Title = "Bronze bar", Worth = 60 },
        new() { Id = Furnace, Name = "furnace", Title = "Furnace", Places = "furnace", Stack = 20, Worth = 20 },
        new() { Id = Anvil, Name = "anvil", Title = "Anvil", Places = "anvil", Stack = 20, Worth = 300 },
    ];
}
