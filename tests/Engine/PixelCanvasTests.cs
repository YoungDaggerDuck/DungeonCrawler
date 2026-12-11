// The CPU canvas as a painter: which pixels a shape covers, the blend modes, scaling, flipping, turning,
// the clip, and Save and Restore.

using Engine.Graphics;
using Engine.Testing;

namespace Tests.Engine;

public static class PixelCanvasTests
{
    static readonly Rgba Red = new(250, 0, 0), Green = new(0, 250, 0), Blue = new(0, 0, 250);

    [Test]
    public static void ARectangleCoversThePixelsWhoseCentresAreInside()
    {
        var c = new PixelCanvas(8, 8);
        c.FillRect(1.5, 2.5, 3, 2, Red); // from 1.5 up to 4.5 across, and from 2.5 up to 4.5 down
        Check.Equal(Rgba.Clear, c.GetPixel(0, 3), "The pixel whose centre is left of the edge is not painted.");
        Check.Equal(Red, c.GetPixel(1, 3), "The pixel whose centre is on the left edge is painted.");
        Check.Equal(Red, c.GetPixel(3, 3), "A pixel inside is painted.");
        Check.Equal(Rgba.Clear, c.GetPixel(4, 3), "The pixel whose centre is on the right edge is not painted.");
        Check.Equal(Rgba.Clear, c.GetPixel(2, 1), "The row above stays clear.");
        Check.Equal(Red, c.GetPixel(2, 2), "The row whose centres are on the top edge is painted.");
        Check.Equal(Red, c.GetPixel(2, 3), "The second row is painted.");
        Check.Equal(Rgba.Clear, c.GetPixel(2, 4), "The row whose centres are on the bottom edge is not painted.");
    }

    [Test]
    public static void VersionGoesUpOnEveryChange()
    {
        var c = new PixelCanvas(4, 4);
        int before = c.Version;
        c.FillRect(0, 0, 1, 1, Red);
        Check.That(c.Version > before, "Painting raises the version.");
        before = c.Version;
        c.SetPixel(1, 1, Green);
        Check.That(c.Version > before, "Setting a pixel raises the version.");
    }

    [Test]
    public static void EveryBlendModeGivesItsSum()
    {
        // s is half-clear orange, d is mostly-there blue-green: premultiplied by hand below.
        uint s = new Rgba(250, 100, 0, 153).Packed; // (150, 60, 0, 153)
        uint d = new Rgba(0, 125, 250, 204).Packed; // (0, 100, 200, 204)
        Check.Equal(Pack(150, 60, 0, 153), s, "The source is premultiplied as expected.");
        Check.Equal(Pack(0, 100, 200, 204), d, "The destination is premultiplied as expected.");

        // 1 − sa = 102/255 = 2/5 and 1 − da = 51/255 = 1/5, so every sum is a whole number.
        Check.Equal(Pack(150, 100, 80, 235), Blending.Blend(BlendMode.SourceOver, s, d), "SourceOver is s + d(1 − sa).");
        Check.Equal(Pack(150, 160, 200, 255), Blending.Blend(BlendMode.Lighter, s, d), "Lighter is s + d, stopping at 255.");
        Check.Equal(Pack(30, 112, 200, 235), Blending.Blend(BlendMode.DestinationOver, s, d), "DestinationOver is s(1 − da) + d.");
        Check.Equal(Pack(120, 88, 80, 204), Blending.Blend(BlendMode.SourceAtop, s, d), "SourceAtop is s·da + d(1 − sa), keeping d's alpha.");
        Check.Equal(Pack(120, 48, 0, 122), Blending.Blend(BlendMode.SourceIn, s, d), "SourceIn is s·da.");
        Check.Equal(s, Blending.Blend(BlendMode.Copy, s, d), "Copy is s.");
        Check.Equal(Pack(0, 40, 80, 82), Blending.Blend(BlendMode.DestinationOut, s, d), "DestinationOut is d(1 − sa).");
        Check.Equal(Pack(0, 24, 0, 204), Blending.Blend(BlendMode.Multiply, s, d), "Multiply is s·d, keeping d's alpha.");

        static uint Pack(uint r, uint g, uint b, uint a) => r | (g << 8) | (b << 16) | (a << 24);
    }

