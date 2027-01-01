// The masses of harder rock in an island's land (decision 0181; Content's MassShape has the numbers, MassKinds what each is made of): rimstone outside, then slate, then deeprock, each needing a better pick; and a few with marble at their heart.
//
// Where one lies. The island is looked at in squares, a size of mass at a time, the broadest first. A square has one or none; one that has keeps wholly inside it, so a tile asks one square of each size and no more. Of some places in the square the one with the most
// room is taken: room between home, the shore, the valleys, the places a world has a set number of, and every broader mass. There its broadest disc is laid, and a few smaller ones run into it, each in the room it has. So it is the same mass whichever tile asks first.
//
// None crosses the edge of the island's sure land round home (IslandShape.HomeLand), as no valley does: a square is of the land within it or of the land beyond, by its middle, and so is its mass; those within it are laid at once and never ask where the shore is. Of them so many are marble, whatever the seed; past it one in so many is.
//
// How deep in a mass a tile lies is told by its discs, and moved by two soft fields, so that its edge and its layers' are restless; and its layers are thicker in one place and thinner in another. In its layers lie hollows, that no way leads to; some are joined to the
// next of the same layer, never to one of another, for that would lead past the rock between; and in one mass of a few a way leads in from outside.
//
// Everything else keeps off: plots plan no way, no hollow and no structure where a mass is (Plot.Ground). So between two masses, and round each, there is the land's own rock and its caves, and nothing is closed off.
//
// The pass (Apply) comes first of all: a tile of a mass is the mass's, and no other pass is asked. Only + − × ÷ and square roots. Nothing here is saved: it is the seed's.

using Engine;
using Game.Content;

namespace Game.Gen;

public sealed class Masses
{
    /// <summary>How far past its discs a mass may reach, in tiles: where they run into one another, and as far as its edge may be moved.</summary>
    public const int Over = 7;

    // By how much its edge is moved at the most, by the broad field and by the fine one; how far across their lumps are; and how much thicker or thinner a layer may be, and over what distance that changes.
    const double Broad = 3.6, Fine = 1.4, BroadAcross = 15, FineAcross = 5, Thicker = 0.30, ThickAcross = 46;

    readonly Plan plan;
    readonly MassShape shape;
    readonly Island island;
    readonly int seed;
    readonly double least, home;
    readonly FarLand[] far;
    readonly long none;
    readonly MassRule[] rules;
    readonly Dictionary<(int Size, int X, int Y), Mass?> made = [];

    /// <summary>The broad places of the plots, which were there first.</summary>
    public HeldPlots Held { get; }
    bool homeLaid;

    /// <summary>How many masses have been laid so far, for tests.</summary>
    public int Laid { get; private set; }

    Masses(Plan plan, int zone)
    {
        ZoneRule z = plan.Rules.Zones[zone];
        (this.plan, seed, island, shape) = (plan, plan.Seed, plan.Map.Island!, z.Kind.Island!.Masses!);
        least = z.Inner + WorldShape.Warp + shape.OffHome;
        home = z.Kind.Island!.HomeLand;
        far = z.Kind.Island!.Far;
        none = (long)((least - Over) * (least - Over));
        rules = [.. plan.Tables.Masses.Select(Resolved)];
        Held = new HeldPlots(plan);
    }

    /// <summary>The masses of a plan's island; none in a world with no island, or an island with none.</summary>
    public static Masses? Of(Plan plan)
    {
        for (int z = 0; z < plan.Rules.Zones.Count; z++)
            if (plan.Rules.Zones[z].Kind.Island?.Masses != null && plan.Map.Island != null && plan.Tables.Masses.Count > 0) return new Masses(plan, z);
        return null;
    }

    MassRule Resolved(MassKind kind)
    {
        StructureRule Named(string name) => plan.Structures.IndexOf(name) is >= 0 and var i ? plan.Structures.All[i] : throw new InvalidOperationException($"The mass '{kind.Name}' has '{name}' at its heart, which is no structure.");
        return new MassRule(kind, [.. kind.Layers.Select(layer =>
        {
            if (Tiles.Named(layer.Wall) is not { Layer: TileLayer.Wall } wall || Tiles.Named(wall.Under) is not { } under) throw new InvalidOperationException($"The mass '{kind.Name}' has a layer of '{layer.Wall}', which is no wall of rock.");
            var here = from rule in plan.Structures.All from site in rule.Kind.Sites where site.InMass == layer.Wall select (rule, site);
            return new MassLayerRule(layer, wall.Id, under.Id, [.. here.Where(h => h.site.Weight > 0).Select(h => (h.rule, h.site.Weight))], [.. here.Where(h => h.site.RareOneIn > 0).Select(h => (h.rule, h.site.RareOneIn))]);
        })], kind.Heart.Length > 0 ? Named(kind.Heart) : null);
    }

    // ---- Which mass a tile is in ----

    /// <summary>The mass a tile lies in and how deep, its edge moved as it is there; nothing for a tile in none.</summary>
    public (Mass Mass, double Deep)? At(int x, int y)
    {
        if ((long)x * x + (long)y * y < none) return null;
        for (int size = 0; size < shape.Sizes.Length; size++)
        {
            if (Of(size, x, y) is not { } mass || !mass.Covers(x, y)) continue;
            if (DeepAt(mass, x, y) is var deep and > 0) return (mass, deep);
        }
        return null;
    }

    // How deep in a mass a tile lies, its edge moved as it is there.
    double DeepAt(Mass mass, int x, int y)
    {
        double deep = mass.Deep(x + 0.5, y + 0.5);
        return deep <= -Broad - Fine ? deep
            : deep + 2 * Broad * (Noise.VNoise(x / BroadAcross, y / BroadAcross, seed ^ Parts.MassEdge) - 0.5) + 2 * Fine * (Noise.VNoise(x / FineAcross, y / FineAcross, seed ^ Parts.MassEdgeFine) - 0.5);
    }

