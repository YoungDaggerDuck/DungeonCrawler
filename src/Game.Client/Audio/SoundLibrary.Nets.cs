// What insects, small animals and a net sound like (decision 0270; SoundLibrary.cs is the hub): all of it small, for they are. What calls of itself is heard from where it is, now and then (Soundscape.Calls.cs).

using Engine;
using Engine.Audio;
using Game.Content;
using static Engine.Audio.Gestures;

namespace Game.Audio;

public static partial class SoundLibrary
{
    static IEnumerable<SoundDef> OfTheNets() =>
    [
        new("net.swishes", 4, NetSwishes, Stray: 0.9, Most: 2, What: "a net goes round: cloth that is full of air"),
        new(Cues.NetCatches, 4, NetCatches, Stray: 0.9, Most: 2, What: "and there is somebody in it"),
        new(Cues.NetLetsGo, 3, NetLetsGo, Stray: 1.0, Most: 2, What: "off it goes again"),
        new(Cues.GoldCaught, 1, GoldCaught, Most: 1, What: "a golden one: five small bells, upward"),
        new(Cues.Slips, 4, PenguinSlips, Stray: 0.9, Most: 1, What: "a penguin slips on the ice: a small cry that goes up, a soft bump, and how it slides"),
        new(Cues.CapNods, 3, CapNods, Stray: 0.15, Most: 3, What: "a cap of the Underglow nods: one soft round note, as of wood under water"),
        new(Cues.GlassSet, 3, GlassSet, Stray: 0.7, Most: 2, What: "a dome of glass is set down on its foot of wood"),
        new("die.small", 4, DieSmall, Stray: 1.5, Most: 3, What: "an insect is struck: as good as nothing"),
        new("grasshopper.rubs", 4, GrasshopperRubs, Stray: 1.0, Most: 1, What: "a grasshopper in the meadow: dry, and not quite even (heard of itself)"),
        new("cricket.sings", 4, CricketSings, Stray: 1.0, Most: 1, What: "a cricket in the dark: three, and three, and two (heard of itself, and not by whoever is beside it)"),
        new("duck.quacks", 4, DuckQuacks, Stray: 1.0, Most: 1, What: "a duck that has something to say about it (heard of itself)"),
        new("duckling.peeps", 4, DucklingPeeps, Stray: 1.4, Most: 2, What: "a duckling behind its mother (heard of itself)"),
        new("mouse.squeaks", 4, MouseSqueaks, Stray: 1.3, Most: 1, What: "a mouse behind somebody's chest (heard of itself)"),
        new("hedgehog.snuffles", 4, HedgehogSnuffles, Stray: 0.9, Most: 1, What: "a hedgehog on its own business, by its nose (heard of itself)"),
    ];

    static Tape NetSwishes(Mulberry32 h)
    {
        var t = new Tape(0.42);
        Swish(t, 0.0, 0.34, 420, 1250, 0.9, h);
        Air(t, 0.03, 0.30, 700, 1900, 0.35, h);
        return t.Peak(-20.5);
    }

    static Tape NetCatches(Mulberry32 h)
    {
        var t = new Tape(0.5);
        Air(t, 0.0, 0.10, 1500, 500, 0.5, h);
        Knock(t, 0.01, 310 * h.Between(0.94, 1.06), 0.03, 0.6, (1, 1, 1), (2.3, 0.4, 0.5));
        for (int k = 0; k < 5; k++) Air(t, 0.09 + 0.05 * k, 0.03, 2600, 3800, 0.16, h);
        Ting(t, 0.10, 1320, 0.16, 0.30);
        Ting(t, 0.17, 1760, 0.20, 0.30);
        return t.Peak(-17.5);
    }

    static Tape NetLetsGo(Mulberry32 h)
    {
        var t = new Tape(0.5);
        for (int k = 0; k < 9; k++) Air(t, 0.040 * k, 0.026, 1700 + 120 * k, 2900 + 160 * k, 0.5 * (1 - k / 10.0), h);
        return t.Peak(-22);
    }

    static Tape GoldCaught(Mulberry32 h)
    {
        var t = new Tape(1.5);
        double[] up = [1046.5, 1318.5, 1568, 2093, 2637];
        for (int k = 0; k < up.Length; k++)
        {
            Ting(t, 0.075 * k, up[k], 0.5, 0.5);
            Ting(t, 0.075 * k + 0.004, up[k] * 2.01, 0.25, 0.16);
        }
        return t.Peak(-14.5);
    }

    static Tape GlassSet(Mulberry32 h)
    {
        var t = new Tape(0.6);
        Knock(t, 0.0, 250, 0.035, 0.6, (1, 1, 1), (2.2, 0.4, 0.5));
        Ting(t, 0.004, 2350 * h.Between(0.97, 1.03), 0.22, 0.5);
        Ting(t, 0.006, 3720 * h.Between(0.97, 1.03), 0.14, 0.26);
        Ting(t, 0.055, 2350, 0.10, 0.18);
        return t.Peak(-19);
    }

    static Tape DieSmall(Mulberry32 h)
    {
        var t = new Tape(0.16);
        Clack(t, 0.0, 1500 * h.Between(0.9, 1.15), 0.5, h);
        Air(t, 0.0, 0.10, 2200, 900, 0.5, h);
        return t.Peak(-23.5);
    }

