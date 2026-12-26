// The names of notes and chords in a song's text (Song.cs is the hub). A note is a letter, a sharp (#) or a
// flat (b) if it has one, and an octave: C4 is middle C, A4 is 440 Hz. A chord is a root (a letter and its
// sharp or flat) and a kind: nothing for major, m, 7, m7, maj7, m7b5, dim, sus2, sus4, add9.

namespace Engine.Audio;

public static partial class Song
{
    static readonly IReadOnlyDictionary<string, int[]> Kinds = new Dictionary<string, int[]>
    {
        [""] = [0, 4, 7], ["m"] = [0, 3, 7], ["7"] = [0, 4, 7, 10], ["m7"] = [0, 3, 7, 10], ["maj7"] = [0, 4, 7, 11],
        ["m7b5"] = [0, 3, 6, 10], ["dim"] = [0, 3, 6], ["sus2"] = [0, 2, 7], ["sus4"] = [0, 5, 7], ["add9"] = [0, 4, 7, 14],
    };

    /// <summary>The MIDI number of a note's name (A4 is 69), or null for what is no note.</summary>
    public static int? Note(string name)
    {
        if (Root(name, out int pitch, out int used) is false || used >= name.Length) return null;
        string octave = name[used..];
        if (octave.Length != 1 || octave[0] < '0' || octave[0] > '8') return null;
        return 12 * (octave[0] - '0' + 1) + pitch;
    }

    /// <summary>The tones of a chord, as semitones above C, its root first and rising; null for what is no chord.</summary>
    public static int[]? Chord(string name)
    {
        if (!Root(name, out int root, out int used) || !Kinds.TryGetValue(name[used..], out int[]? kind)) return null;
        return [.. kind.Select(t => root + t)];
    }

    // A letter and its sharp or flat: semitones above C, and how many characters it took.
    static bool Root(string name, out int pitch, out int used)
    {
        (pitch, used) = (0, 0);
        if (name.Length == 0) return false;
        int at = "C D EF G A B".IndexOf(name[0]);
        if (at < 0 || name[0] == ' ') return false;
        (pitch, used) = (at, 1);
        if (name.Length > 1 && name[1] == '#') (pitch, used) = (pitch + 1, 2);
        else if (name.Length > 1 && name[1] == 'b') (pitch, used) = (pitch - 1, 2);
        return true;
    }
}
