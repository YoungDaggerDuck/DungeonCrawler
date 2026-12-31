// The cave every game begins in, grown out of the seed (decision 0248). Until then it was a hall written by hand, the same in every world, with a fence to shoot over and a creature in a pen; the owner, 31 December 2026: "Starting room should not have a fence? A little more random layout perhaps?
// But always some branches/roots and rocks."
//
// It is a few lobes run together round the world's middle, where the player stands, with three ways out on three of its four sides, in the cave's own rock and on its own floor. In it:
//   roots along its walls, five to seven, to cut for wood, and loose stones, six to eight, most of them round the foot of a pillar of stone too hard for a first pick: always enough for a workbench and a stone pick, so that no new player is ever stuck, whatever the
//   cave round it holds (decision 0037);
//   a lump of earth that stands in it, to dig, and earth in its walls;
//   torches at its walls, so that all of it can be seen.
// Nothing lives in it: what there is to fight is met farther in.
//
// It is made once with the plan. What it does not say of the rectangle it lies in is the cave's. Nothing else lies loose on what is its own (Lay.cs).

using Engine;
using Game.Content;

namespace Game.Gen;

public sealed class StartRoom
{
    /// <summary>The rectangle it lies in, in the world's tiles: what the plan keeps chambers, structures and passages off.</summary>
    public const int OriginX = -15, OriginY = -11, Width = 31, Height = 23;

    // What a tile of the rectangle is: the cave's own, floor, rock of the cave's own kind, a pillar of stone or of earth, and what lies or stands on the floor.
    const char Cave = '?', Floor = '.', Rock = '#', StoneRock = 's', EarthRock = 'e', Root = 'r', Loose = 'o', Torch = 't';

    // How far within the rectangle its floor stays, so that a way out leads three tiles through rock; how many tiles of floor it has; and how thick the rock is that is closed round it.
    const int Inset = 3, Least = 105, Most = 185, Thick = 2, Tries = 40;

    // Twelve ways round, a twelfth of a turn apart, as shares of a step across and down.
    static readonly (double X, double Y)[] Ways = [(1, 0), (0.866, 0.5), (0.5, 0.866), (0, 1), (-0.5, 0.866), (-0.866, 0.5), (-1, 0), (-0.866, -0.5), (-0.5, -0.866), (0, -1), (0.5, -0.866), (0.866, -0.5)];
    static readonly (int X, int Y)[] Beside = [(0, -1), (1, 0), (0, 1), (-1, 0)];

    readonly char[] tiles = new char[Width * Height];
    readonly List<(int X, int Y)> doors = [], outside = [], roots = [], stones = [], torches = [], earth = [], pillar = [];

    /// <summary>The first tile of each of its three ways out, where the cave's passages begin, and a place some steps out of it, clear of the rectangle.</summary>
    public IReadOnlyList<(int X, int Y)> Doors => doors;
    public IReadOnlyList<(int X, int Y)> Outside => outside;

    /// <summary>Where its roots, its loose stones and its torches are, and the earth and the stone that stand in it.</summary>
    public IReadOnlyList<(int X, int Y)> Roots => roots;
    public IReadOnlyList<(int X, int Y)> Stones => stones;
    public IReadOnlyList<(int X, int Y)> Torches => torches;
    public IReadOnlyList<(int X, int Y)> Earth => earth;
    public IReadOnlyList<(int X, int Y)> Pillar => pillar;

    /// <summary>Every tile of its floor, whatever lies on it, row by row.</summary>
    public IEnumerable<(int X, int Y)> Open
    {
        get
        {
            for (int y = 0; y < Height; y++)
                for (int x = 0; x < Width; x++)
                    if (IsOpen(tiles[y * Width + x])) yield return (x + OriginX, y + OriginY);
        }
    }

    public StartRoom(int seed)
    {
        var random = new Mulberry32(Hash.Mix(seed, Parts.StartRoom));
        bool[] shape = Grown(seed, random);
        Array.Fill(tiles, Cave);
        for (int i = 0; i < tiles.Length; i++)
            if (shape[i]) tiles[i] = Floor;
        for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
                if (!shape[y * Width + x] && Near(shape, x, y)) tiles[y * Width + x] = Rock;
        LeadsOut(shape, random);
        Stands(random);
        Lies(random);
        Burns();
    }

    static bool IsOpen(char tile) => tile is Floor or Root or Loose or Torch;
    char At_(int x, int y) => x < 0 || y < 0 || x >= Width || y >= Height ? Cave : tiles[y * Width + x];

