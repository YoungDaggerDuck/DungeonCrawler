// What happens as a sword does what no other does (Feats.cs; decision 0238), for whoever shows it.

namespace Game.Sim;

public enum FeatMoment
{
    /// <summary>The blade itself has met somebody there: which of them it is (Feat).</summary>
    Met,

    /// <summary>The ground moves there, and a stone comes up; which of its row it is, from 0.</summary>
    StoneComes,

    /// <summary>A root comes up there, the so-manieth.</summary>
    RootComes,

    /// <summary>A hand of bone comes up out of the ground (decision 0274).</summary>
    HandComes,

    /// <summary>Fire bursts there; which of its row it is, from 0.</summary>
    FireBursts,

    /// <summary>A star is down.</summary>
    StarLands,

    /// <summary>One step past them all, from there, and the petals cut there.</summary>
    Steps,
    PetalsCut,

    /// <summary>Whoever was hit is stung, or bursts into splinters.</summary>
    Stung,
    Bursts,

    /// <summary>The cart starts, and breaks up.</summary>
    CartGoes,
    CartCrashes,

    /// <summary>The old whale calls, and a ring runs out from there.</summary>
    Calls,

    /// <summary>One lunge is over: from there, and how far it has gone. And bones have come down on somebody, there (decision 0284).</summary>
    Lunges,
    Rattles,

    /// <summary>A coin was in it.</summary>
    Coin,

    /// <summary>What flew from it has hit somebody, or a wall, or has flown as far as it does: its kind, by its place in Shots.</summary>
    ShotHits,
    ShotEnds,
}
