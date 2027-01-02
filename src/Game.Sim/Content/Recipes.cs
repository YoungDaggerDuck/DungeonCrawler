// The table of recipes (decision 0036): what can be made, of what, and where. A recipe is a line here; making
// it is the simulation's (Crafting), and the interface's crafting window shows the table in this order. The
// first loop of the game runs through it (decision 0037): roots cut for wood and loose stones taken up make a
// workbench by hand, and at a workbench a stone pick that breaks the stone a wooden pick rings off. The first
// things to wear (decision 0034) are made there too, of the moss a mossback leaves, wood and stone: a hood, a
// tunic, leggings and a charm of pebbles. Nothing is shut behind a level: making things trains crafting, whose
// level lets a station be a little farther off (Skills).
//
// Nothing here makes more of anything than it takes, whatever is made from whatever (RecipeTests): no run of
// makings can multiply an item.
namespace Game.Content;

public static partial class Recipes
{
    public static readonly RecipeKind[] All =
    [
        new() { Id = 0, Name = "workbench", Makes = "workbench", Needs = [("wood", 6), ("stone", 2)] },
        new() { Id = 1, Name = "torches", Makes = "torch", Count = 2, Needs = [("wood", 1), ("moss", 1)] },
        // Arrows (decision 0250), by hand, so that whoever has shot their last is not done with their bow until they are home.
        new() { Id = 2, Name = "arrows", Makes = "arrow", Count = 10, Needs = [("wood", 1), ("stone", 1)] },
        new() { Id = 3, Name = "stone-pick", Makes = "stone-pick", Needs = [("wood", 2), ("stone", 3)], Station = "workbench" },
        new() { Id = 4, Name = "stone-sword", Makes = "stone-sword", Needs = [("wood", 2), ("stone", 4)], Station = "workbench" },
        new() { Id = 5, Name = "fences", Makes = "fence", Count = 2, Needs = [("wood", 3)], Station = "workbench" },
        new() { Id = 6, Name = "wood-pick", Makes = "wood-pick", Needs = [("wood", 4)], Station = "workbench" },
        new() { Id = 7, Name = "moss-hood", Makes = "moss-hood", Needs = [("moss", 3), ("wood", 1)], Station = "workbench" },
        new() { Id = 8, Name = "moss-tunic", Makes = "moss-tunic", Needs = [("moss", 5), ("wood", 2)], Station = "workbench" },
        new() { Id = 9, Name = "moss-leggings", Makes = "moss-leggings", Needs = [("moss", 4), ("wood", 1)], Station = "workbench" },
        new() { Id = 10, Name = "pebble-charm", Makes = "pebble-charm", Needs = [("stone", 3), ("moss", 1)], Station = "workbench" },
        // To build with (decision 0112; the numbers are proposed, the owner's to judge). A wood gives two of its floor. A
        // wattle takes the least of any fence, branches being what every tree has most of; a picket takes a stone for its
        // whitewash. A wall takes a little more than the stone it is.
        new() { Id = 11, Name = "wattle-fences", Makes = "wattle-fence", Count = 3, Needs = [("wood", 2)], Station = "workbench" },
        new() { Id = 12, Name = "picket-fences", Makes = "picket-fence", Count = 3, Needs = [("wood", 3), ("stone", 1)], Station = "workbench" },
        new() { Id = 13, Name = "oak-floors", Makes = "oak-floor", Count = 4, Needs = [("wood", 2)], Station = "workbench" },
        new() { Id = 14, Name = "palm-floors", Makes = "palm-floor", Count = 4, Needs = [("palm-wood", 2)], Station = "workbench" },
        new() { Id = 15, Name = "cherry-floors", Makes = "cherry-floor", Count = 4, Needs = [("cherry-wood", 2)], Station = "workbench" },
        new() { Id = 16, Name = "pine-floors", Makes = "pine-floor", Count = 4, Needs = [("pine-wood", 2)], Station = "workbench" },
        new() { Id = 17, Name = "castle-walls", Makes = "castle-wall", Count = 2, Needs = [("stone", 3)], Station = "workbench" },
        new() { Id = 18, Name = "timber-walls", Makes = "timber-wall", Count = 2, Needs = [("stone", 2), ("wood", 1)], Station = "workbench" },
        // Torches of what slimes leave (decision 0114), made by hand as the first are.
        new() { Id = 19, Name = "gel-torches", Makes = "torch", Count = 2, Needs = [("wood", 1), ("gel", 1)] },
        new() { Id = 20, Name = "ember-torches", Makes = "torch", Count = 3, Needs = [("wood", 2), ("ember", 1)] },
        // Doors (decision 0117; the numbers are proposed, the owner's to judge).
        new() { Id = 21, Name = "oak-door", Makes = "oak-door", Needs = [("wood", 4)], Station = "workbench" },
        new() { Id = 22, Name = "palm-door", Makes = "palm-door", Needs = [("palm-wood", 4)], Station = "workbench" },
        new() { Id = 23, Name = "cherry-door", Makes = "cherry-door", Needs = [("cherry-wood", 4)], Station = "workbench" },
        new() { Id = 24, Name = "pine-door", Makes = "pine-door", Needs = [("pine-wood", 4)], Station = "workbench" },
        new() { Id = 25, Name = "castle-door", Makes = "castle-door", Needs = [("wood", 4), ("stone", 3)], Station = "workbench" },
        // What is laid on the temple's altar to bind its stone again (decision 0122; the numbers are proposed, the owner's to judge).
        new() { Id = 26, Name = "stone-mask", Makes = "stone-mask", Needs = [("stone", 12), ("moss", 6), ("bloom", 2)], Station = "workbench" },
        // A fire to sit at, and to hold a fish over (decision 0157), made by hand as a torch is.
        new() { Id = 27, Name = "campfire", Makes = "campfire", Needs = [("wood", 4), ("stone", 4)] },
        // What Agnete brews, once she has written down how (decision 0158).
        new() { Id = 28, Name = "salve", Makes = "salve", Needs = [("mushroom", 2), ("moss", 2)], Learnt = ("agnete", "sneezing") },
        new() { Id = 29, Name = "night-drops", Makes = "night-drops", Needs = [("gel", 2), ("bloom", 1)], Learnt = ("agnete", "ink") },
        new() { Id = 30, Name = "tonic", Makes = "tonic", Needs = [("tea-leaves", 2), ("ember", 1)], Learnt = ("agnete", "late-letter") },
        // Of what the shore gives (decision 0168; the owner: "not the suggested lamps straight away, but crafted with a torch"; the numbers are proposed, the owner's to judge).
        new() { Id = 31, Name = "float-lamp-green", Makes = "float-lamp-green", Needs = [("float-green", 1), ("torch", 1), ("driftwood", 1)], Station = "workbench" },
        new() { Id = 32, Name = "float-lamp-amber", Makes = "float-lamp-amber", Needs = [("float-amber", 1), ("torch", 1), ("driftwood", 1)], Station = "workbench" },
        new() { Id = 33, Name = "float-lamp-blue", Makes = "float-lamp-blue", Needs = [("float-blue", 1), ("torch", 1), ("driftwood", 1)], Station = "workbench" },
        new() { Id = 34, Name = "drift-floors", Makes = "drift-floor", Count = 4, Needs = [("driftwood", 2)], Station = "workbench" },
        new() { Id = 35, Name = "pearl-string", Makes = "pearl-string", Needs = [("pearl", 4)], Station = "workbench" },
        new() { Id = 36, Name = "moon-pendant", Makes = "moon-pendant", Needs = [("moon-pearl", 1), ("old-iron", 2)], Station = "workbench" },
        // Of iron while there is no lead; of ore, once something melts it (the owner: "these can be crafted from som ores in the future too").
        new() { Id = 37, Name = "bullets", Makes = "bullets", Count = 8, Needs = [("old-iron", 1)], Station = "workbench" },
        // Something to put it all in (decision 0169).
        new() { Id = 38, Name = "chest", Makes = "oak-chest", Needs = [("wood", 12)], Station = "workbench" },
        // Metal (decision 0189; the numbers are proposed, the owner's to judge). Ore is melted to bars in a furnace, with a little wood under it; copper is soft enough to be beaten on a workbench, bronze wants an anvil, which is of bronze itself. Each pick is of what the pick
        // before it gets at: copper lies in every land's rock, tin in rimstone, which a copper pick breaks. Iron lies in slate, which a bronze pick breaks, and melts only over coal, in a furnace with a bellows beside it (Recipes.Metal.cs).
        new() { Id = 39, Name = "furnace", Makes = "furnace", Needs = [("stone", 16), ("wood", 4)], Station = "workbench" },
        new() { Id = 40, Name = "copper-bar", Makes = "copper-bar", Needs = [("copper-ore", 2), ("wood", 1)], Station = "furnace" },
        new() { Id = 41, Name = "bronze-bar", Makes = "bronze-bar", Needs = [("copper-ore", 2), ("tin-ore", 1), ("wood", 1)], Station = "furnace" },
        new() { Id = 42, Name = "copper-pick", Makes = "copper-pick", Needs = [("copper-bar", 5), ("wood", 3)], Station = "workbench" },
        new() { Id = 43, Name = "anvil", Makes = "anvil", Needs = [("bronze-bar", 5), ("wood", 4)], Station = "workbench" },
        new() { Id = 44, Name = "bronze-pick", Makes = "bronze-pick", Needs = [("bronze-bar", 6), ("wood", 3)], Station = "anvil" },
        new() { Id = 45, Name = "iron-pick", Makes = "iron-pick", Needs = [("iron-bar", 6), ("wood", 3)], Station = "anvil" },
        // To build with, of the trees that turned to stone (decision 0182).
        new() { Id = 46, Name = "stonewood-floors", Makes = "stonewood-floor", Count = 4, Needs = [("stonewood", 2)], Station = "workbench" },
        new() { Id = 47, Name = "stonewood-walls", Makes = "stonewood-wall", Count = 2, Needs = [("stonewood", 2)], Station = "workbench" },
        // Iron, steel, and what is swung and worn of the metals (decisions 0196, 0203 and 0204; Recipes.Metal.cs).
        .. OfTheMetals(48),
        // The other chests for a home (decision 0207; HomeChests.cs).
        .. HomeChests.All.Where(c => !c.Found).Skip(1).Select((c, k) => new RecipeKind { Id = 48 + OfTheMetals(0).Length + k, Name = c.Name + "-chest", Makes = c.Name + "-chest", Needs = c.Bars is { } bars ? [c.Of, bars] : [c.Of], Station = c.Station }),
        // And its beds (decision 0209; Beds.cs).
        .. Beds.All.Select((b, k) => new RecipeKind { Id = 47 + OfTheMetals(0).Length + HomeChests.All.Count(c => !c.Found) + k, Name = b.Name, Makes = b.Name, Needs = b.Needs, Station = b.Station }),
        // A palisade as the raven thieves build it (decision 0216).
        new() { Id = 47 + OfTheMetals(0).Length + HomeChests.All.Count(c => !c.Found) + Beds.All.Length, Name = "palisades", Makes = "palisade", Count = 2, Needs = [("wood", 3)], Station = "workbench" },
        // And a bridge that rolls out (decisions 0236 and 0237), so that nobody need find one to get over to an island in the water.
        new() { Id = 48 + OfTheMetals(0).Length + HomeChests.All.Count(c => !c.Found) + Beds.All.Length, Name = "roll-bridge", Makes = "roll-bridge", Needs = [("wood", 12), ("gel", 2)], Station = "workbench" },
        // Of what the dead and the bats leave (decision 0256), by hand.
        new() { Id = 49 + OfTheMetals(0).Length + HomeChests.All.Count(c => !c.Found) + Beds.All.Length, Name = "bone-arrows", Makes = "bone-arrow", Count = 12, Needs = [("bone", 2), ("wood", 1)] },
        new() { Id = 50 + OfTheMetals(0).Length + HomeChests.All.Count(c => !c.Found) + Beds.All.Length, Name = "bat-drops", Makes = "night-drops", Needs = [("bat-wing", 2), ("mushroom", 1)] },
        new() { Id = 51 + OfTheMetals(0).Length + HomeChests.All.Count(c => !c.Found) + Beds.All.Length, Name = "bandages", Makes = "bandage", Needs = [("rag", 2), ("moss", 1)] },
        // Of what the rest of the dead leave (decision 0265): old linen makes a bandage by itself; and a jeweller sets two lenses in copper.
        new() { Id = 52 + OfTheMetals(0).Length + HomeChests.All.Count(c => !c.Found) + Beds.All.Length, Name = "linen-bandages", Makes = "bandage", Needs = [("linen", 1), ("moss", 1)] },
        new() { Id = 53 + OfTheMetals(0).Length + HomeChests.All.Count(c => !c.Found) + Beds.All.Length, Name = "glass-eye", Makes = "glass-eye", Needs = [("lens", 2), ("copper-bar", 1)], Station = "jewellers-bench" },
        // Of what the spiders leave (decision 0268): a ball of silk by hand; a bowstring, and gloves of the white weaver's own.
        new() { Id = 54 + OfTheMetals(0).Length + HomeChests.All.Count(c => !c.Found) + Beds.All.Length, Name = "silk-ball", Makes = "silk-ball", Needs = [("silk", 2)] },
        new() { Id = 55 + OfTheMetals(0).Length + HomeChests.All.Count(c => !c.Found) + Beds.All.Length, Name = "silk-string", Makes = "silk-string", Needs = [("silk", 8), ("wood", 1)], Station = "workbench" },
        new() { Id = 56 + OfTheMetals(0).Length + HomeChests.All.Count(c => !c.Found) + Beds.All.Length, Name = "weavers-gloves", Makes = "weavers-gloves", Needs = [("fine-silk", 4), ("silk", 2)], Station = "workbench" },
        // Glass, out of the stone of the desert; a dome of it; a net of silk; and three fireflies in a jar (decision 0270).
        new() { Id = 57 + OfTheMetals(0).Length + HomeChests.All.Count(c => !c.Found) + Beds.All.Length, Name = "glass", Makes = "glass", Needs = [("sandstone", 2), ("wood", 1)], Station = "furnace" },
        new() { Id = 58 + OfTheMetals(0).Length + HomeChests.All.Count(c => !c.Found) + Beds.All.Length, Name = "glass-dome", Makes = "glass-dome", Needs = [("glass", 2), ("wood", 2)], Station = "workbench" },
        new() { Id = 59 + OfTheMetals(0).Length + HomeChests.All.Count(c => !c.Found) + Beds.All.Length, Name = "silk-net", Makes = "silk-net", Needs = [("silk", 6), ("wood", 3)], Station = "workbench" },
        new() { Id = 60 + OfTheMetals(0).Length + HomeChests.All.Count(c => !c.Found) + Beds.All.Length, Name = "firefly-lamp", Makes = "firefly-lamp", Needs = [("glass", 1), ("caught-firefly", 3)] },
        // Of what the far lands give (decision 0282), by hand: arrows with cold at the tip; torches, bandages and drops of what grows and flies there; milk out of its shell. And charwood goes for coal in a furnace.
        new() { Id = 61 + OfTheMetals(0).Length + HomeChests.All.Count(c => !c.Found) + Beds.All.Length, Name = "ice-arrows", Makes = "ice-arrow", Count = 15, Needs = [("frost-shard", 1), ("arrow", 15)] },
        new() { Id = 62 + OfTheMetals(0).Length + HomeChests.All.Count(c => !c.Found) + Beds.All.Length, Name = "resin-torches", Makes = "torch", Count = 3, Needs = [("fir-resin", 1), ("wood", 1)] },
        new() { Id = 63 + OfTheMetals(0).Length + HomeChests.All.Count(c => !c.Found) + Beds.All.Length, Name = "cattail-torches", Makes = "torch", Count = 2, Needs = [("cattail", 2)] },
        new() { Id = 64 + OfTheMetals(0).Length + HomeChests.All.Count(c => !c.Found) + Beds.All.Length, Name = "cotton-bandages", Makes = "bandage", Needs = [("cotton-grass", 3)] },
        new() { Id = 65 + OfTheMetals(0).Length + HomeChests.All.Count(c => !c.Found) + Beds.All.Length, Name = "glow-drops", Makes = "night-drops", Needs = [("glow-wing", 2), ("mushroom", 1)] },
        new() { Id = 66 + OfTheMetals(0).Length + HomeChests.All.Count(c => !c.Found) + Beds.All.Length, Name = "coconut-milk", Makes = "coconut-milk", Needs = [("coconut", 1)] },
        new() { Id = 67 + OfTheMetals(0).Length + HomeChests.All.Count(c => !c.Found) + Beds.All.Length, Name = "char-coal", Makes = "coal", Needs = [("charwood", 2)], Station = "furnace" },
        // Arms for every way of fighting (decision 0285; Recipes.Arsenal.cs).
        .. OfTheArsenal(68 + OfTheMetals(0).Length + HomeChests.All.Count(c => !c.Found) + Beds.All.Length),
    ];

    static readonly Dictionary<string, RecipeKind> byName = All.ToDictionary(r => r.Name);

    public static int Count => All.Length;

    public static RecipeKind Of(int id) => All[id];

    /// <summary>The recipe with this name, or nothing if there is none.</summary>
    public static RecipeKind? Named(string name) => byName.GetValueOrDefault(name);

    static Recipes()
    {
        for (int i = 0; i < All.Length; i++)
            if (All[i].Id != i) throw new InvalidOperationException($"The recipe '{All[i].Name}' is at line {i} of the table but has id {All[i].Id}.");
    }
}
