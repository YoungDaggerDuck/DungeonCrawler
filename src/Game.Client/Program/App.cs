// The window and its frame. Program.cs starts it.
//
// What is shown is a Running (Running.cs): the title menu, or a world being played (Playing.cs: the session,
// the controls, the ticks and the camera), with no window. This adds the window: it reads the hardware, and it
// draws. The world is made chunk by chunk as the player comes near. With --seed it is that seed's world, fresh
// and never saved (Game.Sim's NewGame), played at once; without, the title comes first, and Continue plays the
// world played last, from the data folder, or a new one there (Open: Game.Saves' SavedGame), saved as it is
// played and once more as it is left or the window closes.
//
// The interface (Game.Ui's Interface, in Playing) is drawn over the world. The window does for it what only a
// window can: turns the system's text input on while the chat is typed into, makes a painted pointer the
// system's cursor at the interface's scale, keeps the window no smaller than the interface fits, and
// closes when "Save and quit" is chosen (Running keeps the interface's size and the volumes in the settings). Escape no longer closes the
// window: it pauses (the interface's).

using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Engine.Audio;
using Engine.Graphics;
using Engine.Input;
using Engine.Platform;
using Engine.Text;
using Game.Art;
using Game.Art.Terrain;
using Game.Audio;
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
    readonly Running running;
    readonly Pointer pointer = new();
    readonly Mixer mixer;
    readonly AudioOut sound;
    Renderer2D? renderer;
    WorldRenderer? worldRenderer;
    // The world the world renderer draws: the one played, or the title's; another world gets a new renderer.
    Game.Worlds.World? rendered;
    Font? font;
    Lettering? lettering;
    int framesDrawn, pointerScale;
    bool typing, limited;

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

        // What is met for the first time along the way is made ready beside all else that is done as the window opens (decisions 0174 and 0252); whoever wants some of it before then makes it, or waits for it.
        Rehearsal.Begin(art);

        // Sound plays on SDL's thread from here on; with no device the game is silent, and says why once. The
        // buses begin at the player's volumes. The soundscape chooses takes and strays with a source of its
        // own, seeded anew each time.
        Settings kept = Settings.Peek(SettingsStorage(options));
        mixer = new Mixer(SoundLibrary.Make(), Music.Make(),
            musicVolume: Soundscape.GainOf(kept.MusicVolume), soundVolume: Soundscape.GainOf(kept.SoundVolume));
        sound = AudioOut.Open(mixer);
        var soundscape = new Soundscape(mixer.Bank, sound.Playing ? mixer : null, unchecked((uint)Environment.TickCount64));
        // The one place fresh luck is drawn from the operating system (decision 0064).
        running = new Running(options, art, 1280, 720, Entropy.Fresh, sound: soundscape);

        if (sound.WhyNot is { } why)
        {
            (running.Playing?.Notices ?? running.Notices).Add(why);
            Console.Error.WriteLine(why);
        }
        TellDetails();
    }

    // What the files said in full, for whoever reads the console.
    void TellDetails()
    {
        foreach (string detail in running.Details) Console.Error.WriteLine(detail);
        running.Details.Clear();
        if (running.Playing is not { } playing) return;
        foreach (string detail in playing.Details) Console.Error.WriteLine(detail);
        playing.Details.Clear();
    }

    /// <summary>
    /// The world to play: with --seed, that seed's, never saved; without, the one played last in the data
    /// folder (--data, or the player's own), or a new one there, of a seed of its own (newSeed, if given:
    /// tests give one, so that they play the same world every time). And whether the screen is to be calm.
    /// A world that cannot be opened now (another window has it, the data folder cannot be used or read just
    /// now) is left as it is, with the settings, and WorldUnavailableException says why: the title stays. The world
    /// opened, or begun, has fresh luck stirred in (decision 0064): --stir's number if given, none with --exact, else
    /// 32 bits from `entropy`: the window gives the operating system's (Entropy.Fresh); a test gives one that refuses to be
    /// drawn, and --exact or --stir, so that it plays the same every run. It is never left to a default.
    /// </summary>
    public static (GameSession Session, Saving? Saving, bool Calm) Open(Options options, Func<uint> entropy, ICollection<string> told, Func<int>? newSeed = null,
        ICollection<string>? details = null)
    {
        var storage = new Storage(options.DataFolder ?? Storage.DataFolderFor(Name));
        // A fresh seed writes nothing, so the settings are only looked at: a calm screen kept in them is calm.
        if (options.Seed is { } seed) return (NewGame.Start(seed), null, options.Calm || Settings.Peek(storage).Calm);
        Settings settings = Settings.Load(storage, told, details);
        OpenedWorld opened;
        try
        {
            opened = SavedGame.Continue(storage, settings.LastWorld, (newSeed ?? NewSeed)(), stir: StirFor(options, entropy));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // The data folder itself cannot be used (a file where a folder should be, no permission): like a world
            // that cannot be opened now, nothing is touched, and the settings are left as they are.
            throw new WorldUnavailableException("", "The data folder cannot be used.", e.Message);
        }
        foreach (string notice in opened.Notices) told.Add(notice);
        foreach (string detail in opened.Details) details?.Add(detail);
        if (settings.LastWorld != opened.Name) (settings with { LastWorld = opened.Name }).Save(storage, told, details);
        return (opened.Session, opened.Saving, options.Calm || settings.Calm);
    }

    /// <summary>The stir of fresh luck an opening gets: none with --exact, --stir's number if given, else entropy's (decision 0064).</summary>
    public static uint? StirFor(Options options, Func<uint> entropy) =>
        options.Exact ? null : options.Stir ?? entropy();

    /// <summary>A seed for a new world: any, so that each new world is another.</summary>
    public static int NewSeed() => RandomNumberGenerator.GetInt32(1, int.MaxValue);

    /// <summary>The interface's size kept in the settings; 0 for a world of --seed, which leaves the data folder alone.</summary>
    public static int InterfaceSizeIn(Options options) =>
        options.Seed != null ? 0 : Settings.Load(SettingsStorage(options), new List<string>()).InterfaceSize;

    static Storage SettingsStorage(Options options) => new(options.DataFolder ?? Storage.DataFolderFor(Name));

    protected override void Update(GameTime gameTime)
    {
        double seconds = gameTime.ElapsedGameTime.TotalSeconds;
        if (!limited)
        {
            // Once the window is there: never smaller than the interface fits at a scale of 2.
            WindowLimits.SetLeast(Window.Handle, Layout.LeastWidth, Layout.LeastHeight);
            limited = true;
        }
        input.Read(IsActive, seconds);
        Microsoft.Xna.Framework.Graphics.PresentationParameters screen = GraphicsDevice.PresentationParameters;
        running.Update(input, seconds, screen.BackBufferWidth, screen.BackBufferHeight, Clipboard.Text);
        Interface? ui = running.Playing?.Interface;
        Layout layout = ui?.Layout ?? running.TitleLayout;

        // The system's text input is on only while the chat or a line of the title is typed into, so that keys
        // pressed in play never open a window for typing in another script.
        if (running.Typing != typing)
        {
            typing = running.Typing;
            if (typing) TextInputEXT.StartTextInput();
            else TextInputEXT.StopTextInput();
        }
        if (typing)
        {
            Engine.Rect field = ui != null ? layout.ChatField : layout.TitleRectOf(running.Title.Focus);
            TextInputEXT.SetInputRectangle(new Rectangle((int)field.X, (int)field.Y, (int)field.W, (int)field.H));
        }
        if (layout.Scale != pointerScale)
        {
            pointerScale = layout.Scale;
            pointer.Set(art.Interface(InterfacePicture.Pointer), pointerScale, 0, 0);
        }
        IsMouseVisible = !(ui?.PointerHidden ?? false);
        running.TellSoundStopped(sound.Stopped); // once, if the sound stopped while playing
        if (running.QuitAsked) Exit();

        TellDetails();
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        renderer ??= new Renderer2D(GraphicsDevice);
        font ??= Font.Load(Path.Combine(AppContext.BaseDirectory, "fonts", "Tiny5.ttf"));
        lettering ??= new Lettering(font);
        art.Letters = font;

        GpuCanvas screen = renderer.Screen;
        double seconds = gameTime.ElapsedGameTime.TotalSeconds;
        bool calm = running.Calm;
        if (running.Playing is { } playing)
        {
            GameSession session = playing.Session;
            WorldRenderer world = RendererFor(session.World);
            playing.Compose(screen.Width, screen.Height, seconds);
            View view = playing.View;
            renderer.Begin(screen);
            // The world as the frame shows it, dark past Spawning.Shown tiles from the player (decision 0062).
            playing.DrawWorld(world, calm ? 0 : session.Clock);
            playing.Interface.LayoutFor(screen.Width, screen.Height);
            playing.Interface.Draw(renderer, lettering, art, playing.Notices, view, (input.MouseX, input.MouseY));
            renderer.Present(screen, Palette.Ink);

            // With time to spare, paint a strip of a chunk that is about to come into view (§7).
            if (gameTime.ElapsedGameTime.TotalMilliseconds < 30)
                world.PaintAhead(view, session.Player.Body.VX, session.Player.Body.VY);
        }
        else
        {
            // The title, over the start room of its own world.
            Front front = running.Front!;
            WorldRenderer world = RendererFor(front.Session.World);
            front.Compose(screen.Width, screen.Height, calm ? 0 : seconds);
            Scene scene = front.Scene;
            renderer.Begin(screen);
            world.Draw(front.View, calm ? 0 : front.Clock, CollectionsMarshal.AsSpan(scene.Movers), CollectionsMarshal.AsSpan(scene.Lights), CollectionsMarshal.AsSpan(scene.Marks));
            TitleView.Draw(renderer, lettering, running.TitleLayout, running.Title, running.Notices, front.Clock);
            renderer.Present(screen, Palette.Ink);
        }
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

    // The world renderer for the world drawn this frame: a new one when the world is another than last frame's.
    WorldRenderer RendererFor(Game.Worlds.World world)
    {
        if (worldRenderer == null || rendered != world)
        {
            worldRenderer?.Dispose();
            worldRenderer = new WorldRenderer(world, renderer!, art);
            rendered = world;
        }
        return worldRenderer;
    }

    // Closing the window, by its button or from a menu: a world being played is saved once more, waited for and
    // let go.
    protected override void OnExiting(object sender, EventArgs args)
    {
        if (running.Close() is { Done: false } failed)
        {
            Console.Error.WriteLine($"The world could not be saved as the game closed: {failed.Problem}");
            ExitCode = ExitCode == 0 ? 1 : ExitCode;
        }
        TellDetails();
        base.OnExiting(sender, args);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            pointer.Dispose();
            // The sound fades out over a few hundredths of a second rather than stop dead with the window.
            if (sound.Playing)
            {
                mixer.Post(MixOrder.StopAll(Bus.Sounds));
                mixer.Post(MixOrder.StopAll(Bus.Music));
                Thread.Sleep(60);
            }
            sound.Dispose();
            // A window that closes without having run (its driver did not start) lets go of its world unsaved,
            // so that the game started again can open it. One that ran has saved on closing and let go already.
            running?.Playing?.Saving?.Dispose();
            worldRenderer?.Dispose();
            renderer?.Dispose();
            font?.Dispose();
        }
        base.Dispose(disposing);
    }
}
