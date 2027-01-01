// What the player can say to somebody at the tavern (decision 0145). Saved nowhere: which of them there are is worked out each time (Tavern.Talk.cs).

namespace Game.Sim;

public enum TavernAnswer
{
    /// <summary>Anything at all: they tell something of themselves, of others, of the world.</summary>
    Chat,

    /// <summary>What is there to eat and drink; and one of it (TavernChoice.Index: a TavernServed).</summary>
    Menu, Dish,

    /// <summary>A bed for the night; a round for everybody.</summary>
    Room, Round,

    /// <summary>What they sell.</summary>
    Trade,

    /// <summary>To show Linnea what one has caught that is not in her book (decision 0270).</summary>
    Shows,

    /// <summary>To come along; for so many days (TavernChoice.Index); to wait, or come along again; and to part.</summary>
    Hire, Days, Wait, Part,

    /// <summary>What their note on the board asks for is done.</summary>
    Deliver,

    /// <summary>A game of dice; for so many coins (TavernChoice.Index); and in it, to throw, and to keep what was thrown.</summary>
    Play, Stake, Throw, Keep,

    /// <summary>To be told what they have on their mind; the next leaf of it; yes, and not now; what it was again; and that it is done (TavernChoice.Index: which line of errands; decision 0156).</summary>
    Errand, On, Yes, Later, About, Hand,

    /// <summary>Back to all one can say; and goodbye.</summary>
    Back, Bye,
}
