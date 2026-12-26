// Sound out (engine guide §10): SDL3's audio stream, 48 kHz, stereo, float, pulling blocks from the mixer on
// SDL's own thread. The game only posts orders to the mixer (Mixer.Post), and neither thread waits for the
// other: the pull renders whole blocks (Mixer.Render, the very function tests run offline) and hands them to
// SDL, making nothing as it goes. With no device, or no driver, or no SDL, nothing plays and WhyNot says why,
// in a sentence, for the game to tell the player once; the game runs on silent. If the pull ever fails, it
// pulls no more (SDL plays silence) and Stopped says why, for the game to tell once too (decision 0041).

using System.Runtime.InteropServices;
using SDL3;

namespace Engine.Audio;

public sealed unsafe class AudioOut : IDisposable
{
    /// <summary>What the device pulls: whole blocks of stereo samples (Mixer.Render).</summary>
    public delegate void BlockSource(Span<float> stereo);

    // SDL's number for "the default playback device".
    const uint DefaultPlayback = 0xFFFFFFFF;

    readonly BlockSource source;
    readonly float[] block = new float[Mixer.Block * 2];
    readonly float[]? tap;
    readonly SDL.SDL_AudioStreamCallback pull; // kept, so that SDL's thread always has it to call
    IntPtr stream;
    bool initialised;
    int tapped, pulls, failed;
    string? stopped;
    long madeFrom = -1, made;

    /// <summary>True while a device plays the mixer.</summary>
    public bool Playing => stream != IntPtr.Zero && Volatile.Read(ref failed) == 0;

    /// <summary>Why nothing is heard, in a sentence for the player; null while a device plays.</summary>
    public string? WhyNot { get; private set; }

    /// <summary>Why the sound stopped after it had begun (the pull failed), in a sentence for the player; null while it plays.</summary>
    public string? Stopped => Volatile.Read(ref stopped);

    /// <summary>The driver SDL plays through ("pulseaudio", "wasapi", "dummy"...), or "" with none.</summary>
    public string Driver { get; private set; } = "";

    /// <summary>For tests: samples written into the tap so far (each channel counted).</summary>
    public int Tapped => Volatile.Read(ref tapped);

    /// <summary>For tests: bytes the pulling thread has made since its eighth pull (it should be none).</summary>
    public long MadeByPulls => Volatile.Read(ref made);

    /// <summary>For tests: how many times SDL's thread has pulled.</summary>
    public int Pulls => Volatile.Read(ref pulls);

    AudioOut(BlockSource source, float[]? tap)
    {
        this.source = source;
        this.tap = tap;
        pull = Pull;
    }

    /// <summary>
    /// Opens the default device for a mixer, through a driver if one is named (tests name "dummy"), else the one
    /// SDL chooses (SDL_AUDIO_DRIVER, if set, chooses). It always gives back an AudioOut: one that plays, or one
    /// that says why it cannot. A tap, if given, keeps the first samples pulled, for a test to compare.
    /// </summary>
    public static AudioOut Open(Mixer mixer, string? driver = null, float[]? tap = null) => Open(mixer.Render, driver, tap);

    /// <summary>The same, pulling from any source of blocks (tests give one that fails).</summary>
    public static AudioOut Open(BlockSource source, string? driver = null, float[]? tap = null)
    {
        var o = new AudioOut(source, tap);
        try
        {
            o.Start(driver);
        }
        catch (Exception e) when (e is DllNotFoundException or EntryPointNotFoundException or BadImageFormatException)
        {
            o.WhyNot = "No sound: the sound library could not be loaded.";
        }
        return o;
    }

    void Start(string? driver)
    {
        // A driver asked for here wins over SDL_AUDIO_DRIVER in the environment.
        if (driver != null) SDL.SDL_SetHintWithPriority(SDL.SDL_HINT_AUDIO_DRIVER, driver, SDL.SDL_HintPriority.SDL_HINT_OVERRIDE);
        try
        {
            if (!SDL.SDL_InitSubSystem(SDL.SDL_InitFlags.SDL_INIT_AUDIO))
            {
                WhyNot = Sentence("no sound driver could be started", SDL.SDL_GetError());
                return;
            }
        }
        finally
        {
            // The driver asked for is this device's alone: the hint goes back to what the environment says.
            if (driver != null) SDL.SDL_ResetHint(SDL.SDL_HINT_AUDIO_DRIVER);
        }
        initialised = true;
        Driver = SDL.SDL_GetCurrentAudioDriver() ?? "";

        var spec = new SDL.SDL_AudioSpec { format = SDL.SDL_AudioFormat.SDL_AUDIO_F32, channels = 2, freq = Tape.Rate };
        stream = SDL.SDL_OpenAudioDeviceStream(DefaultPlayback, ref spec, pull, IntPtr.Zero);
        if (stream == IntPtr.Zero)
        {
            WhyNot = Sentence("no sound device could be opened", SDL.SDL_GetError());
            Close();
            return;
        }
        if (!SDL.SDL_ResumeAudioStreamDevice(stream))
        {
            WhyNot = Sentence("the sound device would not start", SDL.SDL_GetError());
            Close();
        }
    }

    static string Sentence(string what, string? sdl) =>
        string.IsNullOrWhiteSpace(sdl) ? $"No sound: {what}." : $"No sound: {what} ({sdl.Trim().TrimEnd('.')}).";

    // SDL's thread asks for more: whole blocks from the mixer until it has what it asked for.
    void Pull(IntPtr userdata, IntPtr into, int additional, int total)
    {
        if (Volatile.Read(ref failed) != 0) return; // stopped: SDL plays silence
        try
        {
            int n = Volatile.Read(ref pulls) + 1;
            Volatile.Write(ref pulls, n);
            if (n == 8) madeFrom = GC.GetAllocatedBytesForCurrentThread();
            for (int wanted = additional; wanted > 0; wanted -= block.Length * sizeof(float))
            {
                source(block);
                if (tap != null && tapped < tap.Length)
                {
                    int count = Math.Min(block.Length, tap.Length - tapped);
                    Array.Copy(block, 0, tap, tapped, count);
                    Volatile.Write(ref tapped, tapped + count);
                }
                fixed (float* p = block) SDL.SDL_PutAudioStreamData(into, (IntPtr)p, block.Length * sizeof(float));
            }
            if (madeFrom >= 0) Volatile.Write(ref made, GC.GetAllocatedBytesForCurrentThread() - madeFrom);
        }
        catch (Exception e)
        {
            // Nothing may be thrown back into SDL's thread: the sound stops for good, the game plays on, and
            // the player is told (the sentence is made once, here).
            Volatile.Write(ref stopped, $"No sound: the sound stopped ({e.Message.Trim().TrimEnd('.')}).");
            Volatile.Write(ref failed, 1);
        }
    }

    void Close()
    {
        if (stream != IntPtr.Zero) SDL.SDL_DestroyAudioStream(stream); // waits for a pull under way to end
        stream = IntPtr.Zero;
        if (initialised) SDL.SDL_QuitSubSystem(SDL.SDL_InitFlags.SDL_INIT_AUDIO);
        initialised = false;
    }

    public void Dispose()
    {
        try
        {
            Close();
        }
        catch (Exception e) when (e is DllNotFoundException or EntryPointNotFoundException)
        {
            // Nothing was opened.
        }
        GC.KeepAlive(pull);
    }
}
