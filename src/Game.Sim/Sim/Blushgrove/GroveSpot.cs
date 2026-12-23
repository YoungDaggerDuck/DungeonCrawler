// What one can use in the Blushgrove (decision 0137): each a thing one walks up to and presses E at, or clicks on itself. Blushgrove.Uses.cs says where each is, when it can be used and what comes of it.

namespace Game.Sim;

public enum GroveSpot : byte
{
    None,

    /// <summary>The old man: he thinks of what he would like, or of what there is still to do; he takes tea leaves, and he gives.</summary>
    Man,

    /// <summary>The cup he has filled.</summary>
    Cup,

    /// <summary>A tile of tea.</summary>
    Tea,

    /// <summary>The crock on the bridge: crumbs for the koi, or, with a flame, lights set out upon the water.</summary>
    Crock,

    /// <summary>The hot spring: in, and out again.</summary>
    Spring,

    /// <summary>A bellflower, by its place in the ring.</summary>
    Bell,

    /// <summary>The chest the bells bring up.</summary>
    Chest,

    /// <summary>The old man's fire: a flame to carry, or to put back.</summary>
    Hearth,

    /// <summary>A stone lantern, by its place in the plan's list.</summary>
    Lantern,

    /// <summary>A pole that a cord of paper lanterns hangs from.</summary>
    Pole,

    /// <summary>The paper lanterns under the old cherry.</summary>
    Papers,

    /// <summary>The altar before the shrine.</summary>
    Altar,

    /// <summary>The old cherry itself, once every lantern burns.</summary>
    Tree,

    /// <summary>The cushion at the table under it: one sits down, and the day goes by, or the evening.</summary>
    Cushion,
}

/// <summary>One of them, as it can be used now: which, where its foot is in the world's art pixels, and how broad and how high it is seen, for a click on the thing itself.</summary>
public readonly record struct GroveUse(GroveSpot Spot, int Index, double X, double Y, double Wide, double High);
