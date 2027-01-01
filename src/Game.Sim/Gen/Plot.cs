// A plot's plan (decision 0053; Plots.cs is the cache): what a square of Plots.Size tiles past the first area holds,
// from the seed and its place alone, by a generator of its own, Mulberry32(Hash.Bits(px, py, Hash.Mix(seed, "plots"))),
// in this order:
//
//   Doors. Each edge it shares with a neighbour has one door, at a place hashed from the edge alone, so both plots
//     agree on it: from there along the edge, the first place where the tiles on both sides are ground plots plan
//     (Ground: a biome that opens, past the first area, not in a closing edge), kept DoorMargin tiles off the
//     corners. An edge with no such place has none.
//   Its biome: the biome at its middle, or, if that is not ground a plot plans, at the first of its quarters'
//     middles that is.
//   Structures. Each kind that stands in its biome by plots is a candidate one plot in so many, by a hash of the plot
//     and the kind's own salt; the candidates are sorted by a cost hashed the same way, stably, and each is laid by
//     a generator of its own (the seed, the kind's name, the plot) and given up to PlaceTries places inside the plot
//     by Plots.Reach, the first that fits taken: every tile of its edge in a biome it stands in, ground a plot plans a
//     few steps out of each door, StructuresApart from every structure taken, and off every key place's way out.
//   Hollows. The biome's hollows: so many, so large, a few floored with its patch, each wholly inside the plot. One
//     whose middle is not ground a plot plans, or that would come near a structure, is left out.
//   Passages. A stub out of each structure's door, then its doors, its structures' doors, its hollows and where a key
//     place's way out ends in it (Plan.Keys.cs) joined,
//     nearest first, by the plan's joining (Joining.cs), every bend kept inside it and a tile off all its structures
//     lay (a passage may cross a structure's '?', the cave it leaves as it was).
// So nothing it opens or lays reaches more than a passage's half width and wander past its edge, within Plots.Reach,
// and plots agree on nothing but their shared doors. The Ways pass opens what a plot plans as it opens the first
// area's chambers and passages, but never in a band of solid rock; the Lay pass lays its structures.

using Engine;
using Game.Content;
using Game.Gen.Forms;

namespace Game.Gen;

public sealed class Plot
{
    /// <summary>How many tiles a door keeps off the corners of its edge.</summary>
    public const int DoorMargin = 8;

    /// <summary>How many places inside the plot a structure is given, the first that fits taken; and one half as broad as the plot or broader, which few places have room for (a meadow, between the valleys and the border of the lands).</summary>
    public const int PlaceTries = 12, BroadTries = 12;

    /// <summary>And one that stands only on the border of two lands, which goes through few plots and through no more than a part of those: most of these tries look at one tile of the map and no more.</summary>
    public const int BorderTries = 60;

    /// <summary>And one that the world has a set number of (Landmarks.cs), when it was not found so: where two lands run into each other few plots have a broad piece of one of them, and it has to be somewhere near home.</summary>
    public const int GreatTries = 40;

    /// <summary>How far from the line between two plots a door keeps of a structure that lies over both, in tiles.</summary>
    const int DoorsKeep = 12;

    /// <summary>How many tiles apart two structures of a plot stand, across or down.</summary>
    public const int StructuresApart = 4;

    // What it opens lies within this box of tiles; nothing if it opens nothing.
    readonly int boxX0, boxY0, boxX1, boxY1;
    readonly bool opens;

    /// <summary>Where it is, in plots across and down.</summary>
    public int Px { get; }
    public int Py { get; }

    /// <summary>Its first tile, the north-west corner.</summary>
    public int X => Px * Plots.Size;
    public int Y => Py * Plots.Size;

    /// <summary>Its doors, each on its own side of the edge it shares, in the order north, east, south, west.</summary>
    public IReadOnlyList<(int X, int Y)> Doors { get; }

    /// <summary>Its hollows: an open room round a tile, of a radius; one floored with the biome's patch is marked Slate.</summary>
    public IReadOnlyList<Chamber> Hollows { get; }

    /// <summary>The passages that join its doors, its structures' doors and its hollows.</summary>
    public IReadOnlyList<Passage> Passages { get; }

