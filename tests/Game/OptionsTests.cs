// The command line (engine guide §3).

using Engine.Testing;
using Game.Client;

namespace Tests.Game;

public static class OptionsTests
{
    [Test]
    public static void EveryFlagIsRead()
    {
        Options o = Options.Parse(["--seed", "-7", "--data", "saves", "--calm", "--shot", "out.png", "--frames", "12", "--overview", "map.png", "--continue"]);
        Check.Equal<int?>(-7, o.Seed, "--seed takes a whole number, which may be negative.");
        Check.Equal("saves", o.DataFolder, "--data takes a folder.");
        Check.That(o.Calm, "--calm is a switch.");
        Check.Equal("out.png", o.Shot, "--shot takes a file.");
        Check.Equal(12, o.Frames, "--frames takes a count.");
        Check.Equal("map.png", o.Overview, "--overview takes a file.");
        Check.That(o.Continue, "--continue is a switch.");
    }

    [Test]
    public static void NothingGivenMeansTheDefaults()
    {
        Options o = Options.Parse([]);
        Check.That(o.Seed == null && o.DataFolder == null && !o.Calm && o.Shot == null && o.Overview == null && !o.Continue, "With no arguments nothing is set.");
        Check.Equal(3, o.Frames, "--shot draws three frames unless told otherwise.");
    }

    [Test]
    public static void MistakesAreRefusedWithASentence()
    {
        Check.Throws<OptionsException>(() => Options.Parse(["--sed", "1"]), "An unknown flag is refused.");
        Check.Throws<OptionsException>(() => Options.Parse(["--seed"]), "A flag with its value missing is refused.");
        Check.Throws<OptionsException>(() => Options.Parse(["--seed", "one"]), "A seed that is not a number is refused.");
        Check.Throws<OptionsException>(() => Options.Parse(["--frames", "0"]), "Drawing no frames is refused.");
    }
}
