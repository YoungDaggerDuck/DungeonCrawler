// The blows of the spiders, the hare with antlers and the small cloud (decisions 0268 and 0269; Blows.cs is the hub).

namespace Game.Content;

public static partial class Blows
{
    static BlowKind[] Webs() =>
    [
        // Its forelegs go up; then it is on you.
        new() { Name = "spider-bite", Warns = "spider.rears", Sound = "spider.leaps", Lands = "spider.bites", Windup = 0.40, Leaps = 0.20, LandsAt = 0.02, Lasts = 0.28, SetFor = 0.1, Leads = 0.2, LeadsTo = 0.8, Radius = 0.46, Ahead = 0.3, Harm = 11, Push = 110 },
        new() { Name = "weaver-bite", Warns = "weaver.rears", Sound = "spider.leaps", Lands = "spider.bites", Windup = 0.52, Leaps = 0.16, LandsAt = 0.02, Lasts = 0.35, SetFor = 0.12, Leads = 0.2, LeadsTo = 0.7, Radius = 0.58, Ahead = 0.4, Harm = 22, Push = 170, Ails = Ailment.Poisoned, AilsFor = 3 },
        // Her hind part goes up, and there is a web where she stood. It harms nobody.
        new() { Name = "weaver-spins", Warns = "weaver.winds", Sound = "weaver.spins", Windup = 0.70, LandsAt = 0.0, Lasts = 0.30, SetFor = 0.7, Radius = 0, Harm = 0, Clouds = "web" },
        // It sets its feet, and slides: over water, or over ground.
        new() { Name = "skate", Warns = "skater.sets", Sound = "skater.slides", Lands = "skater.bumps", Windup = 0.46, Runs = 0.62, RunsAt = 232, Past = 2.2, Lasts = 0.30, SetFor = 0.16, Leads = 0.2, LeadsTo = 0.9, Radius = 0.46, Ahead = 0.4, Harm = 12, Push = 180 },
        new() { Name = "petal-bite", Warns = "petal.rears", Sound = "spider.leaps", Lands = "spider.bites", Windup = 0.34, Leaps = 0.15, LandsAt = 0.02, Lasts = 0.25, SetFor = 0.1, Leads = 0.2, LeadsTo = 0.7, Radius = 0.42, Ahead = 0.3, Harm = 8, Push = 60, Ails = Ailment.Poisoned, AilsFor = 2.5 },
        // Both hind feet, in the chest.
        new() { Name = "hare-kick", Warns = "hare.crouches", Sound = "hare.leaps", Lands = "hare.kicks", Windup = 0.34, Leaps = 0.22, LandsAt = 0.02, Lasts = 0.06, SetFor = 0.1, Leads = 0.3, LeadsTo = 0.9, Radius = 0.50, Ahead = 0.35, Harm = 16, Push = 320 },
        // It goes dark; there is a ring on the ground that fills; and then what was coming comes. Whoever has moved on is not there.
        new() { Name = "cloud-bolt", Warns = "drizzle.darkens", Sound = "drizzle.strikes", Windup = 1.25, LandsAt = 0.0, Lasts = 0.55, SetFor = 0.46, Above = true, Radius = 0.78, Harm = 27, Push = 120 },
    ];
}
