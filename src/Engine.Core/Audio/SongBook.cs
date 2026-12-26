// The songs a mixer can play, and the instruments they are played on (engine guide §10). Each song's text is
// read as the book is made, so a song with a slip fails to load at once, naming the bar (Song.cs); an
// instrument a song names that is not in the book fails the same, and so does an instrument that is not whole.
// The mixer reads the book from its own thread, so the book keeps copies of its instruments, their partials
// too: nothing in it changes after it is made, whatever is done to what it was made from.

namespace Engine.Audio;

public sealed class SongBook
{
    public static readonly SongBook Empty = new([], Array.Empty<Score>());

    readonly Score[] scores;
    readonly int[][] instrumentOf; // for each score, its instruments' numbers in the book
    readonly Instrument[] instruments;

    public SongBook(IEnumerable<Instrument> instruments, IEnumerable<(string Name, string Text)> songs)
        : this(instruments, songs.Select(song => Song.Parse(song.Name, song.Text)))
    {
    }

    /// <summary>A book of scores already read (or made otherwise: tests write a song out twice).</summary>
    public SongBook(IEnumerable<Instrument> instruments, IEnumerable<Score> songs)
    {
        this.instruments = [.. instruments.Select(Copy)];
        var made = new List<Score>();
        var numbers = new List<int[]>();
        foreach (Score score in songs)
        {
            string name = score.Name;
            Check(score);
            numbers.Add([.. score.Instruments.Select(n =>
            {
                int i = Array.FindIndex(this.instruments, k => k.Name == n);
                return i >= 0 ? i : throw new SongException($"The song \"{name}\" cannot be loaded: it names the instrument \"{n}\", which is not in the book.");
            })]);
            made.Add(score);
        }
        scores = [.. made];
        instrumentOf = [.. numbers];
    }

    // A score made otherwise than from text is held to what the text is: a tempo the mixer can step, its notes
    // in order, inside the song, on its instruments.
    static void Check(Score s)
    {
        bool fits = double.IsFinite(s.Tempo) && s.Tempo is >= 20 and <= 400 && s.StepsPerBeat is >= 1 and <= 16 && s.StepsPerBar is >= 1 and <= 64 && s.Bars >= 1
            && s.Notes.All(n => n.Start >= 0 && n.Start < s.Steps && n.Length >= 1 && (uint)n.Instrument < (uint)s.Instruments.Count && float.IsFinite(n.Gain) && n.Gain >= 0)
            && s.Notes.Zip(s.Notes.Skip(1)).All(p => p.First.Start <= p.Second.Start);
        if (!fits) throw new SongException($"The song \"{s.Name}\" cannot be loaded: its tempo, its bars or its notes are not as a song's text would make them.");
    }

    // A copy of an instrument that nothing else holds, refused if it is not whole.
    static Instrument Copy(Instrument i)
    {
        bool whole = i.Partials is { Length: > 0 and <= Instrument.MostPartials }
            && i.Partials.All(p => double.IsFinite(p.Ratio) && p.Ratio > 0 && double.IsFinite(p.Amp) && double.IsFinite(p.Decay) && p.Decay >= 0)
            && new[] { i.Attack, i.Decay, i.Sustain, i.Release, i.Detune, i.VibratoHz, i.VibratoCents, i.VibratoAfter, i.Breath, i.BreathHz, i.Corner, i.Level }
                .All(n => double.IsFinite(n) && n >= 0);
        if (!whole) throw new SongException($"The instrument \"{i.Name}\" cannot be played: it needs one to {Instrument.MostPartials} partials, and every number finite and not below 0.");
        return i with { Partials = [.. i.Partials] };
    }

    public IReadOnlyList<Score> Scores => scores;

    public IReadOnlyList<Instrument> Instruments => instruments;

    /// <summary>A song's number, or -1. A plain loop, so that a change of song in play makes nothing new.</summary>
    public int Named(string name)
    {
        for (int i = 0; i < scores.Length; i++)
            if (scores[i].Name == name) return i;
        return -1;
    }

    /// <summary>The instrument a note of a song is played on.</summary>
    internal Instrument InstrumentOf(int song, SongNote note) => instruments[instrumentOf[song][note.Instrument]];
}
