// What the arms for every way of fighting are made of, and where (decision 0285; Recipes.cs is the hub, Items.Arsenal.cs says what each does). The first of them are made by hand, so that whoever likes to throw or to cast begins on the first evening.
//
// What is thrown and used up is made in handfuls. A bow's or a gun's better ammunition is its plain one with a little of something from far away.

namespace Game.Content;

public static partial class Recipes
{
    static RecipeKind[] OfTheArsenal(int first)
    {
        RecipeKind Made(string makes, int count, string station, params (string, int)[] of) => new() { Id = first++, Name = makes, Makes = makes, Count = count, Needs = of, Station = station };
        return
        [
            Made("firefly-twig", 1, "", ("wood", 4), ("glow-berry", 3)),
            Made("sharp-stone", 5, "", ("stone", 1)),
            Made("walking-stick", 1, "", ("wood", 3), ("stone", 1)),
            Made("spark-stones", 1, "workbench", ("stone", 2), ("copper-bar", 2)),
            Made("bubble-wand", 1, "workbench", ("copper-bar", 3), ("gel", 8)),
            Made("short-bow", 1, "workbench", ("wood", 6), ("copper-bar", 2), ("silk", 2)),
            Made("sling-staff", 1, "workbench", ("wood", 6), ("rag", 2)),
            Made("bone-bow", 1, "workbench", ("bone", 14), ("silk", 4)),
            Made("gong", 1, "anvil", ("bronze-bar", 6), ("wood", 4)),
            Made("iron-star", 10, "anvil", ("iron-bar", 1)),
            Made("bola", 5, "anvil", ("iron-bar", 1), ("silk", 2)),
            Made("glass-knife", 10, "workbench", ("glass", 2)),
            Made("lodestone-disc", 1, "anvil", ("lodestone", 2), ("iron-bar", 2)),
            Made("iron-crossbow", 1, "anvil", ("iron-bar", 6), ("stonewood", 4), ("silk-string", 1)),
            Made("blunderbuss", 1, "anvil", ("iron-bar", 8), ("old-iron", 4), ("wood", 6)),
            Made("dust-devil", 1, "jewellers-bench", ("sandstone", 12), ("glass", 3)),
            Made("thunder-stone", 5, "", ("thunder-glass", 1), ("stone", 5)),
            Made("steel-arrow", 15, "anvil", ("arrow", 15), ("steel-bar", 1)),
            Made("steel-glaives", 1, "anvil", ("steel-bar", 6), ("fine-silk", 1)),
            Made("steel-javelin", 10, "anvil", ("steel-bar", 1), ("stonewood", 2)),
            Made("steel-repeater", 1, "anvil", ("steel-bar", 8), ("opal", 1), ("silk-string", 1)),
            Made("long-gun", 1, "anvil", ("steel-bar", 9), ("lens", 2), ("pine-wood", 4)),
            Made("opal-staff", 1, "anvil", ("steel-bar", 4), ("opal", 3)),
            Made("fire-arrow", 15, "", ("arrow", 15), ("sulphur", 1)),
            Made("feather-arrow", 15, "", ("arrow", 15), ("parrot-feather", 1)),
            Made("frost-bullet", 20, "", ("bullets", 20), ("frost-shard", 1)),
            Made("fire-bullet", 20, "", ("bullets", 20), ("sulphur", 1)),
            Made("coral-shot", 20, "", ("bullets", 20), ("coral", 2)),
            Made("spore-shot", 20, "", ("bullets", 20), ("spore-dust", 1)),
            // Useful things for iron and steel (decision 0286).
            Made("spyglass", 1, "jewellers-bench", ("lens", 2), ("bronze-bar", 2)),
            Made("grapnel", 1, "anvil", ("iron-bar", 4), ("silk-string", 2)),
            Made("ore-hammer", 1, "anvil", ("iron-bar", 6), ("stonewood", 4)),
            Made("runners-belt", 1, "jewellers-bench", ("fox-paws", 1), ("steel-bar", 1), ("fine-silk", 3)),
            Made("kite-shield", 1, "anvil", ("round-shield", 1), ("steel-bar", 6)),
            Made("night-boots", 1, "workbench", ("raven-feather", 6), ("fine-silk", 2)),
            Made("dowsing-rod", 1, "workbench", ("lodestone", 3), ("stonewood", 4)),
            Made("chest-bell", 1, "anvil", ("silver-ore", 5), ("steel-bar", 1)),
            Made("big-flask", 1, "anvil", ("tea-flask", 1), ("steel-bar", 2)),
            Made("silver-bandage", 3, "", ("bandage", 3), ("silver-ore", 1)),
        ];
    }
}
