// A sound made: its takes, each a finished tape, and how it is played (SoundDef.cs). The mixer reads it from
// its own thread, so nothing in it changes once the bank is made (SoundBank.cs).

namespace Engine.Audio;

public sealed class Sound
{
    /// <summary>Its number in the bank, which orders carry instead of its name.</summary>
    public int Id { get; }

    public string Name { get; }

    public IReadOnlyList<Tape> Takes => takes;

    /// <summary>How far its pitch strays each time it is played, in semitones either way.</summary>
    public double Stray { get; }

    /// <summary>The most voices of it at once; 0 for none of its own (the mixer's 48 still hold).</summary>
    public int Most { get; }

    /// <summary>True for a sound of the interface: heard in the middle, wherever the player is.</summary>
    public bool Ui { get; }

    /// <summary>What it is, in words.</summary>
    public string What { get; }

    readonly Tape[] takes;

    internal Sound(int id, SoundDef def, Tape[] takes) =>
        (Id, Name, this.takes, Stray, Most, Ui, What) = (id, def.Name, takes, def.Stray, def.Most, def.Ui, def.What);

    /// <summary>A take by number; the mixer's own read, with no list in between.</summary>
    internal Tape Take(int i) => takes[(uint)i < (uint)takes.Length ? i : 0];
}