    // How much thicker or thinner the layers of a mass are about a tile.
    double ThickAt(int x, int y) => 1 + 2 * Thicker * (Noise.VNoise(x / ThickAcross, y / ThickAcross, seed ^ Parts.MassThick) - 0.5);

    /// <summary>Which of its mass's layers a tile that lies so deep in it is of, the outermost first (At).</summary>
    public int LayerAt(Mass mass, double deep, int x, int y) => mass.Rule.LayerAt(deep, mass.Deepest, ThickAt(x, y));

    /// <summary>True for a tile that a mass may reach, however its edge is moved: what the plots keep off.</summary>
    public bool Reaches(int x, int y)
    {
        if ((long)x * x + (long)y * y < none) return false;
        for (int size = 0; size < shape.Sizes.Length; size++)
            if (Of(size, x, y) is { } mass && mass.Covers(x, y) && mass.Deep(x + 0.5, y + 0.5) > -Over) return true;
        return false;
    }

    /// <summary>True if a mass may reach into a rectangle of tiles, or so near it.</summary>
    public bool Touches(int x0, int y0, int x1, int y1, int within)
    {
        bool near = InHome(x0, y0, x1, y1); // (one of the land beyond keeps farther off its edge than is asked here)
        foreach (Mass mass in In(x0 - within - Over, y0 - within - Over, x1 + within + Over, y1 + within + Over, near))
            foreach (Mass.Disc d in mass.Discs)
            {
                double dx = Math.Max(0, Math.Max(x0 - d.X, d.X - x1 - 1)), dy = Math.Max(0, Math.Max(y0 - d.Y, d.Y - y1 - 1));
                if (Math.Sqrt(dx * dx + dy * dy) < d.Radius + Over + within) return true;
            }
        // Nor where the way in to one leads. (Of a mass near enough for it: what is hollow in it is thought of here, if it has not been.)
        foreach (Mass mass in In(x0 - MouthReach, y0 - MouthReach, x1 + MouthReach, y1 + MouthReach, near))
        {
            HollowsOf(mass);
            if (mass.Mouth is { } way && Plan.SegmentFromRect(way.X0, way.Y0, way.X1, way.Y1, x0, y0, x1, y1) <= 3 + within) return true;
        }
        return false;
    }

    /// <summary>The masses that may have a tile in a rectangle, the broadest first.</summary>
    public IEnumerable<Mass> In(int x0, int y0, int x1, int y1) => In(x0, y0, x1, y1, near: false);

    // True for a rectangle that lies wholly in the island's sure land.
    bool InHome(int x0, int y0, int x1, int y1)
    {
        double farX = Math.Max(Math.Abs(x0), Math.Abs(x1 + 1.0)), farY = Math.Max(Math.Abs(y0), Math.Abs(y1 + 1.0));
        return farX * farX + farY * farY < home * home;
    }

    // (`near`: those of the island's sure land alone.)
    IEnumerable<Mass> In(int x0, int y0, int x1, int y1, bool near)
    {
        bool within = near || InHome(x0, y0, x1, y1); // (then none of a square beyond has a tile in it)
        for (int size = 0; size < shape.Sizes.Length; size++)
        {
            (int sx0, int sy0) = SquareOf(size, x0, y0);
            (int sx1, int sy1) = SquareOf(size, x1, y1);
            for (int sy = sy0; sy <= sy1; sy++)
                for (int sx = sx0; sx <= sx1; sx++)
                    if ((!within || Inner(size, sx, sy)) && Whole(size, sx, sy) is { } mass && mass.X0 <= x1 && mass.X1 >= x0 && mass.Y0 <= y1 && mass.Y1 >= y0) yield return mass;
        }
    }

    // The squares of each size are moved against each other, by the seed.
    (int X, int Y) SquareOf(int size, int x, int y)
    {
        int across = shape.Sizes[size].Square;
        return (Num.FloorDiv(x + Hash.Below(size, 1, seed ^ Parts.MassSquares, across), across), Num.FloorDiv(y + Hash.Below(size, 2, seed ^ Parts.MassSquares, across), across));
    }

    // The mass of the square a tile lies in, if it may have a tile there: one of the land beyond home's has none in that, nor the other way.
    Mass? Of(int size, int x, int y)
    {
        (int sx, int sy) = SquareOf(size, x, y);
        return Inner(size, sx, sy) == (x + 0.5) * (x + 0.5) + (y + 0.5) * (y + 0.5) < home * home ? Whole(size, sx, sy) : null;
    }

    // True for a square of the island's sure land: its middle lies in it. So nothing asked of that land asks after a square beyond, nor where the shore is.
    bool Inner(int size, int sx, int sy)
    {
        int across = shape.Sizes[size].Square;
        double x = (sx + 0.5) * across - Hash.Below(size, 1, seed ^ Parts.MassSquares, across), y = (sy + 0.5) * across - Hash.Below(size, 2, seed ^ Parts.MassSquares, across);
        return x * x + y * y < home * home;
    }

    // The mass of a square, told what it is made of. (Which of those near home are marble is told once all of them are laid.)
    Mass? Whole(int size, int sx, int sy)
    {
        Mass? mass = Laying(size, sx, sy);
        if (mass is not { Rule: null }) return mass;
        if (mass.NearHome) LayHome();
        else
        {
            uint roll = Hash.Bits(sx, sy, seed ^ Parts.MassKind ^ size);
            mass.Rule = Chosen(mass, roll);
            for (int layer = 0; layer < mass.Rule.Layers.Length; layer++)
                foreach ((StructureRule rare, int oneIn) in mass.Rule.Layers[layer].Rare)
                    if (RoomIn(mass, layer, rare) && Hash.Below(rare.Index, (int)(roll >> 1), seed ^ Parts.MassKind, oneIn) == 0) mass.Rare.Add((rare, layer));
        }
        return mass;
    }

    // ---- What it is made of ----

