// The game without its window, from its first screen (decision 0038): the title menu, or a world being played
// (Playing.cs), and the moves between them. The window (App.cs) owns one and draws whichever is shown; tests own
// one too and feed it frames of input as plain data, as they do a Playing.
//
// Started with --seed, it plays that seed's world at once, never saved; with --continue, it goes on with the
// world played last, as the title's Continue does. Otherwise it shows the title (Game.Ui's TitleMenu) over the
// start room of a world of seed 1 (Front.cs). Continue opens the world played last (App.Open); New world offers a
// name and a seed of its own, and Begin makes that world and saves it at once (Game.Saves' SavedGame). Leaving a
// world for the title saves it and lets go of it (Playing.Close), so that it can be opened again; quitting from
// either does the same as the window closes.
using Engine.Input;
using Engine.Platform;
using Game.Art;
using Game.Saves;
using Game.Sim;
using Game.Ui;

namespace Game.Client;

public sealed class Running
{
    readonly Options options;
    readonly ArtLibrary art;
    readonly Func<int> newSeed;
    readonly Storage storage;
    int width, height;

    /// <summary>The world being played; nothing while the title is shown.</summary>
    public Playing? Playing { get; private set; }

    /// <summary>The title's background while the title is shown; nothing while a world is played.</summary>
    public Front? Front { get; private set; }

    /// <summary>The title menu: what it shows, and where the focus and the caret are.</summary>
    public TitleMenu Title { get; } = new();

    /// <summary>Sentences for the player on the title: that a world could not be saved, say.</summary>
    public Notices Notices { get; } = new();

    /// <summary>The same in full, with the reasons the files gave: the window writes them to the console.</summary>
    public List<string> Details { get; } = [];

    /// <summary>True once Quit (on the title) or "Save and quit" (in the pause menu) was chosen: the window closes.</summary>
    public bool QuitAsked { get; private set; }

    /// <summary>True if the screen is to be calm: no shake, no flicker.</summary>
    public bool Calm { get; private set; }

    /// <summary>The interface-size setting, kept in the settings: the title's layout and every world's interface follow it.</summary>
    public int SizeSetting { get; private set; }

    /// <summary>True while the title is shown.</summary>
    public bool OnTitle => Playing == null;

    /// <summary>True while text is typed: into the chat, or a line of the title's new-world page.</summary>
    public bool Typing => Playing?.Interface.Typing ?? Title.Typing;

    /// <summary>
    /// Starts the game for a window of a size: at the title, or, with --seed or --continue, in a world. `newSeed`
    /// gives the seed a new world is offered (tests give one, so that they play the same world every time).
    /// </summary>
    public Running(Options options, ArtLibrary art, int width, int height, Func<int>? newSeed = null)
    {
        (this.options, this.art, this.width, this.height) = (options, art, width, height);
        this.newSeed = newSeed ?? App.NewSeed;
        storage = new Storage(options.DataFolder ?? Storage.DataFolderFor(App.Name));
        SizeSetting = App.InterfaceSizeIn(options);
        if (options.Seed != null || options.Continue) Continue();
        else ShowTitle();
    }

    /// <summary>The title's layout for the window as it is.</summary>
    public Layout TitleLayout => Layout.For(width, height, SizeSetting);

    /// <summary>
    /// A frame's input, `frameSeconds` long, for a window of this size: the title takes it, or the world played.
    /// `clipboard` reads the system's clipboard for a paste. It gives back how many ticks ran.
    /// </summary>
    public int Update(InputState input, double frameSeconds, int screenWidth, int screenHeight, Func<string>? clipboard = null)
    {
        (width, height) = (screenWidth, screenHeight);
        if (Playing is { } playing)
        {
            int ticks = playing.Update(input, frameSeconds, clipboard);
            if (playing.Interface.SizeChanged) SizeSetting = playing.Interface.SizeSetting;
            if (playing.Interface.QuitAsked) QuitAsked = true;
            else if (playing.Interface.LeaveAsked) LeaveToTitle();
            return ticks;
        }
        Notices.Tick(frameSeconds);
        switch (Title.Update(input, TitleLayout, clipboard))
        {
            case TitleChoice.Continue:
                Continue();
                break;
            case TitleChoice.NewWorld:
                Title.NewWorld(SavedGame.FreeName(storage), newSeed());
                break;
            case TitleChoice.Begin:
                Begin();
                break;
            case TitleChoice.Quit:
                QuitAsked = true;
                break;
        }
        return 0;
    }

    /// <summary>
    /// Lets go of what is played as the window closes: the world is saved, waited for and let go. It gives back
    /// the save's result, if there was a world being saved.
    /// </summary>
    public SaveResult? Close() => Playing?.Close();

    // The world played last, or with --seed that seed's fresh one (App.Open), and its notices.
    void Continue()
    {
        var told = new List<string>();
        (GameSession session, Saving? saving, bool calm) = App.Open(options, told, newSeed, Details);
        Play(session, saving, calm, told);
    }

    // A new world, of the name and the seed typed on the new-world page, saved at once.
    void Begin()
    {
        string name = Title.Name.Text.Trim();
        if (Title.SeedTyped is not { } seed)
        {
            Title.Problem = "The seed is a whole number.";
            return;
        }
        if (!SavedGame.IsName(name))
        {
            Title.Problem = "A name is letters, numbers and dashes.";
            return;
        }
        if (SavedGame.Exists(storage, name))
        {
            Title.Problem = "There is a world of that name.";
            return;
        }
        var told = new List<string>();
        OpenedWorld opened;
        try
        {
            opened = SavedGame.Begin(storage, seed, name);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or WorldInUseException)
        {
            Title.Problem = "The world could not be made.";
            Details.Add($"The world '{name}' could not be begun: {e.Message}");
            return;
        }
        told.AddRange(opened.Notices);
        Details.AddRange(opened.Details);
        Settings settings = Settings.Load(storage, told, Details);
        (settings with { LastWorld = opened.Name }).Save(storage, told, Details);
        Play(opened.Session, opened.Saving, options.Calm || settings.Calm, told);
    }

    void Play(GameSession session, Saving? saving, bool calm, IEnumerable<string> told)
    {
        Calm = calm;
        Front = null;
        Playing = new Playing(session, art, width, height, saving);
        Playing.Interface.SizeSetting = SizeSetting;
        foreach (string notice in told) Playing.Notices.Add(notice);
    }

    // Saves the world played and lets go of it, and shows the title; a save that failed is said there.
    void LeaveToTitle()
    {
        Playing playing = Playing!;
        if (playing.Close() is { Done: false } failed)
        {
            Notices.Add("The world could not be saved as it was left. It may have lost what was done since it was last saved.");
            Details.Add($"The world could not be saved as it was left: {failed.Problem}");
        }
        Details.AddRange(playing.Details);
        Playing = null;
        ShowTitle();
    }

    void ShowTitle()
    {
        Front = new Front(art, width, height);
        Settings settings = Settings.Peek(storage);
        Calm = options.Calm || settings.Calm;
        Title.CanContinue = (settings.LastWorld.Length > 0 && SavedGame.Exists(storage, settings.LastWorld)) || SavedGame.MostRecent(storage) != null;
        Title.Main();
    }
}
