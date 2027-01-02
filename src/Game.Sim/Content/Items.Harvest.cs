// What the far lands give (decision 0282; Items.cs is the hub): what one digs there, picks, fells and is left by those who live there. Each land's own; most of it is for what will be made of it, and until then whoever trades pays for it. Some can be eaten, some thrown or set down as it is.
//
// The owner has seen all of it as pictures (the sheets of 2 January 2027). Numbers are first numbers, to be judged by feel. New ones only at the end.

namespace Game.Content;

public static partial class Items
{
    /// <summary>The first of them; the others after it, a land at a time.</summary>
    public static ushort Snowball => (ushort)(FirstNetted + Netted.All.Length);
    public static ushort Ice => (ushort)(Snowball + 1);
    public static ushort FrostShard => (ushort)(Snowball + 2);
    public static ushort Fur => (ushort)(Snowball + 3);
    public static ushort FrostDust => (ushort)(Snowball + 4);
    public static ushort PenguinDown => (ushort)(Snowball + 5);
    public static ushort Frostberries => (ushort)(Snowball + 6);
    public static ushort Saffron => (ushort)(Snowball + 7);
    public static ushort FirResin => (ushort)(Snowball + 8);
    public static ushort Peat => (ushort)(Snowball + 9);
    public static ushort Amber => (ushort)(Snowball + 10);
    public static ushort Cattail => (ushort)(Snowball + 11);
    public static ushort CottonGrass => (ushort)(Snowball + 12);
    public static ushort StriderQuill => (ushort)(Snowball + 13);
    public static ushort LanternBulb => (ushort)(Snowball + 14);
    public static ushort SporeDust => (ushort)(Snowball + 15);
    public static ushort GlowWing => (ushort)(Snowball + 16);
    public static ushort Fiddleheads => (ushort)(Snowball + 17);
    public static ushort StalkWood => (ushort)(Snowball + 18);
    public static ushort CapLeather => (ushort)(Snowball + 19);
    public static ushort SnailSilver => (ushort)(Snowball + 20);
    public static ushort Charwood => (ushort)(Snowball + 21);
    public static ushort Obsidian => (ushort)(Snowball + 22);
    public static ushort Pumice => (ushort)(Snowball + 23);
    public static ushort Sulphur => (ushort)(Snowball + 24);
    public static ushort IvoryStone => (ushort)(Snowball + 25);
    public static ushort CypressWood => (ushort)(Snowball + 26);
    public static ushort MarbleDust => (ushort)(Snowball + 27);
    public static ushort OldGold => (ushort)(Snowball + 28);
    public static ushort Bananas => (ushort)(Snowball + 29);
    public static ushort Pineapple => (ushort)(Snowball + 30);
    public static ushort Coconut => (ushort)(Snowball + 31);
    public static ushort Coral => (ushort)(Snowball + 32);
    public static ushort ParrotFeather => (ushort)(Snowball + 33);
    public static ushort Apple => (ushort)(Snowball + 34);
    public static ushort Pear => (ushort)(Snowball + 35);
    public static ushort Plum => (ushort)(Snowball + 36);
    public static ushort GrilledPineapple => (ushort)(Snowball + 37);
    public static ushort CoconutMilk => (ushort)(Snowball + 38);
    public static ushort IceArrow => (ushort)(Snowball + 39);

    /// <summary>True for one of these.</summary>
    public static bool IsHarvest(ushort item) => item >= Snowball && item < Snowball + 40;

