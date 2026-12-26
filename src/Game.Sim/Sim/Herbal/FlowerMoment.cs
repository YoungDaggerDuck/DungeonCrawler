// A moment of a flower of the green book that is seen and heard (Herbal.Told; decision 0158): the client throws up pollen, sparks and dust by it. Nothing in the simulation reads one.

namespace Game.Sim;

public enum FlowerMoment
{
    /// <summary>It is in the player's hand.</summary>
    Taken,

    /// <summary>The shybell, or the nightlamp, has shut; or is open.</summary>
    Shuts,
    Opens,

    /// <summary>The emberwort has caught; something has come to its light; it is in full flower.</summary>
    Catches,
    Comes,
    Flowers,

    /// <summary>The line has hold of the skypad.</summary>
    Hooked,

    /// <summary>The queen has fallen, and her petal comes down.</summary>
    Falls,

    /// <summary>The crab has seen the player and runs; digs itself in; is out again.</summary>
    Sees,
    Digs,
    Out,

    /// <summary>A lily sounds; the song was sung back right, or wrong; it was the last.</summary>
    Sings,
    Right,
    Wrong,
    Chorus,

    /// <summary>The rockheart beats; and is laid open.</summary>
    Beats,
    Bare,
}
