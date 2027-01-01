// Linnea's book (Tavern.cs is the hub; decision 0270): she counts everything that has legs. Whatever one brings her that is not in it yet she looks at, draws, pays for, and gives back. As it fills she gives something of her own: two domes of glass, the silk net she no longer needs, a looking glass, and for all of it the pin off her hat.

using Engine;
using Game.Content;

namespace Game.Sim;

public sealed partial class Tavern
{
    /// <summary>What she pays for a new page, in silver, and for a golden one.</summary>
    public const int PagePays = 6, GoldenPays = 40;

    /// <summary>How full the book is, in pages that are not golden, when she gives something, and what.</summary>
    public static readonly (int Pages, string Item, int Count, string Says)[] BookGives =
    [
        (6, "glass-dome", 2, "*Six pages! Here, two domes. Keep the ones you like."),
        (14, "silk-net", 1, "*Fourteen. You need this more than I do. It is silk."),
        (24, "looking-glass", 1, "*Look through this. Then they do not mind you so much."),
        (35, "golden-pin", 1, "*That is all of them. All! Take the pin off my hat."),
    ];

    /// <summary>What she says to more than one new page at once.</summary>
    public static readonly string[] Several = ["*Oh. OH. Hold still. Not you, the others.", "*So many legs! Sit down, this will take a while."];

    // She draws all that is new: the last of it is what she reads out.
    void Draws(TavernState st)
    {
        TavernVisit you = st.You;
        Bag bag = s.Player.Bag;
        int many = 0, pays = 0, last = -1, had = s.Nets.Pages;
        for (int page; (page = s.Nets.New()) >= 0; many++)
        {
            s.Nets.Draws(page);
            pays += Netted.All[page].Golden ? GoldenPays : PagePays;
            last = page;
        }
        if (last < 0) return;
        you.Says = many > 1 ? One(st, Several) : Netted.All[last].Says + ".";
        foreach ((int pages, string item, int count, string says) in BookGives)
            if (had < pages && s.Nets.Pages >= pages)
            {
                you.Gives.Add((Items.Named(item)!.Id, count));
                you.Says = says;
            }
        s.Drops.Coins(bag.Earn(pays * Money.Silver), s.Player.Body.X, s.Player.Body.Y);
        s.Sounds.At(Cues.PagePressed, s.Player.Body.X, s.Player.Body.Y);
        s.Sounds.At(Cues.CoinsPaid, s.Player.Body.X, s.Player.Body.Y);
        Tell(TavernMoment.Paid, s.Player.Body.X, s.Player.Body.Y, Math.Min(9, pays));
    }
}
