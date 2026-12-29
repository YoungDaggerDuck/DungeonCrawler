// What the hollows of the harder rock give (milestone 25, decision 0182; Items.cs is the hub, and has their numbers): what grows there and what lies in its stone, all of which can be set down again at home; stone that was wood, to build with; and crystals, gems and flowers
// of stone in four colours. A crystal set on rock grows into a small lamp. The gems are for rings and charms, once there is somebody who sets them (the plan's step 5): until then whoever trades buys them.

namespace Game.Content;

public static partial class Items
{
    static ItemKind[] OfTheHollows() =>
    [
        new() { Id = CavePearl, Name = "cave-pearl", Title = "Cave pearl", Worth = 45, Says = "Dripping water rolled it round and round until it was round" },
        new() { Id = Dewleaf, Name = "dewleaf", Title = "Dewleaf", Plural = "Dewleaves", Places = "dewleaf", Worth = 7, Says = "The drop on it does not run off" },
        new() { Id = Cupleaf, Name = "cupleaf", Title = "Cupleaf", Plural = "Cupleaves", Places = "cupleaf", Worth = 7, Says = "It keeps the water it has caught" },
        new() { Id = CoralCup, Name = "coral-cup", Title = "Coral cup", Places = "coral-cup", Worth = 12, Says = "The one that flowers" },
        new() { Id = Curlfern, Name = "curlfern", Title = "Curlfern", Places = "curlfern", Worth = 9, Says = "As old as the slate, and rolled up like the shells in it" },
        new() { Id = StoneShell, Name = "stone-shell", Title = "Stone shell", Places = "stone-shell", Worth = 30, Says = "There was a sea here once" },
        new() { Id = OpalShell, Name = "opal-shell", Title = "Opal shell", Places = "opal-shell", Worth = 160, Says = "A shell that turned to opal" },
        new() { Id = StonePrint, Name = "stone-print", Title = "Print in stone", Plural = "Prints in stone", Places = "stone-print", Worth = 25, Says = "Something lay down in the mud, and got up again as stone" },
        new() { Id = GreatFossil, Name = "great-fossil", Title = "Great fossil", Stack = 5, Places = "great-fossil", Worth = 420, Says = "It takes a floor two tiles by two" },
        new() { Id = Stonewood, Name = "stonewood", Title = "Stonewood", Plural = "Stonewood", Worth = 12, Says = "It was a tree. It rings when one knocks on it" },
        new() { Id = Opal, Name = "opal", Title = "Opal", Worth = 140, Says = "A leaf, before" },
        new() { Id = StonewoodFloor, Name = "stonewood-floor", Title = "Stonewood floor", Plural = "Stonewood floor", Places = "stonewood-floor", Worth = 7 },
        new() { Id = StonewoodWall, Name = "stonewood-wall", Title = "Stonewood wall", Places = "stonewood-wall", Worth = 9 },
        .. Hues.Names.Select((hue, k) => new ItemKind { Id = (ushort)(CrystalFirst + k), Name = hue + "-crystal", Title = Hues.Titles[k] + " crystal", Places = "crystal-seed-" + hue, Worth = 22, Says = "Set on rock, it grows" }),
        .. Hues.Names.Select((hue, k) => new ItemKind { Id = (ushort)(GemFirst + k), Name = hue + "-gem", Title = Hues.Titles[k] + " gem", Worth = 180, Says = "Out of a round stone. Somebody who makes rings would know what to do with it" }),
        .. Hues.Names.Select((hue, k) => new ItemKind { Id = (ushort)(StoneFlowerFirst + k), Name = "stone-flower-" + hue, Title = Hues.Titles[k] + " stone flower", Places = "stone-flower-" + hue, Worth = 26, Says = "It opened once, and stayed so" }),
    ];
}
