// Songs as text (engine guide §10): every bar is counted, so a slip fails to load at once, naming the part and
// the bar; notes and chords are written by name; the arpeggio, the bass and the pad are drawn from the chords;
// the mixer plays a song as it goes, loops it, fades it out for another, and makes nothing as it does.

using Engine.Audio;
using Engine.Testing;

namespace Tests.Engine;

public static class SongTests
{
    static readonly Instrument Sine = new() { Name = "sine", Partials = [(1, 1, 0)], Attack = 0.01, Release = 0.05, Level = 0.3 };

    static string Text(string chords, string more = "") => $"tempo: 120\nbeat: 2\nbar: 4\nchords: {chords}\n{more}";

    static string Fails(string text)
    {
        try
        {
            Song.Parse("test", text);
            return "";
        }
        catch (SongException e)
        {
            return e.Message;
        }
    }

    [Test]
    public static void ABarTooLongOrTooShortFailsToLoadNamingTheBar()
    {
        string chordsShort = Fails(Text("C - - - | Am - - | F - - -"));
        Check.That(chordsShort.Contains("bar 2 of the chords has 3 steps; a bar has 4"), $"A bar of the chords too short is named: \"{chordsShort}\"");
        string notesLong = Fails(Text("C - - - | Am - - - | F - - -", "notes sine: C4 - - - | E4 - - - | F4 - - - G4"));
        Check.That(notesLong.Contains("bar 3 of the notes on line 5 has 5 steps; a bar has 4"), $"A bar of a melody too long is named, with its line: \"{notesLong}\"");
        string moreBars = Fails(Text("C - - - | Am - - -", "notes sine: C4 - - - | E4 - - - | F4 - - -"));
        Check.That(moreBars.Contains("has 3 bars, and the chords 2"), $"A melody of more bars than the chords is caught: \"{moreBars}\"");
        string longPattern = Fails(Text("C - - - | Am - - -", "arp sine 4: 1 2 3 2 | 1 2 3 2"));
        Check.That(longPattern.Contains("a pattern is one bar"), $"A pattern of two bars is caught: \"{longPattern}\"");
        string goesOn = Fails(Text("C - - -", "notes sine: C4 - - -\n| E4 - - -"));
        Check.That(goesOn.Contains("has 2 bars, and the chords 1"), $"A line that goes on with | adds bars to the part above it, and they are counted: \"{goesOn}\"");
        Check.That(Fails(Text("C - - - | Xm - - -")).Contains("bar 2 of the chords has \"Xm\", which is no chord"), "A chord of no name is named, with its bar.");
        Check.That(Fails(Text("C - - -", "notes sine: C4 - H4 -")).Contains("\"H4\", which is no note"), "A note of no name is named.");
        Check.That(Fails("tempo: 100\nbar: 4\nchords: C - - -").Contains("needs a tempo, a beat and a bar"), "A song without its beat is refused.");
        Check.That(Fails(Text("C - - -", "notes sine: - - C4 -")).Contains("begins with a hold"), "A hold with nothing sounding is a slip.");
        Check.Equal("", Fails(Text("C - - - | Am - - -", "notes sine: C4 - - - | E4 - - -")), "A song whose bars are all counted right loads.");
        foreach (string tempo in new[] { "Infinity", "1e300", "NaN", "-5", "0", "10", "500" })
            Check.That(Fails($"tempo: {tempo}\nbeat: 2\nbar: 4\nchords: C - - -").Contains("no number from 20 to 400"), $"A tempo of {tempo} fails to load.");
        Check.That(Fails("tempo: 100\nbeat: 2.7\nbar: 4\nchords: C - - -").Contains("no whole number"), "A beat that is not whole fails to load.");
        Check.That(Fails("tempo: 100\nbeat: 2\nbar: 0\nchords: C - - -").Contains("no whole number"), "A bar of no steps fails to load.");
        foreach (string gain in new[] { "Infinity", "NaN", "5", "-1" })
            Check.That(Fails(Text("C - - -", $"notes sine {gain}: C4 - - -")).Contains("no number from 0 to 4"), $"A gain of {gain} fails to load.");
        Check.That(Fails(Text("C - - -", "chords: F - - -")).Contains("a second part of chords"), "A second part of chords fails to load.");
        Check.Equal("", Fails(Text("C - - - |\n| Am - - - |", "notes sine: C4 - - - |\n| E4 - - -")), "A bar line ending one line and beginning the next is one bar line.");
        Check.Equal("", Fails(Text("C# - - - | F#m - - -  # a comment", "# a line of its own\nnotes sine: C#4 - - - | F#4 - - -  # sharps are notes")), "A sharp is part of a name; a comment begins a word with #.");

        string unknown = "";
        try { _ = new SongBook([Sine], [("x", Text("C - - -", "notes horn: C4 - - -"))]); }
        catch (SongException e) { unknown = e.Message; }
        Check.That(unknown.Contains("the instrument \"horn\", which is not in the book"), $"An instrument not in the book is named: \"{unknown}\"");
    }

