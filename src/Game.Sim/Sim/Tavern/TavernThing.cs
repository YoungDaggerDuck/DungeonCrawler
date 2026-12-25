// What the player can use at the tavern, with E or a click on it (decision 0145): Tavern.Uses.cs offers each where it is.

namespace Game.Sim;

public enum TavernThing
{
    None,

    /// <summary>Somebody to talk to.</summary>
    Person,

    /// <summary>A place to sit that nobody has.</summary>
    Seat,

    /// <summary>The chair across from the Stranger.</summary>
    Dare,

    /// <summary>What stands before the player at a table.</summary>
    Cup,

    /// <summary>The board with the notes; the mole by the hearth; the bed that is theirs for the night.</summary>
    Board, Mole, Bed,
}
