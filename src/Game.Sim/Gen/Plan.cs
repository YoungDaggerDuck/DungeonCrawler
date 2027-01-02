// The plan of a world (engine guide §8.8): made once, from the seed. It says where the chambers of the first
// area are, which passages join them, what lives where, and where the first area's structures stand (Plan.Sites.cs).
// Chunks are then made from the seed, the plan and their position alone (ChunkGen.cs), so they come out the same in
// any order.
//
// What generation places is kept here as lists, so that the simulation can ask without searching.
//
// Everything a seed decides is drawn from Mulberry32 and Hash, in whole numbers, and no sine or cosine is
// taken anywhere, so a plan is the same on every machine.

using Engine;
using Game.Content;

namespace Game.Gen;

/// <summary>A chamber: an open blob round a tile, of a radius in tiles. A slate one has stone ground.</summary>
public sealed record Chamber(int X, int Y, int Radius, bool Slate);

/// <summary>A passage from one tile to another by way of a bend, so many tiles wide.</summary>
public sealed record Passage(int X0, int Y0, int BendX, int BendY, int X1, int Y1, int Width);

/// <summary>A creature to be put in the world when its chunk is first made.</summary>
public sealed record Spawn(ushort Creature, int X, int Y);

public sealed partial class Plan
{
    /// <summary>
    /// Goes up whenever generation is changed on purpose, from the range of the milestone that changes it
    /// (decision 0050: milestone 12 takes 4 to 19, milestone 13 20 to 39, milestone 14 40 to 59, as decision 0062
    /// amends it; milestone 16 60 to 79, decision 0070). The golden worlds are made again with
    /// it, and a world opens only in the version that began it. 2: rimstone past the first area, roots and loose
    /// stones, and the start room's own (decision 0037). 3: the start room's four roots and five loose stones,
    /// changed after a build of 2 with two roots was published (0037). 4: the band of rimstone, the ring of
    /// mossdeep and cinderways, and the great wall (decisions 0046 and 0047). 5: the ring's glowcaps, roots and
    /// stones, and what lives there (decision 0049). 6: the ring's own ways, which join its caves and cross its
    /// borders (decision 0047). 20: two shrines in the first area, laid into letters, their doors joined to its
    /// passages (decisions 0052 and 0053). 21: plots past the first area, with hollows, doors on their edges and
    /// passages joining them (decision 0053). 22: structures in plots: a shrine in one plot of mossdeep in six. 23: a warren grown in one plot of
    /// cinderways in three; passages keep a tile off what a structure lays, not off its whole rectangle. 24: a barrow of pieces joined
    /// at their doors in one plot of mossdeep in four. 25: two gates out of the first area, sealed with rimstone,
    /// their ways out through the band into the ring (decision 0054). 26: what a structure is built to hold, its
    /// biome's native creature at each of its places for one (decision 0052). 27: milestone 12's review fixes merged in.
    /// 28: the first review of milestone 13: passages only where they can be walked; clearings before doors and open
    /// ground round structures; gates a tile further out, their bearings further apart, always both; stone floors for
    /// the gate and the barrow (decisions 0052 to 0054). 29: its second look: the open ground round a structure in bays
    /// that touch it in a few places, never in a pocket it walls in; a door on the floor inside it.
    /// 40: the biomes' life rules retired: generation puts only what a place is built to hold, its chambers' creatures
    /// and its structures' guardians; ordinary creatures come of themselves (decision 0062). 41: milestone 13's review
    /// fixes (28 and 29) merged in under 40. 60: natural places (decision 0070): the pond, in the first area and in one
    /// plot of mossdeep in three; the bays round a structure draw their place, distance and radius apart. 61: the glade
    /// in the first area, the meadow and the grove in mossdeep, the skywell in cinderways. 62: milestone 16's review (review
    /// 1, S1): a ringed place's depth counted round, not square; a meadow's lone trees, boulders, bushes and tall grass; a
    /// skywell's broader pool, its fanleaves. 63: review 2, N1: a ringed place's one-tile spurs of water or sky given up to
    /// the band outside. Milestone 17's range is 80 to 99 (decision 0080). 80: strewing by rules of nature: a ringed
    /// place draws one number, its nature, and every strewn line draws from a generator of its own, so each place stands
    /// on another spot with its old shape and doors, and what is strewn in it falls on other tiles. 81: the meadow's and the
    /// glade's trees by rule: spruces in stands with their young, birches, a golden stand, broad trees spaced, an open middle.
    /// 82: what grows among them by rule. 83: the meadow's pool. 84: amber caps. 85: twice the trees, the pool a capsule.
    /// 86: half as many flowers again, the rarer colours first (art round 24). 87: trees and bushes back toward the owner's
    /// first picture, a quarter of a screen dark under them (art round 25). 100: back to tiles (decision 0088; milestone 18 takes 100 to 119), a third as
    /// much undergrowth and flowers in a meadow, one thing to a tile with grass between. 101: a pool is a run of blobs
    /// along a wandering path, made one that reads as water, so no two are alike (decision 0089). 102: the meadow's and the
    /// glade's trees only the owner's broadleaf and birch, each kind to a side of the place (decision 0090). 103: the meadow's
    /// fallen logs over two tiles, one to three of them (decision 0091). 104: the meadow's and the glade's flowers the owner's
    /// starbloom and sunburst alone, a single bloom each. 105: their tall grasses, the owner's five (decision 0093).
    /// 106: darker grass and bare earth in patches (decision 0095). 107: fewer pads on a pool, one group of two or three in a
    /// meadow and one pad in a pond (the owner's word; decision 0102). 108: five to seven palms round a skywell (decision 0103). 109: a
    /// skywell's shore of sand three tiles wide, its palms on it, fanleaves and reeds at its water (decision 0104). 110: its spring laid as
    /// a pond is, a run of blobs in the sand, the palms round it (decision 0105). 111: no
    /// fanleaves nor reeds at a skywell's water (the owner's word). 112: the skywell sand to its rock and broader
    /// (decision 0108). 120: three temples in every world, each laid before anything else of its plot (decision 0120; milestone 19 takes 120 to 139). 121: no lotus in the temple's basin, no tree in its fallen wing. 160: Amberhollow and its tavern
    /// (decision 0140; milestone 21 takes 160 to 179). 161: its hearth, its mole, its fire, its stalls, its tubs and its court made anew (decision 0154). 162: its donkey's stall.
    /// 200: the world is an island (decision 0160; milestone 23 takes 200 to 219): past the rimstone its lands share it by a field and run into one another,
    /// sand lies along its shore but for where rock stands in the sea, and round it the sea goes from shallows to the dark; the great wall is gone.
    /// 201: the coast's own rock near the water and behind a beach, the caves closed at a shore with no beach and no more opened behind one, rock and rocks standing in the shallows, bare pebbles and rocks by
    /// handfuls on the sand (decision 0163). 202: crags over two tiles among the rocks in the shallows, and the strand's boulders and pebbles the same stone (decision 0164).
    /// 203: valleys, open to the sky: one from each gate of home, others by chance, some down to the sea; structures keep off them (decision 0165).
    /// 204: what the sea has washed up on the strand and in the shallows, and what lies hidden at it (decision 0168).
    /// 205: grottos in the rock behind the beaches, a chest in each; no chest under water nor in the open sand any more, clams far rarer (decision 0169).
    /// 220 and 221: the lands run together, and what lies where they meet (decisions 0173, 0175 and 0176; milestone 24 takes 220 to 239).
    /// 240: harder rock in masses, in layers, with hollows in them (decisions 0180 to 0183; milestone 25 takes 240 to 259); a plot's middle held for its broad places; sandstone round an oasis (decision 0185).
    /// 260: ore in the rock's own blocks and in lumps on the floors of caves (decision 0187; milestone 26 takes 260 to 279).
    /// 313: the first cave of a world grown out of its seed, with roots, loose stones and torches in it, and nobody (decision 0248).
    /// 314: no house of yesterday and no place of five fires (decision 0254).
    /// </summary>
    public const int GenVersion = 320;

