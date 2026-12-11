// A sine as a table, for the music's notes (Mixer.Music.cs): a look-up and a blend between two entries is far
// cheaper than Math.Sin a sample, and the same on every machine. Made once, at start-up; read only after.

namespace Engine.Audio;

static class SineTable
{
    public const int Size = 4096;

    static readonly float[] table = Make();

    static float[] Make()
    {
        var t = new float[Size + 1];
        for (int i = 0; i <= Size; i++) t[i] = (float)Math.Sin(2 * Math.PI * i / Size);
        return t;
    }

    /// <summary>The sine of a phase in turns (1 is a whole turn), for a phase from 0 up to 1.</summary>
    public static double Of(double turns)
    {
        double at = turns * Size;
        int i = (int)at;
        double between = at - i;
        return table[i] + (table[i + 1] - table[i]) * between;
    }
}
