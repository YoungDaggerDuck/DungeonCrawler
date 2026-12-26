// What a flower of the green book is at (Herbal.cs; decision 0158). Each kind has only some of them.

namespace Game.Sim;

public enum FlowerAct
{
    /// <summary>Nothing is going on with it: shut, cold, silent, or shyly open.</summary>
    Rests,

    /// <summary>It has been woken: the emberwort has caught, the queen is about, the lilies sing.</summary>
    Wakes,

    /// <summary>The crab runs from whoever it sees; or has dug itself in and comes up somewhere else.</summary>
    Runs,
    Digs,

    /// <summary>The lilies wait for the player to sing; or have heard a note that was not theirs.</summary>
    Listens,
    Wrong,

    /// <summary>It can be taken.</summary>
    Ripe,
}
