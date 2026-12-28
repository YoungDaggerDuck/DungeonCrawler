// The GPU renderer: every blend mode read back exactly at every scale, the three depth modes, batches, and
// the two painters agreeing pixel for pixel (engine guide §13, step 2).
//
// The colours in the exact tests are chosen so that every product in every blend sum is a whole number
// (colours in steps of 25, alphas in fifths). The result therefore does not depend on how a GPU rounds.

using Engine;
using Engine.Graphics;
using Engine.Testing;

namespace Tests.Engine;

public static class RendererTests
{
    static readonly BlendMode[] Modes = Enum.GetValues<BlendMode>();

    [GpuTest]
    public static void EveryBlendModeReadsBackExactlyAtEveryScale(Renderer2D renderer)
    {
        var rows = new List<PixelCanvas>();
        for (int s = 1; s <= 4; s++)
        {
            var cells = new List<PixelCanvas>();
            foreach (BlendMode mode in Modes)
            {
                PixelCanvas source = mode == BlendMode.Multiply ? LightPicture() : SourcePicture();
                var expected = new PixelCanvas(16 * s, 8 * s);
                BlendScene(expected, mode, s, source);

                using var canvas = new GpuCanvas(renderer, 16 * s, 8 * s);
                renderer.Begin(canvas);
                BlendScene(renderer, mode, s, source);
                renderer.End();
                PixelCanvas actual = canvas.Read();

                // (Twice a product may fall between two steps, and each machine rounds that its own way.)
                if (mode == BlendMode.Overlight) Check.That(Pixels.LargestDifference(expected, actual) <= 1, $"{mode} at scale {s} gives the pixels the CPU does, or a step beside them.");
                else Pixels.Same(expected, actual, $"{mode} at scale {s} gives the same pixels on the GPU as the sum worked out on the CPU.");
                if (s == 4) cells.Add(actual);
            }
            if (cells.Count > 0) rows.Add(Pixels.Row(4, [.. cells]));
        }
        Repo.SaveShot("m2/blend-modes.png", Pixels.Enlarged(Pixels.Column(0, [.. rows]), 2));
    }

    static void BlendScene(IPainter p, BlendMode mode, int s, PixelCanvas source)
    {
        p.Save();
        p.Scale(s, s);
        p.Blend = BlendMode.Copy;
        p.DrawImage(DestinationPicture(), 0, 0);
        p.Blend = mode;
        p.DrawImage(source, 0, 0);
        p.Restore();
    }

    // Left half: wholly there or wholly clear. Right half: partly clear.
    static PixelCanvas DestinationPicture()
    {
        Rgba[] left = [new(250, 100, 50), Rgba.Clear, new(25, 150, 225), Rgba.Clear];
        Rgba[] right = [new(250, 50, 0, 204), new(0, 200, 100, 153), new(125, 125, 250, 102), new(200, 0, 200, 51)];
        var p = new PixelCanvas(16, 8);
        for (int y = 0; y < 8; y++)
            for (int x = 0; x < 16; x++)
                p.SetPixel(x, y, x < 8 ? left[x / 2] : right[(x - 8) / 2]);
        return p;
    }

    // Over the left half: partly clear. Over the right half: wholly there or wholly clear.
    static PixelCanvas SourcePicture()
    {
        Rgba[] left = [new(0, 250, 125), new(225, 25, 100, 153), new(50, 50, 250, 51), Rgba.Clear];
        Rgba[] right = [new(0, 250, 125), Rgba.Clear, new(225, 25, 100), Rgba.Clear];
        var p = new PixelCanvas(16, 8);
        for (int y = 0; y < 8; y++)
            for (int x = 0; x < 16; x++)
                p.SetPixel(x, y, x < 8 ? left[y / 2] : right[y / 2]);
        return p;
    }

    // Light for Multiply: opaque, in fifths of full brightness.
    static PixelCanvas LightPicture()
    {
        Rgba[] rows = [new(255, 255, 255), new(204, 153, 102), new(102, 51, 0), new(0, 0, 0)];
        var p = new PixelCanvas(16, 8);
        for (int y = 0; y < 8; y++)
            for (int x = 0; x < 16; x++)
                p.SetPixel(x, y, rows[y / 2]);
        return p;
    }

