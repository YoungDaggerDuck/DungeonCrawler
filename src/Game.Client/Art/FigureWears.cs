// What everything worn looks like on the player: a line to an item, which names its pieces as tools/mockups/explorer.py does (decision 0177). Something new to wear is a shape in that script, a name in its list of the layer it is of, and a line here; a name nobody wrote out stops the game as it starts, with a sentence.

using Game.Content;

namespace Game.Art;

public static class FigureWears
{
    public static readonly FigureWear[] All =
    [
        new(Items.BlossomHat, hat: "blossom", brim: true),
        new(Items.MossHood, hat: "hood"),
        new(Items.GlowcapCrown, hat: "crown"),
        new(Items.FishersHat, hat: "fisher", brim: true),
        new(Items.FlowerWreath, hat: "wreath"),
        new(Items.CaptainsHat, hat: "tricorn", brim: true),
        // Whoever sewed a coat of any kind made something for the neck to go with it.
        new(Items.BlossomRobe, body: "robe", neck: "shawl"),
        new(Items.MossTunic, body: "tunic", neck: "wool"),
        new(Items.BlossomSandals, legs: "stockings", feet: "sandals"),
        new(Items.MossLeggings, legs: "leaves", feet: "woolboots"),
        new(Items.Waders, legs: "waders", feet: "waders"),
        new(Items.RavenCloak, cloak: "ravens"),
        // Of copper and of bronze (decision 0196): the cape that goes with the breastplate hangs where a pack would.
        new(Items.LampCap, hat: "lampcap"), new(Items.CandleHat, hat: "candlehat", brim: true), new(Items.MoleCap, hat: "molecap"),
        new(Items.LampJacket, body: "lampjacket"), new(Items.QuiltedJacket, body: "quilted"), new(Items.DiggersApron, body: "digger"), new(Items.CopperBoots, legs: "copperlegs", feet: "copperboots"),
        new(Items.CrestedHelmet, hat: "crested"), new(Items.OwlHelmet, hat: "owlhelm"), new(Items.WatchHat, hat: "watchhat", brim: true),
        new(Items.Breastplate, body: "cuirass", neck: "redcape", packs: false), new(Items.FeatherMail, body: "scales", neck: "bluescarf"), new(Items.WatchCoat, body: "greatcoat"), new(Items.BronzeGreaves, legs: "bronzelegs", feet: "bronzeboots"),
    ];

    // By the item's number, for the scene asks every frame.
    static readonly FigureWear?[] byItem = ByItem();

    static FigureWear?[] ByItem()
    {
        var all = new FigureWear?[Items.All.Length];
        foreach (FigureWear wear in All) all[wear.Item] = wear;
        return all;
    }

    /// <summary>What an item looks like worn, or null for one that is not seen.</summary>
    public static FigureWear? Of(ushort item) => item < byItem.Length ? byItem[item] : null;

    /// <summary>True for a hat with a broad brim, by its number.</summary>
    public static bool Brimmed(byte hat)
    {
        foreach (FigureWear wear in All)
            if (wear.Brim == hat) return true;
        return false;
    }

    /// <summary>The number of a piece in its layer.</summary>
    public static byte Number(FigureLayer layer, string name)
    {
        int at = Array.IndexOf(FigureDrawings.Names[(int)layer], name);
        return at >= 0 ? (byte)at : throw new InvalidOperationException($"There is no {layer} called '{name}' in the player's pictures (tools/mockups/explorer.py); there are {string.Join(", ", FigureDrawings.Names[(int)layer])}.");
    }
}
