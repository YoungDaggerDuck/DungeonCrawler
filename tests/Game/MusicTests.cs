// The game's music (engine guide §10): its instruments play at the pitch of their notes, both pieces load and
// loop without a seam, and the soundscape plays the title's song on the title and the cave's in a world.

using Engine.Audio;
using Engine.Input;
using Engine.Testing;
using Game.Art;
using Game.Audio;
using Game.Client;
using Game.Sim;

namespace Tests.Game;

public static class MusicTests
{
    static readonly Lazy<SongBook> Book = new(Music.Make);

    static float[] Render(Mixer mixer, double seconds)
    {
        int blocks = (int)Math.Ceiling(seconds * Tape.Rate / Mixer.Block);
        var out_ = new float[blocks * Mixer.Block * 2];
        mixer.Render(out_);
        return Measure.Channel(out_, 0);
    }

    [Test]
    public static void EveryInstrumentPlaysAtThePitchOfItsNote()
    {
        foreach (Instrument instrument in Music.Instruments)
            foreach (string note in new[] { "A3", "A4", "E5" })
            {
                var book = new SongBook(Music.Instruments, [("one", $"tempo: 60\nbeat: 1\nbar: 4\nchords: C - - -\nnotes {instrument.Name}: {note} - - -")]);
                var mixer = new Mixer(new SoundBank([]), book);
                mixer.Post(MixOrder.Song(0));
                float[] s = Render(mixer, 2.2);
                double want = Levels.NoteHz(Song.Note(note)!.Value);
                double found = Measure.Pitch(s.AsSpan(Tape.At(1.4), Tape.At(0.4)), want * 0.6, want * 1.6);
                Check.That(Math.Abs(Levels.Cents(found, want)) < 3, $"The {instrument.Name}'s {note} sounds at {want:F2} Hz, within three cents (it measured {found:F2}).");
            }
    }

    [Test]
    public static void BothPiecesLoadAndLoopWithoutASeam()
    {
        SongBook book = Book.Value;
        foreach (string name in new[] { Music.Title, Music.Cave })
        {
            int song = book.Named(name);
            Score score = book.Scores[song];
            Check.That(score.Seconds is > 30 and < 90, $"The {name}'s song is a piece of some length ({score.Seconds:F1} s before it loops).");
            var mixer = new Mixer(new SoundBank([]), book);
            mixer.Post(MixOrder.Song(song));
            float[] s = Render(mixer, score.Seconds + 8);
            int seam = (int)Math.Round(score.Seconds * Tape.Rate);

            // No click at the seam: no step there larger than the music makes anywhere in the seconds before it.
            double atSeam = Measure.LargestStep(s, 1, seam - Tape.At(0.05), seam + Tape.At(0.05));
            double before = Measure.LargestStep(s, 1, seam - Tape.At(8), seam - Tape.At(0.05));
            Check.That(atSeam <= before * 1.1, $"The {name}'s song steps no more where it loops ({atSeam:F4}) than in the eight seconds before ({before:F4}).");

            // No gap: the half second after the seam is as full as the half second before.
            double rmsBefore = Measure.Rms(s.AsSpan(seam - Tape.At(0.5), Tape.At(0.5))), rmsAfter = Measure.Rms(s.AsSpan(seam, Tape.At(0.5)));
            Check.That(rmsAfter > rmsBefore * 0.4 && rmsAfter > 0.005, $"The {name}'s song goes on through the seam (RMS {rmsBefore:F4} before, {rmsAfter:F4} after).");

            // The second time through is the first again, once what rang over the seam has died away.
            ReadOnlySpan<float> first = s.AsSpan(Tape.At(4), Tape.At(3)), second = s.AsSpan(seam + Tape.At(4), Tape.At(3));
            double both = 0, a = 0, b = 0;
            for (int i = 0; i < first.Length; i++)
            {
                both += first[i] * second[i];
                a += first[i] * first[i];
                b += second[i] * second[i];
            }
            double alike = both / Math.Sqrt(a * b);
            Check.That(alike > 0.98, $"The {name}'s song is the same the second time through (alike {alike:F4}).");
            Check.Equal(0, mixer.NotesDropped, $"The {name}'s song never wants more notes at once than there are.");
            Check.That(Measure.Peak(s) < 0.9, $"The {name}'s song is never near full scale on its own ({Measure.Peak(s):F2}).");
        }
    }

    [Test]
    public static void TheTitlePlaysItsSongAndAWorldTheCaves()
    {
        var mixer = new Mixer(new SoundBank([]), Book.Value);
        var scape = new Soundscape(mixer.Bank, mixer, 1);
        using var temp = new TempFolder("music");
        var running = new Running(new Options { DataFolder = temp.Folder }, new ArtLibrary(), 1280, 720, () => 1, sound: scape);
        Check.Equal(Music.Title, scape.Song, "On the title the title's song is chosen.");
        mixer.Render(new float[Mixer.Block * 2]);
        Check.Equal(Book.Value.Named(Music.Title), mixer.SongNow, "And the mixer plays it.");

        var h = new Hands(NewGame.Start(1), sound: scape);
        Check.Equal(Music.Cave, scape.Song, "In a world the cave's song is chosen.");
        mixer.Render(new float[Mixer.Block * 2]);
        Check.Equal(Book.Value.Named(Music.Cave), mixer.SongNow, "And the mixer plays it, the title's fading out.");
        _ = running;
        _ = h;
    }
}
