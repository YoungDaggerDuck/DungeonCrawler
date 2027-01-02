// The chests one makes for a home (decision 0207), in the order of their tiles and of their items: what each is of, how many slots it has, and what it takes. Those of wood hold three rows; each metal holds more, and the window shows three rows at a time. The numbers are proposed, the owner's to judge.

namespace Game.Content;

/// <summary>One of them. `Of` is its wood, and how much of it; `Bars` the metal it is bound in, and how many bars of it, if it is bound.</summary>
public sealed record HomeChest(string Name, string Title, (string Item, int Count) Of, (string Item, int Count)? Bars, int Room, string Station)
{
    /// <summary>True for one that nobody makes: it is found out in the lands (FoundChests.cs), and taken home once it is empty (decision 0212).</summary>
    public bool Found => Of.Count == 0;
}

public static class HomeChests
{
    public static readonly HomeChest[] All =
    [
        new("oak", "Oak chest", ("wood", 12), null, 30, "workbench"),
        new("palm", "Palm chest", ("palm-wood", 12), null, 30, "workbench"),
        new("cherry", "Cherry chest", ("cherry-wood", 12), null, 30, "workbench"),
        new("pine", "Pine chest", ("pine-wood", 12), null, 30, "workbench"),
        new("drift", "Driftwood chest", ("driftwood", 8), null, 30, "workbench"),
        new("copper", "Copper chest", ("wood", 12), ("copper-bar", 4), 40, "workbench"),
        new("bronze", "Bronze chest", ("wood", 12), ("bronze-bar", 4), 50, "anvil"),
        new("iron", "Iron chest", ("wood", 12), ("iron-bar", 5), 60, "anvil"),
        new("steel", "Steel chest", ("wood", 12), ("steel-bar", 5), 80, "anvil"),
        // And those of the lands.
        new("mossy", "Mossy chest", ("", 0), null, 30, ""),
        new("ember", "Ember chest", ("", 0), null, 40, ""),
        new("deep", "Deep chest", ("", 0), null, 50, ""),
        new("golden", "Golden chest", ("", 0), null, 80, ""),
        new("strong", "Strongbox", ("", 0), null, 60, ""),
        new("moon", "Moon chest", ("", 0), null, 50, ""),
        new("restless", "Chest with legs", ("", 0), null, 40, ""),
        new("goblin", "Goblin chest", ("", 0), null, 40, ""),
        // And of the far lands (milestone 30), one to each.
        new("frosted", "Frosted chest", ("", 0), null, 50, ""),
        new("reed", "Reed chest", ("", 0), null, 50, ""),
        new("mushroom", "Mushroom chest", ("", 0), null, 50, ""),
        new("cinder", "Cinder chest", ("", 0), null, 50, ""),
        new("marble", "Marble chest", ("", 0), null, 60, ""),
        new("bamboo", "Bamboo chest", ("", 0), null, 50, ""),
        new("painted", "Painted chest", ("", 0), null, 50, ""),
    ];
}
