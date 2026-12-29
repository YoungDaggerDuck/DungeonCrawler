// The hermit's kettle (decision 0215): one puts three things in, and drinks what comes of it. Each thing has a savour, which is the kind of meal it leans to (MealKind.cs): what glows lets one see, stone lets one dig, what is hot lets one strike, and so on. Two of a
// savour make a drink of it, three make one that lasts twice as long, and three different ones make something odd, always the same for the same three. The numbers are proposed, the owner's to judge.

using Engine;

namespace Game.Content;

public static class Brews
{
    /// <summary>How many things go in; how long it takes until it is done, in seconds; and how long a drink of two of a savour and one of three does what it does.</summary>
    public const int Holds = 3;
    public const double Takes = 3.2, Lasts = 300, LastsLong = 600;

    /// <summary>What the kettle looks like with only water in it; from there on by MealKind; and what tastes of boots.</summary>
    public const int Water = 0, Boots = (int)MealKind.Sprouts + 1, Looks = Boots + 1;

    static readonly (MealKind What, string[] Of)[] savours =
    [
        (MealKind.Mends, ["honey", "plum-jug", "cheese", "salve", "coral-cup", "ship-biscuit", "fish-soup", "tonic"]),
        (MealKind.Sight, ["moss", "moonheart", "opal", "opal-shell", "jelly-jar", "night-drops", "glowcap-crown", "firefly-jar"]),
        (MealKind.Glow, ["bloom", "blossom", "tea-leaves", "dewleaf", "cupleaf", "flower-wreath"]),
        (MealKind.Stout, ["wood", "palm-wood", "cherry-wood", "pine-wood", "driftwood", "stonewood", "mushroom", "stone-shell", "crab-claw"]),
        (MealKind.Digs, ["earth", "stone", "slate", "deeprock", "sandstone", "rimstone", "white-marble", "rose-marble", "navy-marble", "basalt-column", "coal", "copper-ore", "tin-ore", "iron-ore", "silver-ore", "lodestone", "old-iron"]),
        (MealKind.Blows, ["ember", "emberheart", "red-pepper", "whisker"]),
        (MealKind.Strides, ["gel", "curlfern", "raven-feather", "grey-feather"]),
        (MealKind.Luck, ["coin", "lucky-coin", "pearl", "moon-pearl", "cave-pearl", "koi-pearl"]),
    ];

    static readonly Dictionary<ushort, MealKind> byItem = Table();

    static Dictionary<ushort, MealKind> Table()
    {
        var by = new Dictionary<ushort, MealKind>();
        foreach ((MealKind what, string[] of) in savours)
            foreach (string name in of)
                if (Items.Named(name) is { } item) by[item.Id] = what;
        // Every fish is quick, and every stone that is cut is lucky.
        foreach (FishKind fish in Fishes.All)
            if (Items.Named(fish.Name) is { } item) by[item.Id] = MealKind.Strides;
        foreach (string gem in Gems.Names)
            if (Items.Named(gem) is { } item) by[item.Id] = MealKind.Luck;
        return by;
    }

    /// <summary>What a thing leans to; None for what does not go in.</summary>
    public static MealKind Savour(ushort item) => byItem.GetValueOrDefault(item);

    /// <summary>What comes of three savours, in any order.</summary>
    public static Brew Of(MealKind a, MealKind b, MealKind c)
    {
        if (a == b && b == c) return new((int)a, a, LastsLong, Said(a));
        MealKind most = a == b || a == c ? a : b == c ? b : MealKind.None;
        if (most != MealKind.None) return new((int)most, most, Lasts, Said(most));
        // Three different ones: by which they are, in whatever order, so that the same three are always the same.
        return Hash.Below(1 << (int)a | 1 << (int)b | 1 << (int)c, 3, 0xB4E3, 14) switch
        {
            < 2 => new((int)MealKind.Feast, MealKind.Feast, 180, "Oh! All of it at once. I have only seen that twice."),
            < 5 => new((int)MealKind.Sprouts, MealKind.Sprouts, 60, "Mushrooms. Mind where you walk. No, do not mind."),
            < 8 => new(Boots, MealKind.None, 0, "Boots. Sooner or later it always tastes of boots."),
            _ => new((int)Later(a, b, c), Later(a, b, c), Lasts, "Hm. One of them won."),
        };
    }

    static MealKind Later(MealKind a, MealKind b, MealKind c) => (MealKind)Math.Max((int)a, Math.Max((int)b, (int)c));

    static string Said(MealKind what) => what switch
    {
        MealKind.Mends => "Sweet. That one mends you.",
        MealKind.Sight => "It glows, so you will see. It is not complicated.",
        MealKind.Glow => "Flowers. You will feel it in your fingers.",
        MealKind.Stout => "Tastes of bark. Nothing will hurt much.",
        MealKind.Digs => "Stone soup. Now go and dig something.",
        MealKind.Blows => "Careful, that is hot. So are you, now.",
        MealKind.Strides => "Quick! Before your feet leave without you.",
        MealKind.Luck => "Drink around the coin. There. Lucky.",
        _ => "",
    };
}
