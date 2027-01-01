// What the spiders, the hare with antlers and the small cloud sound like (decisions 0268 and 0269; SoundLibrary.cs is the hub): hard small feet, all eight of them one after another; silk, which sings as a string does when it is drawn tight; glass and water for the one with the bubble; a hare's hind feet on turf and
// two small wings; and weather, as little of it as fits over somebody's head.

using Engine;
using Engine.Audio;
using Game.Content;
using static Engine.Audio.Gestures;

namespace Game.Audio;

public static partial class SoundLibrary
{
    static IEnumerable<SoundDef> OfTheWebs() =>
    [
        new("spider.clicks", 4, SpiderClicks, Stray: 1.2, Most: 1, What: "a spider near: small hard feet, and then none (heard of itself)"),
        new("spider.drops", 3, SpiderDrops, Stray: 0.8, Most: 2, What: "it comes down its thread, and is there"),
        new("spider.rears", 3, SpiderRears, Stray: 0.9, Most: 3, What: "its forelegs go up, with a hiss: that is when to step aside"),
        new("spider.leaps", 4, SpiderLeaps, Stray: 1.0, Most: 3, What: "and it jumps"),
        new("spider.bites", 4, SpiderBites, Stray: 1.2, Most: 3, What: "two fangs"),
        new(Cues.SpiderClimbs, 3, SpiderClimbs, Stray: 0.8, Most: 2, What: "it has had enough, and goes up its thread"),
        new("hurt.spider", 4, HurtSpider, Stray: 1.3, Most: 3, What: "it is struck: a shell with little in it"),
        new("die.spider", 3, DieSpider, Stray: 0.7, Most: 2, What: "on its back, and its legs drawn in, one after another"),
        new("weaver.rears", 3, WeaverRears, Stray: 0.6, Most: 1, What: "she rises up on her hind legs"),
        new("weaver.winds", 3, WeaverWinds, Stray: 0.6, Most: 1, What: "she winds a thread between her forelegs: a string that is drawn higher and higher"),
        new("weaver.casts", 3, WeaverCasts, Stray: 0.7, Most: 2, What: "and throws it"),
        new(Cues.WeaverHauls, 2, WeaverHauls, Stray: 0.5, Most: 1, What: "it has somebody, and is pulled in"),
        new("weaver.spins", 3, WeaverSpins, Stray: 0.6, Most: 2, What: "a web goes down on the ground: a handful of strings"),
        new("hurt.weaver", 4, HurtWeaver, Stray: 0.9, Most: 2, What: "she is struck: as a thin bell that is cracked"),
        new("die.weaver", 2, DieWeaver, Stray: 0.4, Most: 1, What: "and her last thread gives"),
        new("skater.taps", 4, SkaterTaps, Stray: 1.3, Most: 1, What: "feet on water, as light as drops (heard of itself)"),
        new("skater.sets", 3, SkaterSets, Stray: 0.8, Most: 2, What: "it sets its feet, and its bubble hums"),
        new("skater.slides", 3, SkaterSlides, Stray: 0.8, Most: 2, What: "and comes across in one long slide"),
        new("skater.bumps", 3, SkaterBumps, Stray: 1.0, Most: 2, What: "until something is in its way"),
        new("hurt.skater", 4, HurtSkater, Stray: 1.2, Most: 3, What: "it is struck: a glass with water in it"),
        new("die.skater", 2, DieSkater, Stray: 0.6, Most: 1, What: "its bubble bursts"),
        new("petal.opens", 3, PetalOpens, Stray: 0.9, Most: 3, What: "a flower gets up on eight legs"),
        new("petal.rears", 3, PetalRears, Stray: 1.0, Most: 3, What: "it lifts two of them"),
        new("hurt.petal", 4, HurtPetal, Stray: 1.4, Most: 3, What: "it is struck: petals"),
        new("die.petal", 2, DiePetal, Stray: 0.9, Most: 2, What: "and all of them come down"),
        new("hare.chirrs", 4, HareChirrs, Stray: 1.0, Most: 1, What: "a hare with antlers somewhere in the meadow, grinding its teeth (heard of itself)"),
        new("hare.lands", 5, HareLands, Stray: 1.6, Most: 4, What: "a hop on turf"),
        new("hare.crouches", 3, HareCrouches, Stray: 0.9, Most: 2, What: "it drums with one hind foot: a kick is coming"),
        new("hare.leaps", 3, HareLeaps, Stray: 0.9, Most: 2, What: "off it goes"),
        new("hare.kicks", 3, HareKicks, Stray: 0.8, Most: 2, What: "both feet at once, in the chest"),
        new(Cues.HareGlides, 3, HareGlides, Stray: 0.8, Most: 2, What: "two small wings, as fast as they will go"),
        new(Cues.HareFlops, 3, HareFlops, Stray: 1.0, Most: 2, What: "which is not fast enough"),
        new("hurt.hare", 4, HurtHare, Stray: 1.2, Most: 3, What: "it is struck, and says so"),
        new("die.hare", 2, DieHare, Stray: 0.6, Most: 1, What: "it goes over"),
        new("drizzle.grumbles", 4, DrizzleGrumbles, Stray: 0.9, Most: 1, What: "a small cloud near, in a bad temper (heard of itself)"),
        new("drizzle.darkens", 3, DrizzleDarkens, Stray: 0.5, Most: 2, What: "it goes dark: be somewhere else when this is over"),
        new("drizzle.strikes", 3, DrizzleStrikes, Stray: 0.5, Most: 2, What: "a bolt, a small one; it is right over you"),
        new("hurt.cloud", 4, HurtCloud, Stray: 1.2, Most: 3, What: "it is struck: a cushion full of water"),
        new("die.cloud", 2, DieCloud, Stray: 0.6, Most: 1, What: "it is rained out"),
        new(Cues.RainFalls, 3, RainFalls, Stray: 0.3, Most: 4, What: "rain on a small round of ground, for as long as it takes the next to begin"),
        new("rain.begins", 2, RainBegins, Stray: 0.5, Most: 2, What: "rain comes out of a bottle"),
        new("bottle.breaks", 3, BottleBreaks, Stray: 0.9, Most: 3, What: "the bottle"),
        new(Cues.FireHisses, 4, FireHisses, Stray: 1.2, Most: 4, What: "rain in a flame"),
    ];

