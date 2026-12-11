// The sounds of fighting (SoundLibrary.cs is the hub): blows through the air and a bite (Game.Content's
// blows), a bow loosed and a shot landing (shots), and bodies hurt and dying, by family (BodySounds).

using Engine;
using Engine.Audio;
using static Engine.Audio.Gestures;

namespace Game.Audio;

public static partial class SoundLibrary
{
    static IEnumerable<SoundDef> Fight() =>
    [
        new("swing.light", 3, SwingLight, Stray: 1.5, Most: 3, What: "a fist or a pick through the air: a short swish"),
        new("swing.blade", 3, SwingBlade, Stray: 1, Most: 3, What: "a sword through the air: a longer, higher swish"),
        new("bite", 3, Bite, Stray: 1, Most: 3, What: "a creature's bite: a low rush and a snap"),
        new("loose.bow", 3, LooseBow, Stray: 0.8, Most: 3, What: "a bow loosed: a twang and a whoosh"),
        new("shot.lands", 3, ShotLands, Stray: 1, Most: 4, What: "a shot landing on a wall: a thunk"),
        new("hurt.beast", 3, HurtBeast, Stray: 1, Most: 3, What: "a creature hurt: a thump and a falling cry of air"),
        new("die.beast", 2, DieBeast, Stray: 0.8, Most: 2, What: "a creature dying: a heavy thump, a long falling breath, grit"),
        new("hurt.player", 3, HurtPlayer, Stray: 0.6, Most: 2, What: "the player hurt: a thump with a little ring"),
        new("die.player", 1, DiePlayer, Most: 1, What: "the player dying: a deep thump, falling air, three falling bells"),
    ];

    static Tape SwingLight(Mulberry32 h)
    {
        var t = new Tape(0.14);
        Swish(t, 0, 0.12, 500 * h.Between(0.9, 1.1), 2200, 1, h);
        return t.Peak(-17);
    }

    static Tape SwingBlade(Mulberry32 h)
    {
        var t = new Tape(0.22);
        Swish(t, 0, 0.18, 700 * h.Between(0.9, 1.1), 4000, 1, h);
        Swish(t, 0.01, 0.17, 1400, 6000, 0.4, h);
        return t.Peak(-13);
    }

    static Tape Bite(Mulberry32 h)
    {
        var t = new Tape(0.3);
        Swish(t, 0, 0.12, 260, 180, 0.6, h);
        Burst(t, 0.08, 0.02, 800, 5000, 1, h);
        Knock(t, 0.08, 180 * h.Between(0.9, 1.1), 0.03, 0.8);
        return t.Peak(-9);
    }

    static Tape LooseBow(Mulberry32 h)
    {
        var t = new Tape(0.4);
        Knock(t, 0, 180 * h.Between(0.95, 1.05), 0.06, 1, (1, 1, 1), (2, 0.4, 0.6), (3, 0.2, 0.4));
        Swish(t, 0.01, 0.15, 900, 3000, 0.6, h);
        return t.Peak(-11);
    }

    static Tape ShotLands(Mulberry32 h)
    {
        var t = new Tape(0.2);
        Knock(t, 0, 300 * h.Between(0.92, 1.08), 0.025, 1, Wooden);
        Burst(t, 0, 0.015, 800, 6000, 0.5, h);
        return t.Peak(-10);
    }

    static Tape HurtBeast(Mulberry32 h)
    {
        var t = new Tape(0.4);
        Knock(t, 0, 100 * h.Between(0.9, 1.1), 0.05, 1);
        Burst(t, 0, 0.05, 300, 3000, 0.6, h);
        Swish(t, 0.02, 0.15, 1300, 700, 0.5, h);
        return t.Peak(-9);
    }

    static Tape DieBeast(Mulberry32 h)
    {
        var t = new Tape(1);
        Knock(t, 0, 70 * h.Between(0.9, 1.1), 0.12, 1);
        Burst(t, 0, 0.25, 200, 2000, 0.6, h);
        Swish(t, 0.02, 0.4, 900, 250, 0.7, h);
        Grains(t, 0.05, 0.3, 20, 300, 1500, 0.2, h);
        return t.Peak(-8);
    }

    static Tape HurtPlayer(Mulberry32 h)
    {
        var t = new Tape(0.3);
        Knock(t, 0, 130 * h.Between(0.93, 1.07), 0.04, 1);
        Burst(t, 0, 0.03, 500, 4000, 0.5, h);
        Knock(t, 0, 650, 0.02, 0.25);
        return t.Peak(-9);
    }

    static Tape DiePlayer(Mulberry32 h)
    {
        var t = new Tape(1.8);
        Knock(t, 0, 60, 0.2, 1);
        Swish(t, 0, 0.6, 1200, 200, 0.5, h);
        Ting(t, 0.1, Levels.NoteHz(76), 0.4, 0.3);
        Ting(t, 0.3, Levels.NoteHz(72), 0.45, 0.3);
        Ting(t, 0.5, Levels.NoteHz(67), 0.6, 0.35);
        return t.Peak(-8);
    }
}