    // By how deep it goes; and now and then a rarer kind in place of that.
    MassRule Chosen(Mass mass, uint roll)
    {
        MassRule plain = Plain(mass);
        foreach (MassRule rare in rules)
        {
            if (rare.Kind.Instead != plain.Kind.Name || rare.Kind.OneIn <= 0) continue;
            if (roll % (uint)rare.Kind.OneIn == 0 && RoomAtHeart(mass, rare)) return rare;
            roll = (uint)Hash.Mix((int)roll, 0x51);
        }
        return plain;
    }

    MassRule Plain(Mass mass)
    {
        MassRule best = rules[0];
        foreach (MassRule rule in rules)
            if (rule.Kind.Instead.Length == 0 && mass.Deepest >= rule.Kind.From) best = rule;
        return best;
    }

    // True if the hollow at the heart of a kind fits into this mass's innermost layer, with rock of that layer round it.
    static bool RoomAtHeart(Mass mass, MassRule rule) =>
        rule.Heart == null || mass.Deepest - rule.Begins(rule.Layers.Length - 1, mass.Deepest) >= Half(rule.Heart) * HeartHas;

    // True if a layer of a mass is broad enough for a hollow, with some to spare.
    static bool RoomIn(Mass mass, int layer, StructureRule hollow)
    {
        double begins = mass.Rule.Begins(layer, mass.Deepest), ends = layer == mass.Rule.Layers.Length - 1 ? mass.Deepest + Has * Half(hollow) : mass.Rule.Begins(layer + 1, mass.Deepest);
        return ends - begins >= 2 * Has * Half(hollow) + 3;
    }

    // Every mass of the island's sure land is laid; and of them so many are of each kind that every world has near home: the ones a hash of their places puts first, of those that have room for its heart.
    void LayHome()
    {
        if (homeLaid) return;
        homeLaid = true;
        int reach = (int)home;
        var all = new List<(uint Roll, Mass Mass)>();
        for (int size = 0; size < shape.Sizes.Length; size++)
        {
            (int sx0, int sy0) = SquareOf(size, -reach, -reach);
            (int sx1, int sy1) = SquareOf(size, reach, reach);
            for (int sy = sy0; sy <= sy1; sy++)
                for (int sx = sx0; sx <= sx1; sx++)
                    if (Inner(size, sx, sy) && Laying(size, sx, sy) is { } mass) all.Add((Hash.Bits(sx, sy, seed ^ Parts.MassKind ^ size), mass));
        }
        foreach ((_, Mass mass) in all) mass.Rule = Plain(mass);
        all.Sort(static (a, b) => a.Roll != b.Roll ? a.Roll.CompareTo(b.Roll) : (a.Mass.X0, a.Mass.Y0).CompareTo((b.Mass.X0, b.Mass.Y0)));
        foreach (MassRule rare in rules)
            for (int k = 0; k < rare.Kind.NearHome; k++)
            {
                // One of the kind it is in place of, if there is one; else any that has room for it.
                Mass? taken = all.Find(m => m.Mass.Rule.Kind.Name == rare.Kind.Instead && RoomAtHeart(m.Mass, rare)).Mass ?? all.Find(m => m.Mass.Rule.Kind.Instead.Length == 0 && RoomAtHeart(m.Mass, rare)).Mass;
                if (taken != null) taken.Rule = rare;
            }
        // And of each rare hollow one: those of the innermost rock first, since fewest masses have any; each in a mass that has no other, or, if there is none left, beside one that lies in another layer.
        foreach (StructureRule rare in rules.SelectMany(static r => r.Layers.SelectMany(static (l, depth) => l.Rare.Select(x => (x.Rule, Depth: depth)))).OrderByDescending(static r => r.Depth).Select(static r => r.Rule).DistinctBy(static r => r.Index))
            for (int others = 0; others <= 1; others++)
            {
                Mass? taken = null;
                foreach ((_, Mass mass) in all)
                {
                    int layer = Array.FindIndex(mass.Rule.Layers, l => l.Rare.Any(r => r.Rule == rare));
                    if (layer < 0 || mass.Rare.Count > others || mass.Rare.Exists(r => r.Item2 == layer) || !RoomIn(mass, layer, rare) || PlaceIn(mass, layer, rare) == null) continue;
                    (taken = mass).Rare.Add((rare, layer));
                    break;
                }
                if (taken != null) break;
            }
    }

    // ---- Where it lies ----

    Mass? Laying(int size, int sx, int sy)
    {
        if (made.TryGetValue((size, sx, sy), out Mass? known)) return known;
        if (size == 0 && !greatLaid && Inner(0, sx, sy))
        {
            LayGreat();
            return made[(0, sx, sy)];
        }
        Mass? mass = LaidIn(size, sx, sy);
        made[(size, sx, sy)] = mass;
        if (mass != null) Laid++;
        return mass;
    }

    // The broadest of the island's sure land, all at once: one of them goes down to the innermost rock, whatever the seed, if need be in the place of a meadow.
    void LayGreat()
    {
        greatLaid = true;
        double need = rules.Where(r => r.Kind.Instead.Length == 0).Max(r => r.Kind.From) + 2;
        (int sx0, int sy0) = SquareOf(0, -(int)home, -(int)home);
        (int sx1, int sy1) = SquareOf(0, (int)home, (int)home);
        List<(uint Roll, int X, int Y)> squares = [];
        for (int sy = sy0; sy <= sy1; sy++)
            for (int sx = sx0; sx <= sx1; sx++)
            {
                if (!Inner(0, sx, sy)) continue;
                squares.Add((Hash.Bits(sx, sy, seed ^ Parts.MassKind), sx, sy));
                made[(0, sx, sy)] = LaidIn(0, sx, sy);
            }
        if (squares.Exists(s => made[(0, s.X, s.Y)] is { } there && there.Deepest >= need)) return;
        squares.Sort();
        foreach ((_, int sx, int sy) in squares)
            if (LaidIn(0, sx, sy, overAll: true) is { } great && great.Deepest >= need)
            {
                made[(0, sx, sy)] = great;
                return;
            }
    }

    bool greatLaid;

