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

    /// <summary>He goes down, and it looks as if that were all; the candles go out; his four wings open.</summary>
    Falters, Darkens, Crowned,

    /// <summary>He winds himself up; he whirls, told again and again as long as he does; he is giddy. He writes a stroke; and it takes fire.</summary>
    Winds, Whirls, Reels, Writes, Burns,

    /// <summary>He goes into the floor; the pool boils; he bursts out of it.</summary>
    Sinks, Boils, Erupts,

    /// <summary>His ravens gather abreast; and come.</summary>
    Abreast, Rushes,

    /// <summary>He goes up; feathers are on their way down; they are down; his shadow is there; he is.</summary>
    Soars, Showers, Rains, Plunges, Crashes,

    /// <summary>He is three.</summary>
    Splits,

    /// <summary>He has had enough; he sits at his table again, beaten or not.</summary>
    Yields, Won, Lost,

    /// <summary>Somebody behind the bar throws a mug; it has landed; it is drunk.</summary>
    Throws, Lands, Drinks,
}
