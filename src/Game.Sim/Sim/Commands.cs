// The developer's console (engine guide §9): commands typed into the chat, which people and tests both use.
// A line reaches the session as an order (Orders.cs) and is carried out at the start of the next tick, so what
// it does is decided by the simulation's own steps, the same every time. Its answer is a note (Note.cs): a
// reply, a refusal saying why, or where something was found.
//
// This file holds the table of commands, reading a line into words, and /help. Each command is a file of its
// own (Commands.Give.cs, .Spawn.cs, .Time.cs, .Find.cs); finding a kind from what was typed is
// Commands.Names.cs.

using System.Globalization;
using Game.Content;

namespace Game.Sim;

public sealed partial class Commands(GameSession s)
{
    /// <summary>The commands, in the order /help lists them: the name, how it is typed, and what it does.</summary>
    public static readonly (string Name, string Usage, string Says)[] All =
    [
        ("give", "/give <item> [count]", "Puts 1 to 999 of an item into your bag. What does not fit lies at your feet."),
        ("spawn", "/spawn <creature> [count]", "Brings 1 to 20 creatures onto open ground near where you aim, never under you."),
        ("time", "/time, or /time pass <count>[s or m]", "Says how long the world has been played, or lets up to ten minutes pass at once while you stand still."),
        ("find", "/find <tile, creature, item, chamber or start>", "Says where the nearest one in the cave about you is, and marks it for a while."),
        (GlowStore.Name.ToLowerInvariant(), $"/{GlowStore.Name.ToLowerInvariant()} [amount]", $"Says how much {GlowStore.Name} you have, or sets it, from 0 to {GlowStore.Most:0}."),
        ("help", "/help [command]", "Lists the commands, or says more of one."),
    ];

    /// <summary>The most a line may give or spawn at once, and the most time it may let pass, in seconds.</summary>
    public const int MostGiven = 999, MostSpawned = 20;
    public const double MostPassing = 600;

    /// <summary>Carries out a line typed into the console. Its answer is a note.</summary>
    public void Run(string line)
    {
        string text = line.Trim();
        if (!text.StartsWith('/'))
        {
            Refuse("A command begins with a /. /help lists them.");
            return;
        }
        string[] words = Words(text[1..]);
        if (words.Length == 0)
        {
            Refuse("Type a command after the /. /help lists them.");
            return;
        }
        string[] rest = words[1..];
        switch (words[0].ToLowerInvariant())
        {
            case "give": Give(rest); break;
            case "spawn": Spawn(rest); break;
            case "time": Time(rest); break;
            case "find": Find(rest); break;
            case "help": Help(rest); break;
            case var glow when glow == GlowStore.Name.ToLowerInvariant(): SetGlow(rest); break;
            default: Unknown(words[0]); break;
        }
    }

    /// <summary>A line read into words, split at spaces.</summary>
    public static string[] Words(string line) => line.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    void Reply(string text) => s.Note(new Note(NoteKind.Reply, text));

    // /glow: says the store, or sets it (Content's GlowStore names it).
    void SetGlow(string[] rest)
    {
        string name = GlowStore.Name;
        if (rest.Length == 0)
        {
            Reply(string.Create(CultureInfo.InvariantCulture, $"{name} is {s.Player.Glow:0.#} of {GlowStore.Most:0}."));
            return;
        }
        if (rest.Length > 1 || !double.TryParse(rest[0], NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out double amount) || amount > GlowStore.Most)
        {
            Refuse(string.Create(CultureInfo.InvariantCulture, $"Set {name} to an amount from 0 to {GlowStore.Most:0}: /{name.ToLowerInvariant()} 20, for one."));
            return;
        }
        s.Player.Glow = amount;
        Reply(string.Create(CultureInfo.InvariantCulture, $"{name} set to {amount:0.#}."));
    }
    void Refuse(string text) => s.Note(new Note(NoteKind.Refused, text));

    void Help(string[] rest)
    {
        if (rest.Length == 0)
        {
            Reply($"Commands: {string.Join(' ', All.Select(c => "/" + c.Name))}. /help give says more of one.");
            return;
        }
        string asked = rest[0].TrimStart('/').ToLowerInvariant();
        foreach ((string name, string usage, string says) in All)
        {
            if (name != asked) continue;
            Reply($"{usage}: {says}");
            return;
        }
        Unknown(rest[0].TrimStart('/'));
    }

    void Unknown(string typed)
    {
        string? near = Near(typed, All.Select(c => c.Name)).FirstOrDefault();
        Refuse(near == null ? $"There is no command /{typed}. /help lists them." : $"There is no command /{typed}. Did you mean /{near}? /help lists them.");
    }

    /// <summary>
    /// Splits a count off the end of the words: "wooden pick 3" is the name "wooden pick" and 3. With none, the
    /// count is 1. A count outside 1 to `most` is refused with a sentence saying so; so is a name left empty.
    /// </summary>
    static (string Name, int Count, string? Problem) NameAndCount(string[] words, int most, string what)
    {
        string last = words[^1];
        if (words.Length > 1 && last.All(char.IsAsciiDigit))
        {
            bool read = int.TryParse(last, NumberStyles.None, CultureInfo.InvariantCulture, out int count);
            string name = string.Join(' ', words[..^1]);
            if (!read || count < 1 || count > most) return (name, 0, $"Ask for 1 to {most} {what} at a time.");
            return (name, count, null);
        }
        return (string.Join(' ', words), 1, null);
    }
}
