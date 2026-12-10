// Marks a GPU test: a public static method that takes the renderer. All GPU tests run after the plain
// ones, in one small real window (Engine.Fna's GpuTestHost). The runner is in TestRun.cs.

namespace Engine.Testing;

[AttributeUsage(AttributeTargets.Method)]
public sealed class GpuTestAttribute : Attribute;
