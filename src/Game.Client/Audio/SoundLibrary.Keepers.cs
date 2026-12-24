// The sounds of the keepers' house (SoundLibrary.cs is the hub; decision 0126): bronze turning on stone, a room waking, sand running away, water sinking, and the flower in the floor opening.

using Engine;
using Engine.Audio;
using static Engine.Audio.Gestures;

namespace Game.Audio;

public static partial class SoundLibrary
{
    static IEnumerable<SoundDef> Keepers() =>
    [
        new("glass.turns", 3, GlassTurns, Stray: 0.4, Most: 2, What: "the mirror turning: a short grind of stone, and bronze ringing"),
        new("room.wakes", 1, RoomWakes, Most: 1, What: "a room waking: a wide soft chord going up"),
        new("sand.runs", 1, SandRuns, Most: 1, What: "sand running away through a grate, for a long time, and thinning out"),
        new("water.sinks", 1, WaterSinks, Most: 1, What: "water let go: a rush, and gurgling that sinks"),
        new("flower.opens", 1, FlowerOpens, Most: 1, What: "eight blades of stone drawing aside, and bells"),
    ];

    static Tape GlassTurns(Mulberry32 h)
    {
        var t = new Tape(1.2);
        Drag(t, 0, 0.42, 190, 0.6, h);
        Glass(t, 0.30, 587.3, 0.7, 0.5, h);
        Glass(t, 0.34, 880, 0.6, 0.3, h);
        return t.Peak(-14);
    }

    static Tape RoomWakes(Mulberry32 h)
    {
        var t = new Tape(3.6);
        double[] up = [293.7, 440, 587.3, 740, 880, 1174.7];
        for (int i = 0; i < up.Length; i++) Glass(t, i * 0.13, up[i], 1.5, 0.45 - 0.03 * i, h);
        Swish(t, 0, 1.4, 400, 2400, 0.12, h);
        return t.Peak(-13);
    }

    static Tape SandRuns(Mulberry32 h)
    {
        var t = new Tape(4.4);
        for (int i = 0; i < 9; i++) Swish(t, i * 0.45, 0.8, 2600 - 80 * i, 3400 - 120 * i, 0.5 * (1 - i / 10.0), h);
        Grains(t, 0, 4.2, 380, 2200, 7000, 0.14, h);
        return t.Peak(-17);
    }

    static Tape WaterSinks(Mulberry32 h)
    {
        var t = new Tape(4.4);
        Burst(t, 0, 0.35, 200, 2400, 0.7, h);
        Swish(t, 0.1, 3.4, 1500, 420, 0.45, h);
        for (int i = 0; i < 34; i++)
        {
            double u = i / 33.0;
            Knock(t, 0.3 + u * 3.7 + h.Between(0.0, 0.08), (360 - 170 * u) * h.Between(0.8, 1.35), 0.035, 0.34 * (1 - 0.6 * u), (1, 1, 1), (1.9, 0.3, 0.5));
        }
        return t.Peak(-14);
    }

    static Tape FlowerOpens(Mulberry32 h)
    {
        var t = new Tape(4.4);
        Drag(t, 0, 1.4, 110, 0.7, h);
        double[] up = [293.7, 370, 440, 587.3, 740, 880, 1174.7, 1480];
        for (int i = 0; i < up.Length; i++) Glass(t, 0.7 + i * 0.21, up[i], 1.8, 0.42, h);
        return t.Peak(-12);
    }
}
