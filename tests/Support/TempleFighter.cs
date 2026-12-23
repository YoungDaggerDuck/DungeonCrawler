// Somebody who knows how the waking stone is freed (milestone 19): asked each tick, it says where to go, where to aim, what to hold and whether to strike, from what a player sees: the hands and the tile
// they choose, the hump in the moss, the signs that flash. WakingTests plays the whole fight with it by intents, to hold that it can be won with a stone pick and some torches; the film of it plays the
// same with keys in the window. It walks round what stands in the way (a flood over the tiles) and never into a tile it knows is about to be struck.

using Engine;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Tests;

public sealed class TempleFighter(GameSession s, double notices = 0)
{
    // How long a sign has been there to see before it does anything about it, in seconds: nobody is as quick as the rule.
    readonly double notices = notices;

    const int TS = World.TS;

    /// <summary>What it wants of this tick: a push either way, a place to aim at, an item to hold and whether to use it.</summary>
    public record struct Wish(double X, double Y, double AimX, double AimY, ushort Item, bool Use);

    readonly Dictionary<(int, int), (int, int)> came = [];
    readonly Queue<(int, int)> next = new();
    readonly HashSet<(int, int)> shun = [];

    // Where it goes between two of the stone's doings, so that it does not stand like a post.
    int side = 1;
    double wait;

    double Px => s.Player.Body.X;
    double Py => s.Player.Body.Y;
    (int X, int Y) Tile => (Num.FloorToInt(Px / TS), Num.FloorToInt(Py / TS));

    static double Far(double ax, double ay, double bx, double by) => Math.Sqrt((ax - bx) * (ax - bx) + (ay - by) * (ay - by));

    public Wish Next()
    {
        wait = Math.Max(0, wait - GameSession.Tick);
        if (s.Waking.State is not { } st) return Look(0, -20);
        shun.Clear();
        foreach (Wave wave in st.Waves)
            if (wave.For >= notices && wave.For < Waking.StandsUntil(s.Waking.LineOf(wave.From, wave.To).Length))
                foreach ((int dx, int dy) in s.Waking.LineOf(wave.From, wave.To)) shun.Add((st.HomeX + dx, st.HomeY + dy));
        foreach (StoneHand hand in st.Hands)
            if (hand.Act == HandAct.Aims && hand.For >= notices || hand.Act == HandAct.Falls)
            {
                shun.Add((hand.TileX, hand.TileY));
                if (Waking.Shakes(hand))
                    foreach ((int dx, int dy) in Waking.Beside) shun.Add((hand.TileX + dx, hand.TileY + dy));
            }
        // Off a tile that is about to be struck, before anything else.
        if (Off() is { } away) return away;
        return st.Act switch
        {
            StoneAct.Stirs => Go(st.X + 30, st.Y + 26, st.X, st.Y - 14),
            StoneAct.Rises or StoneAct.Reels or StoneAct.Drinks => Go(st.X + 34 * side, st.Y + 34, st.X, st.Y - 14),
            StoneAct.Fists => Fists(st),
            StoneAct.Bows or StoneAct.Strands => Mask(st),
            StoneAct.Dives or StoneAct.Slides or StoneAct.Heaves or StoneAct.Bursts or StoneAct.Stamps => Moss(st),
            StoneAct.Hungers or StoneAct.Hops or StoneAct.Feeds => Hunger(st),
            _ => Go(st.X + 40, st.Y + 44, st.X, st.Y - 14),
        };
    }

    // The nearest tile that is safe, if this one is not.
    Wish? Off()
    {
        Body body = s.Player.Body;
        bool on = false;
        foreach ((int x, int y) in shun) on |= body.Covers(x, y);
        if (!on) return null;
        (double X, double Y)? best = null;
        double nearest = double.MaxValue;
        (int tx, int ty) = Tile;
        for (int y = ty - 3; y <= ty + 3; y++)
            for (int x = tx - 3; x <= tx + 3; x++)
            {
                if (shun.Contains((x, y)) || !Open(x, y)) continue;
                double cx = (x + 0.5) * TS, cy = (y + 0.5) * TS, far = Far(Px, Py, cx, cy);
                if (far < nearest) (nearest, best) = (far, (cx, cy));
            }
        return best is { } to ? Look(to.X - Px, to.Y - Py) : null;
    }

