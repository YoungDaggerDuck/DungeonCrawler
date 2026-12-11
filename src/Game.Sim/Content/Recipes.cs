// The table of recipes (decision 0033): what can be made, of what, and where. A recipe is a line here; making
// it is the simulation's (Crafting), and the interface's crafting window shows the table in this order. The
// first loop of the game runs through it (decision 0034): roots cut for wood and loose stones taken up make a
// workbench by hand, and at a workbench a stone pick that breaks the stone a wooden pick rings off.
//
// Nothing here makes more of anything than it takes, whatever is made from whatever (RecipeTests): no run of
// makings can multiply an item.
namespace Game.Content;

public static class Recipes
{
    public static readonly RecipeKind[] All =
    [
        new() { Id = 0, Name = "workbench", Makes = "workbench", Needs = [("wood", 6), ("stone", 2)] },
        new() { Id = 1, Name = "torches", Makes = "torch", Count = 2, Needs = [("wood", 1), ("moss", 1)] },
        new() { Id = 2, Name = "stone-pick", Makes = "stone-pick", Needs = [("wood", 2), ("stone", 3)], Station = "workbench" },
        new() { Id = 3, Name = "stone-sword", Makes = "stone-sword", Needs = [("wood", 2), ("stone", 4)], Station = "workbench" },
        new() { Id = 4, Name = "fences", Makes = "fence", Count = 2, Needs = [("wood", 3)], Station = "workbench" },
        new() { Id = 5, Name = "wood-pick", Makes = "wood-pick", Needs = [("wood", 4)], Station = "workbench" },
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