    // A file drawn over a comb: so many teeth, so close.
    static void Rubs(Tape t, double at, int teeth, double every, double hz, double loud, Mulberry32 h)
    {
        for (int k = 0; k < teeth; k++)
        {
            double u = k / (double)teeth;
            Ting(t, at + every * k, hz * h.Between(0.985, 1.015), 0.0045, loud * (0.5 + 0.5 * Math.Sin(Math.PI * Math.Min(1, u * 1.3))));
        }
    }

    static Tape GrasshopperRubs(Mulberry32 h)
    {
        var t = new Tape(1.1);
        double hz = 4600 * h.Between(0.94, 1.06);
        for (int k = 0; k < 4; k++) Rubs(t, 0.24 * k + h.Between(0, 0.02), 15, 0.0100, hz, 0.6, h);
        return t.Peak(-24.5);
    }

    static Tape CricketSings(Mulberry32 h)
    {
        var t = new Tape(1.7);
        double hz = 3900 * h.Between(0.95, 1.05), at = 0;
        foreach (int many in (ReadOnlySpan<int>)[3, 3, 2])
        {
            for (int k = 0; k < many; k++) Rubs(t, at + 0.062 * k, 9, 0.0045, hz * (1 + 0.012 * k), 0.7, h);
            at += 0.56;
        }
        return t.Peak(-22.5);
    }

    static Tape DuckQuacks(Mulberry32 h)
    {
        var t = new Tape(0.9);
        double hz = 560 * h.Between(0.94, 1.06), at = 0;
        int many = 2 + h.Below(2);
        for (int k = 0; k < many; k++)
        {
            Croak(t, at, hz * (1 - 0.05 * k), 0.13 - 0.015 * k, 0.8 - 0.14 * k);
            at += 0.20;
        }
        return t.Peak(-20);
    }

    // A note that bends up, or up and down, as small throats have it.
    static void Peep(Tape t, double at, double lasts, double from, double top, double to, double loud)
    {
        double a = 0;
        int first = (int)(at * Tape.Rate), many = (int)(lasts * Tape.Rate);
        for (int i = 0; i < many && first + i < t.Length; i++)
        {
            double u = i / (double)many, hz = u < 0.5 ? from + (top - from) * Math.Sin(Math.PI * u) : to + (top - to) * Math.Sin(Math.PI * u);
            a += hz / Tape.Rate;
            t.Add(first + i, loud * Math.Sin(Math.PI * u) * (Math.Sin(a * 2 * Math.PI) + 0.18 * Math.Sin(a * 4 * Math.PI)));
        }
    }

    static Tape DucklingPeeps(Mulberry32 h)
    {
        var t = new Tape(0.6);
        int many = 2 + h.Below(2);
        for (int k = 0; k < many; k++) Peep(t, 0.15 * k, 0.085, 2500, 3300 * h.Between(0.95, 1.06), 2700, 0.6);
        return t.Peak(-24);
    }

    static Tape CapNods(Mulberry32 h)
    {
        var t = new Tape(1.6);
        Knock(t, 0.0, 293.7, 0.42, 0.8, (1, 1, 1), (2, 0.22, 0.7), (3.93, 0.10, 0.25));
        Knock(t, 0.006, 146.8, 0.5, 0.35, (1, 1, 1));
        Air(t, 0.0, 0.05, 500, 1400, 0.10, h);
        return t.Peak(-22);
    }

    static Tape PenguinSlips(Mulberry32 h)
    {
        var t = new Tape(1.5);
        double hz = 980 * h.Between(0.94, 1.07);
        Peep(t, 0.0, 0.16, hz, 1.9 * hz, 1.5 * hz, 0.7);
        Knock(t, 0.27, 128, 0.07, 0.9, (1, 1, 1), (1.7, 0.35, 0.5));
        Air(t, 0.27, 0.09, 240, 700, 0.5, h);
        Air(t, 0.33, 0.75, 900, 2300, 0.16, h);
        Peep(t, 0.40, 0.07, 1.15 * hz, 1.3 * hz, 0.95 * hz, 0.4);
        Peep(t, 0.52, 0.06, 1.1 * hz, 1.25 * hz, 0.9 * hz, 0.3);
        return t.Peak(-19);
    }

    static Tape MouseSqueaks(Mulberry32 h)
    {
        var t = new Tape(0.5);
        Peep(t, 0.0, 0.05, 4200, 5400 * h.Between(0.95, 1.05), 4600, 0.5);
        Peep(t, 0.085, 0.045, 4400, 5700 * h.Between(0.95, 1.05), 4500, 0.45);
        if (h.Below(2) == 0) Peep(t, 0.20, 0.07, 4100, 5200, 3900, 0.4);
        return t.Peak(-24.5);
    }

    static Tape HedgehogSnuffles(Mulberry32 h)
    {
        var t = new Tape(1.0);
        double at = 0;
        for (int k = 0; k < 6; k++)
        {
            Air(t, at, 0.055, 900, 1500, 0.7 * h.Between(0.7, 1), h);
            at += h.Between(0.10, 0.17);
        }
        return t.Peak(-23.5);
    }
}
