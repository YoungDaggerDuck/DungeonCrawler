// What flies when a bow looses an arrow (decision 0250): the arrow's own shot, as much harder and faster as the bow makes it. A line for each bow and each kind of arrow there is, worked out once from the tables: a new arrow fits every bow, and a new bow takes every arrow.

namespace Game.Content;

public static class Bowshots
{
    static readonly Dictionary<(ushort Bow, ushort Arrow), ShotKind> all = Items.All.Where(static bow => bow.Pulls > 0).SelectMany(static bow => Items.All.Where(arrow => arrow.LoadFor == bow.Loads && arrow.Flies.Length > 0).Select(arrow => (bow, arrow)))
        .ToDictionary(static pair => (pair.bow.Id, pair.arrow.Id), static pair => Shots.Named(pair.arrow.Flies) is { } shot ? shot with { Harm = shot.Harm + pair.bow.Pulls, Speed = shot.Speed * pair.bow.PullsFaster } : throw new InvalidOperationException($"The arrow '{pair.arrow.Name}' flies as '{pair.arrow.Flies}', which is no shot."));

    /// <summary>What a thing that shoots looses with this in it: the arrow, as the bow sends it, or, for what makes something of its own of whatever is put in it, that.</summary>
    public static ShotKind? Looses(ItemKind held, ushort load) => all.GetValueOrDefault((held.Id, load)) ?? Shots.Named(held.Shoots);
}
