// What only a few of the enemies of the wide world have about them (decision 0265; Mob.cs is the hub): whether a keeper's lantern is out, and whether one that runs has slipped away.

namespace Game.Sim;

public sealed partial class Mob
{
    /// <summary>For how long yet its lantern is out, in seconds; 0 while it burns (Rousing.cs).</summary>
    public double Out { get; internal set; }

    /// <summary>True once it has slipped into a crack and is to be seen no more (States/Flee.cs): it is taken away in the same tick.</summary>
    public bool Gone { get; private set; }

    internal void Slips() => Gone = true;

    /// <summary>True for one that has just run into rock, until its blow is over (BlowKind.Stuns).</summary>
    public bool Stunned { get; internal set; }
}
