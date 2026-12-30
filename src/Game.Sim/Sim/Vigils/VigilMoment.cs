// What there is to be seen and heard at the place of five fires (Vigils.Told; decision 0226).

namespace Game.Sim;

public enum VigilMoment
{
    /// <summary>A fire is lit (the number is which); it has run along its channel to the chest (the number is how many have); and something steps out of one.</summary>
    Lights, Reaches, Steps,

    /// <summary>The chest holds, for something of the fires is still about, or none is lit; it draws a fire into itself (the number is which); and it opens (the number is how many there were).</summary>
    Holds, Draws, Opens,

    /// <summary>Whoever lit them is gone: a fire goes out (the number is which); and one of what came out of them with it.</summary>
    Dies, Fades,
}
