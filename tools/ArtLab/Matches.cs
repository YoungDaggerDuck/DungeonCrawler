// Matches: measures of two pictures, ours set beside a part of the owner's own pictures (decision 0077).
//
// Every other measure of the lab is a number from one picture, scored against the span the references show for its
// kind. That cannot say "this tree is like that tree". The owner drew the meadow they want and said it may be followed
// closely, so for their pictures alone the lab also sets a thing of ours, painted in its setting, beside the part of
// theirs that shows the same thing (Subject.Against), and compares the two.
//
// A match is only ever taken against a part of a picture that may be followed closely (references.json): the owner's
// own. Every other reference is other people's work, measured picture by picture and never matched: a match against
// another game's sprite would be a machine for tracing it. Lab.Run refuses one, and a test holds it.
//
// What a match sees is colour, contrast, outline, size, which side is lit and how coarse the texture is. That is
// enough that a crown lit from the wrong side, a crown of noise or grass of noise scores worse than ours (review 1,
// S1; a test holds each). It still does not see whether a crown reads as leaves: the sheet (owner.png) is what is
// looked at, and the owner's eye decides (docs/art/process.md).

using Engine.Graphics;

namespace ArtLab;

/// <summary>
/// One way of comparing ours with theirs. `Of` gives our reading and, where there is one, theirs to show beside it;
/// nothing when a picture lacks what the match needs. A match that scores is 1 at `Best` and 0 at `Worst`.
/// </summary>
public sealed record Match(string Name, string Unit, string What, bool Scores, double Best, double Worst, Func<Subject, Subject, (double Value, double? Theirs)?> Of)
{
    /// <summary>The match as a measure, for the report and the pinned scores: it is never taken from one picture.</summary>
    public Measure As { get; } = new(Name, Unit, What, [], false, _ => null) { Sense = Scores ? Sense.Within : Sense.Shown };

    /// <summary>From 0 at the worst to 1 at the best and beyond.</summary>
    public double Score(double value) => Math.Clamp((value - Worst) / (Best - Worst), 0, 1);

    /// <summary>What is shown as the target: the span that scores 1, or theirs, if there is one to show.</summary>
    public Target? TargetFor(double? theirs) => Scores ? (Best < Worst ? new Target(0, Best, 1) : new Target(Best, 1, 1))
        : theirs is { } shown ? new Target(shown, shown, 1) : null;
}

public static class Matches
{
    /// <summary>How many of a part's commonest colours are its palette.</summary>
    public const int PaletteColours = 24;

    public static readonly Match[] All =
    [
        new("palette-away", "of 441", $"How far our colours are from the owner's: the mean distance from each of our pixels to the nearest of their part's {PaletteColours} commonest colours (binned at 4 bits a channel, each bin its mean). Low is good: we use no tone they do not.",
            true, 12, 60, (ours, theirs) => (PaletteAway(ours.Lit, theirs.Picture), null)),
        new("palette-missed", "of 441", "The same the other way round: how far the owner's colours are from the nearest of ours. Low is good: we have their tones.",
            true, 12, 60, (ours, theirs) => (PaletteAway(theirs.Picture, ours.Lit), null)),
        new("tone-spread", "share", "How far our contrast (the brightness 95 in 100 pixels are under, less the one 5 are under) is from theirs, as a share of theirs. 0 is the same contrast.",
            true, 0.1, 0.6, (ours, theirs) =>
            {
                double mine = Spread(ours.Lit), their = Spread(theirs.Picture);
                return their < 1 ? null : (Math.Abs(mine - their) / their, null);
            }),
        new("shape-overlap", "share", "How much of our thing's shape and theirs both cover, of what either covers, the two stood on the same foot. Taken only where their shape is a mask drawn by hand and looked at.",
            true, 0.6, 0.2, (ours, theirs) => ours.Shape == null || theirs.Shape == null ? null : (Overlap(ours.Shape, theirs.Shape), null)),
        new("width", "pixels", "How wide our thing is, beside theirs (from its mask).",
            false, 0, 0, (ours, theirs) => ours.Shape == null ? null : (Measures.BoxOf(ours.Shape).Width, theirs.Shape == null ? null : Measures.BoxOf(theirs.Shape).Width)),
        new("height", "pixels", "How high our thing is, beside theirs (from its mask).",
            false, 0, 0, (ours, theirs) => ours.Shape == null ? null : (Measures.BoxOf(ours.Shape).Height, theirs.Shape == null ? null : Measures.BoxOf(theirs.Shape).Height)),
        new("light-side", "ratio", "How bright the upper-left half of the thing is against its lower-right half, ours beside theirs. Over 1 it is lit from the upper left.",
            false, 0, 0, (ours, theirs) => ours.Shape == null ? null : (LightSide(ours.Lit, ours.Shape), theirs.Shape == null ? null : LightSide(theirs.Picture, theirs.Shape))),
        // Form (review 1, S1: without these a crown lit from the lower right scored better than ours, a crown of noise
        // as well, and grass of noise scored 1).
        new("light-side-off", "share", "How far our thing's light-side is from theirs, as a share of theirs. 0 is lit from the same side as strongly; a thing lit from the other side is far off.",
            true, 0.1, 0.4, (ours, theirs) => ours.Shape == null || theirs.Shape == null ? null
                : (Math.Abs(LightSide(ours.Lit, ours.Shape) - LightSide(theirs.Picture, theirs.Shape)) / LightSide(theirs.Picture, theirs.Shape), null)),
        new("lump-scale-off", "share", "How far the scale of the texture inside our thing's shape (how far its brightness stays like itself: its lumps and leaves) is from theirs, as a share of theirs. Noise is far finer, a flat shape far coarser.",
            true, 0.25, 1, (ours, theirs) => ours.Shape == null || theirs.Shape == null ? null
                : Measures.TextureScale(ours.Lit, ours.Shape) is { } mine && Measures.TextureScale(theirs.Picture, theirs.Shape) is { } their && their > 0 ? (Math.Abs(mine - their) / their, null) : null),
        new("texture-off", "share", "For a stretch of grass: how far the scale of our texture is from this part's own, as a share of theirs. Scored against the part whose form we follow; noise is far finer.",
            true, 0.25, 1, (ours, theirs) => theirs.Kind != "owner-grass" ? null
                : Measures.TextureScale(Middle(ours.Lit, theirs.Picture.Width, theirs.Picture.Height), null) is { } mine && Measures.TextureScale(theirs.Picture, null) is { } their && their > 0 ? (Math.Abs(mine - their) / their, null) : null),
    ];

