// Everything a net holds (decision 0270), a line each, in the order of the pages of Linnea's book: what it is called, what it is worth, where one would look for it, and what she has written about it. The owner chose them on 31 December 2026 ("Love almost all critters and Linnea").

namespace Game.Content;

public static class Netted
{
    static readonly NettedKind[] all =
    [
        new("butterfly", "Sun butterfly", "Sun butterflies", 30, "Meadows, and anywhere with flowers under the sky", "Goes from flower to flower and never the shortest way"),
        new("butterfly-blue", "Blue butterfly", "Blue butterflies", 40, "Meadows and the forest path", "Shuts up like a book when it sits"),
        new("butterfly-rose", "Rose butterfly", "Rose butterflies", 50, "Under the pink trees", "From ten steps away it is a petal. From one step too"),
        new("butterfly-moon", "Moon butterfly", "Moon butterflies", 70, "The silver grass", "Gives a little light, as if it were sorry to"),
        new("butterfly-ash", "Ash butterfly", "Ash butterflies", 60, "The Cinderways", "Its tail glows. Do not blow on it"),
        new("ladybird", "Ladybird", "Ladybirds", 30, "On flowers", "Seven spots. Carry one, and you find rare things a little more often"),
        new("grasshopper", "Grasshopper", "Grasshoppers", 25, "Meadows. Wait until it has landed", "Leaps three steps. Counts to one. Leaps again"),
        new("hedgehog", "Hedgehog", "Hedgehogs", 90, "Meadows and the forest path", "I said good evening to it, and it became a ball"),
        new("mouse", "Mouse", "Mice", 40, "Where a chest stands", "Lives near other people's things. So look around when you see one"),
        new("dragonfly", "Dragonfly", "Dragonflies", 60, "Over ponds", "Hangs quite still, and then is somewhere else. Swing while it hangs"),
        new("dragonfly-blue", "Blue dragonfly", "Blue dragonflies", 70, "Over a brook", "The same, in blue. It thinks it is a better one"),
        new("dragonfly-red", "Red dragonfly", "Red dragonflies", 80, "Over the water of an oasis", "The sun has been at it"),
        new("duck", "Duck", "Ducks", 60, "On ponds", "Comes to whoever has something to eat in their hand"),
        new("drake", "Drake", "Drakes", 80, "On ponds, near a duck", "The green one. He knows he is the green one"),
        new("duckling", "Duckling", "Ducklings", 40, "Behind a duck", "Swims after its mother. If there is none, after you"),
        new("pond-skater", "Pond skater", "Pond skaters", 30, "On still water", "Does not know that water is wet"),
        new("newt", "Newt", "Newts", 50, "In the mud beside a pond", "Orange underneath. Nobody has told it"),
        new("lamp-moth", "Lamp moth", "Lamp moths", 45, "Dark caves. Set down a torch and wait", "Goes round a light all night and is never any nearer"),
        new("skull-moth", "Skull moth", "Skull moths", 80, "In a barrow", "I do not think it means anything by it"),
        new("motewing", "Motewing", "Motewings", 40, "Groves, and the silver grass", "Dust that has made up its mind"),
        new("roller", "Roller", "Rollers", 40, "Where the rock is hard", "Touch it and it is a marble"),
        new("cave-cricket", "Cave cricket", "Cave crickets", 35, "Dark caves. Listen", "Stops when you come near. So stand still"),
        new("glowworm", "Glowworm", "Glowworms", 50, "On the moss, beside a wall", "You can read by three of them, if the letters are large"),
        new("firefly", "Firefly", "Fireflies", 25, "Dark green places", "They blink one after another, like people passing something on"),
        new("emberfly", "Emberfly", "Emberflies", 45, "The Cinderways", "A coal with wings. Do not hit it. Net it"),
        new("scorpling", "Scorpling", "Scorplings", 60, "The sand of an oasis", "Lifts its sting and hopes you will believe it"),
        new("hermit-crab", "Hermit crab", "Hermit crabs", 50, "The beach", "Found a shell. Moved in"),
        new("hermit-crab-cup", "Crab in a mug", "Crabs in mugs", 70, "The beach", "There is still some tea in it"),
        new("hermit-crab-skull", "Crab in a skull", "Crabs in skulls", 80, "The beach", "Whose, it did not say"),
        new("hermit-crab-helmet", "Crab in a helmet", "Crabs in helmets", 90, "The beach", "Best armed of its street"),
        new("lamp-snail", "Lamp snail", "Lamp snails", 60, "In the slate", "Never in a hurry, and always there first"),
        new("gem-beetle-rose", "Ruby beetle", "Ruby beetles", 120, "Among the crystals of the deeprock", "Cuts its own coat. I have asked for the pattern"),
        new("gem-beetle-gold", "Topaz beetle", "Topaz beetles", 120, "Among the crystals of the deeprock", "I held it up to the lamp, and the whole table was yellow"),
        new("gem-beetle-violet", "Amethyst beetle", "Amethyst beetles", 120, "Among the crystals of the deeprock", "The shy one of the family"),
        new("gem-beetle-aqua", "Aquamarine beetle", "Aquamarine beetles", 120, "Among the crystals of the deeprock", "Cold to the touch. It likes that"),
        new("butterfly-gold", "Golden butterfly", "Golden butterflies", 1000, "One in very many", "I had to sit down", Golden: true),
        new("ladybird-gold", "Golden ladybird", "Golden ladybirds", 1000, "One in very many", "Seven spots, and every one of them pure gold", Golden: true),
        new("grasshopper-gold", "Golden grasshopper", "Golden grasshoppers", 1000, "One in very many", "It rings when it lands", Golden: true),
        new("dragonfly-gold", "Golden dragonfly", "Golden dragonflies", 1200, "One in very many", "For a moment there were two suns", Golden: true),
        new("mouse-gold", "Golden mouse", "Golden mice", 1000, "One in very many", "It had a coin. I let it keep it", Golden: true),
        // Of the far lands, and the isles.
        new("penguin", "Penguin", "Penguins", 120, "The ponds of Whitefell", "One of them slipped on the ice, and looked round who had seen it"),
        new("snow-hare", "Snow hare", "Snow hares", 90, "Whitefell. Look for two ears", "White from end to end. It has thought of everything but the shade it throws"),
        new("frosthorn", "Frosthorn", "Frosthorns", 90, "Whitefell", "A beetle that has put on ice. I do not know why one would"),
        new("mere-strider", "Mere-strider", "Mere-striders", 110, "The water of Reedmere", "Stands for an hour. Then, once, it does not"),
        new("lantern-frog", "Lantern frog", "Lantern frogs", 70, "Reedmere, and you will hear them first", "What it blows up to sing with is a lamp"),
        new("cap-snail", "Cap snail", "Cap snails", 70, "The Underglow", "Found a mushroom. Moved in"),
        new("cap-snail-rose", "Rose cap snail", "Rose cap snails", 80, "The Underglow, where it is pink", "The same, for going out"),
        new("spore-mite", "Spore mite", "Spore mites", 60, "The Underglow, one behind another", "Ask the first one where they are going. It does not know either"),
        new("parrot", "Parrot", "Parrots", 110, "The palm isle", "Said my name. I had not told it"),
        new("parrot-blue", "Blue parrot", "Blue parrots", 110, "The palm isle", "Agrees with whatever was said last"),
        new("parrot-green", "Green parrot", "Green parrots", 110, "The palm isle", "Laughs a moment too late"),
        new("tortoise", "Tortoise", "Tortoises", 120, "The palm isle", "Older than the tavern. In no hurry to say so"),
        new("sheep", "Sheep", "Sheep", 80, "The quiet isles", "It went into the net. I still do not see how"),
        new("lamb", "Lamb", "Lambs", 70, "The quiet isles", "I let it go again. Do not tell anybody"),
    ];

    public static ReadOnlySpan<NettedKind> All => all;

    /// <summary>How many of them there are, and how many of those are not golden.</summary>
    public static int Count => all.Length;
    public static readonly int Plain = all.Count(static k => !k.Golden);

    static readonly Dictionary<string, int> places = all.Select(static (k, i) => (k.Creature, i)).ToDictionary(static p => p.Creature, static p => p.i);

    /// <summary>Which page one is on, by the creature's name; -1 for one no net holds.</summary>
    public static int PageOf(string creature) => places.GetValueOrDefault(creature, -1);

    /// <summary>Which page a thing in the bag is on, or -1.</summary>
    public static int PageOf(ushort item) => item >= Items.FirstNetted && item < Items.FirstNetted + all.Length ? item - Items.FirstNetted : -1;
}
