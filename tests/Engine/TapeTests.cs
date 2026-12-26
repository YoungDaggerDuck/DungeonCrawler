// The offline core of sound (engine guide §10): tapes, the gestures laid on them, takes made from seeds, and the
// measures every other test of sound stands on. The measures are tested first, on tones made here sample by
// sample, so that a test that trusts them trusts something proven.

using Engine;
using Engine.Audio;
using Engine.Testing;

namespace Tests.Engine;

public static class TapeTests
{
    // A tone of a pitch, a sample at a time: what the measures are checked against.
    static float[] Tone(double hz, double seconds, double size = 0.5, double second = 0)
    {
        var s = new float[(int)(seconds * Tape.Rate)];
        for (int i = 0; i < s.Length; i++)
        {
            double w = 2 * Math.PI * hz * i / Tape.Rate;
            s[i] = (float)(size * (Math.Sin(w) + second * Math.Sin(2 * w + 0.3)));
        }
        return s;
    }

    [Test]
    public static void ThePitchMeasureFindsATonesPitchWithinACent()
    {
        foreach (double hz in new[] { 55.0, 110, 261.63, 440, 987.77, 1650, 3000 })
        {
            double found = Measure.Pitch(Tone(hz, 0.2), 40, 4000);
            Check.That(Math.Abs(Levels.Cents(found, hz)) < 1, $"A tone of {hz} Hz measures within a cent of it (it measured {found:F3} Hz).");
        }
        // A strong second harmonic is not taken for the pitch, and its octave below is not either.
        double rich = Measure.Pitch(Tone(220, 0.2, 0.3, 1.2), 40, 4000);
        Check.That(Math.Abs(Levels.Cents(rich, 220)) < 1, $"A tone with a loud octave above it measures at its own pitch (it measured {rich:F3} Hz).");
        Check.Equal(0.0, Measure.Pitch(new float[9600], 40, 4000), "Silence has no pitch.");
    }

    [Test]
    public static void TheLoudnessMeasuresAgreeWithATone()
    {
        float[] tone = Tone(440, 0.5, 0.5);
        Check.That(Math.Abs(Measure.Peak(tone) - 0.5) < 1e-3, "A tone of size 0.5 peaks at 0.5.");
        Check.That(Math.Abs(Measure.Rms(tone) - 0.5 / Math.Sqrt(2)) < 1e-3, "A tone of size 0.5 has the root mean square of a sine.");
        Check.That(Math.Abs(Levels.ToDb(Levels.FromDb(-16)) + 16) < 1e-9, "Decibels go to a size and back.");
        Check.That(Math.Abs(Levels.FromSemitones(12) - 2) < 1e-12, "Twelve semitones up is twice as fast.");
        Check.That(Math.Abs(Levels.NoteHz(69) - 440) < 1e-9 && Math.Abs(Levels.NoteHz(57) - 220) < 1e-9, "Note 69 is A4 at 440 Hz, and 57 an octave below.");
    }

    [Test]
    public static void TheLargestStepIsWhatAClickIsMadeOf()
    {
        float[] smooth = Tone(200, 0.1, 1);
        double step = Measure.LargestStep(smooth);
        Check.That(step < 2 * Math.PI * 200 / Tape.Rate + 1e-4, "A sine's largest step is no more than its slope allows.");
        smooth[1000] += 0.5f;
        Check.That(Measure.LargestStep(smooth) > 0.45, "A sample knocked out of line is a step the measure finds.");
        var stereo = new float[] { 0, 0, 0.1f, 0.9f, 0.2f, 0.8f };
        Check.That(Math.Abs(Measure.LargestStep(stereo, 2) - 0.9) < 1e-6, "In stereo a step is measured within each channel, not across them.");
    }

    [Test]
    public static void ATingAndAKnockSoundAtThePitchTheirRecipeGives()
    {
        foreach (double hz in new[] { 330.0, 880, 1650 })
        {
            var ting = new Tape(0.6);
            Gestures.Ting(ting, 0, hz, 0.25, 1);
            // Measured once the bright partials above it have died away.
            double found = Measure.Pitch(ting.Samples.Slice(Tape.At(0.15), Tape.At(0.2)), 100, 4000);
            Check.That(Math.Abs(Levels.Cents(found, hz)) < 3, $"A ting at {hz} Hz measures within three cents of it (it measured {found:F2} Hz).");

            var knock = new Tape(0.3);
            Gestures.Knock(knock, 0, hz, 0.05, 1);
            double knocked = Measure.Pitch(knock.Samples.Slice(Tape.At(0.01), Tape.At(0.08)), 100, 4000);
            Check.That(Math.Abs(Levels.Cents(knocked, hz)) < 3, $"A knock at {hz} Hz measures within three cents of it (it measured {knocked:F2} Hz).");
        }
    }

    [Test]
    public static void PeakSetsTheLoudestSampleAndLeavesCleanEnds()
    {
        var t = new Tape(0.5);
        var h = new Mulberry32(5);
        Gestures.Knock(t, 0, 180, 0.03, 2, (1, 1, 1), (2.3, 0.5, 0.4));
        Gestures.Burst(t, 0, 0.02, 800, 5000, 3, h);
        Gestures.Grains(t, 0.01, 0.1, 30, 1500, 6000, 1, h);
        int before = t.Length;
        t.Peak(-12);
        Check.That(Math.Abs(Levels.ToDb(t.PeakLevel()) + 12) < 0.01, $"Peak(-12) leaves the loudest sample at -12 dB (it is {Levels.ToDb(t.PeakLevel()):F3}).");
        Check.That(t.Length < before, "Peak cuts off the silence at the end of a tape.");
        Check.Equal(0f, t[0], "A finished tape starts from silence.");
        Check.Equal(0f, t[t.Length - 1], "A finished tape ends in silence.");
        double near = Measure.LargestStep(t.Samples[^Tape.EndFade..]);
        Check.That(near < 0.05, $"A finished tape dies away smoothly at its end (its largest step there is {near:F4}).");
    }