    // (`overAll`: where a plot is held for a place as well, HeldPlots.)
    Mass? LaidIn(int size, int sx, int sy, bool overAll = false)
    {
        MassSize of = shape.Sizes[size];
        if (Hash.Below(sx, sy, seed ^ Parts.MassSquares ^ (size + 1), 100) >= of.Chance) return null;
        double x0 = (double)sx * of.Square - Hash.Below(size, 1, seed ^ Parts.MassSquares, of.Square), y0 = (double)sy * of.Square - Hash.Below(size, 2, seed ^ Parts.MassSquares, of.Square);
        var random = new Mulberry32(Hash.Bits(sx, sy, Hash.Mix(seed ^ Parts.Masses, size)));
        double q = random.Next(), want = of.Least + (of.Most - of.Least) * q * Math.Sqrt(q), margin = of.Least * shape.RoomFor + Over;
        if (2 * margin >= of.Square) throw new InvalidOperationException("A square of masses is broader than one of them and the margin it keeps to every side.");
        bool inner = Inner(size, sx, sy);
        (double x, double y, double room) best = (0, 0, 0);
        for (int k = 0; k < (overAll ? 30 * shape.Tries : shape.Tries) && best.room < want; k++)
        {
            double x = x0 + margin + random.Next() * (of.Square - 2 * margin), y = y0 + margin + random.Next() * (of.Square - 2 * margin), room = Room(size, x0, y0, x, y, want, best.room, inner, overAll);
            if (room > best.room) best = (x, y, room);
        }
        if (best.room < of.Least * shape.RoomFor) return null;
        // In a far land only some of them lie, and none on an isle (decisions 0271 and 0272).
        if (!inner && !island.Home((int)best.x, (int)best.y))
        {
            if (island.IsleAt((int)best.x, (int)best.y) >= 0) return null;
            if (island.Far((int)best.x, (int)best.y, 0, out int which) > -best.room && which >= 0 && Hash.Below(sx, sy, seed ^ Parts.MassFar ^ size, 100) >= far[which].Masses) return null;
        }
        var discs = new List<Mass.Disc> { new(best.x, best.y, best.room) };
        // Others run into it, and into those, each in the room it has: so a mass sends arms out between what it has to keep off, and none is round.
        for (int k = random.Between(of.ArmsLeast, of.ArmsMost + 1); k > 0; k--)
        {
            Mass.Disc into = discs[random.Next() < 0.4 ? 0 : random.Below(discs.Count)];
            (int wx, int wy) = Bearing.Point(random.Below(Bearing.Turn), 4096);
            double way = Math.Sqrt((double)wx * wx + (double)wy * wy), r = best.room * random.Between(0.40, 0.90), far = into.Radius * random.Between(0.60, 1.05), x = into.X + wx / way * far, y = into.Y + wy / way * far;
            r = Room(size, x0, y0, x, y, r, 0, inner, overAll);
            if (r >= 5 && far < into.Radius + 0.4 * r) discs.Add(new(x, y, r));
        }
        return new Mass(discs, size, Inner(size, sx, sy));
    }

    // How large a disc has room at a place, up to so large: what it keeps off is asked in the order of what asking costs, and once it is no more than what has been found already, no further.
    double Room(int size, double x0, double y0, double x, double y, double want, double enough, bool inner, bool overAll)
    {
        int across = shape.Sizes[size].Square;
        double from = Math.Sqrt(x * x + y * y), r = Math.Min(want, from - least);
        r = Math.Min(r, inner ? home - Over - 1 - from : from - home - Over - 1);
        r = Math.Min(r, Math.Min(Math.Min(x - x0, x0 + across - x), Math.Min(y - y0, y0 + across - y)) - Over);
        if (r <= enough) return 0;
        if (!overAll) r = Held.FarFrom(x, y, r + shape.OffBroad, inner ? home : double.MaxValue) - shape.OffBroad;
        if (r <= enough) return 0;
        // The broader masses round it.
        for (int k = 0; k < size; k++)
        {
            double reach = r + shape.OffOthers + Over;
            (int sx0, int sy0) = SquareOf(k, (int)Math.Floor(x - reach), (int)Math.Floor(y - reach));
            (int sx1, int sy1) = SquareOf(k, (int)Math.Floor(x + reach), (int)Math.Floor(y + reach));
            for (int sy = sy0; sy <= sy1; sy++)
                for (int sx = sx0; sx <= sx1; sx++)
                    if (Inner(k, sx, sy) == inner && Laying(k, sx, sy) is { } broader) // (one over the edge of home's land keeps farther off than this anyway)
                        foreach (Mass.Disc d in broader.Discs) r = Math.Min(r, Math.Sqrt((x - d.X) * (x - d.X) + (y - d.Y) * (y - d.Y)) - d.Radius - shape.OffOthers);
        }
        if (r <= enough) return 0;
        // The great places a world has a set number of, all of which stand near home. (The small ones are laid after the masses, where these leave ground: Landmarks.cs.)
        if (inner)
            foreach (Laid place in plan.Landmarks.Great())
            {
                double dx = Math.Max(0, Math.Max(place.X - x, x - place.X - place.Width)), dy = Math.Max(0, Math.Max(place.Y - y, y - place.Y - place.Height));
                r = Math.Min(r, Math.Sqrt(dx * dx + dy * dy) - shape.OffPlaces);
            }
        if (r <= enough) return 0;
        if (plan.Vales is { } vales) r = vales.FarFrom(x, y, r + shape.OffVales) - shape.OffVales;
        if (r <= enough) return 0;
        if (!inner) r = Math.Min(r, island.Shore((int)Math.Floor(x), (int)Math.Floor(y)) - shape.OffShore);
        return r <= enough ? 0 : r;
    }

    // ---- Its hollows ----

    // How far from its middle anything of a hollow lies at the most, in tiles. Few are laid as broad as they may be, and none is seen where its layer ends (Apply), so it asks for less room than that: such a share toward either side of its layer, and more at the heart of a mass.
    static int Half(StructureRule rule) => StructureRules.Across(rule.Kind) / 2 + 1;
    const double Has = 0.42, HeartHas = 0.80;

