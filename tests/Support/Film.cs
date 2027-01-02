// A film of a scripted play in the window: its frames as pictures, numbered, in a folder of build/shots, and what is heard. Whoever plays it plays with its Hands.
//
// In the suite a film is thin, so as to cost little: a picture each quarter of a second, and no sound. Made to be watched (SANDBOX_FILM=1), it has a picture each thirtieth of a second and, beside them,
// sound.wav: what the game's own soundscape and mixer make of it at the default volumes. tools/film.sh joins the two.
//
// A long story is filmed in scenes (Scene, Cut): each has a folder of its own within the film's, with its own pictures and sound, and what is played between one and the next is not kept. tools/film.sh, given the film's folder, lets each dissolve into the next. SANDBOX_SCENES=04,12 makes those scenes alone, by how their names begin (the whole is played all the same, and what was made of the others is left as it is).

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

    /// <summary>How many frames of the game go by from one picture to the next: one or two of sixty a second, as SANDBOX_FPS asks (30, unless it is 60).</summary>
    public static readonly int Every = Watched ? Environment.GetEnvironmentVariable("SANDBOX_FPS") == "60" ? 1 : 2 : 15;

    static readonly string[]? only = Environment.GetEnvironmentVariable("SANDBOX_SCENES")?.Split(',', StringSplitOptions.RemoveEmptyEntries);

    readonly string folder;
    readonly WindowShots window;
    readonly Mixer? mixer;
    readonly List<float> heard = [];
    readonly float[] block = new float[Mixer.Block * 2];
    string scene = "";
    bool rolls = true;
    long owed;
    int frame;

    /// <summary>How many frames of the game go by from one picture to the next in this film: Every, unless a long one is to be thinner in the suite.</summary>
    public int Step { get; init; } = Every;

    /// <summary>How long a bar of the music under it is, in seconds, or 0: a scene then begins at the place in the bar at which the last one ended, so that the dissolve between them keeps the pulse.</summary>
    public double Bar { get; init; }

    /// <summary>How many pictures have been kept in all.</summary>
    public int Pictures { get; private set; }

    public Hands Hands { get; }

    /// <summary>Whether the pointer is seen in it: a film may show it for a scene with a window open, and leave it out of the others.</summary>
    public bool Pointer { get; set; }

    /// <summary>Whether the interface is seen in it: a film of places alone leaves it out.</summary>
    public bool Bars
    {
        get => window.Bars;
        set => window.Bars = value;
    }

    /// <summary>Begins a film of a session in a folder of build/shots, named by its parts.</summary>
    public Film(Renderer2D renderer, GameSession session, params string[] name) : this(renderer, session, true, name) { }

    /// <summary>The same, and whether the pointer is seen in it.</summary>
    public Film(Renderer2D renderer, GameSession session, bool pointer, string[] name)
    {
        Pointer = pointer;
        folder = Repo.PathOf(["build", "shots", .. name]);
        if (Directory.Exists(folder) && only == null) Directory.Delete(folder, true);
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

    /// <summary>Begins a scene, in a folder of its own.</summary>
    public void Scene(string name)
    {
        Cut();
        if (Bar > 0 && begun && Watched)
            for (int k = (int)Math.Round((Math.Ceiling(sinceCut / 60.0 / Bar) * Bar) * 60) - sinceCut; k > 0; k--) Hands.Frame();
        begun = true;
        (scene, rolls, frame, owed) = (name + "/", only == null || only.Any(begins => name.StartsWith(begins, StringComparison.Ordinal)), 0, 0);
        if (!rolls) return;
        string into = Path.Combine(folder, name);
        if (Directory.Exists(into)) Directory.Delete(into, true);
        Directory.CreateDirectory(into);
    }

    /// <summary>Ends it: what is played from here on is not kept, until the next one begins.</summary>
    public void Cut()
    {
        if (rolls && mixer != null && heard.Count > 0) Wav.Write(Path.Combine(folder, scene + "sound.wav"), heard.ToArray(), 2);
        heard.Clear();
        (rolls, sinceCut) = (false, 0);
    }

    int sinceCut;
    bool begun;

    void Next()
    {
        if (rolls && frame % Step == 0)
        {
            window.Save($"{scene}{frame / Step:0000}", Pointer);
            Pictures++;
        }
        if (rolls) frame++;
        else sinceCut++;
        if (mixer == null) return;
        for (owed += Tape.Rate / 60; owed >= Mixer.Block; owed -= Mixer.Block)
        {
            mixer.Render(block);
            if (rolls) heard.AddRange(block);
        }
    }

    public void Dispose()
    {
        window.Dispose();
        Cut();
    }
}
