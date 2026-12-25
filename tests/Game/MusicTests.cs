// The game's music (engine guide §10): its instruments play at the pitch of their notes, both pieces load and
// loop without a seam, and the soundscape plays the title's song on the title and, in a world, the felt biome's (the
// cave's where it names none).

using Engine.Audio;
using Engine.Input;
using Engine.Testing;
using Game.Art;
using Game.Audio;
using Game.Client;
using Game.Content;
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
    public static void EveryPieceLoadsAndLoopsWithoutASeam()
    {
        SongBook book = Book.Value;
        Check.Equal(9, Music.Songs.Count(), "The book holds the title's song, the cave's, daylight's, the waking stone's, the Blushgrove's, the tavern's two and the Stranger's two.");
        // Daylight's is the cave's relative major at the cave's own pulse: the move between them is a change of light
        // (decision 0075).
        Check.Equal(book.Scores[book.Named(Music.Cave)].Tempo, book.Scores[book.Named(Music.Daylight)].Tempo, "Daylight's song goes at the cave's pulse.");
        foreach (string name in Music.Songs.Select(song => song.Name))
        {
            int song = book.Named(name);
            Score score = book.Scores[song];
            // The Blushgrove's goes round twice as seldom as the others: it is a place one stays in (decision 0137).
            Check.That(score.Seconds > 30 && score.Seconds < (name == Music.Blushgrove ? 125 : 90), $"The {name}'s song is a piece of some length ({score.Seconds:F1} s before it loops).");
            var mixer = new Mixer(new SoundBank([]), book);
            mixer.Post(MixOrder.Song(song));
            float[] s = Render(mixer, score.Seconds + 8);
            int seam = (int)Math.Round(score.Seconds * Tape.Rate);

            // The seam is like any bar line: the song looped is, to the sample, the song written out twice over.
            var twice = new Score
            {
                Name = name + "-twice", Tempo = score.Tempo, StepsPerBeat = score.StepsPerBeat, StepsPerBar = score.StepsPerBar,
                Bars = score.Bars * 2, Instruments = score.Instruments,
                Notes = [.. score.Notes, .. score.Notes.Select(n => n with { Start = n.Start + score.Steps })],
            };
            var written = new Mixer(new SoundBank([]), new SongBook(Music.Instruments, [twice]));
            written.Post(MixOrder.Song(0));
            float[] w = Render(written, score.Seconds + 8);
            double most = 0;
            for (int i = 0; i < s.Length; i++) most = Math.Max(most, Math.Abs(s[i] - w[i]));
            Check.That(most < 1e-6, $"The {name}'s song looped is the same as written out twice, across the seam ({most:E1} apart at the most).");

            // No gap: the half second after the seam is as full as the half second before.
            double rmsBefore = Measure.Rms(s.AsSpan(seam - Tape.At(0.5), Tape.At(0.5))), rmsAfter = Measure.Rms(s.AsSpan(seam, Tape.At(0.5)));
            Check.That(rmsAfter > rmsBefore * 0.4 && rmsAfter > 0.005, $"The {name}'s song goes on through the seam (RMS {rmsBefore:F4} before, {rmsAfter:F4} after).");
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
        var running = new Running(new Options { DataFolder = temp.Folder, Exact = true }, new ArtLibrary(), 1280, 720, TestLuck.Never, () => 1, sound: scape);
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

    [Test]
    public static void TheSongIsTheFeltBiomes()
    {
        // The game's tables with mossdeep given the title's song, the only other there is: every biome of the game plays
        // the cave's for now.
        WorldTables tables = WorldTables.Game with
        {
            Biomes = [.. WorldTables.Game.Biomes.Select(b => b.Name == "mossdeep" ? b with { Song = Music.Title } : b)],
        };
        var mixer = new Mixer(new SoundBank([]), Book.Value);
        var scape = new Soundscape(mixer.Bank, mixer, 1);
        var h = new Hands(NewGame.Start(1, tables: tables), sound: scape);
        h.Session.Spawning.Quiet = true;
        Check.Equal(Music.Cave, scape.Song, "At the start, in the hollows, which name no song: the cave's.");

        h.Say("/go mossdeep");
        h.For(0.9);
        Check.Equal(Music.Cave, scape.Song, "Under a second in mossdeep, the song has not changed: it settles as the name does.");
        h.For(0.2);
        Check.Equal(Music.Title, scape.Song, "After a second there, mossdeep's own song plays.");
        mixer.Render(new float[Mixer.Block * 2]);
        Check.Equal(Book.Value.Named(Music.Title), mixer.SongNow, "And the mixer plays it.");

        h.Say("/go start");
        h.For(1.1);
        Check.Equal(Music.Cave, scape.Song, "Back at the start, the cave's again.");

        // A world begun in a biome with a song of its own plays it from the first frame.
        WorldTables hollowsSings = WorldTables.Game with
        {
            Biomes = [.. WorldTables.Game.Biomes.Select(b => b.Name == "hollows" ? b with { Song = Music.Title } : b)],
        };
        var begun = new Soundscape(mixer.Bank, mixer, 2);
        _ = new Hands(NewGame.Start(1, tables: hollowsSings), sound: begun);
        Check.Equal(Music.Title, begun.Song, "A world begun where a song is named plays it at once.");
    }

    [Test]
    public static void EveryBiomesSongIsASongOfTheBook()
    {
        string[] songs = [.. Music.Songs.Select(song => song.Name)];
        foreach (BiomeKind biome in WorldTables.Game.Biomes)
            Check.That(biome.Song.Length == 0 || songs.Contains(biome.Song), $"{biome.Name} names a song of the book, or none: '{biome.Song}'.");
        Check.Equal(Music.Cave, Music.For(null), "Where nothing is felt, the cave's song.");
        Check.Equal(Music.Cave, Music.For(WorldTables.Game.Biomes[0] with { Song = "" }), "And where a biome names none.");
    }
}
