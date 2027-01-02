// The goblins' blows (decision 0257; Blows.cs is the hub): a dart in and a hack, a maul with both hands, a cut in passing, a pick that comes down, a claw that holds on for a moment.

namespace Game.Content;

public static partial class Blows
{
    static BlowKind[] Goblins() =>
    [
        new() { Name = "goblin-hack", Sound = "swing.light", Warns = "goblin.snarls", Windup = 0.40, SetFor = 0.20, LeadsTo = 0.8, Runs = 0.27, RunsAt = 205, Past = 0.5, Lasts = 0.30, Radius = 0.5, Ahead = 0.5, Harm = 17, Push = 110 },
        new() { Name = "goblin-maul", Sound = "swing.blade", Warns = "goblin.heaves", Lands = "fists.land", Windup = 0.88, SetFor = 0.34, Leads = 0.4, Presses = 0.35, LandsAt = 0.12, Lasts = 0.68, Radius = 1.05, Ahead = 1.05, Harm = 36, Push = 300, Stroke = BlowStroke.Slam, Glints = true },
        new() { Name = "goblin-cleave", Sound = "swing.blade", Warns = "goblin.snarls", Windup = 0.62, SetFor = 0.32, LeadsTo = 0.6, Runs = 0.34, RunsAt = 245, Past = 0.8, Lasts = 0.34, Radius = 0.62, Ahead = 0.55, Harm = 27, Glints = true, Push = 190 },
        // The chief's other two (decision 0263): a leap to where somebody stands, and what comes of it all round; and round and round with the blade held out.
        new() { Name = "chief-leap", Sound = "swing.blade", Warns = "goblin.heaves", Lands = "fists.land", Windup = 0.60, Leaps = 0.58, SetFor = 0.10, Leads = 0.1, LeadsTo = 0.7, LandsAt = 0.01, Lasts = 0.55, Radius = 1.4, Round = true, Harm = 33, Push = 320 },
        new() { Name = "chief-whirl", Sound = "swing.blade", Warns = "goblin.snarls", Windup = 0.70, SetFor = 0.15, Spins = 2.1, SpinsAt = 92, SpinsEvery = 0.20, Steers = 2.6, Lasts = 0.15, Radius = 1.2, Round = true, Harm = 19, Push = 210 },
        new() { Name = "goblin-pick", Sound = "swing.blade", Warns = "goblin.snarls", Lands = "fists.land", Windup = 0.46, SetFor = 0.15, Leads = 0.6, Presses = 0.5, LandsAt = 0.08, Lasts = 0.42, Radius = 0.66, Ahead = 0.95, Harm = 23, Push = 150, Lunge = 140 },
        new() { Name = "goblin-pinch", Sound = "swing.light", Warns = "goblin.snarls", Windup = 0.42, SetFor = 0.20, LeadsTo = 0.8, Runs = 0.26, RunsAt = 200, Past = 0.4, Lasts = 0.34, Radius = 0.5, Ahead = 0.55, Harm = 17, Push = 40, Ails = Ailment.Slowed, AilsFor = 1.4 },
    ];
}
