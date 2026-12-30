// What there is to be seen and heard in a drowned room (Drowned.Told; decision 0228).

namespace Game.Sim;

public enum DrownedMoment
{
    /// <summary>The chain is pulled; the stone is out of the drain; the last of the water goes down it; it gurgles, and is about to come back; it comes.</summary>
    Pulls, Opens, Gulps, Warns, Comes,

    /// <summary>Somebody is washed out of it; a thing falls dry; the chest's lid gives a little; and it is open.</summary>
    Washes, Dries, Loosens, Lid,
}
