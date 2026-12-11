// Play, looked at (engine guide §11: "for anything that moves, save frames and look at them in order"). The
// scripted tunnel of PlayTests is played through the real renderer, a frame is taken every quarter of a
// second, and the frames are laid out in order on one sheet.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Rendering;
using Game.Sim;
using Game.Ui;
using Game.Worlds;

namespace Tests.Game;

public static class PlayFilmTests
{
    [GpuTest]
    public static void TheTunnelIsDugAndLitInAFilmOfFrames(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        var scene = new Scene(art);
        var lettering = new Lettering(Tests.Engine.TextTests.Tiny);
        var frames = new List<PixelCanvas>();
        WorldRenderer? worldRenderer = null;
        const int s = 2, wide = 9 * World.TS * s, high = (5 * World.TS + 28) * s;
        int torchLit = 0;

        PlayTests.Tunnel(out Play play, p =>
        {
            worldRenderer ??= new WorldRenderer(p.World, renderer, art);
            if (p.Session.TickNo % 15 != 0) return;
            scene.Build(p.Session, 0);
            var view = new View(wide, high, s, 0, -4 * s);
            using var canvas = new GpuCanvas(renderer, wide, high, depth: true);
            renderer.Begin(canvas);
            worldRenderer.Draw(view, p.Session.Clock, scene.Movers.ToArray(), scene.Lights.ToArray(), scene.Marks.ToArray());
            HotbarView.Draw(renderer, lettering, art, Layout.For(wide, high), p.Player.Bag, p.Player.Slot, Spot.World, "", 0);
            renderer.End();
            frames.Add(canvas.Read());
            if (worldRenderer.Light.FloorOf(6, 2).R > 0.5f) torchLit++;
        });
        worldRenderer?.Dispose();

        Check.That(frames.Count >= 12, $"The run is long enough to look at ({frames.Count} frames).");
        Check.That(torchLit > 0, "By the end the torch set in the tunnel lights the floor beside it.");

        // The frames in order, six to a row.
        const int perRow = 6, gap = 4;
        int rows = (frames.Count + perRow - 1) / perRow;
        var sheet = new PixelCanvas(perRow * (wide + gap) + gap, rows * (high + gap) + gap);
        sheet.Fill(Rgba.Hex("#2a2438"));
        for (int i = 0; i < frames.Count; i++)
            sheet.DrawImage(frames[i], gap + i % perRow * (wide + gap), gap + i / perRow * (high + gap));
        Repo.SaveShot("play/tunnel-film.png", sheet);
        Repo.SaveShot("play/tunnel-last.png", Pixels.Enlarged(frames[^1], 2));
    }
}
