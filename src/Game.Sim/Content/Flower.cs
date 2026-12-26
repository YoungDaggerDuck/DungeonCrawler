// The eight flowers nobody has brought Agnete yet (Flowers.cs has the table; decision 0158). A save calls each by its name.

namespace Game.Content;

public enum Flower
{
    None,

    /// <summary>In a meadow: it shuts for whoever moves.</summary>
    Shybell,

    /// <summary>At a dark pond: it opens only where no flame is.</summary>
    Nightlamp,

    /// <summary>In a warren: a cinder, until fire is held to it.</summary>
    Emberwort,

    /// <summary>On the water of a skywell, out of reach of any hand.</summary>
    Skypad,

    /// <summary>In a glade: the petal the queen of the slimes wears.</summary>
    QueensPetal,

    /// <summary>On the hidden beach, on the back of a crab.</summary>
    CrabThrift,

    /// <summary>In the old forest: four that sing, and want to be sung to.</summary>
    EchoLily,

    /// <summary>Inside the rock, where it beats.</summary>
    Rockheart,
}