    /// <summary>The first area is a disc of this many tiles round the world's centre. Beyond it is rimstone, which no pick yet made breaks (decision 0037).</summary>
    public const int Radius = WorldShape.Centre;

    public int Seed { get; }

    /// <summary>The tables the world is generated from, resolved (decision 0046), and the map of its biomes they make (decision 0047).</summary>
    public WorldTables Tables { get; }
    public BiomeRules Rules { get; }
    public BiomeMap Map { get; }

    /// <summary>The structures of the tables, resolved (decision 0052).</summary>
    public StructureRules Structures { get; }

    /// <summary>The tile the player starts on: the world's centre.</summary>
    public (int X, int Y) Start => (0, 0);

    /// <summary>The cave every game begins in, with where the player stands in its middle (StartRoom.cs, decision 0248).</summary>
    public StartRoom Room { get; }

    public IReadOnlyList<Chamber> Chambers { get; }
    public IReadOnlyList<Passage> Passages { get; }
    public IReadOnlyList<Spawn> Spawns { get; }

    /// <summary>Torches generation stands in the chambers, by tile. (The start room has its own.)</summary>
    public IReadOnlySet<(int X, int Y)> Torches { get; }

    /// <summary>
    /// The structures the plan places, as they are laid (Plan.Sites.cs): those of the first area, in the order of the
    /// table. What was placed, not what is there now: that is read from the tiles.
    /// </summary>
    public IReadOnlyList<Laid> Placed { get; }

