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
    [Test]
    public static void ExactAndAStirAreReadAndTheirMistakesRefused()
    {
        Check.That(Options.Parse(["--exact"]).Exact && Options.Parse([]).Stir == null && !Options.Parse([]).Exact, "--exact is a switch, off unless given.");
        Check.Equal<uint?>(7, Options.Parse(["--stir", "7", "--continue"]).Stir, "--stir takes a whole number.");
        Check.Equal<uint?>(4294967295, Options.Parse(["--stir", "4294967295"]).Stir, "Up to 4,294,967,295.");
        Check.Equal<uint?>(0, Options.Parse(["--stir", "0"]).Stir, "From 0.");
        string Refused(params string[] args)
        {
            try { Options.Parse(args); }
            catch (OptionsException e) { return e.Message; }
            return "";
        }
        Check.Equal("--stir needs a whole number from 0 to 4294967295, and '4294967296' is not one.", Refused("--stir", "4294967296"), "A stir past 32 bits is refused with a sentence.");
        Check.Equal("--stir needs a whole number from 0 to 4294967295, and '-1' is not one.", Refused("--stir", "-1"), "A stir under 0 is refused.");
        Check.Equal("--stir needs a whole number from 0 to 4294967295, and 'lucky' is not one.", Refused("--stir", "lucky"), "A stir that is no number is refused.");
        Check.Equal("--exact stirs nothing in, and --stir stirs a number in: give one or the other.", Refused("--exact", "--stir", "3"), "Both together are refused.");
        Check.Equal("--seed plays a world never saved, always exactly: --exact and --stir are for a world that is opened.", Refused("--seed", "2", "--exact"), "--exact beside --seed is refused.");
        Check.That(Refused("--stir", "2", "--seed", "4").StartsWith("--seed plays", StringComparison.Ordinal), "And so is --stir.");
        Check.That(Options.Usage.Contains("--exact", StringComparison.Ordinal) && Options.Usage.Contains("--stir n", StringComparison.Ordinal), "--help says both.");
    }
}
