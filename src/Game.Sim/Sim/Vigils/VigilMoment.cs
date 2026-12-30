// What there is to be seen and heard at the place of five fires (Vigils.Told; decision 0240).

namespace Game.Sim;

public enum VigilMoment
{
    /// <summary>A fire is lit (the number is which); something steps out of one; and all that came has been stood, and the fire begins to run to the chest.</summary>
    Lights, Steps, Stood,

    /// <summary>It is there (the number is how many have been): a seal is alight, and there is more in the chest than there was.</summary>
    Reaches,

    /// <summary>The chest holds, for something of the fires is still about, or none is lit; it draws a fire into itself (the number is which); and it opens (the number is how many there were).</summary>
    Holds, Draws, Opens,

    /// <summary>Whoever lit them is gone: a fire goes out (the number is which); one of what came out of them with it; and what was in the chest (the number is how many things).</summary>
    Dies, Fades, Lost,
}