    // Eight feet, one after another, so many of them and so fast.
    static void Feet(Tape t, double at, int many, double every, double hz, double loud, Mulberry32 h)
    {
        for (int k = 0; k < many; k++)
        {
            double one = at + every * (k + h.Between(-0.25, 0.25));
            Knock(t, Math.Max(0, one), hz * h.Between(0.82, 1.2), 0.008, loud * h.Between(0.55, 1.0), (1, 1, 1), (2.31, 0.5, 0.5));
        }
    }

    // A thread that is drawn: a string's note that goes from one height to another, with a little of its octave.
    static void Silk(Tape t, double at, double lasts, double from, double to, double loud)
    {
        double a = 0, b = 0;
        int first = (int)(at * Tape.Rate), many = (int)(lasts * Tape.Rate);
        for (int i = 0; i < many && first + i < t.Length; i++)
        {
            double u = i / (double)many, hz = from * Math.Pow(to / from, u * u), much = Math.Min(1, u / 0.06) * (1 - u) * (0.8 + 0.2 * Math.Sin(u * 90));
            a += hz / Tape.Rate;
            b += hz * 2.003 / Tape.Rate;
            t.Add(first + i, loud * much * (Math.Sin(a * 2 * Math.PI) + 0.35 * Math.Sin(b * 2 * Math.PI)));
        }
    }

    static Tape SpiderClicks(Mulberry32 h)
    {
        var t = new Tape(0.9);
        Feet(t, 0.0, 9, 0.030, 1900, 0.7, h);
        Feet(t, 0.46, 7, 0.028, 2100, 0.6, h);
        return t.Peak(-24.5);
    }

    static Tape SpiderDrops(Mulberry32 h)
    {
        var t = new Tape(0.75);
        Silk(t, 0.0, 0.40, 1250, 420, 0.5);
        Air(t, 0.0, 0.38, 900, 3200, 0.25, h);
        Knock(t, 0.40, 170, 0.045, 0.9, (1, 1, 1), (2.1, 0.5, 0.6));
        Feet(t, 0.40, 8, 0.012, 1500, 0.9, h);
        return t.Peak(-17);
    }

    static Tape SpiderRears(Mulberry32 h)
    {
        var t = new Tape(0.5);
        Air(t, 0.0, 0.40, 2600, 6800, 0.55, h);
        Feet(t, 0.0, 5, 0.035, 1700, 0.5, h);
        for (int k = 0; k < 4; k++) Clack(t, 0.14 + 0.05 * k, 1500 + 90 * k, 0.30, h);
        return t.Peak(-20);
    }

