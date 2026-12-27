// The sea's sounds (SoundLibrary.cs is the hub; decision 0162): a step wading in the shallows, and what the sea gives of itself (Game.Content's Ambience): a wave that runs up the sand and draws back. That one is a long swell, so that two
// of them overlapping are the surf of a shore, heard the fainter the fewer tiles of the sea are near; its tape is no longer than its most voices times its shortest wait (SoundTests).

using Engine;
using Engine.Audio;
using static Engine.Audio.Gestures;

namespace Game.Audio;

public static partial class SoundLibrary
{
    static IEnumerable<SoundDef> Sea() =>
    [
        new("step.wade", 4, StepWade, Stray: 1.2, Most: 3, What: "a step wading to the shins: the foot going in, and the water it throws up falling back"),
        new("wash.surf", 4, WashSurf, Stray: 0.8, Most: 2, What: "a wave running up the sand and drawing back: a hiss that swells and breaks, and a lower one as it runs out (heard of itself)"),
    ];

    // The foot goes in with a low plop, pushes a little wash before it, and the drops it threw up fall back.
    static Tape StepWade(Mulberry32 h)
    {
        var t = new Tape(0.45);
        Burst(t, 0, 0.07, 400, 3200, 0.5, h);
        for (int i = 0; i < 4; i++) Knock(t, 0.01 * i, (300 + 70 * i) * h.Between(0.9, 1.15), 0.025, 0.5 - 0.08 * i, (1, 1, 1));
        Swish(t, 0.03, 0.22, 1700, 800, 0.16, h);
        Grains(t, 0.09, 0.26, 7, 1500, 5200, 0.14, h);
        return t.Peak(-20);
    }

    // It comes up in a rising hiss, brightest as it breaks; runs back in a lower and longer one; and the foam fizzes over both.
    static Tape WashSurf(Mulberry32 h)
    {
        var t = new Tape(3.0);
        double length = h.Between(2.5, 2.95), low = 420 * h.Between(0.9, 1.1);
        Swish(t, 0, length * 0.42, low, low * 4.2, 0.5, h);
        Swish(t, length * 0.30, length * 0.70, low * 3.4, low * 0.9, 0.42, h);
        Swish(t, length * 0.18, length * 0.5, 3800, 6200, 0.10, h);
        Grains(t, length * 0.35, length * 0.5, 26, 3000, 8000, 0.05, h);
        return t.Peak(-21);
    }
}
