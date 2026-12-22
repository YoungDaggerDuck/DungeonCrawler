// What clear water shows (decision 0108, the owner's pick of the mock-up A3 in tools/mockups/look_water_alive.py, 20
// December 2026: "Make the water more dynamic and alive! And a bit see through showing eg seashells below!", then "I like
// A, but remove those huge griddy waves", "remove the animation around the very edges"): the floor of its bank's sand seen
// through it, wet and cooled, most at the shore and a third of it still in the middle; the water's own colour deepening
// with its depth; shells, pebbles and a starfish lying on the floor; every colour one of a few. WaterLook.Clear holds one;
// TerrainPainter.Clear.cs paints it, and Rendering/Ripples.cs moves light on it.

using Engine.Graphics;

namespace Game.Art.Terrain;

public sealed record ClearLook
{
    /// <summary>The water's own colour, deepest to shallowest (six tones).</summary>
    public required Rgba[] Ramp { get; init; }

    /// <summary>The ground whose picture is the floor seen through the water.</summary>
    public required ushort Floor { get; init; }

    /// <summary>How many pixels in from the shore the floor fades to its least.</summary>
    public int Clear { get; init; } = 12;

    /// <summary>What lies on the floor, each with its colours; one chosen by a tile's place.</summary>
    public required TileDetail[] Things { get; init; }

    /// <summary>One water tile in how many holds a thing on its floor: at the shore, and further out.</summary>
    public int ThingsAtShoreOneIn { get; init; } = 2;
    public int ThingsOutOneIn { get; init; } = 8;

    /// <summary>A ripple's lit middle, its ends, and the shade under it in shallow and in deeper water.</summary>
    public required Rgba Ripple { get; init; }
    public required Rgba RippleEnd { get; init; }

    /// <summary>A glint, and the arms of the small cross some glints are for a moment.</summary>
    public required Rgba Glint { get; init; }
    public required Rgba GlintArm { get; init; }

    // How the floor's colours are seen through the water (in thousandths of red, green and blue), the sand's darkened
    // first as wet sand is; a thing on the floor, near and pale, keeps more of its own.
    internal static readonly int[] Cool = [550, 950, 1070], ThingCool = [860, 990, 1050];
    internal const int Wet = 820;

    Rgba[]? palette;

    /// <summary>
    /// Every colour the water may be painted: its ramp, its rim, the ripple's and glint's, and the floor's tones and the
    /// things' colours seen through no water, a little and more (each over two of the water's tones). Made once.
    /// </summary>
    public Rgba[] Palette(Rgba rim, Rgba[] floorTones)
    {
        if (palette != null) return palette;
        var cols = new List<Rgba>(Ramp) { rim, GlintArm, Glint, Rgba.Hex("#8fd8cf") };
        void Seen(Rgba seen)
        {
            foreach (int a in new[] { 0, 300, 550 })
                foreach (Rgba w in new[] { Ramp[2], Ramp[4] })
                    cols.Add(Mix(seen, w, a));
        }
        foreach (Rgba t in floorTones) Seen(Tint(Dim(t, Wet), Cool));
        foreach (TileDetail thing in Things)
            foreach (Rgba c in thing.Colours.Values) Seen(Tint(c, ThingCool));
        return palette = [.. cols.Distinct()];
    }

    internal static Rgba Dim(Rgba c, int by) => new((byte)(c.R * by / 1000), (byte)(c.G * by / 1000), (byte)(c.B * by / 1000));

    internal static Rgba Tint(Rgba c, int[] by) => new((byte)(c.R * by[0] / 1000), (byte)(c.G * by[1] / 1000), (byte)Math.Min(255, c.B * by[2] / 1000));

    /// <summary>a thousandths of the way from `from` to `to`.</summary>
    internal static Rgba Mix(Rgba from, Rgba to, int a) =>
        new((byte)((from.R * (1000 - a) + to.R * a + 500) / 1000), (byte)((from.G * (1000 - a) + to.G * a + 500) / 1000), (byte)((from.B * (1000 - a) + to.B * a + 500) / 1000));
}