    /// <summary>The clearings before its structures' doors (Clearing.cs), two to a door, blob then lobe.</summary>
    public IReadOnlyList<Chamber> Clearings { get; }

    /// <summary>The structures it places, as they are laid, in the order they were taken.</summary>
    public IReadOnlyList<Laid> Placed { get; }

    /// <summary>
    /// How many tiles its joining tested for a passage: a figure for tests that a plot's work is bounded (PlotTests),
    /// as the biome map's lookups are counted there too.
    /// </summary>
    public int TilesTested { get; }

    /// <summary>The biome it plans for, by its place in the tables; -1 if it holds no ground a plot plans.</summary>
    public int Biome { get; } = -1;

    /// <summary>What is strewn over the valleys that lie in it (ValeStrewing.cs, decision 0165); none if no valley does.</summary>
    public ValeStamp? Vale { get; }

    /// <summary>A plot's plan, from the seed and its place alone.</summary>
    public Plot(Plan plan, int px, int py)
    {
        (Px, Py) = (px, py);
        var doors = new List<(int X, int Y)>();
        var hollows = new List<Chamber>();
        var passages = new List<Passage>();
        var placed = new List<Laid>();
        var clearings = new List<Chamber>();
        (Doors, Hollows, Passages, Placed, Clearings) = (doors, hollows, passages, placed, clearings);
        if (!MayHold(plan, X, Y)) return;
        Vale = ValeStrewing.Of(plan, px, py);
        var random = new Mulberry32(Hash.Bits(px, py, Hash.Mix(plan.Seed, Parts.Plots)));

        int last = Plots.Size - 1;
        if (DoorDown(plan, px, py) is { } north) doors.Add((north, Y));
        if (DoorAcross(plan, px + 1, py) is { } east) doors.Add((X + last, east));
        if (DoorDown(plan, px, py + 1) is { } south) doors.Add((south, Y + last));
        if (DoorAcross(plan, px, py) is { } west) doors.Add((X, west));

        Biome = BiomeOf(plan, X, Y);
        if (Biome >= 0) PlaceStructures(plan, placed);

        if (Biome >= 0 && plan.Rules.Biomes[Biome].Hollows is { } rule)
            for (int i = 0; i < rule.Count; i++)
            {
                // Drawn whole before anything is decided, so a hollow left out moves none after it.
                int radius = random.Between(rule.Smallest, rule.Largest);
                int hx = X + random.Between(radius + 2, last - radius - 2), hy = Y + random.Between(radius + 2, last - radius - 2);
                bool patch = rule.PatchOneIn > 0 && random.Below(rule.PatchOneIn) == 0;
                if (!Ground(plan, hx, hy) || placed.Any(l => Plan.FromRect(hx, hy, l.X, l.Y, l.X + l.Width - 1, l.Y + l.Height - 1) <= radius + Ways.ChamberWanders + 2)) continue;
                hollows.Add(new Chamber(hx, hy, radius, patch));
            }

        // A stub out of each door of a structure, as the start room's doors have, so that a door is never a dead end,
        // and the clearing before it (every door's fits: Fits says so).
        var outs = new List<(int X, int Y)>();
        foreach (Laid laid in placed)
        {
            if (!laid.Doors.All(d => Inside(d.X, d.Y))) continue; // one that lies over two plots is joined by the plot its door is in (decision 0137)
            foreach (Door door in laid.Doors)
            {
                (int ox, int oy) = door.Out(Plan.DoorStep);
                passages.Add(new Passage(door.X, door.Y, door.X, door.Y, ox, oy, 2));
                outs.Add((ox, oy));
            }
            Clearing.Add(laid, (x, y) => Ground(plan, x, y), plan.Seed ^ Parts.Clearings, clearings);
        }

        // And where a key place's way out ends in the plot (decision 0054): joined to its ways like a door.
        List<(int X, int Y)> ends = [.. plan.Keys.Select(k => k.End).Where(e => Inside(e.X, e.Y))];
        List<(int X, int Y)> places = [.. doors, .. outs, .. hollows.Select(h => (h.X, h.Y)), .. ends];
        if (places.Count > 1)
        {
            // Every passage inside the plot, on ground it plans and a tile off its structures; a place no bend joins is
            // a place to join of its own (Joining.cs), so the plot's ways may be more than one. Whether each tile is
            // ground is asked of the map once: 0 not yet, 1 yes, 2 no.
            var ground = new byte[Plots.Size * Plots.Size];
            int tested = 0;
            bool Opens(int x, int y)
            {
                tested++;
                if (!Inside(x, y)) return false;
                for (int i = 0; i < placed.Count; i++)
                    if (placed[i].WritesNear(x, y, 1)) return false;
                int at = (y - Y) * Plots.Size + (x - X);
                if (ground[at] == 0) ground[at] = Ground(plan, x, y) ? (byte)1 : (byte)2;
                return ground[at] == 1;
            }
            Joining.Join(random, [places[0]], places.Skip(1), Opens, (X, Y, X + last, Y + last), passages, roots: true);
            TilesTested = tested;
        }

        // The box round all it opens, as far as their edges can wander.
        (int x0, int y0, int x1, int y1) box = (int.MaxValue, int.MaxValue, int.MinValue, int.MinValue);
        foreach (Chamber h in hollows.Concat(clearings)) box = Grown(box, h.X, h.Y, h.X, h.Y, h.Radius + Ways.ChamberWanders);
        foreach (Laid l in placed)
        {
            (int x0, int y0, int x1, int y1) round = Grown((int.MaxValue, int.MaxValue, int.MinValue, int.MinValue), l.X, l.Y, l.X + l.Width - 1, l.Y + l.Height - 1, Clearing.AroundReach - 1);
            // Of one that lies over the next plot too, no more than this plot is ever asked for: a tile asks its own.
            if (plan.Structures.All[l.Kind].Kind.PlotsAcross > 1) (round.x0, round.x1) = (Math.Max(round.x0, X - Plots.Reach), Math.Min(round.x1, X + last + Plots.Reach));
            box = (Math.Min(box.x0, round.x0), Math.Min(box.y0, round.y0), Math.Max(box.x1, round.x1), Math.Max(box.y1, round.y1));
        }
        foreach (Passage p in passages)
            box = Grown(box, Math.Min(p.X0, Math.Min(p.BendX, p.X1)), Math.Min(p.Y0, Math.Min(p.BendY, p.Y1)), Math.Max(p.X0, Math.Max(p.BendX, p.X1)), Math.Max(p.Y0, Math.Max(p.BendY, p.Y1)), p.Width / 2.0 + Ways.PassageWanders);
        (boxX0, boxY0, boxX1, boxY1) = box;
        opens = hollows.Count > 0 || passages.Count > 0 || placed.Count > 0;
    }

