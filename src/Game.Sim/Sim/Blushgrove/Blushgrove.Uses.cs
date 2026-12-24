// What can be used in the Blushgrove from where one stands (Blushgrove.cs is the hub; the owner: "Click E to pick up fire, click E to light alter (og click the thing itself?)"). Everything there that answers is offered here once, with how it is now: whether it can be
// used, where its foot is, how far off it may be used from and how large it is seen. From that come both ways of using it: E uses the nearest, the one looked at before one behind one's back; a click uses the one it falls on. The client shows the first with a
// line of light round it and the key over it.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Blushgrove
{
    /// <summary>How far off a thing clicked on itself may be, in art pixels: as far as a tool reaches.</summary>
    public const double ClickReach = Player.Reach * World.TS;

    /// <summary>How fast one wades into the spring or goes to the cushion, and how often a heart comes back in the water, in seconds.</summary>
    public const double WadePace = 62, SpringMends = 0.5;

    // One look through all of it: for the nearest to where one stands, or for the one a pointer is on.
    ref struct Search
    {
        public bool Pointed;
        public double AimX, AimY, PX, PY, FaceX, FaceY, Least;
        public GroveUse Best;

        public void Offer(GroveSpot spot, int index, double x, double y, double wide, double high, double reach)
        {
            double dx = x - PX, dy = y - PY, far = Math.Sqrt(dx * dx + dy * dy), much;
            if (Pointed)
            {
                if (far > Math.Max(ClickReach, reach) || Math.Abs(AimX - x) > wide / 2 || AimY > y + 4 || AimY < y - high) return;
                much = Math.Abs(AimX - x) + Math.Abs(AimY - (y - high / 2)) * 0.5;
            }
            else
            {
                if (far > reach) return;
                // What one looks at comes before what is behind one.
                much = far - 7 * (dx * FaceX + dy * FaceY) / Math.Max(1, far);
            }
            if (much >= Least) return;
            (Least, Best) = (much, new GroveUse(spot, index, x, y, wide, high));
        }
    }

    void Offers(GroveState st, ref Search look)
    {
        double ox = st.X * TS, oy = st.Y * TS;
        if (!ManWalks(st))
        {
            (double mx, double my) = ManAt(st);
            look.Offer(GroveSpot.Man, 0, mx, my, 18, 36, st.Man == GroveSeat.Counter ? 48 : 32); // over the counter
        }
        if (st.Tea == 2) look.Offer(GroveSpot.Cup, 0, ox + BlushgrovePlan.Cup.X, oy + BlushgrovePlan.Cup.Y - 4, 12, 14, 42); // over the counter too
        for (int k = 0; k < BlushgrovePlan.Bells.Length; k++) At(st, ref look, GroveSpot.Bell, k, BlushgrovePlan.Bells[k], 26, 46, 23);
        if (Object(st, BlushgrovePlan.Chest) == Tiles.GroveChest) At(st, ref look, GroveSpot.Chest, 0, BlushgrovePlan.Chest, 26, 24, 27);
        if (st.Flame || !AllLit(st)) At(st, ref look, GroveSpot.Hearth, 0, BlushgrovePlan.Hearth, 38, 50, 32);
        if (st.Flame || st.CrumbsFor < 0) At(st, ref look, GroveSpot.Crock, 0, BlushgrovePlan.Crock, 16, 18, 24);
        bool some = false;
        for (int k = 0; k < BlushgrovePlan.Lanterns.Length; k++) some |= !Burns(st, k);
        for (int k = 0; k < BlushgrovePlan.Lanterns.Length; k++)
            if (some && Burns(st, k) != st.Flame && k != IsleLantern) At(st, ref look, GroveSpot.Lantern, k, BlushgrovePlan.Lanterns[k], 18, 36, 25); // a dark one with a flame in hand; or a flame out of one that burns
        if (st.Flame)
        {
            for (int k = 0; k < BlushgrovePlan.Poles.Length; k++)
                if (Object(st, BlushgrovePlan.Poles[k]) == Tiles.GrovePole) At(st, ref look, GroveSpot.Pole, k, BlushgrovePlan.Poles[k], 14, 48, 24);
            if (Object(st, BlushgrovePlan.Altar) == Tiles.GroveAltar) At(st, ref look, GroveSpot.Altar, 0, BlushgrovePlan.Altar, 34, 28, 32);
            for (int k = 0; k < BlushgrovePlan.Papers.Length && !st.Papers; k++) look.Offer(GroveSpot.Papers, k, ox + BlushgrovePlan.Papers[k].X, oy + BlushgrovePlan.Papers[k].Y, 96, 62, 34);
        }
        if (!Awake(st) && AllLit(st))
        {
            (double tx, double ty) = Foot(st, BlushgrovePlan.Old);
            look.Offer(GroveSpot.Tree, 0, tx, ty, 62, 90, 46);
        }
        if (st.Flame) return;
        look.Offer(GroveSpot.Cushion, 0, ox + BlushgrovePlan.Cushion.X, oy + BlushgrovePlan.Cushion.Y, 22, 14, 25);
        int px = Num.FloorToInt(look.PX / TS), py = Num.FloorToInt(look.PY / TS);
        for (int j = -2; j <= 2; j++)
            for (int i = -2; i <= 2; i++)
            {
                int x = px + i, y = py + j;
                if (s.World.GetTile(TileLayer.Object, x, y) == Tiles.GroveTea) look.Offer(GroveSpot.Tea, (y - st.Y) * BlushgrovePlan.Wide + x - st.X, (x + 0.5) * TS, (y + 1) * TS - 5, 16, 24, 23);
                if (s.World.GetTile(TileLayer.Ground, x, y) == Tiles.GroveSpring) look.Offer(GroveSpot.Spring, 0, (x + 0.5) * TS, (y + 0.5) * TS, 16, 12, 25);
            }
    }

    static void At(GroveState st, ref Search look, GroveSpot spot, int index, (int X, int Y) tile, double wide, double high, double reach)
    {
        (double x, double y) = Foot(st, tile);
        look.Offer(spot, index, x, y, wide, high, reach);
    }

    GroveUse Nearest(GroveState st)
    {
        if (st.Sits != 0) return default;
        Player player = s.Player;
        var look = new Search { PX = player.Body.X, PY = player.Body.Y, Least = double.MaxValue };
        (look.FaceX, look.FaceY) = player.Heading switch { Heading.North => (0.0, -1.0), Heading.East => (1.0, 0.0), Heading.West => (-1.0, 0.0), _ => (0.0, 1.0) };
        Offers(st, ref look);
        return look.Best;
    }

    /// <summary>What a pointer at a place in the world is on, of all that can be used now from where the player stands; nothing if it is on none of it.</summary>
    public GroveUse? Pointed(double aimX, double aimY)
    {
        if (State is not { Sits: 0 } st || !Here || s.Giving.Now != null) return null;
        var look = new Search { Pointed = true, AimX = aimX, AimY = aimY, PX = s.Player.Body.X, PY = s.Player.Body.Y, Least = double.MaxValue };
        Offers(st, ref look);
        return look.Best.Spot == GroveSpot.None ? null : look.Best;
    }

    /// <summary>Uses something, as Nearest or Pointed gave it. It says whether anything came of it.</summary>
    public bool Use(in GroveUse use)
    {
        if (State is not { } st || !Here || st.Sits != 0) return false;
        Player player = s.Player;
        player.LookTo(use.X - player.Body.X, use.Y - player.Body.Y);
        switch (use.Spot)
        {
            case GroveSpot.Man:
                MeetMan(st);
                break;
            case GroveSpot.Cup:
                (st.Tea, st.TeaFor) = (3, 0);
                player.Mend(CupMends);
                Tell(GroveMoment.Drinks, player.Body.X, player.Body.Y);
                break;
            case GroveSpot.Tea:
                (int X, int Y) at = (use.Index % BlushgrovePlan.Wide, use.Index / BlushgrovePlan.Wide);
                Set(st, at, Tiles.GroveTeaPicked);
                if (player.Bag.Add(Items.TeaLeaves, 1) > 0) s.Drops.Burst(Items.TeaLeaves, 1, use.X, use.Y);
                else s.Note(new Note(NoteKind.Took, Item: Items.TeaLeaves, Count: 1));
                Tell(GroveMoment.Picks, use.X, use.Y);
                break;
            case GroveSpot.Crock:
                (double fx, double fy) = Pixel(st, BlushgrovePlan.Feeding);
                if (st.Flame && !st.Boats)
                {
                    (st.Boats, st.BoatsFor) = (true, 0);
                    Tell(GroveMoment.LightsSet, fx, fy);
                }
                else if (st.CrumbsFor < 0)
                {
                    st.CrumbsFor = 0;
                    Tell(GroveMoment.Crumbs, fx, fy);
                }
                else return false;
                break;
            case GroveSpot.Spring:
                (st.Sits, st.SitsFor, st.OutFor, st.FromX, st.FromY) = (1, 0, -1, player.Body.X, player.Body.Y);
                Tell(GroveMoment.StepsIn, use.X, use.Y);
                break;
            case GroveSpot.Cushion:
                (st.Sits, st.SitsFor, st.OutFor, st.FromX, st.FromY) = (2, 0, -1, player.Body.X, player.Body.Y);
                Tell(GroveMoment.SitsDown, use.X, use.Y);
                break;
            case GroveSpot.Bell:
                Ring(st, use.Index);
                break;
            case GroveSpot.Chest:
                Set(st, BlushgrovePlan.Chest, Tiles.GroveChestOpen);
                Tell(GroveMoment.ChestOpens, use.X, use.Y);
                if ((st.Gave & Robe) == 0)
                {
                    st.Gave |= Robe;
                    s.Giving.Give(Items.BlossomRobe, use.X, use.Y - 10);
                }
                break;
            case GroveSpot.Hearth:
                if (st.Flame) PutOut(st);
                else TakeFlame(st, use.X, use.Y - 14);
                break;
            case GroveSpot.Lantern:
                if (st.Flame) Light(st, use.Index);
                else TakeFlame(st, use.X, use.Y - 18);
                break;
            case GroveSpot.Pole:
                int pair = use.Index / 2;
                Set(st, BlushgrovePlan.Poles[pair * 2], Tiles.GrovePoleLit);
                Set(st, BlushgrovePlan.Poles[pair * 2 + 1], Tiles.GrovePoleLit);
                Tell(GroveMoment.CordLit, use.X, use.Y, pair);
                break;
            case GroveSpot.Papers:
                st.Papers = true;
                Tell(GroveMoment.PapersLit, use.X, use.Y);
                break;
            case GroveSpot.Altar:
                Set(st, BlushgrovePlan.Altar, Tiles.GroveAltarLit);
                Tell(GroveMoment.AltarLit, use.X, use.Y);
                FoxAppears(st);
                break;
            case GroveSpot.Tree:
                Set(st, BlushgrovePlan.Old, Tiles.OldCherryAwake);
                (st.WakesFor, st.Papers, st.Flame) = (0, true, false);
                Tell(GroveMoment.TreeWakes, use.X, use.Y);
                break;
            default: return false;
        }
        return true;
    }

    // A flame in hand; and with it, the first time, the evening comes.
    void TakeFlame(GroveState st, double x, double y)
    {
        st.Flame = true;
        if (!st.Evening && !Awake(st)) Turn(st);
        Tell(GroveMoment.FlameTaken, x, y);
    }

    // In the spring or on the cushion: led there from where they stood, and back there again as soon as they mean to go.
    void Sitting(GroveState st, in PlayerInput input, double dt)
    {
        if (st.Sits == 0) return;
        Player player = s.Player;
        (double x, double y) = Pixel(st, st.Sits == 1 ? BlushgrovePlan.InSpring : BlushgrovePlan.Cushion);
        double dx = x - st.FromX, dy = y - st.FromY, takes = Math.Max(dt, Math.Sqrt(dx * dx + dy * dy) / WadePace);
        if (st.OutFor >= 0)
        {
            st.OutFor += dt;
            double u = Math.Min(1, st.OutFor / takes);
            player.Lead(x - dx * u, y - dy * u);
            if (u < 1) return;
            (st.Sits, st.SitsFor, st.OutFor) = (0, 0, -1);
            return;
        }
        double before = st.SitsFor;
        st.SitsFor += dt;
        double v = Math.Min(1, st.SitsFor / takes);
        player.Lead(st.FromX + dx * v, st.FromY + dy * v);
        if (v < 1) return;
        player.LookTo(0, 1);
        bool goes = input.InteractPressed || Math.Abs(input.MoveX) + Math.Abs(input.MoveY) > 0.3;
        if (goes && st.SitsFor > takes + 0.35)
        {
            st.OutFor = 0;
            Tell(st.Sits == 1 ? GroveMoment.StepsOut : GroveMoment.GetsUp, x, y);
            return;
        }
        // The water gives hearts back, one after the other.
        if (st.Sits != 1 || player.Health >= player.MaxHealth || Math.Floor((st.SitsFor - takes) / SpringMends) <= Math.Floor(Math.Max(0, before - takes) / SpringMends)) return;
        player.Mend(Player.PerHeart);
        Tell(GroveMoment.Mends, x, y - 12);
    }
}