    [GpuTest]
    public static void ANearerQuadDrawnFirstHidesAFartherOneDrawnAfter(Renderer2D renderer)
    {
        Rgba red = new(250, 0, 0), blue = new(0, 0, 250), green = new(0, 250, 0), yellow = new(250, 250, 0), white = Rgba.White;
        using var canvas = new GpuCanvas(renderer, 16, 16, depth: true);
        renderer.Begin(canvas);
        renderer.Depth = DepthMode.Cut;

        renderer.Z = 0.25;
        renderer.FillRect(2, 2, 8, 8, red);   // nearer, drawn first
        renderer.Z = 0.75;
        renderer.FillRect(6, 6, 8, 8, blue);  // farther, drawn after

        renderer.Z = 0.5;
        renderer.FillRect(0, 12, 4, 4, green);
        renderer.FillRect(0, 12, 4, 4, yellow); // the same depth: the later drawn wins

        renderer.Depth = DepthMode.Read;
        renderer.Z = 0.9;
        renderer.FillRect(2, 2, 2, 2, white);   // behind the red: hidden
        renderer.Z = 0.1;
        renderer.FillRect(4, 2, 2, 2, white);   // in front of the red: shown, but it writes no depth
        renderer.Depth = DepthMode.Cut;
        renderer.Z = 0.2;
        renderer.FillRect(4, 2, 1, 2, green);   // still passes against the red's depth, not the white's
        renderer.End();

        PixelCanvas p = canvas.Read();
        Repo.SaveShot("m2/depth.png", Pixels.Enlarged(p, 16));
        Check.Equal(red, p.GetPixel(3, 3), "The nearer quad shows where it is alone.");
        Check.Equal(red, p.GetPixel(7, 7), "Where they overlap, the nearer quad shows although it was drawn first.");
        Check.Equal(blue, p.GetPixel(12, 12), "The farther quad shows where it is alone.");
        Check.Equal(yellow, p.GetPixel(1, 13), "Of two quads at the same depth, the later drawn wins.");
        Check.Equal(red, p.GetPixel(2, 2), "In Read mode, a quad behind what stands is hidden.");
        Check.Equal(white, p.GetPixel(5, 3), "In Read mode, a quad in front of what stands is shown.");
        Check.Equal(green, p.GetPixel(4, 3), "Read mode wrote no depth: a later quad behind it but before the red still shows.");
    }

    [GpuTest]
    public static void TheCutOutModeKeepsOnlyPixelsMoreThanHalfThere(Renderer2D renderer)
    {
        var picture = new PixelCanvas(4, 1);
        picture.SetPixel(0, 0, new Rgba(250, 0, 0, 255));
        picture.SetPixel(1, 0, new Rgba(250, 0, 0, 128));
        picture.SetPixel(2, 0, new Rgba(250, 0, 0, 127));
        picture.SetPixel(3, 0, new Rgba(250, 0, 0, 0));

        using var canvas = new GpuCanvas(renderer, 4, 1, depth: true);
        renderer.Begin(canvas);
        renderer.Depth = DepthMode.Cut;
        renderer.Z = 0.2;
        renderer.DrawImage(picture, 0, 0);
        renderer.Z = 0.8;
        renderer.FillRect(0, 0, 4, 1, new Rgba(0, 0, 250)); // behind: shows only where the picture left no depth
        renderer.End();

        PixelCanvas p = canvas.Read();
        Check.Equal(new Rgba(250, 0, 0), p.GetPixel(0, 0), "A pixel that is wholly there is kept.");
        Check.That(p.GetPixel(1, 0).R > 0 && p.GetPixel(1, 0).B == 0, "A pixel just over half there is kept, and hides what is behind.");
        Check.Equal(new Rgba(0, 0, 250), p.GetPixel(2, 0), "A pixel just under half there is dropped, and what is behind shows.");
        Check.Equal(new Rgba(0, 0, 250), p.GetPixel(3, 0), "A clear pixel is dropped, and what is behind shows.");
    }

    [GpuTest]
    public static void DepthNeedsACanvasWithADepthBuffer(Renderer2D renderer)
    {
        using var canvas = new GpuCanvas(renderer, 4, 4);
        renderer.Begin(canvas);
        try
        {
            Check.Throws<InvalidOperationException>(() => renderer.Depth = DepthMode.Cut, "A canvas without a depth buffer refuses the Cut mode.");
            renderer.Depth = DepthMode.Off;
        }
        finally
        {
            renderer.End();
        }
    }

