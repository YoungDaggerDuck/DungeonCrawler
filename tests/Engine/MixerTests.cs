// The mixer, offline (engine guide §10): the same orders before the same blocks give the same samples; a voice
// plays at the pitch it is asked for; nothing clicks as it starts, stops or gives way; never more than 48
// voices, and a sound's most kept by its oldest giving way; the limiter keeps a full house of loud sounds in
// [-1, 1]; the buses' volumes are heard; and the mixer's thread makes nothing and waits for nothing.

using Engine;
using Engine.Audio;
using Engine.Testing;

namespace Tests.Engine;

public static class MixerTests
{
    // A steady tone that starts and stops at full size: the worst a mixer can be given, as clicks go.
    static Tape Steady(double hz, double seconds, double size = 0.8)
    {
        var s = new float[(int)(seconds * Tape.Rate)];
        for (int i = 0; i < s.Length; i++) s[i] = (float)(size * Math.Cos(2 * Math.PI * hz * i / Tape.Rate));
        return new Tape(s);
    }

    // A bank of test sounds: 0 a long steady tone, 1 the same with a most of 2, 2 loud noise, 3 a ting.
    static SoundBank Bank() => new([
        new SoundDef("tone", 1, _ => Steady(200, 2)),
        new SoundDef("tone-most-2", 1, _ => Steady(200, 2), Most: 2),
        new SoundDef("noise", 2, h =>
        {
            var s = new float[Tape.Rate];
            for (int i = 0; i < s.Length; i++) s[i] = (float)(h.Next() * 2 - 1);
            return new Tape(s);
        }),
        new SoundDef("ting", 1, _ => { var t = new Tape(1); Gestures.Ting(t, 0, 440, 0.5, 1); return t.Peak(-6); }),
    ]);

    static float[] Blocks(Mixer mixer, int count)
    {
        var out_ = new float[count * Mixer.Block * 2];
        mixer.Render(out_);
        return out_;
    }

    // The largest step of a stereo stretch, from one sample to its next, in either channel.
    static double Step(float[] s, int fromSample, int toSample) => Measure.LargestStep(s, 2, fromSample, toSample);

    // How far a steady tone of a size, panned to the middle, may step between samples on its own.
    static double SlopeOf(double hz, double size) => 2 * Math.PI * hz / Tape.Rate * size * Math.Cos(Math.PI / 4);

    [Test]
    public static void TheSameOrdersBeforeTheSameBlocksGiveTheSameSamples()
    {
        SoundBank bank = Bank();
        var live = new Mixer(bank, logRoom: 4096);
        var heard = new float[400 * Mixer.Block * 2];

        // The mixer renders on a thread of its own while this one posts, as the game's does.
        var mixing = new Thread(() =>
        {
            for (int b = 0; b < 400; b++)
            {
                live.Render(heard.AsSpan(b * Mixer.Block * 2, Mixer.Block * 2));
                Thread.Yield();
            }
        });
        mixing.Start();
        var h = new Mulberry32(7);
        for (int i = 0; i < 300; i++)
        {
            live.Post(MixOrder.Play(h.Below(4), h.Below(2), h.Between(0.8, 1.25), h.Between(0.2, 1), h.Between(-1, 1)));
            if (i == 150) live.Post(MixOrder.Volume(Bus.Sounds, 0.4));
            if (i == 220) live.Post(MixOrder.StopAll(Bus.Sounds));
            Thread.SpinWait(2000);
        }
        mixing.Join();

        // The same orders, given offline before the blocks the live mixer carried them out in.
        var offline = new Mixer(bank);
        var again = new float[heard.Length];
        int next = 0;
        for (int b = 0; b < 400; b++)
        {
            while (next < live.Logged && live.LoggedAt(next).Block == b) offline.Post(live.LoggedAt(next++).Order);
            offline.Render(again.AsSpan(b * Mixer.Block * 2, Mixer.Block * 2));
        }
        Check.That(live.Logged > 0 && next == live.Logged, "Every order the live mixer carried out was given again offline.");
        Check.That(heard.AsSpan().SequenceEqual(again), "Offline, the same orders before the same blocks give the same samples, to the bit.");
        Check.That(Measure.Peak(heard) > 0.05, "Something was heard.");
    }

