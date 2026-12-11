// The same number every time for a place and a salt (engine guide §4): an integer hash. Each input is
// multiplied by a large odd constant, they are xored together, and two rounds of xor-shift and multiply mix
// the result. A tile's design, a torch's flicker and every noise value come from here.

namespace Engine;

public static class Hash
{
    /// <summary>32 well-mixed bits for a place and a salt.</summary>
    public static uint Bits(int x, int y, int salt)
    {
        unchecked
        {
            uint h = (uint)x * 0x9E3779B1u ^ (uint)y * 0x85EBCA77u ^ (uint)salt * 0xC2B2AE3Du;
            h ^= h >> 15;
            h *= 0x2C1B3C6Du;
            h ^= h >> 12;
            h *= 0x297A2D39u;
            h ^= h >> 15;
            return h;
        }
    }

    /// <summary>A number from 0 up to but not reaching 1 for a place and a salt.</summary>
    public static double Hash2(int x, int y, int salt) => Bits(x, y, salt) / 4294967296.0;

    /// <summary>A whole number from 0 up to but not reaching n for a place and a salt.</summary>
    public static int Below(int x, int y, int salt, int n) => (int)(((ulong)Bits(x, y, salt) * (ulong)n) >> 32);

    /// <summary>Mixes a seed with a number of its own, for a part that needs a generator of its own.</summary>
    public static int Mix(int seed, int number) => unchecked((int)Bits(seed, number, 0x5EED));

    /// <summary>
    /// A number for a name, the same on every machine and in every run: FNV-1a of 32 bits over the string's UTF-16
    /// code units, one at a time. For a part or a rule named rather than numbered, so that one added later moves
    /// none of the others. Never string.GetHashCode, which .NET changes from run to run.
    /// </summary>
    public static int Text(string name)
    {
        unchecked
        {
            uint h = 2166136261u;
            foreach (char c in name)
            {
                h ^= c;
                h *= 16777619u;
            }
            return (int)h;
        }
    }
}
