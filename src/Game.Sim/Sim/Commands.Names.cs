// Finding a kind from what was typed into the console (Commands.cs is the hub): its exact name, then its title,
// either in any case, then the name typed with spaces for its dashes, then the beginning of one name or title
// alone. What matches nothing is refused with the names nearest to it, by how many letters differ.

using Game.Content;

namespace Game.Sim;

public sealed partial class Commands
{
    /// <summary>Every kind of item, creature and tile a line may name, as (id, name, title): none of "nothing".</summary>
    static readonly (ushort Id, string Name, string Title)[] ItemNames =
        [.. Items.All.Where(k => k.Id != Items.None).Select(k => (k.Id, k.Name, k.Title))];
    static readonly (ushort Id, string Name, string Title)[] CreatureNames =
        [.. Creatures.All.Where(k => k.Id != Creatures.None).Select(k => (k.Id, k.Name, k.Title))];
    static readonly (ushort Id, string Name, string Title)[] TileNames =
        [.. Tiles.All.Where(k => k.Id != Tiles.None).Select(k => (k.Id, k.Name, k.Title))];

    /// <summary>
    /// The kind a typed name means, from a list of them: its id, or null if it means none of them, or more
    /// than one by its beginning alone.
    /// </summary>
    public static ushort? Match(string typed, IReadOnlyList<(ushort Id, string Name, string Title)> kinds)
    {
        string t = typed.Trim().ToLowerInvariant(), dashed = t.Replace(' ', '-');
        if (t.Length == 0) return null;
        foreach (var k in kinds) if (k.Name == t) return k.Id;
        foreach (var k in kinds) if (k.Title.ToLowerInvariant() == t) return k.Id;
        foreach (var k in kinds) if (k.Name == dashed) return k.Id;
        ushort? begins = null;
        foreach (var k in kinds)
        {
            if (!k.Name.StartsWith(dashed, StringComparison.Ordinal) && !k.Title.ToLowerInvariant().StartsWith(t, StringComparison.Ordinal)) continue;
            if (begins != null && begins != k.Id) return null;
            begins = k.Id;
        }
        return begins;
    }

    /// <summary>The names within two letters' change of what was typed, the nearest first, then in the table's order.</summary>
    public static IEnumerable<string> Near(string typed, IEnumerable<string> names)
    {
        string t = typed.Trim().ToLowerInvariant().Replace(' ', '-');
        return names.Select((name, i) => (name, i, far: Distance(t, name)))
            .Where(n => n.far <= 2)
            .OrderBy(n => n.far).ThenBy(n => n.i)
            .Select(n => n.name);
    }

    /// <summary>
    /// The lines a line typed so far could be completed to, by its last word: a command's name after the /,
    /// else the name of an item, a creature or a tile, or a word /find knows. In the table's order, each once.
    /// </summary>
    public static IReadOnlyList<string> Complete(string line)
    {
        int cut = line.LastIndexOf(' ') + 1;
        string before = line[..cut], word = line[cut..].ToLowerInvariant();
        IEnumerable<string> names;
        if (cut == 0)
        {
            if (!word.StartsWith('/')) return [];
            names = All.Select(c => "/" + c.Name);
        }
        else names = ItemNames.Concat(CreatureNames).Concat(TileNames).Select(k => k.Name).Append("chamber").Append("start");
        return [.. names.Where(n => n.StartsWith(word, StringComparison.Ordinal) && n != word).Distinct().Select(n => before + n)];
    }

    // A refusal for a name that means nothing: "There is no item 'stne'. Did you mean stone?"
    static string NotFound(string what, string typed, IEnumerable<string> names)
    {
        string? near = Near(typed, names).FirstOrDefault();
        return near == null ? $"There is no {what} '{typed}'." : $"There is no {what} '{typed}'. Did you mean {near}?";
    }

    /// <summary>How many letters must be put in, taken out or changed to make one word the other.</summary>
    public static int Distance(string a, string b)
    {
        var before = new int[b.Length + 1];
        var now = new int[b.Length + 1];
        for (int j = 0; j <= b.Length; j++) before[j] = j;
        for (int i = 1; i <= a.Length; i++)
        {
            now[0] = i;
            for (int j = 1; j <= b.Length; j++)
                now[j] = Math.Min(Math.Min(now[j - 1] + 1, before[j] + 1), before[j - 1] + (a[i - 1] == b[j - 1] ? 0 : 1));
            (before, now) = (now, before);
        }
        return before[b.Length];
    }
}