    // A picture's commonest colours: its pixels binned at 4 bits a channel, the fullest bins, each the mean of its pixels.
    static List<(double R, double G, double B)> Palette(PixelCanvas picture)
    {
        var bins = new Dictionary<int, (double R, double G, double B, int N)>();
        for (int y = 0; y < picture.Height; y++)
            for (int x = 0; x < picture.Width; x++)
            {
                Rgba c = picture.GetPixel(x, y);
                if (c.A < 128) continue;
                int key = (c.R >> 4) << 8 | (c.G >> 4) << 4 | c.B >> 4;
                bins.TryGetValue(key, out var bin);
                bins[key] = (bin.R + c.R, bin.G + c.G, bin.B + c.B, bin.N + 1);
            }
        // Ties go by the bin's number, so the palette is the same on every run.
        return [.. bins.OrderByDescending(b => b.Value.N).ThenBy(b => b.Key).Take(PaletteColours).Select(b => (b.Value.R / b.Value.N, b.Value.G / b.Value.N, b.Value.B / b.Value.N))];
    }

    /// <summary>The mean distance from each pixel of one picture to the nearest of another's commonest colours, of the 441 between black and white.</summary>
    public static double PaletteAway(PixelCanvas of, PixelCanvas from)
    {
        List<(double R, double G, double B)> palette = Palette(from);
        if (palette.Count == 0) return 441;
        double sum = 0;
        int n = 0;
        for (int y = 0; y < of.Height; y++)
            for (int x = 0; x < of.Width; x++)
            {
                Rgba c = of.GetPixel(x, y);
                if (c.A < 128) continue;
                double nearest = double.MaxValue;
                foreach ((double r, double g, double b) in palette)
                    nearest = Math.Min(nearest, (c.R - r) * (c.R - r) + (c.G - g) * (c.G - g) + (c.B - b) * (c.B - b));
                sum += Math.Sqrt(nearest);
                n++;
            }
        return n == 0 ? 441 : sum / n;
    }

    // The middle of a picture, so wide and high at most: a stretch of ours the size of theirs, so that the two are
    // measured over the same reach (a part a tile and a half high cannot show the lie of the land that ours does).
    static PixelCanvas Middle(PixelCanvas picture, int width, int height)
    {
        width = Math.Min(width, picture.Width);
        height = Math.Min(height, picture.Height);
        var cut = new PixelCanvas(width, height);
        int x0 = (picture.Width - width) / 2, y0 = (picture.Height - height) / 2;
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++) cut.SetPixel(x, y, picture.GetPixel(x0 + x, y0 + y));
        return cut;
    }

    // From a picture's dark tones to its light ones.
    static double Spread(PixelCanvas picture)
    {
        Sight s = Sight.Of(picture);
        return s.Percentile(s.Luminance, 0.95) - s.Percentile(s.Luminance, 0.05);
    }

    /// <summary>The share of what either shape covers that both cover. The two pictures are of one size, the things on one foot.</summary>
    public static double Overlap(PixelCanvas ours, PixelCanvas theirs)
    {
        int both = 0, either = 0;
        for (int y = 0; y < Math.Max(ours.Height, theirs.Height); y++)
            for (int x = 0; x < Math.Max(ours.Width, theirs.Width); x++)
            {
                bool mine = x < ours.Width && y < ours.Height && ours.GetPixel(x, y).A > 127;
                bool their = x < theirs.Width && y < theirs.Height && theirs.GetPixel(x, y).A > 127;
                if (mine && their) both++;
                if (mine || their) either++;
            }
        return either == 0 ? 0 : both / (double)either;
    }

    // The mean brightness of the half of a shape up and left of its middle, over that of the half down and right.
    static double LightSide(PixelCanvas picture, PixelCanvas shape)
    {
        double mx = 0, my = 0;
        int n = 0;
        for (int y = 0; y < shape.Height; y++)
            for (int x = 0; x < shape.Width; x++)
                if (shape.GetPixel(x, y).A > 127) (mx, my, n) = (mx + x, my + y, n + 1);
        if (n == 0) return 1;
        (mx, my) = (mx / n, my / n);
        double lit = 0, shade = 0;
        int lits = 0, shades = 0;
        for (int y = 0; y < Math.Min(shape.Height, picture.Height); y++)
            for (int x = 0; x < Math.Min(shape.Width, picture.Width); x++)
            {
                if (shape.GetPixel(x, y).A <= 127) continue;
                Rgba c = picture.GetPixel(x, y);
                double bright = 0.299 * c.R + 0.587 * c.G + 0.114 * c.B;
                if (x - mx + (y - my) < 0) (lit, lits) = (lit + bright, lits + 1);
                else (shade, shades) = (shade + bright, shades + 1);
            }
        return lits == 0 || shades == 0 || shade == 0 ? 1 : lit / lits / (shade / shades);
    }
}