    // How deep in a mass a hollow of its outermost layer begins at the least, in tiles, so that there is always rock between it and the open; and one of a layer farther in, past where that begins.
    const double Outside = 2.4, Between = 0.8;

    // True if the middle of a hollow may lie at a tile: well in its layer, as thick as that is there.
    bool Holds(Mass mass, int layer, StructureRule kind, int x, int y)
    {
        double deep = DeepAt(mass, x, y), clear = Has * Half(kind), thick = ThickAt(x, y);
        double begins = mass.Rule.Begins(layer, mass.Deepest) * thick, ends = layer == mass.Rule.Layers.Length - 1 ? double.MaxValue : mass.Rule.Begins(layer + 1, mass.Deepest) * thick;
        return deep >= begins + clear + (layer == 0 ? Outside : Between) && deep <= ends - clear;
    }

    // The place where a hollow lies deepest in its layer, of all there are; none if it has no room in it.
    (int X, int Y)? PlaceIn(Mass mass, int layer, StructureRule kind)
    {
        (int X, int Y)? best = null;
        double deepest = 0;
        for (int y = mass.Y0; y <= mass.Y1; y += 2)
            for (int x = mass.X0; x <= mass.X1; x += 2)
                if (mass.Deep(x, y) is var deep && deep > deepest && Holds(mass, layer, kind, x, y)) (best, deepest) = ((x, y), deep);
        return best;
    }

    /// <summary>True for a tile where nothing of a mass's layer is hollow: where it is another's, or lies so near the open, or the layer before, that no rock would be left between.</summary>
    public bool Shut(Mass mass, int layer, int x, int y)
    {
        double deep = DeepAt(mass, x, y), thick = ThickAt(x, y);
        return (layer == 0 ? deep < Outside : mass.Rule.LayerAt(deep - Between, mass.Deepest, thick) != layer) || mass.Rule.LayerAt(deep, mass.Deepest, thick) != layer;
    }

    /// <summary>The hollows of a mass, the one at its heart first.</summary>
    public IReadOnlyList<MassHollow> HollowsOf(Mass mass) => mass.Hollows ??= Hollowed(mass);

    /// <summary>The hollows in a rectangle of tiles.</summary>
    public IEnumerable<MassHollow> HollowsIn(int x0, int y0, int x1, int y1)
    {
        foreach (Mass mass in In(x0, y0, x1, y1))
            foreach (MassHollow hollow in HollowsOf(mass))
                if (hollow.X + hollow.Half >= x0 && hollow.X - hollow.Half <= x1 && hollow.Y + hollow.Half >= y0 && hollow.Y - hollow.Half <= y1) yield return hollow;
    }

    /// <summary>The hollow a tile is in, in the room itself; nothing in the rock round it, nor in a way that joins two.</summary>
    public MassHollow? HollowAt(int x, int y)
    {
        if (At(x, y) is not var (mass, _)) return null;
        IReadOnlyList<MassHollow> hollows = HollowsOf(mass);
        for (int k = 0; k < hollows.Count; k++)
            if (hollows[k].Near(x, y) && hollows[k].Laid(plan) is var laid && x >= laid.X && y >= laid.Y && x < laid.X + laid.Width && y < laid.Y + laid.Height && laid.Rows[y - laid.Y][x - laid.X] != Letters.Keep) return hollows[k];
        return null;
    }

    /// <summary>The hollow of a kind nearest to a tile, of those within so many tiles across and down and all of those near home; none if there is none (/go and /find).</summary>
    public MassHollow? Nearest(int kind, int x, int y, int within)
    {
        int reach = (int)home;
        MassHollow? best = null;
        long least = 0;
        foreach (Mass mass in In(x - within, y - within, x + within, y + within).Concat(In(-reach, -reach, reach, reach)))
            foreach (MassHollow hollow in HollowsOf(mass))
                if (hollow.Rule.Index == kind && Engine.Nearest.Far(hollow.X, hollow.Y, x, y) is var far && (best == null || Engine.Nearest.Before(far, hollow.X, hollow.Y, least, best.X, best.Y))) (best, least) = (hollow, far);
        return best;
    }

