// A kind of item: one line of the table in Items.cs. It is data only. What using it does is in the system
// all of its kind go through (the simulation's Player, Digging and Building); its picture is in the client's art.

namespace Game.Content;

public sealed record ItemKind
{
    /// <summary>The number stacks of this kind are stored as. It may change between versions; the name never does.</summary>
    public required ushort Id { get; init; }

    /// <summary>The name that saves and tables use: lower case, with dashes. It never changes.</summary>
    public required string Name { get; init; }

    /// <summary>What the player is shown.</summary>
    public required string Title { get; init; }

    /// <summary>How many one slot holds.</summary>
    public int Stack { get; init; } = 99;

    /// <summary>For a digging tool: the harm of one strike (engine guide §8.3). 0 for what is not one.</summary>
    public int Harm { get; init; }

    /// <summary>For a tool: the seconds from one strike to the next.</summary>
    public double Swing { get; init; } = 0.35;

    /// <summary>The tile it places, by name. "" if it places none.</summary>
    public string Places { get; init; } = "";
}
