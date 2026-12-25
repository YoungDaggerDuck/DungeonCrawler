// What the player hears (engine guide §10): the client's listener to the simulation's sounds (Game.Sim's
// Sounds) and the interface's. A sound of the world is heard from its side, fainter with distance, and not at
// all past the edge of hearing; one of the interface is heard in the middle at full strength. Each time, a take
// is chosen and the pitch strays, with a random source of its own, never the session's, so that listening
// changes nothing of what happens. What it decides it posts to the mixer as an order (Engine.Audio's Mixer),
// which plays it on its own thread; with no mixer (no device), it decides and posts nothing.
// It also chooses the music, by place: the title's song on the title, the felt biome's in a world (Music.cs), and
// plays what places give of themselves (Soundscape.Ambient.cs) and what creatures say of themselves (Soundscape.Calls.cs).
// It makes nothing as it hears: the handler is made once, the names are looked up, the orders are structs.

using Engine;
using Engine.Audio;
using Game.Sim;
using Game.Worlds;

namespace Game.Audio;

public sealed partial class Soundscape
{
    /// <summary>Within this many tiles a sound of the world is heard at its full strength.</summary>
    public const double Near = 2.5;

    /// <summary>The edge of hearing, in tiles: past it a sound of the world is not heard at all.</summary>
    public const double Hearing = 22;

    /// <summary>How many tiles to one side a sound is heard from that side alone, as far as it ever is (Leaning).</summary>
    public const double Wide = 12;

    /// <summary>How far to one side a sound ever leans: never wholly into one ear.</summary>
    public const double Leaning = 0.8;

    /// <summary>
    /// What every sound effect is lifted by as it is played (+6 dB): the recipes keep their headroom on the
    /// tape, and the limiter catches a crowd. One number to move all of them against the music.
    /// </summary>
    public const double Lift = 2;

    readonly SoundBank bank;
    readonly Mixer? mixer;
    readonly Mulberry32 random;
    readonly Action<SoundEvent> heard;
    GameSession? session;

    /// <summary>Sounds posted to the mixer; heard past the edge of hearing and so not played; names not in the library.</summary>
    public int Played { get; private set; }
    public int TooFar { get; private set; }
    public int Unknown { get; private set; }

    /// <summary>A soundscape of a bank, playing into a mixer (none for silence), choosing with a seed of its own.</summary>
    public Soundscape(SoundBank bank, Mixer? mixer, uint seed)
    {
        (this.bank, this.mixer) = (bank, mixer);
        random = new Mulberry32(seed);
        heard = Heard;
        ResolveAmbience();
        ResolveCalls();
    }

    public SoundBank Bank => bank;

    public Mixer? Mixer => mixer;

    /// <summary>Listens to a session's sounds, from where its player is; no longer to the one before. Null listens to none.</summary>
    public void Listen(GameSession? next)
    {
        if (session != null) session.Sounds.Heard -= heard;
        session = next;
        if (session != null) session.Sounds.Heard += heard;
        ForgetAmbience();
    }

    /// <summary>The song playing, by name, or "" for none.</summary>
    public string Song { get; private set; } = "";

    /// <summary>
    /// Plays the song of a place (Music: the title, the cave), fading out the one before; the song already
    /// playing goes on as it is. A name the book does not have is silence.
    /// </summary>
    public void PlaySong(string name)
    {
        if (name == Song) return;
        Song = name;
        mixer?.Post(MixOrder.Song(mixer.Songs.Named(name)));
    }

    /// <summary>
    /// The volumes of the music and of the sounds, from 0 to 1, as the player sets them: each heard as its
    /// square, so that a step down sounds like a step down at either end (decision 0043).
    /// </summary>
    public void SetVolumes(double music, double sounds)
    {
        mixer?.Post(MixOrder.Volume(Bus.Music, GainOf(music)));
        mixer?.Post(MixOrder.Volume(Bus.Sounds, GainOf(sounds)));
    }

    /// <summary>The gain a volume is heard at.</summary>
    public static double GainOf(double volume) => Math.Clamp(volume, 0, 1) * Math.Clamp(volume, 0, 1);

    /// <summary>A sound of the interface: in the middle, at full strength.</summary>
    public void Ui(string name) => Play(name, 1, 0);

    /// <summary>A sound the client alone knows of, from a place in the world: somebody's voice. rate: how much higher than its tape, 1 as it is.</summary>
    public void At(string name, double x, double y, double loudness, double rate = 1)
    {
        if (session == null || bank.Named(name) is not { } sound || Placed(x - session.Player.Body.X, y - session.Player.Body.Y) is not { } at) return;
        Play(sound, loudness * at.Gain, at.Pan, rate);
    }

    void Heard(SoundEvent e)
    {
        if (session == null) return;
        Sound? sound = bank.Named(e.Name);
        if (sound == null)
        {
            Unknown++;
            return;
        }
        if (sound.Ui)
        {
            Play(sound, e.Loudness, 0);
            return;
        }
        Body ear = session.Player.Body;
        if (Placed(e.X - ear.X, e.Y - ear.Y) is not { } at)
        {
            TooFar++;
            return;
        }
        Play(sound, e.Loudness * at.Gain, at.Pan);
    }

    /// <summary>
    /// How strong and from which side a sound is heard, some art pixels across and down from the listener: full
    /// strength within Near, falling away to nothing at the edge of hearing; or null past it.
    /// </summary>
    public static (double Gain, double Pan)? Placed(double dx, double dy)
    {
        double tiles = Math.Sqrt(dx * dx + dy * dy) / World.TS;
        if (tiles >= Hearing) return null;
        double near = tiles <= Near ? 1 : (Hearing - tiles) / (Hearing - Near);
        double pan = Math.Clamp(dx / World.TS / Wide, -1, 1) * Leaning;
        return (near * near, pan);
    }

    void Play(string name, double gain, double pan)
    {
        if (bank.Named(name) is { } sound) Play(sound, gain, pan);
        else Unknown++;
    }

    void Play(Sound sound, double gain, double pan, double higher = 1)
    {
        int take = random.Below(sound.Takes.Count);
        double rate = higher * (sound.Stray > 0 ? Levels.FromSemitones(random.Between(-sound.Stray, sound.Stray)) : 1);
        if (mixer == null) return;
        mixer.Post(MixOrder.Play(sound.Id, take, rate, gain * Lift, pan));
        Played++;
    }
}
