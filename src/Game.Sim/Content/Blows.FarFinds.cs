// The blows of what lies in the far lands' chests (decision 0283; Blows.cs is the hub): a club out of the bog, slow and heavy; a lash of light, as long as four tiles and narrow; and two knitting needles, with the yarn still on them.

namespace Game.Content;

public static partial class Blows
{
    static BlowKind[] FarFinds() =>
    [
        new() { Name = "bog-club", Sound = "swing.blade", Lands = "stumper.slams", Stroke = BlowStroke.Slam, LandsAt = 0.24, Lasts = 0.60, Radius = 1.0, Ahead = 0.95, Harm = 104, Push = 360, Breaks = true },
        new() { Name = "light-lash", Sound = "lash.cracks", Stroke = BlowStroke.Lash, LandsAt = 0.08, Lasts = 0.34, Radius = 0.34, Ahead = 0.6, Reaches = 3.9, Harm = 58, Push = 70 },
        new() { Name = "yarn-stab", Sound = "swing.light", Stroke = BlowStroke.Stab, LandsAt = 0.04, Lasts = 0.15, Radius = 0.44, Ahead = 0.8, Harm = 23, Push = 20, Binds = 0.9 },
    ];
}
