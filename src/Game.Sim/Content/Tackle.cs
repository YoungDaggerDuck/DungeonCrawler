// What Birger ties on to the player's line for good, one thing after another (ErrandLines.Birger.cs; decision 0159). Each is an item that is held up as it is given and then goes with the book (ItemKind.Tackle), and helps with whatever rod is in hand. A save calls each by its item's name.

namespace Game.Content;

[Flags]
public enum Tackle
{
    None = 0,

    /// <summary>Something bites a quarter sooner.</summary>
    CorkFloat = 1,

    /// <summary>There is more time to strike.</summary>
    SharpHook = 2,

    /// <summary>The line goes out further, to where it is deep.</summary>
    LeadSinker = 4,

    /// <summary>What is rare bites oftener.</summary>
    SilverHook = 8,

    /// <summary>The line holds more.</summary>
    WhiskerLine = 16,

    /// <summary>What is nearly at the bank is had.</summary>
    LandingNet = 32,

    /// <summary>It rings when something rare comes to the float.</summary>
    RodBell = 64,
}