    List<MassHollow> Hollowed(Mass mass)
    {
        var hollows = new List<MassHollow>();
        MassRule rule = mass.Rule;
        double deepest = mass.Deepest;
        var random = new Mulberry32(Hash.Bits((int)Math.Floor(mass.Discs[0].X), (int)Math.Floor(mass.Discs[0].Y), seed ^ Parts.MassHollows));
        int layers = rule.Layers.Length;
        if (rule.Heart is { } heart) hollows.Add(new MassHollow(mass, heart, (int)Math.Floor(mass.Discs[0].X), (int)Math.Floor(mass.Discs[0].Y), Half(heart), layers - 1));
        // How much there is of each layer, looked at a tile in sixteen: as many hollows as that is worth. And within what rectangle it lies.
        var tiles = new int[layers];
        var within = new (int X0, int Y0, int X1, int Y1)[layers];
        for (int y = mass.Y0; y <= mass.Y1; y += 4)
            for (int x = mass.X0; x <= mass.X1; x += 4)
            {
                if (mass.Deep(x, y) is not (var deep and > 0)) continue;
                int layer = rule.LayerAt(deep, deepest);
                within[layer] = tiles[layer] == 0 ? (x, y, x, y) : (Math.Min(within[layer].X0, x), Math.Min(within[layer].Y0, y), Math.Max(within[layer].X1, x), Math.Max(within[layer].Y1, y));
                tiles[layer] += 16;
            }
        // Where one may lie: its middle well in its layer, as thick as that is there, and clear of the others.
        bool Clear(int half, int x, int y) =>
            !hollows.Exists(h => Math.Max(Math.Abs(h.X - x), Math.Abs(h.Y - y)) < h.Half + half + 1 && (h.X - x) * (h.X - x) + (h.Y - y) * (h.Y - y) < (h.Half * 0.9 + half * 0.9 + 3) * (h.Half * 0.9 + half * 0.9 + 3));
        // Puts one somewhere there is room for it, tried so many times; true if it found a place.
        bool Put(StructureRule kind, int layer, int tries)
        {
            for (int half = Half(kind); tries > 0; tries--)
            {
                int x = random.Between(within[layer].X0, within[layer].X1), y = random.Between(within[layer].Y0, within[layer].Y1);
                if (!Holds(mass, layer, kind, x, y) || !Clear(half, x, y)) continue;
                hollows.Add(new MassHollow(mass, kind, x, y, half, layer));
                return true;
            }
            return false;
        }
        // One of the innermost rock, that is to have a place there if there is any: at the heart of the mass; then tried here and there; then all over the layer. It is laid at once, for it is far less broad than it might be, and so what lies beside it is told how
        // broad it is.
        bool Given(StructureRule kind, int layer)
        {
            int guess = Half(kind) * 2 / 3, laid = 0;
            bool Here(int x, int y)
            {
                if (laid == 4 || !Holds(mass, layer, kind, x, y) || !Clear(guess, x, y)) return false;
                MassHollow there = new MassHollow(mass, kind, x, y, Half(kind), layer).Measured(plan);
                laid++;
                if (!Clear(there.Half, x, y)) return false;
                hollows.Add(there);
                return true;
            }
            if (Here((int)Math.Floor(mass.Discs[0].X), (int)Math.Floor(mass.Discs[0].Y))) return true;
            for (int tries = 0; tries < 40; tries++)
                if (Here(random.Between(within[layer].X0, within[layer].X1), random.Between(within[layer].Y0, within[layer].Y1))) return true;
            for (int y = within[layer].Y0; y <= within[layer].Y1; y += 3)
                for (int x = within[layer].X0; x <= within[layer].X1; x += 3)
                    if (Here(x, y)) return true;
            return false;
        }
        // The rare ones first, while there is all the room there is; as far out in their layer as they can lie, of so many places, so that there is room beside them for what else that layer has.
        foreach ((StructureRule kind, int layer) in mass.Rare)
        {
            (int X, int Y)? place = null;
            double least = double.MaxValue;
            for (int tries = 0; tries < 200; tries++)
            {
                int x = random.Between(within[layer].X0, within[layer].X1), y = random.Between(within[layer].Y0, within[layer].Y1);
                if (mass.Deep(x, y) is var deep && deep < least && Holds(mass, layer, kind, x, y) && Clear(Half(kind), x, y)) (place, least) = ((x, y), deep);
            }
            place ??= PlaceIn(mass, layer, kind);
            if (place is var (px, py)) hollows.Add(new MassHollow(mass, kind, px, py, Half(kind), layer).Measured(plan));
        }
        for (int layer = 0; layer < layers; layer++)
        {
            (StructureRule Rule, int Weight)[] kinds = rule.Layers[layer].Hollows;
            int many = (tiles[layer] + shape.TilesToAHollow / 2) / shape.TilesToAHollow, weights = kinds.Sum(k => k.Weight);
            if (weights == 0) continue;
            // Where there is more than one layer the first is of the broadest kind, wherever there is room for it: whoever comes down to a layer finds what that layer has. The others are of each kind by its weight; or of the smallest, where there is no more room.
            StructureRule broadest = kinds.MaxBy(k => Half(k.Rule)).Rule, smallest = kinds.MinBy(k => Half(k.Rule)).Rule;
            for (int n = 0; n < many; n++)
            {
                int pick = random.Below(weights), k = 0;
                while (pick >= kinds[k].Weight) pick -= kinds[k++].Weight;
                bool first = n == 0 && layers > 1;
                if (first && layer == layers - 1 ? !Given(broadest, layer) : !Put(first ? broadest : kinds[k].Rule, layer, 40)) Put(smallest, layer, 20);
            }
        }
        Join(mass, hollows, random);
        return hollows;
    }

    // Narrow ways from a hollow to the nearest before it in the same layer, through nothing but that layer; and in one mass of a few a way in from outside, to the hollow of the outermost layer that lies nearest the open.
    void Join(Mass mass, List<MassHollow> hollows, Mulberry32 random)
    {
        MassRule rule = mass.Rule;
        int LayerOf(double x, double y) => mass.Deep(x, y) is var deep && deep < Broad ? -1 : rule.LayerAt(deep, mass.Deepest);
        bool Through(int x0, int y0, int x1, int y1, int layer, MassHollow from, MassHollow to)
        {
            int steps = Math.Max(Math.Abs(x1 - x0), Math.Abs(y1 - y0));
            for (int k = 0; k <= steps; k++)
            {
                double x = x0 + (double)(x1 - x0) * k / Math.Max(1, steps), y = y0 + (double)(y1 - y0) * k / Math.Max(1, steps);
                if (LayerOf(x, y) != layer) return false;
                foreach (MassHollow other in hollows)
                    if (other != from && other != to && other.Near((int)x, (int)y)) return false;
            }
            return true;
        }
        for (int i = 1; i < hollows.Count; i++)
        {
            bool join = random.Below(100) < shape.Joined, across = random.Below(2) == 0;
            MassHollow here = hollows[i], near = here;
            long least = 44 * 44;
            for (int j = 0; j < i; j++)
            {
                long far = (long)(hollows[j].X - here.X) * (hollows[j].X - here.X) + (long)(hollows[j].Y - here.Y) * (hollows[j].Y - here.Y);
                if (hollows[j].Layer == here.Layer && far < least) (near, least) = (hollows[j], far);
            }
            if (!join || near == here) continue;
            for (int way = 0; way < 2; way++, across = !across)
            {
                (int bx, int by) = across ? (near.X, here.Y) : (here.X, near.Y);
                if (!Through(here.X, here.Y, bx, by, here.Layer, here, near) || !Through(bx, by, near.X, near.Y, here.Layer, here, near)) continue;
                mass.Ways.Add((new Passage(here.X, here.Y, bx, by, near.X, near.Y, 2), here.Layer));
                break;
            }
        }
        if (random.Below(shape.MouthOneIn) != 0) return;
        foreach (MassHollow hollow in hollows.Where(h => h.Layer == 0).OrderBy(h => mass.Deep(h.X, h.Y)).ThenBy(h => (h.X, h.Y)))
            if (WayIn(mass, hollows, hollow)) return;
    }

