// The songs a mixer can play, and the instruments they are played on (engine guide §10). Each song's text is
// read as the book is made, so a song with a slip fails to load at once, naming the bar (Song.cs); an
// instrument a song names that is not in the book fails the same. The mixer reads the book from its own
// thread; nothing in it changes after it is made.

namespace Engine.Audio;

public sealed class SongBook
{
    public static readonly SongBook Empty = new([], []);

    readonly Score[] scores;
    readonly int[][] instrumentOf; // for each score, its instruments' numbers in the book
    readonly Instrument[] instruments;

    public SongBook(IEnumerable<Instrument> instruments, IEnumerable<(string Name, string Text)> songs)
    {
        this.instruments = [.. instruments];
        var made = new List<Score>();
        var numbers = new List<int[]>();
        foreach ((string name, string text) in songs)
        {
            Score score = Song.Parse(name, text);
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

    public IReadOnlyList<Score> Scores => scores;

    public IReadOnlyList<Instrument> Instruments => instruments;

    /// <summary>A song's number, or -1.</summary>
    public int Named(string name) => Array.FindIndex(scores, s => s.Name == name);

    /// <summary>The instrument a note of a song is played on.</summary>
    internal Instrument InstrumentOf(int song, SongNote note) => instruments[instrumentOf[song][note.Instrument]];
}
