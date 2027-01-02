// The third of sound's three layers (engine guide §10): how each name sounds. Every sound is a recipe of
// gestures laid on a tape (Engine.Audio's Gestures), made into a few takes from seeds once, as the game starts
// (Make). The simulation and the content tables name sounds (Game.Content's SoundNames), and so does the
// interface (Game.Ui's UiSounds); tests check that every name is here and that everything here is named.
// All of it is synthesized here: nothing recorded, nothing taken from another game.
//
// Each line is: its name, its takes, its recipe, how far its pitch strays each time (semitones either way),
// the most of it at once, and whether it is the interface's (heard in the middle, wherever the player is).
// The recipes are in parts by subject: the interface and the player's cues here, the ground in
// SoundLibrary.Ground.cs, fighting in SoundLibrary.Fight.cs, natural places and what they give of themselves in
// SoundLibrary.Places.cs, the temple and the waking stone in SoundLibrary.Temple.cs, the two wands in SoundLibrary.Wands.cs, the Starwell in SoundLibrary.Starwell.cs, the keepers' house in SoundLibrary.Keepers.cs, the Blushgrove and what is given in SoundLibrary.Grove.cs, the tavern in SoundLibrary.Tavern.cs, whoever walks with the player in SoundLibrary.Friends.cs, the Stranger's evening in SoundLibrary.Dare.cs, a bed of one's own in SoundLibrary.Home.cs. Levels: a recipe peaks at its own level, and the
// place it is heard from turns it down further (Soundscape).

using Engine;
using Engine.Audio;
using static Engine.Audio.Gestures;

namespace Game.Audio;

public static partial class SoundLibrary
{
    /// <summary>Every sound, as recipes.</summary>
    public static IEnumerable<SoundDef> Defs() => [.. OfTheCaves(), .. OfTheGoblins(), .. OfTheGraves(), .. OfThePots(), .. OfThePlants(), .. OfTheWebs(), .. OfTheHaunts(), .. OfTheFarLands(), .. OfTheNets(), .. OfTrinkets(), .. OfTheKit(), .. OfTheRelics(), .. OfTheShooters(), .. OfTheFarChests(), .. OfTheArsenal(), .. OfSites(), .. OfTheMine(), .. OfFolk(), .. Interface(), .. Ground(), .. Fight(), .. Places(), .. Temple(), .. Wands(), .. Starwell(), .. Keepers(), .. Grove(), .. Tavern(), .. Fishing(), .. Flowery(), .. Friends(), .. Dares(), .. Kings(), .. Sea(), .. Shores(), .. Backs(), .. Metal(), .. Home()];

    /// <summary>Every sound made into its takes: the game does it once, as it starts.</summary>
    public static SoundBank Make() => new(Defs());

    static IEnumerable<SoundDef> Interface() =>
    [
        new("ui.click", 3, Click, Stray: 0.25, Most: 3, Ui: true, What: "a button of the interface: a small dry tick"),
        new("ui.open", 2, Open, Stray: 0.2, Most: 2, Ui: true, What: "a window opens: two soft wooden taps going up, and a breath of air"),
        new("ui.shut", 2, Shut, Stray: 0.2, Most: 2, Ui: true, What: "a window shuts: the same going down"),
        new("ui.paper", 3, Paper, Stray: 0.6, Most: 2, Ui: true, What: "a sheet of paper taken out or put away: the map"),
        new("level.up", 1, LevelUp, Most: 1, Ui: true, What: "a level gained: bells rising up a major chord"),
        new("pickup", 3, Pickup, Stray: 0.6, Most: 4, What: "something taken up: two quick bright drops"),
        new("craft", 2, Craft, Stray: 0.3, Most: 2, What: "something made: tap, tap on wood, and a bell"),
        new("door.opens", 3, DoorOpens, Stray: 0.8, Most: 2, What: "a door opening: a latch, and a short creak going up"),
        new("door.shuts", 3, DoorShuts, Stray: 0.8, Most: 2, What: "a door shutting: a creak going down, and a wooden thump"),
        new("wake", 1, Wake, Most: 1, What: "waking where the player began: a swell of air and two soft bells"),
    ];

    // A small, dry tick of a button.
    static Tape Click(Mulberry32 h)
    {
        var t = new Tape(0.09);
        Knock(t, 0, 1650 * h.Between(0.97, 1.03), 0.012, 1, (1, 1, 1), (2.76, 0.35, 0.5), (5.4, 0.12, 0.3));
        Burst(t, 0, 0.0015, 3000, 9000, 0.4, h);
        return t.Peak(-16);
    }