    // The way in to one hollow, if the land has a cave near enough for it; false if it has none, and then nothing is changed.
    bool WayIn(Mass mass, List<MassHollow> hollows, MassHollow mouth)
    {
        // Out from it the way the rock falls off fastest, a tile at a time, until it is well outside.
        double ox = mouth.X, oy = mouth.Y;
        for (int k = 0; k < 60 && mass.Deep(ox, oy) > -Broad - Fine - 1; k++)
        {
            double gx = mass.Deep(ox + 2, oy) - mass.Deep(ox - 2, oy), gy = mass.Deep(ox, oy + 2) - mass.Deep(ox, oy - 2), g = Math.Sqrt(gx * gx + gy * gy);
            if (g < 1e-6) return false;
            (ox, oy) = (ox - gx / g, oy - gy / g);
        }
        // And straight on through the land's own rock to the first of its caves, if there is one near: who walks there sees the way in.
        double length = Math.Sqrt((ox - mouth.X) * (ox - mouth.X) + (oy - mouth.Y) * (oy - mouth.Y)), sx = (ox - mouth.X) / length, sy = (oy - mouth.Y) / length;
        int ex = 0, ey = 0;
        bool open = false;
        for (int k = 0, run = 0; k < MouthReach && !open; k++, ox += sx, oy += sy)
        {
            (ex, ey) = ((int)Math.Floor(ox), (int)Math.Floor(oy));
            double end = Math.Sqrt((double)ex * ex + (double)ey * ey);
            if (mass.NearHome ? end > home - 4 : end < home + 4) return false; // on its own side of the edge of home's land
            if (At(ex, ey) != null) return false; // another mass
            run = Cave.Margin(plan, ex, ey, plan.Map.At(ex, ey)) is > 0 ? run + 1 : 0;
            open = run == 2;
        }
        if (!open) return false;
        // (Through nothing but the outermost layer, as thick as that is there: where the edge bends in, a straight way may cut into the next.)
        for (int k = 0, steps = Math.Max(Math.Abs(ex - mouth.X), Math.Abs(ey - mouth.Y)); k <= steps; k++)
            for (int side = -1; side <= 1; side++)
            {
                (int x, int y) = (mouth.X + (int)Math.Floor((double)(ex - mouth.X) * k / steps + 0.5 - side * sy), mouth.Y + (int)Math.Floor((double)(ey - mouth.Y) * k / steps + 0.5 + side * sx));
                if (At(x, y) is var (within, deep) && (within != mass || LayerAt(mass, deep, x, y) != 0)) return false;
            }
        // (Inside the square it was looked for in, so that whoever asks a tile of it asks this mass.)
        if (SquareOf(mass.Size, ex - 3, ey - 3) != SquareOf(mass.Size, (int)mass.Discs[0].X, (int)mass.Discs[0].Y) || SquareOf(mass.Size, ex + 3, ey + 3) != SquareOf(mass.Size, (int)mass.Discs[0].X, (int)mass.Discs[0].Y)) return false;
        foreach (MassHollow other in hollows)
            if (other != mouth && Gen.Ways.FromSegment(other.X, other.Y, mouth.X, mouth.Y, ex, ey) < other.Half) return false;
        // Nor into a place the world has a set number of, which stood there first.
        if (mass.NearHome)
            foreach (Laid place in plan.Landmarks.Great())
                if (Plan.SegmentFromRect(mouth.X, mouth.Y, ex, ey, place.X, place.Y, place.X + place.Width - 1, place.Y + place.Height - 1) <= 6) return false;
        mass.Mouth = new Passage(mouth.X, mouth.Y, ex, ey, ex, ey, 2);
        mass.Ways.Add((mass.Mouth, 0));
        return true;
    }

    // How far past the edge of a mass the way in to it looks for a cave, in tiles.
    const int MouthReach = 20;

    /// <summary>True for a tile of the land that the way in to a mass opens (Ways.cs), given how far edges wander there.</summary>
    public bool Leads(int x, int y, ref double wander)
    {
        if ((long)x * x + (long)y * y < none) return false;
        for (int size = 0; size < shape.Sizes.Length; size++)
        {
            if (Of(size, x, y) is not { } mass || x < mass.X0 - MouthReach || x > mass.X1 + MouthReach || y < mass.Y0 - MouthReach || y > mass.Y1 + MouthReach) continue;
            HollowsOf(mass);
            if (mass.Mouth is not { } mouth) continue;
            if (double.IsNaN(wander)) wander = Gen.Ways.Wander(plan, x, y);
            if (Gen.Ways.Covers(mouth, x, y, wander)) return true;
        }
        return false;
    }

    // ---- What is in the rock, and its colours ----

    // Of so many walls of a hollow's north side one shows a shell or crystals; and of so many anywhere in the rock one has them, to be found by digging. Of so many shells one has turned to opal.
    const int ShownOneIn = 5, HiddenOneIn = 46, OpalOneIn = 5;

    // A wall of slate with a shell in it, one of deeprock with crystals out of it, or the plain rock.
    static ushort InTheRock(Plan plan, IReadOnlyList<MassHollow> hollows, ushort wall, int layer, int x, int y)
    {
        if (Lined(plan, hollows, layer, x, y) is var lining and not Tiles.None) return lining;
        if (wall is not (Tiles.SlateWall or Tiles.DeeprockWall)) return wall;
        uint roll = Hash.Bits(x, y, plan.Seed ^ Parts.MassFinds);
        bool hidden = roll % HiddenOneIn == 0;
        if (!hidden && (roll % ShownOneIn != 0 || !FacesAHollow(plan, hollows, layer, x, y))) return wall;
        if (wall == Tiles.DeeprockWall) return (ushort)(Tiles.CrystalWallFirst + HueAt(plan, x, y));
        return roll / 4096 % OpalOneIn == 0 ? Tiles.OpalShellWall : Tiles.ShellWall;
    }

