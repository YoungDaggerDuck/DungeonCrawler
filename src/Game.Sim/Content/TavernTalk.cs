// What is said at the tavern of the Sleepy Mole (decision 0143). It is all written here, by hand; nothing is put together from pieces. TavernTalk.Among.cs has what they say to one another.

namespace Game.Content;

public static partial class TavernTalk
{
    static TavernExchange Two(Folk a, Folk b, params string[] lines) => new(a, b, lines);
    static TavernExchange Any(params string[] lines) => new(Folk.None, Folk.None, lines);
    static TavernExchange From(Folk a, params string[] lines) => new(a, Folk.None, lines);

    /// <summary>A line without the sign before it of how it is said (TavernExchange).</summary>
    public static string Plain(string says) => says.Length > 0 && says[0] is '~' or '*' or '!' ? says[1..] : says;

    /// <summary>How long a line stays up, in seconds: as long as it takes to read, and a moment.</summary>
    public static double Lasts(string line) => 1.35 + line.Length * 0.052;
}
