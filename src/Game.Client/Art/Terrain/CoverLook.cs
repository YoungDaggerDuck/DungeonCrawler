// What grows on rock or lies on it (decision 0190): moss on the rock of Mossdeep, ash on the dark rock of the ash land, turf on rock that stands in a meadow. The owner, 28 December 2026, of the mock-ups: "Mossy rock: I like 1", "Dark
// rock of ash, I love 1", "Under turf ... FUCKING LOVE all 3".
//
// It lies in cushions along every line of a front that looks up, its brim and the ledges where a block is broken across, and hangs down from there some way, one more and the next less; and over the top it lies in patches. A cushion is
// round: light on the side the light is on, dark where it hangs over. TerrainPainter.Cover.cs lays it. Lengths are in art pixels; a share is of 1.

using Engine.Graphics;

namespace Game.Art.Terrain;

public sealed record CoverLook
{
    /// <summary>Five tones, dark to light: a cushion takes them by how light it is at a place, one to each Step of that, with Vary between one cushion and the next, and Low taken off all.</summary>
    public required Rgba[] Tones { get; init; }
    public required float Step { get; init; }
    public required float Vary { get; init; }
    public required float Low { get; init; }

    /// <summary>How far apart cushions lie, how broad one is to each side, how far one hangs down, and how far it stands over its line: from, to.</summary>
    public required float Pitch { get; init; }
    public required (float From, float To) Broad { get; init; }
    public required (float From, float To) Hangs { get; init; }
    public required float Over { get; init; }

    /// <summary>The share of the brim and of the ledges that has any; how much less far it hangs from a ledge; and how long a patch is.</summary>
    public required float Brim { get; init; }
    public required float Ledges { get; init; }
    public required float FromLedge { get; init; }
    public required float Patch { get; init; }

    /// <summary>How ragged it hangs: blades of grass.</summary>
    public float Teeth { get; init; }

    static readonly Rgba[] turf = Palette.Row("#2b5c31 #3f7d39 #5a9b43 #7cb94e #a6d862");

    public static readonly CoverLook Moss = new()
    {
        Tones = Palette.Row("#1c3222 #2b4f2c #437434 #629742 #8bbd55"), Step = 0.27f, Vary = 0.6f, Low = 0.5f,
        Pitch = 5.4f, Broad = (2.8f, 4.8f), Hangs = (2.5f, 8.5f), Over = 1.9f, Brim = 0.72f, Ledges = 0.34f, FromLedge = 0.42f, Patch = 17,
    };

    public static readonly CoverLook Ash = new()
    {
        Tones = Palette.Row("#3e404b #54565f #6a6b75 #7f8088 #94969c"), Step = 0.27f, Vary = 0.35f, Low = 0.5f,
        Pitch = 6.5f, Broad = (3.2f, 6.0f), Hangs = (0.8f, 3.4f), Over = 1.2f, Brim = 0.64f, Ledges = 0.42f, FromLedge = 0.7f, Patch = 15,
    };

    public static readonly CoverLook Turf = new()
    {
        Tones = turf, Step = 0.25f, Vary = 0.5f, Low = 0.35f,
        Pitch = 4.6f, Broad = (2.3f, 4.0f), Hangs = (2.5f, 6.0f), Over = 1.5f, Brim = 1.2f, Ledges = 0, FromLedge = 0.5f, Patch = 14, Teeth = 1.7f,
    };

    /// <summary>The marsh's own: longer, and the colour of straw at its tips (milestone 30).</summary>
    public static readonly CoverLook MarshTurf = Turf with { Tones = Palette.Row("#3f4c2c #57683a #748447 #97a35c #c2c680"), Hangs = (3.0f, 8.0f), Teeth = 2.2f, Ledges = 0.16f };

    /// <summary>The moss of the Underglow: as the one of Mossdeep, blue and cold (milestone 30).</summary>
    public static readonly CoverLook ReefMoss = Moss with { Tones = Palette.Row("#24505c #2f6c6e #43907e #6cb694 #b4dcae"), Brim = 0.50f, Ledges = 0.22f };

    /// <summary>(The Underglow's.)</summary>
    public static readonly CoverLook GlowMoss = Moss with { Tones = Palette.Row("#1d3f52 #27596a #367a82 #539f9b #86ccba"), Brim = 0.62f, Ledges = 0.26f };

    /// <summary>What hangs down the rock of the palm isle: long, in strands, and on every ledge (milestone 30).</summary>
    public static readonly CoverLook Vines = Turf with { Tones = Palette.Row("#1f5238 #2f6e42 #47924c #70ba5a #a8de74"), Hangs = (4.0f, 13.0f), Teeth = 2.6f, Ledges = 0.34f, FromLedge = 0.7f };

    /// <summary>True for what lies soft and whole over the top of a wall: snow (TerrainPainter.Tops.cs).</summary>
    public bool Soft { get; init; }

    /// <summary>The share of the brim from which ice hangs in spikes, and how long those are (milestone 30).</summary>
    public float Icicles { get; init; }
    public (float From, float To) Spikes { get; init; } = (2, 6);

    /// <summary>Snow: thick and soft, whole over the back of the rock and heaped on its ledges, ice hanging from its edge.</summary>
    public static readonly CoverLook Snow = new()
    {
        Tones = Palette.Row("#8ba3d2 #b0c4e6 #d3e0f3 #ecf2fb #fdfeff"), Step = 0.30f, Vary = 0.15f, Low = 0.05f,
        Pitch = 7.5f, Broad = (4.4f, 7.2f), Hangs = (1.8f, 5.2f), Over = 2.0f, Brim = 1.3f, Ledges = 0.46f, FromLedge = 0.55f, Patch = 22, Icicles = 0.34f, Soft = true,
    };

    /// <summary>The same on ice: only on its back.</summary>
    public static readonly CoverLook SnowOnIce = Snow with { Ledges = 0.15f, Icicles = 0.5f, Hangs = (1.2f, 3.6f) };

    /// <summary>The same on rock that is broken across more: some of it on its ledges too.</summary>
    public static readonly CoverLook TurfOnLedges = Turf with { Tones = Palette.Row("#4a6c36 #668e41 #86b04e #a8cd64 #d0ea8c"), Ledges = 0.30f };
}
