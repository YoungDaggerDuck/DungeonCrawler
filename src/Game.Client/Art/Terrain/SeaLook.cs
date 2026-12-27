// How an open sea looks (decision 0162; the owner's choice of 27 December 2026, "mix between clear lagoon and rolling surf", and of where
// the world ends, "Dark deep (but of course more tile-focused than mock-up)"; tools/mockups/coast.py, its fourth look). A sea is several
// grounds, each a kind a tile can be told as, from its shore out: this says which, and how all of them are drawn as one water.
// Rendering/Sea/OpenSea.cs draws it; TerrainLooks.HomeWater is the island's.

using Engine.Graphics;

namespace Game.Art.Terrain;

public sealed record SeaLook
{
    /// <summary>The grounds it is made of, from the shore out: the shallows, the shelf, the deep, and then each kind of dark.</summary>
    public required ushort[] Kinds { get; init; }

    /// <summary>Its tones by its depth, from the palest at its shore to its deep.</summary>
    public required Rgba[] Tones { get; init; }

    /// <summary>The ground that is its bed, which goes on under the shallows; and how its colours are held back before any depth, red, green and blue.</summary>
    public required ushort Bed { get; init; }
    public (float R, float G, float B) BedCast { get; init; } = (0.96f, 0.99f, 1f);

    /// <summary>How far out from the shore the shallows go on deepening, in pixels; and how clear the water is: how much of its bed is seen where it has no depth.</summary>
    public float Wide { get; init; } = 136;
    public float Clear { get; init; } = 0.64f;

    /// <summary>How deep each water is taken to be, from 0 to 1: the sand's edge going down to the shelf in two steps, the shelf, the edge of the deep in two steps, and the deep.</summary>
    public float[] ShelfSteps { get; init; } = [0.36f, 0.46f, 0.60f];
    public float[] DeepSteps { get; init; } = [0.68f, 0.76f, 0.84f];

    /// <summary>How much of its light the last kind of dark keeps: each kind before it a third of the way there.</summary>
    public float Night { get; init; } = 0.16f;

    /// <summary>Weed in beds on the bed of the shallows, dark to light; over how much of it (the share of a soft field that is weed).</summary>
    public Rgba[] Weed { get; init; } = [];
    public float WeedFrom { get; init; } = 0.67f;

    /// <summary>What lies on the bed, one in so many tiles.</summary>
    public TileDetail[] Things { get; init; } = [];
    public int ThingsOneIn { get; init; } = 5;

    /// <summary>Stones on the bed at the foot of rock: their light edge, their body and their shade.</summary>
    public Rgba[] Stones { get; init; } = [Rgba.Hex("#607470"), Rgba.Hex("#3a4a52"), Rgba.Hex("#26323e")];

    /// <summary>How far up the sand its two waves run, in pixels; and how long one takes to come and go, in seconds.</summary>
    public (float First, float Second) Surf { get; init; } = (19, 11);
    public double Every { get; init; } = 6.6;

    /// <summary>The lines of foam that roll in: from how far out, how much of a line breaks (less is more), how thick its white is, and how long the lace behind it.</summary>
    public float Roll { get; init; } = 118;
    public float Breaks { get; init; } = 0.52f;
    public float Crest { get; init; } = 1.5f;
    public float Wake { get; init; } = 18;

    /// <summary>How strong the long swell is past the shallows, and how often it shows a white cap out there (0 for never).</summary>
    public float Swell { get; init; } = 0.8f;
    public float Caps { get; init; } = 0.5f;

    /// <summary>What glints on it, faint and bright; and its foam, thin, pale and white, and the green of a wave's back.</summary>
    public Rgba Glint { get; init; } = Rgba.Hex("#b0e2d6");
    public Rgba Bright { get; init; } = Rgba.Hex("#f6fff6");
    public Rgba FoamFilm { get; init; } = Rgba.Hex("#bce2d4");
    public Rgba FoamPale { get; init; } = Rgba.Hex("#d6f0e8");
    public Rgba Foam { get; init; } = Rgba.Hex("#fffffa");
    public Rgba Back { get; init; } = Rgba.Hex("#96d6c8");

    /// <summary>The place of a ground among its kinds, or -1 for a ground that is none of this sea's.</summary>
    public int KindOf(ushort ground) => Array.IndexOf(Kinds, ground);
}
