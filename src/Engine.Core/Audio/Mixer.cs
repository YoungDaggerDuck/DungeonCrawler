// The mixer (engine guide §10): 48 voices of sound effects on one bus, the music on another (Mixer.Music.cs),
// each bus with its volume, then a look-ahead limiter. It mixes in blocks of 256 samples. The game posts
// orders from its thread (Post); the mixer carries out every order waiting at the start of a block, on its own
// thread, and neither ever waits for the other (OrderQueue). Rendering is the same function live and offline,
// so the same orders before the same blocks give the same samples, to the bit: tests render offline.
//
// Nothing starts or stops dead. A voice fades in over FadeIn samples; one that gives way (a sound past its
// most, or every voice taken) fades over GiveWay before the sound waiting for its place starts in it; a stop
// fades over Stop; a volume moves over Glide. Once made, the mixer makes nothing as it runs.
//
// What is a setting rather than an event (a bus's volume, the song wanted, the music stopped) is never queued, so a full queue
// can never lose it: Post writes it where the mixer reads it at the start of each block, the latest winning,
// and the mixer carries it out (and logs it) as an order when it differs from what it has.
// The voices are in Mixer.Voices.cs.

namespace Engine.Audio;

public sealed partial class Mixer
{
    /// <summary>Samples a block, per channel.</summary>
    public const int Block = 256;

    /// <summary>The most voices of sound effects that ever sound at once.</summary>
    public const int MostVoices = 48;

    /// <summary>A voice's fade in, in samples (2 ms).</summary>
    public const int FadeIn = 96;

    /// <summary>The fade of a voice giving way to another, in samples (5 ms).</summary>
    public const int GiveWay = 240;

    /// <summary>The fade of everything on a bus that is stopped, in samples (20 ms).</summary>
    public const int Stop = 960;

    /// <summary>How long a bus's volume takes to move all the way, in samples (30 ms).</summary>
    public const int Glide = 1440;

    readonly SoundBank bank;
    readonly OrderQueue queue = new();
    readonly Voice[] voices = new Voice[MostVoices];
    readonly float[] sounds = new float[Block * 2], music = new float[Block * 2];
    readonly Limiter limiter = new();
    readonly double[] volume = [1, 1], target = [1, 1], wanted = [1, 1];
    long songWanted = -1L & 0xFFFFFFFFL; // the number of asks so far, above the song asked for last
    int songAsksCarried;
    readonly MixOrder[]? log;
    readonly long[]? logBlocks;
    long sample;
    int logged;

    // The counters: each written by the mixer's thread alone after a block, and read by any with a volatile
    // read, so neither waits (Counters). Dropped is counted by the game's thread.
    long blocks;
    int dropped, clamped, voicesNow, notesNow, mostVoices, gaveWay;
    double limiterDb, mostLimiterDb;

    /// <summary>
    /// A mixer of a bank of sounds and a set of songs. With room for a log, it writes down each order it carries
    /// out and the block it carried it out in, up to that many (Logged), so a test can give the same orders to
    /// another mixer offline.
    /// </summary>
    public Mixer(SoundBank bank, SongBook? songs = null, int logRoom = 0, double musicVolume = 1, double soundVolume = 1)
    {
        this.bank = bank;
        this.songs = songs ?? SongBook.Empty;
        // The buses begin at the volumes given, so nothing starts loud and glides down.
        volume[(int)Bus.Music] = target[(int)Bus.Music] = wanted[(int)Bus.Music] = Math.Clamp(musicVolume, 0, 1);
        volume[(int)Bus.Sounds] = target[(int)Bus.Sounds] = wanted[(int)Bus.Sounds] = Math.Clamp(soundVolume, 0, 1);
        if (logRoom > 0)
        {
            log = new MixOrder[logRoom];
            logBlocks = new long[logRoom];
        }
    }

    public SoundBank Bank => bank;

    public SongBook Songs => songs;

    /// <summary>What it counts, as of the end of the last block (each number read on its own, never waited for).</summary>
    public MixCounters Counters => new(
        Volatile.Read(ref voicesNow), Volatile.Read(ref mostVoices), Volatile.Read(ref notesNow),
        Volatile.Read(ref limiterDb), Volatile.Read(ref mostLimiterDb), Volatile.Read(ref clamped),
        Volatile.Read(ref dropped), Volatile.Read(ref gaveWay), Volatile.Read(ref blocks));

    /// <summary>How many orders it has written down (with room for a log), and the order and block of each.</summary>
    public int Logged => Volatile.Read(ref logged);

