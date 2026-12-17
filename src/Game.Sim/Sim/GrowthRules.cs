// The growth table, resolved once as the session is made (decision 0065), as the spawn table is (SpawnRules.cs): every
// name a line gives looked up, its seconds made whole ticks, and anything that will not do refused with a sentence.
// Growth and Building read only what this holds.
//
// Refused: a name that is no object (a timed tile, or what it becomes) or no ground (where it is planted); a line whose
// tile and what it becomes stop feet differently (Blocks, Low), since a timer must never trap a body nor open or close
// a way (decision 0076: a bare tree blooming blocks as it did); a time under a tick,
// a most under the least, or more than a day of play; a tile with two lines; and a chain of lines that does not end, or
// is longer than LongestChain, since a chunk that comes back fires at most that many for each of its timers.

using Game.Content;

namespace Game.Sim;

public sealed class GrowthRules
{
    /// <summary>The most a line may take: a day of play, in seconds.</summary>
    public const double Longest = 24 * 60 * 60;

    /// <summary>The most lines a chain may have, one becoming the next: what a timer may fire at most, all at once.</summary>
    public const int LongestChain = 4;

    readonly GrowthLine?[] byTile = new GrowthLine?[Tiles.Count];

    /// <summary>The lines, in the order of the table.</summary>
    public IReadOnlyList<GrowthLine> All { get; }

    /// <summary>The line of a tile, or nothing if it is not timed.</summary>
    public GrowthLine? For(ushort tile) => tile < byTile.Length ? byTile[tile] : null;

    public GrowthRules(WorldTables tables)
    {
        var all = new List<GrowthLine>();
        foreach (GrowthRule rule in tables.Growths)
        {
            string line = $"The line of '{rule.Tile}'";
            TileKind tile = ObjectNamed(rule.Tile, line, "times");
            TileKind becomes = ObjectNamed(rule.Becomes, line, "becomes");
            if (tile.Blocks != becomes.Blocks || tile.Low != becomes.Low)
                throw Refused($"{line} times '{tile.Name}', which {Stops(tile)}, and becomes '{becomes.Name}', which {Stops(becomes)}: what grows never traps a body nor opens or closes a way.");
            if (!double.IsFinite(rule.After) || !double.IsFinite(rule.Within)) throw Refused($"{line} takes a time that is not a number.");
            if (rule.Within < rule.After) throw Refused($"{line} takes at most {rule.Within} s, which is less than its least, {rule.After} s.");
            if (rule.Within > Longest) throw Refused($"{line} takes more than a day of play.");
            long after = Ticks(rule.After), within = Ticks(rule.Within);
            if (after < 1) throw Refused($"{line} takes less than a tick.");
            var on = new List<ushort>();
            foreach (string ground in rule.On)
            {
                if (Tiles.Named(ground) is not { Layer: TileLayer.Ground } kind || kind.Id == Tiles.None) throw Refused($"{line} is planted on '{ground}', which is no ground.");
                on.Add(kind.Id);
            }
            if (byTile[tile.Id] != null) throw Refused($"'{rule.Tile}' has two lines.");
            var resolved = new GrowthLine
            {
                Rule = rule, Tile = tile.Id, Layer = tile.Layer, Becomes = becomes.Id, AfterTicks = after, SpanTicks = within - after, On = [.. on],
            };
            byTile[tile.Id] = resolved;
            all.Add(resolved);
        }
        // Each chain, from each line: it must end, within LongestChain lines. A line met twice is a loop, wherever it is.
        var met = new List<GrowthLine>();
        foreach (GrowthLine first in all)
        {
            met.Clear();
            met.Add(first);
            for (GrowthLine? next = For(first.Becomes); next != null; next = For(next.Becomes))
            {
                if (met.Contains(next)) throw Refused($"The chain from '{first.Rule.Tile}' comes back to '{next.Rule.Tile}': it does not end.");
                met.Add(next);
                if (met.Count > LongestChain) throw Refused($"The chain from '{first.Rule.Tile}' is longer than {LongestChain} lines.");
            }
        }
        All = all;
    }

    /// <summary>
    /// Seconds as whole ticks, as every wait of the simulation is over when less than half a tick of it is left: 0.35 s
    /// is 21 ticks.
    /// </summary>
    public static long Ticks(double seconds) => (long)Math.Floor(seconds / GameSession.Tick + 0.5);

    static TileKind ObjectNamed(string name, string line, string does)
    {
        if (Tiles.Named(name) is not { Layer: TileLayer.Object } kind || kind.Id == Tiles.None) throw Refused($"{line} {does} '{name}', which is no object.");
        return kind;
    }

    // What a thing does to feet, in words.
    static string Stops(TileKind kind) => kind.Blocks ? (kind.Low ? "blocks low" : "blocks") : kind.Low ? "is low" : "stops nothing";

    static InvalidOperationException Refused(string sentence) => new($"The growth table will not do: {sentence}");
}
