// The window and its frame. Program.cs starts it.
//
// What is played is a Playing (Playing.cs): the session, the controls, the ticks and the camera, with no
// window. This adds the window: it reads the hardware, and it draws. The world is the one its seed makes
// (Game.Sim's NewGame), made chunk by chunk as the player comes near.

using Engine.Graphics;
using Engine.Input;
using Engine.Text;
using Game.Art;
using Game.Content;
using Game.Input;
using Game.Rendering;
using Game.Sim;
using Game.Ui;
using Game.Worlds;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Game.Client;

public sealed class App : Microsoft.Xna.Framework.Game
{
    /// <summary>Until the game has a name, its window and its data folder are called this.</summary>
    public const string Name = "sandbox";

    readonly Options options;
    readonly ArtLibrary art = new();
    readonly InputState input = new();
    readonly Playing playing;
    Renderer2D? renderer;
    WorldRenderer? worldRenderer;
    HotbarView? hotbar;
    readonly HealthView health = new();
    Font? font;
    int framesDrawn;

    /// <summary>True once a frame has been drawn: the graphics driver has started.</summary>
    public bool Started => framesDrawn > 0;

    /// <summary>What the process should exit with: 0 unless something failed.</summary>
    public int ExitCode { get; private set; }

    public App(Options options)
    {
        this.options = options;
        _ = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = 1280,
            PreferredBackBufferHeight = 720,
            SynchronizeWithVerticalRetrace = true,
        };
        IsFixedTimeStep = false;
        IsMouseVisible = true;
        Window.AllowUserResizing = true;
        Window.Title = Name;

        playing = new Playing(NewGame.Start(options.Seed ?? 1), art, 1280, 720);
    }

    protected override void Update(GameTime gameTime)
    {
        input.Read(IsActive);
        if (input.Pressed(Keys.Escape)) Exit();
        playing.Update(input, gameTime.ElapsedGameTime.TotalSeconds);
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GameSession session = playing.Session;
        renderer ??= new Renderer2D(GraphicsDevice);
        worldRenderer ??= new WorldRenderer(session.World, renderer, art);
        font ??= Font.Load(Path.Combine(AppContext.BaseDirectory, "fonts", "Tiny5.ttf"));
        hotbar ??= new HotbarView(art, font);

        GpuCanvas screen = renderer.Screen;
        playing.Compose(screen.Width, screen.Height, gameTime.ElapsedGameTime.TotalSeconds);
        View view = playing.View;
        Scene scene = playing.Scene;

        renderer.Begin(screen);
        worldRenderer.Draw(view, options.Calm ? 0 : session.Clock, scene.Movers.ToArray(), scene.Lights.ToArray(), scene.Marks.ToArray());
        hotbar.Draw(renderer, HotbarLayout.For(view.Width, view.Height, view.S), session.Player);
        health.Draw(renderer, HealthLayout.For(view.S), session.Player);
        renderer.Present(screen, Palette.Ink);
        framesDrawn++;

        // With time to spare, paint a strip of a chunk that is about to come into view (§7).
        if (gameTime.ElapsedGameTime.TotalMilliseconds < 30)
            worldRenderer.PaintAhead(view, session.Player.Body.VX, session.Player.Body.VY);

        if (options.Shot != null && framesDrawn >= options.Frames)
        {
            try
            {
                Png.Write(options.Shot, renderer.ReadBackBuffer());
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                Console.Error.WriteLine($"The screenshot could not be saved to '{options.Shot}': {e.Message}");
                ExitCode = 1;
            }
            Exit();
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            worldRenderer?.Dispose();
            renderer?.Dispose();
            font?.Dispose();
        }
        base.Dispose(disposing);
    }
}
