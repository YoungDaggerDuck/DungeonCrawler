// A note of music sounding (Mixer.Music.cs): a struct in an array made once. Its partials' phases and sizes
// are in the mixer's flat arrays, at its own place, so a note starting makes nothing.

namespace Engine.Audio;

struct NoteVoice
{
    public bool On;
    public Instrument Kind;
    public double Hz;
    public double Gain;
    public double Fade;        // 1, falling by FadeStep a sample once its song has given way
    public double FadeStep;
    public long StartsAt;      // the sample it begins at, which may be inside the block it was started in
    public long Age;           // samples it has sounded
    public long Holds;         // samples until it is let go
    public double Level;       // its envelope now
    public double LetGoFrom;   // its envelope as it was let go
    public long Released;      // samples since it was let go, or -1 while it is held
    public double Vibrato;     // the vibrato's phase, in turns
    public double Breath, Low; // the breath's low-pass, and the whole note's
    public uint Noise;         // the breath's own noise
}
