// What the living plants sound like (decision 0266; SoundLibrary.cs is the hub): what is green and wet creaks and squeaks as leaves do that are bent; a mushroom is soft, and lets go of air; a root bawls like a small child that has been woken; and a stump is a door that nobody has opened for a hundred years.

using Engine;
using Engine.Audio;
using Game.Content;
using static Engine.Audio.Gestures;

namespace Game.Audio;

public static partial class SoundLibrary
{
    static IEnumerable<SoundDef> OfThePlants() =>
    [
        new("cactus.wakes", 3, CactusWakes, Stray: 0.8, Most: 2, What: "a cactus opens its eyes: something green that stretches"),
        new("cactus.trembles", 3, CactusTrembles, Stray: 0.9, Most: 2, What: "its thorns rattle: that is when to step aside"),
        new("thorns.fly", 4, ThornsFly, Stray: 1.0, Most: 3, What: "three of them at once"),
        new("thorn.sticks", 4, ThornSticks, Stray: 1.4, Most: 4, What: "a thorn in something"),
        new("hurt.cactus", 4, HurtCactus, Stray: 1.2, Most: 3, What: "it is struck: wet and full"),
        new("die.cactus", 2, DieCactus, Stray: 0.6, Most: 2, What: "it goes over, and all the water in it with it"),
        new("snapper.draws", 3, SnapperDraws, Stray: 0.8, Most: 2, What: "a snapper draws back: a vine pulled tight"),
        new("snapper.shoots", 3, SnapperShoots, Stray: 0.8, Most: 2, What: "and lets go"),
        new("snapper.bites", 4, SnapperBites, Stray: 1.1, Most: 3, What: "its jaws shut"),
        new("hurt.snapper", 4, HurtSnapper, Stray: 1.1, Most: 3, What: "it is struck: a leaf that tears, and a hiss"),
        new("die.snapper", 2, DieSnapper, Stray: 0.6, Most: 2, What: "its head comes down among its leaves"),
        new("stoolie.hums", 4, StoolieHums, Stray: 1.2, Most: 1, What: "some stoolies go by in a line, and hum (heard of itself)"),
        new("stoolie.swells", 3, StoolieSwells, Stray: 0.7, Most: 3, What: "one of them takes a breath, and a longer one: that is when to go"),
        new("spores.puff", 3, SporesPuff, Stray: 0.8, Most: 3, What: "and lets go of it"),
        new("hurt.stoolie", 4, HurtStoolie, Stray: 1.3, Most: 3, What: "it is struck: a soft knock, and an oh"),
        new("die.stoolie", 2, DieStoolie, Stray: 0.8, Most: 2, What: "a cap rolls over"),
        new("rootling.bawls", 3, RootlingBawls, Stray: 1.0, Most: 2, What: "a root has been woken, and bawls"),
        new("rootling.runs", 4, RootlingRuns, Stray: 1.3, Most: 3, What: "and runs: bare wooden feet"),
        new("hurt.rootling", 4, HurtRootling, Stray: 1.3, Most: 2, What: "it is struck, and squeals"),
        new("die.rootling", 3, DieRootling, Stray: 0.9, Most: 2, What: "pulled out like any other"),
        new("stumper.creaks", 4, StumperCreaks, Stray: 0.7, Most: 1, What: "a stump that walks, near: old wood (heard of itself)"),
        new("stumper.wakes", 2, StumperWakes, Stray: 0.5, Most: 2, What: "a stump gets up: roots torn out of the ground"),
        new("stumper.heaves", 3, StumperHeaves, Stray: 0.6, Most: 2, What: "it takes its branches up"),
        new("stumper.slams", 3, StumperSlams, Stray: 0.7, Most: 2, What: "and brings them down"),
        new(Cues.RootComes, 5, RootComes, Stray: 1.5, Most: 5, What: "a root breaks up through the ground"),
        new("hurt.stumper", 4, HurtStumper, Stray: 1.0, Most: 3, What: "a blow on bark"),
        new("die.stumper", 2, DieStumper, Stray: 0.4, Most: 1, What: "a stump comes apart: a tree that falls, and is not very tall"),
        new("pitcher.gurgles", 4, PitcherGurgles, Stray: 1.0, Most: 1, What: "a pitcher, near: something stands in it (heard of itself)"),
        new("pitcher.fills", 3, PitcherFills, Stray: 0.7, Most: 2, What: "it fills, from low to high, as a bottle does: when it is full it spits"),
        new("pitcher.spits", 3, PitcherSpits, Stray: 0.8, Most: 2, What: "and there it goes"),
        new("orb.bursts", 4, OrbBursts, Stray: 1.0, Most: 3, What: "a ball of sap bursts where it comes down"),
        new("sap.splashes", 3, SapSplashes, Stray: 0.9, Most: 3, What: "and lies there, and eats at the ground"),
        new("hurt.pitcher", 4, HurtPitcher, Stray: 1.1, Most: 3, What: "it is struck: a jug that is full"),
        new("die.pitcher", 2, DiePitcher, Stray: 0.5, Most: 1, What: "it is poured out"),
        new(Cues.TrapSnaps, 3, TrapSnaps, Stray: 0.8, Most: 3, What: "jaws that somebody laid out shut on somebody else"),
    ];

