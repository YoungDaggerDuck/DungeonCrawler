// The luck a test opens or begins a world with (decision 0064): never the operating system's, so that a test plays the
// same every run. The window's own path (App.Open, Running) takes its entropy with no default; a test hands it Never,
// which refuses to be drawn, and says --exact or --stir n, which Options gives. Only LuckTests stirs fresh luck in,
// from numbers of its own.

using Game.Client;

namespace Tests;

public static class TestLuck
{
    /// <summary>The entropy a test gives the window's path: drawn, it fails the test, which then says how to fix it.</summary>
    public static uint Never() =>
        throw new InvalidOperationException("A test drew fresh luck from the operating system: give it --exact (Options.Exact) or --stir n, so that it plays the same every run (decision 0064).");

    /// <summary>
    /// The command line a test opens a world with: its data folder, what it says, and --exact unless it says --seed (a
    /// world never stirred), --stir or --exact itself.
    /// </summary>
    public static Options Exactly(string data, params string[] more) =>
        Options.Parse(["--data", data, .. more, .. Says(more) ? Array.Empty<string>() : ["--exact"]]);

    /// <summary>The arguments a test runs the game itself with: what it says, and --exact unless it says how it is stirred.</summary>
    public static string[] Exactly(string[] more) => [.. more, .. Says(more) ? Array.Empty<string>() : ["--exact"]];

    static bool Says(string[] more) => more.Contains("--seed") || more.Contains("--stir") || more.Contains("--exact");
}
