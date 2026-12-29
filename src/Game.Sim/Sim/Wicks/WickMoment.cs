// What there is to be seen and heard of the light thieves (Wicks.Told; decision 0217).

namespace Game.Sim;

public enum WickMoment
{
    /// <summary>One takes a torch out of the ground; one adds it to the heap; one is caught at it, and lets it fall.</summary>
    Takes, Sets, Caught,

    /// <summary>One sees something bright. One has been given to them (the number is the item); what was the player's is given back; the player has chosen (the number says which).</summary>
    Sees, Given, GivesBack, Chosen,

    /// <summary>One comes along; is beside the player again; and takes its leave.</summary>
    Joins, CatchesUp, Parts,
}
