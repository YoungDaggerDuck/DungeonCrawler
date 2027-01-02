// How the swords there is only one of sound (decision 0238; SoundLibrary.cs is the hub): a long blade as it goes round, and a heavy one; feathers, jelly, a cut of light, splinters, a ball of water, a bee; and stones out of the ground, fire along it, a cart down a line there is not. The old whale has her own voice (SoundLibrary.Starwell.cs).

using Engine;
using Engine.Audio;
using Game.Content;
using static Engine.Audio.Gestures;

namespace Game.Audio;

public static partial class SoundLibrary
{
    static IEnumerable<SoundDef> OfTheRelics() =>
    [
        new("relic.swings", 5, RelicSwings, Stray: 0.9, Most: 2, What: "a long blade goes round: more air than a sword moves, and a little of it sings"),
        new("relic.heaves", 4, RelicHeaves, Stray: 0.7, Most: 2, What: "a heavy one is brought round with the whole body"),
        new("feather.flies", 4, FeatherFlies, Stray: 1.0, Most: 3, What: "feathers let go: a flutter, thin and quick"),
        new("feather.lands", 4, FeatherLands, Stray: 1.4, Most: 3, What: "one goes in, and ink with it"),
        new("jelly.slings", 4, JellySlings, Stray: 1.0, Most: 2, What: "a lump of jelly comes off a blade: a smack, and a wobble"),
        new("jelly.splats", 5, JellySplats, Stray: 1.8, Most: 3, What: "it comes down, and up again"),
        new("light.cuts", 4, LightCuts, Stray: 0.6, Most: 3, What: "light goes on where the blade stopped: a clear note, drawn out"),
        new("light.breaks", 3, LightBreaks, Stray: 0.8, Most: 2, What: "and goes to pieces on rock"),
        new("splinters.fly", 4, SplintersFly, Stray: 1.2, Most: 3, What: "splinters of crystal, all at once"),
        new("splinter.lands", 5, SplinterLands, Stray: 2.4, Most: 4, What: "one of them against rock"),
        new("water.flies", 4, WaterFlies, Stray: 0.8, Most: 2, What: "a ball of water leaves a blade"),
        new("water.bursts", 4, WaterBursts, Stray: 0.8, Most: 3, What: "and bursts: a slap, and drops that come down"),
        new("bee.leaves", 3, BeeLeaves, Stray: 1.0, Most: 2, What: "a bee comes out of a sword"),
        new(Cues.StoneComes, 5, StoneComes, Stray: 1.4, Most: 5, What: "the ground breaks and a stone comes up through it"),
        new(Cues.FireBursts, 4, FireBursts, Stray: 0.8, Most: 4, What: "fire bursts: a soft thump, and it is gone"),
        new(Cues.WhaleCalls, 1, WhaleCalls, Most: 1, What: "the old whale, near: one call, deep, that goes up at its end"),
        new(Cues.StarsCome, 2, StarsCome, Stray: 0.4, Most: 2, What: "something is on its way from very high up"),
        new(Cues.StarLands, 4, StarLands, Stray: 1.2, Most: 3, What: "a star is down"),
        new(Cues.PetalStep, 3, PetalStep, Stray: 0.6, Most: 2, What: "one long step, and the blade through all of it"),
        new(Cues.PetalsCut, 3, PetalsCut, Stray: 0.6, Most: 2, What: "and then, all along it, seven cuts"),
        new(Cues.GhostCart, 2, GhostCart, Stray: 0.3, Most: 2, What: "a cart comes down a line there is not"),
        new(Cues.GeodeBursts, 3, GeodeBursts, Stray: 0.8, Most: 3, What: "somebody goes to pieces, and every piece rings"),
    ];

    static Tape RelicSwings(Mulberry32 h)
    {
        var t = new Tape(0.42);
        Swish(t, 0, 0.26, 260, 1900, 0.85, h);
        Swish(t, 0.03, 0.22, 900, 5200, 0.34, h);
        Knock(t, 0.02, 1180 * h.Between(0.96, 1.05), 0.12, 0.10, (1, 1, 1), (1.51, 0.6, 0.8), (2.3, 0.3, 0.5));
        return t.Peak(-15);
    }

    static Tape RelicHeaves(Mulberry32 h)
    {
        var t = new Tape(0.6);
        Swish(t, 0, 0.42, 120, 760, 1, h);
        Swish(t, 0.12, 0.28, 400, 2400, 0.42, h);
        return t.Peak(-14);
    }

    static Tape FeatherFlies(Mulberry32 h)
    {
        var t = new Tape(0.36);
        for (int k = 0; k < 7; k++) Burst(t, 0.004 + 0.034 * k * h.Between(0.9, 1.1), 0.020, 1500, 7600, 0.55 / (1 + 0.35 * k), h);
        Swish(t, 0, 0.22, 1200, 4800, 0.30, h);
        return t.Peak(-20);
    }

