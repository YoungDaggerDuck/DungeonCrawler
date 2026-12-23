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

    /// <summary>What the player is shown of more than one; "" for the title and an s.</summary>
    public string Plural { get; init; } = "";

    /// <summary>What the player is shown of so many: the title for one, the plural for more.</summary>
    public string TitleFor(int count) => count == 1 ? Title : Plural.Length > 0 ? Plural : Title + "s";

    /// <summary>A count of this kind in words, for a sentence: "1 torch", "5 torches", "3 stone".</summary>
    public string Counted(int count) => $"{count} {TitleFor(count).ToLowerInvariant()}";

    /// <summary>How many one slot holds.</summary>
    public int Stack { get; init; } = 99;

    /// <summary>For a digging tool: the harm of one strike (engine guide §8.3). 0 for what is not one.</summary>
    public int Harm { get; init; }

    /// <summary>For a tool: the seconds from one strike to the next.</summary>
    public double Swing { get; init; } = 0.35;

    /// <summary>The tile it places, by name. "" if it places none.</summary>
    public string Places { get; init; } = "";

    /// <summary>The blow it strikes with, by name (Blows.cs). "" if it strikes none.</summary>
    public string Blow { get; init; } = "";

    /// <summary>The shot it looses, by name (Shots.cs). "" if it looses none.</summary>
    public string Shoots { get; init; } = "";

    /// <summary>How much Glow one use of it takes (GlowStore, decision 0124). 0 for what takes none.</summary>
    public double Glow { get; init; }

    /// <summary>Where it is worn: the one kind of gear slot it fits. None for what is only carried.</summary>
    public Wear Wear { get; init; }

    /// <summary>Worn, how much it takes off what hits the player (engine guide §8.5: base − 0.75 × armour, never under a quarter).</summary>
    public int Armour { get; init; }

    /// <summary>Worn, how much further the light its wearer carries reaches, in tiles (LightKind.Carried).</summary>
    public double Light { get; init; }

    /// <summary>For an offering: the object it is laid on, by the tile's name (decision 0122). "" for all else.</summary>
    public string Offered { get; init; } = "";
}
