// The session: one world being played (engine guide §8.2). It makes every system, each a class given the
// session, and they reach each other through it. It steps in fixed ticks (§7), and the order of a tick is
// written out in Step, top to bottom: reading that method tells the order of everything.
//
// The simulation never asks about the window, the camera or the zoom, and never reads a key: the client
// writes the player's intents into Input, and tests do the same. Chance comes from the one random source the
// session is given, so the same world, the same seed and the same intents play out the same every time.

using Engine;
using Game.Gen;
using Game.Worlds;

namespace Game.Sim;

public sealed class GameSession
{
    /// <summary>The length of a tick, in seconds. Every number in the content is in seconds, so this is the one constant.</summary>
    public const double Tick = 1.0 / 60;

    public World World { get; }

    /// <summary>The one source of chance in the simulation.</summary>
    public Mulberry32 Random { get; }

    /// <summary>Seconds the simulation has run. Animation reads it.</summary>
    public double Clock { get; private set; }

    /// <summary>How many ticks there have been.</summary>
    public long TickNo { get; private set; }

    public Generation Generation { get; }
    public Keeping Keeping { get; }
    public Player Player { get; }
    public Fighting Fighting { get; }
    public Mobs Mobs { get; }
    public Flight Flight { get; }
    public Digging Digging { get; }
    public Building Building { get; }
    public Drops Drops { get; }

    /// <summary>The player's intents for the next step. The client's controls write them; so do tests.</summary>
    public PlayerInput Input;

    /// <summary>Raised for everything that could be heard. Nothing listens yet.</summary>
    public event Action<SoundEvent>? Sounded;

    /// <summary>
    /// A session in a world, with the player standing at a place given in art pixels, where they wake after
    /// dying. With a plan, the world is made from it as the player comes near; without one, the world is as it
    /// was handed in. What is far from the player is put away into the keeper, and brought back from it; with
    /// none given, it is kept in memory (KeptAside). A new game then makes the world round the player
    /// (NewGame); a loaded one puts back what was saved (Game.Saves).
    /// </summary>
    public GameSession(World world, Mulberry32 random, double startX, double startY, Plan? plan = null, IChunkKeeper? keeper = null)
    {
        World = world;
        Random = random;
        Player = new Player(this, startX, startY);
        Fighting = new Fighting(this);
        Mobs = new Mobs(this);
        Flight = new Flight(this);
        Digging = new Digging(this);
        Building = new Building(this);
        Drops = new Drops(this);
        Keeping = new Keeping(this, keeper ?? new KeptAside());
        Generation = new Generation(this, plan);
    }

    public void Sound(string name, double x, double y) => Sounded?.Invoke(new SoundEvent(name, x, y));

    /// <summary>One tick.</summary>
    public void Step(double dt = Tick)
    {
        Clock += dt;
        TickNo++;

        Generation.Step();   // the world is there before anything happens in it
        Keeping.Step();      // and what is far from the player is put away
        Fighting.Gather();   // what can be hit this tick, and where
        Player.Step(Input, dt);
        Mobs.Step(dt);
        Flight.Step(dt);
        Digging.Step(dt);
        Drops.Step(dt);

        Input = Input.Seen(); // a press is acted on once
    }

    /// <summary>
    /// Puts back the clock and the count of ticks, for a session loaded from a save. The rest of what a save
    /// holds goes back through each system (Game.Saves).
    /// </summary>
    public void Resume(double clock, long tickNo) => (Clock, TickNo) = (clock, tickNo);

    /// <summary>
    /// A number that is the same for two sessions exactly when everything that decides what happens next is
    /// the same: the world and what is put away, the player and what they carry, the creatures, the shots and
    /// the drops, the struck tiles, the numbers given out, the random source and the clock. Tests compare
    /// runs by it: played twice, or played straight through against saved, loaded and played on.
    /// </summary>
    public ulong Hash()
    {
        ulong h = World.Hash();
        h = Hashing.Mix(h, Keeping.Keeper.Hash());
        h = Hashing.Player(h, Player.Keep(), Player.Wake);
        foreach (Mob mob in Mobs.All) h = Hashing.Mob(h, mob);
        foreach (Shot shot in Flight.All) h = Hashing.Shot(h, shot);
        foreach (Drop drop in Drops.All) h = Hashing.Drop(h, drop);
        h = Hashing.Mix(h, Digging.Hash());
        h = Hashing.Mix(h, ((ulong)(uint)Mobs.NextId << 32) | (uint)Drops.NextId);
        h = Hashing.Mix(h, (ulong)(uint)Flight.NextId);
        h = Hashing.Mix(h, Random.State);
        h = Hashing.Mix(h, Clock);
        return Hashing.Mix(h, (ulong)TickNo);
    }
}
