// World tables made for tests (decision 0046): the world's shape the plan gives (the first area, a band of
// rimstone, a ring of biomes, a great wall without end) filled with biomes made of kinds the game already has,
// so that the biome map and the passes can be tested before, and apart from, the game's own ring.

using Game.Content;

namespace Tests;

public static class TestTables
{
    /// <summary>Where the ring begins and ends, in tiles from the centre, before the warp.</summary>
    public const int RingInner = 116, RingOuter = 320;

    /// <summary>A biome of the ring, of earth walls on earth, wide and open.</summary>
    public static readonly BiomeKind Earthy = new()
    {
        Name = "earthy", Title = "Earthy", Zone = "ring", Wall = "earth-wall", Ground = "earth-ground",
        Open = new NoiseRule(16, 2, 0.42), Pits = new NoiseRule(6, 2, 0.8),
    };

    /// <summary>A biome of the ring, of stone walls on stone, in narrow ways.</summary>
    public static readonly BiomeKind Stony = new()
    {
        Name = "stony", Title = "Stony", Zone = "ring", Wall = "stone-wall", Ground = "stone-ground",
        Open = new NoiseRule(7, 2, 0.33),
    };

    /// <summary>A biome added from its definition alone: stone walls over floors of rimstone ground.</summary>
    public static readonly BiomeKind Slate = new()
    {
        Name = "slate-test", Title = "Slate test", Zone = "ring", Wall = "stone-wall", Ground = "rimstone-ground",
        Open = new NoiseRule(11, 3, 0.4),
    };

    /// <summary>
    /// A natural place added from its definition alone (decision 0070): a ringed pool of spring water in a bank of silt
    /// under the sky, reeds on the bank, standing in every plot of the slate test biome.
    /// </summary>
    public static readonly StructureKind Pool = new()
    {
        Name = "test-pool", Title = "Test pool", Form = StructureForm.Ringed,
        Sites = [new() { Biome = "slate-test", OneIn = 1 }],
        Legend =
        [
            new() { Letter = 's', Ground = "sky-silt" }, new() { Letter = 'w', Ground = "spring-water" },
            new() { Letter = 'q', Ground = "sky-silt", Object = "reeds" },
        ],
        Ringed = new()
        {
            Lobes = 2, Smallest = 5, Largest = 6, Step = 3, Strays = 1, Doors = 2,
            Bands = [new('s', 2), new('w', 0)],
            Strewn = [new() { Letter = 'q', On = 's', OneIn = 4 }],
        },
    };

    /// <summary>The world's shape with a ring of these biomes, going round so many times.</summary>
    public static WorldTables Ringed(int rounds, params BiomeKind[] ring) => new()
    {
        Zones =
        [
            new() { Name = "centre", Outer = WorldShape.Centre, Closing = 3 },
            new() { Name = "rimstone", Outer = RingInner },
            new() { Name = "ring", Outer = RingOuter, Rounds = rounds },
            new() { Name = "wall" },
        ],
        Biomes =
        [
            Biomes.Named("hollows")!, Biomes.Named("rimstone")!, .. ring,
            new() { Name = "test-wall", Title = "Test wall", Zone = "wall", Wall = "rimstone-wall", Ground = "rimstone-ground" },
        ],
    };

    /// <summary>The ring of two biomes in four sectors, A B A B, as the plan gives the game's.</summary>
    public static WorldTables FourSectors => Ringed(2, Earthy, Stony);
}