    // A box grown to hold a rectangle of tiles and so far round it.
    static (int, int, int, int) Grown((int X0, int Y0, int X1, int Y1) box, int x0, int y0, int x1, int y1, double by)
    {
        int b = (int)Math.Floor(by) + 1;
        return (Math.Min(box.X0, x0 - b), Math.Min(box.Y0, y0 - b), Math.Max(box.X1, x1 + b), Math.Max(box.Y1, y1 + b));
    }

    /// <summary>True if a tile is inside the plot.</summary>
    public bool Inside(int x, int y) => x >= X && x < X + Plots.Size && y >= Y && y < Y + Plots.Size;

    /// <summary>The farthest any tile it opens or lays lies past its edge, in tiles, across or down (0 if it opens nothing outside).</summary>
    public int Overreach => !opens ? 0 : Math.Max(Math.Max(X - boxX0, boxX1 - (X + Plots.Size - 1)), Math.Max(Y - boxY0, boxY1 - (Y + Plots.Size - 1)));

    /// <summary>
    /// True if what the plot plans opens a tile, the edge of its hollows and passages moved by so much wander (Ways.cs);
    /// patch is set if a hollow floored with the biome's patch covers it.
    /// </summary>
    public bool Opens(Plan plan, int x, int y, double wander, ref bool patch)
    {
        if (!opens || x < boxX0 || x > boxX1 || y < boxY0 || y > boxY1) return false;
        bool open = false;
        for (int i = 0; i < Hollows.Count; i++)
        {
            if (!Ways.Covers(Hollows[i], x, y, wander)) continue;
            open = true;
            patch |= Hollows[i].Slate;
        }
        for (int i = 0; i < Passages.Count && !open; i++)
            open = Ways.Covers(Passages[i], x, y, wander);
        // The ground round its structures, and the clearings before their doors (Clearing.cs).
        for (int i = 0; i < Clearings.Count && !open; i++)
            open = Ways.Covers(Clearings[i], x, y, wander);
        for (int i = 0; i < Placed.Count && !open; i++)
            open = Placed[i].Hugs(x, y, wander);
        return open;
    }

