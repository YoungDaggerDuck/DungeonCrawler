// Play helpers (engine guide §11): a session in a small world written as text, with a seeded random source,
// and the few things a play test does: stand the player somewhere, point at a tile, hold something, step for
// some seconds or until something comes true, let what comes of itself come. Tests write intents directly; nothing
// here reads a key. The world is quiet (no spawns) unless a test asks.

using Engine;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Tests;

public sealed class Play
{
    public GameSession Session { get; }
    public World World => Session.World;
    public Player Player => Session.Player;

    /// <summary>The name of every sound the simulation has raised, in order.</summary>
    public List<string> Sounds { get; } = [];

    /// <summary>Every note the session has given the player, in order.</summary>
    public List<Note> Notes { get; } = [];

    /// <summary>
    /// A session in the map's world. The player starts on the tile marked '@', or at the map's first tile. It is
    /// played by the tables given (what is felt, what comes), or the game's.
    /// </summary>
    public Play(TextMap map, int seed = 1, WorldTables? tables = null) : this(map.ToWorld(), map.Marks('@').FirstOrDefault(), seed, tables) { }

    /// <summary>A session in a world made some other way, the player on the tile given.</summary>
    public Play(World world, (int X, int Y) at, int seed = 1, WorldTables? tables = null)
    {
        Session = new GameSession(world, new Mulberry32(seed), (at.X + 0.5) * World.TS, (at.Y + 0.5) * World.TS, tables: tables);
        // A world made by hand is quiet: nothing comes of itself unless a test asks for it (Spawning()).
        Session.Spawning.Quiet = true;
        Session.Sounds.Heard += sound => Sounds.Add(sound.Name);
        Session.Noted += note => Notes.Add(note);
    }

    /// <summary>Lets the spawn director bring what the tables say, as a world played does.</summary>
    public Play Spawning()
    {
        Session.Spawning.Quiet = false;
        return this;
    }

    /// <summary>Queues an order, as the interface does: it is carried out at the start of the next step.</summary>
    public Play Ask(Order order)
    {
        Session.Orders.Add(order);
        return this;
    }

    /// <summary>
    /// Types a line into the console and steps once, so that it is carried out. It gives back the console's
    /// answer: the note it replied, refused or found with.
    /// </summary>
    public Note Command(string line)
    {
        int before = Notes.Count;
        Session.Orders.Add(Order.Command(line));
        Session.Step();
        return Notes.Skip(before).Last(n => n.Kind is NoteKind.Reply or NoteKind.Refused or NoteKind.Found);
    }

    /// <summary>Stands the player at a place given in tiles: the middle of the tile (3, 2) is (3.5, 2.5).</summary>
    public Play Stand(double tileX, double tileY)
    {
        Player.StandAt(tileX * World.TS, tileY * World.TS);
        return this;
    }

    /// <summary>Aims at the middle of a tile.</summary>
    public Play PointAt(int tx, int ty)
    {
        Session.Input.AimX = (tx + 0.5) * World.TS;
        Session.Input.AimY = (ty + 0.5) * World.TS;
        return this;
    }

    /// <summary>Walks a way: (1, 0) is east, (0, 1) south, (0, 0) stands still.</summary>
    public Play Walk(double x, double y)
    {
        (Session.Input.MoveX, Session.Input.MoveY) = (x, y);
        return this;
    }

    /// <summary>Holds use down, or lets it go.</summary>
    public Play Use(bool held = true)
    {
        Session.Input.UsePressed = held && !Session.Input.UseHeld;
        Session.Input.UseHeld = held;
        return this;
    }

    /// <summary>Gives the player some of an item.</summary>
    public Play Give(ushort item, int count = 1)
    {
        Player.Bag.Add(item, count);
        return this;
    }

    /// <summary>Holds the slot an item is in. The player must carry it.</summary>
    public Play Hold(ushort item)
    {
        int slot = Player.Bag.SlotOf(item);
        if (slot < 0) throw new InvalidOperationException($"The player carries no '{Items.Of(item).Name}' to hold.");
        if (slot >= Bag.Hotbar) throw new InvalidOperationException($"The '{Items.Of(item).Name}' is in slot {slot}, not in the hotbar: only the hotbar's ten are held.");
        HasArrows(Player.Bag, item);
        Session.Input.Slot = slot;
        return this;
    }

    /// <summary>Whoever takes a bow in hand in a test has arrows for it, if they had none (decision 0250). A test of having none takes them away again.</summary>
    public static void HasArrows(Bag bag, ushort item)
    {
        if (Items.Of(item).Loads == Items.Arrows && bag.LoadOf(Items.Of(item)) < 0) bag.Add(Items.Arrow, 60);
    }

    /// <summary>Holds an empty slot: bare hands.</summary>
    public Play HoldNothing()
    {
        for (int i = 0; i < Bag.Hotbar; i++)
            if (Player.Bag[i].IsEmpty) { Session.Input.Slot = i; return this; }
        throw new InvalidOperationException("Every slot is full.");
    }

    /// <summary>Puts a creature at a place given in tiles: one that stays, or one that roams as the director's do.</summary>
    public Mob Spawn(ushort creature, double tileX, double tileY, bool roaming = false) =>
        Session.Mobs.Spawn(creature, tileX * World.TS, tileY * World.TS, roaming);

    /// <summary>Aims at a point given in tiles.</summary>
    public Play AimAt(double tileX, double tileY)
    {
        (Session.Input.AimX, Session.Input.AimY) = (tileX * World.TS, tileY * World.TS);
        return this;
    }

    /// <summary>Steps the simulation for some seconds, in whole ticks.</summary>
    public Play Step(double seconds)
    {
        int ticks = Num.RoundToInt(seconds / GameSession.Tick);
        for (int i = 0; i < ticks; i++) Session.Step();
        return this;
    }

    /// <summary>Steps the simulation so many ticks.</summary>
    public Play Ticks(int ticks)
    {
        for (int i = 0; i < ticks; i++) Session.Step();
        return this;
    }

    /// <summary>Steps until something comes true, or for `atMost` seconds. It gives back whether it came true.</summary>
    public bool StepUntil(Func<bool> done, double atMost = 10)
    {
        int ticks = Num.RoundToInt(atMost / GameSession.Tick);
        for (int i = 0; i < ticks; i++)
        {
            if (done()) return true;
            Session.Step();
        }
        return done();
    }
}
