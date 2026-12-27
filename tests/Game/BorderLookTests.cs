// What the silver meadow and the warm lagoon look like in the real window (decisions 0175 and 0176): build/shots/borders/<place>-<seed>.png, from the middle of each, in three worlds. They are looked at beside the mock-up the owner approved (docs/shots/m24/); here it is held that what moves in them is there.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class BorderLookTests
{
    static readonly string Folder = Repo.PathOf("build", "shots", "borders");

    [GpuTest]
    public static void BothPlacesInThreeWorlds(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        foreach (string place in new[] { "silverlea", "warmwater" })
            foreach (int seed in new[] { 1, 2, 3 })
            {
                var h = new Hands(NewGame.Start(seed), art);
                using var window = new WindowShots(renderer, art, h, Folder);
                h.Say($"/go {place}").For(0.5);
                Plan plan = h.Session.Generation.Plan!;
                Laid laid = plan.PlacedIn(-400, -400, 400, 400).Where(l => l.Kind == plan.Structures.IndexOf(place)).MinBy(l => Math.Abs(l.Go.X - h.Player.Body.X / World.TS) + Math.Abs(l.Go.Y - h.Player.Body.Y / World.TS))!;
                (int x, int y) = laid.Find(place == "silverlea" ? Tiles.EmberTree : Tiles.IsleStone) is { } at ? (at.X, at.Y + (place == "silverlea" ? 2 : 0)) : laid.Middle;
                for (int i = 0; i < Bag.Hotbar; i++) h.Player.Bag.Put(i, ItemStack.Empty);
                h.RestPointer();
                h.Say($"/go {x} {y}").For(2.5);
                window.Save($"{place}-{seed}", pointer: false);
                if (place == "warmwater") Check.That(h.Playing.Scene.Waters.Any(w => w.Ready && w.Kind == Tiles.LagoonWater), $"Seed {seed}: the lagoon's water moves.");
            }
    }
}
