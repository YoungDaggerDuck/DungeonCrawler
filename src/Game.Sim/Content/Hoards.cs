// The table of hoards (decision 0168; the owner, 27 December 2026: "Chests should be interesting and generally not just gold! E.g., like terraria!", "Not everything has to have a unique 'item' so to speak! But love that some do!", and of the chests: "they also should contain maybe a few ores, some good, etc.! And also some currency"). A chest holds one thing
// nothing else gives, and beside it some ore, something to eat, what is of use on the way, and coins, in that order in its slots (decision 0169); what the sea has brought gives plain wood and iron, or parts to make something of. The numbers are starting numbers, the owner's to judge by feel.

namespace Game.Content;

public static class Hoards
{
    /// <summary>What one chest of the shore holds one of.</summary>
    static readonly string[] treasures = ["captains-hat", "cutlass", "pirates-gun", "harpoon", "captains-compass", "jelly-jar", "gull-whistle", "crab-claw", "sea-chart"];

    // The ores are the first two of the rock round home (the plan's; nothing melts them yet, and whoever trades buys them).
    static readonly HoardShare ores = new(1, new("copper-ore", 3, 6), new("tin-ore", 3, 5));

    static readonly HoardShare food = new(1, new("ship-biscuit", 2, 4, 4), new("cheese", 1, 2, 2), new("plum-jug", 1, 2, 2), new("red-pepper", 1, 2, 1));

    /// <summary>And two of these.</summary>
    static readonly HoardShare useful = new(2,
        new("torch", 6, 12, 4), new("arrow", 12, 24, 3), new("salve", 2, 3, 4), new("tonic", 1, 2, 2), new("night-drops", 1, 2, 2), new("bullets", 6, 12, 3), new("pearl", 1, 2, 3), new("old-iron", 2, 4, 3), new("ember", 2, 4, 2),
        new("float-green", 1, 2), new("float-amber", 1, 2), new("float-blue", 1, 2));

    // Of the lands (decision 0212). The plain accessories lie anywhere; those with a trick where they belong. What melts, burns, mends and is eaten goes with them, and some coins: something for whoever has everything.
    static readonly string[] plain = ["fox-paws", "round-shield", "beetle-shell", "snail-shell", "boars-tusk", "quiver", "violet-candle", "whetstone", "long-tongs", "warm-stone", "frogs-tongue", "homeward-bell"];
    static readonly string[] again = ["firefly-jar", "salve", "tonic", "torn-map", "roll-bridge", "bomb"];

    // What is found and not made (decision 0236): weapons of a sort nobody has a bench for, and draughts. One chest in some has one of them beside what else is in it.
    static readonly string[] odd = ["throwing-stick", "slingshot", "leaf-wand", "wren-staff"];
    static readonly HoardShare thrown = new(1, new("bomb", 2, 4, 5), new("fire-jar", 2, 4, 4), new("throwing-knife", 6, 12, 4), new("glow-berry", 5, 10, 5), new("straw-man", 1, 2, 3), new("roll-bridge", 1, 1, 2), new("torn-map", 1, 1, 2));
    static readonly HoardShare draughts = new(1, new("miners-brew", 1, 2, 4), new("ore-sight", 1, 1, 4), new("stoneskin", 1, 1, 3), new("water-walking", 1, 1, 3), new("berserk", 1, 1, 2), new("salve", 1, 2, 4), new("night-drops", 1, 1, 2));

    // Of the far lands (milestone 30): better metal than round home, a stone or two, and coins. What each land alone has comes first in its own chests, and lies in no other (decision 0283).
    static readonly HoardShare metal = new(1, new("iron-bar", 3, 6, 3), new("steel-bar", 2, 4, 3), new("bronze-bar", 4, 8, 1)), stones = new(1, new("ruby", 1, 2), new("amethyst", 1, 2), new("aquamarine", 1, 2), new("topaz", 1, 2), new("pearl", 1, 3));

