// The window and its frame. Program.cs starts it.
//
// For now the frame is a small hand-made cave (DemoWorld.cs), lit by its torches, with a figure standing in
// it, seen by a camera that does not move. The session, input and the interface are added here as their
// milestones arrive.

using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Rendering;
using Game.Worlds;
using Microsoft.Xna.Framework;

namespace Game.Client;

public sealed class App : Microsoft.Xna.Framework.Game
{
    /// <summary>Until the game has a name, its window and its data folder are called this.</summary>
    public const string Name = "sandbox";

    readonly Options options;
    readonly ArtLibrary art = new();
    readonly Camera camera = new();
    readonly World world;
    readonly double startX, startY;
    Renderer2D? renderer;
    WorldRenderer? worldRenderer;
    double clock;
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

        (world, startX, startY) = DemoWorld.Make();
        camera.SnapTo(startX, startY);
    }

    protected override void Update(GameTime gameTime)
    {
        clock += gameTime.ElapsedGameTime.TotalSeconds;
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        renderer ??= new Renderer2D(GraphicsDevice);
        worldRenderer ??= new WorldRenderer(world, renderer, art);

        // The window's size is read every frame: the screen's canvas and the scale follow it.
        GpuCanvas screen = renderer.Screen;
        View view = camera.Frame(screen.Width, screen.Height);
        Mover figure = new()
        {
            Picture = art.Figure(FigureLook.Player, Facing.Front), OriginX = FigureArt.FeetX, OriginY = FigureArt.FeetY,
            X = startX, Y = startY, Order = 4, ShadowWidth = 10,
        };

        // The player always carries a small light, so the dark is never total where they stand.
        MovingLight carried = new()
        {
            X = startX, Y = startY, Reach = LightKind.Carried.Reach, Colour = LightKind.Carried.Colour, Strength = 1,
        };

        renderer.Begin(screen);
        worldRenderer.Draw(view, options.Calm ? 0 : clock, [figure], [carried]);
        renderer.Present(screen, Palette.Ink);
        framesDrawn++;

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
        }
        base.Dispose(disposing);
    }
}