    [Test]
    public static void TheBookKeepsItsOwnInstrumentsAndRefusesWhatCannotBePlayed()
    {
        // The book copies its instruments: one changed after the book is made changes nothing it plays.
        var bright = new Instrument { Name = "sine", Partials = [(1, 1, 0)], Level = 0.3 };
        var book = new SongBook([bright], [("one", Text("C - - -", "notes sine: A4 - - -"))]);
        float[] Played(SongBook b)
        {
            var mixer = new Mixer(new SoundBank([]), b);
            mixer.Post(MixOrder.Song(0));
            return Render(mixer, 0.3);
        }
        float[] before = Played(book);
        bright.Partials[0] = (3, 1, 0);
        Check.That(Played(book).SequenceEqual(before), "An instrument changed after the book was made changes nothing the book plays.");

        string Refused(Func<SongBook> make)
        {
            try { make(); return ""; }
            catch (SongException e) { return e.Message; }
        }
        Check.That(Refused(() => new SongBook([Sine with { Partials = [] }], [("x", Text("C - - -", "notes sine: A4 - - -"))])).Contains("cannot be played"), "An instrument with no partials is refused.");
        Check.That(Refused(() => new SongBook([Sine with { Level = double.NaN }], [("x", Text("C - - -", "notes sine: A4 - - -"))])).Contains("cannot be played"), "An instrument with a number not finite is refused.");

        // A score made by hand is held to what a song's text would make.
        Score good = Song.Parse("good", Text("C - - -", "notes sine: A4 - B4 -"));
        Check.Equal("", Refused(() => new SongBook([Sine], [good])), "A score as its text made it is taken.");
        Check.That(Refused(() => new SongBook([Sine], [new Score { Name = "fast", Tempo = 1e300, StepsPerBeat = 2, StepsPerBar = 4, Bars = 1, Instruments = good.Instruments, Notes = good.Notes }])).Contains("cannot be loaded"), "A score with a tempo no text could have is refused.");
        Check.That(Refused(() => new SongBook([Sine], [new Score { Name = "jumbled", Tempo = 120, StepsPerBeat = 2, StepsPerBar = 4, Bars = 1, Instruments = good.Instruments, Notes = [.. good.Notes.Reverse()] }])).Contains("cannot be loaded"), "A score whose notes are out of order is refused.");
        Check.That(Refused(() => new SongBook([Sine], [new Score { Name = "past", Tempo = 120, StepsPerBeat = 2, StepsPerBar = 4, Bars = 1, Instruments = good.Instruments, Notes = [good.Notes[0] with { Start = 4 }] }])).Contains("cannot be loaded"), "A score with a note past its end is refused.");
    }

    [Test]
    public static void NotesAndChordsAreWrittenByName()
    {
        Check.Equal(69, Song.Note("A4"), "A4 is note 69.");
        Check.Equal(60, Song.Note("C4"), "C4 is middle C, 60.");
        Check.Equal(78, Song.Note("F#5"), "F#5 is 78.");
        Check.Equal(58, Song.Note("Bb3"), "Bb3 is 58.");
        Check.Equal(null, Song.Note("C"), "A note needs its octave.");
        Check.That(Song.Chord("Dm")!.SequenceEqual([2, 5, 9]), "D minor is D, F and A.");
        Check.That(Song.Chord("Bbmaj7")!.SequenceEqual([10, 14, 17, 21]), "B flat major seventh is B flat, D, F and A.");
        Check.That(Song.Chord("F#7")!.SequenceEqual([6, 10, 13, 16]), "F sharp seventh has its flat seventh.");
        Check.That(Song.Chord("Asus4")!.SequenceEqual([9, 14, 16]), "A suspended fourth is A, D and E.");
    }

