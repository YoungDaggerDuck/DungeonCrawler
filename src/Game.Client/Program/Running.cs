// The game without its window, from its first screen (decision 0038): the title menu, or a world being played
// (Playing.cs), and the moves between them. The window (App.cs) owns one and draws whichever is shown; tests own
// one too and feed it frames of input as plain data, as they do a Playing.
//
// Started with --seed, it plays that seed's world at once, never saved; with --continue, it goes on with the
// world played last, as the title's Continue does. Otherwise it shows the title (Game.Ui's TitleMenu) over the
// start room of a world of seed 1 (Front.cs). Continue opens the world played last (App.Open); New world offers a
// name and a seed of its own, and Begin makes that world and saves it at once (Game.Saves' SavedGame). Leaving a
// world for the title saves it and lets go of it (Playing.Close), so that it can be opened again; quitting from
// either does the same as the window closes. A world that cannot be opened now (another window has it, the data
// folder cannot be used just now) is left as it is: the title stays, or is shown, and says why. Once the first
// world is left, --seed, --continue and --stir are done with: Continue then goes on with the world played last. A
// world opened or begun has fresh luck stirred in (decision 0064), unless --exact; --seed's world is always exact.
// Every sentence for the player goes to the console too (Details), with the reasons the files gave.
using Engine.Input;
using Engine.Platform;
using Game.Art;
using Game.Audio;
using Game.Saves;
using Game.Sim;
using Game.Ui;

namespace Game.Client;

public sealed class Running
{
    Options options;
    readonly ArtLibrary art;
    readonly Func<int> newSeed;
    readonly Func<uint> entropy;
    readonly Func<Storage, string?> latestWorld;
    readonly Storage storage;
    readonly Soundscape? sound;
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

    /// <summary>The volumes, as the pause menu's levels (0 to 10), kept in the settings: every world's interface follows them.</summary>
    public int MusicLevel { get; private set; }
    public int SoundLevel { get; private set; }

    // Whether the player has been told that the sound stopped.
    bool soundStoppedTold;

    /// <summary>
    /// Tells the player once, on the title or in the world, that the sound stopped while it played (the device's
    /// sentence, Engine.Audio's AudioOut.Stopped); the console hears it too. The window asks every frame; null is
    /// sound playing on.
    /// </summary>
    public void TellSoundStopped(string? why)
    {
        if (why == null || soundStoppedTold) return;
        soundStoppedTold = true;
        (Playing?.Notices ?? Notices).Add(why);
        Details.Add(why);
    }

    /// <summary>True while the title is shown.</summary>
    public bool OnTitle => Playing == null;

    /// <summary>True while text is typed: into the chat, or a line of the title's new-world page.</summary>
    public bool Typing => Playing?.Interface.Typing ?? Title.Typing;

    /// <summary>
    /// Starts the game for a window of a size: at the title, or, with --seed or --continue, in a world. `newSeed`
    /// gives the seed a new world is offered, and `latestWorld` finds the world saved last in the data folder
    /// (SavedGame.MostRecent); tests give their own, so that they play the same world every time, or so that
    /// the look for the latest world fails. `entropy` gives the fresh luck each world opened or begun is stirred with
    /// unless --exact or --stir says otherwise (decision 0064): the window gives the operating system's (Entropy.Fresh),
    /// a test one that refuses to be drawn. It has no default, so that no test is given the operating system's unasked.
    /// </summary>
    public Running(Options options, ArtLibrary art, int width, int height, Func<uint> entropy, Func<int>? newSeed = null,
        Func<Storage, string?>? latestWorld = null, Soundscape? sound = null)
    {
        (this.options, this.art, this.width, this.height, this.sound) = (options, art, width, height, sound);
        this.newSeed = newSeed ?? App.NewSeed;
        this.entropy = entropy;
        this.latestWorld = latestWorld ?? SavedGame.MostRecent;
        storage = new Storage(options.DataFolder ?? Storage.DataFolderFor(App.Name));
        SizeSetting = App.InterfaceSizeIn(options);
        // The volumes are only looked at: a world of --seed writes nothing, and plays at the player's volumes.
        Settings kept = Settings.Peek(storage);
        (MusicLevel, SoundLevel) = (Settings.Level(kept.MusicVolume), Settings.Level(kept.SoundVolume));
        sound?.SetVolumes(kept.MusicVolume, kept.SoundVolume);
        recipesAsList = kept.RecipesAsList;
        if (options.Seed != null || options.Continue) Continue();
        else ShowTitle();
    }

    // Whether the recipes beside the bag are folded out into a list, as the player left them.
    bool recipesAsList;

    // The interface's size, the volumes and that, kept in the settings; a world of --seed writes nothing.
    void KeepSettings(Playing playing)
    {
        var told = new List<string>();
        (Settings.Load(storage, told, Details) with
        {
            InterfaceSize = SizeSetting, MusicVolume = Settings.Volume(MusicLevel), SoundVolume = Settings.Volume(SoundLevel), RecipesAsList = recipesAsList,
        }).Save(storage, told, Details);
        foreach (string notice in told) playing.Notices.Add(notice);
    }

    /// <summary>The command line as it now stands: --seed and --continue are done with once the first world is left.</summary>
    public Options Options => options;

    /// <summary>The title's layout for the window as it is, made again only when the window or the setting changes.</summary>
    public Layout TitleLayout =>
        titleLayout is { } kept && kept.IsFor(width, height, SizeSetting, false) ? kept : titleLayout = Layout.For(width, height, SizeSetting);

