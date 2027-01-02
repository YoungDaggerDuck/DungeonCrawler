// A game being played, without its window: the session, and what turns a frame's input into its ticks and
// then into where everything is drawn. App.cs owns one and adds the window, the GPU and the drawing. Tests own
// one too and feed it frames of input as plain data (tests/Support/Hands.cs), so that a test plays through
// the very code the window plays through.
//
// A frame is the engine guide's (§7): the interface acts first (Game.Ui's Interface), and what it did not take
// of the input becomes the player's intents; the session steps in fixed ticks, unless the game is paused;
// then everything that moves is placed between its last two ticks, and the camera eases after the player as
// they are drawn, so it never steps when they do not; while a window is open they are eased into the part of
// the window it leaves free, and put there at once on any frame the easing would leave them under it. While
// paused no tick runs, and none is caught up after.
// Time let pass at once (/time pass) runs extra ticks a frame until it is over. The song heard is the felt biome's,
// as the place's name settles on it (decision 0060): changed only after a second in a new biome, so that a border
// walked along never plays two songs in turn.
//
// A world that is saved (Game.Saves) is saved as it is played: every 45 s of play, on Close, and once as the
// game pauses, as soon as a save being written has finished if one is. What the player should be told goes into
// Notices.

using System.Runtime.InteropServices;
using Engine;
using Engine.Input;
using Game.Art;
using Game.Audio;
using Game.Content;
using Game.Input;
using Game.Life;
using Game.Rendering;
using Game.Saves;
using Game.Sim;
using Game.Ui;
using Game.Worlds;

namespace Game.Client;

public sealed class Playing
{
    public GameSession Session { get; }
    public Controls Controls { get; } = new();
    public Camera Camera { get; } = new();
    public Ticker Ticker { get; } = new();
    public Scene Scene { get; }

    /// <summary>What saves the world as it is played; nothing for a world that is never saved.</summary>
    public Saving? Saving { get; }

    /// <summary>What the interface took of the last frame's input: the controls left that alone.</summary>
    public Taken Taken { get; private set; }

    /// <summary>Sentences for the player, shown at the top of the window.</summary>
    public Notices Notices { get; } = new();

    /// <summary>The interface: the heads-up display, the bag, the chat and the pause menu. It acts on input first.</summary>
    public Interface Interface { get; } = new();

    /// <summary>The most ticks a frame runs while time passes at once: ten seconds of the game.</summary>
    public const int MostPassingTicks = 600;

    /// <summary>Every notice again, with the reasons the files gave where there are some: the window writes them to the console.</summary>
    public List<string> Details { get; } = [];

    /// <summary>Where the world lands on the screen: made by the last Compose, read by the next Update for the pointer.</summary>
    public View View { get; private set; }

    /// <summary>What the player hears of this world and its interface; nothing for a game played unheard (most tests).</summary>
    public Soundscape? Sound { get; }

    /// <summary>The meadow's birds round the player (decision 0101): the client's, moved by the game's clock, saved nowhere.</summary>
    public Flock Birds { get; }

    /// <summary>The leaves falling from the birds' trees (decision 0102).</summary>
    public Leaves Leaves { get; }

    /// <summary>The plants that somebody walks through, or strikes (decision 0192).</summary>
    public Rustling Rustling { get; } = new();

    /// <summary>What lives at the shore of itself: its gulls and its crabs (decision 0168).</summary>
    public Gulls Gulls { get; }
    public Crabs Crabs { get; }

    public Playing(GameSession session, ArtLibrary art, int width, int height, Saving? saving = null, Soundscape? sound = null)
    {
        Session = session;
        session.Generation.Plan?.Map.Island?.Foresee();
        Saving = saving;
        Sound = sound;
        Scene = new Scene(art);
        Birds = new Flock(art, unchecked((uint)session.World.Seed));
        Leaves = new Leaves(unchecked((uint)session.World.Seed));
        Gulls = new Gulls(art, unchecked((uint)session.World.Seed));
        Crabs = new Crabs(art, unchecked((uint)session.World.Seed));
        Camera.SnapTo(session.Player.Body.X, session.Player.Body.Y);
        View = Camera.Frame(width, height);
        Scene.Attach(session);
        Scene.Build(session, 0);
        Interface.Attach(session);
        Interface.LayoutFor(width, height);
        if (sound != null)
        {
            sound.Listen(session);
            // The song of where the player begins, which the place's name settles on in the first frame.
            Player player = session.Player;
            sound.PlaySong(SongOf(session.Felt.At(Num.FloorToInt(player.Body.X / World.TS), Num.FloorToInt(player.Body.Y / World.TS))));
            Interface.Cue += sound.Ui;
        }
    }

