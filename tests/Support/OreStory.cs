// What films of ore and metal have in common (MetalFilmTests, SteelFilmTests): somebody played a step at a time, who is given what they need for a scene, stands before a vein with some torches round them, digs on into it, and makes and puts on what can be made at the
// stations of the room one begins in.

using Engine;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Tests;

public sealed class OreStory(Film film)
{
    const int TS = World.TS;

    readonly Hands h = film.Hands;
    readonly GameSession session = film.Hands.Session;
    readonly World w = film.Hands.World;

    static (int X, int Y) TileOf(Hands h) => (Num.FloorToInt(h.Player.Body.X / TS), Num.FloorToInt(h.Player.Body.Y / TS));

    // What is in their bag, and nothing else.
    public void Bags(params (ushort Item, int Count)[] with)
    {
        for (int i = 0; i < Bag.Slots; i++) h.Player.Bag.Put(i, i < with.Length ? new ItemStack(with[i].Item, with[i].Count) : ItemStack.Empty);
    }

    public int Has(ushort item) => h.Player.Bag.CountInSlots(item);

    // Makes something, and waits.
    public void Makes(string what, int times, double waits)
    {
        session.Orders.Add(Order.Craft(Recipes.Named(what)!.Id, times));
        h.For(waits);
    }

    // Makes pieces of armour, and puts each on as it is done, in place of what was worn there.
    public void Dresses(params string[] pieces)
    {
        foreach (string piece in pieces)
        {
            Makes(piece, 1, 0.3);
            ushort item = Items.Named(piece)!.Id;
            for (int i = 0; i < Bag.Slots; i++)
                if (h.Player.Bag[i].Item == item) h.Player.Bag.Put(i, ItemStack.Empty);
            for (int i = Bag.FirstGear; i < Bag.AllSlots; i++)
                if (Bag.Fits(i, new ItemStack(item, 1))) { h.Player.Bag.Put(i, new ItemStack(item, 1)); break; }
            h.For(0.7);
        }
    }

    public void At(int x, int y)
    {
        film.Cut();
        h.LeftStick(0, 0).Say($"/go {x} {y}").For(1);
        h.Player.StandAt((x + 0.5) * TS, (y + 0.5) * TS);
        h.PointAtScreen(6, 712).For(11);
    }

    public void Go(int x, int y)
    {
        if (Hands.WayTo(w, TileOf(h), (wx, wy) => (wx, wy) == (x, y)) is { } way) h.Follow(way, secondsATile: 5);
    }

    public void Dig(ushort with, (int X, int Y) block)
    {
        h.Hold(with).PointAtTile(block.X, block.Y).For(0.08).Button();
        h.Until(() => !w.IsWall(block.X, block.Y), 9);
        h.Button(false).PointAtScreen(6, 712).For(0.2);
    }

    // Digs on into it from below, through whatever of the kind is next to one, else straight on.
    public void Follows(ushort ore, ushort with, (int X, int Y) at, int blocks)
    {
        Dig(with, at);
        Go(at.X, at.Y);
        for (int k = 1; k < blocks; k++)
        {
            (int px, int py) = TileOf(h);
            (int X, int Y)[] round = [(px, py - 1), (px - 1, py), (px + 1, py)];
            (int X, int Y) next = round.Where(q => w.GetTile(TileLayer.Wall, q.X, q.Y) == ore).Append((px, py - 1)).First();
            if (!w.IsWall(next.X, next.Y)) next = round.FirstOrDefault(q => w.IsWall(q.X, q.Y), next);
            Dig(with, next);
            Go(next.X, next.Y);
        }
        h.For(0.8);
    }

    /// <summary>Takes so many blocks of a kind out of the rock, always the nearest one can come to, from below or from the side.</summary>
    public void Takes(ushort ore, ushort with, int blocks)
    {
        bool Is(int x, int y) => w.GetTile(TileLayer.Wall, x, y) == ore;
        for (int k = 0; k < blocks; k++)
        {
            if (Hands.WayTo(w, TileOf(h), (x, y) => Is(x, y - 1) || Is(x - 1, y) || Is(x + 1, y)) is not { } way) break;
            if (way.Count > 0) h.Follow(way, secondsATile: 5);
            (int px, int py) = TileOf(h);
            Dig(with, Is(px, py - 1) ? (px, py - 1) : Is(px - 1, py) ? (px - 1, py) : (px + 1, py));
        }
        h.For(0.8);
    }

    // How many blocks of a kind lie together from one of its fronts on.
    public int Together(ushort ore, int x, int y)
    {
        int more = 0;
        for (int oy = -3; oy <= 0; oy++)
            for (int ox = -2; ox <= 2; ox++)
                if (w.GetTile(TileLayer.Wall, x + ox, y + oy) == ore) more++;
        return more;
    }

    public bool Clear(int x, int y) => !w.IsWall(x, y) && Collision.At(w, x, y) == Layers.None && !Tiles.NoFooting(w.GetTile(TileLayer.Ground, x, y));

    // The nearest block of a kind that one can stand before, seen from its front, the more of the kind behind it the better.
    public bool Before(ushort ore, out (int X, int Y) at)
    {
        (int px, int py) = TileOf(h);
        at = default;
        double best = double.MaxValue;
        for (int y = py - 40; y <= py + 40; y++)
            for (int x = px - 50; x <= px + 50; x++)
            {
                if (w.GetTile(TileLayer.Wall, x, y) != ore) continue;
                bool open = true;
                for (int oy = 1; oy <= 3 && open; oy++)
                    for (int ox = -1; ox <= 1; ox++) open &= Clear(x + ox, y + oy);
                double far = Math.Sqrt((x - px) * (x - px) + (y - py) * (y - py)) - 12 * Together(ore, x, y);
                if (open && far < best) (best, at) = (far, (x, y));
            }
        return best < double.MaxValue;
    }