    /// <summary>True for a tile the room says something of.</summary>
    public bool Covers(int x, int y) => At_(x - OriginX, y - OriginY) != Cave;

    /// <summary>True within so many tiles of the rectangle it lies in.</summary>
    public static bool Within(int x, int y, int within) => x >= OriginX - within && x < OriginX + Width + within && y >= OriginY - within && y < OriginY + Height + within;

    /// <summary>Lays it at a tile it covers, over what the cave has there.</summary>
    public void Lay(Plan plan, int x, int y, ref Cell cell)
    {
        char tile = At_(x - OriginX, y - OriginY);
        if (tile == Cave) return;
        cell.Laid = true;
        cell.Object = Tiles.None;
        if (IsOpen(tile))
        {
            cell.OpenOnto(cell.Floor);
            cell.Object = tile switch { Root => Tiles.Roots, Loose => Tiles.LooseStones, Torch => Tiles.Torch, _ => Tiles.None };
            // (Roots come out of earth.)
            if (tile == Root) cell.Ground = Tiles.EarthGround;
            return;
        }
        BiomeRule rock = plan.Rules.Biomes[cell.Biome.Biome];
        bool seam = rock.Seam is { } seams && seams.Over(x, y, plan.Seed);
        cell.Open = false;
        (cell.Ground, cell.Wall) = tile switch
        {
            StoneRock => (Tiles.StoneGround, Tiles.StoneWall),
            EarthRock => (Tiles.EarthGround, Tiles.EarthWall),
            _ => seam ? (rock.SeamGround, rock.SeamWall) : (rock.WallGround, rock.Wall),
        };
    }

    // Its floor: a lobe round where the player stands and three or four more about it, with an uneven edge, made one that has no neck a tile wide and no hole. Drawn again until it is neither small nor large.
    static bool[] Grown(int seed, Mulberry32 random)
    {
        var lobes = new List<(double X, double Y, double R)>();
        for (int k = 0; ; k++)
        {
            lobes.Clear();
            lobes.Add((0, 0, 3.6 + 0.8 * random.Next()));
            int many = random.Between(3, 4), way = random.Below(Ways.Length);
            for (int i = 0; i < many; i++)
            {
                (double x, double y) = Ways[(way + Ways.Length * i / many + random.Between(-1, 1) + Ways.Length) % Ways.Length];
                double far = 3.6 + 4.6 * random.Next();
                lobes.Add((x * far * 1.25, y * far * 0.8, 2.6 + 1.7 * random.Next()));
            }
            var shape = new bool[Width * Height];
            for (int y = Inset; y < Height - Inset; y++)
                for (int x = Inset; x < Width - Inset; x++)
                {
                    int wx = x + OriginX, wy = y + OriginY;
                    double wander = 1.7 * (Noise.Fbm((wx + 0.37 * wy) / 3.7, (wy - 0.37 * wx) / 3.7, seed ^ Parts.StartRoomEdge ^ k, 2) - 0.5), deep = double.NegativeInfinity;
                    foreach ((double lx, double ly, double r) in lobes) deep = Math.Max(deep, r - Math.Sqrt((wx - lx) * (wx - lx) + (wy - ly) * (wy - ly)));
                    shape[y * Width + x] = deep + wander > 0;
                }
            int tiles = Forms.Ringed.Smoothed(shape, Width, Height);
            bool stands = true;
            for (int y = -1; y <= 1; y++)
                for (int x = -1; x <= 1; x++) stands &= shape[(y - OriginY) * Width + x - OriginX];
            if (stands && tiles is >= Least and <= Most || k == Tries && stands) return shape;
            if (k > Tries) throw new InvalidOperationException("The first cave of a world always has room for whoever begins in it.");
        }
    }

    static bool Near(bool[] shape, int x, int y)
    {
        for (int j = -Thick; j <= Thick; j++)
            for (int i = -Thick; i <= Thick; i++)
                if (Math.Abs(i) + Math.Abs(j) <= Thick + 1 && x + i >= 0 && y + j >= 0 && x + i < Width && y + j < Height && shape[(y + j) * Width + x + i]) return true;
        return false;
    }