    [Test]
    public static void TheArpBassAndPadAreDrawnFromTheChords()
    {
        Score s = Song.Parse("drawn", Text("C - - - | Am - Dm -",
            "notes sine 0.9: C5 - - - | - - D5 .\narp sine 4 0.8: 1 2 3 4\nbass sine 2 0.5: 1 - 3 -\npad sine 3 0.7:"));
        Check.Equal(2, s.Bars, "Two bars.");
        Check.Equal(8, s.Steps, "Of four steps each.");
        Check.Equal(0.25, s.Seconds / s.Steps, "At 120 beats a minute and two steps a beat, a step is a quarter of a second.");

        SongNote[] melody = [.. s.Notes.Where(n => n.Gain == 0.9f)];
        Check.That(melody.Length == 2 && melody.Any(n => n.Pitch == 72 && n.Start == 0 && n.Length == 6), "A note held over the bar line lasts until the next thing written (C5, six steps).");
        Check.That(melody.Any(n => n.Pitch == 74 && n.Start == 6 && n.Length == 1), "A rest ends a note (D5, one step).");

        int[] arp = [.. s.Notes.Where(n => n.Gain == 0.8f).Select(n => n.Pitch)];
        Check.That(arp.Take(4).SequenceEqual([60, 64, 67, 72]), $"Over C the arpeggio climbs C4, E4, G4 and C5 (it is {string.Join(" ", arp)}).");
        Check.That(arp.Skip(4).Take(4).SequenceEqual([69, 72, 69, 74]), $"Over A minor (A4, C5) and then D minor (its fifth A4, its root an octave up D5) it follows the chord under each step (it is {string.Join(" ", arp)}).");

        SongNote[] bass = [.. s.Notes.Where(n => n.Gain == 0.5f)];
        Check.That(bass.Select(n => (n.Pitch, n.Length)).SequenceEqual([(36, 2), (43, 2), (45, 2), (45, 2)]), "The bass plays the root and the fifth of the chord under it (C2, G2; A2, and D minor's fifth A2), held as written.");

        SongNote[] pad = [.. s.Notes.Where(n => n.Gain == 0.7f)];
        Check.That(pad.Where(n => n.Start == 0).Select(n => (n.Pitch, n.Length)).SequenceEqual([(48, 4), (52, 4), (55, 4)]), "The pad holds C major for as long as it lasts.");
        Check.That(pad.Where(n => n.Start == 6).Select(n => n.Pitch).SequenceEqual([50, 53, 57]), "And D minor from where it comes in.");
        Check.That(s.Notes.Zip(s.Notes.Skip(1)).All(p => p.First.Start <= p.Second.Start), "The notes are in order of their start.");
    }

    static float[] Render(Mixer mixer, double seconds)
    {
        int blocks = (int)Math.Ceiling(seconds * Tape.Rate / Mixer.Block);
        var out_ = new float[blocks * Mixer.Block * 2];
        mixer.Render(out_);
        return out_;
    }

    [Test]
    public static void AMixerPlaysASongAsItGoesAndLoopsIt()
    {
        // One note at the first step of a song of one bar: it comes again each time the song loops.
        var book = new SongBook([Sine], [("one", "tempo: 120\nbeat: 2\nbar: 4\nchords: C - - -\nnotes sine: A4 . . .")]);
        var mixer = new Mixer(new SoundBank([]), book);
        mixer.Post(MixOrder.Song(0));
        float[] s = Measure.Channel(Render(mixer, 3.45), 0);
        double loop = book.Scores[0].Seconds;
        Check.Equal(1.0, loop, "The song is a second long.");
        foreach (int n in new[] { 0, 1, 2, 3 })
        {
            int at = (int)(n * loop * Tape.Rate);
            Check.That(Measure.Peak(s.AsSpan(Math.Max(0, at - 200), 150)) < 1e-6 || n == 0, $"Before pass {n + 1} begins, the note of the last has died away.");
            Check.That(Measure.Peak(s.AsSpan(at + 600, 2000)) > 0.1, $"Pass {n + 1} begins with its note, at {n * loop} s.");
        }
        double found = Measure.Pitch(s.AsSpan(Tape.At(0.05), Tape.At(0.15)), 100, 2000);
        Check.That(Math.Abs(Levels.Cents(found, 440)) < 2, $"A4 sounds at 440 Hz, within two cents ({found:F2}).");
        Check.That(mixer.Counters.Notes == 0 && mixer.SongNow == 0, "Between notes none sounds, and the song plays on.");
    }

    [Test]
    public static void ANoteStartsOnItsOwnSample()
    {
        // At 120 beats a minute and two steps a beat a step is 12,000 samples: a note on the second step begins
        // at sample 12,000 (a sine, so its first sample is 0), heard after the limiter's look ahead.
        var book = new SongBook([Sine], [("one", "tempo: 120\nbeat: 2\nbar: 4\nchords: C - - -\nnotes sine: . A4 . .")]);
        var mixer = new Mixer(new SoundBank([]), book);
        mixer.Post(MixOrder.Song(0));
        float[] s = Measure.Channel(Render(mixer, 0.5), 0);
        int first = Array.FindIndex(s, v => v != 0);
        Check.Equal(12000 + Limiter.Ahead + 1, first, "The note's first sound is the sample after its own, to the sample.");
    }