    // Something green and full of water that is bent: a squeak as of a wet leaf, one or two after another.
    static void Leafy(Tape t, double at, double lasts, double from, double to, double loud, Mulberry32 h)
    {
        Creak(t, at, lasts, from, to, loud, h);
        Creak(t, at + 0.35 * lasts, 0.55 * lasts, from * 1.5, to * 1.5, 0.35 * loud, h);
    }

    // Bark: a dry knock with little to it but its first moment.
    static void Bark(Tape t, double at, double hz, double loud, Mulberry32 h)
    {
        Knock(t, at, hz * h.Between(0.93, 1.07), 0.030, loud, (1, 1, 1), (1.63, 0.6, 0.6), (2.71, 0.35, 0.4));
        Burst(t, at, 0.012, 600, 3200, 0.45 * loud, h);
    }

    // Earth that is broken from below.
    static void Breaks(Tape t, double at, double lasts, double loud, Mulberry32 h)
    {
        Burst(t, at, 0.03, 90, 900, loud, h);
        Grains(t, at, lasts, (int)(90 * lasts), 260, 2600, 0.5 * loud, h);
    }

    static Tape CactusWakes(Mulberry32 h)
    {
        var t = new Tape(0.7);
        Leafy(t, 0.0, 0.42, 210, 520, 0.7, h);
        for (int k = 0; k < 6; k++) Ting(t, 0.34 + 0.035 * k, h.Between(3300.0, 4700.0), 0.02, 0.16);
        return t.Peak(-20);
    }

    static Tape CactusTrembles(Mulberry32 h)
    {
        var t = new Tape(0.55);
        for (int k = 0; k < 15; k++) Ting(t, 0.026 * k + h.Between(0.0, 0.008), h.Between(2900.0, 4600.0), 0.014, 0.16 + 0.03 * k);
        Creak(t, 0.02, 0.42, 320, 690, 0.35, h);
        return t.Peak(-21);
    }

    static Tape ThornsFly(Mulberry32 h)
    {
        var t = new Tape(0.3);
        for (int k = 0; k < 3; k++)
        {
            Burst(t, 0.012 * k, 0.006, 1500, 6000, 0.6, h);
            Swish(t, 0.012 * k, 0.16, 4200 + 500 * k, 1800, 0.5, h);
        }
        Knock(t, 0.0, 330, 0.02, 0.6);
        return t.Peak(-18);
    }

    static Tape ThornSticks(Mulberry32 h)
    {
        var t = new Tape(0.16);
        Knock(t, 0.0, 1250 * h.Between(0.9, 1.1), 0.014, 0.8, (1, 1, 1), (2.7, 0.4, 0.5));
        Burst(t, 0.0, 0.006, 1200, 5200, 0.4, h);
        return t.Peak(-23);
    }

    static Tape HurtCactus(Mulberry32 h)
    {
        var t = new Tape(0.3);
        Knock(t, 0.0, 205 * h.Between(0.92, 1.08), 0.045, 0.9, (1, 1, 1), (1.9, 0.4, 0.6));
        Burst(t, 0.0, 0.03, 300, 2600, 0.6, h);
        Wet(t, 0.02, 3, 0.03, 520, 1100, 0.3, h);
        return t.Peak(-17);
    }

