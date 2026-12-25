// What one sets down at home and lives with (Tiles.cs is the hub): a fish bowl (decision 0159), whose state is the fish in it, one more than its place in Fishes.All, or 0 with none. Bowls.cs puts one in and takes it out; the client draws it swimming (Scene.Bowls.cs).

using Engine.Graphics;

namespace Game.Content;

public static partial class Tiles
{
    public const ushort FishBowl = 259;

    static TileKind[] HomeKinds() =>
    [
        new() { Id = FishBowl, Name = "fish-bowl", Title = "Fish bowl", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Light = new LightKind(2.6, new Rgba(140, 214, 226), Flicker: 0.03), Health = 1, Drops = "fish-bowl" },
    ];
}
