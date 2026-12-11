// Digging (engine guide §8.3). A wall, and an object that can be picked up, has health and a threshold. A
// strike takes its harm less the threshold. At or under the threshold it takes nothing: the tool is too weak.
// Health comes back after five seconds without a strike.
//
// The health of struck tiles is kept in a small table by place, emptied as they heal. It is never saved.

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public enum Strike
{
    /// <summary>There was nothing there to strike.</summary>
    Nothing,

    /// <summary>The tool is too weak for it: nothing was taken.</summary>
    TooWeak,

    /// <summary>It was hurt and still stands.</summary>
    Hurt,

    /// <summary>It broke, and left what it leaves.</summary>
    Broke,
}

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

    /// <summary>Every tile that has been struck and has not healed, with how much of its health is left, from 0 to 1: for the client to show.</summary>
    public IEnumerable<(int X, int Y, double Left)> Hurt
    {
        get
        {
            foreach (var (place, state) in struck)
            {
                ushort tile = s.World.GetTile(place.Layer, place.X, place.Y);
                if (tile != Tiles.None) yield return (place.X, place.Y, state.Left / (double)Tiles.Of(tile).Health);
            }
        }
    }

    /// <summary>What a strike would land on at a tile: its wall if it has one, else its object. Nothing if neither can be dug.</summary>
    public (TileLayer Layer, TileKind Kind)? TargetAt(int x, int y)
    {
        ushort wall = s.World.GetTile(TileLayer.Wall, x, y);
        if (wall != Tiles.None) return Tiles.Of(wall).Health > 0 ? (TileLayer.Wall, Tiles.Of(wall)) : null;
        ushort obj = s.World.GetTile(TileLayer.Object, x, y);
        return obj != Tiles.None && Tiles.Of(obj).Health > 0 ? (TileLayer.Object, Tiles.Of(obj)) : null;
    }

    /// <summary>How much of its health the thing at a tile has left, from 0 to 1: 1 if it has not been struck.</summary>
    public double HealthLeft(int x, int y)
    {
        if (TargetAt(x, y) is not { } target) return 1;
        return struck.TryGetValue((target.Layer, x, y), out Struck? state) ? state.Left / (double)target.Kind.Health : 1;
    }

    /// <summary>One strike at a tile with some harm.</summary>
    public Strike Strike(int x, int y, int harm)
    {
        if (TargetAt(x, y) is not { } target) return Sim.Strike.Nothing;
        (TileLayer layer, TileKind kind) = target;
        double cx = (x + 0.5) * World.TS, cy = (y + 0.5) * World.TS;
        if (harm <= kind.Threshold)
        {
            s.Sound("too-hard-" + kind.Family, cx, cy);
            return Sim.Strike.TooWeak;
        }

        if (!struck.TryGetValue((layer, x, y), out Struck? state)) struck[(layer, x, y)] = state = new Struck { Left = kind.Health };
        state.Left -= harm - kind.Threshold;
        state.Since = 0;
        if (state.Left > 0)
        {
            s.Sound("dig-" + kind.Family, cx, cy);
            return Sim.Strike.Hurt;
        }

        s.World.SetTile(layer, x, y, Tiles.None); // the table's entry goes with the tile
        s.Sound("break-" + kind.Family, cx, cy);
        if (Items.Named(kind.Drops) is { } item && kind.DropCount > 0) s.Drops.Burst(item.Id, kind.DropCount, cx, cy);
        return Sim.Strike.Broke;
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