    Layout? titleLayout;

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
            if (playing.Interface.VolumeChanged)
            {
                (MusicLevel, SoundLevel) = (playing.Interface.MusicLevel, playing.Interface.SoundLevel);
                sound?.SetVolumes(Settings.Volume(MusicLevel), Settings.Volume(SoundLevel));
            }
            if (playing.Interface.ListChanged) recipesAsList = playing.Interface.RecipesAsList;
            if ((playing.Interface.SizeChanged || playing.Interface.VolumeChanged || playing.Interface.ListChanged) && options.Seed == null) KeepSettings(playing);
            if (playing.Interface.QuitAsked) QuitAsked = true;
            else if (playing.Interface.LeaveAsked) LeaveToTitle();
            return ticks;
        }
        Notices.Tick(frameSeconds);
        TitleChoice choice = Title.Update(input, TitleLayout, clipboard);
        if (choice != TitleChoice.None) sound?.Ui(UiSounds.Click);
        switch (choice)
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

    // The world played last, or with --seed that seed's fresh one (App.Open), and its notices. A world that cannot
    // be opened now is left as it is: the title is shown, if it is not already, and says why.
    void Continue()
    {
        var told = new List<string>();
        GameSession session;
        Saving? saving;
        bool calm;
        try
        {
            (session, saving, calm) = App.Open(options, entropy, told, newSeed, Details);
        }
        catch (WorldUnavailableException e)
        {
            if (Front == null) ShowTitle();
            foreach (string notice in told) Say(notice);
            Say(e.Message, e.Reason);
            return;
        }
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
        if (!SavedGame.IsNewName(name))
        {
            Title.Problem = name.Length == 0 ? "A world needs a name."
                : SavedGame.IsDeviceName(name) ? "Windows keeps that name for a device." : "A name is letters, numbers and dashes, 64 at most.";
            return;
        }
        if (SavedGame.Taken(storage, name))
        {
            Title.Problem = "There is a world of that name.";
            return;
        }
        var told = new List<string>();
        OpenedWorld opened;
        try
        {
            opened = SavedGame.Begin(storage, seed, name, stir: App.StirFor(options, entropy));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or WorldUnavailableException)
        {
            Title.Problem = "The world could not be made.";
            Details.Add($"The world '{name}' could not be begun: {e.Message}{(e is WorldUnavailableException { Reason: { } why } ? $" ({why})" : "")}");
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
        try
        {
            Playing = new Playing(session, art, width, height, saving, sound);
        }
        catch
        {
            saving?.Dispose();
            throw;
        }
        Calm = calm;
        Front = null;
        // A saved world is played at the size the data folder's settings keep, whatever a world of --seed was played at.
        if (saving != null) SizeSetting = App.InterfaceSizeIn(options);
        Playing.Interface.SizeSetting = SizeSetting;
        (Playing.Interface.MusicLevel, Playing.Interface.SoundLevel, Playing.Interface.RecipesAsList) = (MusicLevel, SoundLevel, recipesAsList);
        foreach (string notice in told)
        {
            Playing.Notices.Add(notice);
            if (!Details.Any(d => d.StartsWith(notice, StringComparison.Ordinal))) Details.Add(notice);
        }
    }

    // A sentence for the player on the title, and for the console, with the reason the files gave if there is one.
    void Say(string sentence, string? reason = null)
    {
        Notices.Add(sentence);
        Details.Add(reason == null ? sentence : $"{sentence} ({reason})");
    }

    // Saves the world played and lets go of it, and shows the title; a save that failed is said there.
    void LeaveToTitle()
    {
        Playing playing = Playing!;
        SaveResult? closed = playing.Close();
        Details.AddRange(playing.Details);
        Playing = null;
        // The world asked for on the command line is done with: Continue now goes on with the world played last,
        // and the title is drawn at the size the settings keep, not the size a world of --seed was played at. So is
        // --stir's number: it was for the first world opened; --exact holds for the whole run.
        bool seeded = options.Seed != null;
        options = options with { Seed = null, Continue = false, Stir = null };
        if (seeded)
        {
            // The volumes too: what was chosen in a world of --seed was never kept, and is not kept later.
            SizeSetting = App.InterfaceSizeIn(options);
            Settings kept = Settings.Peek(storage);
            (MusicLevel, SoundLevel) = (Settings.Level(kept.MusicVolume), Settings.Level(kept.SoundVolume));
            sound?.SetVolumes(kept.MusicVolume, kept.SoundVolume);
        }
        ShowTitle();
        if (closed is { Done: false } failed)
            Say("The world could not be saved as it was left. It may have lost what was done since it was last saved.", failed.Problem);
    }

    void ShowTitle()
    {
        Front = new Front(art, width, height);
        sound?.PlaySong(Music.Title);
        Settings settings = Settings.Peek(storage);
        Calm = options.Calm || settings.Calm;
        try
        {
            Title.CanContinue = (settings.LastWorld.Length > 0 && SavedGame.IsName(settings.LastWorld) && SavedGame.Exists(storage, settings.LastWorld))
                || latestWorld(storage) != null;
        }
        catch (Exception e) when (e is WorldUnavailableException or IOException or UnauthorizedAccessException)
        {
            // The worlds cannot be looked at just now: Continue is offered all the same, and says why if it fails.
            Title.CanContinue = true;
            Details.Add($"The worlds in the data folder could not be looked at: {e.Message}");
        }
        Title.Main();
    }
}
