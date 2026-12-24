// The tavern of the Sleepy Mole, in Amberhollow (decision 0141; the owner, 24 December 2026: "Tavern, Tavernkeeper, guests and regulars. Actual lively NPCs that come and go, stay random time from 1-4 days! Can chat, some want to trade, some can be paid
// to follow you and help you in battle for a few days!").

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Tavern(GameSession session)
{
    const int TS = World.TS;

    readonly GameSession s = session;

    /// <summary>All of it, once somebody has been there; nothing before.</summary>
    public TavernState? State { get; private set; }

    /// <summary>True while the player is in the hollow; and while they are near enough to see any of it.</summary>
    public bool Here { get; private set; }
    public bool Near { get; private set; }

    /// <summary>All the hours since midnight of the world's first day; and the hour of this day.</summary>
    public double Hours => Calendar.HoursAt(s.Clock + (State?.Slept ?? 0));
    public double Hour => Hours - Math.Floor(Hours / 24) * 24;

    /// <summary>Which day it is, the first being 1.</summary>
    public int DayNo => (int)Math.Floor(Hours / 24) + 1;

    /// <summary>One tick, after everybody has moved.</summary>
    public void Step(in PlayerInput input, double dt)
    {
        if (State == null && s.TickNo % 10 == 0) Look();
        if (State is not { } st) return;
        double px = s.Player.Body.X - st.X * TS, py = s.Player.Body.Y - st.Y * TS;
        Here = px > -2 * TS && py > -2 * TS && px < (AmberhollowPlan.Wide + 2) * TS && py < (AmberhollowPlan.High + 2) * TS;
        Near = px > -26 * TS && py > -18 * TS && px < (AmberhollowPlan.Wide + 26) * TS && py < (AmberhollowPlan.High + 18) * TS;
    }

    // Whether the player has come to it: there is one in a world, found by the maple in its court.
    void Look()
    {
        int px = Num.FloorToInt(s.Player.Body.X / TS), py = Num.FloorToInt(s.Player.Body.Y / TS), cx = Num.FloorDiv(px, Chunk.Size), cy = Num.FloorDiv(py, Chunk.Size);
        for (int j = -4; j <= 4; j++)
            for (int i = -4; i <= 4; i++)
            {
                if (s.Census.Count(cx + i, cy + j, Tiles.TavernMaple) == 0 || s.World.GetChunk(cx + i, cy + j) is not { } chunk) continue;
                int at = Array.IndexOf(chunk.Tiles(TileLayer.Object), Tiles.TavernMaple), x = chunk.TileX + at % Chunk.Size - AmberhollowPlan.Tree.X, y = chunk.TileY + at / Chunk.Size - AmberhollowPlan.Tree.Y;
                if (px < x - 26 || py < y - 18 || px >= x + AmberhollowPlan.Wide + 26 || py >= y + AmberhollowPlan.High + 18) continue;
                State = new TavernState { X = x, Y = y };
                return;
            }
    }

    /// <summary>Puts back what a save says of it.</summary>
    public void Resume(TavernState? state) => State = state;

    /// <summary>All of it that decides what comes next, mixed into a hash; nothing while nobody has been there.</summary>
    internal ulong Mixed(ulong h)
    {
        if (State is not { } st) return h;
        h = Hashing.Mix(h, ((ulong)(uint)st.X << 32) | (uint)st.Y);
        return Hashing.Mix(h, st.Slept);
    }
}
