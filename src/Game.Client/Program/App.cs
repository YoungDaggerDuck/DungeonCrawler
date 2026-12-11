// The window and its frame. Program.cs starts it.
//
// A frame is the engine guide's (§7): read the hardware; let the interface act first, then turn what is left
// into the player's intents; step the session in fixed ticks; draw everything that moves between its last two
// ticks. The world is still the small hand-made cave (DemoWorld.cs) until a seed makes one (milestone 7).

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
    readonly Camera camera = new();
    readonly InputState input = new();
    readonly Controls controls = new();
    readonly Ticker ticker = new();
    readonly GameSession session;
    readonly Scene scene;
    Renderer2D? renderer;
    WorldRenderer? worldRenderer;
    HotbarView? hotbar;
    readonly HealthView health = new();
    Font? font;
    View view;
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

        session = NewSession(options.Seed ?? 1);
        scene = new Scene(art);
        camera.SnapTo(session.Player.Body.X, session.Player.Body.Y);
        view = camera.Frame(1280, 720);
    }

    /// <summary>A session in the demo world, with what the player starts out carrying.</summary>
    public static GameSession NewSession(int seed)
    {
        (World world, double startX, double startY) = DemoWorld.Make();
        var session = new GameSession(world, new Engine.Mulberry32(seed), startX, startY);
        session.Player.Hotbar.Add(Items.WoodPick, 1);
        session.Player.Hotbar.Add(Items.Torch, 8);
        session.Player.Hotbar.Add(Items.WoodSword, 1);
        session.Player.Hotbar.Add(Items.WoodBow, 1);
        foreach ((int x, int y) in DemoWorld.Map.Marks('m'))
            session.Mobs.Spawn(Creatures.Mossback, (x + 0.5) * World.TS, (y + 0.5) * World.TS);
        return session;
    }

    protected override void Update(GameTime gameTime)
    {
        double frameTime = gameTime.ElapsedGameTime.TotalSeconds;
        input.Read(IsActive);
        if (input.Pressed(Keys.Escape)) Exit();

        // The interface acts first: a click on the hotbar holds that slot and does not reach the world.
        HotbarLayout layout = HotbarLayout.For(view.Width, view.Height, view.S);
        bool overInterface = layout.Covers(input.MouseX, input.MouseY);
        if (overInterface && input.Pressed(MouseButton.Left) && layout.SlotAt(input.MouseX, input.MouseY) is >= 0 and var slot)
            session.Input.Slot = slot;
        controls.Frame(input, view, session, overInterface);

        for (int due = ticker.Advance(frameTime); due > 0; due--) session.Step();
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        renderer ??= new Renderer2D(GraphicsDevice);
        worldRenderer ??= new WorldRenderer(session.World, renderer, art);
        font ??= Font.Load(Path.Combine(AppContext.BaseDirectory, "fonts", "Tiny5.ttf"));
        hotbar ??= new HotbarView(art, font);

        scene.Build(session, ticker.Between);

        // The window's size is read every frame: the screen's canvas and the scale follow it. The camera
        // eases after the player as they are drawn, between ticks, so it never steps when they do not.
        GpuCanvas screen = renderer.Screen;
        camera.Follow(scene.PlayerX, scene.PlayerY, gameTime.ElapsedGameTime.TotalSeconds);
        view = camera.Frame(screen.Width, screen.Height);

        renderer.Begin(screen);
        worldRenderer.Draw(view, options.Calm ? 0 : session.Clock, scene.Movers.ToArray(), scene.Lights.ToArray(), scene.Marks.ToArray());
        hotbar.Draw(renderer, HotbarLayout.For(view.Width, view.Height, view.S), session.Player);
        health.Draw(renderer, HealthLayout.For(view.S), session.Player);
        renderer.Present(screen, Palette.Ink);
        framesDrawn++;

        // With time to spare, paint one chunk that is about to come into view (§7).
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
