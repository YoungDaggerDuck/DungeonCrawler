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
        Relic(OldStonesTooth, "old-stones-tooth", "Old Stone's Tooth", Feat.Fangs, 0.86, 900, "Rock breaks out of the ground before you. Heavy: it puts them off"),
        Relic(StrangersQuill, "strangers-quill", "The Stranger's Quill", Feat.Feathers, 0.42, 1200, "Feathers fly from it and find them by themselves"),
        Relic(Gulper, "gulper", "Gulper", Feat.Jelly, 0.46, 700, "Slings jelly that sticks. Now and then it spits out a coin"),
        Relic(WardensLamp, "wardens-lamp", "Warden's Lamp", Feat.Light, 0.42, 800, "Lights your way. Its light cuts on, and harder in the dark"),
        Relic(FifthEmber, "fifth-ember", "Fifth Ember", Feat.Fire, 0.54, 1000, "Five hits light its coals. The next stroke is a wave of fire"),
        Relic(GeodeHeart, "geode-heart", "Geode Heart", Feat.Splinters, 0.44, 800, "Splinters fly on from whom you hit. Whoever falls bursts"),
        Relic(Starfall, "starfall", "Starfall", Feat.Stars, 0.46, 1000, "Every third stroke, stars fall where you point"),
        Relic(Petalfall, "petalfall", "Petalfall", Feat.Petals, 0.50, 900, "A long step with each stroke. Then the petals cut again"),
        Relic(Honeysting, "honeysting", "Honeysting", Feat.Sting, 0.25, 800, "Its sting goes on hurting. Bees come out of it and help"),
        Relic(Railcutter, "railcutter", "Railcutter", Feat.Cart, 0.62, 900, "Every third stroke sends a cart down the line. Heavy"),
        Relic(Whalebone, "whalebone", "Whalebone", Feat.Whale, 0.62, 1000, "The longest there is. Every third stroke, the old whale leaps"),
    ];

    static ItemKind Relic(ushort id, string name, string title, Feat feat, double swing, int worth, string says) =>
        new() { Id = id, Name = name, Title = title, Plural = title, Stack = 1, Swing = swing, Blow = name, Feat = feat, Worth = worth, Says = says };
}
