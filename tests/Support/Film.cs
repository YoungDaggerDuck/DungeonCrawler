// A film of a scripted play in the window: its frames as pictures, numbered, in a folder of build/shots, and what is heard. Whoever plays it plays with its Hands.
//
// In the suite a film is thin, so as to cost little: a picture each quarter of a second, and no sound. Made to be watched (SANDBOX_FILM=1), it has a picture each thirtieth of a second and, beside them,
// sound.wav: what the game's own soundscape and mixer make of it at the default volumes. tools/film.sh joins the two.

using Engine.Audio;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Audio;
using Game.Client;
using Game.Sim;

namespace Tests;

public sealed class Film : IDisposable
{
    /// <summary>True if films are being made to be watched.</summary>
    public static readonly bool Watched = Environment.GetEnvironmentVariable("SANDBOX_FILM") == "1";

    /// <summary>How many frames of the game go by from one picture to the next.</summary>
    public static readonly int Every = Watched ? 2 : 15;

    readonly string folder;
    readonly WindowShots window;
    readonly Mixer? mixer;
    readonly List<float> heard = [];
    readonly float[] block = new float[Mixer.Block * 2];
    long owed;
    int frame;

    public Hands Hands { get; }

    /// <summary>Begins a film of a session in a folder of build/shots, named by its parts.</summary>
    public Film(Renderer2D renderer, GameSession session, params string[] name)
    {
        folder = Repo.PathOf(["build", "shots", .. name]);
        if (Directory.Exists(folder)) Directory.Delete(folder, true);
        var art = new ArtLibrary();
        Soundscape? scape = null;
        if (Watched)
        {
            SoundBank bank = SoundLibrary.Make();
            mixer = new Mixer(bank, Music.Make());
            scape = new Soundscape(bank, mixer, 7);
            scape.SetVolumes(Settings.DefaultMusic, Settings.DefaultSounds);
        }
        Hands = new Hands(session, art, sound: scape);
        window = new WindowShots(renderer, art, Hands, folder);
        Hands.AfterFrame = _ => Next();
    }

    void Next()
    {
        if (frame % Every == 0) window.Save($"{frame / Every:0000}");
        frame++;
        if (mixer == null) return;
        for (owed += Tape.Rate / 60; owed >= Mixer.Block; owed -= Mixer.Block)
        {
            mixer.Render(block);
            heard.AddRange(block);
        }
    }

    public void Dispose()
    {
        window.Dispose();
        if (mixer != null) Wav.Write(Path.Combine(folder, "sound.wav"), heard.ToArray(), 2);
    }
}
