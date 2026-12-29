// The light thieves' den (milestone 29, decision 0217; the owner chose them of picture 120, 29 December 2026): a room in the stone with a hill of wax in it, and stuck in that whatever ever had a light. Laid by a letter to a tile (Structures.Sites.Folk.cs); where its people can be is in art pixels from its corner. Below that what they
// find bright, and what they lay before whoever gives them such a thing. What they do is Game.Sim's Wicks.

using Engine;

namespace Game.Content;

public static class WickPlan
{
    public static readonly string[] Rows =
    [
        "?????#########??????",
        "???###,,,,,,,###????",
        "??##,,,,,,,,,c,##???",
        "?##,c,,,,,,,,,,,##??",
        "##,,,,,,,,,,,,s,,#??",
        "#,,,,,,,,,,,,,,,,##?",
        "#,,s,,,,,,,,,,,,,,#?",
        "##,,,,,,,,,,,,,,,,##",
        "?#,c,,,,,,,,,s,,,,@+",
        "?##,,,,,,,,,,,,,,###",
        "??##,s,,,,,,,,c,##??",
        "???###,,,,,,,,###???",
        "?????####,,####?????",
        "????????####????????",
    ];

    public static int Wide => Rows[0].Length;
    public static int High => Rows.Length;

    /// <summary>The west tile of their heap's front row, and the middle of its foot, in tiles and in art pixels from the den's corner.</summary>
    public static readonly (int X, int Y) Heap = (7, 5);
    public static readonly (double X, double Y) Foot = (136, 96);

    public static readonly (string Tile, (int X, int Y, int State)[] At)[] Sets = [("wick-heap", [.. from north in Enumerable.Range(0, 2) from east in Enumerable.Range(0, 3) select (Heap.X + east, Heap.Y - north, (int)Tiles.PartState(Tiles.WickHeap, east, north))])];

    /// <summary>How many live there.</summary>
    public const int Many = 6;

    /// <summary>Where one of them can be about, all round the heap and in that order.</summary>
    public static readonly (double X, double Y)[] Spots = [(88, 78), (204, 60), (194, 82), (230, 98), (216, 124), (174, 112), (168, 156), (136, 132), (110, 152), (98, 110), (62, 122), (44, 100)];

    /// <summary>Where the three things lie that they set out, before the heap.</summary>
    public static readonly (double X, double Y)[] Shows = [(102, 128), (140, 136), (178, 128)];

    // What is bright, and how: a lamp's light, a fire kept in a stone, and what shines of itself like nothing they have.
    static readonly (string Item, int How)[] bright =
    [
        ("ember", 1), ("jelly-jar", 1), ("float-green", 1), ("float-amber", 1), ("float-blue", 1), ("pearl", 1), ("silver-ore", 1), ("cave-pearl", 1), ("opal-shell", 1),
        ("ruby", 2), ("topaz", 2), ("emerald", 2), ("aquamarine", 2), ("sapphire", 2), ("amethyst", 2), ("moonstone", 2), ("opal", 2), ("lantern", 2), ("emberheart", 2), ("moonheart", 2), ("float-lamp-green", 2), ("float-lamp-amber", 2), ("float-lamp-blue", 2), ("koi-pearl", 2),
        ("moon-pearl", 3), ("moon-pendant", 3), ("glow-ring", 3), ("firefly-jar", 3), ("violet-candle", 3), ("glowcap-crown", 3),
    ];

    static readonly Lazy<byte[]> how = new(() =>
    {
        var of = new byte[Items.Count];
        foreach ((string item, int much) in bright) of[(Items.Named(item) ?? throw new InvalidOperationException($"The light thieves want '{item}', and there is no such item.")).Id] = (byte)much;
        return of;
    });

    /// <summary>How bright they find a thing: 0 not at all, 3 more than anything they have.</summary>
    public static int Brightness(ushort item) => how.Value[item];

    // What they give for something bright. The first is of light itself; the second is something found.
    static readonly (string Item, int Count)[] lights = [("torch", 24), ("lantern", 1), ("lamplighters-glove", 1)];
    static readonly (string Item, int Count)[][] found =
    [
        [("night-drops", 2), ("salve", 2), ("tonic", 2), ("copper-ore", 16), ("coal", 9)],
        [("fox-paws", 1), ("round-shield", 1), ("beetle-shell", 1), ("whetstone", 1), ("long-tongs", 1), ("heart-locket", 1), ("warm-stone", 1), ("speckled-egg", 1), ("dragonfly", 1), ("violet-candle", 1), ("quiver", 1), ("boars-tusk", 1), ("frogs-tongue", 1), ("lucky-tooth", 1), ("cutpurse-knife", 1), ("snail-shell", 1)],
        [("magpies-hook", 1), ("canary", 1), ("echo-stone", 1), ("thorn-collar", 1), ("slime-button", 1), ("grey-feather", 1), ("homeward-bell", 1)],
    ];

    /// <summary>The third of the three is no thing: one of them comes along, for a day for each step of brightness.</summary>
    public const int Along = 2;

    /// <summary>What they set out, for a den, how many gifts it has had and how bright the last one was: the first (0) and the second (1) of the three. The same each time one looks.</summary>
    public static (ushort Item, int Count) Offer(int x, int y, int gifts, int brightness, int which)
    {
        int step = Math.Clamp(brightness, 1, 3) - 1;
        (string item, int count) = which == 0 ? lights[step] : found[step][Hash.Below(x * 31 + gifts, y, 0x51CF, found[step].Length)];
        return (Items.Named(item)!.Id, count);
    }
}
