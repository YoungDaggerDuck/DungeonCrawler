// A song read from its text (Song.cs): its tempo, its bars, and every note in it, in order of their start.
// The instruments are named, and a song book (SongBook.cs) turns the names into numbers. It loops: the step
// after its last is its first.

namespace Engine.Audio;

public sealed class Score
{
    public required string Name { get; init; }

    /// <summary>Beats a minute.</summary>
    public required double Tempo { get; init; }

    /// <summary>Steps to a beat, and to a bar: a step is the shortest note.</summary>
    public required int StepsPerBeat { get; init; }
    public required int StepsPerBar { get; init; }

    public required int Bars { get; init; }

    /// <summary>The instruments named, in the order SongNote.Instrument counts them for this score.</summary>
    public required IReadOnlyList<string> Instruments { get; init; }

    /// <summary>Every note, in order of its start.</summary>
    public required IReadOnlyList<SongNote> Notes { get; init; }

    public int Steps => Bars * StepsPerBar;

    /// <summary>Samples a step, which need not be a whole number.</summary>
    public double SamplesPerStep => Tape.Rate * 60.0 / (Tempo * StepsPerBeat);

    /// <summary>How long it is before it loops, in seconds.</summary>
    public double Seconds => Steps * SamplesPerStep / Tape.Rate;
}
