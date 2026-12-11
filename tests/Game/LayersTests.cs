// The line the compiler holds: the simulation never references the client, the GPU half of the engine or FNA
// (engine guide §2 rule 8, §3). The project file is what holds it, so the project file is what is checked.

using Engine.Testing;

namespace Tests.Game;

public static class LayersTests
{
    [Test]
    public static void TheSimulationReferencesTheCoreEngineOnly()
    {
        string project = File.ReadAllText(Repo.PathOf("src", "Game.Sim", "Game.Sim.csproj"));
        string[] references = [.. project.Split('\n').Where(line => line.Contains("Reference Include", StringComparison.Ordinal)).Select(line => line.Trim())];
        Check.Equal(1, references.Length, "Game.Sim has exactly one reference.");
        Check.That(references[0].Contains("Engine.Core.csproj", StringComparison.Ordinal), "Game.Sim's one reference is Engine.Core.");
    }

    [Test]
    public static void TheCoreEngineReferencesNothingOfOurs()
    {
        string project = File.ReadAllText(Repo.PathOf("src", "Engine.Core", "Engine.Core.csproj"));
        Check.That(!project.Contains("ProjectReference", StringComparison.Ordinal), "Engine.Core uses .NET and StbTrueTypeSharp's source files only.");
        Check.That(!project.Contains("PackageReference", StringComparison.Ordinal), "No project uses a NuGet package.");
    }

    [Test]
    public static void NoPackageSourceIsConfigured()
    {
        string config = File.ReadAllText(Repo.PathOf("nuget.config"));
        Check.That(config.Contains("<clear />", StringComparison.Ordinal), "nuget.config clears the package sources.");
        Check.That(!config.Contains("<add ", StringComparison.Ordinal), "nuget.config adds no package source, so the build cannot reach the network.");
    }

    [Test]
    public static void NoProjectUsesAPackage()
    {
        foreach (string file in Directory.EnumerateFiles(Repo.PathOf("src"), "*.csproj", SearchOption.AllDirectories).Append(Repo.PathOf("tests", "Tests.csproj")))
            Check.That(!File.ReadAllText(file).Contains("PackageReference", StringComparison.Ordinal), $"{Path.GetFileName(file)} uses no NuGet package.");
    }
}