    static Tape FeatherLands(Mulberry32 h)
    {
        var t = new Tape(0.22);
        Knock(t, 0, 330 * h.Between(0.9, 1.1), 0.020, 0.7);
        Burst(t, 0, 0.03, 900, 5200, 0.6, h);
        Burst(t, 0.03, 0.05, 500, 2200, 0.35, h);
        return t.Peak(-19);
    }

    static Tape JellySlings(Mulberry32 h)
    {
        var t = new Tape(0.34);
        Burst(t, 0, 0.03, 300, 2600, 0.8, h);
        Bloop(t, 0.01, 260 * h.Between(0.9, 1.1), 0.8, 0.6);
        Bloop(t, 0.09, 340 * h.Between(0.9, 1.1), 0.45, 0.7);
        return t.Peak(-18);
    }

    static Tape JellySplats(Mulberry32 h)
    {
        var t = new Tape(0.28);
        Burst(t, 0, 0.045, 240, 2900, 0.9, h);
        Knock(t, 0, 130 * h.Between(0.9, 1.12), 0.035, 0.7);
        Bloop(t, 0.05, 420 * h.Between(0.88, 1.14), 0.5, 0.55);
        return t.Peak(-19);
    }

    static Tape LightCuts(Mulberry32 h)
    {
        var t = new Tape(0.6);
        double key = 880 * h.Between(0.985, 1.015);
        Knock(t, 0, key, 0.20, 0.7, (1, 1, 1), (1.5, 0.6, 0.8), (2.01, 0.4, 0.7), (3.02, 0.2, 0.5));
        Swish(t, 0, 0.34, 1400, 6400, 0.45, h);
        return t.Peak(-17);
    }

    static Tape LightBreaks(Mulberry32 h)
    {
        var t = new Tape(0.5);
        for (int k = 0; k < 6; k++) Knock(t, 0.018 * k, 1500 * h.Between(0.8, 1.9), 0.09, 0.5 / (1 + 0.4 * k), (1, 1, 1), (2.7, 0.3, 0.5));
        Grains(t, 0, 0.3, 26, 3000, 9000, 0.25, h);
        return t.Peak(-19);
    }

    static Tape SplintersFly(Mulberry32 h)
    {
        var t = new Tape(0.4);
        for (int k = 0; k < 5; k++) Knock(t, 0.012 * k, 2300 * h.Between(0.8, 1.5), 0.07, 0.6 / (1 + 0.3 * k), (1, 1, 1), (2.76, 0.4, 0.5), (5.4, 0.15, 0.3));
        Swish(t, 0, 0.16, 2200, 8000, 0.34, h);
        return t.Peak(-19);
    }

    static Tape SplinterLands(Mulberry32 h)
    {
        var t = new Tape(0.24);
        Knock(t, 0, 2900 * h.Between(0.85, 1.2), 0.05, 1, (1, 1, 1), (2.76, 0.35, 0.5));
        Burst(t, 0, 0.004, 3000, 9000, 0.4, h);
        return t.Peak(-22);
    }

    static Tape WaterFlies(Mulberry32 h)
    {
        var t = new Tape(0.42);
        Slide(t, 0, 0.12, 300 * h.Between(0.95, 1.06), 560, 0.5);
        Swish(t, 0, 0.26, 420, 2300, 0.7, h);
        for (int k = 0; k < 4; k++) Knock(t, 0.03 + 0.035 * k, (520 + 90 * k) * h.Between(0.9, 1.15), 0.018, 0.30 - 0.05 * k, (1, 1, 1));
        return t.Peak(-19);
    }

    static Tape WaterBursts(Mulberry32 h)
    {
        var t = new Tape(0.75);
        Knock(t, 0, 128 * h.Between(0.94, 1.08), 0.05, 0.8);
        Burst(t, 0, 0.09, 340, 3600, 0.95, h);
        Swish(t, 0.01, 0.30, 2600, 700, 0.42, h);
        for (int k = 0; k < 9; k++) Knock(t, 0.09 + 0.05 * k * h.Between(0.8, 1.2), (620 + 70 * (k % 4)) * h.Between(0.85, 1.3), 0.018, 0.34 / (1 + 0.22 * k), (1, 1, 1));
        return t.Peak(-16);
    }

    static Tape BeeLeaves(Mulberry32 h)
    {
        var t = new Tape(0.7);
        for (int k = 0; k < 3; k++) Hum(t, 0.0 + 0.16 * k, 0.24, 226 * (1 + 0.06 * k) * h.Between(0.98, 1.03), 0.6 - 0.12 * k, h);
        return t.Peak(-21);
    }

    static Tape StoneComes(Mulberry32 h)
    {
        var t = new Tape(0.62);
        // The ground first, then the stone.
        Grains(t, 0, 0.09, 14, 500, 2600, 0.34, h);
        Knock(t, 0.06, 72 * h.Between(0.92, 1.1), 0.08, 1);
        Knock(t, 0.064, 210 * h.Between(0.9, 1.15), 0.03, 0.5, (1, 1, 1), (1.62, 0.5, 0.6));
        Burst(t, 0.06, 0.05, 220, 2600, 0.8, h);
        Grains(t, 0.12, 0.44, 22, 500, 3200, 0.30, h);
        return t.Peak(-14);
    }