    static Tape SpiderLeaps(Mulberry32 h)
    {
        var t = new Tape(0.3);
        Swish(t, 0.0, 0.20, 900, 2600, 0.8, h);
        Feet(t, 0.0, 4, 0.006, 1300, 0.7, h);
        return t.Peak(-19);
    }

    static Tape SpiderBites(Mulberry32 h)
    {
        var t = new Tape(0.24);
        Clack(t, 0.0, 1350, 0.9, h);
        Clack(t, 0.016, 1750, 0.7, h);
        Wet(t, 0.02, 3, 0.02, 700, 1500, 0.3, h);
        return t.Peak(-17);
    }

    static Tape SpiderClimbs(Mulberry32 h)
    {
        var t = new Tape(0.7);
        Silk(t, 0.02, 0.5, 380, 1500, 0.5);
        for (int k = 0; k < 9; k++) Ting(t, 0.045 * k, 1500 + 150 * k, 0.02, 0.25);
        Feet(t, 0.0, 5, 0.02, 1500, 0.6, h);
        return t.Peak(-20);
    }

    static Tape HurtSpider(Mulberry32 h)
    {
        var t = new Tape(0.26);
        Knock(t, 0.0, 430 * h.Between(0.9, 1.12), 0.028, 0.9, (1, 1, 1), (1.74, 0.6, 0.6), (3.1, 0.3, 0.4));
        Burst(t, 0.0, 0.014, 900, 5200, 0.6, h);
        Air(t, 0.02, 0.18, 3200, 7600, 0.25, h);
        return t.Peak(-17);
    }

    static Tape DieSpider(Mulberry32 h)
    {
        var t = new Tape(1.0);
        Air(t, 0.0, 0.34, 2400, 7000, 0.4, h);
        Knock(t, 0.16, 210, 0.05, 0.9, (1, 1, 1), (2.3, 0.5, 0.5));
        for (int k = 0; k < 8; k++) Knock(t, 0.26 + 0.05 * k + 0.004 * k * k, 1500 - 90 * k, 0.010, 0.55 - 0.05 * k, (1, 1, 1), (2.3, 0.4, 0.5));
        return t.Peak(-17);
    }

    static Tape WeaverRears(Mulberry32 h)
    {
        var t = new Tape(0.8);
        Air(t, 0.0, 0.62, 1500, 5200, 0.5, h);
        Creak(t, 0.05, 0.5, 240, 610, 0.35, h);
        for (int k = 0; k < 6; k++) Clack(t, 0.20 + 0.055 * k, 1050 + 70 * k, 0.28, h);
        return t.Peak(-18);
    }

    static Tape WeaverWinds(Mulberry32 h)
    {
        var t = new Tape(0.85);
        Silk(t, 0.0, 0.72, 330, 990, 0.6);
        for (int k = 0; k < 12; k++) Swish(t, 0.055 * k, 0.05, 1500 + 120 * k, 2600 + 120 * k, 0.22, h);
        return t.Peak(-20);
    }

    static Tape WeaverCasts(Mulberry32 h)
    {
        var t = new Tape(0.5);
        Swish(t, 0.0, 0.26, 1200, 4800, 0.9, h);
        Silk(t, 0.0, 0.42, 1300, 560, 0.5);
        return t.Peak(-17);
    }

    static Tape WeaverHauls(Mulberry32 h)
    {
        var t = new Tape(0.8);
        Knock(t, 0.0, 380, 0.05, 0.8, (1, 1, 1), (2.01, 0.6, 0.9), (3.02, 0.3, 0.7));
        Silk(t, 0.02, 0.62, 470, 1180, 0.8);
        Creak(t, 0.05, 0.5, 180, 420, 0.4, h);
        return t.Peak(-16);
    }

    static Tape WeaverSpins(Mulberry32 h)
    {
        var t = new Tape(1.3);
        ReadOnlySpan<double> strings = [523.3, 659.3, 784.0, 932.3, 1046.5, 1318.5];
        for (int k = 0; k < 6; k++)
        {
            Ting(t, 0.055 * k, strings[k] * h.Between(0.995, 1.005), 0.30, 0.45 - 0.04 * k);
            Swish(t, 0.055 * k, 0.06, 2200, 4200, 0.2, h);
        }
        return t.Peak(-20);
    }

    static Tape HurtWeaver(Mulberry32 h)
    {
        var t = new Tape(0.5);
        Knock(t, 0.0, 620 * h.Between(0.94, 1.06), 0.06, 0.9, (1, 1, 1), (1.47, 0.6, 0.9), (2.63, 0.4, 0.6));
        Burst(t, 0.0, 0.016, 1200, 6200, 0.5, h);
        Air(t, 0.02, 0.26, 2600, 7200, 0.3, h);
        return t.Peak(-16);
    }

