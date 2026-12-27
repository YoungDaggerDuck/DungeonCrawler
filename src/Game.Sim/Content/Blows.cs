// The table of blows (engine guide §8.5). Items and creatures name a blow by string; a test checks every name.

namespace Game.Content;

public static class Blows
{
    public static readonly BlowKind[] All =
    [
        new() { Name = "fist", Sound = "swing.light", Lasts = 0.2, Radius = 0.45, Ahead = 0.5, Harm = 3, Push = 60 },
        new() { Name = "pick", Sound = "swing.light", Lasts = 0.25, Radius = 0.5, Ahead = 0.6, Harm = 6, Push = 80 },
        // A sword: a hit area a tile and a half across, landing a moment into the swing.
        new() { Name = "sword", Sound = "swing.blade", LandsAt = 0.08, Lasts = 0.3, Radius = 0.75, Ahead = 0.7, Harm = 14, Push = 150 },
        // A stone sword: the same swing, heavier.
        new() { Name = "stone-sword", Sound = "swing.blade", LandsAt = 0.08, Lasts = 0.3, Radius = 0.75, Ahead = 0.7, Harm = 20, Push = 170 },
        // A cutlass: lighter than a stone sword and much quicker (decision 0168).
        new() { Name = "cutlass", Sound = "swing.blade", LandsAt = 0.05, Lasts = 0.24, Radius = 0.78, Ahead = 0.7, Harm = 17, Push = 130 },
        // A frying pan: slower than a sword, and whoever it meets goes a long way.
        new() { Name = "pan", Sound = "swing.blade", Lands = "pan.rings", LandsAt = 0.10, Lasts = 0.35, Radius = 0.7, Ahead = 0.65, Harm = 17, Push = 330 },
        // Those who can be hired at the tavern (decision 0148): Signe's sword, Dagny's pick, and both of Ulf's fists brought down on the ground, felt all round where they land.
        new() { Name = "guard-sword", Sound = "swing.blade", Radius = 0.8, Ahead = 0.75, Harm = 15, Push = 170 },
        new() { Name = "miner-pick", Sound = "swing.light", Radius = 0.7, Ahead = 0.7, Harm = 13, Push = 130 },
        new() { Name = "big-fists", Sound = "swing.light", Lands = "fists.land", Radius = 1.15, Ahead = 0.8, Harm = 19, Push = 330 },
        // The model's example creature: it winds up for 0.35 s, the blow lasts 0.35 s and lands 0.05 s in,
        // its reach is a circle of radius 0.6 tile, 0.3 tile in front, and it lunges.
        new() { Name = "bite", Sound = "bite", Windup = 0.35, LandsAt = 0.05, Lasts = 0.35, Radius = 0.6, Ahead = 0.3, Harm = 12, Push = 150, Lunge = 110 },
        // The slimes' (decision 0114). A leap onto where the player stood, felt all round where it comes down; a small one's;
        // the puddle's, which takes the player in; and the ember's, a long swelling and then a blast it does not outlive.
        new() { Name = "slam", Sound = "slime.leaps", Lands = "slime.slams", Windup = 0.42, Leaps = 0.48, LandsAt = 0.02, Lasts = 0.6, Radius = 0.95, Round = true, Harm = 12, Push = 190 },
        new() { Name = "small-slam", Sound = "slime.leaps", Lands = "slime.slams", Windup = 0.32, Leaps = 0.36, LandsAt = 0.02, Lasts = 0.45, Radius = 0.55, Round = true, Harm = 6, Push = 120 },
        // The queen of the petal slimes (decision 0158): a long leap, and a wide place that it is felt in.
        new() { Name = "queen-slam", Sound = "slime.leaps", Lands = "slime.slams", Windup = 0.62, Leaps = 0.66, LandsAt = 0.02, Lasts = 0.8, Radius = 1.75, Round = true, Harm = 24, Push = 300 },
        new() { Name = "swallow", Sound = "slime.leaps", Lands = "slime.gulps", Windup = 0.30, Leaps = 0.34, LandsAt = 0, Lasts = 0.7, Leads = 0.85, Radius = 0.5, Round = true, Swallows = true, Harm = 5 },
        new() { Name = "blast", Warns = "ember.hisses", Lands = "ember.bursts", Windup = 1.15, Lasts = 0.2, Radius = 2.1, Round = true, Ends = true, Harm = 26, Push = 300 },
    ];

    static readonly Dictionary<string, BlowKind> byName = All.ToDictionary(k => k.Name);

    public static BlowKind? Named(string name) => byName.GetValueOrDefault(name);
}
