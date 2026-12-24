// The days (milestone 21, decision 0141): a day is twenty minutes of play, for all the world, though only a place under an open sky and with people in it goes by them. Its hours are not of one length: an evening is long and a night is short, for an evening
// is when most happens at the Sleepy Mole. Worked out from the seconds that were played and those that were slept away; nothing of it is kept.

namespace Game.Sim;

public static class Calendar
{
    /// <summary>How long a day is, in seconds of play.</summary>
    public const double Day = 1200;

    /// <summary>The hour a new world begins at, on its first day.</summary>
    public const double Begins = 9;

    // Each stretch of a day: from which hour, and how many seconds an hour of it takes.
    static readonly (double From, double Takes)[] stretches = [(0, 35), (6, 40), (17, 80), (23, 70)];

    // How many seconds of a day have gone by as each stretch begins.
    static readonly double[] gone = Gone();

    static double[] Gone()
    {
        var at = new double[stretches.Length + 1];
        for (int k = 0; k < stretches.Length; k++) at[k + 1] = at[k] + ((k + 1 < stretches.Length ? stretches[k + 1].From : 24) - stretches[k].From) * stretches[k].Takes;
        if (Math.Abs(at[^1] - Day) > 1e-9) throw new InvalidOperationException($"The hours of a day take {at[^1]} seconds, not {Day}.");
        return at;
    }

    /// <summary>How many seconds after midnight an hour of the day is.</summary>
    public static double SecondsAt(double hour)
    {
        int k = stretches.Length - 1;
        while (k > 0 && hour < stretches[k].From) k--;
        return gone[k] + (hour - stretches[k].From) * stretches[k].Takes;
    }

    /// <summary>The hour of the day so many seconds after midnight.</summary>
    public static double HourAt(double seconds)
    {
        int k = stretches.Length - 1;
        while (k > 0 && seconds < gone[k]) k--;
        return stretches[k].From + (seconds - gone[k]) / stretches[k].Takes;
    }

    /// <summary>All the hours since midnight of the first day (the day is counted from 0), for a world played so many seconds.</summary>
    public static double HoursAt(double played)
    {
        double seconds = played + SecondsAt(Begins), day = Math.Floor(seconds / Day);
        return day * 24 + HourAt(seconds - day * Day);
    }

    /// <summary>How many seconds must be played until so many hours since midnight of the first day.</summary>
    public static double PlayedAt(double hours)
    {
        double day = Math.Floor(hours / 24);
        return day * Day + SecondsAt(hours - day * 24) - SecondsAt(Begins);
    }

    /// <summary>How far the evening has come at an hour of the day, from 0 by day to 1 at night: the sun is low at some two fifths.</summary>
    public static double Dusk(double hour) => hour switch
    {
        < 5 => 1,
        < 7.5 => 1 - (hour - 5) / 2.5,
        < 16.5 => 0,
        < 19 => (hour - 16.5) / 2.5 * 0.72,
        < 22 => 0.72 + (hour - 19) / 3 * 0.28,
        _ => 1,
    };
}
