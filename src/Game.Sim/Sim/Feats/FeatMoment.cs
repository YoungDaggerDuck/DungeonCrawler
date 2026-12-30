// What happens as a sword does what no other does (Feats.cs; decision 0238), for whoever shows it.

namespace Game.Sim;

public enum FeatMoment
{
    /// <summary>The blade itself has met somebody there: which of them it is (Feat).</summary>
    Met,

    /// <summary>A tooth of rock breaks out of the ground there; which of its row it is.</summary>
    Fang,

    /// <summary>The five coals are all alight; and it goes off.</summary>
    Alight,
    Burns,

    /// <summary>One coal more: so many now.</summary>
    Coal,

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

    /// <summary>The whale comes up there, and comes down there.</summary>
    WhaleRises,
    WhaleLands,

    /// <summary>A coin was in it.</summary>
    Coin,

    /// <summary>What flew from it has hit somebody, or a wall, or has flown as far as it does: its kind, by its place in Shots.</summary>
    ShotHits,
    ShotEnds,
}