    [Test]
    public static void APictureScalesByTakingTheNearestPixel()
    {
        PixelCanvas small = TwoByTwo();
        var c = new PixelCanvas(6, 6);
        c.Scale(3, 3);
        c.DrawImage(small, 0, 0);
        for (int y = 0; y < 6; y++)
            for (int x = 0; x < 6; x++)
                Check.Equal(small.GetPixel(x / 3, y / 3), c.GetPixel(x, y), $"Pixel ({x}, {y}) of the enlarged picture is its source pixel.");
    }

    [Test]
    public static void ANegativeScaleFlips()
    {
        PixelCanvas small = TwoByTwo();
        var c = new PixelCanvas(2, 2);
        c.Translate(2, 0);
        c.Scale(-1, 1);
        c.DrawImage(small, 0, 0);
        Check.Equal(small.GetPixel(1, 0), c.GetPixel(0, 0), "Flipped across, the right column is on the left.");
        Check.Equal(small.GetPixel(0, 1), c.GetPixel(1, 1), "Flipped across, the left column is on the right.");
    }

    [Test]
    public static void AQuarterTurnTurnsThePicture()
    {
        PixelCanvas small = TwoByTwo();
        var c = new PixelCanvas(2, 2);
        c.Translate(2, 0);
        c.Rotate(Math.PI / 2);
        c.DrawImage(small, 0, 0);
        // Turned a quarter clockwise: the top-left goes to the top-right, the bottom-left to the top-left.
        Check.Equal(small.GetPixel(0, 0), c.GetPixel(1, 0), "The top-left pixel turns to the top-right.");
        Check.Equal(small.GetPixel(0, 1), c.GetPixel(0, 0), "The bottom-left pixel turns to the top-left.");
        Check.Equal(small.GetPixel(1, 1), c.GetPixel(0, 1), "The bottom-right pixel turns to the bottom-left.");
    }

    [Test]
    public static void APartOfAPictureCanBeDrawnIntoARectangle()
    {
        PixelCanvas small = TwoByTwo();
        var c = new PixelCanvas(4, 4);
        c.DrawImage(small, 1, 0, 1, 2, 0, 0, 2, 4); // the right column, doubled
        Check.Equal(small.GetPixel(1, 0), c.GetPixel(0, 0), "The part's top pixel fills the top.");
        Check.Equal(small.GetPixel(1, 0), c.GetPixel(1, 1), "The part's top pixel is doubled both ways.");
        Check.Equal(small.GetPixel(1, 1), c.GetPixel(1, 3), "The part's bottom pixel fills the bottom.");
        Check.Equal(Rgba.Clear, c.GetPixel(2, 0), "Nothing is drawn outside the rectangle.");
    }

    [Test]
    public static void TheClipHoldsUntilRestore()
    {
        var c = new PixelCanvas(6, 6);
        c.Save();
        c.ClipRect(2, 2, 2, 2);
        c.FillRect(0, 0, 6, 6, Red);
        c.Restore();
        Check.Equal(Rgba.Clear, c.GetPixel(1, 2), "Outside the clip nothing is painted.");
        Check.Equal(Red, c.GetPixel(2, 2), "Inside the clip it is.");
        Check.Equal(Red, c.GetPixel(3, 3), "Inside the clip it is, to the far corner.");
        Check.Equal(Rgba.Clear, c.GetPixel(4, 3), "The clip's far edge is not included.");
        c.FillRect(0, 0, 1, 1, Blue);
        Check.Equal(Blue, c.GetPixel(0, 0), "After Restore the clip is gone.");
    }

