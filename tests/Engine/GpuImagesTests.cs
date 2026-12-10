// The GPU's copies of pictures (engine guide §5.4): uploading on first use and on change, the border round
// each packed picture, pictures too large to pack, and the pages starting over when they are full.

using Engine.Graphics;
using Engine.Testing;

namespace Tests.Engine;

public static class GpuImagesTests
{
    [GpuTest]
    public static void AChangedPictureIsUploadedAgainAndWhatWasWaitingKeepsItsOldPixels(Renderer2D renderer)
    {
        Rgba red = new(250, 0, 0), blue = new(0, 0, 250);
        var picture = new PixelCanvas(4, 4);
        picture.Fill(red);
        using var canvas = new GpuCanvas(renderer, 8, 4);

        renderer.Begin(canvas);
        renderer.DrawImage(picture, 0, 0); // waits in the batch as red
        picture.Fill(blue);
        renderer.DrawImage(picture, 4, 0); // the batch is drawn first, then the picture is uploaded again
        renderer.End();

        PixelCanvas p = canvas.Read();
        Check.Equal(red, p.GetPixel(1, 1), "The draw that was already waiting shows the picture as it was.");
        Check.Equal(blue, p.GetPixel(5, 1), "The later draw shows the picture as it is now.");
        Check.Equal(2, renderer.Batches, "The change ended the batch that held the old picture.");
        Check.Equal(2, renderer.Uploads, "The picture was uploaded once new and once changed.");
    }

    [GpuTest]
    public static void APictureTooLargeToPackGetsATextureOfItsOwn(Renderer2D renderer)
    {
        var wide = new PixelCanvas(300, 2);
        for (int x = 0; x < 300; x++) wide.SetPixel(x, 0, new Rgba((byte)(x % 250), 100, 0));
        int pagesBefore = renderer.Images.PageCount;

        using var canvas = new GpuCanvas(renderer, 300, 2);
        renderer.Begin(canvas);
        renderer.DrawImage(wide, 0, 0);
        renderer.End();

        Pixels.Same(wide, canvas.Read(), "A picture wider than 256 pixels is drawn whole and exact.");
        Check.Equal(pagesBefore, renderer.Images.PageCount, "It took no room on an atlas page.");
    }

    [GpuTest]
    public static void SmoothingAtAPicturesRimNeverPicksUpItsNeighbour(Renderer2D renderer)
    {
        // Packed one after the other, so they sit side by side on a shelf.
        var red = new PixelCanvas(5, 5);
        red.Fill(new Rgba(250, 0, 0));
        var blue = new PixelCanvas(5, 5);
        blue.Fill(new Rgba(0, 0, 250));

        using var canvas = new GpuCanvas(renderer, 40, 20);
        renderer.Begin(canvas);
        renderer.Smooth = true;
        renderer.DrawImage(red, 0, 0, 20, 20);
        renderer.DrawImage(blue, 20, 0, 20, 20);
        renderer.End();

        PixelCanvas p = canvas.Read();
        for (int y = 0; y < 20; y++)
        {
            for (int x = 0; x < 20; x++)
            {
                Check.Equal(new Rgba(250, 0, 0), p.GetPixel(x, y), "Every pixel of the enlarged red picture is pure red, to its rim.");
                Check.Equal(new Rgba(0, 0, 250), p.GetPixel(20 + x, y), "Every pixel of the enlarged blue picture is pure blue, to its rim.");
            }
        }
    }

    [GpuTest]
    public static void WhenThePagesAreFullTheyStartOverAndEverythingStillDrawsRight(Renderer2D renderer)
    {
        // A page holds 49 pictures of 256 x 256 and there are 4 pages, so 200 of them cannot all be kept.
        var pictures = new PixelCanvas[200];
        for (int i = 0; i < pictures.Length; i++)
        {
            pictures[i] = new PixelCanvas(256, 256);
            pictures[i].Fill(new Rgba((byte)i, (byte)(255 - i), 50));
        }
        int restartsBefore = renderer.Images.Restarts;

        using var canvas = new GpuCanvas(renderer, 200, 2);
        renderer.Begin(canvas);
        for (int i = 0; i < pictures.Length; i++) renderer.DrawImage(pictures[i], 0, 0, 1, 1, i, 0, 1, 1);
        // The first pictures lost their places when the pages started over. Drawn again, they are packed again.
        for (int i = 0; i < pictures.Length; i++) renderer.DrawImage(pictures[i], 0, 0, 1, 1, i, 1, 1, 1);
        renderer.End();

        Check.That(renderer.Images.Restarts > restartsBefore, "Two hundred large pictures made the pages start over.");
        Check.Equal(4, renderer.Images.PageCount, "There are never more than four pages.");
        PixelCanvas p = canvas.Read();
        for (int i = 0; i < pictures.Length; i++)
        {
            var colour = new Rgba((byte)i, (byte)(255 - i), 50);
            Check.Equal(colour, p.GetPixel(i, 0), $"Picture {i} drew its own colour the first time.");
            Check.Equal(colour, p.GetPixel(i, 1), $"Picture {i} drew its own colour again after the pages started over.");
        }
    }
}
