// A recipe: one line of the table in Recipes.cs. It is data only, and names what it makes, what it needs and
// where it is made by string, as all content does (engine guide §8.2): the simulation's Crafting looks the
// names up and does the making, and a test checks that every name is answered.
namespace Game.Content;

public sealed record RecipeKind
{
    /// <summary>Its place in the table. Orders name a recipe by it; nothing saves it.</summary>
    public required int Id { get; init; }

    /// <summary>The name tests and the console use: lower case, with dashes.</summary>
    public required string Name { get; init; }

    /// <summary>The item it makes, by name (Items.cs).</summary>
    public required string Makes { get; init; }

    /// <summary>How many of it one making gives.</summary>
    public int Count { get; init; } = 1;

    /// <summary>What one making takes from the bag: items by name, and how many of each.</summary>
    public required (string Item, int Count)[] Needs { get; init; }

    /// <summary>The tile that must stand within reach for it to be made, by name (Tiles.cs); "" for one made by hand, anywhere.</summary>
    public string Station { get; init; } = "";

    /// <summary>For a recipe that somebody has to write down first: whose line of errands, and the errand after which they do (ErrandLines). Null for one that everybody knows.</summary>
    public (string Line, string Errand)? Learnt { get; init; }

    /// <summary>True for a recipe made by hand, anywhere.</summary>
    public bool ByHand => Station.Length == 0;
}
