// What a note (Note.cs) tells the player about: something taken up, no room for it, a tile too hard for the
// tool, and the developer's console answering (Commands.cs).

namespace Game.Sim;

public enum NoteKind
{
    /// <summary>Some of an item was taken up into the bag.</summary>
    Took,

    /// <summary>A drop lies at the player's feet with no room in the bag for it.</summary>
    NoRoom,

    /// <summary>A tile is too hard for the tool that struck it: it rang off.</summary>
    TooHard,

    /// <summary>A command was carried out, and says what it did.</summary>
    Reply,

    /// <summary>A command could not be carried out, and says why.</summary>
    Refused,

    /// <summary>A command found what was asked for, at a tile.</summary>
    Found,

    /// <summary>A skill went up a level.</summary>
    LevelUp,
}