    [GpuTest]
    public static void AThousandSpritesTakeTwoBatchesAtMost(Renderer2D renderer)
    {
        var random = new Mulberry32(7);
        var pictures = new PixelCanvas[50];
        for (int i = 0; i < pictures.Length; i++)
        {
            pictures[i] = new PixelCanvas(16, 16);
            pictures[i].Fill(new Rgba((byte)random.Below(256), (byte)random.Below(256), (byte)random.Below(256)));
        }

        using var canvas = new GpuCanvas(renderer, 320, 180);
        for (int frame = 0; frame < 2; frame++)
        {
            renderer.Begin(canvas);
            for (int i = 0; i < 1000; i++)
                renderer.DrawImage(pictures[i % pictures.Length], random.Below(304), random.Below(164));
            renderer.FillRect(0, 0, 8, 8, Rgba.White); // a rectangle is a picture too, and shares the batch
            renderer.End();

            Check.Equal(1001, renderer.Quads, "Every sprite and the rectangle became one quad.");
            Check.That(renderer.Batches <= 2, $"A thousand sprites take two batches at most, but they took {renderer.Batches}.");
            // The white pixel a rectangle is drawn from may have been uploaded by an earlier test.
            if (frame == 0) Check.That(renderer.Uploads is 50 or 51, $"In the first frame each picture is uploaded once, but there were {renderer.Uploads} uploads.");
            else Check.Equal(0, renderer.Uploads, "In the next frame nothing is uploaded again.");
        }
        Repo.SaveShot("m2/thousand-sprites.png", canvas.Read());
    }

    [GpuTest]
    public static void ABatchEndsWhenTheBlendTheSamplingTheClipOrTheDepthModeChanges(Renderer2D renderer)
    {
        var picture = new PixelCanvas(4, 4);
        picture.Fill(new Rgba(100, 100, 100));
        using var canvas = new GpuCanvas(renderer, 32, 32, depth: true);

        int Count(Action<Renderer2D> between)
        {
            renderer.Begin(canvas);
            renderer.DrawImage(picture, 0, 0);
            between(renderer);
            renderer.DrawImage(picture, 8, 8);
            renderer.End();
            return renderer.Batches;
        }

        Check.Equal(1, Count(_ => { }), "Two draws with nothing changed share a batch.");
        Check.Equal(1, Count(r => r.Translate(3, 3)), "The transform is worked out on the CPU, so changing it does not end a batch.");
        Check.Equal(1, Count(r => r.Alpha = 0.5), "Opacity is a vertex colour, so changing it does not end a batch.");
        Check.Equal(1, Count(r => r.Tint = new Rgba(200, 100, 50)), "A tint is a vertex colour, so changing it does not end a batch.");
        Check.Equal(1, Count(r => r.Z = 0.5), "Depth is a vertex position, so changing it does not end a batch.");
        Check.Equal(2, Count(r => r.Blend = BlendMode.Lighter), "Changing the blend ends the batch.");
        Check.Equal(2, Count(r => r.Smooth = true), "Changing the sampling ends the batch.");
        Check.Equal(2, Count(r => r.ClipRect(0, 0, 16, 16)), "Changing the clip ends the batch.");
        Check.Equal(2, Count(r => r.Depth = DepthMode.Cut), "Changing the depth mode ends the batch.");
    }

    [GpuTest]
    public static void ABatchThatIsFullIsDrawnAndAnotherBegun(Renderer2D renderer)
    {
        var picture = new PixelCanvas(2, 2);
        picture.Fill(new Rgba(250, 250, 250));
        using var canvas = new GpuCanvas(renderer, 64, 64);
        renderer.Begin(canvas);
        for (int i = 0; i < Renderer2D.MaxQuads + 10; i++) renderer.DrawImage(picture, i % 60, i / 60 % 60);
        renderer.End();
        Check.Equal(2, renderer.Batches, "One more quad than a batch holds starts a second batch.");
        Check.Equal(Renderer2D.MaxQuads + 10, renderer.Quads, "No quad is lost when a batch fills.");
    }

    [GpuTest]
    public static void TheTwoPaintersAgreePixelForPixel(Renderer2D renderer)
    {
        using var canvas = new GpuCanvas(renderer, 64, 64);
        var sheets = new List<PixelCanvas>();
        for (int seed = 1; seed <= 24; seed++)
        {
            var expected = new PixelCanvas(64, 64);
            RandomScene(expected, seed);

            renderer.Begin(canvas);
            RandomScene(renderer, seed);
            renderer.End();
            PixelCanvas actual = canvas.Read();

            Pixels.Same(expected, actual, $"The scene from seed {seed} comes out the same on the CPU canvas and on the GPU.");
            if (seed <= 6) sheets.Add(actual);
        }
        Repo.SaveShot("m2/painters-agree.png", Pixels.Enlarged(Pixels.Row(2, [.. sheets]), 2));
    }

