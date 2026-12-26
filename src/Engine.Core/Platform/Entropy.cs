// Fresh numbers from the operating system's own source of randomness, for what must differ from one run to the next
// (decision 0064: the luck stirred into a world as it is opened). Nothing that must come out the same on every run
// reads it: the simulation never does, and is given what it needs by the window, as it is given a seed.

using System.Buffers.Binary;
using System.Security.Cryptography;

namespace Engine.Platform;

public static class Entropy
{
    /// <summary>32 bits from the operating system's source of randomness.</summary>
    public static uint Fresh()
    {
        Span<byte> bytes = stackalloc byte[4];
        RandomNumberGenerator.Fill(bytes);
        return BinaryPrimitives.ReadUInt32LittleEndian(bytes);
    }
}
