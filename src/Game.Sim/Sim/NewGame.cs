// A new game: the world of a seed, the player standing in its start room with what they start out carrying.
// The window starts one of these; so does the scripted test of the first playable.

using Engine;
using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Game.Sim;

public static class NewGame
{
    public static GameSession Start(int seed)
    {
        var plan = new Plan(seed);
        // The world's tiles come from the plan's own generators. The session's chance is a generator apart,
        // so that what happens in play never changes what the world is.
        var session = new GameSession(new World(seed), new Mulberry32(Hash.Mix(seed, 2)),
            (plan.Start.X + 0.5) * World.TS, (plan.Start.Y + 0.5) * World.TS, plan);
        session.Player.Hotbar.Add(Items.WoodPick, 1);
        session.Player.Hotbar.Add(Items.Torch, 8);
        session.Player.Hotbar.Add(Items.WoodSword, 1);
        session.Player.Hotbar.Add(Items.WoodBow, 1);
        return session;
    }
}
