// The meadow's birds (decision 0101), as the owner approved them in the mock-ups: four kinds, each with 27 frames written as
// code by tools/mockups/export_birds.py into BirdArt.g.cs (never edited by hand): six sitting side on (Sitting + an event),
// then flying side on, from in front and from behind (FlySide, FlyFront, FlyBack), each six frames of a beat and a seventh
// with the wings held shut (Glide). A side frame faces east and is mirrored for west. A flying frame casts the whole model's
// shadow (Shadow), shifted by the bird's height as every shadow is cast (CastX, CastY). Pictures are made once and kept.
// What birds do is Life/Flock.cs.

using Engine.Graphics;

namespace Game.Art;

public static partial class BirdArt
{
    /// <summary>A frame as written: its rows, its anchor, and for a flying frame its shadow's rows and the shadow's offset from the point under the bird.</summary>
    public readonly record struct Frame(string[] Rows, int X, int Y, string[]? Shadow = null, int ShadowX = 0, int ShadowY = 0);

    /// <summary>The kinds, by number: their names.</summary>
    public static readonly string[] Names = ["bluebird", "robin", "goldfinch", "cardinal"];

    /// <summary>The sitting frames: still, blinking, its tail flicked down, chirping, a wing flicked, pecking.</summary>
    public const int Still = 0, Blink = 1, Tail = 2, Chirp = 3, Flick = 4, Peck = 5;

    /// <summary>Where each view's seven flying frames begin, and the seventh of a view (wings held shut).</summary>
    public const int FlySide = 6, FlyFront = 13, FlyBack = 20, Glide = 6, Frames = 27;

    /// <summary>A shadow's tone on the grass: the meadow's deep green, a little over a third of the way.</summary>
    static readonly Rgba ShadowTone = new(18, 52, 30, 92);

    static Frame[] FramesOf(int kind) => kind switch { 0 => BluebirdFrames, 1 => RobinFrames, 2 => GoldfinchFrames, _ => CardinalFrames };

    static IReadOnlyDictionary<char, Rgba> PalOf(int kind) => kind switch { 0 => BluebirdPal, 1 => RobinPal, 2 => GoldfinchPal, _ => CardinalPal };

    // [kind][frame][mirrored], made on first asking: tables kept in two files of one class are made in no set order.
    static readonly Lazy<Picture[][][]> pictures = new(() =>
        [.. Enumerable.Range(0, Names.Length).Select(k => FramesOf(k).Select(f => Both(f, PalOf(k))).ToArray())]);
    static readonly Lazy<(PixelCanvas Canvas, int X, int Y)?[][][]> shadows = new(() =>
        [.. Enumerable.Range(0, Names.Length).Select(k => FramesOf(k).Select(ShadowsOf).ToArray())]);

    static Picture[][][] Pictures => pictures.Value;
    static (PixelCanvas Canvas, int X, int Y)?[][][] Shadows => shadows.Value;

    static Picture[] Both(Frame f, IReadOnlyDictionary<char, Rgba> pal)
    {
        PixelCanvas colour = Sprites.Sprite(f.Rows, pal);
        return [new Picture(colour, f.X, f.Y), new Picture(Sprites.Mirrored(colour), colour.Width - 1 - f.X, f.Y)];
    }

    static (PixelCanvas, int, int)?[] ShadowsOf(Frame f)
    {
        if (f.Shadow is not { } rows) return [null, null];
        var canvas = new PixelCanvas(rows[0].Length, rows.Length);
        for (int y = 0; y < rows.Length; y++)
            for (int x = 0; x < rows[y].Length; x++)
                if (rows[y][x] != '.') canvas.SetPixel(x, y, ShadowTone);
        return [(canvas, f.ShadowX, f.ShadowY), (Sprites.Mirrored(canvas), canvas.Width - 1 - f.ShadowX, f.ShadowY)];
    }

    /// <summary>A kind's frame, mirrored (facing west) or not.</summary>
    public static Picture Picture(int kind, int frame, bool mirrored = false) => Pictures[kind][frame][mirrored ? 1 : 0];

    /// <summary>A flying frame's shadow, with the pixel of it that lies under the bird's middle on the ground; nothing for a sitting frame.</summary>
    public static (PixelCanvas Canvas, int X, int Y)? Shadow(int kind, int frame, bool mirrored = false) => Shadows[kind][frame][mirrored ? 1 : 0];

    /// <summary>How far down and to the right a shadow lies from what casts it, at a height in art pixels (as every shadow is cast).</summary>
    public static (int X, int Y) CastAt(double height) => ((int)Math.Floor(0.6 * (height + 4)), (int)Math.Floor(0.32 * (height + 4)));
}
