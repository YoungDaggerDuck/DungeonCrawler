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

        public Driver Frame(HashSet<Keys>? keys = null, bool left = false, bool right = false)
        {
            input.Feed(new InputFrame { Keys = keys ?? [], MouseX = mouse.X, MouseY = mouse.Y, LeftButton = left, RightButton = right }, 1.0 / 60);
            running.Update(input, 1.0 / 60, W, H);
            return this;
        }

        public Driver Click(Rect at, bool right = false)
        {
            mouse = ((int)at.CenterX, (int)at.CenterY);
            return Frame().Frame(left: !right, right: right).Frame();
        }

        public Driver Tap(Keys key) => Frame().Frame(keys: [key]).Frame();
    }

    static int Button(PauseChoice choice) => Array.FindIndex(PauseMenu.Choices, c => c.Choice == choice);

    [Test]
    public static void ThePauseMenuChangesTheVolumesAndKeepsThem()
    {
        using var temp = new TempFolder("volume-menu");
        var mixer = new Mixer(new SoundBank([]), Music.Make(), logRoom: 256);
        var scape = new Soundscape(mixer.Bank, mixer, 1);
        var running = new Running(new Options { DataFolder = temp.Folder, Continue = true }, new ArtLibrary(), W, H, () => 3, sound: scape);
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

        playing.Close();
        var again = new Running(new Options { DataFolder = temp.Folder, Continue = true }, new ArtLibrary(), W, H, () => 3);
        Check.That(again.MusicLevel == 0 && again.SoundLevel == 6 && again.Playing!.Interface.SoundLevel == 6, "The game started again plays at the volumes kept.");
        again.Playing!.Close();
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
