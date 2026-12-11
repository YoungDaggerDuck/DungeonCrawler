// The test runner. A test is a public static method marked [Test], or [GpuTest] for one that takes the
// renderer. Plain tests run first; the GPU tests are then handed, one by one, to whoever owns a window
// (Engine.Fna's GpuTestHost), because this project knows nothing of the GPU.
//
// The command's arguments filter by name: a test runs if its name ("Class.Method") contains any of them.
// "--plain" leaves the GPU tests out, "--list" only names the tests, "--verbose" names each as it runs.

using System.Diagnostics;
using System.Reflection;

namespace Engine.Testing;

public sealed record TestCase(string Name, MethodInfo Method, bool NeedsGpu);

public sealed class TestRun
{
    readonly List<TestCase> plain = [];
    readonly List<TestCase> gpu = [];
    readonly List<string> failures = [];
    readonly Stopwatch clock = Stopwatch.StartNew();
    readonly bool verbose;
    readonly bool listOnly;
    int passed;

    public IReadOnlyList<TestCase> Plain => plain;
    public IReadOnlyList<TestCase> Gpu => gpu;
    public bool ListOnly => listOnly;

    public TestRun(Assembly assembly, string[] args)
    {
        var filters = args.Where(a => !a.StartsWith("--", StringComparison.Ordinal)).ToArray();
        verbose = args.Contains("--verbose");
        listOnly = args.Contains("--list");
        bool plainOnly = args.Contains("--plain");

        foreach (Type type in assembly.GetTypes().OrderBy(t => t.FullName, StringComparer.Ordinal))
        {
            foreach (MethodInfo method in type.GetMethods(BindingFlags.Public | BindingFlags.Static)
                         .OrderBy(m => m.Name, StringComparer.Ordinal))
            {
                bool isPlain = method.GetCustomAttribute<TestAttribute>() != null;
                bool isGpu = method.GetCustomAttribute<GpuTestAttribute>() != null;
                if (!isPlain && !isGpu) continue;

                string name = $"{type.Name}.{method.Name}";
                int wanted = isGpu ? 1 : 0;
                if (method.GetParameters().Length != wanted)
                    throw new InvalidOperationException($"{name} must take {(isGpu ? "the renderer and nothing else" : "no parameters")}.");
                if (filters.Length > 0 && !filters.Any(f => name.Contains(f, StringComparison.OrdinalIgnoreCase))) continue;

                if (isGpu) { if (!plainOnly) gpu.Add(new TestCase(name, method, true)); }
                else plain.Add(new TestCase(name, method, false));
            }
        }
    }

    public void RunPlain()
    {
        foreach (TestCase test in plain) RunOne(test, null);
    }

    /// <summary>Runs one test. A GPU test is given the renderer as its argument.</summary>
    public void RunOne(TestCase test, object? argument)
    {
        if (listOnly)
        {
            Console.WriteLine(test.Name);
            return;
        }
        if (verbose) Console.WriteLine($"  {test.Name}");
        var started = Stopwatch.StartNew();
        try
        {
            test.Method.Invoke(null, test.NeedsGpu ? [argument] : null);
            passed++;
        }
        catch (TargetInvocationException e)
        {
            Exception inner = e.InnerException ?? e;
            string what = inner is CheckFailedException ? inner.Message : inner.ToString();
            failures.Add($"{test.Name}: {what}");
            Console.WriteLine($"FAILED {test.Name}\n       {what}");
        }
        if (started.Elapsed.TotalSeconds > 2) Console.WriteLine($"  slow: {test.Name} took {started.Elapsed.TotalSeconds:0.0} s");
    }

    /// <summary>Notes a failure that belongs to no one test, such as the window not opening.</summary>
    public void Fail(string what)
    {
        failures.Add(what);
        Console.WriteLine($"FAILED {what}");
    }

    /// <summary>Prints the result and gives the process's exit code: 0 when everything passed.</summary>
    public int Finish()
    {
        if (listOnly) return 0;
        Console.WriteLine();
        if (failures.Count > 0)
        {
            Console.WriteLine($"{failures.Count} failed:");
            foreach (string f in failures) Console.WriteLine($"  {f.Split('\n')[0]}");
        }
        Console.WriteLine($"{passed} passed, {failures.Count} failed, in {clock.Elapsed.TotalSeconds:0.0} s.");
        if (passed + failures.Count == 0)
        {
            Console.WriteLine("No test matched.");
            return 2;
        }
        return failures.Count == 0 ? 0 : 1;
    }
}
