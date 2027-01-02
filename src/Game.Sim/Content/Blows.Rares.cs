// The blows of what only one kind of creature leaves (decision 0284; Blows.cs is the hub): a club of old bones, a brute's maul, half an oar, a captain's foil, a spider's tooth, and an axe for going aboard with.

namespace Game.Content;

public static partial class Blows
{
    static BlowKind[] OfTheRares() =>
    [
        new() { Name = "rattle-club", Sound = "swing.blade", Lands = "fists.land", Stroke = BlowStroke.Slam, LandsAt = 0.20, Lasts = 0.50, Radius = 0.85, Ahead = 0.85, Harm = 35, Push = 190 },
        new() { Name = "brutes-maul", Sound = "swing.blade", Lands = "stumper.slams", Stroke = BlowStroke.Slam, LandsAt = 0.34, Lasts = 0.78, Radius = 1.25, Ahead = 0.95, Harm = 122, Push = 300, Breaks = true, Floors = 1.3 },
        new() { Name = "goblin-oar", Sound = "swing.blade", Lands = "fists.land", Stroke = BlowStroke.Chop, LandsAt = 0.08, Lasts = 0.38, Radius = 0.98, Ahead = 0.8, Harm = 62, Push = 540 },
        new() { Name = "captains-foil", Sound = "swing.light", Stroke = BlowStroke.Stab, LandsAt = 0.05, Lasts = 0.34, Radius = 0.30, Ahead = 0.5, Reaches = 1.6, Harm = 24, Push = 20 },
        new() { Name = "fang-dagger", Sound = "swing.light", Stroke = BlowStroke.Stab, LandsAt = 0.05, Lasts = 0.2, Radius = 0.42, Ahead = 0.75, Harm = 14, Behind = 2, Push = 60, Venom = 3 },
        new() { Name = "boarding-axe", Sound = "swing.blade", Lands = "fists.land", Stroke = BlowStroke.Chop, LandsAt = 0.05, Lasts = 0.32, Radius = 0.72, Ahead = 0.75, Harm = 82, Push = 180, Cleaves = true },
    ];
}
