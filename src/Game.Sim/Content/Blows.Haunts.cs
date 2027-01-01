// The blows of wraiths, ghosts and dragons of stone (decision 0274; Blows.cs is the hub). Each says beforehand what it will be: sleeves that go up, a scythe drawn back with a glint on it, wings that open, a breath that is drawn, a spade over a shoulder, a ring on the floor.

namespace Game.Content;

public static partial class Blows
{
    static BlowKind[] Haunts() =>
    [
        // Behind somebody already: it only has to bring its sleeves down. What one has is the time it takes to fill again, and this.
        new() { Name = "wraith-rises", Sound = "wraith.sweeps", Warns = "wraith.gathers", Windup = 0.40, SetFor = 0.18, Leads = 0.3, LandsAt = 0.08, Lasts = 0.50, Radius = 0.90, Ahead = 0.80, Harm = 28, Push = 210, Lunge = 90, Ails = Ailment.Slowed, AilsFor = 1.0 },
        new() { Name = "wraith-sweep", Sound = "wraith.sweeps", Warns = "wraith.gathers", Windup = 0.50, SetFor = 0.20, Leads = 0.5, Presses = 0.9, LandsAt = 0.08, Lasts = 0.50, Radius = 0.86, Ahead = 0.85, Harm = 24, Push = 200, Lunge = 120, Ails = Ailment.Slowed, AilsFor = 1.0 },
        // It comes at one, and through one, both sleeves before it (decision 0275).
        new() { Name = "wraith-rushes", Sound = "wraith.rushes", Warns = "wraith.gathers", Windup = 0.48, SetFor = 0.18, LeadsTo = 0.9, Runs = 0.52, RunsAt = 200, Past = 1.9, Through = true, Lasts = 0.26, Radius = 0.56, Ahead = 0.25, Harm = 24, Push = 90, Ails = Ailment.Slowed, AilsFor = 0.8 },
        new() { Name = "flame-rises", Sound = "coldfire.flares", Warns = "coldfire.gathers", Windup = 0.42, SetFor = 0.18, LandsAt = 0.06, Lasts = 0.46, Radius = 1.50, Round = true, Harm = 26, Push = 200, Ails = Ailment.Slowed, AilsFor = 1.4 },
        new() { Name = "flame-flares", Sound = "coldfire.flares", Warns = "coldfire.gathers", Windup = 0.54, SetFor = 0.20, Presses = 0.8, LandsAt = 0.06, Lasts = 0.48, Radius = 1.60, Round = true, Harm = 26, Push = 220, Ails = Ailment.Slowed, AilsFor = 1.4 },
        new() { Name = "moth-strikes", Sound = "moth.beats", Warns = "moth.opens", Windup = 0.38, SetFor = 0.18, Leads = 0.3, LandsAt = 0.07, Lasts = 0.46, Radius = 0.90, Ahead = 0.75, Harm = 29, Push = 190, Lunge = 100 },
        new() { Name = "moth-opens", Sound = "moth.beats", Warns = "moth.opens", Windup = 0.70, LandsAt = 0.02, Lasts = 0.55, Radius = 0.1, Ahead = 0, Harm = 0, Clouds = "moth-dust" },
        new() { Name = "moth-rushes", Sound = "moth.rushes", Warns = "moth.opens", Windup = 0.44, SetFor = 0.17, LeadsTo = 0.9, Runs = 0.50, RunsAt = 205, Past = 1.8, Through = true, Lasts = 0.24, Radius = 0.54, Ahead = 0.2, Harm = 27, Push = 140 },
        // He mows: round before him, as far as a pole and a blade go.
        // What his blade takes of somebody is his (decision 0275).
        new() { Name = "scythe", Sound = "scythe.sweeps", Warns = "scythe.lifts", Windup = 0.68, SetFor = 0.26, Leads = 0.5, Presses = 0.9, LandsAt = 0.10, Lasts = 0.54, Radius = 1.30, Ahead = 0.90, Harm = 34, Push = 210, Lunge = 130, Glints = true, Drains = 0.9 },
        new() { Name = "scythe-rises", Sound = "scythe.sweeps", Warns = "scythe.lifts", Windup = 0.52, SetFor = 0.22, Leads = 0.3, LandsAt = 0.10, Lasts = 0.54, Radius = 1.30, Ahead = 0.85, Harm = 34, Push = 210, Lunge = 100, Glints = true, Drains = 0.9 },
        // And he need not come near for it: he holds out a hand.
        new() { Name = "reaps", Sound = "gleaner.takes", Warns = "gleaner.reaps", Windup = 0.72, SetFor = 0.1, Lasts = 0.34, Radius = 4.4, Round = true, Harm = 3, Reaps = 2.7, Throws = 0.16, Stretches = 5.4, ReapsEvery = 0.26, Draws = 24, Drains = 1.6 },
        // Out of the floor all round it, as it comes up out of it.
        new() { Name = "frost-bursts", Sound = "ice.bursts", Warns = "wraith.gathers", Windup = 0.46, SetFor = 0.16, LandsAt = 0.05, Lasts = 0.50, Radius = 1.55, Round = true, Harm = 30, Push = 190, Ails = Ailment.Slowed, AilsFor = 1.6 },

        // Through one, and on.
        new() { Name = "ghost-rush", Sound = "ghost.rushes", Warns = "ghost.gasps", Windup = 0.56, SetFor = 0.20, LeadsTo = 0.8, Runs = 0.60, RunsAt = 165, Past = 2.4, Through = true, Lasts = 0.30, Radius = 0.50, Ahead = 0.1, Harm = 14, Push = 50, Ails = Ailment.Slowed, AilsFor = 1.6 },
        new() { Name = "candle", Sound = "candle.flares", Warns = "sleeper.starts", Windup = 0.44, SetFor = 0.18, Leads = 0.5, Presses = 0.5, LandsAt = 0.08, Lasts = 0.46, Radius = 0.66, Ahead = 0.90, Harm = 15, Push = 180, Lunge = 120, Ails = Ailment.Burns, AilsFor = 1.6 },
        // All round her, as far as it is heard. Rock keeps it out.
        new() { Name = "wail", Sound = "lady.wails", Warns = "lady.draws", Windup = 0.92, SetFor = 0.2, LandsAt = 0.16, Lasts = 1.0, Radius = 2.9, Round = true, Harm = 17, Push = 170, Ails = Ailment.Slowed, AilsFor = 2.4 },
        new() { Name = "spade", Sound = "swing.blade", Warns = "spade.lifts", Lands = "spade.lands", Windup = 0.62, SetFor = 0.24, Leads = 0.5, Presses = 0.5, LandsAt = 0.09, Lasts = 0.56, Radius = 0.80, Ahead = 1.05, Harm = 22, Push = 230, Lunge = 120 },
        new() { Name = "spade-digs", Sound = "spade.digs", Warns = "digger.grunts", Windup = 0.70, SetFor = 0.16, Leads = 0.5, LandsAt = 0.08, Lasts = 0.72, Radius = 0.1, Ahead = 0.4, Harm = 0, Drives = Feat.BoneHands },
        new() { Name = "tag", Sound = "little.runs", Warns = "little.hushes", Lands = "", Windup = 0.36, SetFor = 0.14, LeadsTo = 0.9, Runs = 0.34, RunsAt = 170, Past = 0.5, Lasts = 0.22, Radius = 0.42, Ahead = 0.2, Harm = 4, Push = 110 },

        // With all it weighs, to where one stood as it left the ground; and from right over one.
        new() { Name = "gargoyle-leaps", Sound = "gargoyle.flaps", Warns = "gargoyle.grinds", Lands = "gargoyle.slams", Windup = 0.62, Leaps = 0.44, LandsAt = 0.01, Lasts = 0.85, SetFor = 0.18, Leads = 0.35, Radius = 1.05, Ahead = 0.25, Harm = 25, Push = 270 },
        new() { Name = "gargoyle-drops", Sound = "gargoyle.flaps", Warns = "gargoyle.flaps", Lands = "gargoyle.slams", Windup = 1.45, Leaps = 0.20, Hovers = 118, SetFor = 0.34, LandsAt = 0.01, Lasts = 0.95, Radius = 1.20, Ahead = 0, Harm = 28, Push = 290, Round = true },
        new() { Name = "gargoyle-opens", Sound = "gargoyle.opens", Radius = 1.35, Round = true, Harm = 12, Push = 240 },
    ];
}
