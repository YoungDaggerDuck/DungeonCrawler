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
    /// A session in a world, with the player standing at a place given in art pixels. With a plan, the world
    /// is made from it as the player comes near; without one, the world is as it was handed in.
    /// </summary>
    public GameSession(World world, Mulberry32 random, double startX, double startY, Plan? plan = null)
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
        Generation = new Generation(this, plan);
        Generation.EnsureAround(startX, startY);
    }

    public void Sound(string name, double x, double y) => Sounded?.Invoke(new SoundEvent(name, x, y));

    /// <summary>One tick.</summary>
    public void Step(double dt = Tick)
    {
        Clock += dt;
        TickNo++;

        Generation.Step();   // the world is there before anything happens in it
        Fighting.Gather();   // what can be hit this tick, and where
        Player.Step(Input, dt);
        Mobs.Step(dt);
        Flight.Step(dt);
        Digging.Step(dt);
        Drops.Step(dt);

        Input = Input.Seen(); // a press is acted on once
    }

    /// <summary>
    /// A number that is the same for two sessions exactly when their worlds, their players, their creatures,
    /// their shots and their drops are the same. Tests compare runs by it.
    /// </summary>
    public ulong Hash()
    {
        ulong h = World.Hash();
        h = Mix(h, BitConverter.DoubleToUInt64Bits(Player.Body.X));
        h = Mix(h, BitConverter.DoubleToUInt64Bits(Player.Body.Y));
        h = Mix(h, (ulong)Player.Heading);
        h = Mix(h, BitConverter.DoubleToUInt64Bits(Player.Health));
        foreach (Mob mob in Mobs.All)
        {
            h = Mix(h, ((ulong)mob.Kind.Id << 8) | (uint)mob.State);
            h = Mix(h, BitConverter.DoubleToUInt64Bits(mob.Body.X));
            h = Mix(h, BitConverter.DoubleToUInt64Bits(mob.Body.Y));
            h = Mix(h, BitConverter.DoubleToUInt64Bits(mob.Health));
        }
        foreach (Shot shot in Flight.All)
        {
            h = Mix(h, BitConverter.DoubleToUInt64Bits(shot.X));
            h = Mix(h, BitConverter.DoubleToUInt64Bits(shot.Y));
        }
        for (int i = 0; i < Hotbar.Slots; i++) h = Mix(h, ((ulong)Player.Hotbar[i].Item << 32) | (uint)Player.Hotbar[i].Count);
        foreach (Drop drop in Drops.All)
        {
            h = Mix(h, ((ulong)drop.Item << 32) | (uint)drop.Count);
            h = Mix(h, BitConverter.DoubleToUInt64Bits(drop.Body.X));
            h = Mix(h, BitConverter.DoubleToUInt64Bits(drop.Body.Y));
        }
        return Mix(h, (ulong)TickNo);

        static ulong Mix(ulong h, ulong v) => (h ^ v) * 1099511628211UL + (h >> 29);
    }
}
