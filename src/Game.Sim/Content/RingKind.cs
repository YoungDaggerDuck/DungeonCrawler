// A line of the table of rings (GemRings.cs, decision 0205): what the gem in it does, and how much of that in a band of each metal.

namespace Game.Content;

/// <summary>A ring's gift, how much of it a band of copper, of bronze, of iron and of steel gives, and what its card says of it: {0} is that number.</summary>
public sealed record RingKind(RingGift Gift, double[] Much, string Says)
{
    /// <summary>How the number is said: a share as so many of a hundred, anything else as it is.</summary>
    public string Said(Metal metal) => string.Format(System.Globalization.CultureInfo.InvariantCulture, Says, Much[(int)metal] is < 1 and var share ? Math.Round(100 * share) : Much[(int)metal]);
}