    [Test]
    public static void AVoicePlaysAtThePitchItIsAskedFor()
    {
        SoundBank bank = Bank();
        foreach (double semitones in new[] { -5.0, 0, 3, 7.5, 12 })
        {
            var mixer = new Mixer(bank);
            mixer.Post(MixOrder.Play(0, 0, Levels.FromSemitones(semitones), 0.5));
            float[] s = Measure.Channel(Blocks(mixer, 30), 0);
            double want = 200 * Levels.FromSemitones(semitones);
            double found = Measure.Pitch(s.AsSpan(Tape.At(0.05), Tape.At(0.1)), 50, 2000);
            Check.That(Math.Abs(Levels.Cents(found, want)) < 2, $"A tone of 200 Hz played {semitones} semitones up sounds at {want:F2} Hz, within two cents (it measured {found:F2}).");
        }
    }

    [Test]
    public static void NothingClicksAsItStartsStopsOrGivesWay()
    {
        SoundBank bank = Bank();
        double bound = SlopeOf(200, 0.8) + 0.012;

        // A start at full size, and a stop in the middle of the tone.
        var mixer = new Mixer(bank);
        float[] before = Blocks(mixer, 2);
        mixer.Post(MixOrder.Play(0, 0));
        float[] started = Blocks(mixer, 20);
        mixer.Post(MixOrder.StopAll(Bus.Sounds));
        float[] stopped = Blocks(mixer, 20);
        Check.That(Measure.Peak(before) == 0, "Nothing is heard before anything is played.");
        Check.That(Step(started, 0, started.Length / 2) < bound, $"A tone that starts at full size fades in without a click (largest step {Step(started, 0, started.Length / 2):F4}, bound {bound:F4}).");
        Check.That(Step(stopped, 0, stopped.Length / 2) < bound, $"A tone stopped in its middle fades out without a click (largest step {Step(stopped, 0, stopped.Length / 2):F4}).");
        Check.That(Measure.Peak(stopped.AsSpan(stopped.Length / 2)) == 0, "A stopped tone is silent once its fade is done.");
        Check.Equal(0, mixer.Counters.Voices, "A stopped voice is free again.");

        // A sound past its most: its oldest gives way, and the new one starts at full size in its place.
        mixer = new Mixer(bank);
        mixer.Post(MixOrder.Play(1, 0));
        float[] one = Blocks(mixer, 7);
        mixer.Post(MixOrder.Play(1, 0, gain: 0.9));
        float[] two = Blocks(mixer, 13);
        mixer.Post(MixOrder.Play(1, 0, gain: 0.8));
        float[] three = Blocks(mixer, 20);
        double largest = Math.Max(Step(one, 0, one.Length / 2), Math.Max(Step(two, 0, two.Length / 2), Step(three, 0, three.Length / 2)));
        Check.That(largest < 2 * bound, $"A voice giving way to another of its sound fades without a click (largest step {largest:F4}).");

        // A tape that ends short of silence is faded over its end.
        var raw = new SoundBank([new SoundDef("cut", 1, _ => Steady(200, 0.1))]);
        mixer = new Mixer(raw);
        mixer.Post(MixOrder.Play(0, 0));
        float[] cut = Blocks(mixer, 30);
        Check.That(Step(cut, 0, cut.Length / 2) < bound, $"A tape cut off at full size ends without a click (largest step {Step(cut, 0, cut.Length / 2):F4}).");
    }

