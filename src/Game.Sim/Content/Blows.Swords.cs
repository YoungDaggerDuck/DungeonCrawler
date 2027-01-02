// The swords' blows (decision 0244; the owner, 30 December 2026: "For swing go with arc. Some swords can have that three hit combo!"). Every sword strikes from the right and then from the left, for as long as one goes on; and seven of those there is only one of have a third stroke that is their own: all the way round, a step in and
// one straight line, or over the head and down on the ground. It is the hardest of the three, and with it, or with every second cut of a sword that has none, comes what that sword does beside (Feat.cs).
// A line for each: how far it reaches, in art pixels from the middle of whoever strikes, for just so far is its arc seen to go; in how many ticks a cut lands, and in how many the next may follow; the harm of a cut, how hard it pushes, how heavy the sword is, and its sound; and the last stroke, if it has one of its own, with its harm.
// A blade hits each as it gets to them (decision 0246): how it goes is worked out here from those numbers (BladeWay.cs). Blows.cs is the hub.

namespace Game.Content;

public static partial class Blows
{
    static BlowKind[] Swords() =>
    [
        .. Row("sword", 28, 5, 18, 9, 130),
        .. Row("stone-sword", 29, 6, 19, 14, 150),
        .. Row("copper-sword", 30, 5, 17, 16, 150),
        .. Row("bronze-sword", 31, 5, 17, 21, 160),
        .. Row("iron-sword", 32, 5, 17, 26, 170),
        .. Row("steel-sword", 33, 5, 17, 33, 180),
        // Those there is only one of (decision 0238).
        .. Row("cutlass", 42, 7, 21, 28, 130, 0.1, "relic.swings"),
        .. Row("old-stones-tooth", 46, 10, 26, 46, 300, 0.6, "relic.heaves", BlowStroke.Smash, 92, heavy: true),
        .. Row("strangers-quill", 41, 6, 19, 32, 160, 0, "relic.swings", BlowStroke.Round, 48),
        .. Row("gulper", 40, 7, 22, 35, 120, 0.1, "relic.swings"),
        .. Row("wardens-lamp", 40, 6, 19, 33, 170, 0, "relic.swings"),
        .. Row("last-ember", 41, 7, 24, 42, 200, 0.3, "relic.heaves", BlowStroke.Smash, 80),
        .. Row("geode-heart", 41, 7, 22, 38, 170, 0.2, "relic.swings"),
        .. Row("starfall", 41, 7, 23, 38, 180, 0.2, "relic.swings", BlowStroke.Round, 56),
        .. Row("petalfall", 41, 5, 17, 28, 90, 0, "relic.swings", BlowStroke.Lunge, 50),
        .. Row("honeysting", 40, 4, 14, 20, 70, 0, "relic.swings"),
        .. Row("railcutter", 43, 10, 26, 48, 290, 0.6, "relic.heaves", BlowStroke.Smash, 96, heavy: true),
        .. Row("whalebone", 48, 7, 24, 43, 210, 0.2, "relic.heaves", BlowStroke.Round, 64),
    ];

    // A net goes as a sword does, in a wider and slower arc (decision 0270), this way and then that.
    static IEnumerable<BlowKind> Nets() => ((BlowKind[])[.. Row("net", 35, 7, 27, 0, 0, sound: "net.swishes"), .. Row("silk-net", 44, 6, 21, 0, 0, sound: "net.swishes")]).Select(static b => b with { Nets = true });

    const double Ticks = 60, Tile = 16;

    static BlowKind[] Row(string name, double reach, double lands, double lasts, double harm, double push, double heft = 0, string sound = "swing.blade", BlowStroke? own = null, double deep = 0, bool heavy = false)
    {
        // It sets off a tick before a cut lands, comes round from behind them to the other side, and is quick at first.
        double goes = Math.Max(3, lands - 1), slower = Math.Round(3 * heft);
        var first = new BlowKind
        {
            Name = name, Sound = sound, Stroke = BlowStroke.Cut, Sweeps = reach / Tile, LandsAt = lands / Ticks, Lasts = lasts / Ticks, Harm = harm, Push = push, Heft = heft, Then = name + "-back",
            Blade = new BladeWay(goes, 5 + slower, -120, 88, 0.35),
        };
        BlowKind back = first with { Name = name + "-back", Stroke = BlowStroke.Back, InRow = 1, RowOf = name, Then = own == null ? "" : name + "-last" };
        if (own is not { } stroke) return [first, back];
        BlowKind last = first with { Name = name + "-last", Stroke = stroke, Sweeps = 0, InRow = 2, RowOf = name, Then = "", Harm = deep, Breaks = heavy };
        return
        [
            first, back,
            stroke switch
            {
                // Down on the ground before them: hard, on what is there alone, and on all of it at once.
                BlowStroke.Smash => last with { Blade = null, LandsAt = (lands + 6) / Ticks, Lasts = (lasts + 17) / Ticks, Radius = 1.15, Ahead = (reach - 10) / Tile, Push = push * 1.4, Lands = "fists.land" },
                // A step in, and as far as an arm, a blade and that step go.
                BlowStroke.Lunge => last with
                {
                    LandsAt = (lands + 2) / Ticks, Lasts = (lasts + 12) / Ticks, Radius = 0.6, Ahead = 0.6, Reaches = (reach + 26) / Tile, Steps = 175, Push = push * 1.2, Blade = new BladeWay(goes + 2, 4, 0, 1, 0.35),
                },
                // All the way round.
                _ => last with { Round = true, LandsAt = (lands + 4) / Ticks, Lasts = (lasts + 15) / Ticks, Radius = reach / Tile, Blade = new BladeWay(goes + 2, 10 + slower, -140, 232, 0.25) },
            },
        ];
    }
}
