// What one sets down at home and lives with (Tiles.cs is the hub): a fish bowl (decision 0159), whose state is the fish in it, one more than its place in Fishes.All, or 0 with none. Bowls.cs puts one in and takes it out; the client draws it swimming (Scene.Bowls.cs).

using Engine.Graphics;
using RareFlowers = Game.Content.Flowers;   // (Flowers is a tile here.)

namespace Game.Content;

public static partial class Tiles
{
    public const ushort FishBowl = 259;

    /// <summary>The first of eight: the flowers of the green book, each in its pot, in the order of the table of them (Flowers.cs, decision 0158).</summary>
    public const ushort FirstPot = 260;

    static TileKind[] HomeKinds() =>
    [
        new() { Id = FishBowl, Name = "fish-bowl", Title = "Fish bowl", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Light = new LightKind(2.6, new Rgba(140, 214, 226), Flicker: 0.03), Health = 1, Drops = "fish-bowl" },
        .. RareFlowers.All.ToArray().Select(static (kind, k) => new TileKind
        {
            Id = (ushort)(FirstPot + k), Name = "pot-" + kind.Name, Title = kind.Title, Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = 1, Drops = "pot-" + kind.Name,
            Light = kind.Is switch
            {
                Flower.Nightlamp => new LightKind(4.2, new Rgba(150, 196, 255), Flicker: 0.02), Flower.Emberwort => new LightKind(4.2, new Rgba(255, 158, 84), Flicker: 0.10),
                Flower.Skypad => new LightKind(2.4, new Rgba(214, 234, 255)), Flower.Rockheart => new LightKind(3.0, new Rgba(255, 104, 110), Flicker: 0.06), _ => null,
            },
        }),
    ];
}
