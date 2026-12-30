// The table of blows (engine guide §8.5). Items and creatures name a blow by string; a test checks every name.

namespace Game.Content;

public static class Blows
{
    public static readonly BlowKind[] All =
    [
        new() { Name = "fist", Sound = "swing.light", Lasts = 0.2, Radius = 0.45, Ahead = 0.5, Harm = 3, Push = 60 },
        new() { Name = "pick", Stroke = BlowStroke.Chop, Sound = "swing.light", Lasts = 0.25, Radius = 0.5, Ahead = 0.6, Harm = 6, Push = 80 },
        // A sword: a hit area a tile and a half across, landing a moment into the swing.
        new() { Name = "sword", Sound = "swing.blade", LandsAt = 0.08, Lasts = 0.3, Radius = 0.75, Ahead = 0.7, Harm = 14, Push = 150 },
        // A stone sword: the same swing, heavier.
        new() { Name = "stone-sword", Sound = "swing.blade", LandsAt = 0.08, Lasts = 0.3, Radius = 0.75, Ahead = 0.7, Harm = 20, Push = 170 },
        // A cutlass: lighter than a stone sword and much quicker (decision 0168).
        new() { Name = "cutlass", Sound = "relic.swings", LandsAt = 0.09, Lasts = 0.34, Radius = 1.35, Ahead = 1.25, Harm = 28, Push = 130 },
        // The others there is only one of (decision 0238): each as long as it is seen to be.
        new() { Name = "old-stones-tooth", Sound = "relic.heaves", Lands = "fists.land", Stroke = BlowStroke.Slam, LandsAt = 0.36, Lasts = 0.80, Radius = 1.55, Ahead = 1.6, Harm = 64, Push = 380, Breaks = true },
        new() { Name = "strangers-quill", Sound = "relic.swings", LandsAt = 0.1, Lasts = 0.4, Radius = 1.45, Ahead = 1.4, Harm = 38, Push = 170 },
        new() { Name = "gulper", Sound = "relic.swings", LandsAt = 0.12, Lasts = 0.46, Radius = 1.4, Ahead = 1.3, Harm = 38, Push = 120 },
        new() { Name = "wardens-lamp", Sound = "relic.swings", LandsAt = 0.11, Lasts = 0.42, Radius = 1.5, Ahead = 1.4, Harm = 36, Push = 170 },
        new() { Name = "fifth-ember", Sound = "relic.heaves", LandsAt = 0.13, Lasts = 0.5, Radius = 1.65, Ahead = 1.55, Harm = 56, Push = 220 },
        new() { Name = "geode-heart", Sound = "relic.swings", LandsAt = 0.1, Lasts = 0.4, Radius = 1.4, Ahead = 1.35, Harm = 44, Push = 180 },
        new() { Name = "starfall", Sound = "relic.swings", LandsAt = 0.12, Lasts = 0.46, Radius = 1.65, Ahead = 1.5, Harm = 44, Push = 190 },
        new() { Name = "petalfall", Sound = "relic.swings", LandsAt = 0.09, Lasts = 0.38, Radius = 1.65, Ahead = 1.55, Harm = 40, Push = 90 },
        new() { Name = "honeysting", Sound = "swing.light", Stroke = BlowStroke.Stab, LandsAt = 0.05, Lasts = 0.23, Radius = 0.5, Ahead = 0.6, Reaches = 3.1, Harm = 24, Push = 60 },
        new() { Name = "railcutter", Sound = "relic.heaves", LandsAt = 0.14, Lasts = 0.54, Radius = 1.6, Ahead = 1.5, Harm = 62, Push = 340, Breaks = true },
        new() { Name = "whalebone", Sound = "relic.heaves", LandsAt = 0.14, Lasts = 0.54, Radius = 1.7, Ahead = 1.6, Harm = 54, Push = 230 },
        // A frying pan: slower than a sword; whoever it meets goes a long way, and forgets what they were about to do.
        new() { Name = "pan", Sound = "swing.blade", Lands = "pan.rings", LandsAt = 0.10, Lasts = 0.35, Radius = 0.7, Ahead = 0.65, Harm = 17, Push = 330, Breaks = true },
        // What is made of the metals, copper, bronze, iron and steel (decisions 0196 and 0204): each kind is a way to fight. A sword sweeps all before it; a dagger is quick and close, and twice as deep in a back; a spear reaches past the first to the next; a hammer is slow,
        // and whoever it meets forgets what they were about to do; an axe goes deep, and fells trees (ItemKind.Fells).
        new() { Name = "copper-sword", Sound = "swing.blade", LandsAt = 0.07, Lasts = 0.3, Radius = 0.80, Ahead = 0.75, Harm = 25, Push = 170 },
        new() { Name = "bronze-sword", Sound = "swing.blade", LandsAt = 0.07, Lasts = 0.3, Radius = 0.82, Ahead = 0.75, Harm = 32, Push = 180 },
        new() { Name = "iron-sword", Sound = "swing.blade", LandsAt = 0.07, Lasts = 0.3, Radius = 0.84, Ahead = 0.75, Harm = 40, Push = 190 },
        new() { Name = "steel-sword", Sound = "swing.blade", LandsAt = 0.07, Lasts = 0.3, Radius = 0.86, Ahead = 0.75, Harm = 50, Push = 200 },
        new() { Name = "copper-dagger", Sound = "swing.light", Stroke = BlowStroke.Stab, LandsAt = 0.05, Lasts = 0.2, Radius = 0.42, Ahead = 0.75, Harm = 13, Behind = 2, Push = 60 },
        new() { Name = "bronze-dagger", Sound = "swing.light", Stroke = BlowStroke.Stab, LandsAt = 0.05, Lasts = 0.2, Radius = 0.42, Ahead = 0.75, Harm = 17, Behind = 2, Push = 60 },
        new() { Name = "iron-dagger", Sound = "swing.light", Stroke = BlowStroke.Stab, LandsAt = 0.05, Lasts = 0.2, Radius = 0.42, Ahead = 0.75, Harm = 21, Behind = 2, Push = 60 },
        new() { Name = "steel-dagger", Sound = "swing.light", Stroke = BlowStroke.Stab, LandsAt = 0.05, Lasts = 0.2, Radius = 0.42, Ahead = 0.75, Harm = 27, Behind = 2, Push = 60 },
        new() { Name = "copper-spear", Sound = "swing.light", Stroke = BlowStroke.Thrust, LandsAt = 0.10, Lasts = 0.36, Radius = 0.30, Ahead = 0.5, Reaches = 2.1, Harm = 22, Push = 210 },
        new() { Name = "bronze-spear", Sound = "swing.light", Stroke = BlowStroke.Thrust, LandsAt = 0.10, Lasts = 0.36, Radius = 0.30, Ahead = 0.5, Reaches = 2.2, Harm = 28, Push = 220 },
        new() { Name = "iron-spear", Sound = "swing.light", Stroke = BlowStroke.Thrust, LandsAt = 0.10, Lasts = 0.36, Radius = 0.30, Ahead = 0.5, Reaches = 2.3, Harm = 35, Push = 230 },
        new() { Name = "steel-spear", Sound = "swing.light", Stroke = BlowStroke.Thrust, LandsAt = 0.10, Lasts = 0.36, Radius = 0.30, Ahead = 0.5, Reaches = 2.4, Harm = 44, Push = 240 },
        new() { Name = "copper-hammer", Sound = "swing.blade", Lands = "fists.land", Stroke = BlowStroke.Slam, LandsAt = 0.30, Lasts = 0.62, Radius = 0.95, Ahead = 0.85, Harm = 38, Push = 330, Breaks = true },
        new() { Name = "bronze-hammer", Sound = "swing.blade", Lands = "fists.land", Stroke = BlowStroke.Slam, LandsAt = 0.30, Lasts = 0.62, Radius = 0.98, Ahead = 0.85, Harm = 48, Push = 350, Breaks = true },
        new() { Name = "iron-hammer", Sound = "swing.blade", Lands = "fists.land", Stroke = BlowStroke.Slam, LandsAt = 0.30, Lasts = 0.62, Radius = 1.01, Ahead = 0.85, Harm = 60, Push = 370, Breaks = true },
        new() { Name = "steel-hammer", Sound = "swing.blade", Lands = "fists.land", Stroke = BlowStroke.Slam, LandsAt = 0.30, Lasts = 0.62, Radius = 1.04, Ahead = 0.85, Harm = 75, Push = 390, Breaks = true },
        new() { Name = "copper-axe", Sound = "swing.blade", Stroke = BlowStroke.Chop, LandsAt = 0.04, Lasts = 0.3, Radius = 0.62, Ahead = 0.7, Harm = 29, Push = 150 },
        new() { Name = "bronze-axe", Sound = "swing.blade", Stroke = BlowStroke.Chop, LandsAt = 0.04, Lasts = 0.3, Radius = 0.64, Ahead = 0.7, Harm = 37, Push = 160 },
        new() { Name = "iron-axe", Sound = "swing.blade", Stroke = BlowStroke.Chop, LandsAt = 0.04, Lasts = 0.3, Radius = 0.66, Ahead = 0.7, Harm = 46, Push = 170 },
        new() { Name = "steel-axe", Sound = "swing.blade", Stroke = BlowStroke.Chop, LandsAt = 0.04, Lasts = 0.3, Radius = 0.68, Ahead = 0.7, Harm = 57, Push = 180 },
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
        // Bees (decision 0213): quick, small, and one after another.
        // The raven thieves' (decision 0216): a dart in and a stab, a club that comes down, a cut in passing.
        new() { Name = "rook-stab", Sound = "swing.light", Windup = 0.42, SetFor = 0.22, LeadsTo = 0.8, Runs = 0.28, RunsAt = 215, Past = 0.5, Lasts = 0.26, Radius = 0.45, Ahead = 0.45, Harm = 11, Push = 110 },
        new() { Name = "rook-club", Sound = "swing.blade", Warns = "rook.heaves", Lands = "fists.land", Windup = 0.85, LandsAt = 0.14, Lasts = 0.6, Radius = 1.05, Ahead = 1.05, Harm = 26, Push = 300, Stroke = BlowStroke.Slam },
        new() { Name = "rook-cut", Sound = "swing.blade", Warns = "rook.draws", Windup = 0.48, SetFor = 0.24, LeadsTo = 0.9, Runs = 0.32, RunsAt = 250, Past = 1.0, Lasts = 0.3, Radius = 0.6, Ahead = 0.5, Harm = 17, Push = 170 },
        // A watcher lifts both arms over its hood and brings them down before it, with all it weighs (decision 0239).
        new() { Name = "watcher-slam", Warns = "watcher.heaves", Lands = "watcher.slams", Windup = 0.78, LandsAt = 0.10, Lasts = 0.62, Radius = 1.1, Ahead = 0.95, Harm = 21, Push = 270, Stroke = BlowStroke.Slam },
        new() { Name = "sting", Sound = "bees.sting", Windup = 0.10, LandsAt = 0.02, Lasts = 0.14, Radius = 0.5, Ahead = 0.2, Harm = 5, Push = 20 },
        // The queen of the petal slimes (decision 0158): a long leap, and a wide place that it is felt in.
        new() { Name = "queen-slam", Sound = "slime.leaps", Lands = "slime.slams", Windup = 0.62, Leaps = 0.66, LandsAt = 0.02, Lasts = 0.8, Radius = 1.75, Round = true, Harm = 24, Push = 300 },
        new() { Name = "swallow", Sound = "slime.leaps", Lands = "slime.gulps", Windup = 0.30, Leaps = 0.34, LandsAt = 0, Lasts = 0.7, Leads = 0.85, Radius = 0.5, Round = true, Swallows = true, Harm = 5 },
        new() { Name = "blast", Warns = "ember.hisses", Lands = "ember.bursts", Windup = 1.15, Lasts = 0.2, Radius = 2.1, Round = true, Ends = true, Harm = 26, Push = 300 },
    ];

    static readonly Dictionary<string, BlowKind> byName = All.ToDictionary(k => k.Name);

    public static BlowKind? Named(string name) => byName.GetValueOrDefault(name);
}
