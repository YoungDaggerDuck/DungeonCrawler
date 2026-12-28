// What the hollows in the masses of harder rock look like in the game (milestone 25, decisions 0181 to 0183): each kind of them whole, in one picture as the broadest window would see it and with nothing of the interface, build/shots/hollows/<kind>-<n>.png. They are
// looked at beside the pictures the owner approved.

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

public static class HollowLookTests
{
    const int Wide = 34 * World.TS, High = 28 * World.TS;

    [GpuTest]
    public static void EveryKindOfHollowWhole(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        using var canvas = new GpuCanvas(renderer, Wide, High, depth: true);
        string asked = Environment.GetEnvironmentVariable("SANDBOX_HOLLOWS") ?? "";
        foreach (int seed in new[] { 2 })
        {
            Hands? h = null;
            foreach (StructureKind kind in Structures.All.Where(k => k.Ringed?.Room != null))
            {
                if (asked.Length > 0 && !asked.Split(',').Contains(kind.Name)) continue;
                h ??= new Hands(NewGame.Start(seed), art);
                h.Session.Spawning.Quiet = true;
                Plan plan = h.Session.Generation.Plan!;
                // The nearest of it to home, wherever that is.
                MassHollow? found = null;
                for (int within = 400; within <= 1000 && found == null; within += 300) found = plan.Masses!.Nearest(plan.Structures.IndexOf(kind.Name), 0, 0, within);
                Check.That(found != null, $"Seed {seed}: there is a {kind.Title} within a thousand tiles of home.");
                Laid laid = found!.Laid(plan);
                (int mx, int my) = (laid.X + laid.Width / 2, laid.Y + laid.Height / 2);
                Console.WriteLine($"    {kind.Name}: at ({laid.Go.X}, {laid.Go.Y}), {laid.Width} by {laid.Height} tiles");
                h.Session.Generation.EnsureAround((laid.Go.X + 0.5) * World.TS, (laid.Go.Y + 0.5) * World.TS);
                h.Player.StandAt((laid.Go.X + 0.5) * World.TS, (laid.Go.Y + 0.5) * World.TS);
                h.For(4);
                foreach (bool lit in new[] { false, true })
                {
                    if (lit)
                        foreach ((int dx, int dy) in new[] { (-5, -2), (5, -2), (0, 4) })
                            if (Nearest.Tile(laid.Go.X + dx, laid.Go.Y + dy, 5, (x, y) => !h.World.IsWall(x, y) && h.World.GetTile(TileLayer.Object, x, y) == Tiles.None && !Tiles.NoFooting(h.World.GetTile(TileLayer.Ground, x, y))) is { } at) h.World.SetTile(TileLayer.Object, at.X, at.Y, Tiles.Torch);
                    Repo.SaveShot($"hollows/{kind.Name}{(lit ? "-torches" : "")}.png", Pixels.Enlarged(Whole(renderer, canvas, art, h, mx, my), 2));
                }
            }
        }
    }

    [GpuTest]
    public static void InManyWorlds(Renderer2D renderer)
    {
        // The nearest room of each kind in several worlds, side by side: build/shots/hollows/worlds/<kind>.png. Two worlds in the suite, ten with SANDBOX_TEN=1, to look at before a room goes to the owner.
        int worlds = Environment.GetEnvironmentVariable("SANDBOX_TEN") == "1" ? 10 : 2, across = Math.Min(5, worlds);
        const int wide = 34 * World.TS, high = 27 * World.TS;
        var art = new ArtLibrary();
        using var canvas = new GpuCanvas(renderer, wide, high, depth: true);
        StructureKind[] kinds = [.. Structures.All.Where(k => k.Ringed?.Room != null && k.Name != "navy-marble-hall")]; // (navy lies far out, and not in every world)
        var sheets = kinds.ToDictionary(k => k.Name, _ => new PixelCanvas(across * wide, (worlds + across - 1) / across * high));
        for (int n = 0; n < worlds; n++)
        {
            var h = new Hands(NewGame.Start(101 + 7 * n), art);
            h.Session.Spawning.Quiet = true;
            Plan plan = h.Session.Generation.Plan!;
            foreach (StructureKind kind in kinds)
            {
                MassHollow? found = plan.Masses!.Nearest(plan.Structures.IndexOf(kind.Name), 0, 0, 480);
                Check.That(found != null, $"World {101 + 7 * n}: there is a {kind.Title} within 480 tiles of home.");
                Laid laid = found!.Laid(plan);
                int floor = laid.Rows.Sum(row => row.Count(c => c != Letters.Keep));
                Check.That(floor >= 9, $"World {101 + 7 * n}: the {kind.Title} at {laid.Go} is a room ({floor} tiles).");
                h.Session.Generation.EnsureAround((laid.Go.X + 0.5) * World.TS, (laid.Go.Y + 0.5) * World.TS);
                h.Player.StandAt((laid.Go.X + 0.5) * World.TS, (laid.Go.Y + 0.5) * World.TS);
                h.For(1);
                sheets[kind.Name].DrawImage(Whole(renderer, canvas, art, h, laid.X + laid.Width / 2, laid.Y + laid.Height / 2, wide, high), n % across * wide, n / across * high);
            }
        }
        foreach ((string name, PixelCanvas sheet) in sheets) Repo.SaveShot($"hollows/worlds/{name}.png", sheet);
    }

