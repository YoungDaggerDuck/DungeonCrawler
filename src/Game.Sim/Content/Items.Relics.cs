// Swords there is only one of (decision 0238; Items.cs is the hub; the owner, 30 December 2026: "boss drops, unique swords, etc. they can look cooler and better", "some of those more unique swords can also be way larger in game - i.e., longer design and longer range etc. Think terraria! And more more cool effects!"): what a great
// beast leaves, or a place gives once. Each is a stroke of its own length (Blows.cs) and something no other does (Feat.cs). The captain's is the cutlass of the shore (Items.cs). Their pictures are RelicDrawings.g.cs (tools/mockups/uniques.py as the bag shows them, relics.py as they are in the hand).

namespace Game.Content;

public static partial class Items
{
    /// <summary>The first of them, and how many there are, in the order of the scripts, without the captain's.</summary>
    public static ushort FirstRelic => (ushort)(FirstUseful + UsefulKinds);
    public const int RelicKinds = 11;

    public static ushort OldStonesTooth => FirstRelic;
    public static ushort StrangersQuill => (ushort)(FirstRelic + 1);
    public static ushort Gulper => (ushort)(FirstRelic + 2);
    public static ushort WardensLamp => (ushort)(FirstRelic + 3);
    public static ushort FifthEmber => (ushort)(FirstRelic + 4);
    public static ushort GeodeHeart => (ushort)(FirstRelic + 5);
    public static ushort Starfall => (ushort)(FirstRelic + 6);
    public static ushort Petalfall => (ushort)(FirstRelic + 7);
    public static ushort Honeysting => (ushort)(FirstRelic + 8);
    public static ushort Railcutter => (ushort)(FirstRelic + 9);
    public static ushort Whalebone => (ushort)(FirstRelic + 10);

    /// <summary>True for one of them, the captain's too.</summary>
    public static bool IsRelic(ushort item) => item == Cutlass || item >= FirstRelic && item < FirstRelic + RelicKinds;

    static ItemKind[] Relics() =>
    [
        Relic(OldStonesTooth, "old-stones-tooth", "Old Stone's Tooth", Feat.Stones, 0.86, 900, "Its third blow brings stones up out of the ground. Heavy: it puts them off"),
        Relic(StrangersQuill, "strangers-quill", "The Stranger's Quill", Feat.Feathers, 0.42, 1200, "With its third stroke fly three feathers, and find them by themselves"),
        Relic(Gulper, "gulper", "Gulper", Feat.Jelly, 0.46, 700, "Every second cut spits jelly that sticks. Now and then with a coin in it"),
        Relic(WardensLamp, "wardens-lamp", "Warden's Lamp", Feat.Light, 0.42, 800, "Lights your way. The light of every second cut goes on. Harder in the dark"),
        Relic(FifthEmber, "fifth-ember", "Fifth Ember", Feat.Fire, 0.54, 1000, "With its third blow fire bursts along the ground"),
        Relic(GeodeHeart, "geode-heart", "Geode Heart", Feat.Splinters, 0.44, 800, "Grown, not made. Whoever falls by it bursts into splinters"),
        Relic(Starfall, "starfall", "Starfall", Feat.Stars, 0.46, 1000, "With its third stroke a star falls where you point"),
        Relic(Petalfall, "petalfall", "Petalfall", Feat.Petals, 0.50, 900, "Its third stroke is a long step through them. Then the petals cut again"),
        Relic(Honeysting, "honeysting", "Honeysting", Feat.Sting, 0.25, 800, "Quick. Its sting goes on hurting. Now and then a bee comes out of it"),
        Relic(Railcutter, "railcutter", "Railcutter", Feat.Cart, 0.62, 900, "Its third blow sends a cart down the line. Heavy: it puts them off"),
        Relic(Whalebone, "whalebone", "Whalebone", Feat.Call, 0.62, 1000, "The longest there is. With its third stroke the old whale calls, and drives them all away"),
    ];

    static ItemKind Relic(ushort id, string name, string title, Feat feat, double swing, int worth, string says) =>
        new() { Id = id, Name = name, Title = title, Plural = title, Stack = 1, Swing = swing, Blow = name, Feat = feat, Worth = worth, Says = says };
}
