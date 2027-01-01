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

    /// <summary>
    /// How much lighter than its tones it is painted from some way out, red, green and blue: the tones are the mock-up's own, which the owner chose as they looked under a brighter day than the game's light gives
    /// (the light only ever takes away), so this brings the water on the screen to what was chosen.
    /// </summary>
    public (float R, float G, float B) Lift { get; init; } = (1.09f, 1.10f, 1.13f);

    /// <summary>How far a wave's leaning moves the depth its tone is picked by: the small waves' in the shallows and on the shelf, the long swell's in the deep. A side turned to the light is a tone lighter, one turned away a tone darker.</summary>
    public (float Small, float Long) ToneBy { get; init; } = (0.0178f, 0.0244f);

    /// <summary>How deep each water is taken to be, from 0 to 1: the sand's edge going down to the shelf in two steps, the shelf, the edge of the deep in two steps, and the deep.</summary>
    public float[] ShelfSteps { get; init; } = [0.36f, 0.46f, 0.60f];
    public float[] DeepSteps { get; init; } = [0.68f, 0.76f, 0.84f];

    /// <summary>How much of its light the last kind of dark keeps: each kind before it a third of the way there.</summary>
    public float Night { get; init; } = 0.16f;

    /// <summary>Weed in beds on the bed of the shallows, dark to light; over how much of it (the share of a soft field that is weed).</summary>
    public Rgba[] Weed { get; init; } = [];
    public float WeedFrom { get; init; } = 0.67f;

    /// <summary>What lies on the bed: by handfuls, every other tile of so many squares in a hundred (a square is three tiles by three), and elsewhere one tile in so many.</summary>
    public TileDetail[] Things { get; init; } = [];
    public int Handfuls { get; init; } = 40;
    public int ThingsOneIn { get; init; } = 15;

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

    /// <summary>
    /// Where a line of foam falls in as it nears the shore, in pixels from it: it is whole farther out than `Whole`, and nothing of it comes nearer than `Gone` (the owner, 27 December 2026: the white waves "fade more toward the edge
    /// of the water").
    /// </summary>
    public (float Gone, float Whole) Dies { get; init; } = (5, 60);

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

    /// <summary>Shallows that are of a colder shore, if it has one, and the plain ground that is their bed; its tones there, as many as Tones, which they run into as the water deepens; and its foam, thin, pale, and the blue of a wave's back.</summary>
    public (ushort Shallows, ushort Bed) Cold { get; init; }
    public Rgba[] ColdTones { get; init; } = [];
    public Rgba ColdFilm { get; init; } = Rgba.Hex("#c2dbe8");
    public Rgba ColdPale { get; init; } = Rgba.Hex("#dcecf5");
    public Rgba ColdBack { get; init; } = Rgba.Hex("#93c0d6");

    /// <summary>The place of a ground among its kinds, or -1 for a ground that is none of this sea's.</summary>
    public int KindOf(ushort ground) => ground != Game.Content.Tiles.None && ground == Cold.Shallows ? 0 : Array.IndexOf(Kinds, ground);
}
