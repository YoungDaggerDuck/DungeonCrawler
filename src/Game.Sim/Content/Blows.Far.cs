// The blows of those who live in the far lands (milestone 30; Blows.cs is the hub).

namespace Game.Content;

public static partial class Blows
{
    static BlowKind[] Far() =>
    [
        new() { Name = "bat-chill", Sound = "bat.darts", Warns = "bat.squeaks", Windup = 0.34, SetFor = 0.16, LeadsTo = 0.9, Runs = 0.42, RunsAt = 205, Past = 1.6, Lasts = 0.18, Radius = 0.36, Ahead = 0.1, Harm = 15, Push = 60, Ails = Ailment.Slowed, AilsFor = 1.6 },
        new() { Name = "bat-sickens", Sound = "bat.darts", Warns = "bat.squeaks", Windup = 0.34, SetFor = 0.16, LeadsTo = 0.9, Runs = 0.42, RunsAt = 205, Past = 1.6, Lasts = 0.18, Radius = 0.36, Ahead = 0.1, Harm = 11, Push = 60, Ails = Ailment.Poisoned, AilsFor = 2.5 },
        new() { Name = "goblin-ice", Sound = "swing.light", Warns = "goblin.snarls", Windup = 0.44, SetFor = 0.20, LeadsTo = 0.8, Runs = 0.27, RunsAt = 210, Past = 0.5, Lasts = 0.32, Radius = 0.52, Ahead = 0.5, Harm = 27, Push = 130, Ails = Ailment.Slowed, AilsFor = 1.4 },
        new() { Name = "goblin-spear", Sound = "swing.light", Warns = "goblin.snarls", Windup = 0.46, SetFor = 0.18, Leads = 0.5, Presses = 0.6, LandsAt = 0.06, Lasts = 0.40, Radius = 0.42, Ahead = 0.9, Reaches = 2.3, Harm = 24, Push = 190, Lunge = 130 },
    ];
}
