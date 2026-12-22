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
        // The slimes' (decision 0114).
        new("slime.plops", 4, SlimePlops, Stray: 1.5, Most: 4, What: "a slime coming down from a hop: a small wet slap"),
        new("slime.leaps", 3, SlimeLeaps, Stray: 1, Most: 3, What: "a slime leaping: a stretch going up, and air"),
        new("slime.slams", 3, SlimeSlams, Stray: 0.8, Most: 3, What: "a slime coming down hard: a deep, wet thump"),
        new("slime.gulps", 2, SlimeGulps, Stray: 0.5, Most: 2, What: "a slime taking someone in: two gulps going down"),
        new("hurt.slime", 3, HurtSlime, Stray: 1.2, Most: 3, What: "a slime struck: a soft slap and a wobble"),
        new("die.slime", 3, DieSlime, Stray: 1, Most: 3, What: "a slime bursting: a wet pop and drops falling"),
        new("ember.hisses", 2, EmberHisses, Stray: 0.4, Most: 2, What: "an ember slime swelling: a hiss that climbs, crackling"),
        new("ember.bursts", 2, EmberBursts, Stray: 0.5, Most: 2, What: "an ember slime blowing up: a deep blast and falling grit"),
        new("skull.spat", 3, SkullSpat, Stray: 0.8, Most: 2, What: "a skull spat out: a pop and a whirr"),
        new("skull.knocks", 3, SkullKnocks, Stray: 1, Most: 3, What: "a skull knocking on a wall: two dry clacks"),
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

    // A drop's voice: a tone that slides from one height to another as it fades, quick for a plop and slow for a gulp.
    static void Slide(Tape t, double at, double seconds, double from, double to, double level)
    {
        double phase = 0;
        int first = (int)(at * Tape.Rate), count = (int)(seconds * Tape.Rate);
        for (int i = 0; i < count; i++)
        {
            double u = i / (double)count, hz = from + (to - from) * u;
            phase += 2 * Math.PI * hz / Tape.Rate;
            double swell = Math.Min(1, u * 12) * (1 - u) * (1 - u);
            t.Add(first + i, Math.Sin(phase) * level * swell);
        }
    }

    static Tape SlimePlops(Mulberry32 h)
    {
        var t = new Tape(0.2);
        Slide(t, 0, 0.09, 210 * h.Between(0.9, 1.1), 420, 1);
        Burst(t, 0, 0.02, 500, 2600, 0.45, h);
        return t.Peak(-19);
    }

    static Tape SlimeLeaps(Mulberry32 h)
    {
        var t = new Tape(0.32);
        Slide(t, 0, 0.2, 150 * h.Between(0.92, 1.08), 460, 1);
        Swish(t, 0.05, 0.18, 400, 1800, 0.35, h);
        return t.Peak(-13);
    }

    static Tape SlimeSlams(Mulberry32 h)
    {
        var t = new Tape(0.45);
        Knock(t, 0, 74 * h.Between(0.93, 1.07), 0.09, 1);
        Slide(t, 0.01, 0.12, 320, 130, 0.6);
        Burst(t, 0, 0.06, 300, 2400, 0.7, h);
        Grains(t, 0.06, 0.16, 12, 500, 2200, 0.2, h);
        return t.Peak(-8);
    }

    static Tape SlimeGulps(Mulberry32 h)
    {
        var t = new Tape(0.5);
        Slide(t, 0, 0.16, 420 * h.Between(0.95, 1.05), 120, 1);
        Slide(t, 0.17, 0.2, 300, 84, 0.9);
        Burst(t, 0, 0.05, 250, 1600, 0.4, h);
        return t.Peak(-8);
    }

    static Tape HurtSlime(Mulberry32 h)
    {
        var t = new Tape(0.3);
        Burst(t, 0, 0.03, 400, 3000, 0.7, h);
        Slide(t, 0.005, 0.1, 380 * h.Between(0.92, 1.08), 200, 1);
        Slide(t, 0.1, 0.09, 200, 290, 0.45);
        return t.Peak(-10);
    }

    static Tape DieSlime(Mulberry32 h)
    {
        var t = new Tape(0.8);
        Knock(t, 0, 95 * h.Between(0.93, 1.07), 0.07, 0.8);
        Slide(t, 0, 0.14, 260, 620, 1);
        Burst(t, 0.02, 0.09, 400, 3600, 0.8, h);
        for (int i = 0; i < 4; i++) Slide(t, 0.16 + i * 0.09 * h.Between(0.8, 1.2), 0.05, 360 + 90 * i, 640 + 90 * i, 0.3);
        return t.Peak(-9);
    }

    static Tape EmberHisses(Mulberry32 h)
    {
        var t = new Tape(1.25);
        Swish(t, 0, 1.15, 900, 5200, 0.7, h);
        Slide(t, 0, 1.15, 90 * h.Between(0.96, 1.04), 300, 0.35);
        Grains(t, 0, 1.1, 46, 1200, 6000, 0.35, h);
        return t.Peak(-12);
    }

    static Tape EmberBursts(Mulberry32 h)
    {
        var t = new Tape(1.4);
        Knock(t, 0, 48 * h.Between(0.95, 1.05), 0.22, 1);
        Burst(t, 0, 0.4, 90, 1400, 1, h);
        Burst(t, 0, 0.05, 600, 7000, 0.8, h);
        Grains(t, 0.1, 0.9, 60, 300, 2600, 0.25, h);
        return t.Peak(-7);
    }

    static Tape SkullSpat(Mulberry32 h)
    {
        var t = new Tape(0.4);
        Slide(t, 0, 0.07, 240 * h.Between(0.94, 1.06), 560, 1);
        for (int i = 0; i < 4; i++) Swish(t, 0.05 + i * 0.075, 0.06, 700, 1500, 0.4 - i * 0.07, h);
        return t.Peak(-11);
    }

    static Tape SkullKnocks(Mulberry32 h)
    {
        var t = new Tape(0.22);
        Knock(t, 0, 620 * h.Between(0.94, 1.06), 0.02, 1, Wooden);
        Knock(t, 0.07, 780, 0.015, 0.6, Wooden);
        Burst(t, 0, 0.01, 1500, 7000, 0.4, h);
        return t.Peak(-10);
    }
}