    /// <summary>True for ground plots plan: a tile of a biome that opens, past the first area, not in a closing edge, and where no mass of harder rock is (Masses.cs, decision 0181): a way, a hollow and a structure keep off those.</summary>
    public static bool Ground(Plan plan, int x, int y) => Land(plan, x, y) && !(plan.Masses?.Reaches(x, y) ?? false);

    // The same whatever masses there are: for what the world has a set number of, which is placed before them, and which they keep off.
    static bool Land(Plan plan, int x, int y)
    {
        BiomeAt at = plan.Map.At(x, y);
        return at.Zone != 0 && !at.Closing && plan.Rules.Biomes[at.Biome].Open != null;
    }

    // The door across the edge between plots (e − 1, py) and (e, py): the row it is on, or none.
    static int? DoorAcross(Plan plan, int e, int py)
    {
        int x = e * Plots.Size, span = Plots.Size - 2 * DoorMargin, from = Hash.Below(e, py, plan.Seed ^ Parts.PlotDoorsAcross, span);
        for (int k = 0; k < span; k++)
        {
            int y = py * Plots.Size + DoorMargin + (from + k) % span;
            if (Ground(plan, x - 1, y) && Ground(plan, x, y)) return y;
        }
        return null;
    }

    // The door down the edge between plots (px, e − 1) and (px, e): the column it is on, or none.
    static int? DoorDown(Plan plan, int px, int e)
    {
        int y = e * Plots.Size, span = Plots.Size - 2 * DoorMargin, from = Hash.Below(px, e, plan.Seed ^ Parts.PlotDoorsDown, span);
        for (int k = 0; k < span; k++)
        {
            int x = px * Plots.Size + DoorMargin + (from + k) % span;
            if (Ground(plan, x, y - 1) && Ground(plan, x, y)) return x;
        }
        return null;
    }

    // The biome at the plot's middle, or at the first of its quarters' middles that is ground a plot plans; -1 if none is.
    static int BiomeOf(Plan plan, int x, int y, bool first = false)
    {
        int half = Plots.Size / 2, quarter = Plots.Size / 4;
        foreach ((int dx, int dy) in (ReadOnlySpan<(int, int)>)[(half, half), (quarter, quarter), (half + quarter, quarter), (quarter, half + quarter), (half + quarter, half + quarter)])
            if (first ? Land(plan, x + dx, y + dy) : Ground(plan, x + dx, y + dy)) return plan.Map.At(x + dx, y + dy).Biome;
        return -1;
    }

    /// <summary>
    /// A structure laid where it first fits in the plot at a place, beside what stands there already, if the plot is of a biome; nothing if it is not, or has no room (Landmarks.cs).
    /// </summary>
    internal static Laid? RoomFor(Plan plan, int px, int py, StructureRule rule, int biome, List<Laid> beside, int apart, int harder = 0)
    {
        (int x0, int y0) = (px * Plots.Size, py * Plots.Size);
        // (A small one knows of the masses, which lie by then, and of the broad place its plot is held for: Landmarks.cs.)
        bool small = rule.Kind.Small;
        if (!MayHold(plan, x0, y0) || BiomeOf(plan, x0, y0, first: !small) != biome) return null;
        if (small)
        {
            if (plan.Masses?.Held.Of(px, py) is { } broad) beside.Add(broad);
            return Placing(plan, rule, px, py, biome, beside, apart, GreatRound(plan, px, py), harder);
        }
        for (int k = 1; k < rule.Kind.PlotsAcross; k++)
            if (!MayHold(plan, x0 + k * Plots.Size, y0) || BiomeOf(plan, x0 + k * Plots.Size, y0, first: true) != biome) return null;
        return Placing(plan, rule, px, py, biome, beside, apart, harder: harder);
    }