    // The rock along the walls of a hollow that has some of its own there (decision 0213): two tiles deep, and four of five of them.
    static ushort Lined(Plan plan, IReadOnlyList<MassHollow> hollows, int layer, int x, int y)
    {
        for (int k = 0; k < hollows.Count; k++)
        {
            MassHollow hollow = hollows[k];
            if (hollow.Rule.Lined == Tiles.None || hollow.Layer != layer || !hollow.Near(x, y) || Hash.Below(x, y, plan.Seed ^ Parts.MassFinds, 5) == 0) continue;
            for (int j = -2; j <= 2; j++)
                for (int i = -2; i <= 2; i++)
                    if (i * i + j * j <= 5 && hollow.Laid(plan).At(x + i, y + j) is { Wall: Tiles.None }) return hollow.Rule.Lined;
        }
        return Tiles.None;
    }

    static bool FacesAHollow(Plan plan, IReadOnlyList<MassHollow> hollows, int layer, int x, int y)
    {
        for (int i = 0; i < hollows.Count; i++)
            if (hollows[i].Layer == layer && hollows[i].Near(x, y + 1) && hollows[i].Laid(plan).At(x, y + 1) is { Wall: Tiles.None }) return true;
        return false;
    }

    /// <summary>
    /// Which colour crystals have about a tile (Hues.cs): one to a neighbourhood of some eighteen tiles, whose edges are as uneven as those of rock; gold in one of ten. Everything of crystal that is laid takes it (Coloured).
    /// </summary>
    public static int HueAt(Plan plan, int x, int y)
    {
        const double across = 18;
        int salt = plan.Seed ^ Parts.MassHues, cx = Num.FloorDiv(x, (int)across), cy = Num.FloorDiv(y, (int)across), best = 0;
        double least = double.MaxValue;
        for (int j = cy - 1; j <= cy + 1; j++)
            for (int i = cx - 1; i <= cx + 1; i++)
            {
                double dx = (i + 0.15 + 0.7 * Hash.Hash2(i, j, salt)) * across - x, dy = (j + 0.15 + 0.7 * Hash.Hash2(i, j, salt + 1)) * across - y, far = dx * dx + dy * dy;
                if (far >= least) continue;
                (least, best) = (far, Hash.Below(i, j, salt + 2, 10));
            }
        return best == 9 ? 3 : best % 3;
    }

    // A thing of crystal in the colour of its neighbourhood; now and then a round stone holds another.
    static ushort Coloured(Plan plan, ushort thing, int x, int y)
    {
        if (thing is < Tiles.CrystalFirst or >= Tiles.StoneFlowerFirst + Hues.Count) return thing;
        int of = thing - (thing - Tiles.CrystalFirst) % Hues.Count, hue = Tiles.OfHues(thing, Tiles.GeodeFirst) && Hash.Below(x, y, plan.Seed ^ Parts.MassFinds, 3) == 0 ? Hash.Below(y, x, plan.Seed ^ Parts.MassFinds, Hues.Count) : HueAt(plan, x, y);
        return (ushort)(of + hue);
    }

    /// <summary>The same tile in one of the four colours; what is not of crystal stays as it is.</summary>
    internal static ushort InColour(ushort tile, int hue)
    {
        if (tile >= Tiles.GeodeWallFirst && tile < Tiles.GeodeWallFirst + Hues.Count) return (ushort)(Tiles.GeodeWallFirst + hue);
        return tile is < Tiles.CrystalFirst or >= Tiles.StoneFlowerFirst + Hues.Count ? tile : (ushort)(tile - (tile - Tiles.CrystalFirst) % Hues.Count + hue);
    }

    /// <summary>The same for a creature that wears it.</summary>
    internal static ushort Living(Plan plan, ushort creature, int x, int y) => Creatures.IsGemBeetle(creature) ? (ushort)(Creatures.GemBeetleFirst + HueAt(plan, x, y)) : creature;

    // ---- The pass ----

    /// <summary>
    /// Generation's first pass past the map: a tile of a mass is its layer's rock on that rock's own ground, or what one of its hollows lays there, or a way between two; and true, for then no other pass is asked. False for any other tile, and nothing is written.
    /// </summary>
    public static bool Apply(Plan plan, int x, int y, ref Cell cell)
    {
        if (cell.Biome.Zone == 0 || plan.Masses is not { } masses || masses.At(x, y) is not var (mass, deep)) return false;
        double thick = masses.ThickAt(x, y);
        int k = mass.Rule.LayerAt(deep, mass.Deepest, thick);
        MassLayerRule layer = mass.Rule.Layers[k];
        (cell.Ground, cell.Floor, cell.Wall, cell.Open, cell.Planned, cell.Laid) = (layer.Ground, layer.Ground, layer.Wall, false, true, true);
        IReadOnlyList<MassHollow> hollows = masses.HollowsOf(mass);
        for (int i = 0; i < hollows.Count; i++)
        {
            if (hollows[i].Layer != k || !hollows[i].Near(x, y) || hollows[i].Laid(plan) is not { } laid || laid.At(x, y) is not { } letter) continue;
            (cell.Ground, cell.Wall, cell.Object) = letter;
            (cell.Over, cell.GroundState, cell.ObjectState, cell.OverState) = laid.DetailAt(x, y);
            cell.Open = letter.Wall == Tiles.None;
            cell.Object = Coloured(plan, cell.Object, x, y);
            if (cell.Open && !Tiles.IsSky[cell.Ground]) cell.GroundState = Tiles.OfAHollow;
            return true;
        }
        cell.Wall = InTheRock(plan, hollows, layer.Wall, k, x, y);
        if (mass.Ways.Count == 0) return true;
        double wander = Gen.Ways.Wander(plan, x, y);
        foreach ((Passage way, int of) in mass.Ways)
            if (of == k && Gen.Ways.Covers(way, x, y, wander))
            {
                cell.OpenOnto(layer.Ground);
                break;
            }
        return true;
    }
}
