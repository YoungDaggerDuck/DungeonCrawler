// What the slime that ate a chest is doing (Gulps.cs; decision 0218).

namespace Game.Sim;

public enum GulpAct
{
    /// <summary>It sleeps; it wakes; it sits there and looks; it swells, for it is about to spit; and it settles after that.</summary>
    Sleeps, Wakes, Waits, Bulges, Settles,

    /// <summary>It draws itself up; it has come down, and the floor with it; and it is about to burst.</summary>
    Rears, Lands, Bursts,

    /// <summary>It tears itself off the floor; it is low, about to leap; it is on its way to where it looked; up under the roof, its shadow after somebody; and on its way down from there.</summary>
    Springs, Crouches, Leaps, Soars, Falls,

    /// <summary>It has come down and lies there flat for a moment; and it has somebody inside it.</summary>
    Squats, Swallows,
}
