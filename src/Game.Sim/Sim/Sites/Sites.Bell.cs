// The great bell (Sites.cs is the hub; decision 0234). Whoever pulls its rope sends one deep note through the rock, and the rock answers: as the note comes to it, all ore, every chest and every place there is within forty tiles is heard, seen for
// some seconds through whatever lies between, and put on the map. But it is heard by everything else as well: whatever sleeps or stands about within twenty tiles comes to see. Then it hums for three minutes, and will not be rung before it is still.

using Engine;
using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Sites
{
    /// <summary>How fast its note goes, in tiles a second; how far it is of use, and how far off it wakes what is there, in tiles; how long it hums; and after how long its hum is heard again and again.</summary>
    public const double BellGoes = 12, BellHumsFor = 180, BellHumsAgain = 2.1;
    public const int BellHeard = 40, BellWakes = 20, BellHums = 3;

    readonly List<SiteBell> bells = [];

    /// <summary>The bells that still hum.</summary>
    public IReadOnlyList<SiteBell> Bells => bells;

    /// <summary>For how long the bell over a tile has been humming, in seconds; less than none for one at rest.</summary>
    public double HumsFor(int x, int y)
    {
        for (int k = 0; k < bells.Count; k++) if (bells[k].X == x && bells[k].Y == y) return bells[k].For;
        return -1;
    }

    bool PullsRope(int x, int y)
    {
        double fx = (x + 0.5) * TS, fy = (y + 1) * TS;
        if (HumsFor(x, y) >= 0)
        {
            s.Sounds.At(Cues.BellHums, fx, fy, 0.5);
            s.Note(new Note(NoteKind.Told, "It still hums. Let it come to rest"));
            return true;
        }
        bells.Add(new SiteBell(x, y, 0));
        s.Sounds.At(Cues.BellStrikes, fx, fy);
        Tell(SiteMoment.BellRings, fx, fy);
        s.Note(new Note(NoteKind.Told, "The rock answers. It is all on your map"));
        return true;
    }

    void StepBells(double dt)
    {
        for (int k = bells.Count - 1; k >= 0; k--)
        {
            SiteBell was = bells[k], now = was with { For = was.For + dt };
            bells[k] = now;
            if (now.For >= BellHumsFor)
            {
                bells.RemoveAt(k);
                continue;
            }
            double from = was.For * BellGoes, to = Math.Min(BellHeard, now.For * BellGoes);
            if (from < BellHeard) Hears(now.X, now.Y, from, to, was.For <= 0);
            int hum = (int)(now.For / BellHumsAgain);
            if (hum is > 0 and <= BellHums && hum != (int)(was.For / BellHumsAgain)) s.Sounds.At(Cues.BellHums, (now.X + 0.5) * TS, (now.Y + 1) * TS, 1.0 - 0.25 * hum);
        }
    }

    // What the note comes to between two distances: put on the map, or woken.
    void Hears(int bx, int by, double from, double to, bool first)
    {
        int reach = (int)Math.Ceiling(to);
        for (int dy = -reach; dy <= reach; dy++)
        {
            double out2 = to * to - dy * dy, in2 = from * from - dy * dy;
            if (out2 < 0) continue;
            int outer = (int)Math.Floor(Math.Sqrt(out2)), inner = first ? 0 : in2 < 0 ? 0 : (int)Math.Floor(Math.Sqrt(in2)) + 1;
            for (int dx = inner; dx <= outer; dx++)
            {
                Told_(bx + dx, by + dy);
                if (dx > 0) Told_(bx - dx, by + dy);
            }
        }
        for (int k = 0; k < s.Mobs.All.Count; k++)
        {
            Mob mob = s.Mobs.All[k];
            double mx = mob.Body.X / TS - bx - 0.5, my = mob.Body.Y / TS - by - 0.5, far = Math.Sqrt(mx * mx + my * my);
            if (far >= from && far < to && far < BellWakes && mob.Alive && mob.State == MobState.Idle && mob.Side == Side.Wild) mob.Enter(MobState.Chase);
        }
        // And the places: each as the note comes to its middle.
        if (s.Generation.Plan is not { } plan) return;
        foreach (Laid laid in plan.PlacedIn(bx - reach, by - reach, bx + reach, by + reach))
        {
            double lx = laid.X + laid.Width / 2.0 - bx - 0.5, ly = laid.Y + laid.Height / 2.0 - by - 0.5, far = Math.Sqrt(lx * lx + ly * ly);
            var place = new ChartPlace(plan.Structures.All[laid.Kind].Kind.Name, laid.X, laid.Y, laid.Width, laid.Height);
            if (far >= from && far < to && !s.Chart.Knows(place)) s.Chart.Tell(place);
        }
    }

    void Told_(int x, int y)
    {
        ushort wall = s.World.GetTile(TileLayer.Wall, x, y), thing = wall == Tiles.None ? s.World.GetTile(TileLayer.Object, x, y) : wall;
        if (Answers(wall, thing, s.World.GetState(TileLayer.Object, x, y))) s.Chart.Draw(x, y, thing);
    }

    /// <summary>Whether what is on a tile answers the bell: ore in a wall or on the floor, and a chest nobody has opened.</summary>
    public static bool Answers(ushort wall, ushort thing, byte state) => wall != Tiles.None ? Tiles.OreOf(wall) != OreOf.None : Tiles.IsLump(thing) || Tiles.IsHomeChest(thing) && Tiles.SealOf(state) >= 0;
}