    static Tape DieWeaver(Mulberry32 h)
    {
        var t = new Tape(2.0);
        Air(t, 0.0, 0.8, 1400, 5600, 0.45, h);
        Silk(t, 0.1, 0.8, 1100, 250, 0.7);
        for (int k = 0; k < 7; k++) Ting(t, 0.55 + 0.09 * k, 1400 * Math.Pow(0.86, k), 0.16, 0.4 - 0.04 * k);
        Knock(t, 0.9, 130, 0.09, 0.9, (1, 1, 1), (2.2, 0.5, 0.5));
        for (int k = 0; k < 8; k++) Knock(t, 1.0 + 0.07 * k, 900 - 60 * k, 0.014, 0.4 - 0.04 * k, (1, 1, 1), (2.3, 0.4, 0.5));
        return t.Peak(-14);
    }

    static Tape SkaterTaps(Mulberry32 h)
    {
        var t = new Tape(0.9);
        for (int k = 0; k < 13; k++) Drop(t, 0.055 * k + h.Between(0.0, 0.02), h.Between(1500.0, 2900.0), h.Between(0.2, 0.5));
        return t.Peak(-24.5);
    }

    static Tape SkaterSets(Mulberry32 h)
    {
        var t = new Tape(0.6);
        for (int k = 0; k < 4; k++) Drop(t, 0.02 * k, 900 + 140 * k, 0.5);
        Silk(t, 0.06, 0.42, 620, 900, 0.5);
        Ting(t, 0.08, 1860, 0.20, 0.3);
        return t.Peak(-20);
    }

    static Tape SkaterSlides(Mulberry32 h)
    {
        var t = new Tape(0.8);
        Swish(t, 0.0, 0.62, 2600, 900, 0.8, h);
        Air(t, 0.0, 0.6, 700, 3600, 0.4, h);
        for (int k = 0; k < 10; k++) Drop(t, 0.06 * k, h.Between(900.0, 1900.0), 0.3 - 0.02 * k);
        return t.Peak(-18);
    }

    static Tape SkaterBumps(Mulberry32 h)
    {
        var t = new Tape(0.5);
        Knock(t, 0.0, 260, 0.04, 0.9, (1, 1, 1), (2.1, 0.5, 0.6));
        for (int k = 0; k < 3; k++) Ting(t, 0.01 + 0.03 * k, 1500 + 420 * k, 0.16, 0.35);
        return t.Peak(-17.5);
    }

    static Tape HurtSkater(Mulberry32 h)
    {
        var t = new Tape(0.42);
        Ting(t, 0.0, 1320 * h.Between(0.92, 1.08), 0.12, 0.8);
        Ting(t, 0.0, 2110 * h.Between(0.92, 1.08), 0.08, 0.5);
        Drop(t, 0.03, 720, 0.5);
        Burst(t, 0.0, 0.01, 1500, 6000, 0.3, h);
        return t.Peak(-17);
    }

    static Tape DieSkater(Mulberry32 h)
    {
        var t = new Tape(1.0);
        Burst(t, 0.0, 0.02, 700, 7200, 1.0, h);
        Drop(t, 0.0, 420, 0.9);
        for (int k = 0; k < 12; k++) Drop(t, 0.04 + 0.045 * k, h.Between(900.0, 2600.0), 0.4 - 0.028 * k);
        for (int k = 0; k < 6; k++) Knock(t, 0.22 + 0.055 * k, 1700 - 110 * k, 0.009, 0.3 - 0.03 * k);
        return t.Peak(-16);
    }

    static Tape PetalOpens(Mulberry32 h)
    {
        var t = new Tape(0.6);
        Leafy(t, 0.0, 0.26, 420, 900, 0.5, h);
        for (int k = 0; k < 6; k++) Burst(t, 0.03 * k, 0.02, 1400, 5200, 0.35, h);
        Feet(t, 0.20, 8, 0.018, 1900, 0.6, h);
        return t.Peak(-18.5);
    }

    static Tape PetalRears(Mulberry32 h)
    {
        var t = new Tape(0.35);
        Air(t, 0.0, 0.28, 3000, 7400, 0.5, h);
        Clack(t, 0.06, 1900, 0.3, h);
        Clack(t, 0.11, 2100, 0.3, h);
        return t.Peak(-21);
    }

