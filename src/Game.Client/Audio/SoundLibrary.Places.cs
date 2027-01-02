// The sounds of natural places (SoundLibrary.cs is the hub; decision 0075): grass underfoot, what is leafy
// picked, a bough struck, and what places give of themselves with no one doing anything (Game.Content's Ambience):
// wind over grass under the sky, birds far off and in the boughs, leaves rustling, still water lapping; and a mudhop's
// call (decision 0074), which the soundscape hears from each one within hearing now and then. Each is laid
// from the gestures there are; a long one is a swell, so that two of a kind overlapping are the bed of a place.
// Each ambient sound's tape is no longer than its most voices times its shortest wait (SoundTests).

using Engine;
using Engine.Audio;
using static Engine.Audio.Gestures;

namespace Game.Audio;

public static partial class SoundLibrary
{
    static IEnumerable<SoundDef> Places() =>
    [
        new("step.grass", 4, StepGrass, Stray: 1, Most: 3, What: "a step on grass: a soft thud and the blades brushing"),
        new("pick.leaf", 3, PickLeaf, Stray: 1.5, Most: 3, What: "something leafy picked: a soft tear and a rustle"),
        new("shake.bough", 3, ShakeBough, Stray: 1, Most: 3, What: "a bough struck: a knock on wood and the leaves shaking"),
        new("wind.grass", 4, WindGrass, Stray: 0.6, Most: 3, What: "a light wind over grass under the sky: air that is always there, and the blades brushing in it (heard of itself)"),
        new("bird.far", 4, BirdFar, Stray: 1.5, Most: 1, What: "a bird far off over open grass: two or three thin calls (heard of itself)"),
        new("bird.song", 4, BirdSong, Stray: 1, Most: 1, What: "a bird in the boughs near by: a short bright phrase (heard of itself)"),
        new("rustle.bough", 3, RustleBough, Stray: 1.5, Most: 1, What: "leaves rustling in the boughs (heard of itself)"),
        new("pour.spring", 5, PourSpring, Stray: 0.8, Most: 3, What: "warm water falling a man's height out of a rock into a pool: a soft steady rush with bubbles in it (heard of itself)"),
        new("lap.water", 4, LapWater, Stray: 1.5, Most: 2, What: "still water lapping at a bank: a low wash and a soft plop (heard of itself)"),
        new("call.mudhop", 4, CallMudhop, Stray: 1, Most: 3, What: "a mudhop on a bank calling: two low, throaty croaks, the second higher (heard of itself)"),
    ];

    static Tape StepGrass(Mulberry32 h)
    {
        var t = new Tape(0.16);
        Knock(t, 0, 85 * h.Between(0.9, 1.1), 0.01, 0.6, (1, 1, 1), (1.8, 0.3, 0.5));
        Burst(t, 0, 0.04, 1200, 6000, 0.7, h);
        Grains(t, 0, 0.07, 10, 2500, 7000, 0.12, h);
        return t.Peak(-16);
    }

    static Tape PickLeaf(Mulberry32 h)
    {
        var t = new Tape(0.2);
        Knock(t, 0, 200 * h.Between(0.9, 1.1), 0.008, 0.4);
        Burst(t, 0, 0.05, 1500, 8000, 0.8, h);
        Grains(t, 0.01, 0.09, 14, 2500, 8000, 0.25, h);
        return t.Peak(-15);
    }

    static Tape ShakeBough(Mulberry32 h)
    {
        var t = new Tape(0.7);
        Knock(t, 0, 240 * h.Between(0.94, 1.06), 0.03, 1, Wooden);
        Burst(t, 0, 0.012, 800, 5000, 0.3, h);
        Grains(t, 0.02, 0.5, 40, 1800, 8000, 0.2, h);
        Swish(t, 0.02, 0.5, 1500, 3200, 0.12, h);
        return t.Peak(-12);
    }

    // A light wind over grass: air that is always there, wandering a little, and the blades brushing in it, softly. It was a swell of two and a half seconds that rose and fell again and again, which is what a sea does, and twelve decibels over the sea's own: "way too loud. and not very natural. Sounds
    // more like waves?" (the owner, 31 December 2026).
    static Tape WindGrass(Mulberry32 h)
    {
        var t = new Tape(7.0);
        Air(t, 0, 7.0, 190 * h.Between(0.9, 1.1), 460 * h.Between(0.9, 1.1), 1, h);
        Blades(t, 0, 7.0, 3100 * h.Between(0.9, 1.1), 0.05, h);
        return t.Peak(-24);
    }

    // A thin call, falling: tings a few milliseconds apart stepping down, which the ear hears as one glide.
    static void Call(Tape t, double at, double fromHz, double toHz, double length, double gain)
    {
        int steps = Math.Max(2, (int)(length / 0.008));
        for (int i = 0; i < steps; i++)
        {
            double f = i / (double)(steps - 1);
            Ting(t, at + i * 0.008, fromHz + (toHz - fromHz) * f, 0.012, gain * (f < 0.3 ? 0.6 + f : 1.2 - f));
        }
    }