    bool Open(int x, int y)
    {
        if (Body.Blocked(s.World, x, y)) return false;
        if (s.Waking.State is { } st && st.Act is not (StoneAct.Stirs or StoneAct.Dives or StoneAct.Slides or StoneAct.Heaves))
        {
            double cx = (x + 0.5) * TS, cy = (y + 0.5) * TS;
            if (cx > st.X - Waking.HalfWide - 5 && cx < st.X + Waking.HalfWide + 5 && cy > st.Y - Waking.Deep - 5 && cy < st.Y + 4) return false;
        }
        return true;
    }

    // One hand at a time: wait before the stone, off the tile when it is chosen, and to the cuff when the hand sticks.
    Wish Fists(WakingState st)
    {
        StoneHand? hand = null;
        foreach (StoneHand h in st.Hands)
            if (h.Act is not (HandAct.Rests or HandAct.Returns) && hand is not { Act: HandAct.Sticks, Cuff: > 0, Again: 0 }) hand = h;
        if (hand is { Act: HandAct.Sticks, Cuff: > 0, Again: 0 })
        {
            side = hand.X > st.X ? 1 : -1;
            return Strike(hand.X + (Px < hand.X ? -17 : 17), hand.Y - 3, hand.X, hand.Y - 9, hand.X, hand.Y - 9);
        }
        if (hand != null && Far(Px, Py, hand.X, hand.Y) < 30 && hand.Up < 30) return Go(Px + (Px - hand.X), Py + (Py - hand.Y) + 0.1, st.X, st.Y - 14);
        return Go(st.X + side * -26, st.Y + 46, st.X, st.Y - 14);
    }

    // Its mask is in reach, or about to be: to its foot, and strike.
    Wish Mask(WakingState st) => Strike(st.X + (Px < st.X ? -7 : 7), st.Y + 9, st.X, st.Y - 12, st.X, st.Y - 12);

    // A torch in hand, set down beside the hump as it comes: the moss draws back from over it. Out from under it when it heaves.
    Wish Moss(WakingState st)
    {
        double hx = st.X, hy = st.Y - 6, far = Far(Px, Py, hx, hy);
        if (st.Act == StoneAct.Heaves && st.For >= notices || st.Act == StoneAct.Bursts)
        {
            double dx = Px - hx, dy = Py - hy;
            if (far < 1) (dx, dy) = (side, 0.3);
            return far < 40 ? Go(Px + dx / Math.Max(far, 1) * 40, Py + dy / Math.Max(far, 1) * 40, hx, hy, Items.Torch) : Look(0, 0) with { AimX = hx, AimY = hy, Item = Items.Torch };
        }
        if (st.Act == StoneAct.Slides && far < 46 && wait <= 0 && s.Player.Bag.SlotOf(Items.Torch) >= 0)
        {
            // The free tile nearest to it that can be reached, and is not under anybody.
            (int X, int Y)? at = null;
            double nearest = double.MaxValue;
            (int ux, int uy) = (Num.FloorToInt(hx / TS), Num.FloorToInt(hy / TS));
            for (int y = uy - 2; y <= uy + 2; y++)
                for (int x = ux - 2; x <= ux + 2; x++)
                {
                    double cx = (x + 0.5) * TS, cy = (y + 0.5) * TS, d = Far(cx, cy, hx, hy);
                    if (Far(cx, cy, Px, Py) > Player.Reach - 2 || !s.Building.CanPlace(Tiles.Of(Tiles.Torch), x, y) || d >= nearest) continue;
                    (nearest, at) = (d, (x, y));
                }
            if (at is { } tile) return Look(0, 0) with { AimX = (tile.X + 0.5) * TS, AimY = (tile.Y + 0.5) * TS, Item = Items.Torch, Use = s.Player.Held.Item == Items.Torch };
        }
        return Go(st.HomeX * TS + 8 + side * 30, st.HomeY * TS + 50, hx, hy, Items.Torch);
    }

