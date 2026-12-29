// The trinkets for the dark of the caves (Trinkets.cs is the hub; decision 0211): a glove that sets torches down as its wearer walks, a canary that sings of ore nobody can see, and a stone that takes warmth from any fire. Each looks about it now and then, by the
// count of ticks, and none asks chance.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Trinkets
{
    /// <summary>Every how many ticks the glove looks, and how far from the next light it sets one down, in tiles.</summary>
    public const int LightsEvery = 9;
    public const double LightsApart = 6.5;

    /// <summary>From how far off the canary knows of ore, in tiles; and every how many ticks it sings, of what is right there and of what is as far as that.</summary>
    public const int SingsWithin = 9, SingsSoonest = 54, SingsLatest = 170;

    /// <summary>How near a fire warms the stone, in tiles.</summary>
    public const double WarmsWithin = 3;

    // When the canary may sing again: what it does decides nothing, so it is not saved.
    long singsAt;

    void StepDark()
    {
        Player player = s.Player;
        if (!player.Alive) return;
        if (s.TickNo % LightsEvery == 0 && player.Walking && player.Bag.Has(Trick.Lights)) SetsDown(player);
        if (s.TickNo >= singsAt && player.Bag.Has(Trick.Sings)) Listens(player);
    }

    // A torch out of the bag on to the ground beside them, if it is dark there and nothing burns near: beside a wall rather than in the open, and never in front of them.
    void SetsDown(Player player)
    {
        if (player.Bag.CountInSlots(Items.Torch) == 0) return;
        int px = Num.FloorToInt(player.Body.X / TS), py = Num.FloorToInt(player.Body.Y / TS);
        if (s.Census.Lit(px, py) || BurnsNear(player.Body.X, player.Body.Y, LightsApart)) return;
        (int wayX, int wayY) = player.Heading switch { Heading.East => (1, 0), Heading.West => (-1, 0), Heading.South => (0, 1), _ => (0, -1) };
        TileKind torch = Tiles.Of(Tiles.Torch);
        (int X, int Y)? best = null;
        int most = int.MinValue;
        for (int dy = -1; dy <= 1; dy++)
            for (int dx = -1; dx <= 1; dx++)
            {
                if (dx == 0 && dy == 0 || dx * wayX + dy * wayY > 0 || !s.Building.CanPlace(torch, px + dx, py + dy)) continue;
                int walls = 0;
                foreach ((int ox, int oy) in Beside) walls += s.World.IsWall(px + dx + ox, py + dy + oy) ? 1 : 0;
                int worth = 4 * walls - (dx * wayX + dy * wayY < 0 && dx * wayY == 0 && dy * wayX == 0 ? 3 : 0);
                if (worth > most) (most, best) = (worth, (px + dx, py + dy));
            }
        if (best is not { } at || !s.Building.Place(torch, at.X, at.Y)) return;
        player.Bag.TakeOut(Items.Torch, 1, player.Slot);
        Tell(TrinketMoment.Lights, (at.X + 0.5) * TS, (at.Y + 0.5) * TS);
    }

    static readonly (int, int)[] Beside = [(0, -1), (-1, 0), (1, 0), (0, 1)];

    // Whether anything that gives light by fire stands within so many tiles.
    bool BurnsNear(double x, double y, double tiles)
    {
        int x0 = Num.FloorToInt(x / TS - tiles), x1 = Num.FloorToInt(x / TS + tiles), y0 = Num.FloorToInt(y / TS - tiles), y1 = Num.FloorToInt(y / TS + tiles);
        for (int ty = y0; ty <= y1; ty++)
            for (int tx = x0; tx <= x1; tx++)
            {
                if (!Tiles.Of(s.World.GetTile(TileLayer.Object, tx, ty)).Fire) continue;
                double dx = (tx + 0.5) * TS - x, dy = (ty + 0.5) * TS - y;
                if (dx * dx + dy * dy <= tiles * tiles * TS * TS) return true;
            }
        return false;
    }

    /// <summary>True while the player stands close enough to a fire for a warm stone to take from it.</summary>
    internal bool ByFire => BurnsNear(s.Player.Body.X, s.Player.Body.Y, WarmsWithin);

    // The nearest ore that lies in the rock with rock on every side of it, and is not to be seen.
    void Listens(Player player)
    {
        int px = Num.FloorToInt(player.Body.X / TS), py = Num.FloorToInt(player.Body.Y / TS), least = int.MaxValue;
        (int X, int Y) at = default;
        for (int dy = -SingsWithin; dy <= SingsWithin; dy++)
            for (int dx = -SingsWithin; dx <= SingsWithin; dx++)
            {
                int far = dx * dx + dy * dy, x = px + dx, y = py + dy;
                if (far >= least || far > SingsWithin * SingsWithin || Tiles.OreOf(s.World.GetTile(TileLayer.Wall, x, y)) == OreOf.None) continue;
                bool hidden = true;
                foreach ((int ox, int oy) in Beside) hidden &= s.World.IsWall(x + ox, y + oy);
                if (hidden) (least, at) = (far, (x, y));
            }
        if (least == int.MaxValue)
        {
            singsAt = s.TickNo + 20;
            return;
        }
        singsAt = s.TickNo + SingsSoonest + (int)((SingsLatest - SingsSoonest) * Math.Sqrt(least) / SingsWithin);
        Tell(TrinketMoment.Sings, (at.X + 0.5) * TS, (at.Y + 0.5) * TS);
    }
}
