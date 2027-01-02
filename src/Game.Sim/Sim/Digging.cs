// Digging (engine guide §8.3). A wall, and an object that can be picked up, has health and a threshold. A
// strike takes its harm less the threshold. At or under the threshold it takes nothing: the tool is too weak.
// Health comes back after five seconds without a strike. Broken, it leaves what its kind leaves in its place (a
// stump, chips: decision 0066), and what it drops, as many as luck gives within its kind's range (decision 0067).
//
// The health of struck tiles is kept in a small table by place, emptied as they heal. It is never saved.

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed class Digging
{
    /// <summary>Seconds without a strike after which a struck tile is whole again.</summary>
    public const double HealsAfter = 5;

    sealed class Struck
    {
        public int Left;
        public double Since;
    }

    readonly GameSession s;
    readonly Dictionary<(TileLayer Layer, int X, int Y), Struck> struck = [];
    readonly List<(TileLayer, int, int)> healed = [];

    public Digging(GameSession session)
    {
        s = session;
        // Whatever else changes a tile, its old health goes with it.
        s.World.TileChanged += change => struck.Remove((change.Layer, change.X, change.Y));
    }

    /// <summary>Something has been struck and hurt, or broken: its layer, its tile, its kind, and whether it broke. For the client to show; it decides nothing.</summary>
    public event Action<TileLayer, int, int, ushort, bool>? Met;

    /// <summary>How many struck tiles are being kept track of.</summary>
    public int Count => struck.Count;

    /// <summary>A number for every struck tile and how it stands, in no order: for the session's hash.</summary>
    internal ulong Hash()
    {
        ulong total = 0;
        foreach (var (place, state) in struck)
        {
            ulong h = Hashing.Mix(Hashing.Mix((ulong)place.Layer, (ulong)(uint)place.X), (ulong)(uint)place.Y);
            h = Hashing.Mix(Hashing.Mix(h, (ulong)(uint)state.Left), state.Since);
            total += h * 0x9E3779B97F4A7C15UL;
        }
        return total;
    }

    /// <summary>Puts every tile that has been struck and has not healed into a list, with how much of its health is left, from 0 to 1: for the client to show, each frame, which keeps the list so that nothing is made.</summary>
    public void Hurt(List<(TileLayer Layer, int X, int Y, double Left)> into)
    {
        into.Clear();
        foreach (var (place, state) in struck)
        {
            ushort tile = s.World.GetTile(place.Layer, place.X, place.Y);
            if (tile != Tiles.None) into.Add((place.Layer, place.X, place.Y, state.Left / (double)Tiles.Of(tile).Health));
        }
    }

    /// <summary>
    /// What a strike would land on at a tile: its wall if it has one, else its object, else the floor laid there (decision
    /// 0109). Nothing if what is there cannot be dug. A part of a thing that lies over several tiles is the thing itself.
    /// </summary>
    public (TileLayer Layer, TileKind Kind)? TargetAt(int x, int y)
    {
        ushort wall = s.World.GetTile(TileLayer.Wall, x, y);
        if (wall != Tiles.None) return Tiles.Of(wall).Health > 0 ? (TileLayer.Wall, Tiles.Of(wall)) : null;
        (x, y) = Itself(x, y);
        ushort obj = s.World.GetTile(TileLayer.Object, x, y);
        if (obj != Tiles.None) return Tiles.Of(obj).Health > 0 ? (TileLayer.Object, Tiles.Of(obj)) : null;
        ushort floor = s.World.GetTile(TileLayer.Floor, x, y);
        return floor != Tiles.None && Tiles.Of(floor).Health > 0 ? (TileLayer.Floor, Tiles.Of(floor)) : null;
    }

    // The tile a thing that lies over several is struck on, for any of them: the one a find is on (decision 0168), the west end of the front row of a thing that stands over several (decision 0172).
    (int X, int Y) Itself(int x, int y)
    {
        (ushort obj, byte state) = (s.World.GetTile(TileLayer.Object, x, y), s.World.GetState(TileLayer.Object, x, y));
        if (!Tiles.IsBroad[obj]) return (Tiles.RootOf(obj, state, x), y);
        (int east, int north) = Tiles.PartOf(obj, state);
        return (x - east, y + north);
    }

    /// <summary>How much of its health the thing at a tile has left, from 0 to 1: 1 if it has not been struck.</summary>
    public double HealthLeft(int x, int y)
    {
        if (TargetAt(x, y) is not { } target) return 1;
        if (target.Layer == TileLayer.Object) (x, y) = Itself(x, y);
        return struck.TryGetValue((target.Layer, x, y), out Struck? state) ? state.Left / (double)target.Kind.Health : 1;
    }

    /// <summary>
    /// One strike at a tile with some harm. Too weak or not is by the harm alone; what it takes is times as much (the
    /// digging skill). What breaks bursts its drop at the tile's middle, or, where what it leaves blocks (a bare tree),
    /// at the striker's feet if a striker is given, so that it never lies inside what stands (decision 0076). With `heard` false it makes no sound of its own.
    /// </summary>
    public Strike Strike(int x, int y, int harm, double times = 1, (double X, double Y)? striker = null, bool heard = true)
    {
        if (TargetAt(x, y) is not { } target) return Sim.Strike.Nothing;
        (TileLayer layer, TileKind kind) = target;
        double cx = (x + 0.5) * World.TS, cy = (y + 0.5) * World.TS;
        int atX = x, atY = y;
        if (layer == TileLayer.Object) (x, y) = Itself(x, y);
        // A chest is taken up only once there is nothing in it (decision 0169); and at a cross every stroke is a spade's depth, whatever it is dug with.
        if (kind.Stores && s.Chests.Holds(x, y))
        {
            Heard(heard, TileSounds.Of(kind).Dig, cx, cy);
            return Sim.Strike.Nothing;
        }
        if (Sites.Rings(kind.Id)) s.Sites.Ring(kind.Id, x, y);
        if (kind.Id == Tiles.BuriedCross) return s.Shore.DigsAt(x, y) ? Sim.Strike.Broke : Sim.Strike.Hurt;
        // Hands do nothing to a floor, and it does not ring: a house is lived in.
        if (layer == TileLayer.Floor && harm <= kind.Threshold) return Sim.Strike.Nothing;
        if (harm <= kind.Threshold)
        {
            Heard(heard, TileSounds.Of(kind).TooHard, cx, cy);
            return Sim.Strike.TooWeak;
        }

        if (!struck.TryGetValue((layer, x, y), out Struck? state)) struck[(layer, x, y)] = state = new Struck { Left = kind.Health };
        state.Left -= (int)Math.Round((harm - kind.Threshold) * times);
        state.Since = 0;
        if (heard) Met?.Invoke(layer, x, y, kind.Id, state.Left <= 0);
        if (state.Left > 0)
        {
            Heard(heard, TileSounds.Of(kind).Dig, cx, cy);
            return Sim.Strike.Hurt;
        }

        // What the sea has left goes to pieces whole, and throws out what is in it (decision 0169).
        if (Tiles.IsOfACamp(kind.Id)) s.Camps.Touched(x, y);
        if (kind.Hoard.Length > 0 && !kind.Stores)
        {
            if (Finds.Of(kind.Id) is { } find) s.Shore.Breaks(find, x, y);
            else
            {
                // A round stone (decision 0182): what is in it is out.
                if (layer == TileLayer.Object && Tiles.IsBroad[kind.Id]) TakeAll(kind, x, y);
                else s.World.SetTile(layer, x, y, Tiles.None);
                Heard(heard, TileSounds.Of(kind).Break, cx, cy);
                s.Shore.Spills(kind.Hoard, cx, cy);
            }
            return Sim.Strike.Broke;
        }

        // What it leaves takes its place (a stump, chips: decision 0066; stems, a bare tree: 0076); the table's entry goes
        // with the tile.
        TileKind? left = Tiles.Named(kind.Leaves);
        FishKind? swam = kind.Id == Tiles.FishBowl ? Bowls.In(s.World.GetState(layer, x, y)) : null;
        int lived = layer == TileLayer.Object && Nets.IsDome(kind.Id) ? Nets.In(s.World.GetState(layer, x, y)) : -1;
        if (layer == TileLayer.Object && Tiles.IsBroad[kind.Id])
        {
            // (A great lump is a middling one then, on the tile that was struck: until decision 0286 it was gone whole, and two thirds of its ore with it.)
            TakeAll(kind, x, y);
            if (left != null) s.World.SetTile(layer, atX, atY, left.Id);
        }
        else s.World.SetTile(layer, x, y, left?.Id ?? Tiles.None);
        Heard(heard, TileSounds.Of(kind).Break, cx, cy);
        (double dx, double dy) = left is { Blocks: true } && striker is { } feet ? feet : (cx, cy);
        if (Items.Named(kind.Drops) is { } item && kind.DropCount > 0)
        {
            // (One lump of ore in four is two, for whoever wears an oreback's tooth: decision 0284. Chance is asked only then.)
            int more = striker != null && Ores.IsOre(item) && s.Player.Bag.Has(Trick.Teeth) && s.Random.Below(4) == 0 ? 1 : 0;
            s.Drops.Burst(item.Id, more + Luck.Count(s.Random, kind.DropCount, Math.Max(kind.DropCount, kind.DropsUpTo)), dx, dy);
        }
        if (Items.Named(kind.Also) is { } also && Luck.One(s.Random, kind.AlsoOneIn)) s.Drops.Burst(also.Id, 1, dx, dy);
        if (kind.Id == Tiles.Hive) s.Sites.HiveBroken(x, y);
        if (kind.Id == Tiles.MineBoards) s.Riding.BoardsBreak(x, y, 0);
        if (swam != null && Items.Named(swam.Name) is { } fish) s.Drops.Burst(fish.Id, 1, dx, dy);
        if (lived >= 0) s.Drops.Burst((ushort)(Items.FirstNetted + lived), 1, dx, dy);
        if (kind.Piece >= 0) TakeTheRest(layer, x - kind.Piece, y, x);
        return Sim.Strike.Broke;
    }

    // What a stroke sounds like, unless something louder is heard over it (a bomb: decision 0236).
    void Heard(bool heard, string cue, double x, double y)
    {
        if (heard) s.Sounds.At(cue, x, y);
    }

    // Every tile of a thing that stands over several (decision 0172), from the west end of its front row.
    void TakeAll(TileKind kind, int west, int front)
    {
        for (int north = 0; north < kind.Deep; north++)
            for (int east = 0; east < kind.Wide; east++)
                if (s.World.GetTile(TileLayer.Object, west + east, front - north) == kind.Id) s.World.SetTile(TileLayer.Object, west + east, front - north, Tiles.None);
    }

    // The other pieces of a thing that lies over several tiles in a row (a fallen log), one of which has just broken:
    // from its west end, each tile whose piece counts on from the last goes too, with its drop at its own middle (what
    // is left blocks nothing), and what it had been struck is forgotten.
    void TakeTheRest(TileLayer layer, int west, int y, int broken)
    {
        for (int i = 0; ; i++)
        {
            int x = west + i;
            if (x == broken) continue;
            TileKind piece = Tiles.Of(s.World.GetTile(layer, x, y));
            if (piece.Piece != i) return;
            s.World.SetTile(layer, x, y, Tiles.None);
            struck.Remove((layer, x, y));
            if (Items.Named(piece.Drops) is { } item && piece.DropCount > 0)
                s.Drops.Burst(item.Id, Luck.Count(s.Random, piece.DropCount, Math.Max(piece.DropCount, piece.DropsUpTo)), (x + 0.5) * World.TS, (y + 0.5) * World.TS);
        }
    }

    /// <summary>One tick: what has gone five seconds without a strike is whole again.</summary>
    public void Step(double dt)
    {
        if (struck.Count == 0) return;
        healed.Clear();
        foreach (var (place, state) in struck)
        {
            state.Since += dt;
            if (state.Since >= HealsAfter) healed.Add(place);
        }
        foreach (var place in healed) struck.Remove(place);
    }
}
