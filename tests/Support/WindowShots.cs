// A window's frames, for tests that play through the window's own frame (Hands.cs) and want pictures of it:
// the world drawn by the real renderer, then the interface over it, the pointer drawn in (the system's cursor is
// not in a picture), saved as PNG files to be looked at. It counts the batches the interface took.
using Engine.Graphics;
using Game.Art;
using Game.Rendering;
using Game.Ui;

namespace Tests;

public sealed class WindowShots(Renderer2D renderer, ArtLibrary art, Hands hands, string folder) : IDisposable
{
    readonly WorldRenderer world = new(hands.World, renderer, art);
    readonly GpuCanvas canvas = new(renderer, hands.Wide, hands.High, depth: true);

    public static readonly Lettering Lettering = new(Tests.Engine.TextTests.Tiny);

    /// <summary>Batches the interface took to draw in the last frame.</summary>
    public int InterfaceBatches { get; private set; }

    /// <summary>The files saved so far, by name.</summary>
    public List<string> Saved { get; } = [];

    public PixelCanvas Draw(bool pointer = true)
    {
        View view = hands.View;
        Scene scene = hands.Playing.Scene;
        renderer.Begin(canvas);
        world.ShownAround = (scene.PlayerX, scene.PlayerY);
        world.Draw(view, hands.Session.Clock, scene.Movers.ToArray(), scene.Lights.ToArray(), scene.Marks.ToArray());
        int before = renderer.Batches;
        hands.Interface.Draw(renderer, Lettering, art, hands.Playing.Notices, view, hands.Mouse, drawPointer: pointer);
        renderer.End();
        InterfaceBatches = renderer.Batches - before;
        return canvas.Read();
    }

    /// <summary>Draws a frame and saves it as name.png in the folder.</summary>
    public PixelCanvas Save(string name, bool pointer = true)
    {
        Directory.CreateDirectory(folder);
        PixelCanvas picture = Draw(pointer);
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
