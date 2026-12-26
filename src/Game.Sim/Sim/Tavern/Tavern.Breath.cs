// What is heard at the tavern with nobody doing anything (Tavern.cs is the hub): the great hearth and the fire in the yard, the Captain's bell as the sun goes down, once it hangs there, and crickets of an evening for whoever is out there. All by the clock, so that nothing of it is kept and nothing draws on anybody's chance. What
// people say is the client's (decision 0143).

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Tavern
{
    // How often each is heard anew, in seconds; from how far off, in tiles; and how far from the hollow there are crickets still.
    const double FiresEvery = 2.6, CricketsEvery = 0.9, Hears = 13;
    const int CricketsWithin = 8;

    /// <summary>At what hour the bell of the Captain's ship is rung, once it hangs over the bar (decision 0156): as the sun goes down.</summary>
    public const double BellRings = 19;

    /// <summary>For how long it has been swinging since it was last struck, in seconds; −1 while it hangs still.</summary>
    public double BellFor => s.Errands["birger"].Past("bell") && (Calendar.PlayedAt(Hours) - Calendar.PlayedAt(Math.Floor(Hours / 24) * 24 + BellRings)) is >= 0 and < 6 and var since ? since : -1;

    void Breathe(TavernState st, double dt)
    {
        if (BellFor is >= 0 and var struck && struck < dt) s.Sounds.At(Cues.BellRung, st.X * TS + 484, st.Y * TS + 96);
        double px = s.Player.Body.X - st.X * TS, py = s.Player.Body.Y - st.Y * TS;
        Comes(FiresEvery, 0.4, dt, Cues.FireCrackles, st, (AmberhollowPlan.Hearth.X + 0.5) * TS, AmberhollowPlan.Hearth.Y * TS);
        Comes(FiresEvery, 1.7, dt, Cues.FireCrackles, st, (AmberhollowPlan.Fire.X + 0.5) * TS, AmberhollowPlan.Fire.Y * TS);
        if (!Within(st, CricketsWithin) || Calendar.Dusk(Hour) < 0.5 || AmberhollowPlan.Rows[Math.Clamp((int)(py / TS), 0, AmberhollowPlan.High - 1)][Math.Clamp((int)(px / TS), 0, AmberhollowPlan.Wide - 1)] == 'x') return;
        int turn = (int)(s.Clock / CricketsEvery);
        if (Hash.Below(turn, 0, 0xC41C, 5) == 0) return;
        Comes(CricketsEvery, 0, dt, Cues.CricketsSing, st, px + Hash.Below(turn, 1, 0xC41C, 200) - 100, py + Hash.Below(turn, 2, 0xC41C, 140) - 70);
    }

    // A sound that comes round every so often by the clock, from a pixel of the hollow, for whoever is near enough.
    void Comes(double every, double first, double dt, string cue, TavernState st, double x, double y)
    {
        double now = (s.Clock - first + every) % every;
        if (now >= dt) return;
        double dx = s.Player.Body.X - st.X * TS - x, dy = s.Player.Body.Y - st.Y * TS - y;
        if (dx * dx + dy * dy < Hears * TS * Hears * TS) s.Sounds.At(cue, st.X * TS + x, st.Y * TS + y);
    }
}