    /// <summary>
    /// The clearings before the doors of the structures placed (Clearing.cs): blobs the Ways pass opens in the first
    /// area as it opens chambers, two to a door whose way out is ground there. The open ground round each structure is
    /// asked of it (Laid.Hugs: its bays).
    /// </summary>
    public IReadOnlyList<Chamber> Clearings { get; }

    /// <summary>The key places (Plan.Keys.cs, decision 0054): the gates out of the first area. Their structures are in Placed too.</summary>
    public IReadOnlyList<Key> Keys { get; }

    /// <summary>
    /// The plots past the first area, planned when first asked for and kept as a cache (Plots.cs, decision 0053): the
    /// plan's own, never saved, never deciding anything by what it holds.
    /// </summary>
    public Plots Plots { get; }

    /// <summary>The valleys of its island (Vales.cs, decision 0165): walked out of the seed as tiles ask after them, and kept; none in a world with no island or no valleys.</summary>
    public Vales? Vales { get; }

    /// <summary>The masses of harder rock in its land (Masses.cs, decision 0181), laid as tiles ask after them, and kept; none in a world with no island or no masses.</summary>
    public Masses? Masses { get; }

    /// <summary>Where goblins have come ashore (Landings.cs, decision 0258); none in a world that is no island.</summary>
    public Landings? Landings { get; }

    /// <summary>What the sea has brought to its shore (Washed.cs, decision 0168), told square by square as tiles ask; none in a world that is no island.</summary>
    public Washed? Washed { get; }

    /// <summary>The grottos in the rock behind its beaches (Grottos.cs, decision 0169), told square by square likewise.</summary>
    public Grottos? Grottos { get; }

    /// <summary>The groups of lumps of ore on the floors of its caves (Lumps.cs, decision 0187), told square by square likewise; none in a world with no ore.</summary>
    public Lumps? Lumps { get; }

    /// <summary>The chests that lie about in its caves (Caches.cs, decision 0212), told square by square likewise; none in a world whose tables have none.</summary>
    public Caches? Caches { get; }

    /// <summary>The structures there are a set number of in the world (Landmarks.cs, decision 0120).</summary>
    public Landmarks Landmarks { get; }

    /// <summary>And those each isle has a number of (IsleMarks.cs).</summary>
    public IsleMarks IsleMarks { get; }

