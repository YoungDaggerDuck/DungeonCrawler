// A note of a song as it is played: from a step, for some steps, a pitch (as a MIDI number: 69 is A4), on an
// instrument (its number in the song book), this strong. A score is a list of them (Score.cs).

namespace Engine.Audio;

public readonly record struct SongNote(int Start, int Length, int Pitch, int Instrument, float Gain);
