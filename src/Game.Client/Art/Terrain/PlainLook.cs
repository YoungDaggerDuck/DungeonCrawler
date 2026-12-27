// The plain grounds of the caves, as the owner chose them on 27 December 2026 (decision 0174; tools/mockups/grounds.py): earth in clods that have run together, a softer loam with bits of leaf in it, stone in broad slabs worn smooth, ash in the
// wind's long curves, rimstone full of small cups where drops have fallen. Each has a character of its own and one thing it says, the same all over, in steps of tone half as large as a wall's; and in it lie patches, by the tile: the same a shade
// darker or paler, and what else belongs in it: clay, moss, water in the cups (TerrainPainter.Plain.cs lays them).
//
// A ground is a sheet that fits itself on every side, thirty-two tiles across, made once and laid over the world, so a pixel depends on its own place alone. This file is the hub: what there is to say of a look, and the colour of a place.
//   PlainLook.Sheets.cs   what the sheets are made with: fields of noise that come round again, places strewn evenly, shapes that lie side by side
//   PlainLook.Hands.cs    the sheets themselves

using Engine.Graphics;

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
}

/// <summary>What else lies in patches in a plain ground, beside the same a shade darker or paler.</summary>
public enum PlainPatch { None, Clay, Moss, Pools }

/// <summary>Which of its three ramps a place of a plain ground is painted from.</summary>
public enum PlainShade { Own, Darker, Paler }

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

    /// <summary>What else lies in it in patches, and the clay if that is what it is.</summary>
    public PlainPatch Has { get; init; }
    public PlainLook? Clay { get; init; }

    /// <summary>The tones of what lies in a sheet that is none of its ground: a bit of leaf, water in a cup and the light on it.</summary>
    public Rgba[] Bits { get; init; } = [];

    /// <summary>How many steps a ramp is painted in: its five tones and one between each two.</summary>
    public const int Steps = 9;

    // What is made of all that: each ramp in its nine steps, the bits after them; the sheet, a number of those to a pixel; the sheet of cups with water in the larger of them; and of clay, where the middle of the piece lies that a pixel is of, and whether it is
    // of a piece at all. Made once, by whoever asks first, on whatever thread.
    readonly record struct Pieces(sbyte[] MiddleX, sbyte[] MiddleY, bool[] In);
    sealed record Made(uint[][] Tones, byte[] Sheet, byte[]? Pools, Pieces Pieces);
    readonly Lazy<Made> made;

    public PlainLook() => made = new Lazy<Made>(Make);

    /// <summary>How many pixels across a sheet is: thirty-two tiles, so that nothing in it comes twice in most windows.</summary>
    public const int Across = 512;

    /// <summary>Every colour it paints a ground in, packed, its clay's among them: for tests, which tell a pixel for one ground or another by them.</summary>
    public IEnumerable<uint> Colours => new[] { Ramp, Darker, Paler }.SelectMany(InSteps).Concat(Clay?.Colours ?? []).Distinct();

    /// <summary>The colour of a place of the world, packed; `wet` for a place in a patch where the cups hold water.</summary>
    public uint At(int wx, int wy, PlainShade shade = PlainShade.Own, bool wet = false)
    {
        Made m = made.Value;
        int mask = Across - 1;
        return m.Tones[(int)shade][(wet ? m.Pools! : m.Sheet)[(wy & mask) * Across + (wx & mask)]];
    }

    /// <summary>The same place so many half steps lighter or darker than it is: for the edge of a ground that lies over another.</summary>
    public uint At(int wx, int wy, PlainShade shade, int lighter)
    {
        Made m = made.Value;
        int mask = Across - 1, tone = m.Sheet[(wy & mask) * Across + (wx & mask)];
        return m.Tones[(int)shade][tone >= Steps ? tone : Math.Clamp(tone + lighter, 0, Steps - 1)];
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
        return new Made([InSteps(Ramp), InSteps(Darker), InSteps(Paler)], sheet, Has == PlainPatch.Pools ? PaintPools(sheet) : null, pieces);
    }

    uint[] InSteps(Rgba[] ramp)
    {
        var steps = new uint[Steps + Bits.Length];
        for (int i = 0; i < Steps; i++) steps[i] = (i % 2 == 0 ? ramp[i / 2] : Palette.Between(ramp[i / 2], ramp[i / 2 + 1], 0.5)).Packed;
        for (int i = 0; i < Bits.Length; i++) steps[Steps + i] = Bits[i].Packed;
        return steps;
    }
}