    [Test]
    public static void NeverMoreThan48VoicesAndASoundsMostIsKeptByItsOldestGivingWay()
    {
        SoundBank bank = Bank();
        var mixer = new Mixer(bank);
        for (int i = 0; i < 100; i++)
        {
            mixer.Post(MixOrder.Play(0, 0, gain: 0.01));
            Blocks(mixer, 1);
            Check.That(mixer.Counters.Voices <= Mixer.MostVoices, $"After {i + 1} plays no more than 48 voices sound (there are {mixer.Counters.Voices}).");
        }
        Check.Equal(Mixer.MostVoices, mixer.Counters.MostVoices, "A hundred long sounds fill all 48 voices, and no more.");
        Check.Equal(0, mixer.Counters.Dropped, "Each sound took the place of the oldest; none was dropped.");

        // A sound with a most of two, played five times a block apart at five pitches: the oldest give way,
        // and the two left are the last two played.
        foreach (int apart in new[] { 1, 0 })
        {
            mixer = new Mixer(bank);
            for (int i = 0; i < 5; i++)
            {
                mixer.Post(MixOrder.Play(1, 0, rate: 1 + i * 0.5, gain: 0.5)); // quiet enough that the limiter is not in it
                if (apart > 0) Blocks(mixer, apart);
            }
            Blocks(mixer, 4);
            Check.Equal(2, mixer.Counters.Voices, $"A sound with a most of two has two voices once the others have given way ({(apart > 0 ? "played a block apart" : "played at once")}).");
            float[] s = Measure.Channel(Blocks(mixer, 20), 0);
            double size = 0.5 * 0.8 * Math.Cos(Math.PI / 4);
            for (int i = 0; i < 5; i++)
            {
                double strength = Strength(s, 200 * (1 + i * 0.5));
                bool left = i >= 3;
                Check.That(left ? Math.Abs(strength - size) < 0.02 : strength < 0.01,
                    $"The sound played {i + 1}th {(left ? "is" : "is not")} heard ({(apart > 0 ? "a block apart" : "at once")}; strength {strength:F3}).");
            }
        }
    }

    // How strong a pitch is in a stretch: the size of a sine of it that the stretch holds.
    static double Strength(float[] s, double hz)
    {
        double re = 0, im = 0, w = 2 * Math.PI * hz / Tape.Rate;
        int n = Tape.At(0.1);
        for (int i = 0; i < n; i++)
        {
            re += s[i] * Math.Cos(w * i);
            im += s[i] * Math.Sin(w * i);
        }
        return 2 * Math.Sqrt(re * re + im * im) / n;
    }