    static Tape HurtPetal(Mulberry32 h)
    {
        var t = new Tape(0.24);
        Burst(t, 0.0, 0.05, 1100, 5200, 0.8, h);
        Knock(t, 0.0, 520 * h.Between(0.9, 1.1), 0.02, 0.6);
        return t.Peak(-18.5);
    }

    static Tape DiePetal(Mulberry32 h)
    {
        var t = new Tape(0.9);
        Burst(t, 0.0, 0.05, 900, 5200, 0.8, h);
        for (int k = 0; k < 8; k++) Burst(t, 0.06 + 0.07 * k, 0.03, 1500, 5000, 0.35 - 0.035 * k, h);
        for (int k = 0; k < 5; k++) Knock(t, 0.16 + 0.05 * k, 1900 - 110 * k, 0.008, 0.3);
        return t.Peak(-18.5);
    }

    static Tape HareChirrs(Mulberry32 h)
    {
        var t = new Tape(0.9);
        for (int k = 0; k < 9; k++) Clack(t, 0.046 * k, 980 + 60 * (k % 2), 0.5, h);
        for (int k = 0; k < 6; k++) Clack(t, 0.56 + 0.046 * k, 1080, 0.4, h);
        return t.Peak(-24.5);
    }

    static Tape HareLands(Mulberry32 h)
    {
        var t = new Tape(0.16);
        Knock(t, 0.0, 150 * h.Between(0.9, 1.1), 0.030, 0.9);
        Burst(t, 0.0, 0.03, 400, 2600, 0.35, h);
        return t.Peak(-22.5);
    }

    static Tape HareCrouches(Mulberry32 h)
    {
        var t = new Tape(0.42);
        for (int k = 0; k < 5; k++) Knock(t, 0.058 * k, 118 + 9 * k, 0.035, 0.6 + 0.08 * k, (1, 1, 1), (2.2, 0.4, 0.4));
        return t.Peak(-17);
    }

    static Tape HareLeaps(Mulberry32 h)
    {
        var t = new Tape(0.32);
        Burst(t, 0.0, 0.04, 300, 2600, 0.7, h);
        Swish(t, 0.0, 0.24, 600, 2000, 0.7, h);
        return t.Peak(-19);
    }

    static Tape HareKicks(Mulberry32 h)
    {
        var t = new Tape(0.4);
        Knock(t, 0.0, 128, 0.07, 1.0, (1, 1, 1), (1.9, 0.5, 0.5));
        Knock(t, 0.018, 176, 0.05, 0.8);
        Burst(t, 0.0, 0.03, 250, 3200, 0.7, h);
        return t.Peak(-13.5);
    }

    static Tape HareGlides(Mulberry32 h)
    {
        var t = new Tape(0.9);
        for (int k = 0; k < 11; k++) Swish(t, 0.066 * k, 0.05, 500 + 30 * k, 1500 + 40 * k, 0.75 - 0.03 * k, h);
        return t.Peak(-18.5);
    }

    static Tape HareFlops(Mulberry32 h)
    {
        var t = new Tape(0.6);
        Knock(t, 0.0, 104, 0.08, 1.0, (1, 1, 1), (2.4, 0.4, 0.4));
        Burst(t, 0.0, 0.06, 250, 2200, 0.8, h);
        Voiced(t, 0.03, 0.16, 310, 0.72, (620, 1500), 0.45);
        for (int k = 0; k < 3; k++) Knock(t, 0.16 + 0.09 * k, 130, 0.03, 0.4 - 0.1 * k);
        return t.Peak(-15.5);
    }

    static Tape HurtHare(Mulberry32 h)
    {
        var t = new Tape(0.3);
        Knock(t, 0.0, 210, 0.035, 0.7);
        Voiced(t, 0.0, 0.17, 560 * h.Between(0.94, 1.08), 1.28, (900, 2300), 0.7);
        return t.Peak(-17);
    }

    static Tape DieHare(Mulberry32 h)
    {
        var t = new Tape(0.9);
        Voiced(t, 0.0, 0.34, 620, 0.5, (900, 2200), 0.7);
        Knock(t, 0.36, 110, 0.07, 0.9, (1, 1, 1), (2.3, 0.4, 0.4));
        Burst(t, 0.36, 0.05, 300, 2200, 0.6, h);
        Knock(t, 0.48, 900, 0.02, 0.35, (1, 1, 1), (2.7, 0.5, 0.5));
        return t.Peak(-16);
    }

