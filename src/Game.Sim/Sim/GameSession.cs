// The session: one world being played (engine guide §8.2). It makes every system, each a class given the
// session, and they reach each other through it. It steps in fixed ticks (§7), and the order of a tick is
// written out in Step, top to bottom: reading that method tells the order of everything.
//
// The simulation never asks about the window, the camera or the zoom, and never reads a key: the client
// writes the player's intents into Input, and tests do the same. Chance comes from the one random source the
// session is given, so the same world, the same seed and the same intents play out the same every time.

using Engine;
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

    public Player Player { get; }
    public Digging Digging { get; }
    public Building Building { get; }
    public Drops Drops { get; }

    /// <summary>The player's intents for the next step. The client's controls write them; so do tests.</summary>
    public PlayerInput Input;

    /// <summary>Raised for everything that could be heard. Nothing listens yet.</summary>
    public event Action<SoundEvent>? Sounded;

    /// <summary>A session in a world, with the player standing at a place given in art pixels.</summary>
    public GameSession(World world, Mulberry32 random, double startX, double startY)
    {
        World = world;
        Random = random;
        Player = new Player(this, startX, startY);
        Digging = new Digging(this);
        Building = new Building(this);
        Drops = new Drops(this);
    }

    public void Sound(string name, double x, double y) => Sounded?.Invoke(new SoundEvent(name, x, y));

    /// <summary>One tick.</summary>
    public void Step(double dt = Tick)
    {
        Clock += dt;
        TickNo++;

        Player.Step(Input, dt);
        Digging.Step(dt);
        Drops.Step(dt);

        Input = Input.Seen(); // a press is acted on once
    }

    /// <summary>
    /// A number that is the same for two sessions exactly when their worlds, their players and their drops
    /// are the same. Tests compare runs by it.
    /// </summary>
    public ulong Hash()
    {
        ulong h = World.Hash();
        h = Mix(h, BitConverter.DoubleToUInt64Bits(Player.Body.X));
        h = Mix(h, BitConverter.DoubleToUInt64Bits(Player.Body.Y));
        h = Mix(h, (ulong)Player.Heading);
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
