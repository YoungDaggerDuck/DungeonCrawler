// What is worn of copper and of bronze (milestone 26, decision 0196; Items.cs is the hub, and has their numbers): the miner's set and the guard's, each three pieces, as they are tried on for the owner to choose.

namespace Game.Content;

public static partial class Items
{
    static ItemKind[] OfTheMetals() =>
    [
        new() { Id = LampCap, Name = "lamp-cap", Title = "Lamp cap", Stack = 1, Wear = Wear.Head, Armour = 3, Light = 3, Worth = 90, Says = "3 armour, and its lamp shines for you" },
        new() { Id = CandleHat, Name = "candle-hat", Title = "Candle hat", Stack = 1, Wear = Wear.Head, Armour = 3, Light = 3, Worth = 90, Says = "3 armour, and a candle that never burns down" },
        new() { Id = MoleCap, Name = "mole-cap", Title = "Mole cap", Stack = 1, Wear = Wear.Head, Armour = 3, Worth = 90, Says = "3 armour" },
        new() { Id = LampJacket, Name = "miners-jacket", Title = "Miner's jacket", Stack = 1, Wear = Wear.Body, Armour = 4, Worth = 120, Says = "4 armour" },
        new() { Id = QuiltedJacket, Name = "quilted-jacket", Title = "Quilted jacket", Stack = 1, Wear = Wear.Body, Armour = 4, Worth = 120, Says = "4 armour" },
        new() { Id = DiggersApron, Name = "diggers-apron", Title = "Digger's apron", Stack = 1, Wear = Wear.Body, Armour = 4, Worth = 120, Says = "4 armour" },
        new() { Id = CopperBoots, Name = "copper-boots", Title = "Copper-shod boots", Plural = "Copper-shod boots", Stack = 1, Wear = Wear.Legs, Armour = 3, Worth = 100, Says = "3 armour" },
        new() { Id = CrestedHelmet, Name = "crested-helmet", Title = "Crested helmet", Stack = 1, Wear = Wear.Head, Armour = 5, Worth = 200, Says = "5 armour" },
        new() { Id = OwlHelmet, Name = "owl-helmet", Title = "Owl helmet", Stack = 1, Wear = Wear.Head, Armour = 5, Worth = 200, Says = "5 armour" },
        new() { Id = WatchHat, Name = "watch-hat", Title = "Watchman's hat", Stack = 1, Wear = Wear.Head, Armour = 5, Worth = 200, Says = "5 armour" },
        new() { Id = Breastplate, Name = "breastplate", Title = "Breastplate", Stack = 1, Wear = Wear.Body, Armour = 7, Worth = 280, Says = "7 armour" },
        new() { Id = FeatherMail, Name = "feather-mail", Title = "Feather mail", Plural = "Feather mail", Stack = 1, Wear = Wear.Body, Armour = 7, Worth = 280, Says = "7 armour" },
        new() { Id = WatchCoat, Name = "watch-coat", Title = "Watchman's coat", Stack = 1, Wear = Wear.Body, Armour = 7, Worth = 280, Says = "7 armour" },
        new() { Id = BronzeGreaves, Name = "bronze-greaves", Title = "Bronze greaves", Plural = "Bronze greaves", Stack = 1, Wear = Wear.Legs, Armour = 5, Worth = 220, Says = "5 armour" },
    ];
}