    static Hoard OfAFarLand(string name, string[] first) => new() { Name = name, Sure = [new("coin", 14, 32)], Some = [metal, stones, provisions, tools, thrown, draughts], Treasures = [.. plain, .. odd, .. first], First = first, TreasuresIn = 75, Else = again };

    static readonly HoardShare provisions = new(1, new("cheese", 1, 2, 3), new("plum-jug", 1, 2, 2), new("red-pepper", 1, 2, 2), new("mushroom", 2, 4, 3), new("salve", 1, 2, 4), new("tonic", 1, 1, 2), new("night-drops", 1, 1, 2));
    static readonly HoardShare tools = new(2, new("torch", 6, 14, 5), new("arrow", 16, 36, 5), new("wood", 8, 16, 3), new("gel", 4, 8, 3), new("coal", 3, 6, 2), new("copper-bar", 2, 4, 2), new("bullets", 6, 12, 2), new("firefly-jar", 1, 1, 1), new("old-iron", 1, 3, 1));

    public static readonly Hoard[] All =
    [
        new() { Name = "cave-chest", Sure = [new("coin", 4, 12)], Some = [new(1, new("copper-ore", 4, 8, 3), new("tin-ore", 3, 6, 2), new("copper-bar", 1, 3, 2)), provisions, tools, thrown, draughts], Treasures = [.. plain, .. odd, .. odd], TreasuresIn = 45, Else = again },
        new() { Name = "mossy-chest", Sure = [new("coin", 5, 14)], Some = [new(1, new("moss", 3, 6, 3), new("bloom", 3, 6, 2), new("wood", 8, 14, 3), new("pearl", 1, 1, 1)), provisions, tools, thrown, draughts], Treasures = [.. plain, .. odd, "canary", "slime-button", "dragonfly"], First = ["canary", "slime-button", "dragonfly"], TreasuresIn = 55, Else = again },
        new() { Name = "ember-chest", Sure = [new("coin", 6, 16)], Some = [new(1, new("ember", 3, 6, 3), new("coal", 5, 10, 3), new("bronze-bar", 1, 3, 2)), provisions, tools, thrown, draughts], Treasures = [.. plain, .. odd, "echo-stone", "thorn-collar", "cutpurse-knife", "lamplighters-glove"], First = ["echo-stone", "thorn-collar", "cutpurse-knife", "lamplighters-glove"], TreasuresIn = 55, Else = again },
        new() { Name = "deep-chest", Sure = [new("coin", 10, 24)], Some = [new(1, new("iron-ore", 5, 9, 3), new("iron-bar", 2, 4, 3), new("lodestone", 1, 3, 1)), new(1, new("ruby", 1, 2), new("amethyst", 1, 2), new("aquamarine", 1, 2), new("topaz", 1, 2)), provisions, tools, thrown, draughts], Treasures = [.. plain, .. odd, "magpies-hook", "heart-locket", "speckled-egg"], First = ["magpies-hook", "heart-locket", "speckled-egg"], TreasuresIn = 75, Else = again },
        new() { Name = "golden-chest", Sure = [new("coin", 40, 80), new("firefly-jar", 1)], Some = [new(2, new("ruby", 2, 3), new("amethyst", 2, 3), new("aquamarine", 2, 3), new("topaz", 2, 3), new("pearl", 2, 4)), new(1, new("steel-bar", 3, 5), new("iron-bar", 5, 9)), provisions, thrown, draughts], Treasures = ["grey-feather", "magpies-hook", "heart-locket", "lucky-tooth", "echo-stone", "dragonfly", "speckled-egg"], Else = ["moon-pearl"] },
        new() { Name = "strongbox", Sure = [new("coin", 20, 44)], Some = [new(1, new("iron-bar", 2, 5, 3), new("bronze-bar", 3, 6, 3), new("pearl", 1, 2, 2), new("ruby", 1, 1, 1)), new(1, new("bullets", 8, 16, 2), new("salve", 2, 3, 2), new("red-pepper", 2, 3, 1)), provisions, tools, thrown, draughts], Treasures = ["cutpurse-knife", "raven-mask", "quiver", "boars-tusk", "grey-feather", "long-tongs"], First = ["cutpurse-knife", "quiver"], TreasuresIn = 80, Else = again },
        new() { Name = "moon-chest", Sure = [new("coin", 12, 30), new("night-drops", 1, 2)], Some = [new(1, new("moon-pearl", 1, 1, 1), new("pearl", 2, 3, 3), new("silver-ore", 3, 6, 3)), provisions, thrown, draughts], Treasures = ["grey-feather", "dragonfly", "lamplighters-glove", "speckled-egg", "violet-candle", "starfall", "moonbow"], First = ["starfall", "moonbow"], Else = ["moon-pearl"] },
        new() { Name = "restless-chest", Sure = [new("coin", 30, 60)], Some = [new(2, new("pearl", 1, 3, 2), new("ruby", 1, 2), new("topaz", 1, 2), new("copper-bar", 3, 6, 2), new("firefly-jar", 1, 2, 2)), provisions, thrown, draughts], Treasures = ["lucky-tooth", "fox-paws", "frogs-tongue", "slime-button", "weavers-bow"], First = ["lucky-tooth", "weavers-bow"], Else = again },
        OfAFarLand("whitefell-chest", ["snow-sling", "ice-skates", "frost-mirror", "warm-mittens"]), OfAFarLand("reedmere-chest", ["bog-club", "lily-sandals"]), OfAFarLand("underglow-chest", ["light-lash", "spore-satchel", "bulb-pendant"]), OfAFarLand("fire-chest", ["hand-cannon", "pumice-soles", "smiths-apron"]),
        OfAFarLand("ruins-chest", ["discus", "messengers-sandals", "sun-stone"]), OfAFarLand("palms-chest", ["twin-boomerangs", "feather-anklet"]), OfAFarLand("quiet-chest", ["grannys-needles", "horseshoe", "hourglass"]),
        new() { Name = "sea-chest", Sure = [new("coin", 6, 14)], Some = [ores, food, useful], Treasures = treasures },
        // What the captain buried: their own things first, silver, and a pearl of the violet clam.
        new() { Name = "captains-chest", Sure = [new("moon-pearl", 1), new("pearl", 2, 3), new("silver-ore", 2, 4), new("coin", 20, 34)], Some = [ores, food, useful], Treasures = treasures, First = ["captains-hat", "cutlass", "pirates-gun"] },
        new()
        {
            Name = "cask", Sure = [new("wood", 1, 2)],
            Some =
            [
                new(2, new("ship-biscuit", 2, 3, 4), new("cheese", 1, 2, 3), new("plum-jug", 1, 2, 3), new("red-pepper", 1, 2, 2), new("torch", 3, 6, 3), new("arrow", 8, 14, 3), new("bullets", 4, 8, 2), new("salve", 1, 1, 2), new("night-drops", 1), new("gel", 3, 5), new("old-iron", 1, 2)),
            ],
        },
        // A round stone out of deeprock (decision 0182): a gem of one colour or another, and now and then nothing but a few splinters of crystal.
        new() { Name = "round-stone", Some = [new(1, new("ruby", 1, 2, 4), new("amethyst", 1, 2, 4), new("aquamarine", 1, 2, 4), new("topaz", 1, 2, 3), new("rose-crystal", 1, 3, 1), new("violet-crystal", 1, 3, 1), new("aqua-crystal", 1, 3, 1))], Treasures = ["geode-heart"], TreasuresIn = 8 },
        // What somebody left behind at an oasis (decision 0129).
        new() { Name = "camp-chest", Sure = [new("torch", 6), new("mushroom", 3), new("bloom", 4), new("coin", 3, 8)] },
        // In an old mine (decision 0214): a crate somebody packed and never came back for, and a cart full of what they came for.
        new() { Name = "mine-crate", Sure = [new("wood", 1, 2)], Some = [new(2, new("torch", 3, 6, 4), new("rail", 5, 9, 4), new("coal", 2, 4, 3), new("cheese", 1, 2, 2), new("salve", 1, 1, 2), new("coin", 3, 9, 3), new("old-iron", 1, 2, 2), new("copper-ore", 2, 4, 3))] },
        // Of the raven thieves (decision 0216): the chest of a camp that has stood a while; what they have carried together; a crate with a game on it; somebody's sack.
        new() { Name = "raven-chest", Sure = [new("coin", 10, 22), new("raven-feather", 1, 3)], Some = [new(1, new("copper-bar", 3, 6, 3), new("bronze-bar", 2, 4, 3), new("iron-ore", 4, 8, 2), new("pearl", 1, 2, 2)), provisions, tools, thrown, draughts], Treasures = [.. plain, "cutpurse-knife", "magpies-hook"], First = ["cutpurse-knife"], TreasuresIn = 60, Else = again },
        // Of the goblins (decision 0258): what they keep in a chest while there is no chief; the chief's own, under lock and key; what they have taken, and have not looked through yet; and what hangs on their rack.
        new() { Name = "goblin-chest", Sure = [new("coin", 6, 16), new("rag", 2, 4)], Some = [new(1, new("copper-ore", 4, 8, 3), new("copper-bar", 2, 4, 3), new("bronze-bar", 1, 2, 2), new("coal", 3, 6, 2)), provisions, tools, thrown], Treasures = [.. plain, .. odd], TreasuresIn = 45, Else = again },
        new() { Name = "goblin-hoard", Sure = [new("coin", 24, 52), new("bandage", 2, 4)], Some = [new(1, new("bronze-bar", 3, 6, 3), new("iron-bar", 2, 5, 3), new("silver-ore", 3, 6, 2)), new(1, new("ruby", 1, 1, 1), new("topaz", 1, 1, 1), new("amethyst", 1, 1, 1), new("pearl", 1, 2, 2), new("bomb", 3, 5, 2)), provisions, tools, draughts], Treasures = ["wardens-lamp", .. plain, .. odd, "magpies-hook", "lucky-tooth", "slime-button", "thorn-collar"], First = ["wardens-lamp", "round-shield"], TreasuresIn = 100, Else = again },
        new() { Name = "goblin-loot", Sure = [new("coin", 10, 24)], Some = [new(2, new("copper-bar", 2, 4, 3), new("bronze-bar", 1, 3, 2), new("pearl", 1, 2, 2), new("silver-ore", 2, 4, 2), new("lantern", 1, 1, 1), new("salve", 1, 2, 2), new("plum-jug", 1, 2, 2), new("topaz", 1, 1, 1), new("arrow", 10, 20, 3))] },
        new() { Name = "goblin-rack", Sure = [new("wood", 1, 2)], Some = [new(2, new("grilled-reed-perch", 1, 2, 3), new("grilled-mudwink", 1, 2, 3), new("grilled-copperback", 1, 1, 2), new("grilled-moss-tench", 1, 1, 1))] },
        // Where the rails of the old mine end: a sword somebody made of a length of them.
        new() { Name = "mine-chest", Sure = [new("coin", 10, 24)], Some = [new(1, new("iron-ore", 5, 9, 3), new("copper-bar", 3, 6, 3), new("bronze-bar", 2, 4, 2), new("coal", 5, 9, 2)), provisions, tools, thrown, draughts], Treasures = [.. plain, .. odd, "railcutter"], First = ["railcutter"], TreasuresIn = 100, Else = again },
        new() { Name = "gulp-chest", Sure = [new("coin", 18, 34), new("gel", 3, 6)], Some = [new(1, new("bronze-bar", 2, 4, 3), new("iron-ore", 5, 8, 2), new("copper-bar", 4, 7, 3), new("pearl", 1, 3, 2), new("ruby", 1, 1, 1), new("aquamarine", 1, 1, 1)), provisions, tools, thrown, draughts], Treasures = [.. plain, "slime-button", "slime-button", "gulper"], First = ["gulper"], TreasuresIn = 100, Else = again },
        new() { Name = "lake-chest", Sure = [new("coin", 16, 34), new("pearl", 1, 3), new("light-weed", 4, 7)], Some = [new(1, new("aquamarine", 1, 2, 3), new("cave-pearl", 1, 2, 2), new("iron-bar", 2, 4, 2), new("silver-ore", 3, 6, 1)), provisions, tools, thrown, draughts], Treasures = [.. plain, "lamplighters-glove", "firefly-jar", "warm-stone"], First = ["lamplighters-glove"], TreasuresIn = 100, Else = again },
        // What a torn map tells of (decision 0236): somebody meant to come back for it.
        new() { Name = "buried-chest", Sure = [new("coin", 26, 48), new("bomb", 2, 3)], Some = [new(2, new("ruby", 1, 2, 2), new("aquamarine", 1, 2, 2), new("topaz", 1, 2, 2), new("pearl", 2, 3, 2), new("iron-bar", 3, 6, 2)), provisions, thrown, draughts], Treasures = [.. odd, "magpies-hook", "heart-locket", "lucky-tooth"], First = ["wren-staff", "leaf-wand", "throwing-stick"], TreasuresIn = 100, Else = again },
        // In the chest at the bottom of the drowned room (decision 0228).
        new() { Name = "drowned", Sure = [new("coin", 20, 34), new("pearl", 2, 4)], Some = [new(2, new("salve", 2, 3, 3), new("tonic", 1, 2, 2), new("sapphire", 1, 2, 2), new("moonstone", 1, 1, 1), new("bronze-bar", 2, 4, 2))], Treasures = ["snail-shell", "frogs-tongue", "dragonfly"], First = ["snail-shell"], TreasuresIn = 100, Else = again },
        new() { Name = "camp-loot", Sure = [new("coin", 8, 18)], Some = [new(2, new("pearl", 1, 2, 3), new("copper-bar", 2, 4, 3), new("bronze-bar", 1, 3, 2), new("silver-ore", 2, 4, 2), new("topaz", 1, 1, 1), new("ruby", 1, 1, 1), new("lantern", 1, 1, 1))] },
        new() { Name = "camp-dice", Sure = [new("coin", 3, 8)], Some = [new(1, new("cheese", 1, 2, 3), new("plum-jug", 1, 2, 3), new("bullets", 4, 8, 2))] },
        new() { Name = "camp-sack", Some = [new(1, new("cheese", 1, 2, 3), new("mushroom", 2, 4, 3), new("torch", 3, 6, 3), new("red-pepper", 1, 2, 2), new("ship-biscuit", 2, 3, 2))] },
        new() { Name = "mine-cart", Sure = [new("iron-ore", 9, 15), new("coal", 4, 8)] },
        new() { Name = "driftwood", Sure = [new("driftwood", 3, 5)] },
        new() { Name = "great-shell", Sure = [new("shell-horn", 1)] },
        new() { Name = "net", Sure = [new("float-green", 1, 2), new("float-amber", 1), new("float-blue", 1)] },
        new() { Name = "anchor", Sure = [new("old-iron", 5, 7), new("wood", 2, 3)] },
        new() { Name = "old-boat", Sure = [new("wood", 7, 11), new("old-iron", 2, 4)] },
    ];

    static readonly Dictionary<string, Hoard> byName = All.ToDictionary(h => h.Name);

    public static Hoard? Named(string name) => byName.GetValueOrDefault(name);

    static readonly HashSet<ushort> dealt = [.. All.SelectMany(h => h.Treasures).Select(t => Items.Named(t)!.Id)];

    /// <summary>True for one of the things that chests alone give.</summary>
    public static bool IsTreasure(ushort item) => dealt.Contains(item);
}
