// /time (Commands.cs is the hub): says how long the world has been played, by the session's clock, or lets
// time pass at once. Passing is the session's (GameSession.Passing): the client runs extra ticks a frame until
// it is over, and the player stands still meanwhile. /time 22 goes on to the next ten in the evening, and
// /time 3d three days on, as if somebody had slept: what goes by the hour or the day is then at that hour.

using System.Globalization;

namespace Game.Sim;

public sealed partial class Commands
{
    void Time(string[] rest)
    {
        if (rest.Length == 0)
        {
            Reply($"Played {Clock(s.Clock)} ({s.TickNo.ToString("N0", CultureInfo.InvariantCulture)} ticks). It is {HourNow()} on day {s.Tavern.DayNo}.");
            return;
        }
        if (rest.Length == 1 && Skips(rest[0]) is { } until)
        {
            s.Rest.Skips(until);
            Reply($"It is {HourNow()} on day {s.Tavern.DayNo}.");
            return;
        }
        if (rest[0].ToLowerInvariant() != "pass" || rest.Length != 2)
        {
            Refuse("Type /time, or /time 22 for ten in the evening, /time 3d for three days on, or /time pass 90s.");
            return;
        }
        if (Seconds(rest[1]) is not { } seconds || seconds < 1 || seconds > MostPassing)
        {
            Refuse("Let 1 second to 10 minutes pass at a time: /time pass 90s, or /time pass 2m.");
            return;
        }
        s.Passing = seconds;
        Reply($"{Span(seconds)} {(seconds is 1 or 60 ? "passes" : "pass")}.");
    }

    string HourNow()
    {
        int minutes = (int)(s.Tavern.Hour * 60);
        return string.Create(CultureInfo.InvariantCulture, $"{minutes / 60}:{minutes % 60:00}");
    }

    // "22" for the next time it is that hour, "3d" for so many days on: in hours since the first day; null for anything else.
    double? Skips(string typed)
    {
        string t = typed.ToLowerInvariant();
        bool days = t.EndsWith('d');
        if (days) t = t[..^1];
        if (t.Length == 0 || !t.All(char.IsAsciiDigit) || !int.TryParse(t, NumberStyles.None, CultureInfo.InvariantCulture, out int n)) return null;
        if (days) return n is >= 1 and <= 30 ? s.Tavern.Hours + 24 * n : null;
        return n is >= 0 and < 24 ? s.Tavern.Hours + ((n - s.Tavern.Hour) % 24 + 24) % 24 : null;
    }

    // "90", "90s" or "2m", in seconds; null for anything else.
    static double? Seconds(string typed)
    {
        string t = typed.ToLowerInvariant();
        int times = 1;
        if (t.EndsWith('m')) (t, times) = (t[..^1], 60);
        else if (t.EndsWith('s')) t = t[..^1];
        if (t.Length == 0 || !t.All(char.IsAsciiDigit) || !int.TryParse(t, NumberStyles.None, CultureInfo.InvariantCulture, out int n)) return null;
        return (double)n * times;
    }

    // Seconds as a span in words: "1 second", "90 seconds", "2 minutes".
    static string Span(double seconds)
    {
        int whole = (int)seconds;
        if (whole % 60 == 0) return whole == 60 ? "1 minute" : $"{whole / 60} minutes";
        return whole == 1 ? "1 second" : $"{whole} seconds";
    }

    // Seconds of play as a clock: "12:34", or "1:02:03" past an hour.
    static string Clock(double seconds)
    {
        long whole = (long)seconds;
        long hours = whole / 3600, minutes = whole / 60 % 60, secs = whole % 60;
        return hours > 0
            ? string.Create(CultureInfo.InvariantCulture, $"{hours}:{minutes:00}:{secs:00}")
            : string.Create(CultureInfo.InvariantCulture, $"{minutes}:{secs:00}");
    }
}
