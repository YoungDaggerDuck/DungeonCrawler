// The window and its frame. For now the frame is an empty screen in the ink colour; the world, the light and
// the interface are drawn here as their milestones arrive. Program.cs starts it.

using Engine.Graphics;
using Microsoft.Xna.Framework;

namespace Game.Client;

public sealed class App : Microsoft.Xna.Framework.Game
{
    /// <summary>Until the game has a name, its window and its data folder are called this.</summary>
    public const string Name = "sandbox";

    /// <summary>The darkest colour of the palette: the colour of a place no light reaches.</summary>
    public static readonly Rgba Ink = Rgba.Hex("#1a1320");

    readonly Options options;
    Renderer2D? renderer;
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
    }

    protected override void Draw(GameTime gameTime)
    {
        renderer ??= new Renderer2D(GraphicsDevice);
        GpuCanvas screen = renderer.Screen;
        renderer.Begin(screen);
        renderer.Present(screen, Ink);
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
}
