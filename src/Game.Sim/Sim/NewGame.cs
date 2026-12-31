// A new game: the world of a seed, the player standing in its start room with what they start out carrying.
// The window starts one of these; so does the scripted test of the first playable. What is put away is kept
// by the keeper given: in memory if none is (a world that is never saved), in region files for one that is
// (Game.Saves).

using Engine;
using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Game.Sim;

public static class NewGame
{
    /// <summary>
    /// A new game of a seed, by the game's tables or, for a test, tables of its own; its luck stirred if a stir is
    /// given (decision 0064: a new world begun from the title), exact if not.
    /// </summary>
    public static GameSession Start(int seed, IChunkKeeper? keeper = null, WorldTables? tables = null, uint? stir = null)
    {
        var plan = new Plan(seed, tables);
        // The world's tiles come from the plan's own generators. The session's chance is a generator apart,
        // so that what happens in play never changes what the world is; a stir moves only that.
        uint chance = unchecked((uint)Hash.Mix(seed, Parts.Session));
        if (stir is { } s) chance = Luck.Stirred(chance, s);
        var session = new GameSession(new World(seed), new Mulberry32(chance),
            (plan.Start.X + 0.5) * World.TS, (plan.Start.Y + 0.5) * World.TS, plan, keeper);
        // The world round the start is there before the first tick, however many chunks that is.
        session.Generation.EnsureAround(session.Player.Body.X, session.Player.Body.Y);
        session.Player.Bag.Add(Items.WoodPick, 1);
        session.Player.Bag.Add(Items.Torch, 8);
        session.Player.Bag.Add(Items.WoodSword, 1);
        session.Player.Bag.Add(Items.WoodBow, 1);
        session.Player.Bag.Add(Items.Arrow, 40);
        return session;
    }
}
