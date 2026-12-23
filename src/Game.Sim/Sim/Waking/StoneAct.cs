// What the waking stone is doing (Waking.cs; decision 0122). Each has its seconds counted in WakingState.For, and the client draws it by them.

namespace Game.Sim;

public enum StoneAct : byte
{
    /// <summary>Somebody stands in the lock: its signs light one after another. Let go of, they go out again and it sleeps on.</summary>
    Stirs,

    /// <summary>It comes up out of the floor.</summary>
    Rises,

    /// <summary>It stands at home and its hands do the work.</summary>
    Fists,

    /// <summary>Bent low, its mask in reach of a pick.</summary>
    Bows,

    /// <summary>A piece of the mask has broken: it throws its head back.</summary>
    Reels,

    /// <summary>It goes down into the moss.</summary>
    Dives,

    /// <summary>Under the moss, after the player.</summary>
    Slides,

    /// <summary>The moss heaves where it is about to come up.</summary>
    Heaves,

    /// <summary>It has burst up out of the moss.</summary>
    Bursts,

    /// <summary>The moss is gone from over it: it comes up where it is, and then bows.</summary>
    Strands,

    /// <summary>Its moment is over: it stamps, and every torch near it is thrown down.</summary>
    Stamps,

    /// <summary>It drinks every light there is.</summary>
    Drinks,

    /// <summary>In the dark, it sends the blocks of the floor up along lines of the lock.</summary>
    Hungers,

    /// <summary>In the air, on its way somewhere.</summary>
    Hops,

    /// <summary>Bent over a fire it has come to drink, its mask in reach.</summary>
    Feeds,

    /// <summary>The mask is off. The light comes back.</summary>
    Frees,

    /// <summary>Home again, it settles down to sleep.</summary>
    Settles,
}