    // Two soft wooden taps going up, with a breath of air: a window opens.
    static Tape Open(Mulberry32 h)
    {
        var t = new Tape(0.2);
        Knock(t, 0, 520 * h.Between(0.98, 1.02), 0.022, 1, (1, 1, 1), (2.3, 0.3, 0.4));
        Knock(t, 0.045, 780, 0.025, 0.8, (1, 1, 1), (2.3, 0.3, 0.4));
        Swish(t, 0, 0.09, 700, 2600, 0.12, h);
        return t.Peak(-18);
    }

    // The same going down: a window shuts.
    static Tape Shut(Mulberry32 h)
    {
        var t = new Tape(0.2);
        Knock(t, 0, 780 * h.Between(0.98, 1.02), 0.02, 0.8, (1, 1, 1), (2.3, 0.3, 0.4));
        Knock(t, 0.04, 520, 0.025, 1, (1, 1, 1), (2.3, 0.3, 0.4));
        Swish(t, 0, 0.08, 2600, 700, 0.1, h);
        return t.Peak(-19);
    }

    // A rising run of bells up a major chord, the last ringing on: something learnt.
    static Tape LevelUp(Mulberry32 h)
    {
        var t = new Tape(1.4);
        double[] notes = [Levels.NoteHz(84), Levels.NoteHz(88), Levels.NoteHz(91), Levels.NoteHz(96)];
        for (int i = 0; i < notes.Length; i++) Ting(t, i * 0.075, notes[i], i == 3 ? 0.45 : 0.22, 0.55 + 0.12 * i);
        Ting(t, 0.225, Levels.NoteHz(91), 0.4, 0.25);
        Burst(t, 0.2, 0.25, 5000, 14000, 0.05, h);
        return t.Peak(-11);
    }

    // A hinge's creak: a run of small knocks close together, their pitch going from one height to another.
    static void Creak(Tape t, double at, double length, double fromHz, double toHz, double gain, Mulberry32 h)
    {
        double time = 0;
        while (time < length)
        {
            double u = time / length;
            Knock(t, at + time, fromHz + (toHz - fromHz) * u, 0.006, gain * Math.Sin(Math.PI * (0.15 + 0.8 * u)), (1, 1, 1), (2.4, 0.5, 0.6), (4.1, 0.2, 0.4));
            time += 0.0085 * h.Between(0.8, 1.25);
        }
    }

    static Tape DoorOpens(Mulberry32 h)
    {
        var t = new Tape(0.4);
        Knock(t, 0, 1250 * h.Between(0.95, 1.05), 0.008, 0.8, Wooden);
        Burst(t, 0, 0.004, 2000, 8000, 0.4, h);
        Creak(t, 0.03, 0.2, 420 * h.Between(0.9, 1.1), 640, 0.5, h);
        return t.Peak(-16);
    }

    static Tape DoorShuts(Mulberry32 h)
    {
        var t = new Tape(0.45);
        Creak(t, 0, 0.12, 600 * h.Between(0.9, 1.1), 430, 0.35, h);
        Knock(t, 0.13, 145 * h.Between(0.94, 1.06), 0.05, 1, Wooden);
        Burst(t, 0.13, 0.03, 300, 2600, 0.5, h);
        Knock(t, 0.17, 1100, 0.007, 0.35, Wooden);
        return t.Peak(-13);
    }

    // A quick bright pair of drops of water: something taken up.
    static Tape Pickup(Mulberry32 h)
    {
        var t = new Tape(0.25);
        double hz = 1150 * h.Between(0.98, 1.02);
        Ting(t, 0, hz, 0.045, 0.8);
        Ting(t, 0.035, hz * 1.5, 0.06, 0.6);
        return t.Peak(-15);
    }

    // Tap, tap on wood, and a bell: something made.
    static Tape Craft(Mulberry32 h)
    {
        var t = new Tape(0.8);
        Knock(t, 0, 300 * h.Between(0.97, 1.03), 0.03, 1, (1, 1, 1), (2.1, 0.5, 0.6), (3.7, 0.25, 0.4));
        Burst(t, 0, 0.01, 800, 5000, 0.3, h);
        Knock(t, 0.11, 340, 0.03, 0.9, (1, 1, 1), (2.1, 0.5, 0.6), (3.7, 0.25, 0.4));
        Burst(t, 0.11, 0.01, 800, 5000, 0.3, h);
        Ting(t, 0.24, Levels.NoteHz(81), 0.3, 0.55);
        Ting(t, 0.24, Levels.NoteHz(88), 0.25, 0.3);
        return t.Peak(-11);
    }

    // A slow swell of air and two soft bells: waking where the player began.
    static Tape Wake(Mulberry32 h)
    {
        var t = new Tape(1.6);
        Swish(t, 0, 0.6, 200, 1400, 0.35, h);
        Ting(t, 0.35, Levels.NoteHz(72), 0.5, 0.45);
        Ting(t, 0.5, Levels.NoteHz(79), 0.55, 0.4);
        return t.Peak(-12);
    }
}
