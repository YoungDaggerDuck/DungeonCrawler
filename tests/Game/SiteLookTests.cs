// The sites, each of them in one picture, as the game lays and lights them (milestone 29, decision 0213): build/shots/sites/whole-<site>-<seed>.png. With SANDBOX_SITES=geode,bees those alone, and with SANDBOX_SEEDS=1,2,3 in those worlds.

using System.Runtime.InteropServices;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class SiteLookTests
{
    /// <summary>Every site, by its name in the table: those there are a set number of near home, and those that lie in harder rock.</summary>
    internal static readonly string[] All = [.. Structures.All.Where(k => (k.Small || k.Name is "mother-lode" or "blind-lake") && !FarOff(k)).Select(k => k.Name)];

    /// <summary>And those of the far lands and the isles (decisions 0271 and 0272), which lie nowhere near it.</summary>
    internal static readonly string[] Far = [.. Structures.All.Where(FarOff).Select(k => k.Name)];

    static bool FarOff(StructureKind kind) => WorldShape.Zones[^1].Island is { } island && kind.Sites.Length > 0 && kind.Sites.All(s => island.Far.Any(f => f.Biome == s.Biome) || island.Isles.Any(i => i.Biome == s.Biome));

    /// <summary>One of a kind near home, wherever the plan has it.</summary>
    internal static Laid In(Plan plan, string name)
    {
        int kind = plan.Structures.IndexOf(name);
        if (Far.Contains(name)) return Commands.NearestStructure(plan, kind, 0, 0) ?? throw new InvalidOperationException($"There is no {name} in this world.");
        if (plan.Structures.All[kind].InMass < 0) return plan.Landmarks.Everywhere().First(l => l.Kind == kind);
        return plan.Masses!.Nearest(kind, 0, 0, 1200) is { } hollow ? hollow.Laid(plan) : throw new InvalidOperationException($"There is no {name} near home.");
    }

    /// <summary>A place of the world as a window that broad would show it, by itself: no interface, and nobody in it but who lives there.</summary>
    internal static PixelCanvas Seen(Renderer2D renderer, ArtLibrary art, Hands h, double tileX, double tileY, int tilesWide, int tilesHigh, bool player = false)
    {
        int wide = tilesWide * World.TS, high = tilesHigh * World.TS;
        using var canvas = new GpuCanvas(renderer, wide, high, depth: true);
        using var drawn = new WorldRenderer(h.World, renderer, art);
        double x = tileX * World.TS, y = tileY * World.TS;
        for (int k = 0; k < 3; k++)
        {
            Scene scene = h.Playing.Scene;
            scene.Shows(wide / 2.0 + 8, high / 2.0 + 8);
            scene.Build(h.Session, 1, showTarget: false, showPlayer: player);
            (drawn.Temple, drawn.Pool, drawn.InPool, drawn.Waters, drawn.Sea) = (scene.Temple, scene.Pool, scene.InPool, scene.Waters, scene.Sea);
            // (To see how a place is laid and not how dark it is: a lamp every five tiles.)
            if (Environment.GetEnvironmentVariable("SANDBOX_LIT") == "1")
                for (double ly = y - high / 2.0; ly < y + high / 2.0; ly += 80)
                    for (double lx = x - wide / 2.0; lx < x + wide / 2.0; lx += 80) scene.Lights.Add(new MovingLight { X = lx, Y = ly, Reach = 7, Colour = new Rgba(255, 236, 210), Strength = 0.8 });
            renderer.Begin(canvas);
            // (What goes wrong in the drawing is said, and not only that the canvas was still in use.)
            try { drawn.Draw(new View(wide, high, 1, (int)x - wide / 2, (int)y - high / 2), h.Session.Clock, CollectionsMarshal.AsSpan(scene.Movers), CollectionsMarshal.AsSpan(scene.Lights)); }
            finally { renderer.End(); }
        }
        return canvas.Read();
    }

    static string[] Asked(string name, string[] otherwise) => Environment.GetEnvironmentVariable(name)?.Split(',') ?? otherwise;

    [GpuTest]
    public static void EachWhole(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        foreach (string name in Asked("SANDBOX_SITES", All))
            foreach (int seed in Asked("SANDBOX_SEEDS", ["1"]).Select(int.Parse))
            {
                var h = new Hands(NewGame.Start(seed), art);
                h.Session.Spawning.Quiet = true;
                Laid laid = In(h.Session.Generation.Plan!, name);
                h.Say($"/go {laid.Go.X} {laid.Go.Y}").For(2.5);
                if (Environment.GetEnvironmentVariable("SANDBOX_ROWS") == "1") Console.WriteLine($"  {name}, seed {seed}, at {laid.X}, {laid.Y}:\n    " + string.Join("\n    ", laid.Rows));
                PixelCanvas seen = Seen(renderer, art, h, laid.X + laid.Width / 2.0, laid.Y + laid.Height / 2.0, laid.Width + 6, laid.Height + 6);
                Repo.SaveShot($"sites/whole-{name}-{seed}.png", Pixels.Enlarged(seen, 3));
            }
    }
}
