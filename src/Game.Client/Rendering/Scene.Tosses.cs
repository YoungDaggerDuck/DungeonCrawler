// What goes between the player and the chests nearby by itself (decision 0208; Scene.cs is the hub; Game.Sim's Chests.Nearby.cs says what and where): out of their hands into a chest whose lid goes up for it, or out of a chest to whoever makes something of it, one thing after another, each in an arc. In the simulation it is there already; this is only seen.

using Engine;
using Engine.Graphics;
using Game.Sim;

namespace Game.Rendering;

public sealed partial class Scene
{
    // How high over a straight line one flies at its middle, and how high it leaves a hand and comes into a chest, in art pixels.
    const double TossHigh = 20, HandHigh = 15, MouthHigh = 11;

    readonly List<(Toss Is, double Since)> tosses = [];

    void AttachTosses(GameSession session) =>
        session.Chests.Tossed += toss => tosses.Add((toss, session.Clock + (Chests.TossWaits + Chests.TossApart * Math.Min(toss.Nth, Chests.TossMost)) * GameSession.Tick));

    void AddTosses(GameSession session, double between)
    {
        double clock = session.Clock + (between - 1) * GameSession.Tick;
        for (int i = tosses.Count - 1; i >= 0; i--)
        {
            (Toss toss, double since) = tosses[i];
            double t = (clock - since) / (Chests.TossTakes * GameSession.Tick);
            if (t >= 1 || t < -4)
            {
                tosses.RemoveAt(i);
                continue;
            }
            if (t < 0) continue;
            PixelCanvas picture = art.Item(toss.Item);
            // (In front of the chest and of the player both, all the way.)
            Movers.Add(new Mover
            {
                Picture = picture, OriginX = picture.Width / 2, OriginY = picture.Height, X = Num.Lerp(toss.FromX, toss.ToX, t), Y = Num.Lerp(toss.FromY, toss.ToY, t),
                H = Num.Lerp(toss.Back ? MouthHigh : HandHigh, toss.Back ? HandHigh : MouthHigh, t) + 4 * TossHigh * t * (1 - t), Depth = Math.Max(toss.FromY, toss.ToY) + 2, Order = 5, Id = 2_000_000 + i, ShadowWidth = 5,
            });
        }
    }
}