    [GpuTest]
    public static void TheOasisInSandstone(Renderer2D renderer)
    {
        // The nearest three oases of a world, each whole: build/shots/hollows/oasis-<n>.png.
        const int wide = 60 * World.TS, high = 48 * World.TS;
        var art = new ArtLibrary();
        using var canvas = new GpuCanvas(renderer, wide, high, depth: true);
        var h = new Hands(NewGame.Start(2), art);
        h.Session.Spawning.Quiet = true;
        Plan plan = h.Session.Generation.Plan!;
        int n = 0, kind = plan.Structures.IndexOf("skywell");
        foreach (Laid laid in plan.PlacedIn(-420, -420, 420, 420).Where(l => l.Kind == kind).OrderBy(l => Math.Abs(l.Go.X) + Math.Abs(l.Go.Y)).Take(3))
        {
            h.Session.Generation.EnsureAround((laid.Go.X + 0.5) * World.TS, (laid.Go.Y + 0.5) * World.TS);
            h.Player.StandAt((laid.Go.X + 0.5) * World.TS, (laid.Go.Y + 0.5) * World.TS);
            h.For(4);
            Repo.SaveShot($"hollows/oasis-{++n}.png", Pixels.Enlarged(Whole(renderer, canvas, art, h, laid.X + laid.Width / 2, laid.Y + laid.Height / 2, wide, high), 2));
            // And a room somebody dug into the rock at its north, with two torches: stone where nothing ever blew.
            int gx = laid.Go.X, top = laid.Go.Y;
            while (h.World.GetTile(TileLayer.Wall, gx, top) == Tiles.None && top > laid.Y - 8) top--;
            for (int y = top - 5; y <= top; y++)
                for (int x = gx - 3; x <= gx + 3; x++)
                    if (y < top - 1 || Math.Abs(x - gx) < 2) h.World.SetTile(TileLayer.Wall, x, y, Tiles.None);
            h.World.SetTile(TileLayer.Object, gx - 2, top - 3, Tiles.Torch);
            h.World.SetTile(TileLayer.Object, gx + 2, top + 1, Tiles.Torch);
            h.For(1);
            using var near = new GpuCanvas(renderer, Wide, High, depth: true);
            Repo.SaveShot($"hollows/oasis-{n}-dug.png", Pixels.Enlarged(Whole(renderer, near, art, h, gx, top + 3), 3));
        }
        Check.That(n > 0, "There is an oasis within 420 tiles of home.");
    }

    static PixelCanvas Whole(Renderer2D renderer, GpuCanvas canvas, ArtLibrary art, Hands h, int mx, int my, int Wide = Wide, int High = High)
    {
        using var drawn = new WorldRenderer(h.World, renderer, art);
        double x = mx * World.TS, y = my * World.TS;
        for (int k = 0; k < 3; k++)
        {
            Scene scene = h.Playing.Scene;
            scene.Shows(Wide / 2.0 + 8, High / 2.0 + 8);
            scene.Build(h.Session, 1, showTarget: false, showPlayer: false);
            (drawn.Temple, drawn.Pool, drawn.InPool, drawn.Waters, drawn.Sea) = (scene.Temple, scene.Pool, scene.InPool, scene.Waters, scene.Sea);
            renderer.Begin(canvas);
            drawn.Draw(new View(Wide, High, 1, (int)x - Wide / 2, (int)y - High / 2), h.Session.Clock, CollectionsMarshal.AsSpan(scene.Movers), CollectionsMarshal.AsSpan(scene.Lights));
            renderer.End();
        }
        return canvas.Read();
    }
}
