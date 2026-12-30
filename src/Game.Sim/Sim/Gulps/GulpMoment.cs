// What there is to be seen and heard of the slime that ate a chest (Gulps.Told; decision 0218).

namespace Game.Sim;

public enum GulpMoment
{
    /// <summary>It is struck and wakes; it falls asleep again; it spits (the number is what); what it spat comes down; it comes down itself; a small one comes off it.</summary>
    Wakes, Nods, Spits, Splats, Slams, Buds,

    /// <summary>It swells for the last time; and it bursts.</summary>
    Swells, Bursts,

    /// <summary>It tears loose; it leaps; it comes down from a leap, or from the roof (the number is 1); it strikes the roof up there; it comes down over somebody; somebody inside it pulls at something (the number is what of its supper, or past those the chest); and it lets them out.</summary>
    Tears, Leaps, Comes, Roof, Swallows, Tugs, LetsOut,
}