    [Test]
    public static void SaveAndRestoreKeepTheWholeState()
    {
        var c = new PixelCanvas(4, 4);
        c.Save();
        c.Translate(2, 2);
        c.Alpha = 0.2;
        c.Blend = BlendMode.Lighter;
        c.Smooth = true;
        c.Restore();
        Check.Equal(1.0, c.Alpha, "Alpha comes back.");
        Check.Equal(BlendMode.SourceOver, c.Blend, "The blend comes back.");
        Check.That(!c.Smooth, "Smoothing comes back.");
        c.FillRect(0, 0, 1, 1, Green);
        Check.Equal(Green, c.GetPixel(0, 0), "The transform comes back.");
    }

    [Test]
    public static void AlphaFadesWhatIsDrawn()
    {
        var c = new PixelCanvas(1, 1);
        c.Fill(new Rgba(0, 0, 250));
        c.Alpha = 0.6; // 153 of 255
        c.FillRect(0, 0, 1, 1, new Rgba(250, 0, 0));
        Check.Equal(new Rgba(150, 0, 100), c.GetPixel(0, 0), "At alpha 0.6 the result is three fifths red and two fifths blue.");
    }

    [Test]
    public static void ClearRectClearsWhateverTheBlend()
    {
        var c = new PixelCanvas(3, 3);
        c.Fill(Red);
        c.Blend = BlendMode.Lighter;
        c.ClearRect(1, 1, 1, 1);
        Check.Equal(Rgba.Clear, c.GetPixel(1, 1), "The cleared pixel is clear.");
        Check.Equal(Red, c.GetPixel(0, 1), "Its neighbour is untouched.");
    }

    [Test]
    public static void ACircleIsARoundDiscWithAHardEdge()
    {
        var c = new PixelCanvas(7, 7);
        c.FillCircle(3.5, 3.5, 3.5, Red); // seven pixels across, centred on the middle pixel
        string[] rows = new string[7];
        for (int y = 0; y < 7; y++)
        {
            char[] row = new char[7];
            for (int x = 0; x < 7; x++)
            {
                Rgba p = c.GetPixel(x, y);
                Check.That(p == Red || p == Rgba.Clear, "Every pixel of a disc is wholly there or wholly not.");
                row[x] = p == Red ? '#' : '.';
            }
            rows[y] = new string(row);
        }
        string[] expected = ["..###..", ".#####.", "#######", "#######", "#######", ".#####.", "..###.."];
        Check.Equal(string.Join("/", expected), string.Join("/", rows), "A disc seven pixels across has this shape.");
    }

    [Test]
    public static void SmoothScalingBlendsNeighbours()
    {
        var two = new PixelCanvas(2, 1);
        two.SetPixel(0, 0, new Rgba(0, 0, 0));
        two.SetPixel(1, 0, new Rgba(200, 200, 200));
        var c = new PixelCanvas(8, 1);
        c.Smooth = true;
        c.DrawImage(two, 0, 0, 8, 1);
        Check.Equal(new Rgba(0, 0, 0), c.GetPixel(0, 0), "The far left is the left pixel's colour.");
        Check.Equal(new Rgba(200, 200, 200), c.GetPixel(7, 0), "The far right is the right pixel's colour.");
        int previous = -1;
        for (int x = 0; x < 8; x++)
        {
            int v = c.GetPixel(x, 0).R;
            Check.That(v >= previous, "Brightness never falls from left to right.");
            previous = v;
        }
        Check.That(c.GetPixel(3, 0).R is > 0 and < 200, "The middle is a blend of the two.");
    }

    [Test]
    public static void DrawingACanvasIntoItselfWorks()
    {
        var c = new PixelCanvas(4, 2);
        c.FillRect(0, 0, 2, 2, Red);
        c.DrawImage(c, 2, 0);
        Check.Equal(Red, c.GetPixel(2, 0), "The copy is drawn from the picture as it was.");
        Check.Equal(Red, c.GetPixel(3, 1), "The whole of the copy is there.");
    }

    static PixelCanvas TwoByTwo()
    {
        var p = new PixelCanvas(2, 2);
        p.SetPixel(0, 0, Red);
        p.SetPixel(1, 0, Green);
        p.SetPixel(0, 1, Blue);
        p.SetPixel(1, 1, new Rgba(250, 250, 0));
        return p;
    }
}
