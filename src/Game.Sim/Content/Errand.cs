// One thing that somebody asks for, as a link of a line (ErrandLine.cs; decision 0156): what it is, how they tell it, and what they give for it.
//
// Whatever is said may begin with a sign of how it is said, as everything at the tavern (TavernExchange.Mark), and each leaf is short enough for four lines of the window. Nothing of it is asked for in the corner of the screen in other words than its title.

namespace Game.Content;

/// <param name="Name">What a save calls it: its own within its line.</param>
/// <param name="Kind">What is asked for.</param>
/// <param name="What">Which item, creature, place (a structure) or deed, by its name.</param>
/// <param name="Count">How many of it.</param>
/// <param name="Title">What it is called in the corner of the screen and in the book.</param>
public sealed record Errand(string Name, ErrandKind Kind, string What, int Count, string Title)
{
    /// <summary>What they say when one comes to them and they have this to ask; and what one answers to be told.</summary>
    public string Hail { get; init; } = "";
    public string Opens { get; init; } = "What is it?";

    /// <summary>How they tell it, a leaf at a time; and what they say when one has said yes.</summary>
    public required string[] Tells { get; init; }
    public string Agreed { get; init; } = "*Good.";

    /// <summary>While it is under way: what one asks them, and what they say again, short.</summary>
    public string Asks { get; init; } = "What was it again?";
    public required string Reminds { get; init; }

    /// <summary>When it is done: what one says as one hands it over, and what they say then, a leaf at a time.</summary>
    public string Hands { get; init; } = "It is done";
    public required string[] Thanks { get; init; }

    /// <summary>Who takes it, if that is somebody else than who asked.</summary>
    public Folk Taker { get; init; }

    /// <summary>Where it leads: one place, or a few, each with a needle in the corner of the screen and a pin on the map until what is to be found there has been. None for an errand that leads nowhere.</summary>
    public Lead[] Leads { get; init; } = [];

    /// <summary>For a deed, the item whose picture stands for it in the corner of the screen, by its name.</summary>
    public string Picture { get; init; } = "";

    /// <summary>True if what is to be brought is only shown, and stays with the player.</summary>
    public bool Keeps { get; init; }

    /// <summary>What they give the player as they set out, and when it is done, by the items' names; and the coins beside that.</summary>
    public (string Item, int Count)[] Lends { get; init; } = [];

    /// <summary>True if what was lent is taken back when it is done; and true if whoever takes it waits for the player where it leads, and not at the tavern (Errands.Waits.cs).</summary>
    public bool TakesBack { get; init; }
    public bool Waits { get; init; }

    /// <summary>What they say out there to whoever speaks to them.</summary>
    public string[] Waited { get; init; } = [];

    /// <summary>And what they say there for the rest of that night, once it is done: they do not get up and go at once.</summary>
    public string[] Lingers { get; init; } = [];

    public (string Item, int Count)[] Gives { get; init; } = [];
    public int Coins { get; init; }

    /// <summary>What the book says of it afterwards.</summary>
    public required string Written { get; init; }
}
