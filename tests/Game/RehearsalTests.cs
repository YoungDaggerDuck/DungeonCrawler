// What the game makes ready while the title is up (decision 0252; the client's Rehearsal.cs), so that nothing is made in the frame it is met in.

using System.Diagnostics;
using Engine.Testing;
using Game.Art;
using Game.Art.Terrain;
using Game.Client;
using Game.Content;

namespace Tests.Game;

public static class RehearsalTests
{
    [Test]
    public static void WhatIsMetForTheFirstTimeIsReady()
    {
        var art = new ArtLibrary();
        Rehearsal.WorkOut(art);
        // A pixel of every ground, every pattern asked for once: nothing of them is still to be worked out.
        long start = Stopwatch.GetTimestamp();
        int asked = 0;
        for (ushort kind = 1; kind < Tiles.All.Length; kind++)
        {
            if (!TerrainLooks.HasGround(kind)) continue;
            GroundLook look = TerrainLooks.Ground(kind);
            _ = look.Plain?.At(3, 5);
            _ = look.Tile?.At(3, 5);
            asked++;
        }
        _ = (art.Grove, art.Tavern);
        double took = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
        Check.That(asked > 40, $"There are grounds to ask ({asked}).");
        Check.That(took < 20, $"Every ground and both great places answer at once, all told ({took:F1} ms).");
    }

    [Test]
    public static void AllOfAnAssemblyCanBeCompiledAhead()
    {
        int many = Rehearsal.Compile(typeof(global::Engine.Num).Assembly);
        Check.That(many > 400, $"Every method of the engine that can be is compiled, and none of them called ({many}).");
        Check.That(Rehearsal.Compile(typeof(global::Engine.Num).Assembly) == many, "And asked again there are as many.");
    }
}
