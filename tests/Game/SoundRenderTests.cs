// The renders for the owner (engine guide §10, the brief's "renders"): every take of every sound, both songs
// once through and on past the seam where they loop, and a short stretch of play as it is heard at the default
// volumes, written as WAV files to build/sounds/, with list.md saying what each is and how loud. As a sheet of
// pictures is looked at, these are listened to: a test that passes can still sound wrong.

using System.Globalization;
using System.Text;
using Engine.Audio;
using Engine.Testing;
using Game.Audio;
using Game.Client;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class SoundRenderTests
{
    static readonly string Folder = Repo.PathOf("build", "sounds");

    // One line of the list: the file, what it is, how long, how loud at its loudest and on the whole.
    static string Line(string file, string what, ReadOnlySpan<float> samples, int channels) =>
        string.Create(CultureInfo.InvariantCulture,
            $"| `{file}` | {what} | {samples.Length / channels / (double)Tape.Rate:F2} s | {Levels.ToDb(Measure.Peak(samples)):F1} dB | {Levels.ToDb(Measure.Rms(samples)):F1} dB |");

    static void Write(string file, ReadOnlySpan<float> samples, int channels, string what, List<string> list)
    {
        // A file cut off mid-note would click for whoever listens: its last 20 ms fade out.
        float[] faded = samples.ToArray();
        int fade = Math.Min(faded.Length / channels, Tape.At(0.02));
        for (int i = 0; i < fade; i++)
            for (int c = 0; c < channels; c++)
                faded[faded.Length - (i + 1) * channels + c] *= (float)Fades.Rise(i / (double)fade);
        samples = faded;
        Wav.Write(Path.Combine(Folder, file), samples, channels);
        list.Add(Line(file, what, samples, channels));
    }

    [Test]
    public static void TheRendersForTheOwnerAreWritten()
    {
        if (Directory.Exists(Folder)) Directory.Delete(Folder, recursive: true);
        SoundBank bank = SoundLibrary.Make();
        SongBook songs = Music.Make();
        var effects = new List<string>();
        var music = new List<string>();
        var play = new List<string>();

        foreach (Sound sound in bank.All)
            for (int i = 0; i < sound.Takes.Count; i++)
                Write($"effects/{sound.Name}-{i + 1}.wav", sound.Takes[i].Samples, 1,
                    i == 0 ? sound.What + (sound.Ui ? " (the interface's)" : "") : $"take {i + 1}", effects);

        foreach (string name in new[] { Music.Title, Music.Cave })
        {
            var mixer = new Mixer(new SoundBank([]), songs);
            mixer.Post(MixOrder.Song(songs.Named(name)));
            Score score = songs.Scores[songs.Named(name)];
            var out_ = new float[(int)Math.Ceiling((score.Seconds + 8) * Tape.Rate / Mixer.Block) * Mixer.Block * 2];
            mixer.Render(out_);
            Write($"music/{name}.wav", out_, 2,
                $"the {name}'s song, once through ({score.Seconds:F1} s) and 8 s on past where it loops, at full music volume", music);
        }

        (float[] heard, MixCounters counted) = Played(bank, songs);
        Write("play.wav", heard, 2, "a stretch of play as heard at the default volumes: the cave's song, steps, digging, taking up, placing, a fight, the bag, a level", play);

        var text = new StringBuilder();
        text.AppendLine("# The renders");
        text.AppendLine();
        text.AppendLine("Every take of every sound, both songs, and a stretch of play, as WAV files (48 kHz, 16-bit). Made by");
        text.AppendLine("`SoundRenderTests` in `tools/check.sh`. Synthesized in code, nothing recorded; the melodies are our own.");
        text.AppendLine();
        text.AppendLine("| File | What it is | Length | Peak | Loudness (RMS) |");
        text.AppendLine("| --- | --- | --- | --- | --- |");
        foreach (string line in play.Concat(music).Concat(effects)) text.AppendLine(line);
        text.AppendLine();
        text.AppendLine(string.Create(CultureInfo.InvariantCulture,
            $"In the stretch of play the mixer's counters said: {counted.MostVoices} voices at the most, the limiter {counted.MostLimiterDb:F1} dB down at the most, {counted.Clamped} samples held at full scale, {counted.Dropped} orders dropped."));
        File.WriteAllText(Path.Combine(Folder, "list.md"), text.ToString());

        int takes = bank.All.Sum(s => s.Takes.Count);
        Check.Equal(takes, Directory.GetFiles(Path.Combine(Folder, "effects"), "*.wav").Length, "Every take of every sound is rendered.");
        Check.That(File.Exists(Path.Combine(Folder, "music", "title.wav")) && File.Exists(Path.Combine(Folder, "music", "cave.wav")), "Both songs are rendered.");
        Check.That(Measure.Peak(heard) is > 0.05 and <= Limiter.Ceiling, $"The stretch of play is heard, inside full scale ({Measure.Peak(heard):F2}).");
        Check.That(counted.MostVoices > 1 && counted.Clamped == 0 && counted.Dropped == 0, $"The counters count the stretch of play ({counted.MostVoices} voices at the most).");
        foreach (string file in Directory.GetFiles(Folder, "*.wav", SearchOption.AllDirectories))
        {
            byte[] bytes = File.ReadAllBytes(file);
            Check.That(BitConverter.ToInt16(bytes, bytes.Length - 2) == 0, $"{Path.GetFileName(file)} ends in silence, so it does not click as it ends.");
        }
        Check.Equal(takes + 3, File.ReadAllLines(Path.Combine(Folder, "list.md")).Count(l => l.StartsWith("| `", StringComparison.Ordinal)), "The list names every file.");
    }

    // A stretch of play through the window's code, heard through the soundscape at the default volumes, the mixer
    // mixing as many blocks as the frames have taken.
    static (float[] Heard, MixCounters Counted) Played(SoundBank bank, SongBook songs)
    {
        var mixer = new Mixer(bank, songs);
        var scape = new Soundscape(bank, mixer, 2);
        scape.SetVolumes(Settings.DefaultMusic, Settings.DefaultSounds);
        var room = new TextMap(
            "##############",
            "#............#",
            "#.@......ee..#",
            "#............#",
            "#............#",
            "##############");
        var p = new Play(room).Give(Items.WoodPick).Give(Items.Earth, 3).Give(Items.WoodSword);
        var h = new Hands(p.Session, sound: scape);
        var heard = new List<float>();
        var block = new float[Mixer.Block * 2];
        long owed = 0;
        h.AfterFrame = _ =>
        {
            for (owed += Tape.Rate / 60; owed >= Mixer.Block; owed -= Mixer.Block)
            {
                mixer.Render(block);
                heard.AddRange(block);
            }
        };

        h.For(2);
        h.Down(Keys.D).For(1.2).Up(Keys.D).For(0.3);
        h.Hold(Items.WoodPick).PointAtTile(9, 2).Button();
        h.Until(() => !p.World.IsWall(9, 2), 5);
        h.Button(false).For(0.3);
        h.Until(() => p.Session.Drops.All.Count == 0 || !h.WalkTo(9.5, 2.5, 2), 3);
        h.For(0.5);
        h.Hold(Items.Earth).PointAtTile(9, 4).Click().For(0.8);
        Mob mob = p.Spawn(Creatures.Mossback, h.Player.Body.X / World.TS - 2, h.Player.Body.Y / World.TS + 1);
        h.Hold(Items.WoodSword).PointAt(mob.Body.X / World.TS, mob.Body.Y / World.TS).Button();
        h.Until(() => !mob.Alive, 6);
        h.Button(false).For(1);
        h.Tap(Keys.Tab).For(0.5).ClickAt(h.Layout.Slots[12]).For(0.4).ClickAt(h.Layout.Slots[3]).For(0.4).Tap(Keys.Tab).For(0.6);
        p.Player.Train(Skill.Digging, 1_000_000);
        h.For(3);
        return ([.. heard], mixer.Counters);
    }
}