    [Test]
    public static void TheLimiterKeepsAFullHouseOfLoudSoundsInsideFullScale()
    {
        SoundBank bank = Bank();
        var mixer = new Mixer(bank);
        var h = new Mulberry32(1);
        float[] all = [];
        for (int i = 0; i < 60; i++)
        {
            mixer.Post(MixOrder.Play(i % 2 == 0 ? 0 : 2, i & 1, 1 + i % 5 * 0.1, 1, h.Between(-1, 1)));
            if (i % 6 == 0) all = [.. all, .. Blocks(mixer, 1)];
        }
        all = [.. all, .. Blocks(mixer, 100)];
        MixCounters c = mixer.Counters;
        Check.That(Measure.Peak(all) <= Limiter.Ceiling + 1e-6, $"With 48 loud sounds at once nothing leaves the limiter above its ceiling (peak {Measure.Peak(all):F5}).");
        Check.Equal(0, c.Clamped, "Nothing had to be held at full scale after the limiter.");
        Check.That(c.MostLimiterDb > 20, $"The limiter was made to work hard ({c.MostLimiterDb:F1} dB) and the counter says so.");

        // A crowd that comes in over a sound already playing turns it down in a straight line, not with a click.
        var crowd = new Mixer(bank);
        crowd.Post(MixOrder.Play(0, 0, 1, 0.6));
        float[] alone = Blocks(crowd, 10);
        for (int i = 0; i < 12; i++) crowd.Post(MixOrder.Play(0, 0, 1, 1));
        float[] joined = Blocks(crowd, 10);
        double step = Math.Max(Step(alone, 0, alone.Length / 2), Step(joined, 0, joined.Length / 2));
        Check.That(crowd.Counters.MostLimiterDb > 15, "A crowd of loud tones makes the limiter work.");
        double ceilingSlope = 2 * Math.PI * 200 / Tape.Rate * Limiter.Ceiling;
        Check.That(step < ceilingSlope * 2.2, $"Nothing clicks as a crowd comes in over a sound (largest step {step:F4}).");

        // The limiter alone, given a step of a sound far too loud: it turns what plays before the step down in a
        // straight line over its look ahead, so the turning down is not a click of its own.
        var limiter = new Limiter();
        var block = new float[1024 * 2];
        for (int i = 0; i < 1024; i++)
        {
            float v = i < 600 ? (float)(0.4 * Math.Cos(2 * Math.PI * 200 * i / Tape.Rate)) : 5f;
            block[i * 2] = block[i * 2 + 1] = v;
        }
        limiter.Process(block);
        double turning = Measure.LargestStep(block, 2, Limiter.Ahead + 1, 600 + Limiter.Ahead - 1);
        Check.That(turning < 0.4 / Limiter.Ahead + SlopeOf(200, 0.4) / Math.Cos(Math.PI / 4) + 1e-3, $"The limiter turns down in a straight line over its look ahead (largest step {turning:F4}).");
        Check.That(Math.Abs(block[(600 + Limiter.Ahead + 10) * 2] - Limiter.Ceiling) < 1e-4, "The loud step leaves the limiter at its ceiling.");

        // Alone, a quiet sound passes untouched, only later by the limiter's look ahead.
        var quiet = new Mixer(bank);
        quiet.Post(MixOrder.Play(3, 0, 1, 0.5));
        float[] q = Blocks(quiet, 40);
        Check.That(quiet.Counters.MostLimiterDb == 0, "The limiter leaves a quiet sound alone.");
        Check.That(Measure.Peak(q.AsSpan(0, Limiter.Ahead * 2)) == 0, "What the limiter lets out is held back by its look ahead.");
    }

    [Test]
    public static void ABusVolumeIsHeardAndMovesWithoutAClick()
    {
        SoundBank bank = Bank();
        var full = new Mixer(bank);
        full.Post(MixOrder.Play(0, 0));
        var half = new Mixer(bank);
        half.Post(MixOrder.Volume(Bus.Sounds, 0.5));
        half.Post(MixOrder.Play(0, 0));
        float[] a = Blocks(full, 40), b = Blocks(half, 40);
        double ratio = Measure.Rms(b.AsSpan(20 * Mixer.Block * 2)) / Measure.Rms(a.AsSpan(20 * Mixer.Block * 2));
        Check.That(Math.Abs(ratio - 0.5) < 0.01, $"The sounds bus at half volume is half as loud (it is {ratio:F3}).");

        full.Post(MixOrder.Volume(Bus.Sounds, 0));
        float[] down = Blocks(full, 20);
        Check.That(Step(down, 0, down.Length / 2) < SlopeOf(200, 0.8) + 0.01, "A volume turned all the way down moves without a click.");
        Check.That(Measure.Peak(down.AsSpan(down.Length / 2)) == 0, "A bus at no volume is silent.");

        // A mixer begun at a volume plays at it from its first sample, with no glide down from full.
        var begun = new Mixer(bank, soundVolume: 0.5);
        begun.Post(MixOrder.Play(0, 0));
        float[] early = Blocks(begun, 2);
        var fullEarly = new Mixer(bank);
        fullEarly.Post(MixOrder.Play(0, 0));
        float[] fe = Blocks(fullEarly, 2);
        double earlyRatio = Measure.Rms(early) / Measure.Rms(fe);
        Check.That(Math.Abs(earlyRatio - 0.5) < 1e-3, $"A mixer begun at half volume is at half volume from the start ({earlyRatio:F4}).");

        var music = new Mixer(bank);
        music.Post(MixOrder.Volume(Bus.Music, 0));
        music.Post(MixOrder.Play(0, 0));
        Check.That(Measure.Peak(Blocks(music, 20).AsSpan(10 * Mixer.Block * 2)) > 0.3, "The music's volume does not touch the sounds.");
    }