    /// <summary>
    /// The first half of a frame: the input, then as many ticks as are due. `clipboard` reads the system's
    /// clipboard for a paste into the chat. It gives back how many ticks ran.
    /// </summary>
    public int Update(InputState input, double frameSeconds, Func<string>? clipboard = null)
    {
        // The interface acts first, and says what it took of the input.
        Interface.LayoutFor(View.Width, View.Height);
        Taken taken = Taken = Interface.Update(input, frameSeconds, clipboard);
        pointed = Controls.StickAims ? Controls.Stick : (2.0 * input.MouseX / Math.Max(1, View.Width) - 1, 2.0 * input.MouseY / Math.Max(1, View.Height) - 1);
        FollowSong();
        if (Interface.PauseBegan)
        {
            // The game is saved once as it pauses; one that is never kept says so, on the console too.
            if (Saving == null)
            {
                Notices.Add(NotKept);
                Details.Add(NotKept);
            }
            else saveWanted = true;
        }
        SaveIfWanted();
        Notices.Tick(frameSeconds);
        // Paused, or behind the map, the world stands still.
        if (Interface.Still)
        {
            Tell();
            return 0;
        }
        Controls.Frame(input, View, Session, taken);

        int due = Ticker.Advance(frameSeconds);
        int passing = Session.Passing > 0 ? Math.Min(MostPassingTicks, (int)Math.Ceiling(Session.Passing / GameSession.Tick)) : 0;
        for (int tick = 0; tick < due + passing; tick++) Session.Step();

        // What places give of themselves is heard while the world goes on, never while it is paused.
        Sound?.Frame(frameSeconds);

        // The seconds played count towards the next save; a save that finished is put into effect.
        Saving?.Played((due + passing) * GameSession.Tick);
        Tell();
        return due + passing;
    }

    /// <summary>
    /// Plays the song of the biome the place's name has settled on (decision 0060), each frame after the interface; a
    /// song already playing goes on. While the waking stone is awake it is the fight's, and as it is freed there is none, for its own bells
    /// (decision 0122); while the Stranger is up it is his (decision 0149). It makes nothing new (InterfaceCostTests).
    /// </summary>
    public void FollowSong() => Sound?.PlaySong(
        Session.Waking.State is { Act: not StoneAct.Stirs } fight ? fight.Mask > 0 ? Music.Waking : Music.None
        // The Stranger: not a note while he only looks at whoever sat down, nor when it is over, or seems so, until he is on his chair again; and another once he is what he is.
        : Session.Dare.State is { } dare ? dare.Act is DareAct.Stares or DareAct.Yields or DareAct.Leaves or DareAct.Falters || dare.Act == DareAct.Crowns && !Dare.IsCrowned(dare) ? Music.None : Dare.IsCrowned(dare) ? Music.King : Music.Dare
        : SongOf(Interface.Place.Biome));

    // The song of a biome by its place in the tables, or the cave's for none.
    string SongOf(int biome)
    {
        string song = Music.For(biome < 0 ? null : Session.Rules.Biomes[biome].Kind);
        // At the tavern it is Ebbe's while he plays.
        return song == Music.Tavern && Session.Tavern is { Near: true, State.Plays: true } ? Music.Reel : song;
    }

    /// <summary>What the player is told on pausing a world that is never saved (one of --seed).</summary>
    public const string NotKept = "This world is not kept: it was begun with --seed.";

    /// <summary>Begins a save now, if the world is saved and none is being written: for pausing. False if none was begun.</summary>
    public bool Save()
    {
        bool begun = Saving?.Begin() ?? false;
        Tell();
        return begun;
    }

    // A save wanted on pausing: begun as soon as no other is being written, on that frame or a later one, paused
    // or not. One that cannot be begun for another reason (a region file that cannot be read just now, the
    // world let go of) is not waited for: saving tries again by itself, and says why.
    bool saveWanted;

    /// <summary>True while a save asked for on pausing waits for the one being written to finish.</summary>
    public bool SaveWaits => saveWanted;

    void SaveIfWanted()
    {
        if (!saveWanted || Saving == null) return;
        bool busy = Saving.Busy;
        if (Save() || !busy) saveWanted = false;
    }

