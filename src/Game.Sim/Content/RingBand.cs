// A band of a ringed place (decision 0070; RingedRule.cs): a letter, of the place's own legend or of the table, laid on
// the tiles of a span of depth, counted from the outline inwards. The last band fills the middle and is 0 deep. A band
// is a ground, or a wall on the outside alone (an outer shell, cut through at each door). Data only.

namespace Game.Content;

/// <summary>A band: its letter, and how many tiles deep it is (0 for the last, which fills the middle).</summary>
public sealed record RingBand(char Letter, int Deep);
