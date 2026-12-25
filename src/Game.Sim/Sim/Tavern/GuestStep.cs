// What somebody at the tavern is doing with their feet (Guest.cs). Saved by its number: a new one goes last.

namespace Game.Sim;

public enum GuestStep
{
    /// <summary>They are at their place.</summary>
    There,

    /// <summary>They get up from it.</summary>
    Rises,

    /// <summary>They walk.</summary>
    Walks,

    /// <summary>They sit down, or step up to it.</summary>
    Settles,
}