    [Test]
    public static void TheMixersThreadMakesNothingAsItRuns()
    {
        SoundBank bank = Bank();
        var flute = new Instrument { Name = "flute", Partials = [(1, 1, 0), (2, 0.2, 0.5)], Detune = 8, VibratoCents = 10, Breath = 0.1, Corner = 3000 };
        var songs = new SongBook([flute], [
            ("a", "tempo: 240\nbeat: 2\nbar: 4\nchords: C - Am - | F - G7 -\nnotes flute: C5 E5 - G5 | A5 - . F5\narp flute 4: 1 2 3 4\npad flute 3:"),
            ("b", "tempo: 200\nbeat: 2\nbar: 4\nchords: Dm - - -\nnotes flute: D5 - F5 A5"),
        ]);
        var mixer = new Mixer(bank, songs);
        var block = new float[Mixer.Block * 2];
        void Run(int blocks)
        {
            for (int b = 0; b < blocks; b++)
            {
                mixer.Post(MixOrder.Play(b % 4, b & 1, 1 + b % 3 * 0.1, 0.5, (b % 7 - 3) / 3.0));
                if (b % 50 == 0) mixer.Post(MixOrder.Volume(Bus.Sounds, b % 100 == 0 ? 0.5 : 1));
                if (b % 90 == 0) mixer.Post(MixOrder.StopAll(Bus.Sounds));
                if (b % 120 == 0) mixer.Post(MixOrder.Song(b / 120 % 3 - 1)); // a song, another, silence, in turn
                mixer.Render(block);
                _ = mixer.Counters;
            }
        }
        Run(300); // once through every path first
        long before = GC.GetAllocatedBytesForCurrentThread();
        Run(1000);
        long made = GC.GetAllocatedBytesForCurrentThread() - before;
        Check.Equal(0L, made, "A thousand blocks with orders, voices giving way, stops, volumes and songs that change make nothing.");
    }

