// What a test asserts with. The message is a sentence saying what should be true, so that a failure reads
// as a statement of what went wrong. The runner is in TestRun.cs.

using System.Globalization;

namespace Engine.Testing;

public sealed class CheckFailedException(string message) : Exception(message);

public static class Check
{
    public static void That(bool ok, string message)
    {
        if (!ok) throw new CheckFailedException(message);
    }

    public static void Equal<T>(T expected, T actual, string message)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
            throw new CheckFailedException($"{message} Expected {Show(expected)}, but it was {Show(actual)}.");
    }

    public static void Near(double expected, double actual, double within, string message)
    {
        if (!(Math.Abs(expected - actual) <= within))
            throw new CheckFailedException($"{message} Expected {Show(expected)} within {Show(within)}, but it was {Show(actual)}.");
    }

    public static void Throws<TException>(Action act, string message) where TException : Exception
    {
        try { act(); }
        catch (TException) { return; }
        throw new CheckFailedException(message);
    }

    public static void Fail(string message) => throw new CheckFailedException(message);

    static string Show<T>(T value) => value switch
    {
        null => "nothing",
        string s => $"\"{s}\"",
        IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
        _ => value.ToString() ?? "",
    };
}
