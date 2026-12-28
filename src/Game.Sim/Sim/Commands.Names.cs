// Finding a kind from what was typed into the console (Commands.cs is the hub): its exact name, then its title,
// either in any case, then the name typed with spaces for its dashes, then the beginning of one name or title
// alone. What begins the names of several is refused with those names, to choose from; what matches nothing,
// with the names nearest to it, by how many letters differ.

using Game.Content;
using Game.Gen;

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
    /// The lines a line typed so far could be completed to, by its last word: a command's name after the /;
    /// after a command, what that command takes there (an item for /give, a creature for /spawn, what /find
    /// knows, a biome to stand in, a structure or the start for /go, "pass" for /time, a command for /help), and
    /// nothing where it takes a number or nothing more. In the table's order, each once. The biomes and structures are
    /// the plan's, from the tables it was made with; a cave not made from a plan has none.
    /// </summary>
    public static IReadOnlyList<string> Complete(string line, Plan? plan)
    {
        int cut = line.LastIndexOf(' ') + 1;
        string before = line[..cut], word = line[cut..].ToLowerInvariant();
        string[] words = Words(line[..cut]);
        IEnumerable<string> names;
        if (cut == 0)
        {
            if (!word.StartsWith('/')) return [];
            names = All.Select(c => "/" + c.Name);
        }
        else
        {
            // Only the first word after the command is a name: a count, or anything after one, is not completed.
            if (words.Length != 1 || !words[0].StartsWith('/')) return [];
            names = words[0][1..].ToLowerInvariant() switch
            {
                "give" => ItemNames.Select(k => k.Name),
                "spawn" => CreatureNames.Select(k => k.Name),
                "find" => TileNames.Concat(CreatureNames).Concat(ItemNames).Select(k => k.Name).Concat(BiomesOf(plan).Select(b => b.Name))
                    .Concat(StructuresOf(plan).Select(k => k.Name)).Append("chamber").Append("start"),
                "go" => (plan?.Rules.Biomes.Where(b => !b.OfPlaces && b.Stands).Select(b => b.Kind.Name) ?? []).Concat(StructuresOf(plan).Select(k => k.Name)).Concat(plan?.Rules.Borders.Select(b => b.Kind.Name) ?? []).Concat(plan?.Vales != null ? ["valley"] : []).Concat(plan?.Grottos != null ? ["grotto", "cross"] : []).Append("start"),
                "time" => ["pass"],
                "help" => All.Select(c => c.Name),
                _ => [],
            };
        }
        return [.. names.Where(n => n.StartsWith(word, StringComparison.Ordinal) && n != word).Distinct().Select(n => before + n)];
    }

    // The biomes of the tables a plan was made with that a map has: none for a cave not made from one, and no biome of
    // places (decision 0073).
    static IEnumerable<BiomeKind> BiomesOf(Plan? plan) => plan?.Rules.Biomes.Where(b => !b.OfPlaces).Select(b => b.Kind) ?? [];

    static IEnumerable<StructureKind> StructuresOf(Plan? plan) => plan?.Structures.All.Select(r => r.Kind) ?? [];

    /// <summary>The names of the kinds whose name or title begins with what was typed, in the table's order, each once.</summary>
    public static IReadOnlyList<string> Begun(string typed, IEnumerable<(ushort Id, string Name, string Title)> kinds)
    {
        string t = typed.Trim().ToLowerInvariant(), dashed = t.Replace(' ', '-');
        if (t.Length == 0) return [];
        return [.. kinds.Where(k => k.Name.StartsWith(dashed, StringComparison.Ordinal) || k.Title.ToLowerInvariant().StartsWith(t, StringComparison.Ordinal))
            .Select(k => k.Name).Distinct()];
    }

    /// <summary>The most names a refusal lists to choose from.</summary>
    public const int MostListed = 6;

    // A refusal for a name that means no one kind: "'wood' could be wood-pick, wood-sword or wood-bow." when it
    // begins the names of several; else "There is no item 'stne'. Did you mean stone?"
    static string NotFound(string what, string typed, IEnumerable<(ushort Id, string Name, string Title)> kinds)
    {
        IReadOnlyList<string> begun = Begun(typed, kinds);
        if (begun.Count > 1) return $"'{typed.Trim()}' could be {Listed(begun)}.";
        string? near = Near(typed, kinds.Select(k => k.Name)).FirstOrDefault();
        return near == null ? $"There is no {what} '{typed}'." : $"There is no {what} '{typed}'. Did you mean {near}?";
    }

    // Names as a sentence lists them: "a, b or c"; past the most, the first few and how many more.
    static string Listed(IReadOnlyList<string> names)
    {
        if (names.Count > MostListed)
            return string.Join(", ", names.Take(MostListed - 1)) + $" or one of {names.Count - (MostListed - 1)} more";
        return names.Count == 1 ? names[0] : string.Join(", ", names.Take(names.Count - 1)) + " or " + names[^1];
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
