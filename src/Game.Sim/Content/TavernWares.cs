// Who sells what at the tavern (decision 0146): the wares of each who trades, and what any of them may be after just then and pay double for. The prices are proposed, the owner's to judge.

namespace Game.Content;

public static class TavernWares
{
    /// <summary>How many wares a trader's window has room for.</summary>
    public const int Most = 12;

    /// <summary>What somebody may have with them; nothing for one who does not trade.</summary>
    public static TavernWare[] Of(Folk who) => who switch
    {
        Folk.Mikkel => [new("lantern", 48, 1, 1), new("frying-pan", 36, 1, 1, 7), new("music-box", 60, 1, 1, 6), new("old-boot", 2, 1, 1, 7), new("torch", 1, 10, 24), new("arrow", 1, 30, 60), new("red-pepper", 4, 2, 4, 7), new("wool-ball", 4, 1, 3, 8), new("tea-flask", 8, 1, 2, 5),
            new("wood-bow", 6, 1, 1, 6), new("stone-sword", 14, 1, 1, 6), new("pebble-charm", 16, 1, 1, 4), new("fish-bowl", 9, 1, 3)],
        Folk.Pernille => [new("bloom", 1, 6, 14), new("blossom", 1, 6, 14), new("tea-leaves", 2, 4, 8), new("moss", 1, 6, 12), new("cherry-wood", 1, 10, 20, 7), new("cherry-floor", 1, 12, 30, 6), new("picket-fence", 1, 8, 20, 7), new("cherry-door", 5, 1, 2, 5)],
        Folk.Yrsa => [new("red-pepper", 3, 4, 9), new("plum-jug", 6, 1, 3), new("tea-leaves", 2, 4, 8), new("tea-flask", 8, 1, 3, 8), new("palm-wood", 1, 10, 20, 7), new("palm-floor", 1, 12, 30, 6), new("palm-door", 4, 1, 2, 5), new("glow-ring", 120, 1, 1, 3)],
        Folk.Torben => [new("glow-ring", 110, 1, 1, 8), new("ember", 3, 3, 8), new("gel", 2, 6, 14), new("pebble-charm", 15, 1, 1, 7), new("lantern", 50, 1, 1, 4), new("stone", 1, 20, 40, 5)],
        Folk.Osvald => [new("cheese", 4, 5, 9), new("plum-jug", 6, 1, 3, 7), new("mushroom", 2, 4, 9), new("tea-leaves", 2, 2, 6, 5)],
        // (Once her book is full: Tavern.Deals.)
        Folk.Agnete => [new("salve", 5, 4, 8), new("tonic", 6, 3, 6), new("night-drops", 7, 3, 6), new("pot-shybell", 24, 1, 2, 6), new("pot-nightlamp", 30, 1, 2, 6), new("pot-emberwort", 30, 1, 2, 6), new("pot-skypad", 26, 1, 2, 5), new("pot-queens-petal", 28, 1, 1, 5), new("pot-crab-thrift", 24, 1, 2, 5), new("pot-echo-lily", 30, 1, 2, 5), new("pot-rockheart", 34, 1, 1, 4)],
        Folk.Kaj => [new("stone-pick", 14, 1, 1, 8), new("stone-sword", 14, 1, 1, 8), new("frying-pan", 34, 1, 1, 6), new("lantern", 46, 1, 1, 6), new("music-box", 56, 1, 1, 5), new("oak-door", 4, 1, 2, 8), new("castle-door", 5, 1, 2, 6), new("timber-wall", 1, 12, 30, 7),
            new("castle-wall", 1, 12, 30, 7), new("oak-floor", 1, 12, 30, 7), new("torch", 1, 8, 16), new("arrow", 1, 40, 80)],
        // (Nets, glass, and somewhere to keep what one has caught: decision 0270.)
        Folk.Linnea => [new("net", 8, 1, 1), new("glass-dome", 9, 1, 3), new("glass", 2, 3, 8), new("firefly-lamp", 14, 1, 1, 6), new("torch", 1, 6, 12), new("bloom", 1, 3, 8, 6)],
        _ => [],
    };

    /// <summary>What one of them may be after: they pay double for it while they are there.</summary>
    public static readonly string[] Wanted = ["mushroom", "gel", "ember", "bloom", "blossom", "moss", "tea-leaves", "cherry-wood", "palm-wood", "stone"];

    /// <summary>What they say as they show it; a thing is bought; sold; and there is no room or no money for more.</summary>
    public static readonly string[] Shows = ["*Look, do not touch. Fine, touch.", "Everything here has been somewhere.", "*Take your time. Then take two."], Bought = ["*It suits you.", "*A fine choice. I will miss it.", "*Pleasure. No, really."],
        Sold = ["*Ah! I know somebody who needs that.", "Deal. Before you change your mind.", "*That will do nicely."];
    public const string TooDear = "Come back with a few more coins.", NoRoom = "Your bag is full. Mine used to be.", NotThat = "That? No. Keep it, it likes you.";

    static TavernWares()
    {
        // Every ware is an item there is, and nobody buys for more than they sell it at.
        foreach (FolkKind kind in Folks.All)
            foreach (TavernWare ware in Of(kind.Who))
            {
                ItemKind item = Items.Named(ware.Item) ?? throw new InvalidOperationException($"{kind.Who} sells '{ware.Item}', which is no item.");
                if (item.Worth * (Array.IndexOf(Wanted, ware.Item) >= 0 ? 2 : 1) > ware.Price * 10) throw new InvalidOperationException($"{kind.Who} sells {ware.Item} for {ware.Price}, and somebody would buy it back for more.");
            }
        foreach (string name in Wanted)
            if (Items.Named(name) is not { Worth: > 0 }) throw new InvalidOperationException($"'{name}' is wanted, and nobody would give anything for it.");
    }
}
