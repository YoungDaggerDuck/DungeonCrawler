// What happens at the shore that is to be seen (Shore.cs; decision 0168): the client shows it (Rendering/Scene.Finds.cs), and nothing in the simulation hears it.

namespace Game.Sim;

public enum ShoreMoment
{
    /// <summary>A chest's lid goes up; what is in it is seen; and it gives what it holds.</summary>
    ChestCreaks,
    ChestOpens,
    ChestGives,

    /// <summary>A cask is broken open.</summary>
    CaskBursts,

    /// <summary>Sand is thrown out at a cross; and the chest under it is free.</summary>
    Digs,
    DugUp,

    /// <summary>A letter, a shell or a pearl is taken up.</summary>
    LetterTaken,
    ShellTaken,
    PearlTaken,

    /// <summary>What the sea has left is taken to pieces: a net, a trunk, an anchor, a boat.</summary>
    TakenApart,

    /// <summary>The horn is blown; the gulls are called; one of them strikes; a chart is unrolled.</summary>
    HornBlown,
    GullsCalled,
    GullStrikes,
    ChartUnrolled,

    /// <summary>The sea has left something new where something was taken.</summary>
    WashedUp,
}