    /// <summary>
    /// Saves the world and waits until it is written, then lets go of it, so that it can be opened again: for
    /// closing the window, and for leaving for the menu. Nothing for a world that is never saved.
    /// </summary>
    public SaveResult? Close()
    {
        if (Sound != null)
        {
            Interface.Cue -= Sound.Ui;
            Sound.Listen(null);
        }
        SaveResult? result = Saving?.SaveNow();
        Saving?.Dispose();
        Tell();
        return result;
    }

    // What saving has to tell the player, and its details. Every notice is in Details too, which the window
    // writes to the console: alone, or with the reasons saving gave where it gave some.
    void Tell()
    {
        if (Saving == null) return;
        foreach (string problem in Saving.Regions.Problems)
        {
            Notices.Add(problem);
            if (!Saving.Regions.Details.Any(d => d.StartsWith(problem, StringComparison.Ordinal))) Details.Add(problem);
        }
        Details.AddRange(Saving.Regions.Details);
        Saving.Regions.Problems.Clear();
        Saving.Regions.Details.Clear();
    }

    // Where the pointer is on the screen, from its middle to its edges, or how far a stick is pushed: what a glass is turned by.
    (double X, double Y) pointed;

    // Held up, a spyglass has the camera look on that way (decision 0286): as far again as the window shows, and never past what is shown of the world at all. It goes there and comes back as the camera does where a scene has it look at something; nothing else moves it.
    (double X, double Y) ThroughTheGlass(int width, int height, int scale)
    {
        Player player = Session.Player;
        if (player.Held.IsEmpty || Items.Of(player.Held.Item).Trick != Trick.Looks || !Session.Input.UseHeld || player.SinceUse > 0.2 || Interface.Open != Open.None || !player.Alive) return (0, 0);
        double across = width / (2.0 * scale * World.TS), down = height / (2.0 * scale * World.TS);
        return (Math.Clamp(1.2 * pointed.X, -1, 1) * Math.Clamp(Spawning.Shown - across, 0, across) * World.TS, Math.Clamp(1.2 * pointed.Y, -1, 1) * Math.Clamp(Spawning.Shown - down, 0, down) * World.TS);
    }

    // The notes of the caps, over the lowest: 1, 2, 3, 5 and 6 of a scale.
    static readonly double[] CapNotes = [1, 9 / 8.0, 5 / 4.0, 3 / 2.0, 5 / 3.0];