    static Tape FireBursts(Mulberry32 h)
    {
        var t = new Tape(0.6);
        Knock(t, 0, 74 * h.Between(0.94, 1.08), 0.10, 1);
        Burst(t, 0, 0.07, 160, 2100, 0.8, h);
        Swish(t, 0.005, 0.34, 1500, 260, 0.75, h);
        Grains(t, 0.08, 0.42, 26, 1200, 5600, 0.24, h);
        return t.Peak(-14);
    }

    static Tape WhaleCalls(Mulberry32 h)
    {
        // (No longer than a row of three: she is heard again with the next.)
        var t = new Tape(1.2);
        Knock(t, 0, 58, 0.20, 0.55);
        Swish(t, 0, 0.40, 180, 900, 0.30, h);
        Call(t, 0.02, 0.78, 150, 214, 0.75, h);
        Call(t, 0.52, 0.56, 214, 392, 0.34, h);
        return t.Peak(-13);
    }

    static Tape StarsCome(Mulberry32 h)
    {
        var t = new Tape(0.95);
        Slide(t, 0, 0.62, 2350, 620, 0.32);
        Slide(t, 0.10, 0.60, 2800, 740, 0.22);
        Slide(t, 0.20, 0.58, 3150, 880, 0.18);
        Grains(t, 0, 0.7, 24, 3000, 9000, 0.12, h);
        return t.Peak(-20);
    }

    static Tape StarLands(Mulberry32 h)
    {
        var t = new Tape(1.1);
        Knock(t, 0, 92 * h.Between(0.95, 1.06), 0.09, 0.95);
        Burst(t, 0, 0.05, 400, 5200, 0.6, h);
        double key = 1046.5 * h.Between(0.98, 1.02);
        Knock(t, 0.004, key, 0.42, 0.6, (1, 1, 1), (2.76, 0.5, 0.6), (5.4, 0.2, 0.4));
        Knock(t, 0.05, key * 1.498, 0.36, 0.4, (1, 1, 1), (2.76, 0.4, 0.5));
        Knock(t, 0.10, key * 2, 0.30, 0.25, (1, 1, 1), (2.76, 0.3, 0.5));
        return t.Peak(-13);
    }

    static Tape PetalStep(Mulberry32 h)
    {
        var t = new Tape(0.5);
        Swish(t, 0, 0.13, 900, 7200, 1, h);
        Knock(t, 0.01, 1760 * h.Between(0.98, 1.02), 0.20, 0.26, (1, 1, 1), (1.5, 0.5, 0.7), (2.4, 0.3, 0.5));
        Swish(t, 0.10, 0.3, 2600, 900, 0.24, h);
        return t.Peak(-15);
    }

    static Tape PetalsCut(Mulberry32 h)
    {
        var t = new Tape(0.8);
        for (int k = 0; k < 7; k++)
        {
            double at = 0.004 + 0.024 * k;
            Swish(t, at, 0.055, 2200, 8200, 0.62, h);
            Knock(t, at + 0.01, 1568 * Math.Pow(1.122, k % 5) * h.Between(0.99, 1.01), 0.14, 0.26, (1, 1, 1), (2.76, 0.35, 0.5));
        }
        Grains(t, 0.1, 0.6, 30, 2400, 8200, 0.14, h);
        return t.Peak(-15);
    }

    static Tape GhostCart(Mulberry32 h)
    {
        var t = new Tape(1.25);
        // Wheels over the joints of the rails, faster and faster; and a bell on it.
        double at = 0;
        for (int k = 0; k < 11; k++)
        {
            Knock(t, at, 176 * h.Between(0.96, 1.05), 0.03, 0.7, (1, 1, 1), (2.4, 0.5, 0.6), (4.7, 0.2, 0.4));
            Knock(t, at + 0.03, 210 * h.Between(0.96, 1.05), 0.03, 0.5, (1, 1, 1), (2.4, 0.5, 0.6), (4.7, 0.2, 0.4));
            at += 0.115 - 0.004 * k;
        }
        Swish(t, 0, 1.1, 300, 1400, 0.45, h);
        Knock(t, 0.02, 987.8, 0.5, 0.34, (1, 1, 1), (2.76, 0.4, 0.5));
        Knock(t, 0.42, 987.8, 0.5, 0.28, (1, 1, 1), (2.76, 0.4, 0.5));
        return t.Peak(-14);
    }

    static Tape GeodeBursts(Mulberry32 h)
    {
        var t = new Tape(1.0);
        Knock(t, 0, 140, 0.05, 0.7);
        Burst(t, 0, 0.03, 900, 7000, 0.7, h);
        for (int k = 0; k < 10; k++) Knock(t, 0.006 + 0.03 * k * h.Between(0.7, 1.2), 1320 * h.Between(0.8, 2.3), 0.16, 0.5 / (1 + 0.22 * k), (1, 1, 1), (2.76, 0.4, 0.5), (5.4, 0.15, 0.3));
        Grains(t, 0.02, 0.8, 46, 3000, 9000, 0.2, h);
        return t.Peak(-14);
    }
}
