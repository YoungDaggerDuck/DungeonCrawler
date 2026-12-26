// Which way a ringed place's lobes lie in a row (decision 0070; RingedRule.cs): across, down, or either, as the place's
// own generator draws it. Data only.

namespace Game.Content;

public enum RingLies
{
    /// <summary>Across or down, as the place's generator draws.</summary>
    Either,

    /// <summary>West to east: a broad place, wider than it is high, as the screen is.</summary>
    Across,

    /// <summary>North to south.</summary>
    Down,
}
