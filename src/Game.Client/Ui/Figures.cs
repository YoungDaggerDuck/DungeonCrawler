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
}
