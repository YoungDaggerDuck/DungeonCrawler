// Seeded randomness (engine guide §4): the same numbers on every machine. A few outputs are pinned here, worked
// out by hand in exact integer arithmetic, so that a slip in the generator or a platform that disagrees is
// caught at once. Everything a seed decides rests on these.

using Engine;
using Engine.Testing;

namespace Tests.Engine;

public static class RandomTests
{
    [Test]
    public static void Mulberry32DrawsItsPinnedNumbers()
    {
        var a = new Mulberry32(1);
        Check.Equal(0xA087EAF3u, a.NextUInt(), "Seed 1 draws its first pinned number.");
        Check.Equal(0x00B349C9u, a.NextUInt(), "Seed 1 draws its second pinned number.");
        Check.Equal(0x8706C4EBu, a.NextUInt(), "Seed 1 draws its third pinned number.");
        Check.Equal(0xFB2627FDu, a.NextUInt(), "Seed 1 draws its fourth pinned number.");

        var b = new Mulberry32(0xDEADBEEFu);
        Check.Equal(0xF0FD995Au, b.NextUInt(), "Another seed draws its first pinned number.");
        Check.Equal(0x4466F0CFu, b.NextUInt(), "Another seed draws its second pinned number.");
    }

    [Test]
    public static void TheSameSeedDrawsTheSameNumbers()
    {
        var a = new Mulberry32(12345);
        var b = new Mulberry32(12345);
        for (int i = 0; i < 100; i++) Check.Equal(a.NextUInt(), b.NextUInt(), "Two generators from one seed stay in step.");
    }

    [Test]
    public static void DrawnNumbersStayInTheirRange()
    {
        var r = new Mulberry32(99);
        for (int i = 0; i < 2000; i++)
        {
            double v = r.Next();
            Check.That(v is >= 0 and < 1, "Next is from 0 up to but not reaching 1.");
            int n = r.Below(7);
            Check.That(n is >= 0 and < 7, "Below(7) is from 0 to 6.");
            int m = r.Between(-3, 3);
            Check.That(m is >= -3 and <= 3, "Between(-3, 3) includes both ends and nothing outside.");
        }
    }

    [Test]
    public static void Hash2GivesItsPinnedBits()
    {
        Check.Equal(0xFAB6AB3Au, Hash.Bits(1, 2, 3), "A place and a salt give their pinned bits.");
        Check.Equal(0x884F073Bu, Hash.Bits(-5, 17, 42), "A place west of zero gives its pinned bits.");
        Check.Equal(0x4009D5AAu, Hash.Bits(1000000, -999, 7), "A far place gives its pinned bits.");
        Check.Equal(Hash.Bits(3, 4, 5) / 4294967296.0, Hash.Hash2(3, 4, 5), "Hash2 is the bits as a number from 0 up to 1.");
    }

    [Test]
    public static void TextHashesAreWhatTheyWerePinnedAt()
    {
        // FNV-1a over UTF-16 code units, worked out apart from the code (decision 0046): a name's number is the
        // same on every machine and in every run, as string.GetHashCode is not.
        Check.Equal(unchecked((int)0x811C9DC5u), Hash.Text(""), "The empty name is FNV-1a's offset basis.");
        Check.Equal(unchecked((int)0x8EFA7AAFu), Hash.Text("warp"), "'warp' has its pinned number.");
        Check.Equal(unchecked((int)0xB04CBF05u), Hash.Text("mossdeep.open"), "'mossdeep.open' has its pinned number.");
        Check.Equal(unchecked((int)0xA35DFB2Du), Hash.Text("\u00C4\u20AC"), "A name beyond ASCII is hashed by its UTF-16 code units, not its bytes.");
        Check.That(Hash.Text("mossdeep.open") != Hash.Text("mossdeep.seam"), "Two names are two numbers.");
    }

    [Test]
    public static void Hash2SpreadsEvenly()
    {
        int[] buckets = new int[8];
        for (int y = -50; y < 50; y++)
            for (int x = -50; x < 50; x++)
                buckets[Hash.Below(x, y, 11, 8)]++;
        foreach (int count in buckets)
            Check.That(count is > 1100 and < 1400, $"Ten thousand places fall about evenly into eight buckets, but one held {count}.");
        Check.That(Hash.Bits(1, 2, 3) != Hash.Bits(2, 1, 3), "Swapping x and y gives a different number.");
        Check.That(Hash.Bits(1, 2, 3) != Hash.Bits(1, 2, 4), "A different salt gives a different number.");
    }

    [Test]
    public static void NoiseIsSmoothAndRepeatable()
    {
        Check.Equal(Noise.VNoise(3.25, -7.5, 9), Noise.VNoise(3.25, -7.5, 9), "Noise at a place is the same every time.");
        Check.Near(Hash.Hash2(4, 6, 9), Noise.VNoise(4, 6, 9), 1e-12, "At a grid corner, noise is that corner's hash.");
        double previous = Noise.VNoise(0, 0.5, 2);
        for (int i = 1; i <= 400; i++)
        {
            double v = Noise.VNoise(i * 0.01, 0.5, 2);
            Check.That(v is >= 0 and <= 1, "Noise stays between 0 and 1.");
            Check.That(Math.Abs(v - previous) < 0.03, "Noise changes a little over a small step.");
            previous = v;
        }
        double f = Noise.Fbm(1.7, 2.9, 5, 4);
        Check.That(f is >= 0 and <= 1, "Summed octaves stay between 0 and 1.");
    }
}