    static ItemKind[] OfTheFarLands() =>
    [
        new() { Id = Snowball, Name = "snowball", Title = "Snowball", Swing = 0.34, Shoots = "snowball", Throws = true, Worth = 1, Says = "Throw it. It hardly hurts, but whoever it hits goes slower for a while" },
        new() { Id = Ice, Name = "ice", Title = "Ice", Plural = "Ice", Places = "ice-wall", Worth = 2, Says = "Clear and blue. It does not melt" },
        new() { Id = FrostShard, Name = "frost-shard", Title = "Frost shard", Worth = 6, Says = "So cold that it burns. Arrows with one of these slow whoever they hit" },
        new() { Id = Fur, Name = "fur", Title = "Fur", Plural = "Fur", Worth = 14, Says = "White and thick. Whoever had it was never cold" },
        new() { Id = FrostDust, Name = "frost-dust", Title = "Frost dust", Plural = "Frost dust", Worth = 8, Says = "It snows out of your hand" },
        new() { Id = PenguinDown, Name = "penguin-down", Title = "Penguin down", Plural = "Penguin down", Worth = 30, Says = "It comes off when one of them falls over. There is nothing softer" },
        new() { Id = Frostberries, Name = "frostberries", Title = "Frostberry", Plural = "Frostberries", Stack = 30, Swing = 0.5, Drinks = 10, Worth = 4, Says = "Eat it: one heart back" },
        new() { Id = Saffron, Name = "saffron", Title = "Saffron", Plural = "Saffron", Worth = 25, Says = "Three red threads to a flower" },
        new() { Id = FirResin, Name = "fir-resin", Title = "Fir resin", Plural = "Fir resin", Worth = 5, Says = "It sticks to everything, and it burns" },
        new() { Id = Peat, Name = "peat", Title = "Peat", Plural = "Peat", Places = "peat-wall", Worth = 2, Says = "A thousand years of grass" },
        new() { Id = Amber, Name = "amber", Title = "Amber", Plural = "Amber", Worth = 60, Says = "Older than the marsh. There is light in it" },
        new() { Id = Cattail, Name = "cattail", Title = "Cattail", Worth = 2, Says = "Its head burns slowly" },
        new() { Id = CottonGrass, Name = "cotton-grass", Title = "Cotton grass", Plural = "Cotton grass", Worth = 4, Says = "White, and softer than it looks. For bandages" },
        new() { Id = StriderQuill, Name = "strider-quill", Title = "Strider quill", Worth = 18, Says = "It lost it as it flew up" },
        new() { Id = LanternBulb, Name = "lantern-bulb", Title = "Lantern bulb", Worth = 16, Says = "It goes on shining for a long while" },
        new() { Id = SporeDust, Name = "spore-dust", Title = "Spore dust", Plural = "Spore dust", Worth = 10, Says = "Do not breathe in" },
        new() { Id = GlowWing, Name = "glow-wing", Title = "Glow wing", Worth = 10, Says = "Brewed with a mushroom, it lets one see in the dark" },
        new() { Id = Fiddleheads, Name = "fiddleheads", Title = "Fiddlehead", Plural = "Fiddleheads", Stack = 30, Swing = 0.5, Drinks = 10, Worth = 4, Says = "A young fern, rolled up. Eat it: one heart back" },
        new() { Id = StalkWood, Name = "stalk-wood", Title = "Stalk wood", Plural = "Stalk wood", Worth = 3, Says = "Pale and light, and it never rots" },
        new() { Id = CapLeather, Name = "cap-leather", Title = "Cap leather", Plural = "Cap leather", Worth = 8, Says = "The skin of an old cap. Tough, and as light as paper" },
        new() { Id = SnailSilver, Name = "snail-silver", Title = "Snail silver", Plural = "Snail silver", Worth = 30, Says = "What shines behind them as they go. They do not mind" },
        new() { Id = Charwood, Name = "charwood", Title = "Charwood", Plural = "Charwood", Worth = 4, Says = "Burnt through, and it still burns" },
        new() { Id = Obsidian, Name = "obsidian", Title = "Obsidian", Plural = "Obsidian", Places = "obsidian-wall", Worth = 8, Says = "Black glass. There is no sharper edge" },
        new() { Id = Pumice, Name = "pumice", Title = "Pumice", Plural = "Pumice", Worth = 2, Says = "A stone so light that it floats" },
        new() { Id = Sulphur, Name = "sulphur", Title = "Sulphur", Plural = "Sulphur", Worth = 9, Says = "Yellow, and it stinks. It wants to burn" },
        new() { Id = IvoryStone, Name = "ivory-stone", Title = "Ivory stone", Plural = "Ivory stone", Places = "ivory-rock", Worth = 3, Says = "What they built their houses of" },
        new() { Id = CypressWood, Name = "cypress-wood", Title = "Cypress wood", Plural = "Cypress wood", Worth = 4, Says = "Straight, and it smells of incense" },
        new() { Id = MarbleDust, Name = "marble-dust", Title = "Marble dust", Plural = "Marble dust", Worth = 6, Says = "What is left when a statue falls" },
        new() { Id = OldGold, Name = "old-gold", Title = "Old gold", Plural = "Old gold", Worth = 120, Says = "A cup and a clasp. Somebody had them, long ago" },
        new() { Id = Bananas, Name = "bananas", Title = "Banana", Plural = "Bananas", Stack = 30, Swing = 0.5, Drinks = 10, Worth = 5, Says = "Eat it: one heart back" },
        new() { Id = Pineapple, Name = "pineapple", Title = "Pineapple", Stack = 30, Swing = 0.6, Drinks = 20, Grills = "grilled-pineapple", Worth = 12, Says = "Eat it: two hearts back. It is better from the fire" },
        new() { Id = Coconut, Name = "coconut", Title = "Coconut", Worth = 6, Says = "Hard outside. There is milk in it" },
        new() { Id = Coral, Name = "coral", Title = "Coral", Plural = "Coral", Worth = 12, Says = "It was alive, and it still looks it" },
        new() { Id = ParrotFeather, Name = "parrot-feather", Title = "Parrot feather", Worth = 20, Says = "Red, gold and blue" },
        new() { Id = Apple, Name = "apple", Title = "Apple", Stack = 30, Swing = 0.5, Drinks = 10, Worth = 4, Says = "Eat it: one heart back" },
        new() { Id = Pear, Name = "pear", Title = "Pear", Stack = 30, Swing = 0.5, Drinks = 10, Worth = 4, Says = "Eat it: one heart back" },
        new() { Id = Plum, Name = "plum", Title = "Plum", Stack = 30, Swing = 0.5, Drinks = 10, Worth = 4, Says = "Eat it: one heart back" },
        new() { Id = GrilledPineapple, Name = "grilled-pineapple", Title = "Grilled pineapple", Stack = 20, Swing = 0.6, Drinks = 30, Feeds = 60, Worth = 26, Says = "Three hearts, and more by themselves for a minute" },
        new() { Id = CoconutMilk, Name = "coconut-milk", Title = "Coconut milk", Plural = "Coconut milk", Stack = 9, Swing = 0.6, Drinks = 20, Hurries = 60, Worth = 16, Says = "Two hearts, and you walk a third faster for a minute" },
        new() { Id = IceArrow, Name = "ice-arrow", Title = "Ice arrow", LoadFor = Arrows, Flies = "ice-arrow", Worth = 2, Says = "For any bow. Whoever it hits goes slower for a while" },
    ];
}