    // Three ways out, two tiles broad, straight through the rock on three of its sides.
    void LeadsOut(bool[] shape, Mulberry32 random)
    {
        int without = random.Below(4);
        for (int side = 0; side < 4; side++)
        {
            (int dx, int dy) = Beside[side];
            // Every line across it that way that has floor for two side by side: one of the middle half of them is taken.
            var lines = new List<(int Line, int Edge)>();
            int across = dx == 0 ? Width : Height, along = dx == 0 ? Height : Width;
            for (int line = 0; line + 1 < across; line++)
            {
                int edge = -1;
                for (int k = 0; k < along && edge < 0; k++)
                {
                    int at = dx + dy > 0 ? along - 1 - k : k;
                    (int x, int y) = dx == 0 ? (line, at) : (at, line);
                    if (shape[y * Width + x] && shape[(y + (dx == 0 ? 0 : 1)) * Width + x + (dx == 0 ? 1 : 0)]) edge = at;
                }
                if (edge >= 0) lines.Add((line, edge));
            }
            (int l, int from) = lines[lines.Count / 4 + random.Below(Math.Max(1, lines.Count / 2))];
            if (side == without) continue;
            // (As far as anything of the room's own lies that way, the rock round another lobe too, or it would end in that.)
            int way = dx + dy, last = from, farthest = from + way * (Thick + 1);
            for (int at = farthest; at >= 0 && at < along; at += way)
                if (tiles[(dx == 0 ? at * Width + l : l * Width + at)] != Cave || tiles[(dx == 0 ? at * Width + l + 1 : (l + 1) * Width + at)] != Cave) farthest = at;
            for (int k = 1; k <= Math.Abs(farthest - from); k++)
            {
                last = from + way * k;
                for (int b = 0; b < 2; b++)
                {
                    (int x, int y) = dx == 0 ? (l + b, last) : (last, l + b);
                    if (x >= 0 && y >= 0 && x < Width && y < Height) tiles[y * Width + x] = Floor;
                }
            }
            (int ox, int oy) = dx == 0 ? (l, last) : (last, l);
            doors.Add((ox + OriginX, oy + OriginY));
            outside.Add(dx == 0 ? (l + OriginX, dy < 0 ? OriginY - 3 : OriginY + Height + 2) : (dx < 0 ? OriginX - 3 : OriginX + Width + 2, l + OriginY));
        }
    }

    // How many of the tiles round a tile, and it, are floor with nothing on them, so far each way.
    bool Clear(int x, int y, int far)
    {
        for (int j = -far; j <= far; j++)
            for (int i = -far; i <= far; i++)
                if (At_(x + i, y + j) != Floor) return false;
        return true;
    }

    static int FromStart(int x, int y) => Math.Max(Math.Abs(x + OriginX), Math.Abs(y + OriginY));

    // Every tile of floor for which something holds, as an index.
    List<int> Where(Func<int, int, bool> holds)
    {
        var found = new List<int>();
        for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
                if (tiles[y * Width + x] == Floor && holds(x, y)) found.Add(y * Width + x);
        return found;
    }

    // A pillar of stone and a lump of earth, of one to three tiles, with room to walk round either; what does not fit stands in the wall it is nearest to.
    void Stands(Mulberry32 random)
    {
        foreach (char kind in (char[])[StoneRock, EarthRock])
        {
            List<int> places = Where((x, y) => FromStart(x, y) is >= 4 and <= 9 && Clear(x, y, 2));
            if (places.Count == 0) places = Where((x, y) => FromStart(x, y) >= 4 && Clear(x, y, 1));
            if (places.Count == 0) places = Where((x, y) => FromStart(x, y) >= 2 && Walls(x, y) > 0);
            int at = places[random.Below(places.Count)], many = random.Between(1, 3);
            tiles[at] = kind;
            var stands = new List<int> { at };
            for (int k = 1; k < many; k++)
            {
                (int dx, int dy) = Beside[random.Below(4)];
                int next = at + dy * Width + dx;
                if (tiles[next] != Floor || FromStart(next % Width, next / Width) < 4 || !RoomRound(next, kind)) continue;
                tiles[next] = kind;
                stands.Add(next);
            }
            (kind == EarthRock ? earth : pillar).AddRange(stands.Select(Tile));
        }
    }

    // True if whatever stands round a tile is of one kind, so that nothing new closes a way a tile wide.
    bool RoomRound(int at, char kind)
    {
        for (int j = -1; j <= 1; j++)
            for (int i = -1; i <= 1; i++)
                if (At_(at % Width + i, at / Width + j) is var tile && tile != Floor && tile != kind) return false;
        return true;
    }

    int Walls(int x, int y, char kind = Rock) => Beside.Count(b => At_(x + b.X, y + b.Y) == kind);

    (int X, int Y) Tile(int at) => (at % Width + OriginX, at / Width + OriginY);

