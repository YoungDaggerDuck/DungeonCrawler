// The table of recipes (Game.Content's Recipes, decision 0036): every name in it answered, every product with
// its picture, nothing made from nothing, and no run of makings that could multiply an item.
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Ui;

namespace Tests.Game;

public static class RecipeTests
{
    [Test]
    public static void NoRecipeNeedsMoreThanTheWindowShows()
    {
        foreach (RecipeKind recipe in Recipes.All)
            Check.That(recipe.Needs.Length <= Layout.MostNeeds,
                $"The recipe '{recipe.Name}' needs {recipe.Needs.Length} things; the crafting window shows {Layout.MostNeeds} at most.");
    }

    [Test]
    public static void EveryNameInTheRecipesIsAnswered()
    {
        Check.That(Recipes.Count > 0, "There are recipes.");
        Check.Equal(Recipes.Count, Recipes.All.Select(r => r.Name).Distinct().Count(), "No two recipes share a name.");
        foreach (RecipeKind recipe in Recipes.All)
        {
            Check.Equal(recipe, Recipes.Named(recipe.Name), $"The recipe '{recipe.Name}' is found by its name.");
            Check.That(Items.Named(recipe.Makes) is { Id: > Items.None }, $"The recipe '{recipe.Name}' makes '{recipe.Makes}', which is an item.");
            Check.That(recipe.Count >= 1, $"The recipe '{recipe.Name}' makes at least one.");
            foreach ((string item, int count) in recipe.Needs)
                Check.That(Items.Named(item) is { Id: > Items.None } && count >= 1, $"The recipe '{recipe.Name}' needs '{item}', which is an item, at least once ({count}).");
            Check.Equal(recipe.Needs.Length, recipe.Needs.Select(n => n.Item).Distinct().Count(), $"The recipe '{recipe.Name}' names each thing it needs once.");
            if (!recipe.ByHand)
                Check.That(Tiles.Named(recipe.Station) is { Layer: TileLayer.Object }, $"The recipe '{recipe.Name}' is made at '{recipe.Station}', which is an object that can stand in the world.");
        }
        Check.That(Recipes.All.Any(r => r.ByHand) && Recipes.All.Any(r => !r.ByHand), "Some recipes are made by hand and some at a station.");
        Check.That(Recipes.All.Any(r => r.ByHand && r.Makes == Recipes.All.First(s => !s.ByHand).Station), "What the first station needs to be made is made by hand: no station needs itself to be made.");
    }

    [Test]
    public static void EveryProductHasItsIcon()
    {
        var art = new ArtLibrary();
        foreach (RecipeKind recipe in Recipes.All)
        {
            ushort made = Items.Named(recipe.Makes)!.Id;
            Check.That(art.Item(made).Width is > 0 and <= Layout.SlotSize - 2, $"What the recipe '{recipe.Name}' makes has a picture that fits a slot.");
            foreach ((string item, _) in recipe.Needs)
                Check.That(art.Item(Items.Named(item)!.Id).Width > 0, $"What the recipe '{recipe.Name}' needs ('{item}') has a picture.");
        }
    }

    [Test]
    public static void NothingIsMadeFromNothing()
    {
        foreach (RecipeKind recipe in Recipes.All)
        {
            Check.That(recipe.Needs.Length > 0 && recipe.Needs.Sum(n => n.Count) > 0, $"The recipe '{recipe.Name}' needs something.");
            Check.That(recipe.Needs.All(n => n.Item != recipe.Makes), $"The recipe '{recipe.Name}' does not need what it makes.");
        }
    }

    [Test]
    public static void NoRunOfMakingsCanMultiplyAnItem()
    {
        // An item leads to what is made from it. If no item leads back to itself, then whatever is made, an item
        // can only be had again from what lies before it, which nothing after it gives back: no run of makings,
        // however long, ends with more of an item than it could have begun with.
        var leadsTo = new Dictionary<string, HashSet<string>>();
        foreach (RecipeKind recipe in Recipes.All)
            foreach ((string item, _) in recipe.Needs)
                (leadsTo.TryGetValue(item, out var made) ? made : leadsTo[item] = []).Add(recipe.Makes);
        foreach (string start in leadsTo.Keys)
        {
            var seen = new HashSet<string>();
            var waiting = new Stack<string>(leadsTo[start]);
            while (waiting.Count > 0)
            {
                string item = waiting.Pop();
                Check.That(item != start, $"Nothing made from '{start}', however many makings on, is made into '{start}' again.");
                if (seen.Add(item) && leadsTo.TryGetValue(item, out var next)) foreach (string n in next) waiting.Push(n);
            }
        }
    }
}
