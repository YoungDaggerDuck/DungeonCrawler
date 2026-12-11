// Runs the GPU tests of a test run in one small real window. It is the other half of the runner in
// Engine.Core's TestRun.cs, which cannot open a window itself. On Linux the tests' script starts this under
// xvfb with OpenGL, so no screen or graphics card is needed.

using Engine.Graphics;
using Microsoft.Xna.Framework;

namespace Engine.Testing;

public static class GpuTestHost
{
    public const int Width = 640;
    public const int Height = 360;

    /// <summary>Opens the window, gives every GPU test the renderer, and closes the window.</summary>
    public static void Run(TestRun run)
    {
        if (run.Gpu.Count == 0) return;
        if (run.ListOnly)
        {
            foreach (TestCase test in run.Gpu) run.RunOne(test, null);
            return;
        }

        try
        {
            using var window = new HostWindow(run);
            window.Run();
            if (!window.Ran) run.Fail("The window for GPU tests closed before the tests had run.");
        }
        catch (Exception e)
        {
            run.Fail($"The window for GPU tests could not be opened: {e}");
        }
    }

    sealed class HostWindow : Microsoft.Xna.Framework.Game
    {
        readonly TestRun run;
        public bool Ran { get; private set; }

        public HostWindow(TestRun run)
        {
            this.run = run;
            _ = new GraphicsDeviceManager(this)
            {
                PreferredBackBufferWidth = Width,
                PreferredBackBufferHeight = Height,
                SynchronizeWithVerticalRetrace = false,
            };
            IsFixedTimeStep = false;
            Window.Title = "tests";
        }

        protected override void Draw(GameTime gameTime)
        {
            if (Ran) return;
            Ran = true;
            var renderer = new Renderer2D(GraphicsDevice);
            foreach (TestCase test in run.Gpu)
            {
                run.RunOne(test, renderer);
                renderer.End(); // a test that failed half way through a frame must not trip the next one
            }
            Exit();
        }
    }
}
