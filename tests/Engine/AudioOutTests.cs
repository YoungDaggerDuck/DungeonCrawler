// Sound out (engine guide §10): SDL3's audio stream pulls blocks from the mixer on its own thread. Through SDL's
// dummy driver, which pulls as a device would and plays nothing, what the device was given is the very samples
// an offline mixer makes from the same orders before the same blocks; its thread makes nothing as it pulls.
// With no driver to be had, nothing plays and it says why, in a sentence.

using Engine.Audio;
using Engine.Testing;

namespace Tests.Engine;

public static class AudioOutTests
{
    static SoundBank Bank() => new([
        new SoundDef("ting", 2, h => { var t = new Tape(0.4); Gestures.Ting(t, 0, h.Between(400, 900), 0.1, 1); return t.Peak(-6); }, Stray: 1, Most: 3),
        new SoundDef("knock", 2, h => { var t = new Tape(0.2); Gestures.Knock(t, 0, 180, 0.03, 1); Gestures.Burst(t, 0, 0.01, 500, 6000, 0.5, h); return t.Peak(-3); }),
    ]);

    [Test]
    public static void TheDeviceIsGivenWhatAnOfflineMixerMakesOfTheSameOrders()
    {
        SoundBank bank = Bank();
        var live = new Mixer(bank, logRoom: 1024);
        var tap = new float[Mixer.Block * 2 * 200];
        using (AudioOut out_ = AudioOut.Open(live, driver: "dummy", tap: tap))
        {
            Check.That(out_.Playing, $"The dummy driver opens a device ({out_.WhyNot}).");
            Check.Equal("dummy", out_.Driver, "The driver asked for is the one used.");
            var deadline = DateTime.UtcNow.AddSeconds(60);
            var h = new global::Engine.Mulberry32(4);
            int posted = 0;
            while (out_.Tapped < tap.Length && DateTime.UtcNow < deadline)
            {
                if (posted < 40)
                {
                    live.Post(MixOrder.Play(h.Below(2), h.Below(2), h.Between(0.9, 1.1), h.Between(0.3, 1), h.Between(-1, 1)));
                    posted++;
                }
                Thread.Sleep(5);
            }
            Check.That(out_.Tapped == tap.Length, "The device pulled two hundred blocks within a minute.");
            Check.Equal(0L, out_.MadeByPulls, "SDL's thread made nothing as it pulled, once warmed up.");
            Check.That(out_.Playing, "The device played on to the end.");
        }

        var offline = new Mixer(bank);
        var again = new float[tap.Length];
        int next = 0;
        for (int b = 0; b < 200; b++)
        {
            while (next < live.Logged && live.LoggedAt(next).Block == b) offline.Post(live.LoggedAt(next++).Order);
            offline.Render(again.AsSpan(b * Mixer.Block * 2, Mixer.Block * 2));
        }
        Check.That(live.Logged > 0, "Orders reached the mixer through the device's pulls.");
        Check.That(tap.AsSpan().SequenceEqual(again), "What the device was given is, to the bit, what an offline mixer makes of the same orders before the same blocks.");
        Check.That(Measure.Peak(tap) > 0.05, "Something was played.");
    }

    [Test]
    public static void APullThatFailsStopsTheSoundForGoodAndSaysWhy()
    {
        // A source that fails on its tenth block, as a fault in the mixer would.
        var mixer = new Mixer(Bank());
        int blocks = 0;
        void Source(Span<float> stereo)
        {
            if (++blocks == 10) throw new InvalidOperationException("a fault for the test.");
            mixer.Render(stereo);
        }
        using AudioOut out_ = AudioOut.Open(Source, driver: "dummy");
        Check.That(out_.Playing && out_.Stopped == null, $"It plays until the fault ({out_.WhyNot}).");
        var deadline = DateTime.UtcNow.AddSeconds(60);
        while (out_.Stopped == null && DateTime.UtcNow < deadline) Thread.Sleep(5);
        Check.Equal("No sound: the sound stopped (a fault for the test).", out_.Stopped, "Once the pull fails, the sound stops and says why, in a sentence.");
        Check.That(!out_.Playing, "It no longer plays.");
        int atFault = blocks, pulls = out_.Pulls;
        Thread.Sleep(300);
        Check.Equal(atFault, blocks, "After the fault no block is asked for again: SDL plays silence.");
        Check.That(out_.Pulls == pulls, "Nor is anything pulled.");
    }

    [Test]
    public static void WithNoDeviceNothingPlaysAndItSaysWhy()
    {
        var mixer = new Mixer(Bank());
        using (AudioOut none = AudioOut.Open(mixer, driver: "no-such-driver"))
        {
            Check.That(!none.Playing, $"With no driver to be had, nothing plays (it plays through \"{none.Driver}\").");
            Check.That(none.WhyNot is { Length: > 0 } why && why.StartsWith("No sound:") && why.EndsWith('.'), $"It says why, in a sentence: \"{none.WhyNot}\".");
            mixer.Post(MixOrder.Play(0, 0)); // posting to a mixer no device pulls is harmless
        }
        // The driver asked for was that device's alone: the next one opens as before.
        using AudioOut after = AudioOut.Open(new Mixer(Bank()), driver: "dummy");
        Check.That(after.Playing && after.WhyNot == null, $"A device opened after one that failed plays ({after.WhyNot}).");
    }
}