    // The same calls for either painter: rectangles, pictures at whole scales, flips, quarter turns, clips,
    // discs and nested saves. Everything is opaque or clear, so no sum needs rounding.
    static void RandomScene(IPainter p, int seed)
    {
        var random = new Mulberry32(seed);
        var pictures = new PixelCanvas[4];
        for (int i = 0; i < pictures.Length; i++)
        {
            pictures[i] = new PixelCanvas(3 + i * 2, 4 + i);
            for (int y = 0; y < pictures[i].Height; y++)
                for (int x = 0; x < pictures[i].Width; x++)
                    pictures[i].SetPixel(x, y, random.Chance(0.25) ? Rgba.Clear : Colour(random));
        }

        p.FillRect(0, 0, 64, 64, new Rgba(25, 25, 50));
        int depth = 0;
        for (int step = 0; step < 60; step++)
        {
            switch (random.Below(12))
            {
                case 0:
                    p.FillRect(random.Below(60), random.Below(60), 1 + random.Below(20), 1 + random.Below(20), Colour(random));
                    break;
                case 1:
                    p.DrawImage(pictures[random.Below(4)], random.Below(56), random.Below(56));
                    break;
                case 2:
                    PixelCanvas scaled = pictures[random.Below(4)];
                    int times = 1 + random.Below(3);
                    p.DrawImage(scaled, random.Below(50), random.Below(50), scaled.Width * times, scaled.Height * times);
                    break;
                case 3:
                    PixelCanvas part = pictures[2 + random.Below(2)];
                    p.DrawImage(part, 1, 1, 3, 3, random.Below(50), random.Below(50), 6, 6);
                    break;
                case 4:
                    p.Save();
                    depth++;
                    p.Translate(random.Below(40), random.Below(40));
                    if (random.Chance(0.5)) p.Scale(random.Chance(0.5) ? -1 : 1, random.Chance(0.5) ? -1 : 1);
                    if (random.Chance(0.3)) p.Scale(2, 2);
                    if (random.Chance(0.3)) p.Rotate(Math.PI / 2 * random.Below(4));
                    break;
                case 5:
                    if (depth > 0)
                    {
                        p.Restore();
                        depth--;
                    }
                    break;
                case 6:
                    p.Save();
                    depth++;
                    p.ClipRect(random.Below(30), random.Below(30), 8 + random.Below(30), 8 + random.Below(30));
                    break;
                case 7:
                    p.FillCircle(random.Below(64) + random.Below(4) * 0.25, random.Below(64) + random.Below(4) * 0.25,
                        1 + random.Below(24) * 0.25, Colour(random));
                    break;
                case 8:
                    p.ClearRect(random.Below(60), random.Below(60), 1 + random.Below(6), 1 + random.Below(6));
                    break;
                case 9:
                    p.FillRect(random.Below(60), random.Below(60), 1 + random.Below(20), 1 + random.Below(20), Colour(random));
                    break;
                default:
                    // Often back out of a save, so that a clip or a transform does not swallow the rest.
                    if (depth > 0)
                    {
                        p.Restore();
                        depth--;
                    }
                    break;
            }
        }
        while (depth-- > 0) p.Restore();

        static Rgba Colour(Mulberry32 random) => new((byte)(random.Below(11) * 25), (byte)(random.Below(11) * 25), (byte)(random.Below(11) * 25));
    }

    [GpuTest]
    public static void OpacityAndTintAreExact(Renderer2D renderer)
    {
        var picture = new PixelCanvas(1, 1);
        picture.Fill(new Rgba(250, 100, 0));
        using var canvas = new GpuCanvas(renderer, 3, 1);
        renderer.Begin(canvas);
        renderer.FillRect(0, 0, 3, 1, new Rgba(0, 0, 250));
        renderer.Alpha = 0.6; // three fifths
        renderer.DrawImage(picture, 0, 0);
        renderer.Alpha = 1;
        renderer.Tint = new Rgba(51, 102, 255); // a fifth of the red, two fifths of the green
        renderer.DrawImage(picture, 1, 0);
        renderer.Tint = Rgba.White;
        renderer.DrawImage(picture, 2, 0);
        renderer.End();

        PixelCanvas p = canvas.Read();
        Check.Equal(new Rgba(150, 60, 100), p.GetPixel(0, 0), "At alpha 0.6 the picture is three fifths of itself over two fifths of what was there.");
        Check.Equal(new Rgba(50, 40, 0), p.GetPixel(1, 0), "A tint multiplies each channel of what is drawn.");
        Check.Equal(new Rgba(250, 100, 0), p.GetPixel(2, 0), "A white tint leaves the picture as it is.");
    }

