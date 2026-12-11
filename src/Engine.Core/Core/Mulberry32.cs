// One number after another from a seed, in integer arithmetic, so that every machine draws the same numbers
// (engine guide §4). Anything a seed decides uses this, Hash2 or the noise built on Hash2, and nothing else.

namespace Engine;

public sealed class Mulberry32(uint seed)
{
    uint state = seed;

    /// <summary>
    /// The generator's whole state. A save carries it, so that a session loaded again draws the very numbers
    /// it would have drawn had it never stopped.
    /// </summary>
    public uint State
    {
        get => state;
        set => state = value;
    }

    public Mulberry32(int seed) : this(unchecked((uint)seed)) { }

    /// <summary>The next 32 bits.</summary>
    public uint NextUInt()
    {
        unchecked
        {
            uint z = state += 0x6D2B79F5u;
            z = (z ^ (z >> 15)) * (z | 1u);
            z ^= z + (z ^ (z >> 7)) * (z | 61u);
            return z ^ (z >> 14);
        }
    }

    /// <summary>The next number, from 0 up to but not reaching 1.</summary>
    public double Next() => NextUInt() / 4294967296.0;

    /// <summary>A whole number from 0 up to but not reaching n.</summary>
    public int Below(int n) => n <= 0 ? 0 : (int)(((ulong)NextUInt() * (ulong)n) >> 32);

    /// <summary>A whole number from min to max, both included.</summary>
    public int Between(int min, int max) => min + Below(max - min + 1);

    /// <summary>A number from min up to max.</summary>
    public double Between(double min, double max) => min + (max - min) * Next();

    public bool Chance(double probability) => Next() < probability;
}
