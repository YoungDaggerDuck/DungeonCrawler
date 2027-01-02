// Who leaves something of its own now and then (decision 0284; the owner, 2 January 2027: "Enemies maybe also drop some biome gear etc that is rare or strong!", and "most should be drops from enemies, chests, foliage, etc."): a line for each such thing, what it is, one time in how
// many, and whose. What a creature always leaves, and what it leaves often, is on its own line (CreatureKind.Drops, Also, Treasure). Rare means one in ten to sixty of those one meets everywhere, and one in four to fifteen of those one seldom meets or has to work for.

namespace Game.Content;

public static class Rares
{
    // From how many tiles off home on what is as strong as the far lands is left: some of those who leave it live at home too.
    const double Far = 400;

    public static readonly Rare[] All =
    [
        // Round home.
        new("slime-soles", 60, "moss-slime", "puddle-slime", "petal-slime", "ember-slime", "bone-slime"),
        new("moss-back", 40, "mossback"),
        new("orebacks-tooth", 8, "oreback"),
        new("rattle-club", 40, "rattler"),
        new("old-wraps", 15, "shroud"),
        new("grey-veil", 10, "grey-lady"),
        new("nightcap", 10, "sleepwalker"),
        new("crooked-bow", 40, "goblin-archer"),
        new("brutes-maul", 15, "goblin-brute"),
        new("witchs-brew", 12, "goblin-witch"),
        new("runts-sack", 30, "goblin-runt"),
        new("powder-pick", 30, "mine-goblin"),
        new("goblin-oar", 30, "shore-goblin"),
        new("raven-darts", 30, "raven-bowman"),
        new("captains-foil", 4, "raven-captain"),
        new("fang-dagger", 40, "cave-spider"),
        new("glued-vase", 30, "vase", "crockling", "flowerpot", "pile"),
        new("big-jar", 15, "crab-jar"),
        // In the far lands.
        new("icicles", 50, "bat-frost"),
        new("ice-hatchet", 50, "snow-goblin"),
        new("shroud-of-rime", 40, "wraith-snow"),
        new("eel-spear", 50, "marsh-goblin"),
        new("mist-cloak", 40, "gleaner") { Beyond = Far },
        new("weavers-needle", 50, "white-weaver") { Beyond = Far },
        new("mantle-of-embers", 40, "wraith-flame") { Beyond = Far },
        new("bone-crossbow", 50, "bone-archer") { Beyond = Far },
        new("burial-mask", 40, "sleepwalker", "shroud") { Beyond = Far },
        new("stone-skin", 40, "gargoyle", "gargoyle-roof") { Beyond = Far },
        new("boarding-axe", 40, "shore-goblin") { Beyond = Far },
        new("petal-knives", 50, "petal-spider", "petal-spider-gold", "petal-spider-white", "petal-spider-violet") { Beyond = Far },
        new("anchor-and-chain", 40, "drowned") { Beyond = Far },
        new("hares-scarf", 50, "wolpertinger") { Beyond = Far },
        new("gravediggers-spade", 40, "gravedigger"),
    ];

    static readonly Dictionary<string, Rare[]> byCreature = All.SelectMany(static r => r.From).Distinct().ToDictionary(static c => c, static c => All.Where(r => r.From.Contains(c)).ToArray());

    /// <summary>What a kind of creature leaves so, by its name: nothing for most.</summary>
    public static Rare[] Of(string creature) => byCreature.GetValueOrDefault(creature) ?? [];

    public static Rare? Named(string item) => Array.Find(All, r => r.Item == item);
}
