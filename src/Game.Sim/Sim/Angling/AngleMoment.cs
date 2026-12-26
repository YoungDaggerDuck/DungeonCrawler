// Something that happens on a line and is to be seen (Angling.Told; decision 0157): the client shows it.

namespace Game.Sim;

public enum AngleMoment
{
    /// <summary>The float comes down on the water; dips; goes under.</summary>
    Falls, Dips, Under,

    /// <summary>One has struck and it is on the line; struck too soon; not struck at all, and it is gone.</summary>
    Struck, TooSoon, Gone,

    /// <summary>It fights; leaps out of the water; falls back into it; dives to the bottom.</summary>
    Fights, Leaps, FallsBack, Dives,

    /// <summary>The little bell on the rod: something rare is on its way to the float.</summary>
    Rings,

    /// <summary>The line has broken; it was let out so far that whatever it was is free; it is out of the water.</summary>
    Breaks, GotAway, Out,
}
