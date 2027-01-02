// The blows of what is made for iron and steel and is no weapon first (decisions 0285 and 0286; Blows.cs is the hub): a walking stick's, and that of a hammer for ore.

namespace Game.Content;

public static partial class Blows
{
    static BlowKind[] OfTheArsenal() =>
    [
        new() { Name = "walking-stick", Sound = "swing.light", Lands = "fists.land", Stroke = BlowStroke.Chop, LandsAt = 0.05, Lasts = 0.32, Radius = 0.66, Ahead = 0.75, Harm = 13, Push = 170 },
        new() { Name = "ore-hammer", Sound = "swing.blade", Lands = "fists.land", Stroke = BlowStroke.Slam, LandsAt = 0.30, Lasts = 0.62, Radius = 0.95, Ahead = 0.85, Harm = 36, Push = 330, Breaks = true },
    ];
}