    [Test]
    public static void EveryGestureStartsFromSilenceWhereverItIsLaid()
    {
        var h = new Mulberry32(9);
        var t = new Tape(0.4);
        Gestures.Knock(t, 0.1, 2000, 0.02, 1);
        Gestures.Ting(t, 0.1, 2000, 0.1, 1);
        Gestures.Burst(t, 0.1, 0.01, 200, 12000, 1, h);
        Gestures.Swish(t, 0.1, 0.1, 400, 3000, 1, h);
        Gestures.Grains(t, 0.1, 0.05, 20, 1000, 8000, 1, h);
        int at = Tape.At(0.1);
        for (int i = at - 10; i < at; i++) Check.Equal(0f, t[i], "Nothing is on the tape before the gestures' time.");
        Check.That(Math.Abs(t[at]) < 1e-6, "Every gesture begins at nothing.");
        Check.That(t.PeakLevel() > 0.1, "The gestures lay something on the tape.");
    }

    [Test]
    public static void ASwishSweepsAndABurstDiesAway()
    {
        var h = new Mulberry32(3);
        var burst = new Tape(0.2);
        Gestures.Burst(burst, 0, 0.05, 500, 8000, 1, h);
        double early = Measure.Rms(burst.Samples.Slice(0, Tape.At(0.01))), late = Measure.Rms(burst.Samples.Slice(Tape.At(0.05), Tape.At(0.01)));
        Check.That(late < early * 0.05, "A burst is 26 dB or more quieter at its length than at its start.");

        // A swish rising from 300 to 3000 Hz crosses zero far more often at its end than at its start.
        var swish = new Tape(0.3);
        Gestures.Swish(swish, 0, 0.3, 300, 3000, 1, h);
        int Crossings(int from, int count)
        {
            int n = 0;
            for (int i = from + 1; i < from + count; i++) if (swish[i - 1] < 0 != swish[i] < 0) n++;
            return n;
        }
        int first = Crossings(Tape.At(0.05), Tape.At(0.05)), last = Crossings(Tape.At(0.2), Tape.At(0.05));
        Check.That(last > first * 1.8, $"A swish from 300 to 3000 Hz is higher at its end ({last} crossings) than at its start ({first}).");
        Check.That(Measure.Rms(swish.Samples.Slice(Tape.At(0.1), Tape.At(0.03))) > Measure.Rms(swish.Samples.Slice(0, Tape.At(0.01))), "A swish swells from nothing.");
    }

    [Test]
    public static void TakesAreMadeFromSeedsAndTheSameEveryTime()
    {
        static Tape Rattle(Mulberry32 h)
        {
            var t = new Tape(0.2);
            Gestures.Grains(t, 0, 0.1, 25, 1000, 6000, 1, h);
            Gestures.Burst(t, 0, 0.01, 2000, 9000, 0.5, h);
            return t.Peak(-10);
        }
        SoundDef[] defs = [new("rattle", 3, Rattle, Stray: 0.5, Most: 2), new("tap", 1, _ => { var t = new Tape(0.05); Gestures.Knock(t, 0, 900, 0.01, 1); return t.Peak(-6); }, Ui: true)];
        var a = new SoundBank(defs);
        var b = new SoundBank(defs.Reverse());
        Sound ra = a.Named("rattle")!, rb = b.Named("rattle")!;
        Check.Equal(3, ra.Takes.Count, "A sound has the takes its recipe asks for.");
        for (int i = 0; i < 3; i++)
            Check.That(ra.Takes[i].Samples.SequenceEqual(rb.Takes[i].Samples), $"Take {i} is the same to the bit however the bank is made.");
        Check.That(!ra.Takes[0].Samples.SequenceEqual(ra.Takes[1].Samples), "Two takes of a sound differ.");
        Check.That(a.Named("tap")!.Ui && !ra.Ui && ra.Most == 2 && ra.Stray == 0.5, "A sound keeps how it is played.");
        Check.Equal(SoundBank.SeedOf("rattle", 1), SoundBank.SeedOf("rattle", 1), "A take's seed is the same every time.");
        Check.That(SoundBank.SeedOf("rattle", 0) != SoundBank.SeedOf("rattle", 1) && SoundBank.SeedOf("rattle", 0) != SoundBank.SeedOf("tap", 0), "Each take of each sound has a seed of its own.");
        Check.That(a.Named("nothing") == null, "A name not in the bank is answered with nothing.");
    }

    [Test]
    public static void AWavFileHoldsWhatWasWritten()
    {
        float[] s = [0, 0.5f, -0.5f, 1, -1, 2];
        byte[] wav = Wav.Encode(s, 2);
        Check.Equal(44 + s.Length * 2, wav.Length, "A WAV file is its 44-byte head and two bytes a sample.");
        Check.That(wav[0] == 'R' && wav[8] == 'W' && wav[36] == 'd', "It is marked RIFF, WAVE and data.");
        Check.Equal(2, (int)BitConverter.ToInt16(wav, 22), "It holds two channels.");
        Check.Equal(48000, BitConverter.ToInt32(wav, 24), "At 48 kHz.");
        Check.Equal((short)16384, BitConverter.ToInt16(wav, 44 + 2), "Half is written as half of full scale (rounded).");
        Check.Equal((short)32767, BitConverter.ToInt16(wav, 44 + 10), "What is beyond full scale is held at it.");
    }
}
