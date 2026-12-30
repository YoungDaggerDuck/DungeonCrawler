// What there is to be seen and heard of the watchers (Watchers.Told; decision 0239): the number is which of them, and its lamp is the one of that number.

namespace Game.Sim;

public enum WatchMoment
{
    /// <summary>The light of a lamp leaves it for one of them; it is there, and that one stirs; it steps down from its slab; and one that walks has put down a foot.</summary>
    LightGoes, Stirs, StepsDown, Steps,

    /// <summary>Its hands come down on the floor.</summary>
    Slams,

    /// <summary>One has fallen; one has turned to stone again where it stood, since nobody is there. The light goes back to its lamp from either; and it burns there again.</summary>
    Falls, Stiffens, LampBurns,

    /// <summary>The last of them has fallen, and all the lamps burn.</summary>
    Quiet,
}
