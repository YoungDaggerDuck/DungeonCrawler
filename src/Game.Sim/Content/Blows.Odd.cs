// The blows of the rest of the dead and of the living pots (decision 0265; Blows.cs is the hub). Each says beforehand where it comes down: fists that go up over a head, a trident drawn back, an eye that shuts, a pot that leans back.

namespace Game.Content;

public static partial class Blows
{
    static BlowKind[] Graves() =>
    [
        // It throws itself at one, both fists over its head: to where one stood as it left the ground.
        new() { Name = "shroud-fists", Sound = "shroud.leaps", Warns = "shroud.gathers", Lands = "fists.land", Windup = 0.50, Leaps = 0.26, LandsAt = 0.01, Lasts = 0.72, SetFor = 0.16, Leads = 0.2, Radius = 0.70, Ahead = 0.45, Harm = 18, Push = 210 },
        new() { Name = "trident-stab", Sound = "swing.light", Warns = "drowned.draws", Windup = 0.44, SetFor = 0.18, Leads = 0.5, Presses = 0.4, LandsAt = 0.06, Lasts = 0.42, Radius = 0.42, Ahead = 0.9, Reaches = 1.9, Harm = 15, Push = 190, Lunge = 120 },
        new() { Name = "dead-pick", Sound = "swing.blade", Warns = "miner.heaves", Lands = "fists.land", Windup = 0.55, SetFor = 0.22, Leads = 0.55, Presses = 0.5, LandsAt = 0.09, Lasts = 0.52, Radius = 0.82, Ahead = 1.0, Harm = 24, Push = 230, Lunge = 130, Glints = true },
        new() { Name = "keeper-swing", Sound = "keeper.swings", Warns = "keeper.lifts", Windup = 0.78, SetFor = 0.28, Leads = 0.4, LandsAt = 0.12, Lasts = 0.66, Radius = 1.05, Ahead = 1.15, Harm = 22, Push = 260, Ails = Ailment.Burns, AilsFor = 2 },
        // Straight through, and far past. Whoever steps aside with rock behind them has it on the floor before them.
        new() { Name = "peeper-swoop", Sound = "peeper.swoops", Warns = "peeper.squints", Lands = "peeper.bumps", Windup = 0.55, SetFor = 0.20, LeadsTo = 0.8, Runs = 0.95, RunsAt = 210, Past = 4.2, Stuns = 1.5, Lasts = 0.25, Radius = 0.42, Ahead = 0.15, Harm = 15, Push = 150 },

        new() { Name = "pot-butt", Sound = "pot.runs", Warns = "pot.rattles", Lands = "pot.knocks", Windup = 0.36, SetFor = 0.16, LeadsTo = 0.8, Runs = 0.30, RunsAt = 200, Past = 0.5, Stuns = 0.9, Lasts = 0.34, Radius = 0.44, Ahead = 0.35, Harm = 9, Push = 160 },
        new() { Name = "pot-swipe", Sound = "swing.light", Warns = "pot.rattles", Windup = 0.42, SetFor = 0.14, Leads = 0.4, Presses = 0.5, LandsAt = 0.07, Lasts = 0.40, Radius = 0.95, Ahead = 0.75, Harm = 10, Push = 170 },
        new() { Name = "pot-topple", Sound = "pot.runs", Warns = "pot.rattles", Lands = "pot.knocks", Windup = 0.60, SetFor = 0.2, Leads = 0.5, Presses = 0.3, LandsAt = 0.12, Lasts = 0.66, Radius = 0.80, Ahead = 1.05, Harm = 13, Push = 200 },
        new() { Name = "crab-pinch", Sound = "crab.snaps", Warns = "crab.clicks", Windup = 0.42, SetFor = 0.18, LeadsTo = 0.6, Runs = 0.24, RunsAt = 190, Past = 0.3, Lasts = 0.4, Radius = 0.48, Ahead = 0.6, Harm = 11, Push = 40, Ails = Ailment.Slowed, AilsFor = 1.2 },

        // The living plants' (decision 0266). The snapper's head goes out on its vine and bites; a stoolie swells, and lets go; a stumper brings its branches down, and its roots come up.
        new() { Name = "snap", Sound = "snapper.shoots", Warns = "snapper.draws", Lands = "snapper.bites", Windup = 0.42, SetFor = 0.15, LeadsTo = 0.7, Runs = 0.27, RunsAt = 188, Past = 0.45, Lasts = 0.34, Radius = 0.44, Ahead = 0.15, Harm = 20, Push = 60, Ails = Ailment.Slowed, AilsFor = 0.9 },
        new() { Name = "puff", Warns = "stoolie.swells", Windup = 1.15, LandsAt = 0.01, Lasts = 0.5, Radius = 0.1, Ahead = 0, Harm = 0, Clouds = "spores" },
        new() { Name = "stump-slam", Sound = "swing.blade", Warns = "stumper.heaves", Lands = "stumper.slams", Windup = 0.55, SetFor = 0.18, Leads = 0.55, Presses = 0.3, LandsAt = 0.08, Lasts = 0.55, Radius = 0.62, Ahead = 0.75, Harm = 22, Push = 210, Drives = Feat.StumpRoots },
        // And what somebody makes of one of its branches.
        new() { Name = "branch", Sound = "swing.blade", Lands = "stumper.slams", LandsAt = 0.12, Lasts = 0.5, Radius = 0.85, Ahead = 0.8, Harm = 30, Push = 260, Breaks = true },
    ];
}
