// The volumes (decision 0043): the music's and the sounds', kept in the settings with defaults, changed from the
// pause menu, and heard: the mixer's buses follow them, offline as live.

using Engine;
using Engine.Audio;
using Engine.Input;
using Engine.Platform;
using Engine.Testing;
using Game.Art;
using Game.Audio;
using Game.Client;
using Game.Ui;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class VolumeTests
{
    const int W = 1280, H = 720;

    [Test]
    public static void TheVolumesAreKeptInTheSettingsWithDefaults()
    {
        using var temp = new TempFolder("volumes");
        var storage = new Storage(temp.Folder);
        var told = new List<string>();
        Settings fresh = Settings.Load(storage, told);
        Check.That(fresh.MusicVolume == Settings.DefaultMusic && fresh.SoundVolume == Settings.DefaultSounds, "With no settings file the volumes are their defaults.");
        Check.That(Settings.DefaultMusic < Settings.DefaultSounds, "By default the music sits under the sounds.");

        (fresh with { MusicVolume = 0.3, SoundVolume = 1 }).Save(storage, told);
        Settings read = Settings.Load(storage, told);
        Check.That(read.MusicVolume == 0.3 && read.SoundVolume == 1 && told.Count == 0, "Volumes kept are read back.");

        File.WriteAllText(storage.PathOf(Settings.FileName), """{ "lastWorld": "w" }""");
        Settings older = Settings.Load(storage, told);
        Check.That(older.MusicVolume == Settings.DefaultMusic && older.SoundVolume == Settings.DefaultSounds, "Settings from before the volumes have the defaults.");

        File.WriteAllText(storage.PathOf(Settings.FileName), """{ "musicVolume": 7, "soundVolume": 0.44 }""");
        Settings odd = Settings.Load(storage, told);
        Check.That(odd.MusicVolume == 1 && odd.SoundVolume == 0.4, "A volume out of range is held to it, and one between steps is put on the nearest tenth.");
        Check.That(Settings.Level(0.5) == 5 && Settings.Volume(5) == 0.5, "A volume is a level of the pause menu, and back.");
    }

    // Running, driven by frames of plain input.
    sealed class Driver(Running running)
    {
        readonly InputState input = new();
        (int X, int Y) mouse = (W / 2, H / 2);

        public Driver Frame(HashSet<Keys>? keys = null, bool left = false, bool right = false, Buttons pad = 0)
        {
            input.Feed(new InputFrame { Keys = keys ?? [], MouseX = mouse.X, MouseY = mouse.Y, LeftButton = left, RightButton = right, PadConnected = true, PadButtons = pad }, 1.0 / 60);
            running.Update(input, 1.0 / 60, W, H);
            return this;
        }

        public Driver Click(Rect at, bool right = false)
        {
            mouse = ((int)at.CenterX, (int)at.CenterY);
            return Frame().Frame(left: !right, right: right).Frame();
        }

        public Driver Tap(Keys key) => Frame().Frame(keys: [key]).Frame();

        public Driver Press(Buttons button) => Frame().Frame(pad: button).Frame();
    }

    static int Button(PauseChoice choice) => Array.FindIndex(PauseMenu.Choices, c => c.Choice == choice);

    [Test]
    public static void ThePauseMenuChangesTheVolumesAndKeepsThem()
    {
        using var temp = new TempFolder("volume-menu");
        var mixer = new Mixer(new SoundBank([]), Music.Make(), logRoom: 256);
        var scape = new Soundscape(mixer.Bank, mixer, 1);
        var running = new Running(new Options { DataFolder = temp.Folder, Continue = true, Exact = true }, new ArtLibrary(), W, H, TestLuck.Never, () => 3, sound: scape);
        var d = new Driver(running);
        d.Frame();
        Playing playing = running.Playing!;
        Check.That(running.MusicLevel == 6 && running.SoundLevel == 8 && playing.Interface.MusicLevel == 6, "A first world plays at the default volumes.");

        d.Tap(Keys.Escape);
        Check.That(playing.Interface.Paused, "Escape pauses.");
        Layout l = playing.Interface.Layout;
        d.Click(l.PauseButtons[Button(PauseChoice.Music)]);
        Check.Equal(7, running.MusicLevel, "A click on the music's button turns it up a step.");
        d.Click(l.PauseButtons[Button(PauseChoice.Sounds)], right: true).Click(l.PauseButtons[Button(PauseChoice.Sounds)], right: true);
        Check.Equal(6, running.SoundLevel, "The right button turns the sounds down a step each.");
        for (int i = 0; i < 4; i++) d.Click(l.PauseButtons[Button(PauseChoice.Music)]);
        Check.Equal(0, running.MusicLevel, "Past its loudest, the music goes round to silence.");
        Check.Equal("Music 0%", PauseMenu.Words(Button(PauseChoice.Music), running.MusicLevel, running.SoundLevel), "Its button says so.");

        Settings kept = Settings.Load(new Storage(temp.Folder), new List<string>());
        Check.That(kept.MusicVolume == 0 && kept.SoundVolume == 0.6, "The volumes are kept in the settings as they change.");

        mixer.Render(new float[Mixer.Block * 2]);
        MixOrder last = Enumerable.Range(0, mixer.Logged).Select(i => mixer.LoggedAt(i).Order).Last(o => o.Kind == MixKind.Volume && o.Bus == Bus.Sounds);
        Check.That(Math.Abs(last.Gain - Soundscape.GainOf(0.6)) < 1e-6, "The mixer's sounds bus follows the menu.");

        // The keys and the gamepad: down to the music's button, then right and left, held past its ends, and X.
        // The focus is where the pointer last chose: the music's button. Down and up move it off and back.
        d.Tap(Keys.Down);
        Check.Equal(Spot.PauseButton(Button(PauseChoice.Sounds)), playing.Interface.Focus, "The down arrow takes the focus to the next button.");
        d.Tap(Keys.Up);
        Check.Equal(Spot.PauseButton(Button(PauseChoice.Music)), playing.Interface.Focus, "And the up arrow back to the music's.");
        for (int i = 0; i < 4; i++) d.Tap(Keys.Right);
        Check.Equal(4, running.MusicLevel, "The right arrow turns it up a step a press.");
        for (int i = 0; i < 10; i++) d.Tap(Keys.Right);
        Check.Equal(PauseMenu.Loudest, running.MusicLevel, "And stops at the loudest.");
        d.Tap(Keys.Left);
        Check.Equal(PauseMenu.Loudest - 1, running.MusicLevel, "The left arrow turns it down.");
        for (int i = 0; i < 12; i++) d.Tap(Keys.Left);
        Check.Equal(0, running.MusicLevel, "And stops at silence, going round no further.");
        d.Press(Buttons.X);
        Check.Equal(PauseMenu.Loudest, running.MusicLevel, "X turns it down a step, round from silence to the loudest.");
        d.Press(Buttons.X);
        Check.Equal(PauseMenu.Loudest - 1, running.MusicLevel, "And down again.");
        d.Press(Buttons.A);
        Check.Equal(PauseMenu.Loudest, running.MusicLevel, "A turns it up.");
        kept = Settings.Load(new Storage(temp.Folder), new List<string>());
        Check.That(kept.MusicVolume == 1, "Each change is kept.");

        // The interface's size is kept in the settings by the same way.
        int sizeBefore = running.SizeSetting;
        d.Click(l.PauseButtons[Button(PauseChoice.Smaller)]);
        Check.That(running.SizeSetting == sizeBefore - 1, "Interface smaller makes it a step smaller.");
        Check.Equal(sizeBefore - 1, Settings.Load(new Storage(temp.Folder), new List<string>()).InterfaceSize, "And the setting is kept.");

        playing.Close();
        var again = new Running(new Options { DataFolder = temp.Folder, Continue = true, Exact = true }, new ArtLibrary(), W, H, TestLuck.Never, () => 3);
        Check.That(again.MusicLevel == PauseMenu.Loudest && again.SoundLevel == 6 && again.Playing!.Interface.SoundLevel == 6, "The game started again plays at the volumes kept.");
        again.Playing!.Close();
    }

    [Test]
    public static void TheSoundStoppingIsToldOnce()
    {
        // The window asks every frame (App: Running.TellSoundStopped(AudioOut.Stopped)); it is told once.
        using var temp = new TempFolder("sound-stopped");
        var running = new Running(new Options { DataFolder = temp.Folder, Exact = true }, new ArtLibrary(), W, H, TestLuck.Never, () => 3);
        var d = new Driver(running);
        const string Why = "No sound: the sound stopped (a test).";
        for (int i = 0; i < 5; i++)
        {
            running.TellSoundStopped(i < 2 ? null : Why);
            d.Frame();
        }
        Check.Equal(1, running.Notices.All.Count(n => n == Why), "On the title, a sound that stopped is told once, however often it is asked.");
        Check.Equal(1, running.Details.Count(n => n == Why), "And once to the console.");

        var playing = new Running(new Options { DataFolder = temp.Folder, Seed = 4 }, new ArtLibrary(), W, H, TestLuck.Never, () => 3);
        for (int i = 0; i < 5; i++) playing.TellSoundStopped(Why);
        Check.Equal(1, playing.Playing!.Notices.All.Count(n => n == Why), "In a world it is told once, in the world's notices.");
    }

    [Test]
    public static void AWorldOfSeedKeepsNoVolumeNowOrLater()
    {
        using var temp = new TempFolder("volume-seed");
        var storage = new Storage(temp.Folder);
        new Settings { MusicVolume = 0.3, SoundVolume = 0.9 }.Save(storage, new List<string>());
        byte[] before = File.ReadAllBytes(storage.PathOf(Settings.FileName));
        var running = new Running(new Options { DataFolder = temp.Folder, Seed = 5 }, new ArtLibrary(), W, H, TestLuck.Never, () => 3);
        var d = new Driver(running);
        d.Frame();
        Check.That(running.MusicLevel == 3 && running.SoundLevel == 9, "A world of --seed plays at the player's volumes.");
        d.Tap(Keys.Escape);
        Layout l = running.Playing!.Interface.Layout;
        d.Click(l.PauseButtons[Button(PauseChoice.Music)], right: true).Click(l.PauseButtons[Button(PauseChoice.Smaller)]);
        Check.Equal(2, running.MusicLevel, "Its volume can be changed for as long as it is played.");
        Check.That(File.ReadAllBytes(storage.PathOf(Settings.FileName)).SequenceEqual(before), "But nothing is written.");
        d.Click(running.Playing!.Interface.Layout.PauseButtons[Button(PauseChoice.LeaveToTitle)]);
        Check.That(running.OnTitle && running.MusicLevel == 3 && running.SoundLevel == 9, "Left for the title, the volumes are the player's kept ones again, so a later world cannot keep the seed world's.");
        Check.That(File.ReadAllBytes(storage.PathOf(Settings.FileName)).SequenceEqual(before), "And still nothing is written.");
    }

    [Test]
    public static void TheVolumesChangeWhatIsHeard()
    {
        SoundBank bank = SoundLibrary.Make();
        SongBook songs = Music.Make();

        double Loudness(double music, double sounds, bool song)
        {
            var mixer = new Mixer(bank, songs);
            var scape = new Soundscape(bank, mixer, 4);
            scape.SetVolumes(music, sounds);
            mixer.Render(new float[Mixer.Block * 2 * 10]); // the volumes glide there first
            if (song) scape.PlaySong(Music.Cave);
            else scape.Ui(UiSounds.Click);
            var out_ = new float[Mixer.Block * 2 * (song ? 900 : 30)];
            mixer.Render(out_);
            return Measure.Rms(out_);
        }

        double click = Loudness(1, 1, false), halfClick = Loudness(1, 0.5, false), noClick = Loudness(1, 0, false);
        Check.That(Math.Abs(halfClick / click - 0.25) < 0.01, $"The sounds at half volume are heard at a quarter of the strength ({halfClick / click:F3}).");
        Check.Equal(0.0, noClick, "The sounds at no volume are silent.");
        Check.Equal(click, Loudness(0, 1, false), "The music's volume leaves the sounds alone.");

        double song = Loudness(1, 1, true), halfSong = Loudness(0.5, 1, true);
        Check.That(Math.Abs(halfSong / song - 0.25) < 0.01, $"The music at half volume is heard at a quarter of the strength ({halfSong / song:F3}).");
        Check.Equal(0.0, Loudness(0, 1, true), "The music at no volume is silent.");
    }
}
