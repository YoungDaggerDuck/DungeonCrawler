// The scores the art has been held to: docs/art/scores.json. When a round of work on the art is judged good,
// its scores are pinned (`tools/artlab.sh --pin "what changed"`), and from then on the tests fail if a
// group's score falls below its pinned one. So art that was approved cannot quietly get worse.

using System.Text.Json;
using System.Text.Json.Serialization;

namespace ArtLab;

public sealed class Pinned
{
    /// <summary>How far under its pinned score a group may fall before it counts as worse: scores move a little when a subject is added.</summary>
    public const double Slack = 0.03;

    /// <summary>Which round of work the scores are from, counted from 1.</summary>
    public int Round { get; set; }

    /// <summary>What that round changed, in a line.</summary>
    public string Note { get; set; } = "";

    /// <summary>Each group's score, from 0 to 1.</summary>
    public SortedDictionary<string, double> Groups { get; set; } = [];

    /// <summary>Each scored reading, by group, subject and measure.</summary>
    public SortedDictionary<string, double> Readings { get; set; } = [];

    static readonly JsonSerializerOptions options = new()
    {
        WriteIndented = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase, TypeInfoResolver = PinnedJson.Default,
    };

    public static string FilePath => Subjects.PathOf("docs", "art", "scores.json");

    /// <summary>The pinned scores, or nothing if none have been pinned yet.</summary>
    public static Pinned? Load() => File.Exists(FilePath) ? JsonSerializer.Deserialize<Pinned>(File.ReadAllText(FilePath), options) : null;

    /// <summary>Pins a run's scores as the next round.</summary>
    public static Pinned Save(LabResult result, string note)
    {
        Pinned? before = Load();
        var pinned = new Pinned { Round = (before?.Round ?? 0) + 1, Note = note };
        // A group that this run could not measure keeps the scores it had.
        foreach (var (group, score) in before?.Groups ?? []) if (!result.Groups.ContainsKey(group)) pinned.Groups[group] = score;
        foreach (var (key, score) in before?.Readings ?? []) if (!result.Groups.ContainsKey(key.Split('/')[0])) pinned.Readings[key] = score;
        foreach (var (group, score) in result.Groups) pinned.Groups[group] = Math.Round(score, 3);
        foreach (Reading reading in result.Scored) pinned.Readings[reading.Key] = Math.Round(reading.Score!.Value, 3);
        File.WriteAllText(FilePath, JsonSerializer.Serialize(pinned, options) + "\n");
        return pinned;
    }

    /// <summary>The groups of a run that score worse than they were pinned at, with both scores.</summary>
    public IEnumerable<(string Group, double Now, double Was)> Worse(LabResult result) =>
        from pair in result.Groups
        where Groups.TryGetValue(pair.Key, out double was) && pair.Value < was - Slack
        select (pair.Key, pair.Value, Groups[pair.Key]);
}

[JsonSerializable(typeof(Pinned))]
internal sealed partial class PinnedJson : JsonSerializerContext;
