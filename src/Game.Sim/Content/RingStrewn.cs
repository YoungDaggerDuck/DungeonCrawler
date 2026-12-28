// What is strewn over a band of a ringed place (decisions 0070 and 0080; RingedRule.cs): a letter that lays the band's
// own ground with an object on it, strewn over the tiles of one band, one tile in so many or a count, by rules of
// nature: no two nearer than so much; in stands and patches (a group, its members near its first); only near some
// things, never near others; only so deep in its band; only at the water or off its shore; or as a stamp of several
// letters laid whole. Every rule is off unless a line says otherwise. Data only; Game.Gen's Forms/Strewing.cs strews
// it, each line from a generator of its own, and never so that what blocks cuts the walk from the door.

namespace Game.Content;

public sealed record RingStrewn
{
    /// <summary>What is strewn: a letter that lays its band's ground, with an object. With a stamp (Rows), its first letter.</summary>
    public required char Letter { get; init; }

    /// <summary>On the tiles of the band of this letter.</summary>
    public required char On { get; init; }

    /// <summary>One such tile in so many; 0 for a count instead.</summary>
    public int OneIn { get; init; }

    /// <summary>A count drawn from Least to Most (with OneIn 0): of things, or of groups if it comes in groups.</summary>
    public int Least { get; init; }

    /// <summary>With a count, its most; with OneIn, the most of them, or 0 for no bound.</summary>
    public int Most { get; init; }

    /// <summary>No two of the line nearer than this, across or down; 0 or 1 for no bound.</summary>
    public int Apart { get; init; }

    /// <summary>
    /// Each thing placed brings a group, a stand or a patch: so many of its letter in all, from GroupLeast to GroupMost
    /// (0 for none: each stands alone), the others within Spread of the first, across and down.
    /// </summary>
    public int GroupLeast { get; init; }
    public int GroupMost { get; init; }
    public int Spread { get; init; } = 1;

    /// <summary>No two groups' first tiles nearer than this; 0 for no bound. Apart is still between any two of the line.</summary>
    public int GroupsApart { get; init; }

    /// <summary>Only on a tile within Within of a tile holding one of these letters, as the place stands when the line begins. "" for anywhere.</summary>
    public string Near { get; init; } = "";
    public int Within { get; init; } = 1;

    /// <summary>Never on a tile within Clear of a tile holding one of these letters, as the place stands when the line begins. "" for no such rule.</summary>
    public string Off { get; init; } = "";
    public int Clear { get; init; } = 1;

    /// <summary>
    /// Only on tiles this deep in their band, counted from the band's outer edge: 1 is its outermost ring. 0 is no bound.
    /// </summary>
    public int From { get; init; }
    public int To { get; init; }

    /// <summary>
    /// A stamp of several letters laid together, such as ["123"] for a log of three tiles: every tile of it must be free,
    /// and it is laid whole or not at all, its upper left on the tile chosen. Empty for the one Letter. In a stamp the letter
    /// it lies On is a tile that has to be free and is left as it is, and '?' one that is not asked about (decision 0129).
    /// </summary>
    public string[] Rows { get; init; } = [];

    /// <summary>True for a line that is laid only where the one before it laid nothing (nor the one before that, if this is said of that too): a smaller thing where there was no room for the larger (decision 0176).</summary>
    public bool Else { get; init; }

    /// <summary>
    /// In so many places of so many (decision 0129), by the place's nature; lines with the same two numbers are strewn in the same places,
    /// so that a camp and its landing come together. 0 for every place.
    /// </summary>
    public int In { get; init; }
    public int Of { get; init; }

    /// <summary>Where by the water it may lie.</summary>
    public RingWhere Where { get; init; }

    /// <summary>
    /// Which side of the place it grows on (decision 0090): every place is parted by a line through its middle, its
    /// heading drawn from the place's nature and its course wandering a tile or so, so that kinds that keep to a side
    /// grow in areas of their own. 1 for one side, -1 for the other, 0 for anywhere. Within Mix tiles of the line either
    /// side may grow, so the two meet mixed, never along a hedge.
    /// </summary>
    public int Side { get; init; }
    public int Mix { get; init; } = 2;
}