    [Test]
    public static void AFullQueueRefusesAnOrderRatherThanWait()
    {
        var queue = new OrderQueue(4);
        for (int i = 0; i < 4; i++) Check.That(queue.TryPost(MixOrder.Play(i, 0)), "A queue takes orders while it has room.");
        Check.That(!queue.TryPost(MixOrder.Play(9, 0)), "A full queue refuses the next order at once.");
        Check.That(queue.TryTake(out MixOrder first) && first.Sound == 0, "Orders come out in the order they went in.");
        Check.That(queue.TryPost(MixOrder.Play(5, 0)), "A place taken out is room again.");

        var songs = new SongBook([new Instrument { Name = "sine", Partials = [(1, 1, 0)] }], [("s", "tempo: 60\nbeat: 1\nbar: 1\nchords: C\nnotes sine: A4")]);
        var mixer = new Mixer(Bank(), songs);
        for (int i = 0; i < 1100; i++) mixer.Post(MixOrder.Play(3, 0, gain: 0));
        Check.Equal(1100 - 1024, mixer.Counters.Dropped, "Posting to a full mixer drops the orders past its room, counts them, and does not wait.");
        // What is a setting, not an event, is never lost to a full queue: the latest asked for is had.
        mixer.Post(MixOrder.Volume(Bus.Sounds, 0.2));
        mixer.Post(MixOrder.Volume(Bus.Sounds, 0.3));
        mixer.Post(MixOrder.Song(0));
        mixer.Render(new float[Mixer.Block * 2 * 10]);
        Check.Equal(0, mixer.SongNow, "A song asked for while the queue is full plays.");
        // The music's stop is a setting too: a song and a stop come in the order asked, in one block.
        mixer.Post(MixOrder.StopAll(Bus.Music));
        mixer.Render(new float[Mixer.Block * 2]);
        Check.Equal(-1, mixer.SongNow, "A stop of the music, asked for, stops it.");
        mixer.Post(MixOrder.Song(0));
        mixer.Post(MixOrder.StopAll(Bus.Music));
        mixer.Render(new float[Mixer.Block * 2]);
        Check.Equal(-1, mixer.SongNow, "A song asked for and then a stop, before one block: the stop, asked last, wins.");
        mixer.Post(MixOrder.StopAll(Bus.Music));
        mixer.Post(MixOrder.Song(0));
        mixer.Render(new float[Mixer.Block * 2]);
        Check.Equal(0, mixer.SongNow, "A stop and then a song: the song, asked last, plays.");
        Check.Equal(-1, MixOrder.Song(-2).Sound, "Any song number below 0 is the one silence, never the mixer's own quick stop.");
        var log = new Mixer(Bank(), songs, logRoom: 2000);
        for (int i = 0; i < 1100; i++) log.Post(MixOrder.Play(3, 0, gain: 0));
        log.Post(MixOrder.Volume(Bus.Sounds, 0.2));
        log.Post(MixOrder.Volume(Bus.Sounds, 0.3));
        log.Render(new float[Mixer.Block * 2]);
        MixOrder[] volumes = [.. Enumerable.Range(0, log.Logged).Select(i => log.LoggedAt(i).Order).Where(o => o.Kind == MixKind.Volume)];
        Check.That(volumes.Length == 1 && Math.Abs(volumes[0].Gain - 0.3) < 1e-6, "Of two volumes asked for before a block, the latest is carried out, and written down for the offline mixer.");

        // Orders posted from one thread while another takes them: none lost, none twice, in order.
        var shared = new OrderQueue(64);
        const int Count = 200_000;
        long sum = 0, taken = 0;
        int last = -1;
        bool inOrder = true;
        var taker = new Thread(() =>
        {
            while (taken < Count)
            {
                if (!shared.TryTake(out MixOrder o)) continue;
                inOrder &= o.Sound == last + 1;
                last = o.Sound;
                sum += o.Sound;
                taken++;
            }
        });
        taker.Start();
        for (int i = 0; i < Count;) if (shared.TryPost(MixOrder.Play(i, 0))) i++;
        taker.Join();
        Check.That(inOrder && sum == (long)Count * (Count - 1) / 2, "Between two threads every order arrives once, in order.");
    }

    [Test]
    public static void TheCodeOfSoundNeverWaits()
    {
        // The mixer's and the device's code hold no lock and never sleep or wait: neither thread waits for the other.
        string[] folders = [Repo.PathOf("src", "Engine.Core", "Audio"), Repo.PathOf("src", "Engine.Fna", "Audio")];
        string[] waits = ["Monitor.", ".Wait(", "Thread.Sleep", "SpinWait", "Semaphore", "Mutex", "ManualResetEvent", "AutoResetEvent", ".Join("];
        foreach (string folder in folders.Where(Directory.Exists))
            foreach (string file in Directory.EnumerateFiles(folder, "*.cs"))
            {
                string code = string.Join('\n', File.ReadAllLines(file).Select(line => line.Split("//")[0]));
                Check.That(!System.Text.RegularExpressions.Regex.IsMatch(code, @"\block\s*\("), $"{Path.GetFileName(file)} takes no lock.");
                foreach (string wait in waits)
                    Check.That(!code.Contains(wait), $"{Path.GetFileName(file)} never waits ({wait}).");
            }
    }
}