    static Tape BirdFar(Mulberry32 h)
    {
        var t = new Tape(1.2);
        double hz = 3400 * h.Between(0.92, 1.08);
        int calls = 2 + h.Below(2);
        for (int i = 0; i < calls; i++)
        {
            double at = 0.02 + i * h.Between(0.28, 0.36);
            Call(t, at, hz * 1.12, hz * 0.86, 0.07, 0.4);
        }
        return t.Peak(-24);
    }

    // A short bright phrase of five to eight notes from a small set, with a trill in it.
    static Tape BirdSong(Mulberry32 h)
    {
        var t = new Tape(1.5);
        double[] set = [2600, 2950, 3300, 3900, 4400];
        double root = h.Between(0.94, 1.06), at = 0.02;
        int notes = 5 + h.Below(4);
        for (int i = 0; i < notes && at < 1.25; i++)
        {
            double hz = set[h.Below(set.Length)] * root;
            if (h.Below(4) == 0)
            {
                for (int k = 0; k < 4; k++) Ting(t, at + k * 0.028, hz * (k % 2 == 0 ? 1 : 1.12), 0.02, 0.5);
                at += 0.14;
            }
            else
            {
                Call(t, at, hz * 1.08, hz * 0.94, h.Between(0.05, 0.09), 0.5);
                at += h.Between(0.09, 0.15);
            }
        }
        return t.Peak(-20);
    }

    static Tape RustleBough(Mulberry32 h)
    {
        var t = new Tape(1.5);
        double length = h.Between(0.9, 1.25);
        Grains(t, 0, length, 70, 2000, 9000, 0.22, h);
        Swish(t, 0, length + 0.15, 1800, 3600, 0.12, h);
        return t.Peak(-23);
    }

    // Water that falls and does not stop: two washes that swell into each other, a low one that is the pool, a light one that is the sheet of water, and bubbles that come up here and there.
    static Tape PourSpring(Mulberry32 h)
    {
        var t = new Tape(2.6);
        double low = 260 * h.Between(0.92, 1.08);
        Swish(t, 0, 1.7, low, low * 2.4, 0.34, h);
        Swish(t, 0.75, 1.8, low * 1.05, low * 2.6, 0.34, h);
        Swish(t, 0.1, 1.6, 1500, 3400, 0.15, h);
        Swish(t, 0.85, 1.65, 1400, 3200, 0.15, h);
        Grains(t, 0.1, 2.3, 46, 1200, 4200, 0.07, h);
        int bubbles = 7 + h.Below(4);
        for (int k = 0; k < bubbles; k++) Ting(t, h.Between(0.15, 2.3), h.Between(480.0, 980.0), h.Between(0.014, 0.03), h.Between(0.03, 0.08));
        for (int k = 0; k < 3; k++) Knock(t, h.Between(0.2, 2.2), 290 * h.Between(0.85, 1.2), 0.02, 0.12);
        return t.Peak(-22);
    }

    // A low wash against the bank, and a soft plop and a bubble as it falls back; now and then a second, smaller.
    static Tape LapWater(Mulberry32 h)
    {
        var t = new Tape(1.2);
        double low = 230 * h.Between(0.9, 1.1);
        Swish(t, 0, 0.42, low, low * 2, 0.45, h);
        Knock(t, 0.3, 380 * h.Between(0.9, 1.1), 0.018, 0.35);
        Ting(t, 0.33, 820 * h.Between(0.9, 1.15), 0.025, 0.12);
        if (h.Below(2) == 0)
        {
            Swish(t, 0.6, 0.35, low * 1.2, low * 2.2, 0.25, h);
            Ting(t, 0.88, 960 * h.Between(0.9, 1.15), 0.02, 0.08);
        }
        return t.Peak(-20);
    }

    // A croak: a quick train of low knocks with a throaty ring, swelling and falling, which the ear hears as one buzzing
    // note. Two of them, the second a little higher and shorter, and now and then a third, lower.
    static void Croak(Tape t, double at, double hz, double length, double gain)
    {
        const double Pulse = 0.022;
        int pulses = Math.Max(3, (int)(length / Pulse));
        for (int i = 0; i < pulses; i++)
        {
            double f = i / (double)(pulses - 1);
            double swell = f < 0.35 ? 0.4 + f / 0.35 * 0.6 : 1 - (f - 0.35) / 0.65 * 0.7;
            Knock(t, at + i * Pulse, hz * (1 + 0.04 * f), 0.018, gain * swell, (1, 1, 1), (2.1, 0.45, 0.6), (3.3, 0.2, 0.4));
        }
    }

    static Tape CallMudhop(Mulberry32 h)
    {
        var t = new Tape(0.8);
        double hz = 340 * h.Between(0.9, 1.1);
        Croak(t, 0, hz, h.Between(0.15, 0.2), 0.7);
        Croak(t, h.Between(0.26, 0.32), hz * 1.12, h.Between(0.1, 0.14), 0.6);
        if (h.Below(3) == 0) Croak(t, 0.52, hz * 0.94, 0.12, 0.45);
        return t.Peak(-17);
    }
}
