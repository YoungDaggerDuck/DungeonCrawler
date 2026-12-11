// A song as text (engine guide §10), read into a score. Each line is a setting, a part, or more bars of the
// part above it:
//
//   tempo: 72                          beats a minute, from 20 to 400
//   beat: 2                            steps a beat (2: a step is an eighth), a whole number
//   bar: 8                             steps a bar, a whole number
//   chords: Dm - - - - - - - | Bbmaj7 - - - - - - - | ...
//   notes bell 0.8: . . A4 - D5 - - - | ...         a melody on an instrument, at a gain
//   arp pluck 3: 1 3 4 3 5 3 4 3                     one bar, played over every bar, from the chords
//   bass bass 2: 1 - - - - - 5 -                     the same, low
//   pad pad 4:                                       the chords held, as long as each lasts
//   | ...                                            more bars of the part above (a | ending the line
//                                                    before and one beginning this are one bar line)
//   # a note to the reader            (a # that begins a word; F#5 is a note)
//
// In bars, `-` holds what sounds (over a bar line too) and `.` is a rest; `|` ends a bar. Every bar is counted,
// so a slip is caught as the song loads, naming the part and the bar. A note is a name and an octave: C4, F#5,
// Bb3. A chord is a root and a kind (Song.Names.cs). In an arp or a bass, a number is a tone of the chord
// under it, counted up from its root: 1 the root, 2 the next tone, and on into the octave above. Every melody
// has as many bars as the chords, and a song has one part of chords. A gain is from 0 to 4.

using System.Globalization;

namespace Engine.Audio;

public static partial class Song
{
    /// <summary>Reads a song's text into a score, or throws a SongException that names the part and the bar.</summary>
    public static Score Parse(string name, string text)
    {
        double tempo = 0;
        int beat = 0, bar = 0;
        var parts = new List<Part>();
        Part? last = null;
        int lineNo = 0;
        foreach (string raw in text.Split('\n'))
        {
            lineNo++;
            string line = WithoutComment(raw).Trim();
            if (line.Length == 0) continue;
            if (line.StartsWith('|'))
            {
                if (last == null) throw Fail(name, $"line {lineNo} goes on with no part above it");
                // A bar line that ends one line and begins the next is one bar line.
                last.Body = last.Body.TrimEnd().EndsWith('|') ? last.Body + " " + line[1..] : last.Body + " " + line;
                continue;
            }
            int colon = line.IndexOf(':');
            if (colon < 0) throw Fail(name, $"line {lineNo} is neither a setting nor a part (\"{line}\")");
            string head = line[..colon].Trim(), body = line[(colon + 1)..].Trim();
            string[] words = head.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            switch (words[0])
            {
                case "tempo": tempo = Number(name, head, body, 20, 400); last = null; break;
                case "beat": beat = Whole(name, head, body, 1, 16); last = null; break;
                case "bar": bar = Whole(name, head, body, 1, 64); last = null; break;
                case "chords" when parts.Exists(p => p.Kind == "chords"):
                    throw Fail(name, $"line {lineNo} is a second part of chords: a song has one");
                case "chords" or "notes" or "arp" or "bass" or "pad":
                    last = new Part(words[0], words.Length > 1 ? words[1] : "", words, body, lineNo);
                    parts.Add(last);
                    break;
                default: throw Fail(name, $"line {lineNo} begins with \"{words[0]}\", which is no setting or part");
            }
        }
        if (tempo == 0 || beat == 0 || bar == 0) throw Fail(name, "it needs a tempo, a beat and a bar");
        return Build(name, tempo, beat, bar, parts);
    }

    // A line without its comment: from a # that begins a word (a sharp, as in F#5, is inside one).
    static string WithoutComment(string line)
    {
        for (int i = 0; i < line.Length; i++)
            if (line[i] == '#' && (i == 0 || char.IsWhiteSpace(line[i - 1]))) return line[..i];
        return line;
    }

    sealed class Part(string kind, string instrument, string[] words, string body, int line)
    {
        public string Kind { get; } = kind;
        public string Instrument { get; } = instrument;
        public string[] Words { get; } = words;
        public string Body { get; set; } = body;
        public int Line { get; } = line;

        public string Title => Kind == "chords" ? "the chords" : $"the {Kind} on line {Line}";
    }

