// What a ring does for whoever wears it (decision 0205): one thing each, by the gem that is set in it (GemRings.cs).

namespace Game.Content;

public enum RingGift
{
    /// <summary>Blows harm more, by a share.</summary>
    Melee,

    /// <summary>So large a share of all that hits counts double.</summary>
    Twice,

    /// <summary>What is shot and thrown harms more, by a share.</summary>
    Ranged,

    /// <summary>A heart comes back every so many seconds, in the middle of a fight too.</summary>
    Mends,

    /// <summary>Glow fills faster, by a share.</summary>
    Glow,

    /// <summary>What a wand does harms more, by a share.</summary>
    Magic,

    /// <summary>So many hearts more, for as long as it is worn.</summary>
    Hearts,
}
