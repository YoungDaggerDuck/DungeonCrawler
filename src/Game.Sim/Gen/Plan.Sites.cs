// The plan's structures of the first area (Plan.cs is the hub; decisions 0052 and 0053): each kind of structure with
// a site in a biome of the first area is laid by a generator of its own and placed by cost, as the guide's §8.8 says:
// candidates on a grid moved about inside SitesWithin tiles of the centre, each with a cost (how far it is from a
// ring at SitesFar, and a little noise to break ties), sorted stably, the first that fits taken. One fits if every
// tile of its edge is in its site's biome, it keeps SitesFromStart tiles from the start room and SitesFromWays from
// every chamber and passage as far as their edges can wander, and SitesApart from every structure placed before it.
// Then each of their doors is joined to the cave's ways by version 3's joining (Joining.cs), from a generator of its
// own, by passages that keep off the start room and every structure.
//
// These are laid into the chunks by the Lay pass, and are what a player sees of structures from the start.

using Engine;

namespace Game.Gen;

public sealed partial class Plan
{
    /// <summary>Every tile of a structure of the first area is within this many tiles of the centre.</summary>
    public const int SitesWithin = 88;

    /// <summary>Its cost is least this many tiles from the centre: past the chambers.</summary>
    public const int SitesFar = 64;

    /// <summary>How many tiles a structure of the first area keeps from the start room's rectangle.</summary>
    public const int SitesFromStart = 12;

    /// <summary>How many tiles it keeps from the edges of chambers and passages, as far as they can wander.</summary>
    public const int SitesFromWays = 3;

    /// <summary>How many tiles apart two structures of the first area stand, across or down.</summary>
    public const int SitesApart = 32;

    /// <summary>How many steps out of a structure's door the passage that joins it ends.</summary>
    public const int DoorStep = 3;

    // The squares of the grid candidates are drawn from, and how far a candidate is moved about within its square.
    const int SiteSquare = 12, SiteMoves = 4;

    // How far the edge of a chamber can reach past its radius, and of a passage past half its width (Ways.cs).
    const double ChamberWanders = 1.1, PassageWanders = 0.35 + 0.33;

    // Places the structures of the first area, in the order of the table and of their sites.
    void PlaceSites(List<Laid> placed, IReadOnlyList<Chamber> chambers, IReadOnlyList<Passage> passages)
    {
        int sites = Hash.Mix(Seed, Parts.CentreSites);
        foreach (StructureRule rule in Structures.All)
        {
            int n = 0;
            foreach ((int biome, int count, _) in rule.Sites)
            {
                if (Rules.Biomes[biome].Zone != 0) continue;
                for (int i = 0; i < count; i++, n++)
                {
                    // Each structure from a generator of its own: the seed, its name and how many of it came before.
                    var random = new Mulberry32(Hash.Bits(sites, Hash.Text(rule.Kind.Name), n));
                    string[] letters = Laid.LettersOf(rule, random);
                    int width = letters[0].Length, height = letters.Length;
                    var candidates = new List<(int Cost, int Order, int X, int Y)>();
                    for (int gy = -SitesWithin; gy <= SitesWithin; gy += SiteSquare)
                        for (int gx = -SitesWithin; gx <= SitesWithin; gx += SiteSquare)
                        {
                            int x = gx + random.Between(-SiteMoves, SiteMoves) - width / 2, y = gy + random.Between(-SiteMoves, SiteMoves) - height / 2;
                            if (!WithinSites(x, y) || !WithinSites(x + width - 1, y) || !WithinSites(x, y + height - 1) || !WithinSites(x + width - 1, y + height - 1)) continue;
                            int mx = x + width / 2, my = y + height / 2, far = (int)Math.Sqrt((long)mx * mx + (long)my * my);
                            candidates.Add((Math.Abs(far - SitesFar) * 10 + Hash.Below(mx, my, Seed ^ Parts.SiteCost, 60), candidates.Count, x, y));
                        }
                    candidates.Sort(static (a, b) => a.Cost != b.Cost ? a.Cost.CompareTo(b.Cost) : a.Order.CompareTo(b.Order));
                    foreach ((_, _, int x, int y) in candidates)
                    {
                        if (!SiteFits(biome, x, y, width, height, chambers, passages, placed)) continue;
                        placed.Add(new Laid(rule, letters, x, y, biome, Rules.Biomes[biome]));
                        break;
                    }
                }
            }
        }
    }

