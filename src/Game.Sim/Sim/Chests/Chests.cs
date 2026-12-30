// Chests (decision 0169; the owner, 27 December 2026: "chests should open like chests - like in terraria etc. ensure good ui"): what stands in the world and holds things. E at one, or a click on it, opens it: its lid goes up, and as long as it is open its thirty slots can be reached with the bag's (Bag.Chest.cs), so that things
// are taken and put as in the bag itself; E again, or walking off, shuts it. Which kinds of tile are chests is the table's to say (TileKind.Stores), and where they stand is generation's, or whoever set one down's.
//
// One made for a home stands over two tiles (decision 0207): it is the west one, and what is said of a chest's tile here is said of that. Its owner may choose a logo for its lid while it is open.
//
// One nobody has opened says so by its state (Tiles.Sealed): what is in it is drawn from its hoard as its lid goes up for the first time, slower than it ever will again, and it shines until it has been emptied. After that it is a chest to keep things in, here or, taken up with a pick once it is empty and set down again, at home.
//
// What is done with those nearby, without a lid being lifted, is in Chests.Nearby.cs; those one finds out in the lands, what keeps some of them shut, and which have been opened, in Chests.Found.cs; those of a few places, whose lid the place has the say of, in Chests.Sites.cs.
//
// What lies in them is kept here, by the tile, and not in the world's chunks: a chest with nothing in it is a tile and no more. It is saved and hashed. Whatever takes a chest away, nothing in it is lost: it falls out.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Chests
{
    const int TS = World.TS;

    /// <summary>From how far off its foot one opens a chest with E, and how far one may go from it before it shuts, in art pixels.</summary>
    public const double Reach = 34, Leaves = 58;

    /// <summary>How many ticks a lid takes for each of its four steps, up the first time it is opened, and up and down ever after.</summary>
    public const int FirstStep = 6, LidStep = 3;

    /// <summary>How many ticks after it is opened for the first time what is in a chest can be reached: as its lid is up.</summary>
    public const int FoundAfter = FirstStep * Tiles.LidOpen;

    readonly GameSession s;
    readonly Dictionary<(int X, int Y), Chest> all = [];
    readonly List<(int X, int Y)> shutting = [];
    (int X, int Y, long Since, bool First)? open;

    public Chests(GameSession session)
    {
        s = session;
        s.World.TileChanged += Changed;
    }

    /// <summary>Raised as something happens to a chest that is to be seen: what, where its foot is in art pixels, and which kind it is.</summary>
    public event Action<ChestMoment, double, double, ushort>? Told;

    /// <summary>The chest that is open, by its tile: nothing while none is.</summary>
    public (int X, int Y)? Open => open is { } o ? (o.X, o.Y) : null;

    /// <summary>The tick it was opened at, and true if that was for the first time.</summary>
    public long Since => open?.Since ?? 0;
    public bool First => open?.First ?? false;

    /// <summary>True while an open chest's slots can be reached: at once, or, the first time, once its lid is up.</summary>
    public bool Shown => s.Player.Bag.AtChest;

    /// <summary>How many chests have something in them that somebody has seen.</summary>
    public int Count => all.Count;

    /// <summary>What lies in the chest on a tile; nothing for one with nothing in it, or that nobody has opened.</summary>
    public Chest? In(int x, int y) => all.GetValueOrDefault((x, y));

    /// <summary>True if there is anything in the chest on a tile, or may be: then no blow takes it up.</summary>
    public bool Holds(int x, int y) => IsUnopened(s.World, x, y) || all.TryGetValue((x, y), out Chest? chest) && !chest.IsEmpty;

    /// <summary>The middle of the foot of the chest on a tile, in art pixels: of both its tiles, for one that stands over two.</summary>
    public (double X, double Y) FootOf(int x, int y) => ((x + (s.World.GetTile(TileLayer.Object, x, y) is var of && of is Tiles.YesterChest or Tiles.DrownedChest ? 1.0 : Tiles.Of(of).Wide / 2.0)) * TS, (y + 1) * TS - 1);

    /// <summary>How far up the lid of the chest on a tile is, from 0, shut, to Tiles.LidOpen; and which logo is laid into it, 0 for none. (One for a home keeps the first in its east tile's state and the second in its west one's.)</summary>
    public static int LidAt(World world, int x, int y) =>
        Tiles.IsHomeChest(world.GetTile(TileLayer.Object, x, y)) ? Tiles.OwnOf(world.GetState(TileLayer.Object, x + 1, y)) is var own and < Tiles.FirstSeal ? own : 0 : Tiles.LidOf(world.GetState(TileLayer.Object, x, y));
    public static int LogoAt(World world, int x, int y) => Tiles.IsHomeChest(world.GetTile(TileLayer.Object, x, y)) ? Tiles.OwnOf(world.GetState(TileLayer.Object, x, y)) : 0;

    // ---- using one ----

    /// <summary>The chests about the player that E or a click would open, or shut. A click with a pick on one that is empty is the pick's.</summary>
    internal void Offers(ref Wild.Search look)
    {
        OffersLegs(ref look);
        int px = Num.FloorToInt(s.Player.Body.X / TS), py = Num.FloorToInt(s.Player.Body.Y / TS);
        for (int y = py - 3; y <= py + 3; y++)
            for (int x = px - 3; x <= px + 3; x++)
            {
                ushort tile = s.World.GetTile(TileLayer.Object, x, y);
                if (!Is(tile) || IsOfAPlace(tile) && !StandsOpen(s.World, x, y) || Tiles.IsBroad[tile] && Tiles.PartOf(tile, s.World.GetState(TileLayer.Object, x, y)).East > 0) continue;
                if (look.Pointed && Items.Of(s.Player.Held.Item).Blow == "pick" && !Holds(x, y)) continue;
                (double fx, double fy) = FootOf(x, y);
                look.Offer(WildThing.Chest, Wild.Pack(x, y), fx, fy, Tiles.IsBroad[tile] || IsOfAPlace(tile) ? 32 : 26, 26, Reach);
            }
    }

    /// <summary>Opens the chest on a tile, or shuts it if it is the one that is open. It says whether anything came of it.</summary>
    public bool Use(int x, int y)
    {
        ushort tile = s.World.GetTile(TileLayer.Object, x, y);
        if (!Is(tile) || IsOfAPlace(tile) && !StandsOpen(s.World, x, y)) return false;
        bool this_ = open is { } o && (o.X, o.Y) == (x, y);
        Shut();
        if (this_) return true;
        shutting.Remove((x, y));
        bool first = IsUnopened(s.World, x, y);
        // What keeps it shut (Chests.Found.cs): most have nothing that does.
        if (first && !Unlocks(x, y)) return true;
        if (!all.TryGetValue((x, y), out Chest? chest)) all[(x, y)] = chest = new Chest(Tiles.Of(tile).Room);
        if (first)
        {
            chest.Shines = true;
            int at = 0;
            foreach ((ushort item, int count) in Drawn(HoardOf(x, y)))
                for (int left = count, most = Items.Of(item).Stack; left > 0 && at < chest.Slots.Length; left -= most) chest.Slots[at++] = new ItemStack(item, Math.Min(left, most));
            s.Shore.Found(x, y);
            opened.Add((x, y));
        }
        open = (x, y, s.TickNo, first);
        Lid(x, y, tile, Math.Max(1, LidAt(s.World, x, y)), chest.Shines);
        if (!first) s.Player.Bag.Reach(chest.Slots);
        (double fx, double fy) = FootOf(x, y);
        s.Sounds.At(first ? Cues.ChestCreaks : Cues.LidUp, fx, fy);
        Told?.Invoke(first ? ChestMoment.Creaks : ChestMoment.Opens, fx, fy, tile);
        return true;
    }

    /// <summary>Shuts the chest that is open, if one is. What was lifted out of it and is still in the hand goes back in.</summary>
    public void Shut()
    {
        if (open is not { } o) return;
        Bag bag = s.Player.Bag;
        if (Bag.IsChest(bag.LiftedFrom))
        {
            ItemStack left = bag.PutBack();
            if (!left.IsEmpty) s.Drops.Spawn(left.Item, left.Count, s.Player.Body.X, s.Player.Body.Y);
        }
        bag.LetGo();
        open = null;
        if (all.TryGetValue((o.X, o.Y), out Chest? chest) && chest.IsEmpty) all.Remove((o.X, o.Y));
        ushort tile = s.World.GetTile(TileLayer.Object, o.X, o.Y);
        if (!Tiles.IsChest[tile]) return;
        shutting.Add((o.X, o.Y));
        (double fx, double fy) = FootOf(o.X, o.Y);
        s.Sounds.At(Cues.LidDown, fx, fy);
        Told?.Invoke(ChestMoment.Shuts, fx, fy, tile);
    }

    // ---- the step ----

    /// <summary>One tick: lids go up and down, and a chest the player has walked away from shuts.</summary>
    public void Step()
    {
        StepFed();
        StepMoons();
        for (int k = shutting.Count - 1; k >= 0; k--)
        {
            (int x, int y) = shutting[k];
            if (s.World.ChunkAt(x, y) == null) continue; // (Its chunk is put away: it waits.)
            ushort tile = s.World.GetTile(TileLayer.Object, x, y);
            int lid = Tiles.IsChest[tile] ? LidAt(s.World, x, y) : 0;
            if (lid == 0) shutting.RemoveAt(k);
            else if (s.TickNo % LidStep == 0) Lid(x, y, tile, lid - 1, In(x, y)?.Shines ?? false);
        }
        if (open is not { } o) return;
        Player player = s.Player;
        (double fx, double fy) = FootOf(o.X, o.Y);
        double dx = player.Body.X - fx, dy = player.Body.Y - fy;
        ushort chest = s.World.GetTile(TileLayer.Object, o.X, o.Y);
        if (!player.Alive || player.SwallowedBy != 0 || dx * dx + dy * dy > Leaves * Leaves || !Is(chest) || IsOfAPlace(chest) && !StandsOpen(s.World, o.X, o.Y))
        {
            Shut();
            return;
        }
        Chest has = all[(o.X, o.Y)];
        long since = s.TickNo - o.Since;
        if (o.First && since == FoundAfter)
        {
            player.Bag.Reach(has.Slots);
            s.Sounds.At(Cues.ChestOpens, fx, fy);
            Told?.Invoke(ChestMoment.Found, fx, fy, chest);
        }
        // What was in it when it was found is all out: nothing shines in it any more, now or ever again.
        if (has.Shines && has.IsEmpty) has.Shines = false;
        int up = (int)Math.Min(Tiles.LidOpen, 1 + since / (o.First ? FirstStep : LidStep));
        Lid(o.X, o.Y, chest, Math.Max(up, LidAt(s.World, o.X, o.Y)), has.Shines);
    }

    // A chest's lid so far up, and what is in it seen or not. Shut, it is as any other, whatever it holds.
    void Lid(int x, int y, ushort tile, int up, bool shines)
    {
        if (IsOfAPlace(tile)) return;
        bool home = Tiles.IsHomeChest(tile);
        byte state = home ? Tiles.PartState(tile, 1, 0, up) : up == 0 ? (byte)0 : (byte)(up | (shines ? 0 : Tiles.Plain));
        int at = home ? x + 1 : x;
        if (s.World.GetState(TileLayer.Object, at, y) != state) s.World.SetTile(TileLayer.Object, at, y, tile, state);
    }

    /// <summary>The logo of the chest that is open, by its number, or 0; and whether that chest is one that can have any.</summary>
    public int Logo => open is { } o ? LogoAt(s.World, o.X, o.Y) : 0;
    public bool TakesLogo => open is { } o && Tiles.IsHomeChest(s.World.GetTile(TileLayer.Object, o.X, o.Y));

    /// <summary>Lays a logo into the lid of the chest that is open, or takes the one it has out of it (0).</summary>
    public void Mark(int logo)
    {
        if (open is not { } o || !Shown || !TakesLogo || logo < 0 || logo > Logos.All.Length || logo == Logo) return;
        ushort tile = s.World.GetTile(TileLayer.Object, o.X, o.Y);
        s.World.SetTile(TileLayer.Object, o.X, o.Y, tile, Tiles.PartState(tile, 0, 0, logo));
        (double fx, double fy) = FootOf(o.X, o.Y);
        s.Sounds.At(Cues.Jewelled, fx, fy, 0.5);
    }

    // Whatever has taken a chest away, what was in it falls out where it stood.
    void Changed(TileChange change)
    {
        if (change.Layer != TileLayer.Object || Is(change.After) || !all.Remove((change.X, change.Y), out Chest? chest)) return;
        if (Open == (change.X, change.Y)) Shut();
        foreach (ItemStack stack in chest.Slots)
            if (!stack.IsEmpty) s.Drops.Burst(stack.Item, stack.Count, (change.X + 0.5) * TS, (change.Y + 0.5) * TS);
    }

    // ---- what is kept ----

    internal void Resume(ChestsKept kept)
    {
        foreach (((int, int) at, Chest chest) in kept.All) all[at] = chest;
        shutting.AddRange(kept.Shutting);
        fed.AddRange(kept.Fed);
        opened.UnionWith(kept.Opened);
        open = kept.Open;
        if (open is not { } o) return;
        if (!all.TryGetValue((o.X, o.Y), out Chest? has)) all[(o.X, o.Y)] = has = new Chest(Tiles.Of(s.World.GetTile(TileLayer.Object, o.X, o.Y)).Room);
        if (!o.First || s.TickNo - o.Since >= FoundAfter) s.Player.Bag.Reach(has.Slots);
    }

    /// <summary>What a save holds of them, in the order of their tiles.</summary>
    public ChestsKept Keep() => new([.. all.OrderBy(c => c.Key.Y).ThenBy(c => c.Key.X).Select(c => (c.Key, c.Value))], open, [.. shutting], [.. fed], [.. opened.OrderBy(o => o.Y).ThenBy(o => o.X)]);

    internal ulong Mixed(ulong h)
    {
        // In no order: a table's own is not to be counted on.
        ulong sum = 0;
        foreach (((int x, int y), Chest chest) in all)
        {
            ulong one = Hashing.Mix(Hashing.Mix(chest.Shines ? 0xC4E57UL : 0xC4E5UL, (ulong)(uint)x), (ulong)(uint)y);
            foreach (ItemStack stack in chest.Slots) one = Hashing.Mix(one, ((ulong)stack.Item << 32) | (uint)stack.Count);
            sum += one * 0x9E3779B97F4A7C15UL;
        }
        foreach ((int x, int y) in opened) sum += Hashing.Mix(Hashing.Mix(0x0BE4UL, (ulong)(uint)x), (ulong)(uint)y) * 0x9E3779B97F4A7C15UL;
        h = Hashing.Mix(h, sum);
        foreach ((int x, int y) in shutting) h = Hashing.Mix(Hashing.Mix(h, (ulong)(uint)x), (ulong)(uint)y);
        foreach ((int x, int y, long from, long until) in fed) h = Hashing.Mix(Hashing.Mix(Hashing.Mix(Hashing.Mix(h, (ulong)(uint)x), (ulong)(uint)y), (ulong)from), (ulong)until);
        return open is { } o ? Hashing.Mix(Hashing.Mix(Hashing.Mix(h, (ulong)(uint)o.X), (ulong)(uint)o.Y), (ulong)o.Since * 2 + (o.First ? 1UL : 0)) : h;
    }
}
