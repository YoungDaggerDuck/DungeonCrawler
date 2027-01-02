// A land's kind of valley, resolved for generation (BiomeRules.cs; Content's ValeKind is the table's line): the grounds of its bands from its edge in and how far its rim goes, what its way is worn to, what each of its letters
// lays, and its rule as a ringed place's, for the strewing a meadow is strewn by (Forms/ValeStrewing.cs).

using Game.Content;

namespace Game.Gen;

public sealed record ValeRule(ValeKind Kind, RingedRule Ringed, ushort[] Grounds, int[] Deep, ushort Way, IReadOnlyDictionary<char, (ushort Ground, ushort Object)> Lays)
{
    /// <summary>How many tiles past the edge of its sky it goes: its bands but the last, which is the ground under the sky.</summary>
    public int Rim { get; } = Deep.Sum();

    /// <summary>The rock along it, resolved, for one that has its own (Girdles.cs); null for one in the land's.</summary>
    public GirdleRule? Girdle { get; init; }

    /// <summary>True for one whose ground is sand: there is none of it near snow (BiomeMap.OffSand, decision 0278).</summary>
    public bool Sandy { get; } = Grounds.Any(Tiles.IsWarmSand);

    /// <summary>The ground under its sky.</summary>
    public ushort Sky => Grounds[^1];

    /// <summary>The band a tile lies in that is so deep in it (over 0 under its sky, under 0 in its rim, down to -Rim at its edge).</summary>
    public int BandAt(double deep)
    {
        double from = deep + Rim;
        for (int k = 0; k < Deep.Length - 1; k++)
        {
            if (from <= Deep[k]) return k;
            from -= Deep[k];
        }
        return Deep.Length - 1;
    }
}