    /// <summary>
    /// The broad place that a plot has, of these kinds, by its rolls and by who is held for: laid before anything else that stands there by chance, and as if there were no mass of harder rock (HeldPlots.cs). Nothing for a plot that has none, or no room for it.
    /// </summary>
    internal static Laid? Broad(Plan plan, int px, int py, IReadOnlyList<StructureRule> kinds, Func<StructureRule, bool> held)
    {
        (int x, int y) = (px * Plots.Size, py * Plots.Size);
        if (!MayHold(plan, x, y) || BiomeOf(plan, x, y, first: true) is not (>= 0 and var biome)) return null;
        List<Laid>? placed = null, great = null;
        foreach (StructureRule rule in kinds.Where(r => r.Rolls(plan.Seed, px, py, biome) && held(r)).OrderBy(r => Hash.Below(px, py, plan.Seed ^ r.Cost, 1 << 20)).ThenBy(r => r.Index))
            if (Placing(plan, rule, px, py, biome, placed ??= [.. plan.Landmarks.GreatIn(px, py)], StructuresApart, great ??= GreatRound(plan, px, py), offMasses: false) is { } laid) return laid;
        return null;
    }

    // What the world has a set number of, in a plot and in those round it: everything else keeps well off it (Landmarks.Apart), so that no ground lies within the feel of a great place and of another.
    static List<Laid> GreatRound(Plan plan, int px, int py)
    {
        var great = new List<Laid>();
        for (int j = -1; j <= 1; j++)
            for (int i = -1; i <= 1; i++)
                foreach (Laid other in plan.Landmarks.GreatIn(px + i, py + j))
                    if (!great.Contains(other)) great.Add(other);
        return great;
    }

    // A structure laid in a plot by its own generator, where it first fits in so many tries.
    static Laid? Placing(Plan plan, StructureRule rule, int px, int py, int biome, List<Laid> placed, int apart = StructuresApart, List<Laid>? great = null, int harder = 0, bool offMasses = true)
    {
        int room = Plots.Size - 2 * Plots.Reach, broad = rule.Kind.PlotsAcross * Plots.Size - 2 * Plots.Reach;
        var random = new Mulberry32(Hash.Bits(px, py, Hash.Mix(plan.Seed, rule.Generator)));
        // (Looked for again and again, a small one is grown another way each time: Landmarks.cs.)
        if (rule.Kind.Small && harder > 2) random = new Mulberry32(Hash.Bits(px, py, Hash.Mix(plan.Seed + harder, rule.Generator)));
        string[] letters = Laid.LettersOf(rule, random);
        int width = letters[0].Length, height = letters.Length;
        // (None is larger than a plot holds: StructureRules refuses one.)
        for (int t = 0, tries = (rule.OnBorder ? BorderTries : harder > 1 && rule.Kind.Small ? 4 * GreatTries : harder > 0 ? GreatTries : Math.Max(width, height) >= Plots.Size / 2 ? BroadTries : PlaceTries) * rule.Kind.PlotsAcross; t < tries; t++)
        {
            int x = px * Plots.Size + Plots.Reach + random.Below(broad - width + 1), y = py * Plots.Size + Plots.Reach + random.Below(room - height + 1);
            if (rule.OnBorder && plan.Map.At(x + width / 2, y + height / 2) is not { Strewn: true, Coast: 0, Weight: >= BorderLeast }) continue; // well inside the belt where two lands lie strewn in each other
            if (rule.ByShore.To > 0 && (plan.Map.Island?.Shore(x + width / 2, y + height / 2) ?? -1) is var off && (off < rule.ByShore.From || off > rule.ByShore.To)) continue; // so near the sea, and no nearer
            if (rule.Sandy && plan.Map.OffSand(x + width / 2, y + height / 2, Math.Max(width, height) / 2)) continue; // (no oasis by the snow)
            if (InAVale(plan, x, y, x + width - 1, y + height - 1)) continue;                // asked first: it asks nothing of the biome map
            if (great != null && offMasses && (plan.Masses?.Touches(x, y, x + width - 1, y + height - 1, 0) ?? false)) continue; // (what is placed before the masses, with none to keep off yet, they keep off)
            if (!Alone(rule.Kind.Small, x, y, x + width - 1, y + height - 1, placed, apart, great)) continue; // (Fits asks this too; here it spares the map, since most of a full plot is too near something)
            if (!EdgeStands(plan, rule, x, y, x + width - 1, y + height - 1)) continue;      // and this before laying it out, which costs far more
            // Its door is well inside one of its plots, so that what is opened before it is that plot's alone.
            if (rule.Kind.PlotsAcross > 1 && Door.In(letters).Any(d => Num.FloorMod(x + d.X, Plots.Size) is < DoorsKeep or >= Plots.Size - DoorsKeep)) continue;
            var laid = new Laid(rule, letters, x, y, biome, plan.Rules.Biomes[biome], plan.Seed);
            if (!Fits(plan, rule, laid, placed, apart, great, offMasses)) continue;
            if (rule.OnBorder) laid.Lean(rule.Kind, plan.Map, plan.Seed);
            return laid;
        }
        return null;
    }