    public (MixOrder Order, long Block) LoggedAt(int i) => (log![i], logBlocks![i]);

    /// <summary>
    /// Posts an order, from the game's one thread, to be carried out at the start of the next block. It never
    /// waits: if the queue is full the order is dropped, and counted.
    /// </summary>
    public void Post(in MixOrder order)
    {
        switch (order.Kind)
        {
            case MixKind.Volume:
                Volatile.Write(ref wanted[(int)order.Bus], order.Gain);
                return;
            case MixKind.Song:
                AskSong(order.Sound);
                return;
            case MixKind.StopAll when order.Bus == Bus.Music:
                AskSong(QuickSilence); // a setting too, so that it and a song asked for come in the order asked
                return;
        }
        if (!queue.TryPost(order)) Interlocked.Increment(ref dropped);
    }

    /// <summary>
    /// Mixes stereo samples into a span whose length is a whole number of blocks (Block * 2 floats each),
    /// carrying out the waiting orders at the start of each. The device's thread calls it, and so do tests.
    /// </summary>
    public void Render(Span<float> stereo)
    {
        if (stereo.Length % (Block * 2) != 0) throw new ArgumentException("The mixer renders whole blocks.", nameof(stereo));
        for (int at = 0; at < stereo.Length; at += Block * 2) RenderBlock(stereo.Slice(at, Block * 2));
    }

    // The music's quick stop, as the song wanted: silence over Stop rather than SongFade.
    const int QuickSilence = -2;

    void AskSong(int song)
    {
        long asks = (Volatile.Read(ref songWanted) >> 32) + 1;
        Volatile.Write(ref songWanted, (asks << 32) | (uint)song);
    }

    void RenderBlock(Span<float> output)
    {
        while (queue.TryTake(out MixOrder order)) Carry(order);
        for (int bus = 0; bus < 2; bus++)
        {
            double want = Volatile.Read(ref wanted[bus]);
            if (want != target[bus]) Carry(MixOrder.Volume((Bus)bus, want));
        }
        long song = Volatile.Read(ref songWanted);
        if ((int)(song >> 32) != songAsksCarried)
        {
            songAsksCarried = (int)(song >> 32);
            int asked = (int)(uint)song;
            Carry(asked == QuickSilence ? MixOrder.StopAll(Bus.Music) : MixOrder.Song(asked));
        }

        Array.Clear(sounds);
        Array.Clear(music);
        int sounding = MixVoices();
        int playing = MixMusic();

        for (int i = 0; i < Block; i++)
        {
            double s = StepVolume((int)Bus.Sounds), m = StepVolume((int)Bus.Music);
            output[i * 2] = (float)(sounds[i * 2] * s + music[i * 2] * m);
            output[i * 2 + 1] = (float)(sounds[i * 2 + 1] * s + music[i * 2 + 1] * m);
        }
        limiter.Process(output);
        for (int i = 0; i < output.Length; i++)
        {
            float v = output[i];
            if (v > 1f || v < -1f)
            {
                output[i] = Math.Clamp(v, -1f, 1f);
                Volatile.Write(ref clamped, clamped + 1);
            }
        }

        sample += Block;
        Volatile.Write(ref voicesNow, sounding);
        Volatile.Write(ref notesNow, playing);
        Volatile.Write(ref mostVoices, Math.Max(mostVoices, sounding));
        Volatile.Write(ref limiterDb, limiter.Work);
        Volatile.Write(ref mostLimiterDb, Math.Max(mostLimiterDb, limiter.Work));
        Volatile.Write(ref blocks, blocks + 1);
    }

    // A bus's volume a sample on, moving in a straight line towards where it was told to be.
    double StepVolume(int bus)
    {
        double v = volume[bus], t = target[bus];
        if (v != t) volume[bus] = v < t ? Math.Min(t, v + 1.0 / Glide) : Math.Max(t, v - 1.0 / Glide);
        return volume[bus];
    }

    void Carry(in MixOrder order)
    {
        if (log != null && logged < log.Length)
        {
            log[logged] = order;
            logBlocks![logged] = blocks;
            Volatile.Write(ref logged, logged + 1);
        }
        switch (order.Kind)
        {
            case MixKind.Play:
                Start(order);
                break;
            case MixKind.Volume:
                target[(int)order.Bus] = order.Gain;
                break;
            case MixKind.StopAll:
                if (order.Bus == Bus.Sounds) StopVoices();
                else StopMusic(Stop);
                break;
            case MixKind.Song:
                StartSong(order.Sound);
                break;
        }
    }
}
