// Which recipe is of which sort (RecipeSort.cs, decision 0251), told once from what it makes: every one is of one sort beside all of them.

using Game.Art;
using Game.Content;

namespace Game.Ui;

public static class RecipeSorts
{
    public const int Count = 5;

    /// <summary>What each is called, beside the pointer; and the picture on its tab.</summary>
    public static readonly string[] Names = ["Everything", "Tools and supplies", "Weapons", "To wear", "To build with"];
    public static readonly InterfacePicture[] Pictures = [InterfacePicture.SortAll, InterfacePicture.SortTools, InterfacePicture.SortWeapons, InterfacePicture.SortWear, InterfacePicture.SortBuild];

    static readonly RecipeSort[] of = [.. Recipes.All.Select(static r => Of(Items.Named(r.Makes)!))];

    /// <summary>True if a recipe is among those of a sort.</summary>
    public static bool Has(RecipeSort sort, RecipeKind recipe) => sort == RecipeSort.All || of[recipe.Id] == sort;

    static RecipeSort Of(ItemKind made)
    {
        if (made.Wear != Wear.None) return RecipeSort.Wear;
        if (made.LoadFor.Length > 0 || made.Loads.Length > 0 || made.Shoots.Length > 0 || made.Blow.Length > 0 && made.Harm == 0) return RecipeSort.Weapons;
        // What is set down is to build with, but for what gives light and what other things are made at.
        return Tiles.Named(made.Places) is { } tile && tile.Light == null && Game.Sim.Crafting.StationOf(tile.Id) == null && !tile.Fire ? RecipeSort.Build : RecipeSort.Tools;
    }
}
