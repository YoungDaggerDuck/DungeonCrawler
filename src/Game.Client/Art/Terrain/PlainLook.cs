// The plain grounds of the caves, as the owner chose them on 27 December 2026 (decision 0174; tools/mockups/grounds.py): earth in clods that have run together, a softer loam with bits of leaf in it, stone in broad slabs worn smooth, ash in the
// wind's long curves, rimstone full of small cups where drops have fallen. Each has a character of its own and one thing it says, the same all over, in steps of tone half as large as a wall's; and in it lie patches, by the tile: the same a shade
// darker or paler, and what else belongs in it: clay, moss, water in the cups (TerrainPainter.Plain.cs lays them).
//
// A ground is a sheet that fits itself on every side, thirty-two tiles across, made once and laid over the world, so a pixel depends on its own place alone. This file is the hub: what there is to say of a look, and the colour of a place.
//   PlainLook.Sheets.cs   what the sheets are made with: fields of noise that come round again, places strewn evenly, shapes that lie side by side
//   PlainLook.Hands.cs    the sheets themselves
//   PlainLook.Rock.cs     and those that go with the rock of the layers: slate, deeprock, sandstone, marble

using Engine.Graphics;
using Game.Content;

namespace Game.Art.Terrain;

/// <summary>How a plain ground is drawn: what it says all over.</summary>
public enum PlainHand
{
    /// <summary>Soft ground trodden down: clods that have run together, a thin darker line where they part.</summary>
    Clods,

    /// <summary>The same, broader and fainter, with bits of leaf and twig in it.</summary>
    Mould,

    /// <summary>Broad pieces of stone worn smooth, hardly parted, with a hairline crack, a chipped corner or some grit here and there.</summary>
    Slabs,

    /// <summary>Fine dust the wind has laid in long curves, strong in one place and gone in the next.</summary>
    Drifts,

    /// <summary>Smooth stone full of small round cups, shade along the upper left of each and light along its lower right.</summary>
    Cups,

    /// <summary>Baked clay in pieces that lie whole, broader joints between them: only ever a patch in another ground.</summary>
    Clay,

    /// <summary>The meadows' own grass, blade by blade (TileLook.Drawn.cs), as a sheet: silver grass (decision 0175).</summary>
    Blades,

    /// <summary>Sand the wind and the water have laid, as on the island's beach: broad light and dark, long curves that come and go, a grain of light or dark now and then (decision 0176).</summary>
    Sands,

    /// <summary>Leaves of slate, thin and broad, one lying over another: the upper one's edge is lit where it looks to the light and shades the one under it (decision 0180).</summary>
    Leaves,

    /// <summary>Deeprock that its own weight has polished: smooth, a bloom of light on it, bands in it as in agate, close together in one place and gone in another; now and then a fleck of gold.</summary>
    Agate,

    /// <summary>Plates of sandstone of every shape and size, nearly everywhere; here and there a joint worn away whole.</summary>
    Plates,

    /// <summary>Snow the wind has been over: calm, nearly flat, and in places ridges one under another, the crest of each light and a crisp line of blue in its lee (milestone 30).</summary>
    Snow,

    /// <summary>Clods frozen hard, snow lying in the joints between them and here and there over one (milestone 30).</summary>
    Frozen,

    /// <summary>Dark soft earth with pale threads all through it, that part and run together again, strong in one place and gone in the next (milestone 30).</summary>
    Threads,

    /// <summary>What a street was paved with: large slabs in rows, worn, some cracked and some gone, grass in the joints (milestone 30).</summary>
    Pavers,

    /// <summary>A floor of small stones of many colours, in flowers and rings; where they have come out there is earth (milestone 30).</summary>
    Mosaic,

    /// <summary>A field that has been turned: low ridges from side to side, eight pixels from one to the next, light on the upper side of each and dark between them (milestone 31).</summary>
    Ploughed,

    /// <summary>What lies under trees late in the year: leaves one over another, close together in one place and thin in the next (milestone 31).</summary>
    Litter,

    /// <summary>The ice of a pond: smooth and deep, a faint sheen on it, some spots of snow.</summary>
    Ice,

    /// <summary>Marble: one flat light stone, small broken veins in it (MarbleVeins.cs), a speck now and then, and nothing else.</summary>
    Marble,
}

/// <summary>What else lies in patches in a plain ground, beside the same a shade darker or paler.</summary>
public enum PlainPatch { None, Clay, Moss, Pools, Tinted }

/// <summary>Which of its three ramps a place of a plain ground is painted from.</summary>
public enum PlainShade { Own, Darker, Paler, Tinted }

public sealed partial class PlainLook
{
    const int TS = Look.TS;

    /// <summary>What it says, and where its sheet draws its chances from.</summary>
    public required PlainHand Hand { get; init; }
    public required int Salt { get; init; }

    /// <summary>Its five tones from dark to light, the body the third; and the same ground a shade darker and a shade paler, for its patches.</summary>
    public required Rgba[] Ramp { get; init; }
    public required Rgba[] Darker { get; init; }
    public required Rgba[] Paler { get; init; }

    /// <summary>For a ground that is green nearer the damp land (TileKind.Greens): its three ramps where it is wholly green. Between, a step at a time.</summary>
    public Rgba[][]? Green { get; init; }

    /// <summary>For grass: its designs, tile by tile.</summary>
    public TileLook? Grass { get; init; }

    /// <summary>How many half steps darker a ground is that its edge hangs over: one for a ground that merely lies on another, more for grass, whose blades shade it.</summary>
    public int Casts { get; init; } = 1;

