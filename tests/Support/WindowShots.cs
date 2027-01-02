// A window's frames, for tests that play through the window's own frame (Hands.cs) and want pictures of it:
// the world drawn by the real renderer, then the interface over it, the pointer drawn in (the system's cursor is
// not in a picture), saved as PNG files to be looked at, with a caption at the foot if one is given (for a film's
// sheet: it is the test's words, not the game's), at twice the interface's scale, or smaller until it fits the frame;
// one that would not fit even at the interface's own scale fails the test. It counts the batches the interface took.
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Rendering;
using Game.Ui;

namespace Tests;

public sealed class WindowShots(Renderer2D renderer, ArtLibrary art, Hands hands, string folder) : IDisposable
{
    readonly WorldRenderer world = new(hands.World, renderer, Lettered(art));
    readonly GpuCanvas canvas = new(renderer, hands.Wide, hands.High, depth: true);

    public static readonly Lettering Lettering = new(Tests.Engine.TextTests.Tiny);

    // What is said in the world itself is in the game's letters too, as the window gives them to it.
    static ArtLibrary Lettered(ArtLibrary art)
    {
        art.Letters ??= Tests.Engine.TextTests.Tiny;
        return art;
    }

    /// <summary>The world's renderer the frames are drawn with: a film reads how many light stamps a frame made.</summary>
    public WorldRenderer World => world;

    /// <summary>Batches the interface took to draw in the last frame.</summary>
    public int InterfaceBatches { get; private set; }

    /// <summary>Whether the interface is drawn over the world: a film of places alone leaves it out.</summary>
    public bool Bars { get; set; } = true;

    /// <summary>The files saved so far, by name.</summary>
    public List<string> Saved { get; } = [];

    public PixelCanvas Draw(bool pointer = true, string? caption = null)
    {
        View view = hands.View;
        renderer.Begin(canvas);
        // As the window draws it: through the same door, the dark past what is shown and all.
        hands.Playing.DrawWorld(world, hands.Session.Clock);
        int before = renderer.Batches;
        if (Bars) hands.Interface.Draw(renderer, Lettering, art, hands.Playing.Notices, view, hands.Mouse, drawPointer: pointer);
        InterfaceBatches = renderer.Batches - before;
        if (caption != null)
        {
            // A band at the foot of the frame, the caption on it, at twice the interface's scale or the largest under
            // it at which the caption and its margins fit the frame.
            int scale = 2 * hands.Interface.Layout.Scale;
            while (scale > hands.Interface.Layout.Scale && Lettering.Measure(caption, scale) + 4 * scale > hands.Wide) scale--;
            Check.That(Lettering.Measure(caption, scale) + 4 * scale <= hands.Wide, $"The caption \"{caption}\" fits the frame.");
            int line = Layout.Line * scale;
            renderer.FillRect(0, hands.High - line - 2 * scale, Lettering.Measure(caption, scale) + 4 * scale, line + 2 * scale, InterfaceArt.Veil);
            Lettering.Write(renderer, caption, 2 * scale, hands.High - 3 * scale, scale, InterfaceArt.Letters);
        }
        renderer.End();
        return canvas.Read();
    }

    /// <summary>Draws a frame, with a caption if one is given, and saves it as name.png in the folder.</summary>
    public PixelCanvas Save(string name, bool pointer = true, string? caption = null)
    {
        Directory.CreateDirectory(folder);
        PixelCanvas picture = Draw(pointer, caption);
        Png.Write(Path.Combine(folder, name + ".png"), picture);
        Saved.Add(name);
        return picture;
    }

    public void Dispose()
    {
        world.Dispose();
        canvas.Dispose();
    }
}