    static Tape DrizzleGrumbles(Mulberry32 h)
    {
        var t = new Tape(1.3);
        Gurgle(t, 0.0, 0.5, 120, 84, 0.7, h);
        Gurgle(t, 0.55, 0.6, 104, 70, 0.8, h);
        Burst(t, 0.0, 0.9, 50, 220, 0.5, h);
        return t.Peak(-23.5);
    }

    static Tape DrizzleDarkens(Mulberry32 h)
    {
        var t = new Tape(1.35);
        Air(t, 0.0, 1.2, 90, 520, 0.9, h);
        Burst(t, 0.1, 1.1, 40, 180, 0.9, h);
        for (int k = 0; k < 14; k++) Ting(t, 0.35 + 0.062 * k, 2600 + 160 * k, 0.02, 0.05 + 0.016 * k);
        Silk(t, 0.3, 0.95, 90, 210, 0.35);
        return t.Peak(-17);
    }

    static Tape DrizzleStrikes(Mulberry32 h)
    {
        var t = new Tape(1.6);
        Burst(t, 0.0, 0.015, 1800, 9000, 1.0, h);
        for (int k = 0; k < 7; k++) Burst(t, 0.012 * k + h.Between(0.0, 0.006), 0.012, 900, 7000, 0.8 - 0.08 * k, h);
        Burst(t, 0.03, 0.22, 60, 700, 0.9, h);
        Knock(t, 0.02, 74, 0.22, 0.9);
        Grains(t, 0.12, 0.9, 60, 70, 420, 0.55, h);
        Burst(t, 0.24, 0.9, 45, 190, 0.5, h);
        return t.Peak(-9.5);
    }

    static Tape HurtCloud(Mulberry32 h)
    {
        var t = new Tape(0.4);
        Burst(t, 0.0, 0.07, 150, 1300, 0.9, h);
        for (int k = 0; k < 7; k++) Drop(t, 0.03 + 0.03 * k, h.Between(900.0, 2200.0), 0.35 - 0.03 * k);
        return t.Peak(-18);
    }

    static Tape DieCloud(Mulberry32 h)
    {
        var t = new Tape(1.4);
        Air(t, 0.0, 0.9, 1400, 420, 0.7, h);
        Grains(t, 0.0, 0.9, 220, 1500, 6200, 0.45, h);
        for (int k = 0; k < 9; k++) Drop(t, 0.5 + 0.08 * k, h.Between(800.0, 1900.0), 0.3 - 0.025 * k);
        return t.Peak(-18);
    }

    // It swells and sinks at its ends, so that one goes over into the next.
    static Tape RainFalls(Mulberry32 h)
    {
        var t = new Tape(2.1);
        Air(t, 0.0, 2.0, 1800, 7200, 0.42, h);
        Grains(t, 0.15, 1.7, 420, 1900, 7400, 0.42, h);
        for (int k = 0; k < 16; k++) Drop(t, 0.15 + 0.105 * k + h.Between(0.0, 0.05), h.Between(1100.0, 2900.0), h.Between(0.10, 0.26));
        return t.Peak(-22);
    }

    static Tape RainBegins(Mulberry32 h)
    {
        var t = new Tape(1.5);
        Burst(t, 0.0, 0.5, 60, 320, 0.7, h);
        Air(t, 0.1, 1.2, 900, 6400, 0.6, h);
        for (int k = 0; k < 14; k++) Drop(t, 0.9 * Math.Sqrt(k / 14.0) + 0.1, h.Between(900.0, 2600.0), 0.15 + 0.015 * k);
        return t.Peak(-18);
    }

    static Tape BottleBreaks(Mulberry32 h)
    {
        var t = new Tape(0.6);
        Burst(t, 0.0, 0.01, 1800, 9000, 0.9, h);
        for (int k = 0; k < 11; k++) Ting(t, h.Between(0.0, 0.12), h.Between(2400.0, 6400.0), h.Between(0.03, 0.12), 0.35);
        Drop(t, 0.02, 620, 0.5);
        return t.Peak(-16);
    }

    static Tape FireHisses(Mulberry32 h)
    {
        var t = new Tape(0.8);
        Air(t, 0.0, 0.65, 2400, 7600, 0.9, h);
        Burst(t, 0.0, 0.05, 900, 5200, 0.5, h);
        for (int k = 0; k < 5; k++) Burst(t, 0.06 + 0.09 * k, 0.008, 1600, 6000, 0.3 - 0.04 * k, h);
        return t.Peak(-19);
    }
}
