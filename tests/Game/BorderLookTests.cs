// What the silver meadow and the warm lagoon look like in the real window (decisions 0175 and 0176): build/shots/borders/<place>-<seed>.png, from the middle of each, in three worlds. They are looked at beside the mock-up the owner approved (docs/shots/m24/); here it is held that what moves in them is there.

using System.Runtime.InteropServices;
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

    [GpuTest]
    public static void BothPlacesWhole(Renderer2D renderer)
    {
        // Each of them in one picture, as the broadest window would see it, with nothing of the interface: build/shots/borders/whole-<place>-<seed>.png.
        const int wide = 34 * World.TS, high = 30 * World.TS;
        var art = new ArtLibrary();
        using var canvas = new GpuCanvas(renderer, wide, high, depth: true);
        foreach (string place in new[] { "silverlea", "warmwater" })
            foreach (int seed in new[] { 1, 2, 3 })
            {
                var h = new Hands(NewGame.Start(seed), art);
                h.Session.Spawning.Quiet = true;
                Plan plan = h.Session.Generation.Plan!;
                Laid laid = plan.Landmarks.Everywhere().First(l => l.Kind == plan.Structures.IndexOf(place));
                h.Say($"/go {laid.Middle.X} {laid.Middle.Y}").For(3);
                using var drawn = new WorldRenderer(h.World, renderer, art);
                double x = laid.Middle.X * World.TS, y = laid.Middle.Y * World.TS;
                for (int k = 0; k < 3; k++)
                {
                    Scene scene = h.Playing.Scene;
                    scene.Shows(wide / 2.0 + 8, high / 2.0 + 8);
                    scene.Build(h.Session, 1, showTarget: false, showPlayer: false);
                    (drawn.Temple, drawn.Pool, drawn.InPool, drawn.Waters, drawn.Sea) = (scene.Temple, scene.Pool, scene.InPool, scene.Waters, scene.Sea);
                    renderer.Begin(canvas);
                    drawn.Draw(new View(wide, high, 1, (int)x - wide / 2, (int)y - high / 2), h.Session.Clock, CollectionsMarshal.AsSpan(scene.Movers), CollectionsMarshal.AsSpan(scene.Lights));
                    renderer.End();
                }
                Repo.SaveShot($"borders/whole-{place}-{seed}.png", Pixels.Enlarged(canvas.Read(), 2));
            }
    }

    [GpuTest]
    public static void AshBlowsUpAndSettles(Renderer2D renderer)
    {
        // A walk through the silver meadow and out of it: every fifth of a second a frame, build/shots/borders/ash-NN.png.
        var art = new ArtLibrary();
        var h = new Hands(NewGame.Start(2), art);
        using var window = new WindowShots(renderer, art, h, Folder);
        h.Say("/go silverlea").For(0.5);
        for (int i = 0; i < Bag.Hotbar; i++) h.Player.Bag.Put(i, ItemStack.Empty);
        h.RestPointer();
        // The longest straight way there is through silver grass, west to east.
        World world = h.Session.World;
        int px = (int)Math.Floor(h.Player.Body.X / World.TS), py = (int)Math.Floor(h.Player.Body.Y / World.TS), best = 0, bx = px, by = py;
        for (int y = py - 24; y <= py + 24; y++)
            for (int x = px - 30, run = 0; x <= px + 30; x++)
            {
                run = world.GetTile(TileLayer.Ground, x, y) == Tiles.SilverGrass && Mover(world, x, y) ? run + 1 : 0;
                if (run > best) (best, bx, by) = (run, x - run + 1, y);
            }
        h.Say($"/go {bx} {by}").For(0.6);
        h.Down(Microsoft.Xna.Framework.Input.Keys.D);
        for (int k = 0; k < 12; k++)
        {
            h.For(0.2);
            if (k % 3 == 2) window.Save($"ash-{k:00}", pointer: false);
        }
        h.Up(Microsoft.Xna.Framework.Input.Keys.D);
        Console.WriteLine($"    a way of {best} tiles; {h.Playing.Scene.SilverStepsSeen} steps are seen, and there lies {h.Playing.Scene.Settlings.On(global::Game.Life.Settlings.You).Level} on them");
        Check.That(h.Playing.Scene.SilverStepsSeen > 6, "Their steps are seen in the grass.");
    }

    static bool Mover(World world, int x, int y) => world.GetTile(TileLayer.Wall, x, y) == Tiles.None && !Tiles.All[world.GetTile(TileLayer.Object, x, y)].Blocks;
}
