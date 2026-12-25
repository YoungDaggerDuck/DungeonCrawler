// What is heard in the Blushgrove with nobody doing anything (Blushgrove.cs is the hub): the brook falling into its pool, bamboo that fills, tips over and knocks, the old man's fire, and crickets of an evening. Each comes round by the session's clock alone, so nothing of it is kept, and it draws no
// chance: where a cricket sits is its turn's number's.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Blushgrove
{
    /// <summary>The bamboo by the pond tips over every so often, the first time so long after the world began, and knocks so long after that.</summary>
    public const double BambooEvery = 5.2, BambooFrom = 1.6, BambooKnocks = 1.11;

    // How often the fall, the fire and the crickets are heard anew; and from how far off, in tiles.
    const double FallEvery = 2.1, FireEvery = 2.6, CricketsEvery = 0.9, Hears = 14;

    void Breathe(GroveState st, double dt)
    {
        Comes(BambooEvery, BambooFrom + BambooKnocks, dt, Cues.BambooKnocks, st, BlushgrovePlan.Bamboo);
        Comes(FallEvery, 0, dt, Cues.FallRushes, st, BlushgrovePlan.Fall);
        Comes(FireEvery, 0.7, dt, Cues.FireCrackles, st, (BlushgrovePlan.Hearth.X * TS + TS / 2, BlushgrovePlan.Hearth.Y * TS));
        if (!Here || st.Dusk < 0.5) return;
        int turn = (int)(s.Clock / CricketsEvery);
        if (Hash.Below(turn, 0, 0xC41C, 5) == 0) return;
        Comes(CricketsEvery, 0, dt, Cues.CricketsSing, st, ((int)(s.Player.Body.X - st.X * TS) + Hash.Below(turn, 1, 0xC41C, 200) - 100, (int)(s.Player.Body.Y - st.Y * TS) + Hash.Below(turn, 2, 0xC41C, 140) - 70));
    }

    // A sound that comes round every so often by the clock, from a pixel of the place, for whoever is near enough.
    void Comes(double every, double first, double dt, string cue, GroveState st, (int X, int Y) at)
    {
        double now = (s.Clock - first + every) % every;
        if (now >= dt) return;
        (double x, double y) = Pixel(st, at);
        if (Away(s.Player.Body.X, s.Player.Body.Y, x, y) < Hears * TS) s.Sounds.At(cue, x, y);
    }
}
