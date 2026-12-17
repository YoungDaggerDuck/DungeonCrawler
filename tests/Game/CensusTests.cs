// The census (decision 0060) and the simulation's light (decision 0061): what is counted as tiles change, chunks go
// and chunks come is what a count made afresh finds; and a place is lit only by a light within its lit reach that it
// can see.

using Engine;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class CensusTests
{
    // Every count and every list of lights the census keeps is what a census made afresh from the world finds.
    static void SameAsAfresh(Census census, World world, string when)
    {
        using var fresh = new Census(world);
        Check.Equal(world.ChunkCount, census.Chunks, $"{when}: the census counts every chunk in the world, and no other.");
        foreach (Chunk chunk in world.Chunks)
        {
            Check.That(census.CountsIn(chunk.Cx, chunk.Cy).SequenceEqual(fresh.CountsIn(chunk.Cx, chunk.Cy)),
                $"{when}: chunk ({chunk.Cx}, {chunk.Cy}) is counted as a count afresh finds it.");
            Check.That(census.LightsIn(chunk.Cx, chunk.Cy).SequenceEqual(fresh.LightsIn(chunk.Cx, chunk.Cy)),
                $"{when}: chunk ({chunk.Cx}, {chunk.Cy}) has its lights where a count afresh finds them.");
            int all = 0;
            foreach (int n in census.CountsIn(chunk.Cx, chunk.Cy)) all += n;
            Check.Equal(Chunk.Area * Chunk.Layers, all, $"{when}: every cell of every layer of chunk ({chunk.Cx}, {chunk.Cy}) is counted once.");
        }
    }

    [Test]
    public static void WhatIsCountedAsTilesChangeIsWhatACountAfreshFinds()
    {
        // Nine chunks of cave, with torches and glowcaps among them.
        var rows = new string[48];
        for (int y = 0; y < 48; y++)
            rows[y] = new string([.. Enumerable.Range(0, 48).Select(x => ".#.e,t.gj.o"[(int)(Hash.Bits(x, y, 5) % 11)])]);
        var play = new Play(new TextMap(rows));
        World world = play.World;
        Census census = play.Session.Census;
        SameAsAfresh(census, world, "As the session is made");

        TileKind[][] byLayer = [.. Enumerable.Range(0, 3).Select(l => Tiles.All.Where(k => (int)k.Layer == l || k.Id == Tiles.None).ToArray())];
        var random = new Mulberry32(7);
        var away = new Dictionary<(int, int), Chunk>();
        int changed = 0, wentAway = 0, cameBack = 0;
        for (int n = 1; n <= 2000; n++)
        {
            if (n % 40 == 0)
            {
                // A chunk is put away, or one put away comes back: changed while it was away, as one read from a
                // region file written by another session might be.
                (int cx, int cy) = (random.Below(3), random.Below(3));
                if (away.Remove((cx, cy), out Chunk? chunk))
                {
                    chunk.Tiles(TileLayer.Object)[random.Below(Chunk.Area)] = Tiles.Torch;
                    chunk.Tiles(TileLayer.Wall)[random.Below(Chunk.Area)] = Tiles.MossrockWall;
                    world.AddChunk(chunk);
                    cameBack++;
                }
                else if (world.GetChunk(cx, cy) is { } here)
                {
                    world.RemoveChunk(cx, cy);
                    away[(cx, cy)] = here;
                    wentAway++;
                }
            }
            else
            {
                int layer = random.Below(3);
                TileKind[] kinds = byLayer[layer];
                if (world.SetTile((TileLayer)layer, random.Below(48), random.Below(48), kinds[random.Below(kinds.Length)].Id)) changed++;
            }
            if (n % 100 == 0) SameAsAfresh(census, world, $"After {n} changes");
        }
        Check.That(changed > 1000 && wentAway >= 10 && cameBack >= 10, $"Tiles changed ({changed}), and chunks went away ({wentAway}) and came back ({cameBack}).");
        Check.That(census.CountsIn(100, 100).IsEmpty && census.LightsIn(100, 100).IsEmpty, "A chunk not in the world has nothing counted.");
    }

    [Test]
    public static void APlaceIsLitOnlyByALightItCanSee()
    {
        var play = new Play(new TextMap(
            "########################",
            "#t.....................#",   // a torch: 4 tiles off is lit, 5 is not, and 4 and 3 across and down is not
            "#......................#",
            "#......................#",
            "#......................#",
            "#......................#",
            "########################",
            "#t.#...................#",   // a wall between: dark however near
            "########################",
            "#gjjjjjjjjjjjjjjjjjjjjj#",   // a glowcap lights 2 tiles off, not 3
            "########################",
            "#.............t........#",   // a torch near a chunk's edge lights across it
            "########################",
            "#..@...................#",   // the player's own light lights nothing
            "########################"));
        Census census = play.Session.Census;

        Check.That(census.Lit(1, 1) && census.Lit(5, 1), "A torch lights its own tile, and one 4 tiles off.");
        Check.That(!census.Lit(6, 1), "A torch does not light a tile 5 tiles off: past 0.6 of its reach of 7.5.");
        Check.That(census.Lit(4, 4) && !census.Lit(5, 4), "3 across and 3 down is lit (4.2 tiles); 4 across and 3 down is not (5 tiles).");
        Check.That(census.Lit(2, 7) && !census.Lit(4, 7), "A wall between a torch and a place leaves the place dark.");
        Check.That(census.Lit(3, 9) && !census.Lit(4, 9), "A glowcap lights 2 tiles off, and not 3: 0.6 of its reach of 4.5.");
        Check.That(census.Lit(18, 11) && census.Lit(10, 11), "A torch lights tiles in the chunk beside its own.");
        Check.That(!census.Lit(3, 13) && !census.Lit(4, 13), "The light the player carries lights nothing.");
        Check.That(!census.Lit(8, 0), "A wall far from every light is dark.");

        // The light is read from the tiles as they are now.
        play.World.SetTile(TileLayer.Wall, 3, 1, Tiles.StoneWall);
        Check.That(!census.Lit(5, 1) && census.Lit(2, 1), "A wall built between the torch and a place darkens it.");
        play.World.SetTile(TileLayer.Object, 1, 1, Tiles.None);
        Check.That(!census.Lit(2, 1), "With the torch taken up, its tiles are dark.");
        play.World.SetTile(TileLayer.Object, 6, 1, Tiles.Torch);
        Check.That(census.Lit(4, 1) && census.Lit(8, 1), "A torch placed lights round it at once.");
    }
}
