// The tests' executable. Plain tests run first, then all the GPU tests in one small real window.
// Arguments filter by name; see Engine.Core's TestRun.cs for the flags.

using Engine.Testing;

namespace Tests;

public static class Program
{
    public static int Main(string[] args)
    {
        var run = new TestRun(typeof(Program).Assembly, args);
        run.RunPlain();
        GpuTestHost.Run(run);
        return run.Finish();
    }
}
