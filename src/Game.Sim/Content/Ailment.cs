// What a blow or a shot may leave behind in the player (decision 0256): they burn for a moment, there is poison in them, or they are slow. What each does is in Ailments.cs; how long it lasts is on the blow's own line, and the player keeps count of it (Player.Ailments.cs).

namespace Game.Content;

public enum Ailment
{
    None,

    /// <summary>They burn: a little harm twice a second. Water puts it out.</summary>
    Burns,

    /// <summary>Poison: a little harm every second. It never takes the last of anybody.</summary>
    Poisoned,

    /// <summary>They go slower.</summary>
    Slowed,
}
