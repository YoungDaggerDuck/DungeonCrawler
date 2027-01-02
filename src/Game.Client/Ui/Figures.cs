// Whole numbers as the interface writes them: a stack's count, a skill's level. They are drawn every frame, so
// each is made into words once, all together as the table is first used, and nothing is made anew a frame
// (decision 0028).

using System.Globalization;

namespace Game.Ui;

public static class Figures
{
    /// <summary>The numbers kept: from 0 up to this, not counting it. A larger one is made each time it is asked for.</summary>
    public const int Kept = 1000;

    // Made all at once as the type is first used, and never changed after (guide §2: a static holds tables).
    static readonly string[] kept = [.. Enumerable.Range(0, Kept).Select(n => n.ToString(CultureInfo.InvariantCulture))];

    /// <summary>A whole number in figures, the same in every language the system may be set to.</summary>
    public static string Of(int n) => n >= 0 && n < Kept ? kept[n] : n.ToString(CultureInfo.InvariantCulture);

    // What stands before or after a number, made once for the numbers there are.
    static readonly string[] shares = [.. Enumerable.Range(0, 301).Select(static n => $"+{n}%")], hundreds = [.. Enumerable.Range(0, 101).Select(static n => $"{n}%")], more = [.. Enumerable.Range(0, 21).Select(static n => $"+{n}")], seconds = [.. Enumerable.Range(0, 121).Select(static n => $"{n} s")], less = [.. Enumerable.Range(0, 101).Select(static n => $"-{n}%")];

    /// <summary>So many in the hundred more, "+8%"; so many in the hundred, "12%"; so many more, "+1"; so many seconds, "20 s"; and so many in the hundred less, "-25%".</summary>
    public static string Share(int n) => shares[Math.Clamp(n, 0, shares.Length - 1)];
    public static string Less(int n) => less[Math.Clamp(n, 0, less.Length - 1)];
    public static string InTheHundred(int n) => hundreds[Math.Clamp(n, 0, hundreds.Length - 1)];
    public static string More(int n) => more[Math.Clamp(n, 0, more.Length - 1)];
    public static string Seconds(int n) => seconds[Math.Clamp(n, 0, seconds.Length - 1)];
}
