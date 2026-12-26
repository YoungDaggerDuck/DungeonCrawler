// The game's music (engine guide §10): its synthesized instruments, its songs as text, and which plays where.
// Every piece is our own, written for this game, and a placeholder for the owner to judge: the cave's is
// slow and low in D minor, for being underground; the title's is brighter, in G, for beginning; daylight's, in the
// cave's relative major at its pulse, for a place under the sky (decision 0075); and the waking stone's, in C minor, for a
// fight (decision 0122); the Blushgrove's, in D major (decision 0137); the tavern's two, in G and in six (decision 0143); and the Stranger's, the same tune in E minor, played by a piano nobody sits at (decision 0149), and under an organ once he is what he is (decision 0152). The songs are in Music.Cave.cs, Music.Title.cs, Music.Daylight.cs, Music.Waking.cs, Music.Blushgrove.cs, Music.Tavern.cs and Music.Dare.cs. A song is read as the book is made (Engine.Audio's Song), so a slip in
// one is caught as the game starts, naming the bar. In a world, the song is the felt biome's (decision 0060): the one
// its table line names (BiomeKind.Song), or the cave's.

using Engine.Audio;
using Game.Content;

namespace Game.Audio;

public static partial class Music
{
    /// <summary>The song of each place, the songs of the waking stone and of the Stranger, and silence.</summary>
    public const string Title = "title", Cave = "cave", Daylight = "daylight", Waking = "waking", Blushgrove = "blushgrove", Tavern = "tavern", Reel = "reel", Dare = "dare", King = "king", None = "";

    /// <summary>The instruments every song is played on.</summary>
    public static IReadOnlyList<Instrument> Instruments { get; } =
    [
        // A small bell: a clear tone and a few bright partials above it that die first.
        new Instrument
        {
            Name = "bell", Partials = [(1, 1, 1.6), (2, 0.25, 0.6), (2.76, 0.3, 0.35), (5.4, 0.12, 0.18)],
            Attack = 0.003, Sustain = 1, Release = 0.9, Level = 0.16,
        },
        // A plucked string, soft and round, dying quickly.
        new Instrument
        {
            Name = "pluck", Partials = [(1, 1, 0.55), (2, 0.5, 0.25), (3, 0.25, 0.15), (4, 0.12, 0.1)],
            Attack = 0.003, Sustain = 1, Release = 0.3, Corner = 2400, Level = 0.13,
        },
        // A pad: two slightly parted copies of a warm tone, slow to rise and slow to go.
        new Instrument
        {
            Name = "pad", Partials = [(1, 1, 0), (2, 0.35, 0), (3, 0.12, 0), (0.5, 0.2, 0)],
            Attack = 1.4, Decay = 0.8, Sustain = 0.8, Release = 1.8, Detune = 14, Corner = 1300, Level = 0.06,
        },
        // A low, rounded bass.
        new Instrument
        {
            Name = "bass", Partials = [(1, 1, 0), (2, 0.3, 0.4), (3, 0.1, 0.2)],
            Attack = 0.012, Decay = 0.35, Sustain = 0.7, Release = 0.25, Corner = 650, Level = 0.2,
        },
        // A soft flute: a near-pure tone with breath, and a vibrato that comes in as the note is held.
        new Instrument
        {
            Name = "flute", Partials = [(1, 1, 0), (2, 0.18, 0), (3, 0.06, 0)],
            Attack = 0.06, Decay = 0.2, Sustain = 0.85, Release = 0.18, VibratoHz = 5, VibratoCents = 12, VibratoAfter = 0.35,
            Breath = 0.06, BreathHz = 2800, Corner = 3600, Level = 0.12,
        },
        // A drum as large as a table, tuned: a blow that is over at once, its skin sounding on a little under it.
        new Instrument
        {
            Name = "drum", Partials = [(1, 1, 0.3), (1.59, 0.7, 0.13), (2.3, 0.5, 0.08), (3.6, 0.35, 0.04)],
            Attack = 0.002, Sustain = 1, Release = 0.35, Corner = 1500, Level = 0.155,
        },
        // The piano of a tavern: struck strings, two to a key and no longer quite in tune with each other, stopped as the key comes up.
        new Instrument
        {
            Name = "keys", Partials = [(1, 1, 1.1), (2, 0.6, 0.6), (3, 0.34, 0.36), (4, 0.2, 0.24), (5.02, 0.1, 0.15), (7.05, 0.05, 0.09)],
            Attack = 0.002, Sustain = 1, Release = 0.09, Detune = 7, Corner = 3400, Level = 0.12,
        },
        // An organ: pipes of six lengths that speak all at once and hold for as long as the key is down.
        new Instrument
        {
            Name = "organ", Partials = [(1, 1, 0), (0.5, 0.42, 0), (2, 0.62, 0), (3, 0.3, 0), (4, 0.34, 0), (6, 0.14, 0)],
            Attack = 0.035, Sustain = 1, Release = 0.16, Detune = 5, Corner = 2700, Level = 0.075,
        },
    ];

    /// <summary>
    /// The song heard where a biome is felt: the one its line names, or the cave's where it names none or nothing is
    /// felt (null). The name is the table's own string: nothing is made.
    /// </summary>
    public static string For(BiomeKind? felt) => felt == null || felt.Song.Length == 0 ? Cave : felt.Song;

    /// <summary>Every song, by name, as text.</summary>
    public static IEnumerable<(string Name, string Text)> Songs => [(Title, TitleSong), (Cave, CaveSong), (Daylight, DaylightSong), (Waking, WakingSong), (Blushgrove, BlushgroveSong), (Tavern, TavernSong), (Reel, ReelSong), (Dare, DareSong), (King, KingSong)];

    /// <summary>The book of every song on every instrument: the game makes it once, as it starts.</summary>
    public static SongBook Make() => new(Instruments, Songs);
}