    // A world of its own made from the same seed, in which places are looked for, so that nothing is made in the one that is filmed before its time.
    World? scout;

    /// <summary>
    /// The finest vein of any of these ores that one can walk up to from below in the hollows of the layers round home: the most of it together, and lumps of it lying near. How fine it is comes with it, 0 for none.
    /// </summary>
    public (int X, int Y, int Fine) Finest(params ushort[] ores)
    {
        Plan plan = session.Generation.Plan!;
        if (scout == null)
        {
            scout = new World(1);
            foreach (Mass mass in plan.Masses!.In(-300, -300, 300, 300).Where(m => m.NearHome))
                for (int cy = Num.FloorDiv(mass.Y0 - 1, Chunk.Size); cy <= Num.FloorDiv(mass.Y1 + 1, Chunk.Size); cy++)
                    for (int cx = Num.FloorDiv(mass.X0 - 1, Chunk.Size); cx <= Num.FloorDiv(mass.X1 + 1, Chunk.Size); cx++)
                        if (scout.GetChunk(cx, cy) == null) scout.AddChunk(ChunkGen.Make(plan, cx, cy));
        }
        (int X, int Y, int Fine) best = default;
        foreach (Mass mass in plan.Masses!.In(-300, -300, 300, 300).Where(m => m.NearHome))
            for (int y = mass.Y0; y <= mass.Y1; y++)
                for (int x = mass.X0; x <= mass.X1; x++)
                {
                    if (scout.GetTile(TileLayer.Wall, x, y) is var wall && !ores.Contains(wall)) continue;
                    bool open = true;
                    for (int oy = 1; oy <= 3 && open; oy++)
                        for (int ox = -1; ox <= 1; ox++) open &= !scout.IsWall(x + ox, y + oy) && Collision.At(scout, x + ox, y + oy) == Layers.None && !Tiles.NoFooting(scout.GetTile(TileLayer.Ground, x + ox, y + oy));
                    if (!open) continue;
                    int fine = 0;
                    for (int oy = -3; oy <= 6; oy++)
                        for (int ox = -7; ox <= 7; ox++)
                        {
                            // (A block whose front is seen counts for four of those behind it.)
                            if (scout.GetTile(TileLayer.Wall, x + ox, y + oy) == wall) fine += !scout.IsWall(x + ox, y + oy + 1) ? 4 : 1;
                            if (scout.GetTile(TileLayer.Object, x + ox, y + oy) is var lies && Tiles.IsLump(lies) && Tiles.OreOf(lies) == Tiles.OreOf(wall)) fine += 2;
                        }
                    if (fine > best.Fine) best = (x, y, fine);
                }
        return best;
    }

    /// <summary>The greatest vein of an ore round here, laid open: nobody has dug to any yet, somebody has now. `floor` is the ground of its rock.</summary>
    public (int X, int Y) Opened(ushort ore, ushort floor, int within = 40)
    {
        (int hx, int hy) = TileOf(h);
        (int X, int Y) at = default;
        int most = -1;
        for (int y = hy - within; y <= hy + within; y++)
            for (int x = hx - within; x <= hx + within; x++)
            {
                if (w.GetTile(TileLayer.Wall, x, y) != ore || w.GetTile(TileLayer.Wall, x, y + 1) == ore) continue;
                if (Together(ore, x, y) is var more && more > most) (most, at) = (more, (x, y));
            }
        Check.That(most > 0, $"There is {Tiles.Of(ore).Title.ToLowerInvariant()} round here.");
        for (int oy = 1; oy <= 5; oy++)
            for (int ox = -3 + oy % 2; ox <= 3 - (oy + 1) % 2; ox++)
            {
                w.SetTile(TileLayer.Wall, at.X + ox, at.Y + oy, Tiles.None);
                w.SetTile(TileLayer.Object, at.X + ox, at.Y + oy, Tiles.None);
                w.SetTile(TileLayer.Ground, at.X + ox, at.Y + oy, floor);
            }
        return at;
    }

    // Stands before a block with something in hand, some torches set round.
    public void Stands((int X, int Y) at, ushort with)
    {
        film.Cut();
        h.Player.StandAt((at.X + 0.5) * TS, (at.Y + 3.5) * TS);
        int set = 0;
        foreach ((int x, int y) in new[] { (at.X - 2, at.Y + 2), (at.X + 2, at.Y + 1), (at.X + 3, at.Y + 3), (at.X - 3, at.Y + 4), (at.X + 1, at.Y + 2), (at.X - 1, at.Y + 4), (at.X + 1, at.Y + 4) })
            if (set < 4 && Clear(x, y)) { w.SetTile(TileLayer.Object, x, y, Tiles.Torch); set++; }
        h.Hold(with).PointAtScreen(6, 712).For(11);
    }

    // The room one begins in, with a furnace and a workbench in it.
    public void Smithy()
    {
        At(0, 1);
        for (int y = -6; y <= 6; y++)
            for (int x = -8; x <= 8; x++)
                if (w.GetTile(TileLayer.Object, x, y) is var thing && thing != Tiles.None && thing != Tiles.Torch) w.SetTile(TileLayer.Object, x, y, Tiles.None);
        foreach ((int x, int y) in new[] { (-3, -2), (3, -2), (-3, 3), (4, 3) })
            if (session.Building.CanPlace(Tiles.Of(Tiles.Torch), x, y)) w.SetTile(TileLayer.Object, x, y, Tiles.Torch);
        w.SetTile(TileLayer.Object, -1, -1, Tiles.Named("furnace")!.Id);
        w.SetTile(TileLayer.Object, 1, -1, Tiles.Named("workbench")!.Id);
        h.For(2);
    }
}
