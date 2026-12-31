// The goblins' blows (decision 0257; Blows.cs is the hub): a dart in and a hack, a maul with both hands, a cut in passing, a pick that comes down, a claw that holds on for a moment.

namespace Game.Content;

public static partial class Blows
{
    static BlowKind[] Goblins() =>
    [
        new() { Name = "goblin-hack", Sound = "swing.light", Warns = "goblin.snarls", Windup = 0.40, SetFor = 0.20, LeadsTo = 0.8, Runs = 0.27, RunsAt = 205, Past = 0.5, Lasts = 0.30, Radius = 0.5, Ahead = 0.5, Harm = 9, Push = 110 },
        new() { Name = "goblin-maul", Sound = "swing.blade", Warns = "goblin.heaves", Lands = "fists.land", Windup = 0.88, SetFor = 0.34, Leads = 0.4, Presses = 0.35, LandsAt = 0.12, Lasts = 0.68, Radius = 1.05, Ahead = 1.05, Harm = 25, Push = 300, Stroke = BlowStroke.Slam },
        new() { Name = "goblin-cleave", Sound = "swing.blade", Warns = "goblin.snarls", Windup = 0.50, SetFor = 0.24, LeadsTo = 0.9, Runs = 0.30, RunsAt = 235, Past = 0.8, Lasts = 0.36, Radius = 0.62, Ahead = 0.55, Harm = 18, Push = 190 },
        new() { Name = "goblin-pick", Sound = "swing.blade", Warns = "goblin.snarls", Lands = "fists.land", Windup = 0.46, SetFor = 0.15, Leads = 0.6, Presses = 0.5, LandsAt = 0.08, Lasts = 0.42, Radius = 0.66, Ahead = 0.95, Harm = 14, Push = 150, Lunge = 140 },
        new() { Name = "goblin-pinch", Sound = "swing.light", Warns = "goblin.snarls", Windup = 0.42, SetFor = 0.20, LeadsTo = 0.8, Runs = 0.26, RunsAt = 200, Past = 0.4, Lasts = 0.34, Radius = 0.5, Ahead = 0.55, Harm = 9, Push = 40, Ails = Ailment.Slowed, AilsFor = 1.4 },
    ];
}
