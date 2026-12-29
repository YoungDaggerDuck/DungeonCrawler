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
        // Armour of plain metal (decision 0196): the cloth at its neck goes with it, and neither scarf nor pack is worn over it.
        new(Items.CopperHelmet, hat: "copper"), new(Items.CopperBreastplate, body: "copper", neck: "copper", packs: false), new(Items.CopperLeggings, legs: "copper", feet: "copper"),
        new(Items.BronzeHelmet, hat: "bronze"), new(Items.BronzeBreastplate, body: "bronze", neck: "bronze", packs: false), new(Items.BronzeLeggings, legs: "bronze", feet: "bronze"),
        new(Items.IronHelmet, hat: "iron"), new(Items.IronBreastplate, body: "iron", neck: "iron", packs: false), new(Items.IronLeggings, legs: "iron", feet: "iron"),
        new(Items.SteelHelmet, hat: "steel"), new(Items.SteelBreastplate, body: "steel", neck: "steel", packs: false), new(Items.SteelLeggings, legs: "steel", feet: "steel"),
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
