// The game itself, run as a player runs it, with SDL's dummy sound driver (what CI has) and with no sound
// driver at all: it runs either way. With none it is silent and says why, once (engine guide §10).

using Engine.Graphics;
using Engine.Testing;

namespace Tests.Game;

public static class SoundDeviceTests
{
    [GpuTest]
    public static void TheGameRunsWithADummyDeviceAndWithNoneSayingWhyOnce(Renderer2D renderer)
    {
        _ = renderer;
        using var temp = new TempFolder("sound-device");
        (bool ended, int exit, string said) = SavedWindowTests.RunGameWithSound(SavedWindowTests.Built, temp.Folder, "OpenGL", "dummy",
            "--seed", "1", "--shot", temp.PathOf("dummy.png"), "--frames", "3", "--calm");
        Check.That(ended && exit == 0, $"With the dummy sound driver the game runs and ends well (exit {exit}): {said}");
        Check.That(!said.Contains("No sound"), "With a device, nothing is said of sound.");

        (ended, exit, said) = SavedWindowTests.RunGameWithSound(SavedWindowTests.Built, temp.Folder, "OpenGL", "NoSuchSoundDriver",
            "--seed", "1", "--shot", temp.PathOf("silent.png"), "--frames", "3", "--calm");
        Check.That(ended && exit == 0, $"With no sound driver to be had the game runs and ends well (exit {exit}): {said}");
        int told = said.Split("No sound:").Length - 1;
        Check.Equal(1, told, $"Without a device it says why, once: {said}");
        Check.That(File.Exists(temp.PathOf("silent.png")), "It drew its frames, silent.");
    }
}
