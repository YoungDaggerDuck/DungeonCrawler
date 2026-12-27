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
        // A frying pan: slower than a sword; whoever it meets goes a long way, and forgets what they were about to do.
        new() { Name = "pan", Sound = "swing.blade", Lands = "pan.rings", LandsAt = 0.10, Lasts = 0.35, Radius = 0.7, Ahead = 0.65, Harm = 17, Push = 330, Breaks = true },
        // Those who can be hired at the tavern (decision 0148): Signe's sword, Dagny's pick, and both of Ulf's fists brought down on the ground, felt all round where they land.
        new() { Name = "guard-sword", Sound = "swing.blade", Radius = 0.8, Ahead = 0.75, Harm = 15, Push = 170 },
        new() { Name = "miner-pick", Sound = "swing.light", Radius = 0.7, Ahead = 0.7, Harm = 13, Push = 130 },
        new() { Name = "big-fists", Sound = "swing.light", Lands = "fists.land", Radius = 1.15, Ahead = 0.8, Harm = 19, Push = 330, Breaks = true },
        // The backs' (decisions 0170 and 0171). A bite is a short run: it rears up, throws itself at whoever it is after from wherever it stands, and snaps at the first it meets; missed, it is past them. The Cinderways' small ones leave a flame or two where they have darted.
        new() { Name = "bite", Sound = "bite", Windup = 0.50, SetFor = 0.26, LeadsTo = 0.95, Runs = 0.42, RunsAt = 195, Past = 0.9, Lasts = 0.42, Radius = 0.55, Ahead = 0.35, Harm = 10, Push = 150 },
        new() { Name = "nip", Sound = "bite", Windup = 0.38, SetFor = 0.21, LeadsTo = 0.95, Runs = 0.36, RunsAt = 225, Past = 1.1, Lasts = 0.24, Radius = 0.45, Ahead = 0.3, Harm = 7, Push = 90 },
        new() { Name = "ember-nip", Sound = "bite", Windup = 0.38, SetFor = 0.21, LeadsTo = 0.95, Runs = 0.36, RunsAt = 225, Past = 1.1, Lasts = 0.24, Radius = 0.45, Ahead = 0.3, Harm = 8, Push = 90, Burns = true, BurnsFor = 1.3 },
        // The heavy rush of one of stone, slower and not as far, and what it does as it bursts out of its shell, which is felt all round.
        new() { Name = "maul", Sound = "bite", Windup = 0.65, SetFor = 0.30, LeadsTo = 0.6, Runs = 0.32, RunsAt = 165, Past = 0.4, Lasts = 0.5, Radius = 0.8, Ahead = 0.35, Harm = 18, Push = 210 },
        new() { Name = "shell-burst", Sound = "back.opens", Radius = 1.35, Round = true, Harm = 9, Push = 300 },
        new() { Name = "slag-burst", Sound = "back.opens", Radius = 1.35, Round = true, Harm = 12, Push = 300, Burns = true, BurnsFor = 2.2 },
        // And a horned one's run.
        new() { Name = "ram", Sound = "back.charges", Warns = "back.snorts", Lands = "back.crashes", Windup = 0.8, SetFor = 0.32, LeadsTo = 1, Runs = 0.72, RunsAt = 178, Lasts = 1.0, Radius = 0.6, Ahead = 0.4, Harm = 20, Push = 330 },
        new() { Name = "scorch-ram", Sound = "back.charges", Warns = "back.snorts", Lands = "back.crashes", Windup = 0.75, SetFor = 0.30, LeadsTo = 1, Runs = 0.76, RunsAt = 184, Lasts = 1.0, Radius = 0.6, Ahead = 0.4, Harm = 22, Push = 330, Burns = true },
        // The slimes' (decision 0114). A leap onto where the player stood, felt all round where it comes down; a small one's;
        // the puddle's, which takes the player in; and the ember's, a long swelling and then a blast it does not outlive.
        new() { Name = "slam", Sound = "slime.leaps", Lands = "slime.slams", Windup = 0.42, Leaps = 0.48, LeadsTo = 0.8, LandsAt = 0.02, Lasts = 0.6, Radius = 0.95, Round = true, Harm = 12, Push = 190 },
        new() { Name = "small-slam", Sound = "slime.leaps", Lands = "slime.slams", Windup = 0.32, Leaps = 0.36, LeadsTo = 0.8, LandsAt = 0.02, Lasts = 0.45, Radius = 0.55, Round = true, Harm = 6, Push = 120 },
        // The queen of the petal slimes (decision 0158): a long leap, and a wide place that it is felt in.
        new() { Name = "queen-slam", Sound = "slime.leaps", Lands = "slime.slams", Windup = 0.62, Leaps = 0.66, LandsAt = 0.02, Lasts = 0.8, Radius = 1.75, Round = true, Harm = 24, Push = 300 },
        new() { Name = "swallow", Sound = "slime.leaps", Lands = "slime.gulps", Windup = 0.30, Leaps = 0.34, LandsAt = 0, Lasts = 0.7, Leads = 0.85, Radius = 0.5, Round = true, Swallows = true, Harm = 5 },
        new() { Name = "blast", Warns = "ember.hisses", Lands = "ember.bursts", Windup = 1.15, Lasts = 0.2, Radius = 2.1, Round = true, Ends = true, Harm = 26, Push = 300 },
    ];

    static readonly Dictionary<string, BlowKind> byName = All.ToDictionary(k => k.Name);

    public static BlowKind? Named(string name) => byName.GetValueOrDefault(name);
}
