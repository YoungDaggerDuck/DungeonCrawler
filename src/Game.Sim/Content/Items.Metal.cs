// What is worn and swung of copper and of bronze (milestone 26, decision 0196; Items.cs is the hub, and has their numbers): the miner's set and the guard's, each three pieces, and six kinds of weapon, as they are tried on for the owner to choose.

namespace Game.Content;

public static partial class Items
{
    static ItemKind[] OfTheMetals() =>
    [
        new() { Id = LampCap, Name = "lamp-cap", Title = "Lamp cap", Stack = 1, Set = "miner", Wear = Wear.Head, Armour = 3, Light = 3, Worth = 90, Says = "3 armour, and its lamp shines for you" },
        new() { Id = CandleHat, Name = "candle-hat", Title = "Candle hat", Stack = 1, Set = "miner", Wear = Wear.Head, Armour = 3, Light = 3, Worth = 90, Says = "3 armour, and a candle that never burns down" },
        new() { Id = MoleCap, Name = "mole-cap", Title = "Mole cap", Stack = 1, Set = "miner", Wear = Wear.Head, Armour = 3, Worth = 90, Says = "3 armour" },
        new() { Id = LampJacket, Name = "miners-jacket", Title = "Miner's jacket", Stack = 1, Set = "miner", Wear = Wear.Body, Armour = 4, Worth = 120, Says = "4 armour" },
        new() { Id = QuiltedJacket, Name = "quilted-jacket", Title = "Quilted jacket", Stack = 1, Set = "miner", Wear = Wear.Body, Armour = 4, Worth = 120, Says = "4 armour" },
        new() { Id = DiggersApron, Name = "diggers-apron", Title = "Digger's apron", Stack = 1, Set = "miner", Wear = Wear.Body, Armour = 4, Worth = 120, Says = "4 armour" },
        new() { Id = CopperBoots, Name = "copper-boots", Title = "Copper-shod boots", Plural = "Copper-shod boots", Stack = 1, Set = "miner", Wear = Wear.Legs, Armour = 3, Worth = 100, Says = "3 armour" },
        new() { Id = CrestedHelmet, Name = "crested-helmet", Title = "Crested helmet", Stack = 1, Set = "guard", Wear = Wear.Head, Armour = 5, Worth = 200, Says = "5 armour" },
        new() { Id = OwlHelmet, Name = "owl-helmet", Title = "Owl helmet", Stack = 1, Set = "guard", Wear = Wear.Head, Armour = 5, Worth = 200, Says = "5 armour" },
        new() { Id = WatchHat, Name = "watch-hat", Title = "Watchman's hat", Stack = 1, Set = "guard", Wear = Wear.Head, Armour = 5, Worth = 200, Says = "5 armour" },
        new() { Id = Breastplate, Name = "breastplate", Title = "Breastplate", Stack = 1, Set = "guard", Wear = Wear.Body, Armour = 7, Worth = 280, Says = "7 armour" },
        new() { Id = FeatherMail, Name = "feather-mail", Title = "Feather mail", Plural = "Feather mail", Stack = 1, Set = "guard", Wear = Wear.Body, Armour = 7, Worth = 280, Says = "7 armour" },
        new() { Id = WatchCoat, Name = "watch-coat", Title = "Watchman's coat", Stack = 1, Set = "guard", Wear = Wear.Body, Armour = 7, Worth = 280, Says = "7 armour" },
        new() { Id = BronzeGreaves, Name = "bronze-greaves", Title = "Bronze greaves", Plural = "Bronze greaves", Stack = 1, Set = "guard", Wear = Wear.Legs, Armour = 5, Worth = 220, Says = "5 armour" },
        .. ArmsOf("copper", "Copper", bronze: false, worth: 90), .. ArmsOf("bronze", "Bronze", bronze: true, worth: 210),
    ];

    // The eight of one metal, in the order Arm counts them.
    static ItemKind[] ArmsOf(string metal, string title, bool bronze, int worth) =>
    [
        new() { Id = Arm(0, bronze), Name = metal + "-sword", Title = title + " sword", Stack = 1, Swing = 0.55, Blow = metal + "-sword", Worth = worth, Says = "Sweeps all before you" },
        new() { Id = Arm(1, bronze), Name = metal + "-broadsword", Title = title + " broadsword", Stack = 1, Swing = 0.55, Blow = metal + "-sword", Worth = worth, Says = "Sweeps all before you" },
        new() { Id = Arm(2, bronze), Name = metal + "-hook-sword", Title = title + " hook sword", Stack = 1, Swing = 0.55, Blow = metal + "-sword", Worth = worth, Says = "Sweeps all before you" },
        new() { Id = Arm(3, bronze), Name = metal + "-dagger", Title = title + " dagger", Stack = 1, Swing = 0.28, Blow = metal + "-dagger", Worth = worth / 2, Says = "Quick, and twice as deep in a back" },
        new() { Id = Arm(4, bronze), Name = metal + "-spear", Title = title + " spear", Stack = 1, Swing = 0.62, Blow = metal + "-spear", Worth = worth, Says = "Reaches two tiles, and all who stand in line" },
        new() { Id = Arm(5, bronze), Name = metal + "-hammer", Title = title + " hammer", Stack = 1, Swing = 0.95, Blow = metal + "-hammer", Worth = worth + 20, Says = "Slow. Whoever it meets forgets their attack" },
        new() { Id = Arm(6, bronze), Name = metal + "-axe", Title = title + " axe", Stack = 1, Swing = 0.6, Fells = bronze ? 700 : 345, Blow = metal + "-axe", Worth = worth, Says = bronze ? "Fells a tree in one stroke" : "Fells a tree in two strokes" },
        new() { Id = Arm(7, bronze), Name = metal + "-bow", Title = title + " bow", Stack = 1, Swing = 0.34, Shoots = metal + "-arrow", Worth = worth, Says = "Farther and harder than a wooden one" },
    ];
}
