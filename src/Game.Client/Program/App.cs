// The window and its frame. Program.cs starts it.
//
// What is played is a Playing (Playing.cs): the session, the controls, the ticks and the camera, with no
// window. This adds the window: it reads the hardware, and it draws. The world is made chunk by chunk as the
// player comes near. With --seed it is that seed's world, fresh and never saved (Game.Sim's NewGame);
// without, it is the world played last, from the data folder, or a new one there (Game.Saves' SavedGame),
// saved as it is played and once more as the window closes.

using System.Security.Cryptography;
using Engine.Graphics;
using Engine.Input;
using Engine.Platform;
using Engine.Text;
using Game.Art;
using Game.Content;
using Game.Input;
using Game.Rendering;
using Game.Saves;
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
    readonly bool calm;
    Font? font;
    NoticeView? notices;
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

        var told = new List<string>();
        var details = new List<string>();
        (GameSession session, Saving? saving, calm) = Open(options, told, details: details);
        try
        {
            playing = new Playing(session, art, 1280, 720, saving);
        }
        catch
        {
            saving?.Dispose();
            throw;
        }
        foreach (string notice in told) playing.Notices.Add(notice);
        // Every notice goes to the console too: alone, or with the reasons the files gave where there are some.
        foreach (string notice in told)
            if (!details.Any(d => d.StartsWith(notice, StringComparison.Ordinal))) Console.Error.WriteLine(notice);
        foreach (string detail in details) Console.Error.WriteLine(detail);
    }

    /// <summary>
    /// The world to play: with --seed, that seed's, never saved; without, the one played last in the data
    /// folder (--data, or the player's own), or a new one there, of a seed of its own (newSeed, if given:
    /// tests give one, so that they play the same world every time). And whether the screen is to be calm.
    /// A world that cannot be opened now (another window has it, the data folder cannot be written or read
    /// just now) is left as it is, with the settings: this window plays a new world, never saved, and says so.
    /// </summary>
    public static (GameSession Session, Saving? Saving, bool Calm) Open(Options options, ICollection<string> told, Func<int>? newSeed = null, ICollection<string>? details = null)
    {
        var storage = new Storage(options.DataFolder ?? Storage.DataFolderFor(Name));
        // A fresh seed writes nothing, so the settings are only looked at: a calm screen kept in them is calm.
        if (options.Seed is { } seed) return (NewGame.Start(seed), null, options.Calm || Settings.Peek(storage).Calm);
        Settings settings = Settings.Load(storage, told, details);
        OpenedWorld opened;
        try
        {
            opened = SavedGame.Continue(storage, settings.LastWorld, (newSeed ?? NewSeed)());
        }
        catch (WorldUnavailableException e)
        {
            // Another window has the world open, or its folder cannot be written or read just now: this window
            // touches none of it, leaves the settings as they are, and plays a world never saved.
            told.Add(e.Message);
            if (e.Reason != null) details?.Add($"{e.Message} ({e.Reason})");
            return (NewGame.Start((newSeed ?? NewSeed)()), null, options.Calm || settings.Calm);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // The data folder itself cannot be used (a file where a folder should be, no permission): the same.
            const string sentence = "The data folder cannot be used, so this window plays a new world that will not be saved.";
            told.Add(sentence);
            details?.Add($"{sentence} ({e.Message})");
            return (NewGame.Start((newSeed ?? NewSeed)()), null, options.Calm || settings.Calm);
        }
        foreach (string notice in opened.Notices) told.Add(notice);
        foreach (string detail in opened.Details) details?.Add(detail);
        if (settings.LastWorld != opened.Name) (settings with { LastWorld = opened.Name }).Save(storage, told, details);
        return (opened.Session, opened.Saving, options.Calm || settings.Calm);
    }

    /// <summary>A seed for a new world: any, so that each new world is another.</summary>
    public static int NewSeed() => RandomNumberGenerator.GetInt32(1, int.MaxValue);

    protected override void Update(GameTime gameTime)
    {
        input.Read(IsActive);
        if (input.Pressed(Keys.Escape)) Exit();
        playing.Update(input, gameTime.ElapsedGameTime.TotalSeconds);
        foreach (string detail in playing.Details) Console.Error.WriteLine(detail);
        playing.Details.Clear();
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GameSession session = playing.Session;
        renderer ??= new Renderer2D(GraphicsDevice);
        worldRenderer ??= new WorldRenderer(session.World, renderer, art);
        font ??= Font.Load(Path.Combine(AppContext.BaseDirectory, "fonts", "Tiny5.ttf"));
        hotbar ??= new HotbarView(art, font);
        notices ??= new NoticeView(font);

        GpuCanvas screen = renderer.Screen;
        playing.Compose(screen.Width, screen.Height, gameTime.ElapsedGameTime.TotalSeconds);
        View view = playing.View;
        Scene scene = playing.Scene;

        renderer.Begin(screen);
        worldRenderer.Draw(view, calm ? 0 : session.Clock, scene.Movers.ToArray(), scene.Lights.ToArray(), scene.Marks.ToArray());
        hotbar.Draw(renderer, HotbarLayout.For(view.Width, view.Height, view.S), session.Player);
        health.Draw(renderer, HealthLayout.For(view.S), session.Player);
        notices.Draw(renderer, NoticeLayout.For(view.Width, view.Height, view.S), playing.Notices);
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

    // Closing the window, by its button or by Escape: the world is saved once more, and waited for.
    protected override void OnExiting(object sender, EventArgs args)
    {
        if (playing.Close() is { Done: false } failed)
        {
            Console.Error.WriteLine($"The world could not be saved as the game closed: {failed.Problem}");
            ExitCode = ExitCode == 0 ? 1 : ExitCode;
        }
        foreach (string detail in playing.Details) Console.Error.WriteLine(detail);
        base.OnExiting(sender, args);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            // A window that closes without having run (its driver did not start) lets go of its world unsaved,
            // so that the game started again can open it. One that ran has saved on closing and let go already.
            playing.Saving?.Dispose();
            worldRenderer?.Dispose();
            renderer?.Dispose();
            font?.Dispose();
        }
        base.Dispose(disposing);
    }
}