    [Test]
    public static void ASongAskedForWhileAnotherFadesLetsEveryNoteFadeOut()
    {
        Instrument held = Sine with { Name = "held", Release = 0.05 };
        var book = new SongBook([held], [
            ("a", "tempo: 30\nbeat: 1\nbar: 4\nchords: C - - -\nnotes held: A3 - - -"),
            ("b", "tempo: 30\nbeat: 1\nbar: 4\nchords: C - - -\nnotes held: A5 - - -"),
            ("c", "tempo: 30\nbeat: 1\nbar: 4\nchords: C - - -\nnotes held: E5 - - -"),
        ]);
        var mixer = new Mixer(new SoundBank([]), book);
        mixer.Post(MixOrder.Song(0));
        float[] before = Measure.Channel(Render(mixer, 1), 0);
        mixer.Post(MixOrder.Song(1));
        float[] first = Measure.Channel(Render(mixer, 0.3), 0);
        mixer.Post(MixOrder.Song(2)); // while the first is still fading
        float[] second = Measure.Channel(Render(mixer, 0.6), 0);

        double was = Strength(before.AsSpan(before.Length - Tape.At(0.5)), 220);
        double after = Strength(second.AsSpan(second.Length - Tape.At(0.1)), 220);
        double want = 1 - (0.3 + 0.55) / 2; // 0.85 s into a fade of 2 s, give or take a block
        Check.That(Math.Abs(after / was - want) < 0.05, $"The first song's note fades on through a second change of song, over its 2 s ({after / was:F3} of what it was, not {want:F3}).");
        double step = Math.Max(Measure.LargestStep(first), Measure.LargestStep(second));
        double bound = 2 * Math.PI * (220 + 880 + 659) / Tape.Rate * 0.3 + 0.005;
        Check.That(step < bound, $"Nothing clicks as the songs change twice within 2 s (largest step {step:F4}, bound {bound:F4}).");
        float[] gone = Measure.Channel(Render(mixer, 2), 0);
        Check.That(Strength(gone.AsSpan(gone.Length - Tape.At(0.2)), 220) < was * 0.01 && Strength(gone.AsSpan(gone.Length - Tape.At(0.2)), 880) < was * 0.01, "Once their fades are done, the first two songs are silent.");
    }

    // How strong a pitch is in a stretch: the size of a sine of it that the stretch holds.
    static double Strength(ReadOnlySpan<float> s, double hz)
    {
        double re = 0, im = 0, w = 2 * Math.PI * hz / Tape.Rate;
        int n = s.Length / (int)(Tape.Rate / 20) * (Tape.Rate / 20); // whole twentieths of a second: whole cycles of these pitches
        for (int i = 0; i < n; i++)
        {
            re += s[i] * Math.Cos(w * i);
            im += s[i] * Math.Sin(w * i);
        }
        return 2 * Math.Sqrt(re * re + im * im) / n;
    }

    [Test]
    public static void ANewSongFadesTheOldOneOutAndSilenceFadesItAll()
    {
        Instrument held = Sine with { Name = "held", Release = 0.05 };
        var book = new SongBook([held], [
            ("low", "tempo: 60\nbeat: 1\nbar: 4\nchords: C - - -\nnotes held: A3 - - -"),
            ("high", "tempo: 60\nbeat: 1\nbar: 4\nchords: C - - -\nnotes held: A5 - - -"),
        ]);
        var mixer = new Mixer(new SoundBank([]), book);
        mixer.Post(MixOrder.Song(0));
        Render(mixer, 1);
        mixer.Post(MixOrder.Song(1));
        float[] change = Measure.Channel(Render(mixer, 2.5), 0);
        Check.That(Measure.LargestStep(change) < 2 * Math.PI * 880 / Tape.Rate * 0.3 * 2 + 0.01, "The change of song does not click.");
        Check.That(Math.Abs(Levels.Cents(Measure.Pitch(change.AsSpan(Tape.At(2.2), Tape.At(0.2)), 100, 2000), 880)) < 2, "Once the old song has faded, only the new one is heard.");
        Check.Equal(1, mixer.SongNow, "The new song plays.");
        mixer.Post(MixOrder.Song(-1));
        float[] quiet = Measure.Channel(Render(mixer, 2.5), 0);
        Check.That(Measure.Peak(quiet.AsSpan(Tape.At(2.2))) == 0 && mixer.SongNow == -1 && mixer.Counters.Notes == 0, "Silence fades the song out, and then nothing sounds.");
        Check.That(Measure.LargestStep(quiet) < 2 * Math.PI * 880 / Tape.Rate * 0.3 + 0.01, "Fading out does not click.");
    }
}
