// The look-ahead limiter at the end of the mixer (engine guide §10). It holds the sound back a little (Ahead)
// and so sees every peak before it plays: the gain it gives is never more than any sample in the next Ahead
// asks for, so nothing leaves it above its ceiling, and it moves there in a straight line over Ahead samples,
// so turning down never clicks. It lets go slowly (Release). Both channels share one gain, so a sound does not
// move across. Everything it keeps is made when it is: it makes nothing as it runs.

namespace Engine.Audio;

public sealed class Limiter
{
    /// <summary>How far it looks ahead, and so how long it holds the sound back, in samples (2 ms).</summary>
    public const int Ahead = 96;

    /// <summary>The loudest it lets out, a little under full scale.</summary>
    public const double Ceiling = 0.98;

    /// <summary>How long it takes to let go, in seconds (to about a third of the way back).</summary>
    public const double Release = 0.12;

    readonly float[] held = new float[Ahead * 2];  // the sound held back, stereo
    readonly long[] when = new long[Ahead + 1];     // the smallest need of the last Ahead + 1 samples, kept as a
    readonly double[] need = new double[Ahead + 1]; // queue rising from front to back: each sample's number and need
    readonly double[] lets = new double[Ahead];     // the gain each of the last Ahead samples was let be
    readonly double letGo = 1 - Math.Exp(-1.0 / (Release * Tape.Rate));
    int front, count;
    long n; // samples gone in
    double let = 1, sum = Ahead;

    public Limiter() => Array.Fill(lets, 1.0);

    /// <summary>The lowest gain it gave in the last block it was given, as decibels below 0 (0 when it did nothing).</summary>
    public double Work { get; private set; }

    /// <summary>Limits a block of stereo samples in place: what comes out is what came in Ahead samples ago, turned down where it must be.</summary>
    public void Process(Span<float> stereo)
    {
        int room = when.Length;
        double least = 1;
        for (int i = 0; i < stereo.Length; i += 2)
        {
            float l = stereo[i], r = stereo[i + 1];
            double peak = Math.Max(Math.Abs(l), Math.Abs(r));
            double asks = peak > Ceiling ? Ceiling / peak : 1;

            // The smallest need among this sample and the Ahead before it.
            if (count > 0 && when[front] <= n - room) { front = (front + 1) % room; count--; }
            while (count > 0 && need[(front + count - 1) % room] >= asks) count--;
            int back = (front + count) % room;
            (when[back], need[back]) = (n, asks);
            count++;
            double smallest = need[front];

            // Let go slowly, but never above what is asked; then a straight line over Ahead samples.
            let = Math.Min(smallest, let + (1 - let) * letGo);
            int slot = (int)(n % Ahead);
            sum += let - lets[slot];
            lets[slot] = let;
            double gain = Math.Min(1, sum / Ahead);
            least = Math.Min(least, gain);

            int h = slot * 2;
            float outL = held[h], outR = held[h + 1];
            held[h] = l;
            held[h + 1] = r;
            stereo[i] = (float)(outL * gain);
            stereo[i + 1] = (float)(outR * gain);
            n++;
        }
        Work = -Levels.ToDb(least);
    }
}