    // Roots in two or three handfuls along its walls, and loose stones: some round the foot of the pillar, the others by the walls. Neither lies in a way out nor under the player's feet.
    void Lies(Mulberry32 random)
    {
        int handfuls = random.Between(2, 3), wanted = random.Between(5, 7);
        for (int k = 0; roots.Count < wanted; k++)
        {
            List<int> places = Where((x, y) => FromStart(x, y) >= 2 && Walls(x, y) > 0 && !AtADoor(x, y) && (k >= handfuls + 6 || roots.All(r => Math.Abs(r.X - x - OriginX) + Math.Abs(r.Y - y - OriginY) >= 5)));
            if (places.Count == 0)
            {
                if (k > handfuls + 6) break;
                k = handfuls + 6;
                continue;
            }
            int at = places[random.Below(places.Count)], here = Math.Max(1, (wanted + handfuls - 1) / handfuls);
            for (int n = 0; n < here && roots.Count < wanted; n++)
            {
                tiles[at] = Root;
                roots.Add(Tile(at));
                // The next of the handful: beside this one, by a wall if there is one.
                var beside = new List<int>();
                foreach (bool wall in (bool[])[true, false])
                    foreach ((int dx, int dy) in Beside)
                    {
                        int next = at + dy * Width + dx, x = next % Width, y = next / Width;
                        if (tiles[next] == Floor && FromStart(x, y) >= 2 && !AtADoor(x, y) && (Walls(x, y) > 0 || !wall) && beside.Count < 2) beside.Add(next);
                    }
                if (beside.Count == 0) break;
                at = beside[random.Below(beside.Count)];
            }
        }
        int stonesWanted = random.Between(6, 8), round = random.Between(3, 4);
        while (stones.Count < stonesWanted)
        {
            bool foot = stones.Count < round;
            List<int> places = Where((x, y) => FromStart(x, y) >= 2 && !AtADoor(x, y) && (foot ? Walls(x, y, StoneRock) > 0 : Walls(x, y) > 0 && stones.All(s => Math.Abs(s.X - x - OriginX) + Math.Abs(s.Y - y - OriginY) >= 2)));
            if (places.Count == 0 && foot) { round = stones.Count; continue; }
            if (places.Count == 0) places = Where((x, y) => FromStart(x, y) >= 2 && !AtADoor(x, y));
            if (places.Count == 0) break;
            int at = places[random.Below(places.Count)];
            tiles[at] = Loose;
            stones.Add(Tile(at));
        }
    }

    bool AtADoor(int x, int y) => doors.Any(d => Math.Max(Math.Abs(d.X - x - OriginX), Math.Abs(d.Y - y - OriginY)) <= Thick + 2);

    // Torches, at its walls and at what stands in it if they can be: the first where it lights the player and most else, and each of the next where most is still dark, until nearly all of it is lit.
    void Burns()
    {
        var dark = new HashSet<(int X, int Y)>(Open);
        int enough = dark.Count / 40;
        while (torches.Count < MostTorches && dark.Count > enough)
        {
            (int most, int best) = (0, -1);
            foreach (int at in Where((x, y) => FromStart(x, y) >= 2 && !AtADoor(x, y)))
            {
                (int X, int Y) here = Tile(at);
                if (torches.Count == 0 && !Lights(here, (0, 0), LightsWell - 0.5) || torches.Any(t => Math.Abs(t.X - here.X) + Math.Abs(t.Y - here.Y) < 5)) continue;
                int lights = dark.Count(t => Lights(here, t, LightsWell));
                // (By a wall rather than out on the floor, unless far more is dark there.)
                if (lights > 0 && Walls(at % Width, at / Width) + Walls(at % Width, at / Width, StoneRock) + Walls(at % Width, at / Width, EarthRock) is 1 or 2) lights += 9;
                if (lights > most) (most, best) = (lights, at);
            }
            if (best < 0) return;
            tiles[best] = Torch;
            torches.Add(Tile(best));
            dark.RemoveWhere(t => Lights(torches[^1], t, LightsWell));
        }
    }

    // How far off a torch lights the floor well, in tiles, and how many there are at the most.
    const double LightsWell = 4.7;
    const int MostTorches = 7;

    // True if light goes from one tile to another, no farther off than so many tiles.
    bool Lights((int X, int Y) from, (int X, int Y) to, double far)
    {
        int dx = to.X - from.X, dy = to.Y - from.Y;
        if (dx * dx + dy * dy > far * far) return false;
        int steps = 2 * Math.Max(Math.Abs(dx), Math.Abs(dy));
        for (int k = 1; k < steps; k++)
            if (!IsOpen(At_((int)Math.Floor(from.X + 0.5 + dx * (double)k / steps) - OriginX, (int)Math.Floor(from.Y + 0.5 + dy * (double)k / steps) - OriginY))) return false;
        return true;
    }
}
