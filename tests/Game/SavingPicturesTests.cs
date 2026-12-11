// Saving, as it looks (engine guide §11: tests play the game, and their pictures are looked at). The same
// place before the window closes and after the game is opened again is the same picture, pixel for pixel; a
// tunnel dug before walking far away is still there on coming back, and a renderer that followed the chunks
// going and coming draws what one made fresh draws (§5.8); a save that could not be read is said on screen.
// The pictures go to build/shots/saving/ and, for the pull request, to docs/shots/saving/.

using Engine;
using Engine.Graphics;
using Engine.Platform;
using Engine.Testing;
using Game.Art;
using Game.Client;
using Game.Content;
using Game.Rendering;
using Game.Saves;
using Game.Sim;
using Game.Ui;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class SavingPicturesTests
{
    const int TS = World.TS, Width = 640, Height = 360;

    // One frame of the window over a session, as the game opened on it would draw it first: the camera on the
    // player, everything where it is now, and the interface over the world.
    sealed class Window(Renderer2D renderer, ArtLibrary art) : IDisposable
    {
        readonly HotbarView hotbar = new(art, Tests.Engine.TextTests.Tiny);
        readonly HealthView health = new();
        readonly NoticeView notices = new(Tests.Engine.TextTests.Tiny);
        WorldRenderer? worldRenderer;
        World? drawn;

        public PixelCanvas Draw(GameSession session, Notices? said = null)
        {
            if (drawn != session.World)
            {
                worldRenderer?.Dispose();
                worldRenderer = new WorldRenderer(session.World, renderer, art);
                drawn = session.World;
            }
            var playing = new Playing(session, art, Width, Height);
            playing.Scene.Build(session, 1);
            View view = playing.View;
            using var canvas = new GpuCanvas(renderer, Width, Height, depth: true);
            renderer.Begin(canvas);
            worldRenderer!.Draw(view, session.Clock, playing.Scene.Movers.ToArray(), playing.Scene.Lights.ToArray(), playing.Scene.Marks.ToArray());
            hotbar.Draw(renderer, HotbarLayout.For(view.Width, view.Height, view.S), session.Player);
            health.Draw(renderer, HealthLayout.For(view.S), session.Player);
            if (said != null) notices.Draw(renderer, NoticeLayout.For(view.Width, view.Height, view.S), said);
            renderer.End();
            return canvas.Read();
        }

        public void Dispose() => worldRenderer?.Dispose();
    }

    static Options With(TempFolder temp) => Options.Parse(["--data", temp.Folder]);

    [GpuTest]
    public static void TheSamePlaceBeforeClosingAndAfterOpeningAgainIsTheSamePicture(Renderer2D renderer)
    {
        using var temp = new TempFolder("pictures");
        var art = new ArtLibrary();
        using var window = new Window(renderer, art);
        (GameSession session, Saving? saving, _) = App.Open(With(temp), new List<string>(), () => 1);

        // Play: walk to the earth in the hall, dig it, set a torch where it was, and stand still a moment.
        var hands = new Hands(session, art, saving);
        (int ex, int ey) = Earth(session.World);
        Check.That(hands.WalkTo(ex - 1.5, ey + 0.5), "The player walks over to the earth.");
        hands.Tap(Keys.D1).PointAtTile(ex, ey).Button().Until(() => !session.World.IsWall(ex, ey), 4);
        hands.Button(false).For(0.6);
        hands.Tap(Keys.D2).PointAtTile(ex, ey).Click().For(1);
        Check.Equal(Tiles.Torch, session.World.GetTile(TileLayer.Object, ex, ey), "A torch stands where the earth was dug.");

        Check.That(hands.Playing.Close() is { Done: true }, "The window closes, and the world is saved.");
        (GameSession again, Saving? reopened, _) = App.Open(With(temp), new List<string>(), () => 1);
        Check.Equal(session.Hash(), again.Hash(), "Opened again, it is the world that was closed.");
        // The tile aimed at is the hands' and is marked after a tick: both are given the same aim for one.
        foreach (GameSession s in new[] { session, again })
        {
            s.Input = new PlayerInput { AimX = (ex + 0.5) * TS, AimY = (ey + 0.5) * TS };
            s.Step();
        }
        PixelCanvas before = window.Draw(session);
        PixelCanvas after = window.Draw(again);
        Repo.SaveShot("saving/closed-and-opened-again.png", Pixels.Column(4, before, after));
        Pixels.Same(before, after, "Opened again, the game shows the very picture it showed as it closed: the dug earth, the torch and its light, the player, the creatures, the hotbar.");
        reopened!.Dispose();
    }

    // The earth that stands in the hall of the start room, with the floor open west, north and south of it:
    // not the earth of the room's own walls.
    static (int X, int Y) Earth(World world)
    {
        ushort earth = Tiles.Named("earth-wall")!.Id;
        for (int r = 1; r < 9; r++)
            for (int dy = -r; dy <= r; dy++)
                for (int dx = -r; dx <= r; dx++)
                    if (Math.Max(Math.Abs(dx), Math.Abs(dy)) == r && world.GetTile(TileLayer.Wall, dx, dy) == earth &&
                        world.IsOpen(dx - 1, dy) && world.IsOpen(dx, dy - 1) && world.IsOpen(dx, dy + 1)) return (dx, dy);
        throw new InvalidOperationException("There is earth in the hall of the start room.");
    }

    [GpuTest]
    public static void ATunnelDugIsStillThereAfterWalkingFarAndBack(Renderer2D renderer)
    {
        using var temp = new TempFolder("pictures");
        var art = new ArtLibrary();
        using var window = new Window(renderer, art);
        var storage = new Storage(temp.Folder);
        using OpenedWorld opened = SavedGame.Begin(storage, 1, "w");
        GameSession s = opened.Session;
        // Seen by a renderer from the start, which follows every chunk as it goes and comes back.
        using var kept = new WorldRenderer(s.World, renderer, art);
        var view = new View(Width, Height, 2, -Width / 2 + TS, -Height / 2 + TS);
        Render(renderer, kept, view);

        // The earth in the hall, two tiles of it, dug through, with a torch where the first stood.
        (int x, int y) = Earth(s.World);
        s.Player.StandAt((x - 2 + 0.5) * TS, (y + 0.5) * TS);
        s.Step();
        PixelCanvas untouched = window.Draw(s);
        var dug = new List<(int, int)>();
        for (int i = 0; s.World.IsWall(x + i, y); i++)
        {
            s.World.SetTile(TileLayer.Wall, x + i, y, Tiles.None);
            dug.Add((x + i, y));
        }
        Check.Equal(2, dug.Count, "The earth in the hall is two tiles across, and both are dug.");
        s.World.SetTile(TileLayer.Object, x, y, Tiles.Torch);
        s.Step();
        PixelCanvas leaving = window.Draw(s);
        PixelCanvas worldLeaving = Render(renderer, kept, view);

        // Fourteen chunks east and back, a step a tick, saving every four seconds, as the window draws.
        void Walk(double toX, double toY)
        {
            double x0 = s.Player.Body.X, y0 = s.Player.Body.Y, far = Math.Sqrt((toX - x0) * (toX - x0) + (toY - y0) * (toY - y0));
            int steps = (int)Math.Ceiling(far / 6);
            for (int i = 1; i <= steps; i++)
            {
                s.Player.StandAt(x0 + (toX - x0) * i / steps, y0 + (toY - y0) * i / steps);
                s.Input = default;
                s.Step();
                if (i % 240 == 0)
                {
                    // Four seconds of play are far more than a save takes; the test plays faster than that.
                    while (opened.Saving.Busy) Thread.Sleep(1);
                    opened.Saving.Begin();
                }
                opened.Saving.Poll();
                if (i % 20 == 0) Render(renderer, kept, new View(Width, Height, 2, (int)(s.Player.Body.X * 2) - Width / 2, (int)(s.Player.Body.Y * 2) - Height / 2));
            }
        }
        Walk(14 * Chunk.Size * TS, (y + 0.5) * TS);
        Check.That(s.World.GetChunk(0, 0) == null, "Far away, the start room has been put away.");
        Check.That(opened.Saving.SaveNow().Done, "And saved.");
        Walk((x - 2 + 0.5) * TS, (y + 0.5) * TS);
        for (int i = 0; i < 90; i++) s.Step();

        foreach (var (tx, ty) in dug) Check.That(!s.World.IsWall(tx, ty), $"The tunnel at ({tx}, {ty}) is still dug.");
        Check.Equal(Tiles.Torch, s.World.GetTile(TileLayer.Object, x, y), "And its torch still stands.");
        PixelCanvas back = window.Draw(s);
        Repo.SaveShot("saving/tunnel-far-and-back.png", Pixels.Column(4, untouched, leaving, back));
        Pixels.Same(worldLeaving, Render(renderer, kept, view),
            "Back home, the world is drawn as it was on leaving: the earth dug, the torch and its light, every wall and floor.");

        using var fresh = new WorldRenderer(s.World, renderer, art);
        Pixels.Same(Render(renderer, fresh, view), Render(renderer, kept, view),
            "A renderer that followed the start room being put away and brought back draws what one made fresh draws.");
        Check.That(opened.Saving.SaveNow().Done, "The world is saved as the test ends, with no save left running.");
    }

    static PixelCanvas Render(Renderer2D renderer, WorldRenderer worldRenderer, in View view)
    {
        using var canvas = new GpuCanvas(renderer, view.Width, view.Height, depth: true);
        renderer.Begin(canvas);
        worldRenderer.Draw(view, 0, default);
        renderer.End();
        return canvas.Read();
    }

    [GpuTest]
    public static void AWorldThatCouldNotBeReadIsSaidOnScreen(Renderer2D renderer)
    {
        using var temp = new TempFolder("pictures");
        var art = new ArtLibrary();
        using var window = new Window(renderer, art);
        (_, Saving? first, _) = App.Open(With(temp), new List<string>(), () => 1);
        string file = Path.Combine(first!.Folder, SavedGame.WorldFile);
        first.Dispose();
        File.WriteAllText(file, "torn");
        File.WriteAllText(file + Storage.Backup, "torn too");

        var told = new List<string>();
        (GameSession session, Saving? second, _) = App.Open(With(temp), told, () => 1);
        second!.Dispose();
        var notices = new Notices();
        foreach (string notice in told) notices.Add(notice);
        Check.Equal(1, notices.Count, "There is one thing to tell.");
        PixelCanvas frame = window.Draw(session, notices);
        Repo.SaveShot("saving/notice-unreadable.png", frame);

        // The notice is light text near the top of the window, where nothing of the interface is otherwise.
        int bright = 0;
        for (int py = 0; py < Height / 3; py++)
            for (int px = Width / 6; px < Width * 5 / 6; px++)
                if (frame.GetPixel(px, py) is { R: > 200, G: > 190, B: > 160 }) bright++;
        Check.That(bright > 200, $"The notice is drawn at the top of the window ({bright} light pixels of text).");
    }
}
