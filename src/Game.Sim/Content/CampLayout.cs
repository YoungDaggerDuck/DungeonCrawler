// One shape a clearing has (CampPlan.cs; decisions 0216 and 0258): the clearing itself, as generation lays it with its cold fireplace, and what each folk that may live there makes of it. A shape can be laid the other way round, west for east.

namespace Game.Content;

/// <summary>`Ravens` is nothing for a place the thieves never live in: the strand.</summary>
public sealed record CampLayout(string Name, string[] Rows, CampSetting? Ravens, CampSetting Goblins)
{
    public int Wide => Rows[0].Length;
    public int High => Rows.Length;

    public CampSetting Of(CampFolk folk) => folk == CampFolk.Goblins || Ravens == null ? Goblins : Ravens;

    /// <summary>True for a place on the strand (Landings), and not a clearing that generation lays.</summary>
    public bool Ashore => Ravens == null;

    /// <summary>Where one comes in, in tiles from its corner: the '@' of a clearing; on the strand, which is open all round, just below it.</summary>
    public (int X, int Y) WayIn { get; } = Array.FindIndex(Rows, static r => r.Contains('@')) is >= 0 and var row ? (Rows[row].IndexOf('@'), row) : (Rows[0].Length / 2, Rows.Length + 1);

    /// <summary>The same the other way round, by another name.</summary>
    public CampLayout Turned(string name) => new(name, [.. Rows.Select(r => new string([.. r.Reverse().Select(c => c switch { 'x' => 'y', 'y' => 'x', _ => c })]))], Ravens?.Turned(Wide), Goblins.Turned(Wide));
}
