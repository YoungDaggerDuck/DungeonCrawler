// What flies when a bow looses an arrow (decision 0250), and a gun or a crossbow what is put in it (decision 0285): the arrow's own shot, as much harder and faster as the bow makes it; the gun's own balls and the crossbow's own bolt, with what the load has of cold, fire, spores or weight laid over them. A line
// for each pair there is, worked out once from the tables: a new arrow fits every bow, and a new bow takes every arrow. What makes something of its own of whatever is put in it (Items.Shooters.cs) is in none of them.

namespace Game.Content;

public static class Bowshots
{
    // What an arrow with nothing to it does and how long it flies: what another has more of is what a crossbow gets of it.
    static readonly ShotKind plain = Shots.Named("arrow")!;

    static readonly Dictionary<(ushort Arm, ushort Load), ShotKind> all = Items.All.Where(static arm => arm.Loads.Length > 0).SelectMany(static arm => Items.All.Where(load => load.LoadFor == arm.Loads && load.Flies.Length > 0 && (arm.Pulls > 0 || arm.KeepsLoad || arm.Loads == Items.Shot)).Select(load => (arm, load)))
        .ToDictionary(static pair => (pair.arm.Id, pair.load.Id), static pair => Of(pair.arm, Shots.Named(pair.load.Flies) ?? throw new InvalidOperationException($"'{pair.load.Name}' flies as '{pair.load.Flies}', which is no shot.")));

    static ShotKind Of(ItemKind arm, ShotKind load) => arm.Pulls > 0
        ? load with { Harm = load.Harm + arm.Pulls, Speed = load.Speed * arm.PullsFaster, Life = load.Life * arm.PullsFar, Splinters = arm.PullsInto.Length > 0 ? arm.PullsInto : load.Splinters }
        : Laden(Shots.Named(arm.Shoots)!, load);

    // A gun's own balls with something in them; or, where a load is many small ones, those, which do together a little more than its own do.
    static ShotKind Laden(ShotKind gun, ShotKind load) => load.Many > 1
        ? gun with { Name = load.Name, Lands = load.Lands, Many = load.Many, Fan = load.Fan, Harm = gun.Harm * gun.Many * 1.15 / load.Many, Push = gun.Push * 0.45, Life = gun.Life * 0.85, Radius = 2, Pierces = false, Most = 0 }
        : gun with
        {
            Harm = gun.Harm + Math.Max(0, load.Harm - plain.Harm), Life = gun.Life * Math.Max(1, load.Life / plain.Life), Pierces = gun.Pierces || load.Pierces, Most = gun.Pierces ? gun.Most : load.Most,
            Lands = load.Chills > 0 ? load.Lands : gun.Lands, Bursts = load.Burst > 0 ? load.Bursts : gun.Bursts, Chills = Math.Max(gun.Chills, load.Chills),
            Burst = Math.Max(gun.Burst, load.Burst), Burns = load.Burns, BurnsFor = load.BurnsFor, Clouds = load.Clouds,
        };

    /// <summary>What a thing that shoots looses with this in it: the arrow, as the bow sends it, a gun's or a crossbow's own with what the load adds to it; or, for what makes something of its own of whatever is put in it, that.</summary>
    public static ShotKind? Looses(ItemKind held, ushort load) => all.GetValueOrDefault((held.Id, load)) ?? Shots.Named(held.Shoots);
}