    [GpuTest]
    public static void ATintToEachCornerIsBlendedBetweenThem(Renderer2D renderer)
    {
        var picture = new PixelCanvas(8, 8);
        picture.Fill(new Rgba(250, 250, 250));
        using var canvas = new GpuCanvas(renderer, 17, 8);
        Rgba dark = new(51, 51, 51), middle = new(153, 153, 153), bright = new(255, 255, 255);
        renderer.Begin(canvas);
        // Two parts side by side that share the light at the corners between them.
        renderer.Corners = (dark, middle, dark, middle);
        renderer.DrawImage(picture, 0, 0);
        renderer.Corners = (middle, bright, middle, bright);
        renderer.DrawImage(picture, 8, 0);
        renderer.Corners = null;
        renderer.DrawImage(picture, 16, 0, 1, 1);
        renderer.End();

        PixelCanvas p = canvas.Read();
        for (int x = 1; x < 16; x++)
        {
            int step = p.GetPixel(x, 4).R - p.GetPixel(x - 1, 4).R;
            Check.That(step is >= 8 and <= 17, $"It grows brighter by the same from pixel to pixel, across the seam too (at {x}, by {step}).");
        }
        Check.That(p.GetPixel(0, 4).R is > 50 and < 66 && p.GetPixel(15, 4).R is > 234 and < 251, "From the one side's tint to the other's.");
        Check.Equal(new Rgba(250, 250, 250), p.GetPixel(16, 0), "With none set a picture is as it is again.");
    }

    [GpuTest]
    public static void DrawingIntoAnotherCanvasForAWhileKeepsBothStates(Renderer2D renderer)
    {
        using var main = new GpuCanvas(renderer, 8, 8);
        using var light = new GpuCanvas(renderer, 4, 4);

        renderer.Begin(main);
        renderer.Translate(2, 2);
        renderer.FillRect(0, 0, 4, 4, new Rgba(250, 200, 100));

        renderer.PushTarget(light);
        renderer.Clear();
        renderer.FillRect(0, 0, 4, 4, new Rgba(102, 102, 102));      // dim everywhere
        renderer.FillRect(0, 0, 2, 4, new Rgba(255, 255, 255));      // bright on the left
        renderer.PopTarget();

        renderer.Blend = BlendMode.Multiply;
        renderer.DrawImage(light, 0, 0); // still translated by (2, 2): the main canvas kept its own state
        renderer.End();

        PixelCanvas p = main.Read();
        Repo.SaveShot("m2/multiply-canvas.png", Pixels.Enlarged(p, 16));
        Check.Equal(Rgba.Clear, p.GetPixel(1, 1), "Outside the rectangle nothing was drawn, and light falls on nothing.");
        Check.Equal(new Rgba(250, 200, 100), p.GetPixel(2, 2), "Under full light the colour is unchanged.");
        Check.Equal(new Rgba(100, 80, 40), p.GetPixel(5, 5), "Under two fifths of light the colour is two fifths of itself.");
    }

    [GpuTest]
    public static void SmoothSamplingBlendsAndPointSamplingDoesNot(Renderer2D renderer)
    {
        var two = new PixelCanvas(2, 1);
        two.SetPixel(0, 0, new Rgba(0, 0, 0));
        two.SetPixel(1, 0, new Rgba(200, 200, 200));
        using var canvas = new GpuCanvas(renderer, 8, 2);
        renderer.Begin(canvas);
        renderer.DrawImage(two, 0, 0, 8, 1);
        renderer.Smooth = true;
        renderer.DrawImage(two, 0, 1, 8, 1);
        renderer.End();

        PixelCanvas p = canvas.Read();
        Check.Equal(new Rgba(0, 0, 0), p.GetPixel(3, 0), "With point sampling the left half is the left pixel.");
        Check.Equal(new Rgba(200, 200, 200), p.GetPixel(4, 0), "With point sampling the right half is the right pixel.");
        Check.That(p.GetPixel(3, 1).R is > 20 and < 180, "With smoothing the middle is a blend of the two.");

        var cpu = new PixelCanvas(8, 1);
        cpu.Smooth = true;
        cpu.DrawImage(two, 0, 0, 8, 1);
        for (int x = 0; x < 8; x++)
            Check.That(Math.Abs(cpu.GetPixel(x, 0).R - p.GetPixel(x, 1).R) <= 2, $"Smoothing on the CPU and on the GPU agree to within two steps at column {x}.");
    }
}