    static Tape DieCactus(Mulberry32 h)
    {
        var t = new Tape(1.2);
        Leafy(t, 0.0, 0.34, 460, 150, 0.8, h);
        Burst(t, 0.34, 0.06, 120, 1500, 0.9, h);
        Knock(t, 0.34, 120, 0.08, 0.8);
        Gurgle(t, 0.38, 0.55, 260, 110, 0.55, h);
        for (int k = 0; k < 9; k++) Drop(t, 0.46 + 0.065 * k, h.Between(700.0, 1700.0), 0.22 * (1 - k / 11.0));
        return t.Peak(-16);
    }

    static Tape SnapperDraws(Mulberry32 h)
    {
        var t = new Tape(0.5);
        Creak(t, 0.0, 0.38, 130, 420, 0.8, h);
        Swish(t, 0.06, 0.34, 600, 2100, 0.35, h);
        return t.Peak(-20);
    }

    static Tape SnapperShoots(Mulberry32 h)
    {
        var t = new Tape(0.35);
        Swish(t, 0.0, 0.24, 700, 2900, 0.9, h);
        Knock(t, 0.0, 180, 0.04, 0.5);
        return t.Peak(-18);
    }

    static Tape SnapperBites(Mulberry32 h)
    {
        var t = new Tape(0.28);
        Clack(t, 0.0, 740, 0.9, h);
        Clack(t, 0.022, 1020, 0.6, h);
        Burst(t, 0.01, 0.03, 250, 1900, 0.6, h);
        Wet(t, 0.05, 3, 0.03, 420, 820, 0.25, h);
        return t.Peak(-16.5);
    }

    static Tape HurtSnapper(Mulberry32 h)
    {
        var t = new Tape(0.34);
        Burst(t, 0.0, 0.05, 500, 4200, 0.7, h);
        Knock(t, 0.0, 240 * h.Between(0.9, 1.1), 0.035, 0.7);
        Air(t, 0.04, 0.24, 2600, 6400, 0.22, h);
        return t.Peak(-17.5);
    }

    static Tape DieSnapper(Mulberry32 h)
    {
        var t = new Tape(1.1);
        Air(t, 0.0, 0.5, 1800, 5200, 0.3, h);
        Leafy(t, 0.05, 0.45, 540, 140, 0.7, h);
        Burst(t, 0.50, 0.05, 130, 1700, 0.8, h);
        Clack(t, 0.52, 520, 0.5, h);
        for (int k = 0; k < 4; k++) Burst(t, 0.60 + 0.07 * k, 0.03, 700, 3600, 0.22 - 0.04 * k, h);
        return t.Peak(-16.5);
    }

    static Tape StoolieHums(Mulberry32 h)
    {
        var t = new Tape(1.5);
        ReadOnlySpan<double> tune = [196.0, 220.0, 196.0, 174.6];
        for (int k = 0; k < 4; k++)
        {
            Voiced(t, 0.30 * k, 0.24, tune[k], 1.0, (330, 820), 0.55);
            Knock(t, 0.30 * k, 150, 0.03, 0.4);
        }
        return t.Peak(-24.5);
    }

    static Tape StoolieSwells(Mulberry32 h)
    {
        var t = new Tape(1.2);
        Air(t, 0.0, 0.40, 500, 1500, 0.35, h);
        Air(t, 0.46, 0.62, 600, 2600, 0.55, h);
        Creak(t, 0.50, 0.55, 150, 340, 0.45, h);
        return t.Peak(-20);
    }

    static Tape SporesPuff(Mulberry32 h)
    {
        var t = new Tape(1.1);
        Burst(t, 0.0, 0.07, 90, 1100, 0.9, h);
        Knock(t, 0.0, 130, 0.06, 0.8);
        Air(t, 0.02, 0.95, 900, 3600, 0.5, h);
        return t.Peak(-18);
    }

    static Tape HurtStoolie(Mulberry32 h)
    {
        var t = new Tape(0.32);
        Knock(t, 0.0, 168 * h.Between(0.92, 1.08), 0.05, 0.9, (1, 1, 1), (1.5, 0.3, 0.6));
        Burst(t, 0.0, 0.03, 200, 1300, 0.5, h);
        Voiced(t, 0.04, 0.18, h.Between(300.0, 350.0), 0.8, (420, 900), 0.35);
        return t.Peak(-17.5);
    }

