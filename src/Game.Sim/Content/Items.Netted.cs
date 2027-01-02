// What one catches insects and small animals with, what they are in the bag, and where they live at home (decision 0270; Items.cs is the hub). Netted.cs has the forty of them, a line each.

namespace Game.Content;

public static partial class Items
{
    /// <summary>The first of these: two nets, one from Linnea and one of silk; glass, and a dome of it; a lamp of fireflies; and two things Linnea gives for a fuller book.</summary>
    public static ushort Net => (ushort)(FirstSpoil + 30);
    public static ushort SilkNet => (ushort)(Net + 1);
    public static ushort Glass => (ushort)(Net + 2);
    public static ushort GlassDome => (ushort)(Net + 3);
    public static ushort FireflyLamp => (ushort)(Net + 4);
    public static ushort LookingGlass => (ushort)(Net + 5);
    public static ushort GoldenPin => (ushort)(Net + 6);

    /// <summary>The first of what a net holds, in the order of the pages of Linnea's book (Netted.All).</summary>
    public static ushort FirstNetted => (ushort)(Net + 7);

    static ItemKind[] OfTheNets() =>
    [
        new() { Id = Net, Name = "net", Title = "Net", Stack = 1, Swing = 0.46, Blow = "net", Worth = 50, Says = "Catches insects and small animals. It hurts nobody" },
        new() { Id = SilkNet, Name = "silk-net", Title = "Silk net", Stack = 1, Swing = 0.36, Blow = "silk-net", Worth = 260, Says = "Wider and quicker than the other" },
        new() { Id = Glass, Name = "glass", Title = "Glass", Plural = "Glass", Worth = 12, Says = "Melted out of sandstone" },
        new() { Id = GlassDome, Name = "glass-dome", Title = "Glass dome", Places = "glass-dome", Stack = 9, Worth = 50, Says = "Set it down and put an insect or a small animal in it. It will live there" },
        new() { Id = FireflyLamp, Name = "firefly-lamp", Title = "Firefly lamp", Places = "firefly-lamp", Stack = 9, Worth = 90, Says = "Set it down. Rain does not put it out" },
        new() { Id = LookingGlass, Name = "looking-glass", Title = "Looking glass", Plural = "Looking glasses", Stack = 1, Wear = Wear.Trinket, Calms = 0.5, Worth = 300, Says = "Small animals let you come twice as near" },
        new() { Id = GoldenPin, Name = "golden-pin", Title = "Linnea's golden pin", Plural = "Linnea's golden pins", Stack = 1, Wear = Wear.Trinket, Gilds = 3, Worth = 500, Says = "Golden insects come three times as often" },
        .. Netted.All.ToArray().Select(static (kind, k) => new ItemKind
        {
            Id = (ushort)(FirstNetted + k), Name = "caught-" + kind.Creature, Title = kind.Title, Plural = kind.Plural, Stack = 20, Swing = 0.4, Frees = kind.Creature, Worth = kind.Worth, Lucky = kind.Creature.StartsWith("ladybird", StringComparison.Ordinal) ? 0.15 : 0,
            Says = kind.Creature.StartsWith("ladybird", StringComparison.Ordinal) ? "While you carry one, creatures leave rare things a little more often" : kind.Golden ? "Let it go again, or keep it under glass. Some would pay a great deal" : "Let it go again, or keep it under glass",
        }),
    ];
}