    // How far toward the other land the caves blend at the middle of a place on a border, at the least (BiomeAt.Weight: a half on the line itself, nothing at the belt's rim).
    const double BorderLeast = 0.2;

    // Places what the world has a set number of and gives this plot, and then the structures of the plot's biome that its rolls give it, cheapest first, each where it first fits.
    void PlaceStructures(Plan plan, List<Laid> placed)
    {
        placed.AddRange(plan.Landmarks.In(Px, Py));
        placed.AddRange(plan.IsleMarks.In(Px, Py));
        List<Laid> great = GreatRound(plan, Px, Py);
        // The broad place it has, which the masses keep off. (Not at the edge of the land round home: there a mass may not have known of it.)
        Laid? broad = plan.Masses?.Held.Of(Px, Py);
        if (broad != null && !plan.Masses!.Touches(broad.X, broad.Y, broad.X + broad.Width - 1, broad.Y + broad.Height - 1, 0) && broad.Doors.All(d => Clearing.Fit(d, (x, y) => Ground(plan, x, y)))) placed.Add(broad);
        var candidates = new List<(int Cost, int Order, StructureRule Rule)>();
        foreach (StructureRule rule in plan.Structures.All)
        {
            if (rule.Index == broad?.Kind || !rule.Rolls(plan.Seed, Px, Py, Biome)) continue;
            candidates.Add((Hash.Below(Px, Py, plan.Seed ^ rule.Cost, 1 << 20), candidates.Count, rule));
        }
        candidates.Sort(static (a, b) => a.Cost != b.Cost ? a.Cost.CompareTo(b.Cost) : a.Order.CompareTo(b.Order));
        foreach ((_, _, StructureRule rule) in candidates)
            if (Placing(plan, rule, Px, Py, Biome, placed, StructuresApart, great) is { } laid) placed.Add(laid);
    }

    // True if every tile of the edge of a rectangle is in a biome a structure stands in.
    static bool EdgeStands(Plan plan, StructureRule rule, int x0, int y0, int x1, int y1)
    {
        for (int i = x0; i <= x1; i++)
            if (!rule.StandsIn(plan.Map.At(i, y0).Biome) || !rule.StandsIn(plan.Map.At(i, y1).Biome)) return false;
        for (int j = y0; j <= y1; j++)
            if (!rule.StandsIn(plan.Map.At(x0, j).Biome) || !rule.StandsIn(plan.Map.At(x1, j).Biome)) return false;
        return true;
    }

    /// <summary>How far a structure keeps from the edge of a valley's sky, in tiles: its rim, how far its edge wanders, and room for the ground round the structure.</summary>
    public const int OffAVale = 6;

