// The shore's gulls (decision 0168), as the owner chose them (GullArt.g.cs, written by tools/mockups/export_gulls.py): white, grey-backed, black at the ends of their wings. On their feet they stand, look behind them, call, bend to what they have found and walk; on the wing they go along any of sixteen ways, beating or gliding, seen from as high up as all else is, and throw the
// shadow of the whole bird on the sand or the water under them. What they do is Life/Gulls.cs; those a whistle calls are Rendering/Scene.Finds.Gulls.cs. Pictures are made once and kept.

using Engine.Graphics;

namespace Game.Art;

public sealed partial class GullArt
{
    /// <summary>What a gull on its feet is seen doing.</summary>
    public const int Stands = 0, Looks = 1, Calls = 2, Pecks = 3, StepA = 4, StepB = 5;

    /// <summary>How many ways one flies (0 is east, then as the clock turns), how many pictures a beat has, and the one with its wings held out.</summary>
    public const int Ways = 16, Beats = 6, Glides = 6;

    /// <summary>A gull's shadow: the shade of a cloudless noon, on sand and on the sea alike.</summary>
    static readonly Rgba shade = new(24, 38, 62, 92);

    readonly Picture?[] onFeet = new Picture?[12], onWing = new Picture?[Ways * 7];
    readonly (PixelCanvas Canvas, int X, int Y)?[] shadows = new (PixelCanvas, int, int)?[Ways * 7];

    static Picture Of(in BirdArt.Frame f) => new(Sprites.Sprite(f.Rows, pal), f.X, f.Y);

    /// <summary>One on its feet, facing east or west: the middle of its feet is its place.</summary>
    public Picture OnFeet(int look, bool west)
    {
        int k = look * 2 + (west ? 1 : 0);
        return onFeet[k] ??= Of(standing[k]) is var bird ? bird with { Cast = ObjectArt.Cast(bird.Colour, 0, ObjectArt.SandShade) } : null!;
    }

    /// <summary>One on the wing along a way: its place is the ground under its middle.</summary>
    public Picture OnWing(int way, int beat) => onWing[Num(way) * 7 + beat] ??= Of(flying[Num(way) * 7 + beat]);

    /// <summary>And its shadow, with the pixel of it that lies under its middle on the ground; it is shifted by its height as every shadow is (BirdArt.CastAt).</summary>
    public (PixelCanvas Canvas, int X, int Y) Shadow(int way, int beat)
    {
        int k = Num(way) * 7 + beat;
        if (shadows[k] is { } made) return made;
        BirdArt.Frame f = flying[k];
        var canvas = new PixelCanvas(f.Shadow!.Max(r => r.Length), f.Shadow!.Length);
        for (int y = 0; y < f.Shadow!.Length; y++)
            for (int x = 0; x < f.Shadow[y].Length; x++)
                if (f.Shadow[y][x] != '.') canvas.SetPixel(x, y, shade);
        shadows[k] = (canvas, f.ShadowX, f.ShadowY);
        return shadows[k]!.Value;
    }

    static int Num(int way) => (way % Ways + Ways) % Ways;

    /// <summary>The way that a line goes, of the sixteen.</summary>
    public static int WayOf(double dx, double dy) => Num((int)Math.Round(Math.Atan2(dy, dx) / (2 * Math.PI) * Ways));
}