    /// <summary>
    /// The second half: where everything that moves is drawn this frame, and the view of a screen of this
    /// size. The size is read every frame, so the scale follows the window.
    /// </summary>
    public void Compose(int width, int height, double frameSeconds)
    {
        // How far the window reaches from the player: half of it, and as far as the camera is off them (it looks at something, or makes room for a window), and a tile and a half for how much that changes in a frame.
        int scale = Camera.ScaleFor(width, height, Camera.ZoomSteps);
        double across = width / (2.0 * scale) + Math.Abs(Camera.X - Scene.PlayerX) + Math.Abs(Camera.LeadX) / scale + 24, down = height / (2.0 * scale) + Math.Abs(Camera.Y - Scene.PlayerY) + Math.Abs(Camera.LeadY) / scale + 24;
        Scene.Shows(across, down);
        // While a window is open, nothing is aimed at in the world, so the target is not marked.
        Scene.Build(Session, Ticker.Between, showTarget: Interface.Open == Open.None);
        foreach ((string name, double x, double y, double loudness, double rate) in CollectionsMarshal.AsSpan(Scene.Said)) Sound?.At(name, x, y, loudness, rate);
        // The birds by the game's clock between its ticks, so they stop while it is paused (decision 0101).
        Rustling.Frame(Session, Session.Clock + Ticker.Between * GameSession.Tick);
        // Softly, for it is under every step in a meadow, and each a little higher or lower than the last.
        foreach ((int x, int y, float hard) in CollectionsMarshal.AsSpan(Rustling.Rustled))
        {
            // (A cap of the Underglow has a note of its own instead, one of five that go together, and answers: Scene.Answers.cs.)
            bool cap = Scene.Answers(Session.World.GetTile(TileLayer.Object, x, y));
            if (cap) Scene.Brushed(Session.World, x, y, hard);
            Sound?.At(cap ? Cues.CapNods : Cues.LeavesRustle, (x + 0.5) * World.TS, (y + 1) * World.TS, (cap ? 0.5 : 0.2) * hard, cap ? CapNotes[Hash.Below(x, y, 0x7B25, CapNotes.Length)] : 0.9 + 0.3 * Hash.Hash2(x, y, 0x7B23));
        }
        Birds.Frame(Session.World, Session.Clock + Ticker.Between * GameSession.Tick, Scene.PlayerX, Scene.PlayerY + Session.Player.Body.HalfH);
        Birds.AddTo(Scene.Movers);
        Leaves.Frame(Session.Clock + Ticker.Between * GameSession.Tick, Birds.Trees, Birds.TookOff);
        Leaves.AddTo(Scene.Movers);
        Gulls.Frame(Session.World, Session.Clock + Ticker.Between * GameSession.Tick, Scene.PlayerX, Scene.PlayerY + Session.Player.Body.HalfH);
        Gulls.AddTo(Scene.Movers);
        foreach ((double x, double y, double loudness, double rate) in CollectionsMarshal.AsSpan(Gulls.Cries)) Sound?.At(Cues.GullCries, x, y, loudness, rate);
        Crabs.Frame(Session.World, Session.Clock + Ticker.Between * GameSession.Tick, Scene.PlayerX, Scene.PlayerY + Session.Player.Body.HalfH, across, down);
        Crabs.AddTo(Scene.Movers);
        foreach ((double x, double y) in CollectionsMarshal.AsSpan(Crabs.Thrown)) Scene.ThrowSand(x, y);
        (double glassX, double glassY) = ThroughTheGlass(width, height, scale);
        Camera.Follow(Scene.PlayerX, Scene.PlayerY, Scene.Looks.X + glassX, Scene.Looks.Y + glassY, frameSeconds);
        (Camera.ShakeX, Camera.ShakeY) = Scene.Shake;
        // The player is drawn in the middle of what the open windows leave of the world (Layout.Free), eased there
        // and back; but on any frame the easing would leave them under a part of the interface (a window just
        // opened over them), they are put there at once, so that no frame shows them covered (decision 0027). (The bag, and a chest, stand round them, and move nothing: decision 0250.)
        Layout layout = Interface.LayoutFor(width, height);
        Rect free = layout.Free(Interface.Open);
        (double leadX, double leadY) = (free.CenterX - width / 2.0, free.CenterY - height / 2.0);
        Camera.Lead(leadX, leadY, frameSeconds);
        View = Camera.Frame(width, height);
        if (layout.Covers(PlayerOnScreen(View), Interface.Open))
        {
            Camera.SnapLead(leadX, leadY);
            View = Camera.Frame(width, height);
        }
        // What is said is moved in from the edges and out from under the hearts, and out from under the panel of whoever walks with the player.
        Scene.HoldWords(View, layout.Corner);
    }

    /// <summary>
    /// Draws the world as this frame shows it, with a world renderer of its world: the view and the scene the last
    /// Compose made, and no farther than Spawning.Shown tiles from where the player is drawn (decision 0062), the dark
    /// beyond. The window and the tests' pictures of a window both draw through here, so that none forgets the dark.
    /// `clock` is what flames are drawn from (0 for a calm screen).
    /// </summary>
    public void DrawWorld(WorldRenderer world, double clock)
    {
        world.ShownAround = (Scene.PlayerX, Scene.PlayerY);
        world.Temple = Scene.Temple;
        (world.Pool, world.InPool) = (Scene.Pool, Scene.InPool);
        (world.Waters, world.Sea) = (Scene.Waters, Scene.Sea);
        world.Cracks = Scene.Cracks;
        world.Drowned = Scene.DrownedPool;
        world.Watched = Session.Player.Alive ? (Scene.PlayerX, Scene.PlayerY) : null;
        world.Rustling = Rustling;
        // The scene's own lists, read in place: nothing is copied a frame (the renderer only reads them).
        world.Draw(View, clock, CollectionsMarshal.AsSpan(Scene.Movers), CollectionsMarshal.AsSpan(Scene.Lights), CollectionsMarshal.AsSpan(Scene.Marks));
    }

    /// <summary>Where the player's figure is drawn in a view: the whole frame of its picture, its feet on their place.</summary>
    public Rect PlayerOnScreen(View view)
    {
        int s = view.S;
        double x = view.MoverX(Scene.PlayerX), y = view.MoverY(Scene.PlayerY + Session.Player.Body.HalfH);
        return new Rect(x - FigureArt.FeetX * s, y - FigureArt.FeetY * s - s, FigureArt.FrameWidth * s, FigureArt.FrameHeight * s + s);
    }
}
