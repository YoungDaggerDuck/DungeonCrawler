// A drop: some of one kind of item lying on the ground, with a small body so that it comes to rest outside
// walls. The drops system (Drops.cs) makes them, steps them and lets the player take them up; a chunk put
// away takes the drops lying in it along (Keeping), and a save holds them (Game.Saves' ThingsJson).

namespace Game.Sim;

public sealed class Drop
{
    /// <summary>Its own number, so that the client can tell one from another from frame to frame.</summary>
    public int Id { get; init; }

    public ushort Item { get; init; }
    public int Count { get; set; }

    /// <summary>A small body, so that a drop does not come to rest inside a wall.</summary>
    public Body Body;

    /// <summary>Where it was a tick ago, for the client to draw it between ticks.</summary>
    public double PreviousX, PreviousY;

    /// <summary>Its height above the ground, in art pixels, and its speed upwards: it hops once as it is thrown out.</summary>
    public double H, VH;

    /// <summary>Seconds since it was dropped.</summary>
    public double Age;

    /// <summary>How old it must be, in seconds, before it can be taken up: longer for one thrown out of the bag.</summary>
    public double TakenAfter = Drops.TakenAfter;

    /// <summary>
    /// True once the player, near enough to take it up, has been told there is no room for it: they are told
    /// once, not every tick, and again only after they have gone out of reach of it. It decides only a note,
    /// which nothing reads back, so it is neither saved nor hashed.
    /// </summary>
    public bool ToldNoRoom;
}
