// How it sounds where people live out in the world (milestone 29, decision 0215; SoundLibrary.cs is the hub): the hermit's kettle, round and thick, and what goes on over it.

using Engine;
using Engine.Audio;
using Game.Content;
using static Engine.Audio.Gestures;

namespace Game.Audio;

public static partial class SoundLibrary
{
    static IEnumerable<SoundDef> OfFolk() =>
    [
        new(Cues.KettlePlop, 4, KettlePlop, Stray: 0.8, Most: 2, What: "something falls into the hermit's kettle, and goes under"),
        new(Cues.KettleBoils, 2, KettleBoils, Stray: 0.4, Most: 1, What: "it boils up: bubbles, faster and higher"),
        new(Cues.KettleDone, 2, KettleDone, Stray: 0.3, Most: 1, What: "it is done: one large bubble, and three notes over it"),
        new(Cues.HermitMarks, 2, HermitMarks, Stray: 0.3, Most: 1, What: "a pen on a map: two strokes, and a tap"),
        new(Cues.Sprouts, 4, MushroomSprouts, Stray: 1.6, Most: 4, What: "a mushroom comes up"),
        new("kettle.simmers", 5, KettleSimmers, Stray: 1.2, Most: 1, What: "a kettle over its embers (heard of itself)"),
    ];

    // A bubble: a drop that goes up as it opens.
    static void Bubble(Tape t, double at, double hz, double loud, Mulberry32 h)
    {
        for (int n = 0; n < 5; n++) Knock(t, at + 0.010 * n, hz * (1 + 0.17 * n) * h.Between(0.98, 1.02), 0.022, loud * (1 - 0.13 * n));
    }

    static Tape KettlePlop(Mulberry32 h)
    {
        var t = new Tape(0.8);
        Swish(t, 0.0, 0.12, 900, 380, 0.4, h);
        Knock(t, 0.02, 190 * h.Between(0.94, 1.06), 0.07, 0.8);
        for (int k = 0; k < 3; k++) Bubble(t, 0.13 + 0.12 * k + h.Between(0.0, 0.04), h.Between(260.0, 380.0) * (1 + 0.12 * k), 0.42 - 0.1 * k, h);
        return t.Peak(-17);
    }

    static Tape KettleBoils(Mulberry32 h)
    {
        var t = new Tape(2.5);
        double at = 0.03;
        for (int k = 0; at < 2.2; k++, at += h.Between(0.05, 0.13) * (1.3 - at * 0.35)) Bubble(t, at, (210 + 95 * at) * h.Between(0.85, 1.25), 0.24 + 0.1 * at, h);
        Swish(t, 0.1, 2.2, 340, 1500, 0.16, h);
        return t.Peak(-19);
    }

    static Tape KettleDone(Mulberry32 h)
    {
        var t = new Tape(1.6);
        Bubble(t, 0.0, 150, 0.9, h);
        double[] over = [659.3, 830.6, 987.8];
        for (int k = 0; k < 3; k++) Ting(t, 0.12 + 0.1 * k, over[k], 0.5, 0.3);
        return t.Peak(-17.5);
    }

    static Tape HermitMarks(Mulberry32 h)
    {
        var t = new Tape(0.7);
        Swish(t, 0.0, 0.14, 2600, 3600, 0.34, h);
        Swish(t, 0.2, 0.12, 3400, 2500, 0.34, h);
        Knock(t, 0.42, 620, 0.03, 0.5, Wooden);
        return t.Peak(-22);
    }

    static Tape MushroomSprouts(Mulberry32 h)
    {
        var t = new Tape(0.25);
        for (int n = 0; n < 4; n++) Knock(t, 0.012 * n, (320 + 40 * h.Below(4)) * (1 + 0.22 * n), 0.024, 0.6 - 0.1 * n);
        return t.Peak(-21);
    }

    static Tape KettleSimmers(Mulberry32 h)
    {
        var t = new Tape(1.6);
        double at = 0.02;
        for (int k = 0; k < 3 + h.Below(4); k++, at += h.Between(0.08, 0.3)) Bubble(t, at, h.Between(190.0, 330.0), h.Between(0.25, 0.5), h);
        return t.Peak(-24);
    }
}
