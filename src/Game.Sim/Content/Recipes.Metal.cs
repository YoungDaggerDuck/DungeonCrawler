// How what is swung and worn of copper and of bronze is made (milestone 26, decision 0196; Recipes.cs is the hub, and has the bars, the picks, the furnace and the anvil). Copper is soft enough for a workbench; bronze wants an anvil.
//
// The numbers are proposed, the owner's to judge. A vein is some five bars (Ores.cs), so a weapon is less than a vein and a whole set two to three. What is worn has moss under it, and a lamp a torch in it.

namespace Game.Content;

public static partial class Recipes
{
    static RecipeKind[] OfTheMetals(int first)
    {
        // What each kind of weapon takes of copper and of bronze, and of wood.
        (string Kind, int Copper, int Bronze, int Wood)[] arms = [("sword", 4, 5, 1), ("broadsword", 4, 5, 1), ("hook-sword", 4, 5, 1), ("dagger", 2, 3, 1), ("spear", 3, 4, 3), ("hammer", 6, 7, 2), ("axe", 4, 5, 2), ("bow", 2, 3, 4)];
        (string Item, bool Bronze, int Bars, string With, int Of)[] worn =
        [
            ("lamp-cap", false, 4, "torch", 1), ("candle-hat", false, 4, "torch", 1), ("mole-cap", false, 4, "moss", 2), ("miners-jacket", false, 6, "moss", 4), ("quilted-jacket", false, 6, "moss", 4), ("diggers-apron", false, 6, "moss", 4), ("copper-boots", false, 4, "moss", 2),
            ("crested-helmet", true, 5, "moss", 2), ("owl-helmet", true, 5, "moss", 2), ("watch-hat", true, 5, "moss", 2), ("breastplate", true, 7, "moss", 4), ("feather-mail", true, 7, "moss", 4), ("watch-coat", true, 7, "moss", 4), ("bronze-greaves", true, 5, "moss", 2),
        ];
        RecipeKind Made(string item, bool bronze, int bars, string with, int of) => new()
        {
            Id = first++, Name = item, Makes = item, Needs = [(bronze ? "bronze-bar" : "copper-bar", bars), (with, of)], Station = bronze ? "anvil" : "workbench",
        };
        return
        [
            .. arms.Select(a => Made("copper-" + a.Kind, false, a.Copper, "wood", a.Wood)), .. worn.Where(static w => !w.Bronze).Select(w => Made(w.Item, false, w.Bars, w.With, w.Of)),
            .. arms.Select(a => Made("bronze-" + a.Kind, true, a.Bronze, "wood", a.Wood)), .. worn.Where(static w => w.Bronze).Select(w => Made(w.Item, true, w.Bars, w.With, w.Of)),
        ];
    }
}
