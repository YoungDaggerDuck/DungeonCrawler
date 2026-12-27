// The renders for the owner (engine guide §10, the brief's "renders"): every take of every sound, every song
// once through and on past the seam where they loop, a short stretch of play as it is heard at the default
// volumes, and ten seconds stood in each natural place, written as WAV files to build/sounds/, with list.md saying what each is and how loud. As a sheet of
// pictures is looked at, these are listened to: a test that passes can still sound wrong.

using System.Globalization;
using System.Text;
using Engine;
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

        foreach (string name in Music.Songs.Select(song => song.Name))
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

        // Ten seconds stood in each natural place of seed 1, as heard at the default volumes: its song and what it gives
        // of itself (decision 0075).
        var places = new List<string>();
        var placeCounts = new List<string>();
        foreach ((string place, string what) in new[]
        {
            ("meadow", "a meadow: daylight's song, wind over the grass and birds far off"),
            ("grove", "a grove of blossom trees: daylight's song, wind, birds in the boughs and leaves rustling"),
            ("skywell", "a skywell: daylight's song, wind over its rim, its spring lapping, and a mudhop calling"),
            ("pond", "a pond in the dark: the cave's song, still water lapping, and two mudhops calling"),
            ("strand", "the island's strand: daylight's song, and the sea washing up its sand"),
        })
        {
            (float[] stood, MixCounters placeCounted) = Stood(bank, songs, place);
            double step = Measure.LargestStep(stood, 2), peak = Measure.Peak(stood);
            Write($"places/{place}.wav", stood, 2, $"ten seconds stood in {what}, at the default volumes", places);
            placeCounts.Add(string.Create(CultureInfo.InvariantCulture,
                $"{place}: {placeCounted.MostVoices} voices at the most, {placeCounted.GaveWay} gave way, the limiter {placeCounted.MostLimiterDb:F1} dB down at the most, the largest step between samples {step:F3} of a peak of {peak:F3}"));
            Check.That(peak is > 0.02 and <= Limiter.Ceiling && placeCounted.Clamped == 0, $"Stood in a {place}, it is heard, inside full scale ({peak:F2}).");
            Check.That(placeCounted.GaveWay == 0 && placeCounted.Dropped == 0, $"Stood in a {place}, no voice gave way and no order was dropped.");
            Check.That(step < 0.5 * peak, $"Stood in a {place}, nothing clicks: no step between samples is half its peak ({step:F3} of {peak:F3}).");
        }

        var text = new StringBuilder();
        text.AppendLine("# The renders");
        text.AppendLine();
        text.AppendLine("Every take of every sound, both songs, and a stretch of play, as WAV files (48 kHz, 16-bit). Made by");
        text.AppendLine("`SoundRenderTests` in `tools/check.sh`. Synthesized in code, nothing recorded; the melodies are our own.");
        text.AppendLine();
        text.AppendLine("| File | What it is | Length | Peak | Loudness (RMS) |");
        text.AppendLine("| --- | --- | --- | --- | --- |");
        foreach (string line in play.Concat(places).Concat(music).Concat(effects)) text.AppendLine(line);
        text.AppendLine();
        text.AppendLine(string.Create(CultureInfo.InvariantCulture,
            $"In the stretch of play the mixer's counters said: {counted.MostVoices} voices at the most, the limiter {counted.MostLimiterDb:F1} dB down at the most, {counted.Clamped} samples held at full scale, {counted.Dropped} orders dropped."));
        text.AppendLine();
        text.AppendLine("Stood in the places: " + string.Join("; ", placeCounts) + ".");
        File.WriteAllText(Path.Combine(Folder, "list.md"), text.ToString());

        int takes = bank.All.Sum(s => s.Takes.Count);
        Check.Equal(takes, Directory.GetFiles(Path.Combine(Folder, "effects"), "*.wav").Length, "Every take of every sound is rendered.");
        Check.That(Music.Songs.All(song => File.Exists(Path.Combine(Folder, "music", song.Name + ".wav"))), "Every song is rendered.");
        Check.That(Measure.Peak(heard) is > 0.05 and <= Limiter.Ceiling, $"The stretch of play is heard, inside full scale ({Measure.Peak(heard):F2}).");
        Check.That(counted.MostVoices > 1 && counted.Clamped == 0 && counted.Dropped == 0, $"The counters count the stretch of play ({counted.MostVoices} voices at the most).");
        foreach (string file in Directory.GetFiles(Folder, "*.wav", SearchOption.AllDirectories))
        {
            byte[] bytes = File.ReadAllBytes(file);
            Check.That(BitConverter.ToInt16(bytes, bytes.Length - 2) == 0, $"{Path.GetFileName(file)} ends in silence, so it does not click as it ends.");
        }
        Check.Equal(takes + Music.Songs.Count() + 1 + places.Count, File.ReadAllLines(Path.Combine(Folder, "list.md")).Count(l => l.StartsWith("| `", StringComparison.Ordinal)), "The list names every file.");
    }

    // Seed 1's world, the player gone to the nearest place of a name and stood there while its name and song settle,
    // then ten seconds of it heard through the window's code at the default volumes.
    static (float[] Heard, MixCounters Counted) Stood(SoundBank bank, SongBook songs, string place)
    {
        var mixer = new Mixer(bank, songs);
        var scape = new Soundscape(bank, mixer, 4);
        scape.SetVolumes(Settings.DefaultMusic, Settings.DefaultSounds);
        GameSession session = NewGame.Start(1);
        session.Spawning.Quiet = true;
        var h = new Hands(session, sound: scape);
        var heard = new List<float>();
        var block = new float[Mixer.Block * 2];
        long owed = 0;
        bool keep = false;
        h.AfterFrame = _ =>
        {
            for (owed += Tape.Rate / 60; owed >= Mixer.Block; owed -= Mixer.Block)
            {
                mixer.Render(block);
                if (keep) heard.AddRange(block);
            }
        };
        h.For(0.3).Say($"/go {place}").For(0.5);
        // The critters a player finds there (decision 0074), put on its banks as the director would bring them: two
        // mudhops at a pond and one at a skywell, on the silt nearest the player.
        int hops = place switch { "pond" => 2, "skywell" => 1, _ => 0 };
        int px = Num.FloorToInt(session.Player.Body.X / World.TS), py = Num.FloorToInt(session.Player.Body.Y / World.TS);
        var banks = new List<(int X, int Y)>();
        for (int y = py - 8; y <= py + 8; y++)
            for (int x = px - 8; x <= px + 8; x++)
                if (session.World.GetTile(TileLayer.Ground, x, y) is Tiles.Silt or Tiles.SkySilt && !Body.Blocked(session.World, x, y)) banks.Add((x, y));
        foreach ((int x, int y) in banks.OrderBy(b => Math.Abs(b.X - px) + Math.Abs(b.Y - py)).Where((_, i) => i % 5 == 0).Take(hops))
            session.Mobs.Spawn(Creatures.Mudhop, (x + 0.5) * World.TS, (y + 0.5) * World.TS);
        Check.That(session.Mobs.All.Count(m => m.Kind.Id == Creatures.Mudhop) == hops, $"Stood in a {place}, {hops} mudhops are on its banks.");
        h.For(3);
        keep = true;
        int calls = scape.Calls;
        h.For(10);
        Check.That(hops == 0 || scape.Calls > calls, $"Stood in a {place}, its mudhops are heard calling ({scape.Calls - calls} calls in ten seconds).");
        return ([.. heard], mixer.Counters);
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
