// Fire poppies (Sites.cs is the hub; the owner's choice of 29 December 2026). One that is brushed by anybody's feet swells for a moment and spits: whoever stands near is burnt, the player a little, a beast a good deal more, and every ripe one near it goes off after it. So whoever runs through them is past before
// they spit, and what runs after them is not. Shut, they are ripe again in half a minute or so (the growth table's).

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Sites
{
    /// <summary>How long one swells before it spits, in ticks; how far it spits, in tiles; how hard that hits a beast and how hard the player; how far off another goes off with it, and after how many ticks more.</summary>
    public const int SwellsFor = 30, SetsOffAfter = 9;
    public const double SpitsWithin = 1.35, BurnsBeasts = 40, BurnsPlayer = 18, SetsOffWithin = 1.7;

    readonly List<(int X, int Y, long At)> fuses = [];

    /// <summary>Those that swell: each with its tile and the tick at which it spits.</summary>
    public IReadOnlyList<(int X, int Y, long At)> Fuses => fuses;

    void StepPoppies()
    {
        if (s.Player.Alive && !s.Player.IsRavens) Brushes(s.Player.Body);
        IReadOnlyList<Mob> all = s.Mobs.All;
        for (int i = 0; i < all.Count; i++)
            if (all[i].Alive && !all[i].Kind.Flies && all[i].State != MobState.Idle) Brushes(all[i].Body);
        for (int i = fuses.Count - 1; i >= 0; i--)
        {
            if (fuses[i].At > s.TickNo) continue;
            (int x, int y, _) = fuses[i];
            fuses.RemoveAt(i);
            if (s.World.GetTile(TileLayer.Object, x, y) == Tiles.FirePoppy) Spits(x, y);
        }
    }

    void Brushes(in Body body)
    {
        if (body.VX * body.VX + body.VY * body.VY < 100) return;
        int x = Num.FloorToInt(body.X / TS), y = Num.FloorToInt((body.Y + body.HalfH - 2) / TS);
        if (s.World.GetTile(TileLayer.Object, x, y) == Tiles.FirePoppy) Swells(x, y, SwellsFor);
    }

    void Swells(int x, int y, int after)
    {
        foreach ((int fx, int fy, _) in fuses)
            if (fx == x && fy == y) return;
        fuses.Add((x, y, s.TickNo + after));
        s.Sounds.At(Cues.PoppySwells, (x + 0.5) * TS, (y + 1) * TS, 0.7);
        Tell(SiteMoment.PoppySwells, (x + 0.5) * TS, (y + 1) * TS, after);
    }

    void Spits(int x, int y)
    {
        s.World.SetTile(TileLayer.Object, x, y, Tiles.FirePoppyShut);
        double fx = (x + 0.5) * TS, fy = (y + 0.7) * TS, reach = SpitsWithin * TS;
        s.Sounds.At(Cues.PoppySpits, fx, fy);
        Tell(SiteMoment.PoppySpits, fx, (y + 1) * TS);
        void Burns(Being being, double harm)
        {
            double dx = being.Body.X - fx, dy = being.Body.Y - fy, far = Math.Sqrt(dx * dx + dy * dy);
            if (far > reach + being.Body.HalfW) return;
            double push = far < 1e-6 ? 0 : 90 / far;
            s.Fighting.Land(being, new Hit(harm, dx * push, dy * push, null));
        }
        if (s.Player.Alive) Burns(s.Player, BurnsPlayer);
        for (int i = s.Mobs.All.Count - 1; i >= 0; i--)
            if (s.Mobs.All[i] is { Alive: true } mob && !mob.Kind.Critter) Burns(mob, BurnsBeasts);
        // And those near go off after it.
        for (int j = -2; j <= 2; j++)
            for (int i = -2; i <= 2; i++)
                if ((i != 0 || j != 0) && i * i + j * j <= SetsOffWithin * SetsOffWithin && s.World.GetTile(TileLayer.Object, x + i, y + j) == Tiles.FirePoppy) Swells(x + i, y + j, SetsOffAfter + Hash.Below(x + i, y + j, 0x9099, 6));
    }
}
