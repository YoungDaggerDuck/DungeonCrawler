// The one blow among the arms for every way of fighting that is no shot (decision 0285; Blows.cs is the hub): a walking stick's.

namespace Game.Content;

public static partial class Blows
{
    static BlowKind[] OfTheArsenal() =>
    [
        new() { Name = "walking-stick", Sound = "swing.light", Lands = "fists.land", Stroke = BlowStroke.Chop, LandsAt = 0.05, Lasts = 0.32, Radius = 0.66, Ahead = 0.75, Harm = 13, Push = 170 },
    ];
}
