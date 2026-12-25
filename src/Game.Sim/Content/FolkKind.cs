// Who somebody of the tavern is (decision 0141): a line of Folks.cs. What they do there comes from it: when they get up and go to bed, how fast they walk, what they like to do and with whom they like to sit.

namespace Game.Content;

/// <param name="Who">Their name, as the rules know them.</param>
/// <param name="Name">Their name, as they are called.</param>
/// <param name="Does">What they do, in a word or two, as the window for talking says it.</param>
/// <param name="Sort">What they are to the tavern.</param>
public sealed record FolkKind(Folk Who, string Name, string Does, FolkSort Sort)
{
    /// <summary>What they like to do there: how much more than others, 0 for never. Anything not named is 1.</summary>
    public (TavernSpotKind Kind, double Much)[] Likes { get; init; } = [];

    /// <summary>With whom they like to be.</summary>
    public Folk[] Fond { get; init; } = [];

    /// <summary>How fast they walk, in pixels a second.</summary>
    public double Pace { get; init; } = 31;

    /// <summary>When they get up, and when they go to bed, in hours of the day; past 24 is the small hours. Each day differs from it by up to an hour.</summary>
    public double Up { get; init; } = 7.5;
    public double ToBed { get; init; } = 23.5;

    /// <summary>For one who lives near: how many evenings of ten they come, from when and until when.</summary>
    public int Evenings { get; init; } = 8;
    public double Comes { get; init; } = 17.5;
    public double Leaves { get; init; } = 23;

    /// <summary>For one who travels: how likely they are to be out for the day, of ten days; and who comes and goes with them, sharing their bed.</summary>
    public int Out { get; init; } = 3;
    public Folk With { get; init; }

    /// <summary>What they have before them of an evening, if it is not a mug.</summary>
    public bool Tea { get; init; }

    /// <summary>How high their voice is (1 as most), for the murmur of it.</summary>
    public double Voice { get; init; } = 1;

    /// <summary>How much they like something.</summary>
    public double Liking(TavernSpotKind kind)
    {
        foreach ((TavernSpotKind which, double much) in Likes)
            if (which == kind) return much;
        return 1;
    }
}