    /// <summary>
    /// What generation placed that lies in a rectangle of tiles, from (x0, y0) to (x1, y1) inclusive: the plan's own
    /// first, in its order, then each plot's the rectangle touches, plot by plot in reading order. It plans those
    /// plots. What was placed, not what is there now.
    /// </summary>
    public List<Laid> PlacedIn(int x0, int y0, int x1, int y1)
    {
        var found = new List<Laid>();
        foreach (Laid laid in Placed)
            if (laid.X <= x1 && laid.X + laid.Width - 1 >= x0 && laid.Y <= y1 && laid.Y + laid.Height - 1 >= y0) found.Add(laid);
        for (int py = Plots.Of(y0); py <= Plots.Of(y1); py++)
            for (int px = Plots.Of(x0); px <= Plots.Of(x1); px++)
                foreach (Laid laid in Plots.At(px, py).Placed)
                    if (!found.Contains(laid) && laid.X <= x1 && laid.X + laid.Width - 1 >= x0 && laid.Y <= y1 && laid.Y + laid.Height - 1 >= y0) found.Add(laid);
        return found;
    }

    /// <summary>
    /// The kind of the first structure generation placed whose rectangle holds a tile, by its place in the tables, or
    /// -1: the plan's own first, then those of the tile's plot, as PlacedIn finds them for the tile alone. It plans the
    /// plot if it is not planned, so it is a function of the seed and the place, and allocates nothing (decision 0062:
    /// a spawn line that comes only inside a kind of structure asks it).
    /// </summary>
    public int StructureAt(int x, int y)
    {
        // By index: a foreach over a list behind an interface would make an enumerator.
        for (int i = 0; i < Placed.Count; i++)
            if (Holds(Placed[i], x, y)) return Placed[i].Kind;
        IReadOnlyList<Laid> plot = Plots.At(Plots.Of(x), Plots.Of(y)).Placed;
        for (int i = 0; i < plot.Count; i++)
            if (Holds(plot[i], x, y)) return plot[i].Kind;
        return -1;

        static bool Holds(Laid laid, int x, int y) => laid.X <= x && laid.X + laid.Width - 1 >= x && laid.Y <= y && laid.Y + laid.Height - 1 >= y;
    }

    /// <summary>Forgets every plot planned: a seam for tests that planning ahead never changes what happens.</summary>
    public void ForgetPlots() => Plots.Forget();

    /// <summary>How many times a tile has consulted the first area's chambers and passages: a counter for tests that a tile past it never does.</summary>
    public int CentreConsulted { get; internal set; }

    // Each part of the plan draws from a generator of its own, seeded from the world's seed and the part's
    // number (Parts.cs), so that a part added later leaves the numbers drawn by the earlier ones as they were.