    static Tape DieStoolie(Mulberry32 h)
    {
        var t = new Tape(0.95);
        Voiced(t, 0.0, 0.34, 330, 0.55, (420, 900), 0.5);
        for (int k = 0; k < 4; k++) Knock(t, 0.26 + 0.13 * k, 150 - 8 * k, 0.05, 0.7 - 0.14 * k, (1, 1, 1), (1.5, 0.3, 0.6));
        Air(t, 0.24, 0.5, 900, 3000, 0.2, h);
        return t.Peak(-17);
    }

    static Tape RootlingBawls(Mulberry32 h)
    {
        var t = new Tape(0.8);
        double hz = h.Between(560.0, 640.0);
        Voiced(t, 0.0, 0.26, hz, 1.25, (860, 1500), 0.8);
        Voiced(t, 0.24, 0.44, hz * 1.22, 0.78, (920, 1700), 0.9);
        Creak(t, 0.0, 0.12, 500, 900, 0.3, h);
        return t.Peak(-18);
    }

    static Tape RootlingRuns(Mulberry32 h)
    {
        var t = new Tape(0.6);
        for (int k = 0; k < 6; k++) Knock(t, 0.085 * k + h.Between(0.0, 0.012), (k % 2 == 0 ? 620 : 540) * h.Between(0.95, 1.05), 0.018, 0.7 - 0.05 * k, (1, 1, 1), (2.6, 0.3, 0.5));
        Voiced(t, 0.05, 0.10, 700, 1.1, (900, 1700), 0.22);
        Voiced(t, 0.24, 0.10, 760, 1.1, (900, 1700), 0.18);
        return t.Peak(-21);
    }

    static Tape HurtRootling(Mulberry32 h)
    {
        var t = new Tape(0.3);
        Knock(t, 0.0, 480 * h.Between(0.94, 1.06), 0.02, 0.6);
        Squeak(t, 0.0, 900, 1500, 0.14, 0.6);
        return t.Peak(-18);
    }

    static Tape DieRootling(Mulberry32 h)
    {
        var t = new Tape(0.6);
        Squeak(t, 0.0, 1300, 520, 0.22, 0.6);
        Burst(t, 0.18, 0.05, 160, 1500, 0.7, h);
        Grains(t, 0.20, 0.3, 26, 400, 2600, 0.35, h);
        Knock(t, 0.18, 260, 0.04, 0.6);
        return t.Peak(-17.5);
    }

    static Tape StumperCreaks(Mulberry32 h)
    {
        var t = new Tape(1.1);
        Creak(t, 0.0, 0.62, h.Between(70.0, 90.0), 128, 0.9, h);
        Creak(t, 0.55, 0.40, 150, 96, 0.6, h);
        return t.Peak(-24);
    }

    static Tape StumperWakes(Mulberry32 h)
    {
        var t = new Tape(1.1);
        Creak(t, 0.0, 0.62, 62, 190, 0.9, h);
        for (int k = 0; k < 4; k++) Breaks(t, 0.16 + 0.15 * k, 0.16, 0.7 - 0.08 * k, h);
        Groan(t, 0.20, 0.7, 74, 104, 0.7, h);
        return t.Peak(-16.5);
    }

    static Tape StumperHeaves(Mulberry32 h)
    {
        var t = new Tape(0.65);
        Creak(t, 0.0, 0.50, 86, 250, 0.9, h);
        Swish(t, 0.10, 0.42, 380, 1400, 0.3, h);
        return t.Peak(-19);
    }

    static Tape StumperSlams(Mulberry32 h)
    {
        var t = new Tape(0.6);
        Knock(t, 0.0, 74, 0.10, 1.0, (1, 1, 1), (1.7, 0.4, 0.6));
        Burst(t, 0.0, 0.06, 80, 1300, 0.9, h);
        Bark(t, 0.008, 290, 0.6, h);
        Grains(t, 0.05, 0.34, 30, 300, 2400, 0.3, h);
        return t.Peak(-14.5);
    }

    static Tape RootComes(Mulberry32 h)
    {
        var t = new Tape(0.42);
        Breaks(t, 0.0, 0.24, 0.9, h);
        Creak(t, 0.0, 0.18, 150, 380, 0.6, h);
        Knock(t, 0.0, 130 * h.Between(0.92, 1.1), 0.05, 0.7);
        return t.Peak(-18);
    }

