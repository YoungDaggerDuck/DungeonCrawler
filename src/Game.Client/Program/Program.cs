// Where the game starts: it reads the command line and opens the window (App.cs).
//
// FNA picks the graphics driver. If none starts, the process starts itself again once with
// FNA3D_FORCE_DRIVER=OpenGL (engine guide §3), unless OpenGL was the one asked for, and ends as that run ends.
// It does so before the world is opened, or after letting go of it, so that the run started again can open it.
// Anything else that stops the game before its first frame is not the driver's doing: it is said as it is.

using System.Diagnostics;
using Microsoft.Xna.Framework;

namespace Game.Client;

public static class Program
{
    const string ForceDriver = "FNA3D_FORCE_DRIVER";

    [STAThread]
    public static int Main(string[] args)
    {
        Options options;
        try
        {
            options = Options.Parse(args);
        }
        catch (OptionsException e)
        {
            Console.Error.WriteLine(e.Message);
            Console.Error.WriteLine(Options.Usage);
            return 2;
        }

        if (options.Help)
        {
            Console.WriteLine(Options.Usage);
            return 0;
        }
        if (options.Overview != null) return PaintOverview(options.Overview, options.Seed ?? 1);

        Environment.SetEnvironmentVariable("FNA_GRAPHICS_ENABLE_HIGHDPI", "1");
        // Keys go by their place on the keyboard, not by what a layout prints on them (engine guide §9).
        Environment.SetEnvironmentVariable("FNA_KEYBOARD_USE_SCANCODES", "1");

        // FNA reports a missing driver as a logged error while the window is made, in App's base constructor,
        // and then throws from inside native code, which ends the process on Linux and macOS before anything
        // can catch it. So the log is watched, and on that error the game starts again from there, at once:
        // App has not yet opened the world, so the run started again can. FNA logs before anyone has set its
        // hook, so the hook it had may be none.
        Action<string>? logError = FNALoggerEXT.LogError;
        FNALoggerEXT.LogError = message =>
        {
            if (logError != null) logError(message);
            else Console.Error.WriteLine(message);
            if (message.Contains("No supported FNA3D driver", StringComparison.Ordinal)) Environment.Exit(NoDriver(args, message));
        };

        App? app = null;
        try
        {
            using (app = new App(options)) app.Run();
            return app.ExitCode;
        }
        catch (Exception e) when (app is not { Started: true })
        {
            // Nothing has been drawn yet. A window or graphics device that could not be made is the driver's
            // doing (FNA says so with NoSuitableGraphicsDeviceException), and worth a start with OpenGL; anything
            // else (a missing font, say) is not, and is said as it is. App has let go of its world as it was
            // disposed.
            Exception cause = e;
            bool driver = e is Microsoft.Xna.Framework.Graphics.NoSuitableGraphicsDeviceException;
            while (cause.InnerException != null)
            {
                cause = cause.InnerException;
                driver |= cause is Microsoft.Xna.Framework.Graphics.NoSuitableGraphicsDeviceException;
            }
            if (driver) return NoDriver(args, cause.Message);
            Console.Error.WriteLine($"The game could not start: {cause.Message}");
            return 1;
        }
    }

    // No graphics driver started: the game starts again once with OpenGL, unless that is what was asked for,
    // and gives back what that run gives back.
    static int NoDriver(string[] args, string why)
    {
        if (!string.Equals(Environment.GetEnvironmentVariable(ForceDriver), "OpenGL", StringComparison.OrdinalIgnoreCase))
        {
            Console.Error.WriteLine($"The graphics driver did not start ({why}). Trying once more with OpenGL.");
            return RestartWithOpenGl(args);
        }
        Console.Error.WriteLine($"The window could not be opened: {why}");
        return 1;
    }

    // --overview: paints the whole first area of a seed to a picture, with no window.
    static int PaintOverview(string path, int seed)
    {
        try
        {
            // The whole first area of the seed's world: every chunk the plan's disc touches, in full light.
            var plan = new Gen.Plan(seed);
            var world = new Worlds.World(seed);
            int chunks = (Gen.Plan.Radius + Worlds.Chunk.Size - 1) / Worlds.Chunk.Size + 1;
            for (int cy = -chunks; cy < chunks; cy++)
                for (int cx = -chunks; cx < chunks; cx++)
                    world.AddChunk(Gen.ChunkGen.Make(plan, cx, cy));
            int tiles = chunks * Worlds.Chunk.Size;
            Engine.Graphics.PixelCanvas picture = Rendering.Overview.Paint(world, new Art.ArtLibrary(), -tiles, -tiles, tiles * 2, tiles * 2);
            Engine.Graphics.Png.Write(path, picture);
            return 0;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Console.Error.WriteLine($"The overview could not be saved to '{path}': {e.Message}");
            return 1;
        }
    }

    static int RestartWithOpenGl(string[] args)
    {
        string? self = Environment.ProcessPath;
        if (self == null) return 1;

        var start = new ProcessStartInfo(self) { UseShellExecute = false };
        // Started as "dotnet sandbox.dll", the process is dotnet and the game is its first argument.
        if (Path.GetFileNameWithoutExtension(self).Equals("dotnet", StringComparison.OrdinalIgnoreCase))
            start.ArgumentList.Add(Environment.GetCommandLineArgs()[0]);
        foreach (string a in args) start.ArgumentList.Add(a);
        start.Environment[ForceDriver] = "OpenGL";

        using Process? child = Process.Start(start);
        if (child == null) return 1;
        child.WaitForExit();
        return child.ExitCode;
    }
}
