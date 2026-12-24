// A moment of the fight with the Stranger that is seen and heard (Dare.Told; decision 0149): the client throws up feathers and shakes the screen by it, and has whoever hides call something out. Nothing in the simulation reads one.

namespace Game.Sim;

public enum DareMoment : byte
{
    /// <summary>The first candle turns; he has made up his mind; whoever sat there has got up in time.</summary>
    Looks, Decides, LetsBe,

    /// <summary>His wings open: the chair goes over, and the house runs.</summary>
    Rises,

    /// <summary>He goes through where somebody stood; and it met somebody.</summary>
    Sweeps, Strikes,

    /// <summary>A handful of feathers let go; one stands in the floor; they are called home; one is home.</summary>
    Looses, Stands, Calls, Home,

    /// <summary>His wings beat once.</summary>
    Beats,

    /// <summary>He comes apart; a raven turns to dive; one is struck and gone; the one with his eyes is struck; they come together.</summary>
    Bursts, Caws, Scatters, Found, Joins,

    /// <summary>He lies on the floor; he shakes himself.</summary>
    Drops, Wakes,

    /// <summary>He has had enough; he sits at his table again, beaten or not.</summary>
    Yields, Won, Lost,

    /// <summary>Somebody behind the bar throws a mug; it has landed; it is drunk.</summary>
    Throws, Lands, Drinks,
}