    static Score Build(string name, double tempo, int beat, int barSteps, List<Part> parts)
    {
        Part? chordPart = parts.Find(p => p.Kind == "chords") ?? throw Fail(name, "it has no chords");
        List<string[]> chordBars = Bars(name, chordPart, barSteps);
        int bars = chordBars.Count, steps = bars * barSteps;

        // The chord under each step.
        var under = new int[steps][];
        int[]? sounding = null;
        for (int s = 0; s < steps; s++)
        {
            string token = chordBars[s / barSteps][s % barSteps];
            if (token is "-" or ".") under[s] = sounding ?? throw Fail(name, $"bar 1 of the chords begins with \"{token}\": the first step needs a chord");
            else under[s] = sounding = Chord(token) ?? throw Fail(name, $"bar {s / barSteps + 1} of the chords has \"{token}\", which is no chord");
        }

        var instruments = new List<string>();
        var notes = new List<SongNote>();
        foreach (Part part in parts)
        {
            if (part.Kind == "chords") continue;
            if (part.Instrument.Length == 0) throw Fail(name, $"{part.Title} names no instrument");
            int inst = instruments.IndexOf(part.Instrument);
            if (inst < 0)
            {
                inst = instruments.Count;
                instruments.Add(part.Instrument);
            }
            switch (part.Kind)
            {
                case "notes":
                {
                    float gain = Gain(name, part, 2);
                    List<string[]> lineBars = Bars(name, part, barSteps);
                    if (lineBars.Count != bars) throw Fail(name, $"{part.Title} has {lineBars.Count} bars, and the chords {bars}");
                    Tokens(name, part, steps, s => lineBars[s / barSteps][s % barSteps], (start, length, token) =>
                        notes.Add(new SongNote(start, length, Note(token) ?? throw Fail(name, $"bar {start / barSteps + 1} of {part.Title} has \"{token}\", which is no note"), inst, gain)));
                    break;
                }
                case "arp" or "bass":
                {
                    int octave = Octave(name, part);
                    float gain = Gain(name, part, 3);
                    List<string[]> pattern = Bars(name, part, barSteps);
                    if (pattern.Count != 1) throw Fail(name, $"{part.Title} has {pattern.Count} bars: a pattern is one bar, played over every bar");
                    Tokens(name, part, steps, s => pattern[0][s % barSteps], (start, length, token) =>
                    {
                        if (!int.TryParse(token, NumberStyles.None, CultureInfo.InvariantCulture, out int tone) || tone < 1)
                            throw Fail(name, $"bar 1 of {part.Title} has \"{token}\": a pattern is tones of the chord, from 1");
                        int[] chord = under[start];
                        int pitch = 12 * (octave + 1) + chord[0] + chord[(tone - 1) % chord.Length] - chord[0] + 12 * ((tone - 1) / chord.Length);
                        notes.Add(new SongNote(start, length, pitch, inst, gain));
                    });
                    break;
                }
                case "pad":
                {
                    int octave = Octave(name, part);
                    float gain = Gain(name, part, 3);
                    if (part.Body.Length > 0) throw Fail(name, $"{part.Title} has bars: a pad holds the chords and has none of its own");
                    for (int s = 0; s < steps;)
                    {
                        int end = s + 1;
                        while (end < steps && ReferenceEquals(under[end], under[s])) end++;
                        foreach (int tone in under[s]) notes.Add(new SongNote(s, end - s, 12 * (octave + 1) + tone, inst, gain));
                        s = end;
                    }
                    break;
                }
            }
        }
        // In order of start, and of everything else after, so that two notes never come out in either order.
        notes.Sort((a, b) =>
            a.Start != b.Start ? a.Start.CompareTo(b.Start)
            : a.Pitch != b.Pitch ? a.Pitch.CompareTo(b.Pitch)
            : a.Instrument != b.Instrument ? a.Instrument.CompareTo(b.Instrument)
            : a.Gain != b.Gain ? a.Gain.CompareTo(b.Gain)
            : a.Length.CompareTo(b.Length));
        return new Score { Name = name, Tempo = tempo, StepsPerBeat = beat, StepsPerBar = barSteps, Bars = bars, Instruments = instruments, Notes = notes };
    }

    // A part's bars, each counted: one of the wrong length is named.
    static List<string[]> Bars(string name, Part part, int barSteps)
    {
        var bars = new List<string[]>();
        string[] pieces = part.Body.Split('|');
        for (int i = 0; i < pieces.Length; i++)
        {
            string[] tokens = pieces[i].Split((char[])[' ', '\t', '\r'], StringSplitOptions.RemoveEmptyEntries);
            if (tokens.Length == 0 && (i == 0 || i == pieces.Length - 1)) continue; // before the first bar line, after the last
            if (tokens.Length != barSteps)
                throw Fail(name, $"bar {bars.Count + 1} of {part.Title} has {tokens.Length} steps; a bar has {barSteps}");
            bars.Add(tokens);
        }
        if (bars.Count == 0) throw Fail(name, $"{part.Title} has no bars");
        return bars;
    }

    // Walks a part's steps, giving each thing that sounds with how many steps it lasts: until the next that is
    // not a hold. A hold at the very start, with nothing sounding, is a slip.
    static void Tokens(string name, Part part, int steps, Func<int, string> at, Action<int, int, string> sounds)
    {
        int start = -1;
        string held = "";
        for (int s = 0; s <= steps; s++)
        {
            string token = s < steps ? at(s) : ".";
            if (token == "-")
            {
                if (start < 0 && s == 0) throw Fail(name, $"bar 1 of {part.Title} begins with a hold, and nothing is sounding");
                continue;
            }
            if (start >= 0) sounds(start, s - start, held);
            (start, held) = token == "." ? (-1, "") : (s, token);
        }
    }

    // A number within bounds: anything else (no number, infinity, not a number, out of bounds) is a slip.
    static double Number(string name, string head, string body, double least, double most) =>
        double.TryParse(body, NumberStyles.Float, CultureInfo.InvariantCulture, out double n) && n >= least && n <= most
            ? n : throw Fail(name, $"its {head} is \"{body}\", which is no number from {least} to {most}");

    static int Whole(string name, string head, string body, int least, int most) =>
        int.TryParse(body, NumberStyles.None, CultureInfo.InvariantCulture, out int n) && n >= least && n <= most
            ? n : throw Fail(name, $"its {head} is \"{body}\", which is no whole number from {least} to {most}");

    static int Octave(string name, Part part) =>
        part.Words.Length > 2 && int.TryParse(part.Words[2], NumberStyles.None, CultureInfo.InvariantCulture, out int o) && o <= 8
            ? o : throw Fail(name, $"{part.Title} needs an octave after its instrument");

    static float Gain(string name, Part part, int at) =>
        part.Words.Length <= at ? 1f
        : float.TryParse(part.Words[at], NumberStyles.Float, CultureInfo.InvariantCulture, out float g) && g >= 0 && g <= 4 ? g
        : throw Fail(name, $"{part.Title} has the gain \"{part.Words[at]}\", which is no number from 0 to 4");

    static SongException Fail(string name, string why) => new($"The song \"{name}\" cannot be loaded: {why}.");
}
