// A moment at the keepers' house that is seen and heard (Keepers.Told; decision 0126). Nothing in the simulation reads one.

namespace Game.Sim;

public enum HouseMoment : byte
{
    /// <summary>The mirror has been turned.</summary>
    Turns,

    /// <summary>A flower has come up where the daylight passed.</summary>
    Grows,

    /// <summary>The lid is off the grate, and the sand runs away through it.</summary>
    SandRuns,

    /// <summary>The sluice is open, and the court's water sinks.</summary>
    WaterSinks,

    /// <summary>A room is awake: its light runs to the hall.</summary>
    Wakes,

    /// <summary>The flower in the hall opens; and what lay under it is there to be taken.</summary>
    Opens,
    Gives,
}
