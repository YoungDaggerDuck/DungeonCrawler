// What ore is made into (decisions 0189 and 0203; Items.cs is the hub, and has their numbers): bars, out of the furnace; the furnace, the anvil, the bellows and the jeweller's bench themselves, to be set down wherever one likes; and what lies in the
// harder rock beside metal: coal, lodestone and the gems.

namespace Game.Content;

public static partial class Items
{
    static ItemKind[] OfTheOres() =>
    [
        new() { Id = CopperBar, Name = "copper-bar", Title = "Copper bar", Worth = 35 },
        new() { Id = BronzeBar, Name = "bronze-bar", Title = "Bronze bar", Worth = 60 },
        new() { Id = IronBar, Name = "iron-bar", Title = "Iron bar", Worth = 90 },
        new() { Id = SteelBar, Name = "steel-bar", Title = "Steel bar", Worth = 150, Says = "Iron, with coal in it" },
        new() { Id = Furnace, Name = "furnace", Title = "Furnace", Places = "furnace", Stack = 20, Worth = 20 },
        new() { Id = Anvil, Name = "anvil", Title = "Anvil", Places = "anvil", Stack = 20, Worth = 300 },
        new() { Id = Bellows, Name = "bellows", Title = "Bellows", Plural = "Bellows", Places = "bellows", Stack = 20, Worth = 150, Says = "Set it beside a furnace, and its fire goes white" },
        new() { Id = GemBench, Name = "jewellers-bench", Title = "Jeweller's bench", Plural = "Jeweller's benches", Places = "jewellers-bench", Stack = 20, Worth = 260, Says = "For rings, and for whatever else is small" },
        new() { Id = Coal, Name = "coal", Title = "Coal", Plural = "Coal", Worth = 14, Says = "Burns hotter than wood ever did" },
        new() { Id = Lodestone, Name = "lodestone", Title = "Lodestone", Worth = 70, Says = "It wants to be near iron" },
        .. Gems.Names.Select((name, k) => new ItemKind { Id = (ushort)(FirstGem + k), Name = name, Title = Gems.Titles[k], Plural = name switch { "ruby" => "Rubies", "topaz" => "Topazes", _ => Gems.Titles[k] + "s" }, Worth = 180, Says = "It wants a ring" }),
    ];
}
