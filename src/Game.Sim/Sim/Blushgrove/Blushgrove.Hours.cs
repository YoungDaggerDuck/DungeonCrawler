// The hours of the Blushgrove (Blushgrove.cs is the hub): an afternoon, and an evening. The first afternoon lasts until somebody has been there for some minutes, or takes a flame from the old man's fire, or sits down on the cushion under the old cherry and
// lets it go by. The evening then stays, for there are lanterns to light, until the old cherry is awake. From then on day and evening come and go of themselves, and of an evening the lanterns light themselves, one after the other.

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Blushgrove
{
    /// <summary>How long a day lasts, and an evening once the old cherry is awake; how long the dusk takes to fall or to lift, and how long while somebody sits and lets it: in seconds.</summary>
    public const double DayLasts = 420, DuskTakes = 34, DuskWhileSitting = 7;

    /// <summary>How long one has sat before the day begins to go.</summary>
    public const double RestsFor = 1.3;

    // How often, in ticks, one lantern lights itself or goes out, once they do so.
    const int LanternBeat = 14;

    void Hours(GroveState st, double dt)
    {
        if (Here) st.DayFor += dt;
        if (st.DayFor >= DayLasts && (!st.Evening || Awake(st))) Turn(st);
        if (st.Sits == 2 && st.OutFor < 0 && st.SitsFor < RestsFor && st.SitsFor + dt >= RestsFor) Turn(st);
        double takes = st.Sits == 2 ? DuskWhileSitting : DuskTakes;
        st.Dusk = Math.Clamp(st.Dusk + (st.Evening ? dt : -dt) / takes, 0, 1);
        if (!Awake(st) || st.WakesFor < PartyAfter || s.TickNo % LanternBeat != 0) return;
        // They light themselves, and go out in the morning: those of stone, then what hangs and what floats.
        bool burns = st.Evening ? st.Dusk > 0.35 : st.Dusk > 0.5;
        for (int k = 0; k < BlushgrovePlan.Lanterns.Length; k++)
        {
            if (Burns(st, k) == burns) continue;
            Set(st, BlushgrovePlan.Lanterns[k], burns ? Tiles.GroveLanternLit : Tiles.GroveLantern);
            if (!burns) return;
            (double x, double y) = Foot(st, BlushgrovePlan.Lanterns[k]);
            Tell(GroveMoment.LanternLit, x, y, k);
            return;
        }
        for (int k = 0; k < BlushgrovePlan.Poles.Length; k++)
            if (Object(st, BlushgrovePlan.Poles[k]) == Tiles.GrovePoleLit != burns)
            {
                Set(st, BlushgrovePlan.Poles[k], burns ? Tiles.GrovePoleLit : Tiles.GrovePole);
                return;
            }
        (st.Papers, st.Boats) = (burns, burns);
    }

    // Day to evening, or evening to day.
    void Turn(GroveState st)
    {
        (st.Evening, st.DayFor) = (!st.Evening, 0);
        Tell(st.Evening ? GroveMoment.EveningFalls : GroveMoment.DayComes, s.Player.Body.X, s.Player.Body.Y);
    }
}