    // True if a valley comes within OffAVale tiles of a rectangle: a structure does not stand in one, nor across one, so that a way nobody built is not walled off by what somebody did (decision 0165). Asked of the
    // rectangle's edge, grown so far: a valley is longer than any structure is broad, so one that is in it crosses its edge.
    static bool InAVale(Plan plan, int x0, int y0, int x1, int y1)
    {
        if (plan.Vales is not { } vales) return false;
        (x0, y0, x1, y1) = (x0 - OffAVale, y0 - OffAVale, x1 + OffAVale, y1 + OffAVale);
        for (int i = x0; i <= x1; i++)
            if (vales.At(i, y0).Deep > 0 || vales.At(i, y1).Deep > 0) return true;
        for (int j = y0; j <= y1; j++)
            if (vales.At(x0, j).Deep > 0 || vales.At(x1, j).Deep > 0) return true;
        return false;
    }

    // True if a rectangle keeps off everything that stands beside it, and off what the world has a set number of.
    static bool Alone(bool small, int x0, int y0, int x1, int y1, List<Laid> placed, int apart, List<Laid>? great)
    {
        foreach (Laid other in placed)
        {
            int off = small || other.Small ? Math.Min(apart, StructuresApart) : apart;
            if (x1 >= other.X - off && x0 < other.X + other.Width + off && y1 >= other.Y - off && y0 < other.Y + other.Height + off) return false;
        }
        if (great == null || small) return true;
        foreach (Laid other in great)
            if (x1 >= other.X - Landmarks.Apart && x0 < other.X + other.Width + Landmarks.Apart && y1 >= other.Y - Landmarks.Apart && y0 < other.Y + other.Height + Landmarks.Apart) return false;
        return true;
    }

    // True if a structure laid in the plot, every tile of its edge in a biome it stands in (EdgeStands), may stand where it is:
    // ground a plot plans where the passage to each door ends, and clear of every structure taken.
    static bool Fits(Plan plan, StructureRule rule, Laid laid, List<Laid> placed, int apart, List<Laid>? great, bool offMasses)
    {
        int x1 = laid.X + laid.Width - 1, y1 = laid.Y + laid.Height - 1;
        foreach (Door door in laid.Doors)
            if (!Clearing.Fit(door, (x, y) => great == null || !offMasses ? Land(plan, x, y) : Ground(plan, x, y))) return false;
        if (!Alone(laid.Small, laid.X, laid.Y, x1, y1, placed, apart, great)) return false;
        // And it keeps off a key place's way out, as far as its edge can wander, and a tile more.
        foreach (Key key in plan.Keys)
        {
            Passage way = key.Way;
            double clear = way.Width / 2.0 + Ways.PassageWanders + 1;
            if (Plan.SegmentFromRect(way.X0, way.Y0, way.BendX, way.BendY, laid.X, laid.Y, x1, y1) <= clear ||
                Plan.SegmentFromRect(way.BendX, way.BendY, way.X1, way.Y1, laid.X, laid.Y, x1, y1) <= clear) return false;
        }
        return true;
    }

    // True if a plot whose first tile is (x, y) may hold ground plots plan: if any of it lies within the reach of a
    // zone past the first whose biomes open, its edges moved by the warp. Else it is planned empty, at once.
    static bool MayHold(Plan plan, int x, int y)
    {
        double nearX = Math.Max(Math.Max(x - 0.0, 0), -(x + Plots.Size - 1.0)), nearY = Math.Max(Math.Max(y - 0.0, 0), -(y + Plots.Size - 1.0));
        double near = Math.Sqrt(nearX * nearX + nearY * nearY);
        double farX = Math.Max(Math.Abs(x), Math.Abs(x + Plots.Size - 1.0)), farY = Math.Max(Math.Abs(y), Math.Abs(y + Plots.Size - 1.0));
        double far = Math.Sqrt(farX * farX + farY * farY);
        for (int z = 1; z < plan.Rules.Zones.Count; z++)
        {
            ZoneRule zone = plan.Rules.Zones[z];
            if (!zone.Biomes.Any(b => plan.Rules.Biomes[b].Open != null)) continue;
            if (far < zone.Inner - WorldShape.Warp || (!zone.Endless && near > zone.Outer + WorldShape.Warp)) continue;
            // An island's land ends somewhere (decision 0160): a plot wholly past it holds none.
            if (zone.Kind.Island != null && plan.Map.Island is { } island && island.NoLand(x, y, Plots.Size)) continue;
            return true;
        }
        return false;
    }
}
