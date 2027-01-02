// What generation puts living in a chunk when it is first made (decision 0062): only what a place is built to hold,
// the plan's creatures in its chambers, in the plan's order, then the guardians of its structures' places for a
// creature. Ordinary creatures come of themselves (SpawningTests). The same chunk made twice gets the same; one
// brought back gets none again.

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
    public static void GenerationPutsOnlyWhatAPlaceIsBuiltToHold()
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

            // Round each ring biome's middle, nothing is put but at a structure's place for a creature.
            foreach (string name in new[] { "mossdeep", "cinderways" })
            {
                int guardians = 0;
                foreach ((int cx, int cy) in Round(plan.Map.MiddleOf(plan.Rules.IndexOf(name)), 3))
                {
                    Chunk chunk = ChunkGen.Make(plan, cx, cy);
                    List<Spawn> here = Life.In(plan, chunk);
                    Check.That(here.SequenceEqual(Life.In(again, ChunkGen.Make(again, cx, cy))), $"Seed {seed}: chunk ({cx}, {cy}) made twice gets the same.");
                    var places = plan.PlacedIn(chunk.TileX, chunk.TileY, chunk.TileX + Chunk.Size - 1, chunk.TileY + Chunk.Size - 1)
                        .SelectMany(l => l.Creatures.Select(p => (p.X, p.Y, plan.Rules.Biomes[l.Biome].Native))).ToHashSet();
                    foreach (Spawn spawn in here)
                    {
                        // (In a mass of harder rock lives what one of its hollows has a place for, and does no harm: decision 0182; or, in a mother lode, what sleeps until it is struck: decision 0213.)
                        if (plan.Masses!.At(spawn.X, spawn.Y) != null)
                        {
                            Check.That((Creatures.Of(spawn.Creature).Critter || Creatures.Of(spawn.Creature).Name == "oreback") && plan.Masses.HollowsIn(spawn.X, spawn.Y, spawn.X, spawn.Y).Any(h => h.Laid(plan).Lives.Any(l => (l.X, l.Y) == (spawn.X, spawn.Y))),
                                $"Seed {seed}: the {Creatures.Of(spawn.Creature).Name} at ({spawn.X}, {spawn.Y}) lives where a hollow has a place for it.");
                            continue;
                        }
                        Check.That(places.Contains((spawn.X, spawn.Y, spawn.Creature)),
                            $"Seed {seed}: the {Creatures.Of(spawn.Creature).Name} at ({spawn.X}, {spawn.Y}) in {name} is a structure's guardian, the native of its biome.");
                    }
                    guardians += here.Count;
                }
                Console.WriteLine($"  life: seed {seed}: {guardians} guardians round {name}'s middle, and no other creature");
            }
        }
        Check.Equal("mossback", Biomes.Named("mossdeep")!.Native, "Mossdeep's native creature is the mossback.");
        Check.Equal("cinderback", Biomes.Named("cinderways")!.Native, "Cinderways' is the cinderback.");
        Check.Equal("mossback", Biomes.Named("hollows")!.Native, "The hollows' is the mossback, as its chambers hold.");
        Check.That(Biomes.Named("rimstone")!.Native == "" && Biomes.Named("strand")!.Native == "" && Biomes.Named("shallows")!.Native == "", "The band has none, nor the strand, nor the sea.");
    }

    [Test]
    public static void WhatAStructureHoldsIsPutThereOnce()
    {
        foreach (int seed in new[] { 1, 42 })
        {
            var plan = new Plan(seed);
            var again = new Plan(seed);
            int far = 2 * RoundHome.Far, places = 0;
            foreach (Laid laid in plan.PlacedIn(-far, -far, far, far).Where(l => l.Creatures.Count > 0).Take(6))
            {
                ushort native = plan.Rules.Biomes[laid.Biome].Native;
                string name = $"Seed {seed}: the {plan.Structures.All[laid.Kind].Kind.Name} at ({laid.X}, {laid.Y})";
                Check.That(native != Creatures.None, $"{name} is laid in a biome with a native creature.");
                foreach ((int x, int y) in laid.Creatures)
                {
                    places++;
                    Chunk chunk = ChunkGen.Make(plan, Num.FloorDiv(x, Chunk.Size), Num.FloorDiv(y, Chunk.Size));
                    List<Spawn> here = Life.In(plan, chunk);
                    Check.Equal(1, here.Count(sp => (sp.X, sp.Y) == (x, y)), $"{name}: one creature is put at its place for one ({x}, {y}).");
                    Check.That(here.Any(sp => (sp.X, sp.Y) == (x, y) && sp.Creature == native), $"{name}: it is {Creatures.Of(native).Name}, the biome's native creature.");
                    Check.That(here.SequenceEqual(Life.In(again, ChunkGen.Make(again, chunk.Cx, chunk.Cy))), $"{name}: its chunk made again holds the same.");
                }
            }
            Check.That(places >= 6, $"Seed {seed}: structures of the ring have places for creatures ({places}).");
        }

        // m13 checked here that a biome's life rules, set to teem, passed over a structure's place for one. Those rules are
        // retired (decision 0062): in the ring, every creature generation puts in a structure's chunk stands on a place
        // for one, and nothing else is put there (what comes of itself is the spawn director's).
        var ringPlan = new Plan(1);
        int ringFar = RoundHome.Far + 16, chunksLooked = 0;
        long firstArea = (long)(Plan.Radius + 2 * Chunk.Size) * (Plan.Radius + 2 * Chunk.Size);
        foreach (Laid laid in ringPlan.PlacedIn(-ringFar, -ringFar, ringFar, ringFar).Where(l => l.Creatures.Count > 0 && (long)l.X * l.X + (long)l.Y * l.Y > firstArea).Take(4))
        {
            (int px, int py) = laid.Creatures[0];
            Chunk chunk = ChunkGen.Make(ringPlan, Num.FloorDiv(px, Chunk.Size), Num.FloorDiv(py, Chunk.Size));
            int x0 = chunk.Cx * Chunk.Size, y0 = chunk.Cy * Chunk.Size;
            var placesForOne = ringPlan.PlacedIn(x0 - Chunk.Size, y0 - Chunk.Size, x0 + 2 * Chunk.Size, y0 + 2 * Chunk.Size).SelectMany(l => l.Creatures).ToHashSet();
            List<Spawn> here = Life.In(ringPlan, chunk);
            Check.That(here.Count > 0 && here.All(sp => placesForOne.Contains((sp.X, sp.Y))),
                $"Every creature generation puts in the chunk ({chunk.Cx}, {chunk.Cy}) stands on a structure's place for one ({here.Count}).");
            chunksLooked++;
        }
        Check.That(chunksLooked >= 4, $"Chunks of the ring's structures were looked at ({chunksLooked}).");

        // In play: a barrow's guardians are put there when its chunks are made, and not again when they come back.
        // (Quiet, so that no roaming mossback comes near and is counted.)
        GameSession s = NewGame.Start(1);
        s.Spawning.Quiet = true;
        Plan game = s.Generation.Plan!;
        Laid barrow = game.PlacedIn(-400, -400, 400, 400).First(l => l.Kind == game.Structures.IndexOf("barrow") && l.Creatures.Count > 0);
        ushort guardian = game.Rules.Biomes[barrow.Biome].Native;
        int Guardians() => s.Mobs.All.Count(m => m.Kind.Id == guardian && !m.Roaming && barrow.Near(Num.FloorToInt(m.Body.X / TS), Num.FloorToInt(m.Body.Y / TS), 2)) +
            ((KeptAside)s.Keeping.Keeper).All.Sum(k => k.Mobs.Count(m => m.Kind.Id == guardian && barrow.Near(Num.FloorToInt(m.Body.X / TS), Num.FloorToInt(m.Body.Y / TS), 2)));
        void Settle()
        {
            s.Step();
            while (s.Generation.Waiting > 0) s.Step();
        }
        s.Player.StandAt((barrow.Go.X + 0.5) * TS, (barrow.Go.Y + 0.5) * TS);
        Settle();
        int there = Guardians();
        Check.That(there >= barrow.Creatures.Count, $"The barrow's guardians are put in it as its chunks are made ({there}, {barrow.Creatures.Count} places).");
        s.Player.StandAt(8, 8);
        Settle();
        s.Player.StandAt((barrow.Go.X + 0.5) * TS, (barrow.Go.Y + 0.5) * TS);
        Settle();
        Check.Equal(there, Guardians(), "Coming back puts none there a second time: those there came back with their chunks.");
    }
}
