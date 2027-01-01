// What comes of standing still (Player.cs is the hub; decision 0266): with a cactus's flower about them somebody is harder to hurt, and with a rootling's cap of leaves nothing sees them that is not right beside them.

using Game.Content;

namespace Game.Sim;

public sealed partial class Player
{
    /// <summary>After how long on one spot each begins, in seconds; how much armour it is; and from how near they are seen all the same, in tiles.</summary>
    public const double BracesAfter = 0.5, LeafsAfter = 0.9, SeenWithin = 1.5;
    public const int BracedBy = 10;

    /// <summary>For how long they have not moved from where they are, in seconds; no more is counted than ten.</summary>
    public double StillFor { get; private set; }

    /// <summary>They stand as a cactus does.</summary>
    public bool Braced => StillFor >= BracesAfter && Alive && Bag.Has(Trick.Braces);

    /// <summary>They stand there as leaves, and have struck at nothing for a moment.</summary>
    public bool Leafy => StillFor >= LeafsAfter && SinceUse >= LeafsAfter && Alive && Bag.Has(Trick.Leafs);

    void StandsStill(double dt) => StillFor = Math.Abs(Body.X - PreviousX) + Math.Abs(Body.Y - PreviousY) > 0.02 || Walking ? 0 : Math.Min(10, StillFor + dt);
}