    /// <summary>The plan of a seed's world, from the game's own tables or, for a test, from tables of its own.</summary>
    public Plan(int seed, WorldTables? tables = null)
    {
        Seed = seed;
        Tables = tables ?? WorldTables.Game;
        Rules = new BiomeRules(Tables);
        Map = new BiomeMap(Rules, seed);
        for (int z = 0; z < Rules.Zones.Count && Vales == null; z++)
            if (Rules.Zones[z].Kind.Island?.Vales != null && Map.Island != null) Vales = new Vales(this, z);
        Structures = new StructureRules(Tables, Rules);
        Plots = new Plots(this);
        Landmarks = new Landmarks(this);
        IsleMarks = new IsleMarks(this);
        Masses = Masses.Of(this);
        Washed = Washed.Of(this);
        Landings = Landings.Of(this);
        Grottos = Grottos.Of(this);
        if (Rules.Ores.Any(o => o.Lumps.Length > 0)) Lumps = new Lumps(this);
        Caches = Caches.Of(this);
        Room = new StartRoom(seed);
        var random = new Mulberry32(Hash.Mix(seed, Parts.Chambers));

        // Chambers. The candidates are one to a square of a grid, each moved about within its square. Each
        // gets a cost: how far it is from a ring half way out, with a little noise to break ties. The
        // cheapest are taken, in a stable order.
        const int square = 30, reach = 2;
        var candidates = new List<(int Cost, int Order, int X, int Y)>();
        for (int gy = -reach; gy <= reach; gy++)
        {
            for (int gx = -reach; gx <= reach; gx++)
            {
                int x = gx * square + random.Between(-9, 9), y = gy * square + random.Between(-9, 9);
                long far2 = (long)x * x + (long)y * y;
                if (far2 > (Radius - 14) * (Radius - 14) || NearStart(x, y, 12)) continue;
                int far = (int)Math.Sqrt(far2);
                candidates.Add((Math.Abs(far - 50) * 10 + Hash.Below(x, y, seed ^ Parts.ChamberCost, 60), candidates.Count, x, y));
            }
        }
        candidates.Sort(static (a, b) => a.Cost != b.Cost ? a.Cost.CompareTo(b.Cost) : a.Order.CompareTo(b.Order));
        var chambers = new List<Chamber>();
        foreach (var c in candidates.Take(10))
            chambers.Add(new Chamber(c.X, c.Y, random.Between(3, 6), random.Below(3) == 0));
        Chambers = chambers;

        // Passages. Each chamber in turn is joined to the nearest thing already joined: a door of the start
        // room, or a chamber joined before it. So every chamber has a way in that can be walked.
        random = new Mulberry32(Hash.Mix(seed, Parts.Passages));
        var joined = new List<(int X, int Y)>(Room.Outside);
        var passages = new List<Passage>();
        for (int i = 0; i < Room.Doors.Count; i++)
        {
            // Straight out of each of its ways out, clear of all that is kept for it, so that none is a dead end in the rock.
            ((int x, int y), (int ox, int oy)) = (Room.Doors[i], Room.Outside[i]);
            passages.Add(new Passage(x, y, x, y, ox, oy, 2));
        }
        // A passage runs only where the Ways pass opens it, a tile off the start room, and where no bend goes clear a
        // way is sought tile by tile: a chamber is never left out of the cave.
        Joining.Join(random, joined, chambers.Select(c => (c.X, c.Y)), (x, y) => PassageOpens(x, y, []), FirstArea, passages, seek: true);

        // What lives where: one or two to a chamber, and nobody in the first cave (decision 0248).
        random = new Mulberry32(Hash.Mix(seed, Parts.Life));
        var spawns = new List<Spawn>();
        var torches = new HashSet<(int, int)>();
        foreach (Chamber chamber in chambers)
        {
            int count = random.Between(1, 2);
            for (int i = 0; i < count; i++)
                spawns.Add(new Spawn(Creatures.Mossback, chamber.X + random.Between(-1, 1), chamber.Y + random.Between(-1, 1)));
            // Every other chamber has a torch burning in it: something to steer by in the dark.
            if (random.Below(2) == 0) torches.Add((chamber.X + 2, chamber.Y - 2));
        }
        Spawns = spawns;
        Torches = torches;

        // The key places, then the structures of the first area, clear of the chambers and passages and of each other,
        // and the passages to their doors.
        var placed = new List<Laid>();
        var keys = new List<Key>();
        PlaceKeys(placed, keys, chambers, passages);
        PlaceSites(placed, chambers, passages);
        JoinSites(placed, joined, passages);
        var clearings = new List<Chamber>();
        foreach (Laid laid in placed) Clearing.Add(laid, FirstGround, Seed ^ Parts.Clearings, clearings);
        Clearings = clearings;
        Placed = placed;
        Keys = keys;
        Passages = passages;
    }

    // True for ground the Ways pass opens for the plan: in the first area, not in its closing edge.
    bool FirstGround(int x, int y)
    {
        BiomeAt at = Map.At(x, y);
        return at.Zone == 0 && !at.Closing;
    }

    // The square of tiles the first area's passages are sought in.
    static readonly (int, int, int, int) FirstArea = (-Radius, -Radius, Radius, Radius);

    /// <summary>
    /// True for a tile a passage of the first area may run through (Joining.cs): one the Ways pass opens for it, in the
    /// first area and not in its closing edge; not within a tile of the start room, whose walls would cut it; and not
    /// within a tile of what a structure placed writes.
    /// </summary>
    public bool PassageOpens(int x, int y, IReadOnlyList<Laid> placed)
    {
        if (NearStart(x, y, 1) || !FirstGround(x, y)) return false;
        for (int i = 0; i < placed.Count; i++)
            if (placed[i].WritesNear(x, y, 1)) return false;
        return true;
    }

    /// <summary>True within so many tiles of the start room's rectangle.</summary>
    public static bool NearStart(int x, int y, int within) => StartRoom.Within(x, y, within);
}
