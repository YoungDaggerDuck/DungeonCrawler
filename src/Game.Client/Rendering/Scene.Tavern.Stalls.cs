// The two stalls in the yard of the tavern (Scene.Tavern.cs is the hub): bare, or with what somebody who trades has laid out there. Whose things lie on them is the session's (Sim/Tavern/Tavern.Stalls.cs); here they are laid there a third at a time from the west,
// and taken away the other way round, while whoever they belong to stands behind them.

using Game.Art;
using Game.Content;
using Game.Sim;

namespace Game.Rendering;

public sealed partial class Scene
{
    // What is seen to lie on a stall: whose it is, how many thirds of it, when the next is laid there or taken away, and since when the last is on its way down to it (or, taken up, on its way off it); and when the stall was last seen.
    struct Laid
    {
        public Folk Whose;
        public int Thirds;
        public double Next, Since, Seen;
        public bool Lifts;
    }

    // How long it takes them to lay out a third; how long that is on its way down to the table, and from how high, in pixels: it is set down, and does not only come to be there.
    const double LaysFor = 0.42, SetsFor = 0.22;
    const int SetsFrom = 13;

    void AddStalls(GameSession session, double glass)
    {
        TavernArt own = TavernOf;
        for (int k = 0; k < TavernPlaces.Stalls.Length; k++)
        {
            (int x, int y) = TavernPlaces.Stalls[k];
            Put(own.Stalls[k], x, y, y, 1 - glass, k);
            Lamp(x, y - 10, 4.6, 0.5 * glass, JarLight);
            ref Laid table = ref tavern.Tables[k];
            Folk now = session.Tavern.Keeps(k);
            // Whoever only comes by finds it as it is.
            if (Math.Abs(placeNow - table.Seen) > 0.5) table = new Laid { Whose = now, Thirds = now == Folk.None ? 0 : TavernArt.Thirds };
            table.Seen = placeNow;
            if (placeNow >= table.Next)
            {
                bool takes = table.Whose != now && table.Thirds > 0, lays = !takes && now != Folk.None && (table.Whose != now || table.Thirds < TavernArt.Thirds);
                if (takes) table.Thirds--;
                else if (lays) (table.Whose, table.Thirds) = (now, table.Thirds + 1);
                if (takes || lays)
                {
                    (table.Next, table.Since, table.Lifts) = (placeNow + LaysFor, placeNow, takes);
                    Said.Add((Cues.CupSet, placeLeft + x, placeTop + y, lays ? 0.5 : 0.25, 0.8 + 0.1 * table.Thirds));
                }
            }
            double way = Math.Clamp((placeNow - table.Since) / SetsFor, 0, 1);
            int lifted = table.Lifts ? (int)(SetsFrom * way * way) : (int)(SetsFrom * (1 - way * way));
            // Taken up, a third is still to be seen on its way.
            int shown = table.Lifts && way < 1 ? table.Thirds + 1 : table.Thirds;
            for (int third = 0; third < shown; third++) Put(own.WaresOf(table.Whose, third), x, y - (third == shown - 1 && way < 1 ? lifted : 0), y + 0.1, 0, k);
        }
    }
}
