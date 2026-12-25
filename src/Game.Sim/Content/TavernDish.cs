// What the tavern has on its slate (decision 0145): a line each, what it is called, what it costs in coins, how much health it gives back in all, for how long after a heart comes back of itself now and then, and how the slate puts that. The numbers are proposed,
// the owner's to judge.

namespace Game.Content;

public sealed record TavernDish(TavernServed Served, string Title, int Price, double Health, double Fed, string Says)
{
    /// <summary>How many times one takes of anything before it is gone.</summary>
    public const int Times = 3;

    public static readonly TavernDish[] All =
    [
        new(TavernServed.Mug, "Plum beer", 2, 20, 60, "2 hearts, and warm for a minute"),
        new(TavernServed.Tea, "Tea with honey", 1, 20, 40, "2 hearts, and good for the voice"),
        new(TavernServed.Stew, "Berit's stew", 5, 80, 600, "8 hearts, and for 10 minutes they come back by themselves"),
        new(TavernServed.Pie, "Plum pie", 4, 50, 360, "5 hearts, and for 6 minutes they come back by themselves"),
    ];

    /// <summary>What stands on the slate in the stew's place from the evening on which Berit has put perch in it (decision 0159; ErrandLines.Birger.cs, "soup").</summary>
    public static readonly TavernDish Soup = new(TavernServed.Stew, "Berit's fish soup", 5, 90, 900, "9 hearts, and for 15 minutes they come back by themselves");

    /// <summary>The line of what is served so, before or after there is soup; nothing for what is not on the slate.</summary>
    public static TavernDish? Of(TavernServed served, bool soup)
    {
        if (soup && served == Soup.Served) return Soup;
        foreach (TavernDish dish in All)
            if (dish.Served == served) return dish;
        return null;
    }
}
