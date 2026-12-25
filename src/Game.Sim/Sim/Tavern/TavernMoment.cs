// What happens at the tavern that is to be seen for a moment (Tavern.Told): the client shows each in its own way. Nothing of it is kept.

namespace Game.Sim;

public enum TavernMoment
{
    /// <summary>The player sits down, gets up, takes of what stands before them, has emptied it.</summary>
    SitsDown, GetsUp, Takes, Empties,

    /// <summary>Something is set down before them; they pay so many coins; they are paid so many.</summary>
    Served, Pays, Paid,

    /// <summary>They pat the mole; they lie down; it is morning.</summary>
    Pats, LiesDown, Morning,

    /// <summary>The whole house drinks to them.</summary>
    Cheers,
}
