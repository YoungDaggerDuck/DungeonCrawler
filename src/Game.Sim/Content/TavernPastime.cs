// What there is to do at a kind of place in Amberhollow (decision 0141): for how long somebody stays at it, and how much it draws them at each time of the day. Pastimes.cs is the table.

namespace Game.Content;

/// <param name="Least">The shortest they stay, in seconds of play.</param>
/// <param name="Most">And the longest.</param>
/// <param name="Morning">How much it draws them from when they are up until ten; 0 for not at all.</param>
/// <param name="Day">From ten until four in the afternoon.</param>
/// <param name="Evening">From four until eleven.</param>
/// <param name="Night">After that.</param>
public readonly record struct TavernPastime(double Least, double Most, double Morning, double Day, double Evening, double Night)
{
    /// <summary>How much it draws them at an hour of the day, one time of it running into the next.</summary>
    public double At(double hour)
    {
        static double Between(double a, double b, double from, double to, double hour) => a + (b - a) * Math.Clamp((hour - from) / (to - from), 0, 1);
        return hour < 5 ? Night : hour < 13 ? Between(Morning, Day, 9, 11, hour) : hour < 20 ? Between(Day, Evening, 15.5, 17.5, hour) : Between(Evening, Night, 22.5, 24, hour);
    }
}
