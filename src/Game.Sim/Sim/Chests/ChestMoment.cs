// What happens to a chest that is to be seen (Chests.cs; decision 0169): the client shows it (Rendering/Scene.Chests.cs), and nothing in the simulation hears it.

namespace Game.Sim;

public enum ChestMoment
{
    /// <summary>The lid of one nobody has opened begins to go up; and it is up, and what is in it is seen.</summary>
    Creaks,
    Found,

    /// <summary>One that has been opened before is opened, and shut.</summary>
    Opens,
    Shuts,

    /// <summary>One that is locked, or waits for the night, is tried, and stays shut (decision 0212).</summary>
    Holds,

    /// <summary>One with legs has been caught, and sits down.</summary>
    Sits,
}
