// The blows of the small bats and of the dead (decision 0256; Blows.cs is the hub). A bat's is a dart through whoever it is after; the slate bat's a fall from under the roof; the dead lift what they have over their heads first, and one sees it coming.

namespace Game.Content;

public static partial class Blows
{
    static BlowKind[] Caves() =>
    [
        new() { Name = "bat-bite", Sound = "bat.darts", Warns = "bat.squeaks", Windup = 0.34, SetFor = 0.16, LeadsTo = 0.9, Runs = 0.42, RunsAt = 205, Past = 1.6, Lasts = 0.18, Radius = 0.36, Ahead = 0.1, Harm = 6, Push = 60 },
        new() { Name = "bat-burn", Sound = "bat.darts", Warns = "bat.squeaks", Windup = 0.34, SetFor = 0.16, LeadsTo = 0.9, Runs = 0.42, RunsAt = 205, Past = 1.6, Lasts = 0.18, Radius = 0.36, Ahead = 0.1, Harm = 6, Push = 60, Ails = Ailment.Burns, AilsFor = 2 },
        new() { Name = "bat-drop", Sound = "bat.darts", Warns = "bat.squeaks", Lands = "bat.drops", Windup = 0.95, Leaps = 0.22, Hovers = 150, SetFor = 0.22, LandsAt = 0.01, Lasts = 0.95, Radius = 0.62, Round = true, Harm = 13, Push = 140 },
        new() { Name = "bone-cut", Sound = "swing.blade", Warns = "bones.creak", Windup = 0.52, LandsAt = 0.08, Lasts = 0.42, Radius = 0.72, Ahead = 0.85, Harm = 11, Push = 140, Lunge = 90 },
        new() { Name = "bone-pick", Sound = "swing.blade", Warns = "bones.creak", Lands = "fists.land", Windup = 0.64, LandsAt = 0.10, Lasts = 0.52, Radius = 0.66, Ahead = 1.0, Harm = 14, Push = 170, Lunge = 80 },
        new() { Name = "bone-axe", Sound = "swing.blade", Warns = "bones.creak", Lands = "fists.land", Windup = 0.70, LandsAt = 0.10, Lasts = 0.85, Radius = 0.80, Ahead = 0.9, Harm = 18, Push = 240, Lunge = 70 },
    ];
}