    // Out of the lines; and once it has sent its two, a torch where it can be waited for.
    Wish Hunger(WakingState st)
    {
        double homeX = (st.HomeX + 0.5) * TS, homeY = (st.HomeY + 1) * TS;
        if (st.Act == StoneAct.Feeds && Waking.MaskInReach(st)) return Mask2(st);
        bool burns = false;
        for (int y = st.HomeY - 6; y <= st.HomeY + 8; y++)
            for (int x = st.HomeX - 8; x <= st.HomeX + 8; x++) burns |= s.World.GetTile(TileLayer.Object, x, y) == Tiles.Torch;
        if (st.Act is StoneAct.Hops or StoneAct.Feeds) return Go(st.ToX + side * 38, st.ToY + 26, st.X, st.Y - 14);
        if (!burns && st.Turn >= Waking.WavesBetween && s.Player.Bag.SlotOf(Items.Torch) >= 0)
        {
            (int tx, int ty) = Tile;
            for (int k = 0; k < 9; k++)
            {
                (int x, int y) = (tx + (k % 3 - 1), ty + (k / 3 - 1));
                if (y <= st.HomeY + 1 || shun.Contains((x, y)) || !s.Building.CanPlace(Tiles.Of(Tiles.Torch), x, y)) continue;
                return Look(0, 0) with { AimX = (x + 0.5) * TS, AimY = (y + 0.5) * TS, Item = Items.Torch, Use = s.Player.Held.Item == Items.Torch };
            }
        }
        // In the middle of a tile, so that a line through the next one passes by.
        return Go(homeX + side * 32, homeY + 56, st.X, st.Y - 14);
    }

    // Beside the torch it is bent over.
    Wish Mask2(WakingState st) => Strike(st.X + (Px < st.X ? -24 : 24), st.Y + 10, st.X, st.Y - 10, st.X, st.Y - 10);

    // To a place, the pick in hand, and strike as soon as what is to be struck is in reach.
    Wish Strike(double x, double y, double aimX, double aimY, double ofX, double ofY)
    {
        Wish wish = Go(x, y, aimX, aimY);
        return wish with { Item = Items.StonePick, Use = s.Player.Held.Item == Items.StonePick && Far(Px, Py, ofX, ofY) < Player.Reach + 3 };
    }

    Wish Look(double dx, double dy) => new(Math.Abs(dx) > 1 ? Math.Sign(dx) : 0, Math.Abs(dy) > 1 ? Math.Sign(dy) : 0, Px + dx, Py + dy - 0.1, Items.StonePick, false);

    // Towards a place by the nearest way round, aiming at another.
    Wish Go(double x, double y, double aimX, double aimY, ushort item = Items.StonePick)
    {
        (int gx, int gy) = (Num.FloorToInt(x / TS), Num.FloorToInt(y / TS));
        if (!Open(gx, gy) || shun.Contains((gx, gy)))
            if (Nearest.Tile(gx, gy, 6, (u, v) => Open(u, v) && !shun.Contains((u, v))) is { } free) (gx, gy, x, y) = (free.X, free.Y, (free.X + 0.5) * TS, (free.Y + 0.5) * TS);
        (int X, int Y) from = Tile;
        if (from != (gx, gy) && Step(from, (gx, gy)) is { } step && step != (gx, gy)) (x, y) = ((step.X + 0.5) * TS, (step.Y + 0.5) * TS);
        double dx = x - Px, dy = y - Py;
        Body body = s.Player.Body;
        // Let go in time to come to rest.
        (dx, dy) = (dx - body.VX / Body.Drag, dy - body.VY / Body.Drag);
        return new Wish(Math.Abs(dx) > 1.5 ? Math.Sign(dx) : 0, Math.Abs(dy) > 1.5 ? Math.Sign(dy) : 0, aimX, aimY, item, false);
    }

    // The tile to step to next on the way from one to another.
    (int X, int Y)? Step((int X, int Y) from, (int X, int Y) to)
    {
        came.Clear();
        next.Clear();
        came[to] = to;
        next.Enqueue(to);
        while (next.Count > 0)
        {
            (int X, int Y) at = next.Dequeue();
            if (at == from) return came[at];
            foreach ((int dx, int dy) in (ReadOnlySpan<(int, int)>)[(0, 1), (1, 0), (0, -1), (-1, 0)])
            {
                (int X, int Y) n = (at.X + dx, at.Y + dy);
                if (came.ContainsKey(n) || Math.Abs(n.X - from.X) > 20 || Math.Abs(n.Y - from.Y) > 20 || (n != from && (!Open(n.X, n.Y) || shun.Contains(n)))) continue;
                came[n] = at;
                next.Enqueue(n);
            }
        }
        return null;
    }
}
