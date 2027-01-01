// Insects and small animals that are caught (decision 0270; the owner, 31 December 2026: "insects and critters! Can be killed or caught with net (bought from biologist at tavern)"): a net's stroke comes to one and it is in the bag; out of the hand it is let go again; and under a dome of glass it lives at home.
// What has ever been caught, and what of it Linnea has drawn in her book, is kept here: saved (NetsJson.cs) and hashed. What is under a dome is its tile's state, one more than its page (Netted.cs), as a fish is in its bowl (Bowls.cs). Linnea's own part is Tavern.Book.cs's.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed class Nets(GameSession session)
{
    const int TS = World.TS;

    /// <summary>How near to where a net goes one is caught, beside what it is broad, in art pixels; and how far off one can be let go.</summary>
    public const double Wide = 4, LetsGo = 2.4 * TS;

    readonly GameSession s = session;
    readonly int[] caught = new int[Netted.Count];
    readonly bool[] drawn = new bool[Netted.Count];

    /// <summary>How many of a page have ever been caught, and whether it is in Linnea's book.</summary>
    public int Caught(int page) => caught[page];
    public bool Drawn(int page) => drawn[page];

    /// <summary>How many kinds have been caught; and how many of the plain ones are in the book.</summary>
    public int Kinds { get; private set; }
    public int Pages { get; private set; }

    /// <summary>Raised as one is caught: which page, and where it was.</summary>
    public event Action<int, double, double>? Netted_;

    /// <summary>Raised as one is let go, or put under glass or taken out: where.</summary>
    public event Action<double, double>? Moved;

    /// <summary>True for one a net holds.</summary>
    public static bool Holds(Mob mob) => mob.Alive && Creatures.PageOf(mob.Kind.Id) >= 0;

    /// <summary>A net has come to one: it is in the bag, or, if that is full, it lies there in a knot of net for whoever makes room.</summary>
    public void Catches(Player player, Mob mob)
    {
        int page = Creatures.PageOf(mob.Kind.Id);
        ushort item = (ushort)(Items.FirstNetted + page);
        (double x, double y) = (mob.Body.X, mob.Body.Y);
        s.Mobs.LetGo(mob);
        Counts(page);
        if (player.Bag.Add(item, 1) > 0)
        {
            s.Drops.Spawn(item, 1, x, y);
            s.Note(new Note(NoteKind.NoRoom, Item: item, Count: 1));
        }
        else s.Note(new Note(NoteKind.Took, Item: item, Count: 1));
        s.Sounds.At(Cues.NetCatches, x, y);
        if (Netted.All[page].Golden) s.Sounds.At(Cues.GoldCaught, x, y);
        Netted_?.Invoke(page, x, y);
    }

    void Counts(int page)
    {
        if (caught[page]++ == 0) Kinds++;
    }

    /// <summary>One out of the hand is let go at a place, if it can be there. It says whether it was.</summary>
    internal bool Frees(ItemKind held, double x, double y)
    {
        if (Creatures.Named(held.Frees) is not { } kind) return false;
        Player player = s.Player;
        double dx = x - player.Body.X, dy = y - player.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
        if (far > LetsGo) (x, y) = (player.Body.X + dx / far * LetsGo, player.Body.Y + dy / far * LetsGo);
        int tx = Num.FloorToInt(x / TS), ty = Num.FloorToInt(y / TS);
        Layers there = Collision.At(s.World, tx, ty);
        if ((there & Layers.Terrain) != 0 || !kind.Flies && there != Layers.None || !Collision.Clear(s.World, player.Body.X, player.Body.Y, x, y)) return false;
        Mob mob = s.Mobs.Spawn(kind.Id, x, y, roaming: true);
        // (It is off at once, and not straight into the net again.)
        mob.Root = (x, y);
        if (kind.Shy > 0 && far > 1e-6) mob.Wander = (dx / far * kind.FleeSpeed / (0.4 * kind.Speed), dy / far * kind.FleeSpeed / (0.4 * kind.Speed), kind.FleeFor);
        s.Sounds.At(Cues.NetLetsGo, x, y, 0.7);
        Moved?.Invoke(x, y);
        return true;
    }

    // ---- Linnea's book ----

    /// <summary>The first page of what is in the bag that is not in her book yet, or -1.</summary>
    public int New()
    {
        for (int k = 0; k < drawn.Length; k++)
            if (!drawn[k] && s.Player.Bag.CountInSlots((ushort)(Items.FirstNetted + k)) > 0) return k;
        return -1;
    }

    /// <summary>A page is drawn.</summary>
    public void Draws(int page)
    {
        if (drawn[page]) return;
        drawn[page] = true;
        if (!Netted.All[page].Golden) Pages++;
    }

    // ---- Under glass ----

    /// <summary>Who is under a dome by its state: the page, or -1 for nobody.</summary>
    public static int In(byte state) => state > 0 && state <= Netted.Count ? state - 1 : -1;

    // (One that gives light is under a dome that does: a tile's light is its kind's.)
    static ushort Dome(int page) => page >= 0 && Shines(page) ? Tiles.GlassDomeLit : Tiles.GlassDome;
    static bool Shines(int page) => Netted.All[page].Creature is "firefly" or "emberfly" or "glowworm" or "butterfly-moon" or "lamp-snail";

    /// <summary>Whether something stands there that holds one.</summary>
    public static bool IsDome(ushort tile) => tile is Tiles.GlassDome or Tiles.GlassDomeLit;

    /// <summary>The page of what is in the player's hand, or -1.</summary>
    internal int InHand => s.Player.Held is { IsEmpty: false } held ? Netted.PageOf(held.Item) : -1;

    /// <summary>The dome on a tile is used: who is in the hand goes in, and who was in it comes back into the bag. It says whether anything came of it.</summary>
    internal bool UseDome(int x, int y)
    {
        int inside = In(s.World.GetState(TileLayer.Object, x, y)), hand = InHand;
        if (hand < 0 && inside < 0) return false;
        if (hand >= 0) s.Player.Bag.Take(s.Player.Slot, 1);
        s.World.SetTile(TileLayer.Object, x, y, Dome(hand), (byte)(hand + 1));
        if (inside >= 0 && s.Player.Bag.Add((ushort)(Items.FirstNetted + inside), 1) > 0) s.Drops.Spawn((ushort)(Items.FirstNetted + inside), 1, s.Player.Body.X, s.Player.Body.Y);
        s.Sounds.At(Cues.GlassSet, (x + 0.5) * TS, (y + 0.5) * TS, 0.8);
        Moved?.Invoke((x + 0.5) * TS, (y + 1) * TS - 8);
        return true;
    }

    // ---- What is kept ----

    /// <summary>Puts back a page as a save had it.</summary>
    internal void Resume(int page, int count, bool inTheBook)
    {
        if (count > 0 && caught[page] == 0) Kinds++;
        caught[page] = Math.Max(caught[page], count);
        if (inTheBook) Draws(page);
    }

    internal ulong Mixed(ulong h)
    {
        for (int k = 0; k < caught.Length; k++)
            if (caught[k] > 0 || drawn[k]) h = Hashing.Mix(h, 0x0270UL << 32 | (ulong)(uint)k << 24 | (drawn[k] ? 1UL << 23 : 0) | (ulong)(uint)caught[k]);
        return h;
    }
}
