// Levels in decibels and back, and pitches in semitones and cents: the units every recipe, song and test of
// sound speaks in (engine guide §10).

namespace Engine.Audio;

public static class Levels
{
    /// <summary>A size from decibels below (or above) full scale: -6 dB is about a half.</summary>
    public static double FromDb(double decibels) => StableMath.Pow(10, decibels / 20);

    /// <summary>Decibels from a size; silence is -200 dB.</summary>
    public static double ToDb(double size) => size <= 1e-10 ? -200 : 20 * Math.Log10(size);

    /// <summary>How much faster a tape plays to sound some semitones higher.</summary>
    public static double FromSemitones(double semitones) => StableMath.Pow(2, semitones / 12);

    /// <summary>How far one pitch is from another, in cents (a hundredth of a semitone).</summary>
    public static double Cents(double hz, double from) => 1200 * Math.Log2(hz / from);

    /// <summary>The pitch of a MIDI note number: 69 is A4, 440 Hz.</summary>
    public static double NoteHz(double note) => 440 * StableMath.Pow(2, (note - 69) / 12);
}
