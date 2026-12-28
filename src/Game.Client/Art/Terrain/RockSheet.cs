// The look of a rock that is painted as one rock (decision 0180; tools/mockups/deepwall.py and marblecaves.py, which the owner chose from on 28 December 2026): deeprock, sandstone, the marbles. He had said of what went before: "Top and sides don't really match,
// looks unnatural", "edges between top and sides are too straight and flat", "the actual 3d should only be very subtle". So of such a rock there is a sheet that says, of every place, what the rock is like there and nothing else, and what runs over a wall's top
// runs on over its edge and down its front; top and front differ by the light alone; and the edge between them, the outline and the foot go in and out by the rock's own pieces (TerrainPainter.Rock.cs).
//
// This file is the hub: what there is to say of a look, and what is told of a place. RockSheet.Hands.cs draws the sheets.

using Engine.Graphics;

namespace Game.Art.Terrain;

/// <summary>What a rock is like.</summary>
public enum RockHand
{
    /// <summary>One mass, smooth and heavy, with a few long cracks through it; along some of them it has gone to splinters, and there lies all the detail: deeprock.</summary>
    Cracked,

    /// <summary>Rock that was soft once and flowed: broad bands and thin lines, put out of line where it has slipped: sandstone.</summary>
    Banded,

    /// <summary>Large flat faces, a bright line where two of them meet, and veins that run on over them: marble.</summary>
    Shards,
}

public sealed partial class RockSheet
{
    /// <summary>Its hand, and where its sheet draws its chances from.</summary>
    public required RockHand Hand { get; init; }
    public required int Salt { get; init; }

    /// <summary>The stones it is of, two or three, each in nine tones from dark to light.</summary>
    public required Rgba[][] Rows { get; init; }

    /// <summary>How light its top is and its front, in those tones: a front is a tone or so darker.</summary>
    public double Top { get; init; } = 4.60;
    public double Front { get; init; } = 3.30;

    /// <summary>How much the outline is uneven in itself too, and not by the rock's pieces alone: for a rock whose pieces are large.</summary>
    public double Rough { get; init; }

    /// <summary>For marble: true if its veins are lighter than the stone, as in the navy one.</summary>
    public bool LightVeins { get; init; }

    /// <summary>What the rock is like at a place: how much lighter or darker, in tones; which of its stones; a number of its piece's own; true in a crack; and how far along its piece the place lies, which slants the edge of a top.And which way it faces, east and south, in parts of a hundred: its piece lies a little aslant, and turns down toward the next along its edge (decision 0190).</summary>
    public readonly record struct Told(float Tone, byte Stone, float Own, bool Crack, float Along, sbyte East = 0, sbyte South = 0)
    {
        /// <summary>A number of the piece's own between two others, one for each k.</summary>
        public double Between(double k, double low, double high)
        {
            double x = Own * k;
            return low + (high - low) * (x - Math.Floor(x));
        }
    }

    /// <summary>How many pixels across a sheet is: thirty-two tiles.</summary>
    public const int Across = 512;

    readonly Lazy<Told[]> sheet;
    readonly Lazy<uint[][]> tones;

    public RockSheet()
    {
        sheet = new Lazy<Told[]>(Paint);
        tones = new Lazy<uint[][]>(() => [.. Rows!.Select(r => r.Select(c => c.Packed).ToArray())]);
    }

    Weave Woven => new(Across, Salt);

    /// <summary>What the rock is like at a place of the world, as it lies on the screen.</summary>
    public ref readonly Told At(int wx, int wy) => ref sheet.Value[(wy & (Across - 1)) * Across + (wx & (Across - 1))];

    /// <summary>One of its tones, packed; a tone between two is the nearer.</summary>
    public uint Tone(int stone, double tone) => tones.Value[stone][Math.Clamp((int)Math.Round(tone), 0, 8)];

    /// <summary>Makes its sheet now, which takes some tenths of a second: asked as the window opens, on a thread of its own.</summary>
    public void MakeReady() => _ = sheet.Value;
}
