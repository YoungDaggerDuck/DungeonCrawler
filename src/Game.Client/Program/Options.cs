// The command line, from the first day (engine guide §3). Parsing lives apart from Program.cs so that tests
// can call it.

using System.Globalization;

namespace Game.Client;

public sealed class OptionsException(string message) : Exception(message);

public sealed record Options
{
    /// <summary>--seed n: a fresh world from that seed, never saved, played at once. Without it, the title menu is shown first.</summary>
    public int? Seed { get; init; }

    /// <summary>--continue: no title menu; the world played last is gone on with, or a new one begun, as Continue does.</summary>
    public bool Continue { get; init; }

    /// <summary>--data folder: keeps saves there instead of the player's data folder.</summary>
    public string? DataFolder { get; init; }

    /// <summary>--calm: no shake, no flicker. For reduced motion and for steady screenshots.</summary>
    public bool Calm { get; init; }

    /// <summary>--shot out.png: opens the window, draws Frames frames, saves the screen, exits.</summary>
    public string? Shot { get; init; }

    /// <summary>--frames n: how many frames --shot draws before it saves.</summary>
    public int Frames { get; init; } = 3;

    /// <summary>--overview out.png: paints a map of the seed's world, its biomes named, to a picture, with no window.</summary>
    public string? Overview { get; init; }

    public bool Help { get; init; }

    public const string Usage = """
        sandbox [options]
          --seed n               a fresh world from that seed, never saved, played at once
                                 (without it, the title menu is shown first)
          --continue             no title menu: goes on with the world played last, or begins one
          --data folder          keeps saves there instead of the player's data folder
          --calm                 no shake, no flicker: for reduced motion and for steady screenshots
          --shot out.png         opens the window, draws some frames, saves the screen, exits
          --frames n             how many frames --shot draws (3 if not given)
          --overview out.png     paints a map of the seed's world, its biomes named, with no window
                                 (seed 1 if --seed is not given)
          --help                 shows this
        """;

    public static Options Parse(IReadOnlyList<string> args)
    {
        var options = new Options();
        for (int i = 0; i < args.Count; i++)
        {
            string flag = args[i];
            switch (flag)
            {
                case "--seed": options = options with { Seed = Whole(Value(), flag) }; break;
                case "--data": options = options with { DataFolder = Value() }; break;
                case "--continue": options = options with { Continue = true }; break;
                case "--calm": options = options with { Calm = true }; break;
                case "--shot": options = options with { Shot = Value() }; break;
                case "--frames":
                    int frames = Whole(Value(), flag);
                    if (frames < 1) throw new OptionsException("--frames needs a number of 1 or more.");
                    options = options with { Frames = frames };
                    break;
                case "--overview": options = options with { Overview = Value() }; break;
                case "--help" or "-h" or "-?": options = options with { Help = true }; break;
                default: throw new OptionsException($"'{flag}' is not an option.");
            }

            string Value()
            {
                if (i + 1 >= args.Count) throw new OptionsException($"{flag} needs a value after it.");
                return args[++i];
            }
        }
        return options;
    }

    static int Whole(string text, string flag) =>
        int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int n)
            ? n
            : throw new OptionsException($"{flag} needs a whole number, and '{text}' is not one.");
}
