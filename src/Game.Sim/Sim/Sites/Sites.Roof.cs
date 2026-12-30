// The roof of the mother lode (Sites.cs is the hub; decision 0231). So much ore in one room, and it is the ore that holds the roof up. After a few lumps it groans, and dust trickles; then every lump more brings stones down on whoever took it,
// each on a spot one can see coming; and in the end it gives way. There are eight seconds to get out. Then it is down: heaps of rock where the floor was, with what was left of the ore in them, and over the middle of it, where the
// rock is gone, the open sky. Earth and turf came down with it, and what grows in them grows on in the light.

using Engine;
using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Sites
{
    /// <summary>After how much of its ore the roof groans; from when on stones come down; and when it gives way.</summary>
    public const int GroansAt = 3, DropsAt = 5, GivesAt = 13;

    /// <summary>How long a stone is on its way, how near one has to be to be struck, in art pixels, and what that costs; how long the roof takes to come down, in seconds; and what it costs to be under it then.</summary>
    public const double StoneFallsFor = 0.95, StoneReach = 15, StoneHarm = 13, GivesFor = 8, RoofHarm = 34;

    // How often one falls while it gives way, in seconds.
    const double StoneEvery = 0.24;

    readonly List<SiteRoof> roofs = [];
    readonly List<SiteStone> falling = [];

    /// <summary>The roofs that have lost some of what holds them, and the stones on their way down.</summary>
    public IReadOnlyList<SiteRoof> Roofs => roofs;
    public IReadOnlyList<SiteStone> Falling => falling;

    /// <summary>A lump of ore, or a block of it, has been taken away.</summary>
    internal void OreTaken(int x, int y)
    {
        if (Lode(x, y) is not { } room) return;
        (int hx, int hy) = Heart(room);
        if (Tiles.IsSky[s.World.GetTile(TileLayer.Ground, hx, hy)]) return;
        int k = roofs.FindIndex(r => r.X == hx && r.Y == hy);
        if (k < 0)
        {
            roofs.Add(new SiteRoof(hx, hy, 0, -1));
            k = roofs.Count - 1;
        }
        SiteRoof roof = roofs[k] = roofs[k] with { Taken = roofs[k].Taken + 1 };
        if (roof.Gives >= 0) return;
        double px = s.Player.Body.X, py = s.Player.Body.Y;
        if (roof.Taken >= GivesAt)
        {
            roofs[k] = roof with { Gives = 0 };
            s.Sounds.At(Cues.RoofGives, px, py);
            s.Note(new Note(NoteKind.Told, "The roof is coming down. Out!"));
            Tell(SiteMoment.RoofGives, (hx + 0.5) * TS, (hy + 1) * TS);
            return;
        }
        if (roof.Taken == GroansAt) s.Note(new Note(NoteKind.Told, "It groans in the rock overhead. The ore was holding it up"));
        if (roof.Taken < GroansAt) return;
        s.Sounds.At(Cues.RoofGroans, px, py);
        Tell(SiteMoment.RoofGroans, px, py, roof.Taken);
        if (roof.Taken < DropsAt) return;
        // One right where they are, the rest round about, a moment apart.
        for (int i = 0; i <= (roof.Taken - DropsAt) / 2; i++)
            falling.Add(new SiteStone(px + (i == 0 ? 0 : s.Random.Between(-46.0, 46.0)), py + s.Player.Body.HalfH + (i == 0 ? 0 : s.Random.Between(-34.0, 34.0)), -0.25 - 0.22 * i));
    }

    void StepRoofs(double dt)
    {
        for (int k = falling.Count - 1; k >= 0; k--)
        {
            SiteStone was = falling[k], now = was with { For = was.For + dt };
            falling[k] = now;
            if (now.For < StoneFallsFor) continue;
            falling.RemoveAt(k);
            s.Sounds.At(Cues.RoofStone, now.X, now.Y);
            Tell(SiteMoment.RoofStone, now.X, now.Y);
            if (!s.Player.Airborne && Near(s.Player.Body)) s.Fighting.Land(s.Player, new Hit(StoneHarm, 0, 0, null));
            for (int i = s.Mobs.All.Count - 1; i >= 0; i--)
                if (s.Mobs.All[i] is { Alive: true } mob && Near(mob.Body)) s.Fighting.Land(mob, new Hit(StoneHarm, 0, 0, null));
            // What is left of it lies there.
            int tx = Num.FloorToInt(now.X / TS), ty = Num.FloorToInt((now.Y - 1) / TS);
            if (s.Random.Below(3) == 0 && Wayfinding.Open(s.World, tx, ty) && s.World.GetTile(TileLayer.Object, tx, ty) == Tiles.None && s.World.GetTile(TileLayer.Floor, tx, ty) == Tiles.None)
                s.World.SetTile(TileLayer.Object, tx, ty, s.Random.Below(2) == 0 ? Tiles.LooseStones : Tiles.StoneChips);

            bool Near(in Body body) => Math.Abs(body.X - now.X) < StoneReach && Math.Abs(body.Y + body.HalfH - now.Y) < StoneReach;
        }
        for (int k = roofs.Count - 1; k >= 0; k--)
        {
            SiteRoof was = roofs[k];
            if (was.Gives < 0) continue;
            SiteRoof now = roofs[k] = was with { Gives = was.Gives + dt };
            if (Lode(now.X, now.Y) is not { } room)
            {
                roofs.RemoveAt(k);
                continue;
            }
            if (now.Gives >= GivesFor)
            {
                roofs.RemoveAt(k);
                ComesDown(room, now);
                continue;
            }
            int beat = (int)(now.Gives / StoneEvery);
            if (beat == (int)(was.Gives / StoneEvery)) continue;
            // One in three where somebody is, the rest anywhere in the room.
            List<(int X, int Y)> floors = Floors(room);
            (double X, double Y) at = beat % 3 == 0 && Lode(Num.FloorToInt(s.Player.Body.X / TS), Num.FloorToInt(s.Player.Body.Y / TS)) != null
                ? (s.Player.Body.X, s.Player.Body.Y + s.Player.Body.HalfH)
                : floors[s.Random.Below(floors.Count)] is var (fx, fy) ? ((fx + 0.5) * TS + s.Random.Between(-7.0, 7.0), (fy + 0.7) * TS + s.Random.Between(-6.0, 6.0)) : default;
            falling.Add(new SiteStone(at.X, at.Y, 0));
            if (beat % 7 == 0) s.Sounds.At(Cues.RoofGives, (now.X + 0.5) * TS, (now.Y + 0.5) * TS);
        }
    }

    // It is down. What was taken for the middle of the room lies under the sky; round it heaps of rock, and in them the ore that nobody took.
    void ComesDown(Laid room, SiteRoof roof)
    {
        List<(int X, int Y)> floors = Floors(room);
        (int hx, int hy) = (roof.X, roof.Y);
        var rubble = new HashSet<(int X, int Y)>();
        for (int i = floors.Count / 13; i > 0; i--)
        {
            (int cx, int cy) = floors[s.Random.Below(floors.Count)];
            double reach = s.Random.Between(1.0, 2.1);
            foreach ((int x, int y) in floors)
                if ((x - cx) * (x - cx) + (y - cy) * (y - cy) <= reach * reach && !Under(x, y, 1.45)) rubble.Add((x, y));
        }
        foreach ((int x, int y) in floors)
        {
            ushort lies = s.World.GetTile(TileLayer.Object, x, y);
            if (Under(x, y, 1))
            {
                // Under the hole: earth and turf from above, and what grew in it.
                s.World.SetTile(TileLayer.Ground, x, y, Hash.Below(x, y, 0x501D, 100) < 64 ? Tiles.SkyGrass : Tiles.SkyEarth);
                if (lies != Tiles.None && !(lies is Tiles.LooseStones or Tiles.StoneChips)) continue;
                int roll = Hash.Below(x, y, 0x501E, 100), kind = Hash.Below(hx, hy, 0x501F + roll % 2, Tiles.FlowerKinds.Length);
                ushort grows = roll < 14 ? Tiles.FlowerKinds[kind] : roll < 32 ? Tiles.StemKinds[kind] : roll < 48 ? Tiles.CutGrass : roll < 56 ? Tiles.TallGrass : roll < 62 ? Tiles.LooseStones : Tiles.None;
                s.World.SetTile(TileLayer.Object, x, y, grows);
                continue;
            }
            if (!rubble.Contains((x, y)) || Somebody(x, y) || Tiles.IsBroad[lies] && !Tiles.IsLump(lies) || s.World.GetTile(TileLayer.Floor, x, y) != Tiles.None)
            {
                if (lies == Tiles.None && s.Random.Below(4) == 0 && !Somebody(x, y)) s.World.SetTile(TileLayer.Object, x, y, s.Random.Below(3) == 0 ? Tiles.LooseStones : Tiles.StoneChips);
                continue;
            }
            // (A great lump is two tiles: what is left of it when half of it is buried is the smaller one.)
            bool ore = Tiles.IsLump(lies);
            if (ore && Tiles.Of(lies).Wide == 2)
            {
                int other = x + (s.World.GetState(TileLayer.Object, x, y) == 0 ? 1 : -1);
                if (s.World.GetTile(TileLayer.Object, other, y) == lies) s.World.SetTile(TileLayer.Object, other, y, Tiles.Named(Tiles.Of(lies).Leaves)!.Id);
            }
            s.World.SetTile(TileLayer.Object, x, y, Tiles.None);
            s.World.SetTile(TileLayer.Wall, x, y, ore ? Tiles.SlateIron : Tiles.SlateWall);
        }
        // A trunk that came down with it, where there is room for one.
        foreach ((int x, int y) in floors.OrderBy(t => Hash.Below(t.X, t.Y, 0x5020, 1000)).ThenBy(t => t))
            if (Under(x, y, 0.8) && Under(x + 1, y, 0.8) && Free(x, y) && Free(x + 1, y))
            {
                s.World.SetTile(TileLayer.Object, x, y, Tiles.LogShortWest);
                s.World.SetTile(TileLayer.Object, x + 1, y, Tiles.LogShortEast);
                break;
            }
        falling.Clear();
        double at = (hx + 0.5) * TS, foot = (hy + 1) * TS;
        s.Sounds.At(Cues.RoofFalls, at, foot);
        Tell(SiteMoment.RoofFalls, at, foot, floors.Count);
        (int px, int py) = (Num.FloorToInt(s.Player.Body.X / TS), Num.FloorToInt(s.Player.Body.Y / TS));
        if (floors.Contains((px, py))) s.Fighting.Land(s.Player, new Hit(RoofHarm, 0, 0, null));
        for (int i = s.Mobs.All.Count - 1; i >= 0; i--)
            if (s.Mobs.All[i] is { Alive: true } mob && floors.Contains((Num.FloorToInt(mob.Body.X / TS), Num.FloorToInt(mob.Body.Y / TS)))) s.Fighting.Land(mob, new Hit(2 * RoofHarm, 0, 0, null));
        s.Note(new Note(NoteKind.Told, "The roof is down, and there is the sky"));

        bool Under(int x, int y, double wider)
        {
            double ax = (x - hx) / (3.3 * wider), ay = (y - hy) / (2.5 * wider);
            return ax * ax + ay * ay < 1.08 - 0.004 * Hash.Below(x, y, 0x501C, 100);
        }

        bool Somebody(int x, int y)
        {
            if (Math.Abs(s.Player.Body.X / TS - x - 0.5) < 1.6 && Math.Abs(s.Player.Body.Y / TS - y - 0.5) < 1.6) return true;
            foreach (Mob mob in s.Mobs.All) if (mob.Alive && Math.Abs(mob.Body.X / TS - x - 0.5) < 1.3 && Math.Abs(mob.Body.Y / TS - y - 0.5) < 1.3) return true;
            return false;
        }

        bool Free(int x, int y) => (s.World.GetTile(TileLayer.Object, x, y) is Tiles.None or Tiles.CutGrass or Tiles.LooseStones) && Tiles.IsSky[s.World.GetTile(TileLayer.Ground, x, y)] && !Somebody(x, y);
    }

    // The mother lode a tile lies in, or whose wall it is of.
    Laid? Lode(int x, int y)
    {
        if (s.Generation.Plan is not { Masses: { } masses } plan) return null;
        for (int k = 0; k < 5; k++)
        {
            (int dx, int dy) = k switch { 0 => (0, 0), 1 => (0, 1), 2 => (0, -1), 3 => (1, 0), _ => (-1, 0) };
            if (masses.HollowAt(x + dx, y + dy) is { } hollow && hollow.Rule.Kind.Name == Structures.MotherLode) return hollow.Laid(plan);
        }
        return null;
    }

    static List<(int X, int Y)> Floors(Laid room)
    {
        var floors = new List<(int X, int Y)>();
        for (int y = 0; y < room.Height; y++)
            for (int x = 0; x < room.Width; x++)
                if (room.Rows[y][x] != Letters.Keep && room.Rows[y][x] != 'R') floors.Add((room.X + x, room.Y + y));
        return floors;
    }

    /// <summary>The tile of a room that lies the farthest from its walls.</summary>
    public static (int X, int Y) Heart(Laid room)
    {
        List<(int X, int Y)> floors = Floors(room);
        var set = new HashSet<(int X, int Y)>(floors);
        (int X, int Y) best = floors[0];
        double most = -1;
        foreach ((int x, int y) in floors)
        {
            double least = 99;
            for (int j = -7; j <= 7; j++)
                for (int i = -7; i <= 7; i++)
                    if (!set.Contains((x + i, y + j))) least = Math.Min(least, i * i + 1.7 * j * j);
            if (least > most) (most, best) = (least, (x, y));
        }
        return best;
    }
}