    static Tape HurtStumper(Mulberry32 h)
    {
        var t = new Tape(0.28);
        Bark(t, 0.0, 236, 1.0, h);
        Knock(t, 0.0, 110, 0.05, 0.5);
        Grains(t, 0.02, 0.16, 12, 900, 3800, 0.28, h);
        return t.Peak(-16.5);
    }

    static Tape DieStumper(Mulberry32 h)
    {
        var t = new Tape(1.5);
        Creak(t, 0.0, 0.66, 210, 58, 1.0, h);
        for (int k = 0; k < 5; k++) Bark(t, 0.30 + 0.07 * k, 300 - 26 * k, 0.5, h);
        Knock(t, 0.72, 62, 0.14, 1.0, (1, 1, 1), (1.7, 0.4, 0.6));
        Burst(t, 0.72, 0.08, 70, 1100, 0.9, h);
        Grains(t, 0.76, 0.6, 50, 300, 2600, 0.3, h);
        return t.Peak(-15);
    }

    static Tape PitcherGurgles(Mulberry32 h)
    {
        var t = new Tape(0.95);
        Gurgle(t, 0.0, 0.62, h.Between(170.0, 210.0), 150, 0.7, h);
        Wet(t, 0.10, 5, 0.12, 380, 900, 0.4, h);
        return t.Peak(-24.5);
    }

    static Tape PitcherFills(Mulberry32 h)
    {
        var t = new Tape(1.1);
        // As a bottle under a tap: what is left of the air in it sings higher and higher.
        for (int k = 0; k < 15; k++) Bubble(t, 0.062 * k + h.Between(0.0, 0.02), 190 * Math.Pow(2, k / 7.5), 0.34 + 0.02 * k, h);
        Swells(t, 0.05, 0.95, 150, 0.35);
        return t.Peak(-19.5);
    }

    static Tape PitcherSpits(Mulberry32 h)
    {
        var t = new Tape(0.4);
        Burst(t, 0.0, 0.03, 200, 2200, 0.8, h);
        Bloop(t, 0.0, 330, 0.9, 0.45);
        Swish(t, 0.02, 0.22, 800, 2300, 0.4, h);
        return t.Peak(-17);
    }

    static Tape OrbBursts(Mulberry32 h)
    {
        var t = new Tape(0.5);
        Burst(t, 0.0, 0.05, 160, 2600, 0.9, h);
        Bloop(t, 0.0, 240, 0.8, 0.5);
        for (int k = 0; k < 7; k++) Drop(t, 0.05 + 0.035 * k, h.Between(600.0, 1500.0), 0.3 * (1 - k / 9.0));
        return t.Peak(-17);
    }

    static Tape SapSplashes(Mulberry32 h)
    {
        var t = new Tape(1.2);
        Wet(t, 0.0, 9, 0.11, 420, 1300, 0.35, h);
        Air(t, 0.02, 1.05, 2400, 6200, 0.26, h);
        return t.Peak(-22.5);
    }

    static Tape HurtPitcher(Mulberry32 h)
    {
        var t = new Tape(0.36);
        Knock(t, 0.0, 186 * h.Between(0.92, 1.08), 0.06, 0.9, (1, 1, 1), (2.1, 0.5, 0.6));
        Burst(t, 0.0, 0.03, 300, 2400, 0.5, h);
        Gurgle(t, 0.03, 0.20, 240, 170, 0.4, h);
        return t.Peak(-17.5);
    }

    static Tape DiePitcher(Mulberry32 h)
    {
        var t = new Tape(1.3);
        Leafy(t, 0.0, 0.30, 380, 130, 0.6, h);
        Burst(t, 0.28, 0.08, 120, 1900, 0.9, h);
        for (int k = 0; k < 8; k++) Bloop(t, 0.30 + 0.085 * k, 420 - 34 * k, 0.5 - 0.045 * k, 0.55);
        Air(t, 0.34, 0.8, 700, 3200, 0.3, h);
        return t.Peak(-16.5);
    }

    static Tape TrapSnaps(Mulberry32 h)
    {
        var t = new Tape(0.4);
        Swish(t, 0.0, 0.05, 900, 3000, 0.5, h);
        Clack(t, 0.035, 620, 1.0, h);
        Clack(t, 0.055, 880, 0.7, h);
        Knock(t, 0.035, 120, 0.06, 0.8);
        Leafy(t, 0.07, 0.24, 240, 400, 0.35, h);
        return t.Peak(-15);
    }
}
