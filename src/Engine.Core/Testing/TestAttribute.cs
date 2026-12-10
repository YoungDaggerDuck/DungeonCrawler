// Marks a plain test: a public static method with no parameters. The runner is in TestRun.cs.

namespace Engine.Testing;

[AttributeUsage(AttributeTargets.Method)]
public sealed class TestAttribute : Attribute;