    /// <summary>What else lies in it in patches, and the clay if that is what it is, or the ramp if it is the same ground in another colour.</summary>
    public PlainPatch Has { get; init; }
    public PlainLook? Clay { get; init; }
    public Rgba[]? Tinted { get; init; }

    /// <summary>For ground that lies in plates: true if a plate is of a patch whole or not at all.</summary>
    public bool Whole { get; init; }

    /// <summary>The tones of its side, a row each, from its edge down, where it lies over a lower ground that is nearer to us: snow is as thick as that.</summary>
    public Rgba[] Banks { get; init; } = [];

    /// <summary>True for ice: paler along its bank, where the rime is.</summary>
    public bool Rimes { get; init; }

    /// <summary>True if its patches end in a line, and not in teeth: snow and ice, which have no grains.</summary>
    public bool Even { get; init; }

    /// <summary>How far the edge of a patch strays from the tiles it lies on, as a share of what the caves' grounds have: two pixels and a half either way. In the far lands, whose patches are broad and seen by day, twice that and more, or they look square.</summary>
    public double Strays { get; init; } = 1;

    /// <summary>The tones of what lies in a sheet that is none of its ground: a bit of leaf, water in a cup and the light on it.</summary>
    public Rgba[] Bits { get; init; } = [];

    /// <summary>The lightest of them: of marble, what a glint on it shows.</summary>
    public Rgba Brightest => Bits.Length > 0 ? Bits[^1] : Rgba.White;

    /// <summary>How many steps a ramp is painted in: its five tones and one between each two.</summary>
    public const int Steps = 9;

    // What is made of all that: each ramp in its nine steps, the bits after them; the sheet, a number of those to a pixel; the sheet of cups with water in the larger of them; and of clay, where the middle of the piece lies that a pixel is of, and whether it is
    // of a piece at all. Made once, by whoever asks first, on whatever thread.
    readonly record struct Pieces(sbyte[] MiddleX, sbyte[] MiddleY, bool[] In)
    {
        /// <summary>For plates: where the middle of the next one lies, at a place of the joint between the two that has worn away; both 0 anywhere else.</summary>
        public sbyte[]? NextX { get; init; }
        public sbyte[]? NextY { get; init; }
    }

    sealed record Made(uint[][] Tones, byte[] Sheet, byte[]? Pools, Pieces Pieces);
    readonly Lazy<Made> made;

    public PlainLook() => made = new Lazy<Made>(Make);

    /// <summary>How many pixels across a sheet is: thirty-two tiles, so that nothing in it comes twice in most windows.</summary>
    public const int Across = 512;

    /// <summary>Every colour it paints a ground in, packed, its clay's among them: for tests, which tell a pixel for one ground or another by them.</summary>
    public IEnumerable<uint> Colours => new[] { Ramp, Darker, Paler, Tinted ?? Ramp }.SelectMany(InSteps).Concat(Clay?.Colours ?? []).Distinct();

    /// <summary>The colour of a place of the world, packed; `wet` for a place in a patch where the cups hold water; `lighter` for so many half steps lighter or darker than it is, at the edge of a ground that lies over another; `green` for how green it is, from 0 to Tiles.MostGreens.</summary>
    public uint At(int wx, int wy, PlainShade shade = PlainShade.Own, int lighter = 0, int green = 0, bool wet = false)
    {
        Made m = made.Value;
        int mask = Across - 1, tone = (wet ? m.Pools! : m.Sheet)[(wy & mask) * Across + (wx & mask)];
        return m.Tones[(int)shade + 3 * green][tone >= Steps || lighter == 0 ? tone : Math.Clamp(tone + lighter, 0, Steps - 1)];
    }

    /// <summary>Makes the sheets, which takes some hundredths of a second for each: asked as the window opens (TerrainLooks.MakeReady), so that no frame of play waits for one. Asked twice it does nothing.</summary>
    public void MakeReady()
    {
        _ = made.Value;
        Clay?.MakeReady();
    }

    Made Make()
    {
        byte[] sheet = Paint(out Pieces pieces);
        var tones = new List<uint[]> { InSteps(Ramp), InSteps(Darker), InSteps(Paler) };
        if (Tinted is { } tinted) tones.Add(InSteps(tinted)); // (no ground is both of two colours and green by degrees)
        if (Green is { } green)
            for (int k = 1; k <= Tiles.MostGreens; k++)
                foreach ((Rgba[] from, Rgba[] to) in new[] { (Ramp, green[0]), (Darker, green[1]), (Paler, green[2]) })
                    tones.Add(InSteps([.. from.Select((c, i) => Palette.Between(c, to[i], k / (double)Tiles.MostGreens))]));
        return new Made([.. tones], sheet, Has == PlainPatch.Pools ? PaintPools(sheet) : null, pieces);
    }

    /// <summary>Every tone it is painted in where it is its own ground, its Bits too.</summary>
    public uint[] OwnTones() => InSteps(Ramp);

    uint[] InSteps(Rgba[] ramp)
    {
        var steps = new uint[Steps + Bits.Length];
        for (int i = 0; i < Steps; i++) steps[i] = (i % 2 == 0 ? ramp[i / 2] : Palette.Between(ramp[i / 2], ramp[i / 2 + 1], 0.5)).Packed;
        for (int i = 0; i < Bits.Length; i++) steps[Steps + i] = Bits[i].Packed;
        return steps;
    }
}
