// A rule of a biome that reads a field of smooth noise (decision 0046): the field is Noise.Fbm of the tile's place
// divided by the scale, with so many octaves, and the rule holds where the field is past its threshold (over it
// for a seam, a patch or a pit; under it for open ground). A ridged field is folded at its middle, |f − 0.5|·2, so
// that a rule held under its threshold runs in narrow winding lines along the field's middle: tunnels rather than
// caverns. Data only; generation reads it (Game.Gen's BiomeRules).

namespace Game.Content;

public sealed record NoiseRule(double Scale, int Octaves, double Threshold)
{
    /// <summary>
    /// The salt its noise is drawn with, xored with the world's seed. None: the hash of its role name, such as
    /// "mossdeep.open" (Hash.Text), so that no two rules of the tables share one.
    /// </summary>
    public int? Salt { get; init; }

    /// <summary>For open ground alone: it is open where the field is over its threshold, and not under it. So with a ridged field what stands is rock in narrow ridges, as an open land has it (decision 0271), where a cave is open in narrow ways.</summary>
    public bool Ridges { get; init; }

    /// <summary>True if the field is read turned out of line with the tiles, so that nothing it lays runs along a row or down a column for long (decision 0271: what lies in an open land, where there is no rock to hide it).</summary>
    public bool Turned { get; init; }

    /// <summary>True if the field is folded at its middle, |f − 0.5|·2: under a low threshold, narrow winding ways.</summary>
    public bool Ridged { get; init; }
}