    // Joins every door of the structures placed to what is joined already, by passages from a generator of their own.
    void JoinSites(List<Laid> placed, List<(int X, int Y)> joined, List<Passage> passages)
    {
        var outs = new List<(int X, int Y)>();
        foreach (Laid laid in placed)
            foreach (Door door in laid.Doors)
            {
                // A stub out of each door that opens onto the first area (not a gate's way out, into the band), as the
                // start room has, so that a door is never a dead end in the rock.
                (int ox, int oy) = door.Out(DoorStep);
                BiomeAt onto = Map.At(ox, oy);
                if (onto.Zone != 0 || onto.Closing) continue;
                passages.Add(new Passage(door.X, door.Y, door.X, door.Y, ox, oy, 2));
                outs.Add((ox, oy));
            }
        bool Crosses(int x0, int y0, int x1, int y1) =>
            CrossesStart(x0, y0, x1, y1) || Joining.Crosses(x0, y0, x1, y1, (x, y) => placed.Any(p => p.WritesNear(x, y, 1)));
        Joining.Join(new Mulberry32(Hash.Mix(Seed, Parts.CentreWays)), joined, outs, Crosses, passages);
    }

    static bool WithinSites(int x, int y) => (long)x * x + (long)y * y <= (long)SitesWithin * SitesWithin;

    // True if a structure of so many tiles, its first at (x, y), may stand there; a biome of -1 (a key place's) is not asked.
    bool SiteFits(int biome, int x, int y, int width, int height, IReadOnlyList<Chamber> chambers, IReadOnlyList<Passage> passages, List<Laid> placed)
    {
        int x1 = x + width - 1, y1 = y + height - 1;
        if (x1 >= StartRoom.OriginX - SitesFromStart && x < StartRoom.OriginX + StartRoom.Map.Width + SitesFromStart &&
            y1 >= StartRoom.OriginY - SitesFromStart && y < StartRoom.OriginY + StartRoom.Map.Height + SitesFromStart) return false;
        foreach (Laid other in placed)
            if (x1 >= other.X - SitesApart && x < other.X + other.Width + SitesApart && y1 >= other.Y - SitesApart && y < other.Y + other.Height + SitesApart) return false;
        for (int i = x; i <= x1 && biome >= 0; i++)
            if (Map.At(i, y).Biome != biome || Map.At(i, y1).Biome != biome) return false;
        for (int j = y; j <= y1 && biome >= 0; j++)
            if (Map.At(x, j).Biome != biome || Map.At(x1, j).Biome != biome) return false;
        foreach (Chamber chamber in chambers)
            if (FromRect(chamber.X, chamber.Y, x, y, x1, y1) <= chamber.Radius + ChamberWanders + SitesFromWays) return false;
        foreach (Passage passage in passages)
        {
            double clear = passage.Width / 2.0 + PassageWanders + SitesFromWays;
            if (SegmentFromRect(passage.X0, passage.Y0, passage.BendX, passage.BendY, x, y, x1, y1) <= clear ||
                SegmentFromRect(passage.BendX, passage.BendY, passage.X1, passage.Y1, x, y, x1, y1) <= clear) return false;
        }
        return true;
    }

    /// <summary>How far a point is from the nearest tile's middle of a rectangle of tiles, from (x0, y0) to (x1, y1) inclusive.</summary>
    public static double FromRect(double px, double py, int x0, int y0, int x1, int y1)
    {
        double dx = Math.Max(Math.Max(x0 - px, 0), px - x1), dy = Math.Max(Math.Max(y0 - py, 0), py - y1);
        return Math.Sqrt(dx * dx + dy * dy);
    }

    /// <summary>
    /// How far a line from (ax, ay) to (bx, by) is from a rectangle of tiles' middles, (x0, y0) to (x1, y1) inclusive:
    /// none if it crosses it; else the nearest of its ends to the rectangle and of the rectangle's corners to it.
    /// </summary>
    public static double SegmentFromRect(double ax, double ay, double bx, double by, int x0, int y0, int x1, int y1)
    {
        // Liang and Barsky's clipping: the part of the line inside the rectangle, if any.
        double dx = bx - ax, dy = by - ay, t0 = 0, t1 = 1;
        bool inside = true;
        foreach ((double p, double q) in (ReadOnlySpan<(double, double)>)[(-dx, ax - x0), (dx, x1 - ax), (-dy, ay - y0), (dy, y1 - ay)])
        {
            if (p == 0)
            {
                if (q < 0) inside = false;
                continue;
            }
            double t = q / p;
            if (p < 0) t0 = Math.Max(t0, t);
            else t1 = Math.Min(t1, t);
        }
        if (inside && t0 <= t1) return 0;
        double near = Math.Min(FromRect(ax, ay, x0, y0, x1, y1), FromRect(bx, by, x0, y0, x1, y1));
        foreach ((int cx, int cy) in (ReadOnlySpan<(int, int)>)[(x0, y0), (x1, y0), (x0, y1), (x1, y1)])
            near = Math.Min(near, Ways.FromSegment(cx, cy, ax, ay, bx, by));
        return near;
    }
}
