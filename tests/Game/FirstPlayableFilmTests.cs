// The first playable, looked at (engine guide §11: "open them: a test that passes can still look wrong").
// The script of FirstPlayableTests is played once more through the real renderer, with the interface, and a
// frame of the whole window is taken at each moment it names. On the walk out into the cave every frame is
// drawn, as the window draws it, to show that walking far makes and paints the world without a hitch
// (§13 step 7): no frame of it paints more than the one strip it paints ahead.

using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Rendering;
using Game.Sim;
using Game.Ui;
using Game.Worlds;

namespace Tests.Game;

public static class FirstPlayableFilmTests
{
    [GpuTest]
    public static void TheFirstPlayableIsPlayedInAFilmOfFrames(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        var hotbar = new HotbarView(art, Tests.Engine.TextTests.Tiny);
        var health = new HealthView();
        var frames = new List<(string Name, PixelCanvas Picture)>();
        WorldRenderer? worldRenderer = null;
        using var canvas = new GpuCanvas(renderer, Hands.Width, Hands.Height, depth: true);

        // One frame of the window: the world, then the interface over it.
        void Draw(Hands h)
        {
            worldRenderer ??= new WorldRenderer(h.World, renderer, art);
            View view = h.View;
            Scene scene = h.Playing.Scene;
            renderer.Begin(canvas);
            worldRenderer.Draw(view, h.Session.Clock, scene.Movers.ToArray(), scene.Lights.ToArray(), scene.Marks.ToArray());
            hotbar.Draw(renderer, HotbarLayout.For(view.Width, view.Height, view.S), h.Player);
            health.Draw(renderer, HealthLayout.For(view.S), h.Player);
            renderer.End();
            worldRenderer.PaintAhead(view, h.Player.Body.VX, h.Player.Body.VY);
        }

        bool walkingOut = false;
        int walked = 0, mostTiles = 0, mostStamps = 0, mostKept = 0;
        (int Dark, int Lit)? byTheTorch = null;

        Hands hands = FirstPlayableTests.Play((h, name) =>
        {
            Draw(h);
            frames.Add((name, canvas.Read()));
            if (name.StartsWith("a torch", StringComparison.Ordinal))
                byTheTorch = (worldRenderer!.Light.FloorAt(15.5, -3.5).R, worldRenderer.Light.FloorAt(12.5, -3.5).R);
            // From the last thing done in the start room to the first creature of the cave, every frame is drawn.
            if (name == "what it left") walkingOut = true;
            if (name == "a creature of the cave") walkingOut = false;
        }, art, h =>
        {
            if (!walkingOut) return;
            Draw(h);
            // The first frame drawn after a while away paints whatever came into view meanwhile.
            if (walked++ == 0) return;
            mostTiles = Math.Max(mostTiles, worldRenderer!.TilesPainted);
            mostStamps = Math.Max(mostStamps, worldRenderer.StampsMade);
            mostKept = Math.Max(mostKept, worldRenderer.ChunksKept);
        });
        worldRenderer?.Dispose();

        Check.That(frames.Count >= 16, $"The script named its moments, and a frame was taken of each ({frames.Count}).");
        Check.That(byTheTorch is { Dark: < 40, Lit: > 200 }, $"As drawn, the floor behind the wall is dark and the floor by the new torch is bright (of 255: {byTheTorch}).");
        Check.That(walked > 300, $"The walk out into the cave was drawn frame by frame ({walked} frames).");
        Check.That(hands.Session.Generation.Made > 60, "The cave was made as the player walked.");
        Check.That(mostTiles <= WorldRenderer.AheadRows * Chunk.Size,
            $"Walking, no frame painted more than the one strip it paints ahead ({WorldRenderer.AheadRows * Chunk.Size} tiles), but one painted {mostTiles}.");
        Check.That(mostStamps <= 3, $"No frame worked out more than a few light stamps: the player's own, and a torch or two coming into reach (the most was {mostStamps}).");
        Check.That(mostKept <= 60, $"Only the chunks near the view were kept ({mostKept}).");

        // Each moment as the window showed it, and all of them in order on one sheet at half size.
        const int perRow = 4, gap = 6, wide = Hands.Width / 2, high = Hands.Height / 2;
        int rows = (frames.Count + perRow - 1) / perRow;
        var sheet = new PixelCanvas(perRow * (wide + gap) + gap, rows * (high + gap) + gap);
        sheet.Fill(Rgba.Hex("#2a2438"));
        for (int i = 0; i < frames.Count; i++)
        {
            string file = $"{i + 1:00}-{frames[i].Name.Replace(' ', '-').Replace(",", "")}.png";
            Repo.SaveShot("first-playable/" + file, frames[i].Picture);
            sheet.Smooth = true;
            sheet.DrawImage(frames[i].Picture, gap + i % perRow * (wide + gap), gap + i / perRow * (high + gap), wide, high);
        }
        Repo.SaveShot("first-playable/film.png", sheet);
    }
}
