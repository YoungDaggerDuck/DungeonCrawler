// The cherry in the grove it grows in (decision 0135), in the real window: somebody goes to the nearest grove and stands in the middle of it, at its rim and between. build/shots/grove/, to be looked at.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class BlossomFilmTests
{
    const int TS = World.TS;

    [GpuTest]
    public static void TheGroveInBloom(Renderer2D renderer)
    {
        string folder = Repo.PathOf("build", "shots", "grove");
        if (Directory.Exists(folder)) Directory.Delete(folder, true);
        var art = new ArtLibrary();
        var h = new Hands(NewGame.Start(1), art);
        using var window = new WindowShots(renderer, art, h, folder);
        h.Say("/go grove").For(1.5);
        for (int i = 0; i < Bag.Hotbar; i++) h.Player.Bag.Put(i, ItemStack.Empty);
        h.RestPointer();
        // The middle of the trees near where one arrives.
        (int px, int py) = (Num.FloorToInt(h.Player.Body.X / TS), Num.FloorToInt(h.Player.Body.Y / TS));
        List<(int X, int Y)> trees = [.. from y in Enumerable.Range(py - 34, 69) from x in Enumerable.Range(px - 46, 93) where h.World.GetTile(TileLayer.Object, x, y) == Tiles.BlossomTree select (x, y)];
        Check.That(trees.Count >= 10, $"A grove is trees in bloom ({trees.Count}).");
        (int mx, int my) = ((int)trees.Average(t => t.X), (int)trees.Average(t => t.Y));
        foreach ((string name, int dx, int dy) in new[] { ("middle", 0, 0), ("west", -9, 2), ("east", 9, -2) })
        {
            h.Say($"/go {mx + dx} {my + dy}").For(14);         // (until what was said has faded)
            window.Save(name, pointer: false);
            Check.That(window.World.PetalsDrawn > 0, "Petals fall there.");
        }
        Check.That(trees.Select(t => ObjectArt.PictureAt(Tiles.BlossomTree, t.X, t.Y, 0)).Distinct().Count() > 2, "And the trees are not all one.");
    }
}
