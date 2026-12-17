// One of the game's synthesized instruments (engine guide §10): what a note of it is made of, as numbers, so
// that the mixer plays any of them with one function and makes nothing as it does (Mixer.Music.cs). A note is
// a few partials (a sine each, at a ratio of its pitch, of a size, dying away with a time of its own or held),
// played twice a little apart in pitch if it is detuned, shaped by an envelope (attack, decay to a sustain, and
// a release once it is let go), with a vibrato that comes in late, a breath of noise, and a gentle low-pass.

namespace Engine.Audio;

public sealed record Instrument
{
    /// <summary>The most partials an instrument has.</summary>
    public const int MostPartials = 6;

    public required string Name { get; init; }

    /// <summary>Its partials: times the pitch, how loud, and seconds to die away to a third (0 for held as long as the note).</summary>
    public required (double Ratio, double Amp, double Decay)[] Partials { get; init; }

    /// <summary>Seconds to rise, seconds to fall to the sustain, its level held, seconds to die once let go.</summary>
    public double Attack { get; init; } = 0.005;
    public double Decay { get; init; } = 0.1;
    public double Sustain { get; init; } = 1;
    public double Release { get; init; } = 0.1;

    /// <summary>Cents between its two copies, played together (0 for one).</summary>
    public double Detune { get; init; }

    /// <summary>A vibrato of this many Hz and cents either way, coming in over this many seconds.</summary>
    public double VibratoHz { get; init; } = 5;
    public double VibratoCents { get; init; }
    public double VibratoAfter { get; init; } = 0.3;

    /// <summary>How much breath of noise, and how bright it is (a one-pole low-pass, in Hz).</summary>
    public double Breath { get; init; }
    public double BreathHz { get; init; } = 2000;

    /// <summary>A one-pole low-pass over the whole note, in Hz (0 for none).</summary>
    public double Corner { get; init; }

    /// <summary>How loud it is, before the part's own gain.</summary>
    public double Level { get; init; } = 0.2;
}
