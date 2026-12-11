// One of the mixer's 48 voices: a take being played (Mixer.Voices.cs). A struct in an array made once, so a
// sound starting or stopping makes nothing. A voice told to give way fades over GiveWay samples, and if a
// sound is waiting for its place (Next), that sound starts in it the moment the fade is done.

namespace Engine.Audio;

struct Voice
{
    public bool On;
    public int Sound;
    public Tape Tape;
    public double Place;    // where on the tape, in samples, between two
    public double Rate;     // samples of tape a sample out
    public float Left, Right;
    public long Started;    // the sample it began at: the oldest gives way first
    public int Age;         // samples played, for its fade in
    public int Fading;      // samples left of its fade out, or -1 while it is not fading
    public int FadeLength;
    public bool Waiting;    // a sound waits for this voice to be done
    public MixOrder Next;
}
