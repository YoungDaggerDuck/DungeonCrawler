// Iron and steel, and how what is swung and worn of the metals is made (decisions 0196, 0203 and 0204; Recipes.cs is the hub, and has the bars of copper and bronze, the first picks, the furnace and the anvil). Copper is soft enough for a workbench; bronze, iron
// and steel want an anvil. Iron and steel are made at a bellows, which is of use beside a furnace alone.
//
// The numbers are proposed, the owner's to judge. A vein is some five bars (Ores.cs), so a weapon is less than a vein and a whole set two to three. What is worn is lined with moss.

namespace Game.Content;

public static partial class Recipes
{
    static RecipeKind[] OfTheMetals(int first)
    {
        RecipeKind Made(string makes, string station, params (string, int)[] of) => new() { Id = first++, Name = makes, Makes = makes, Needs = of, Station = station };
        // What each kind of weapon takes of copper, and of any harder metal, and of wood; and each piece of armour, and of the moss it is lined with.
        (string Kind, int Copper, int Harder, int Wood)[] arms = [("sword", 4, 5, 1), ("dagger", 2, 3, 1), ("spear", 3, 4, 3), ("hammer", 6, 7, 2), ("axe", 4, 5, 2), ("bow", 2, 3, 4)];
        (string Piece, int Copper, int Harder, int Moss)[] worn = [("helmet", 4, 5, 2), ("breastplate", 6, 7, 4), ("leggings", 5, 6, 3)];
        IEnumerable<RecipeKind> Of(Metal metal)
        {
            (string name, bool soft) = (Items.NameOf(metal), metal == Metal.Copper);
            string station = soft ? "workbench" : "anvil";
            foreach ((string kind, int copper, int harder, int wood) in arms) yield return Made($"{name}-{kind}", station, (name + "-bar", soft ? copper : harder), ("wood", wood));
            foreach ((string piece, int copper, int harder, int moss) in worn) yield return Made($"{name}-{piece}", station, (name + "-bar", soft ? copper : harder), ("moss", moss));
        }
        return
        [
            Made("bellows", "workbench", ("wood", 10), ("bronze-bar", 3), ("gel", 4)),
            Made("iron-bar", "bellows", ("iron-ore", 2), ("coal", 1)),
            Made("steel-bar", "bellows", ("iron-bar", 1), ("coal", 2)),
            Made("steel-pick", "anvil", ("steel-bar", 6), ("wood", 3)),
            Made("jewellers-bench", "workbench", ("wood", 10), ("copper-bar", 4), ("iron-bar", 2)),
            .. Of(Metal.Copper), .. Of(Metal.Bronze), .. Of(Metal.Iron), .. Of(Metal.Steel),
            // At the jeweller's bench (decision 0205): what is of lodestone, and the rings, a gem and two bars each.
            Made("lodestone-charm", "jewellers-bench", ("lodestone", 4), ("copper-bar", 1)),
            Made("compass", "jewellers-bench", ("lodestone", 2), ("bronze-bar", 2)),
            .. from gem in Gems.Names from metal in Enum.GetValues<Metal>() select Made($"{Items.NameOf(metal)}-{gem}-ring", "jewellers-bench", (gem, 1), (Items.NameOf(metal) + "-bar", 2)),
        ];
    }
}
