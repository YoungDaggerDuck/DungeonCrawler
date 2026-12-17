// What lives where (decision 0049): what is put in a chunk when it is first made is the plan's creatures in it,
// in the plan's order, then what its biomes' life rules put on its open ground. The same chunk made twice gets
// the same; one brought back gets none again.

using Engine;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class LifeTests
{
    const int TS = World.TS;

    // The chunks round a tile, so many each way.
    static IEnumerable<(int Cx, int Cy)> Round((int X, int Y) tile, int reach)
    {
        int cx = Num.FloorDiv(tile.X, Chunk.Size), cy = Num.FloorDiv(tile.Y, Chunk.Size);
        for (int j = cy - reach; j <= cy + reach; j++)
            for (int i = cx - reach; i <= cx + reach; i++)
                yield return (i, j);
    }

    [Test]
    public static void WhatLivesInABiomeIsPutThereWhenItsChunkIsFirstMade()
    {
        foreach (int seed in new[] { 1, 42 })
        {
            var plan = new Plan(seed);
            var again = new Plan(seed);

            // The plan's creatures come first, in its own order, each in its chunk, once.
            var planned = new List<Spawn>();
            for (int cy = -7; cy < 7; cy++)
                for (int cx = -7; cx < 7; cx++)
                {
                    List<Spawn> here = Life.In(plan, ChunkGen.Make(plan, cx, cy));
                    List<Spawn> own = [.. here.Where(plan.Spawns.Contains)];
                    Check.That(here.Take(own.Count).SequenceEqual(own), $"Seed {seed}: in chunk ({cx}, {cy}), the plan's creatures come first.");
                    Check.That(own.SequenceEqual(plan.Spawns.Where(own.Contains)), $"Seed {seed}: in the plan's own order.");
                    planned.AddRange(own);
                }
            Check.Equal(plan.Spawns.Count, planned.Count, $"Seed {seed}: every creature of the plan is put in its chunk, once.");

            // Each ring biome's creatures stand on open ground of that biome, by its rules, the same every time.
            foreach (string name in new[] { "mossdeep", "cinderways" })
            {
                int biome = plan.Rules.IndexOf(name);
                ushort creature = Creatures.Named(Biomes.Named(name)!.Life[0].Creature)!.Id;
                int count = 0;
                foreach ((int cx, int cy) in Round(plan.Map.MiddleOf(biome), 3))
                {
                    Chunk chunk = ChunkGen.Make(plan, cx, cy);
                    List<Spawn> here = Life.In(plan, chunk);
                    Check.That(here.SequenceEqual(Life.In(again, ChunkGen.Make(again, cx, cy))), $"Seed {seed}: chunk ({cx}, {cy}) made twice gets the same creatures.");
                    foreach (Spawn spawn in here)
                    {
                        int i = Chunk.Index(spawn.X - chunk.TileX, spawn.Y - chunk.TileY);
                        bool open = chunk.Tiles(TileLayer.Ground)[i] != Tiles.None && chunk.Tiles(TileLayer.Wall)[i] == Tiles.None && chunk.Tiles(TileLayer.Object)[i] == Tiles.None;
                        Check.That(open, $"Seed {seed}: the {Creatures.Of(spawn.Creature).Name} at ({spawn.X}, {spawn.Y}) stands on open ground.");
                        BiomeRule at = plan.Rules.Biomes[plan.Map.At(spawn.X, spawn.Y).Biome];
                        Check.That(at.Life.Any(l => l.Creature == spawn.Creature), $"Seed {seed}: and lives in {at.Kind.Name} by its rules.");
                        if (spawn.Creature == creature) count++;
                    }
                }
                Check.That(count >= 2, $"Seed {seed}: {name} has its {Creatures.Of(creature).Name}s round its middle ({count}).");
            }
        }
    }

    [Test]
    public static void ACreatureOfABiomeIsPutThereOnceAndComesBackWithItsChunk()
    {
        GameSession s = NewGame.Start(1);
        var plan = s.Generation.Plan!;
        (int x, int y) = plan.Map.MiddleOf(plan.Rules.IndexOf("cinderways"));
        int Cinderbacks() => s.Mobs.All.Count(m => m.Kind.Id == Creatures.Cinderback) +
            ((KeptAside)s.Keeping.Keeper).All.Sum(k => k.Mobs.Count(m => m.Kind.Id == Creatures.Cinderback));
        void Settle()
        {
            s.Step();
            while (s.Generation.Waiting > 0) s.Step();
        }

        s.Player.StandAt((x + 0.5) * TS, (y + 0.5) * TS);
        Settle();
        int there = Cinderbacks();
        Check.That(there > 0, $"Cinderbacks are put in cinderways as its chunks are made ({there}).");
        s.Player.StandAt(8, 8);
        Settle();
        int made = s.Generation.Made;
        s.Player.StandAt((x + 0.5) * TS, (y + 0.5) * TS);
        Settle();
        Check.Equal(made, s.Generation.Made, "Coming back makes nothing again: its chunks are brought back.");
        Check.Equal(there, Cinderbacks(), "And puts no creature in them a second time: those there came back with them.");
    }
}
