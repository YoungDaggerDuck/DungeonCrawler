// The world's structures resolved for generation (decision 0052): every kind of structure in the tables is looked over
// once, when a plan is made, after its biomes (BiomeRules.cs), and anything that will not do is refused with a
// sentence: a name given twice, a biome that is not there or is solid rock, a site counted in the wrong way for its
// zone, a letter that means nothing, a stamp that is not a rectangle, or one with no door or no place to stand, or a
// door that is not on its edge; a ringed place (decision 0070) whose lobes might part, whose bands are out of order or
// lay what a band may not, whose sky has a moat, or whose strewn things are not of their band. So a structure that
// will not do fails when the plan is made, never in a chunk.

using Game.Content;

namespace Game.Gen;

public sealed class StructureRules
{
    public IReadOnlyList<StructureRule> All { get; }

    /// <summary>True if any of them has rock of its own round it (Girdles.cs).</summary>
    public bool AnyGirdle { get; }

    // The rock round a kind of structure, if it has its own: a wall, the ground under it, and what lies blown over that, if anything does.
    static GirdleRule? Girded(StructureKind kind)
    {
        if (kind.Girdle is not { } girdle) return null;
        if (GirdleRule.Of(girdle) is not { } rule || girdle.Most > Girdles.Farthest || kind.PlotsAcross > 1)
            throw Refused($"The structure '{kind.Name}' has rock of its own round it: a wall, and a ground blown over its floor or none, for no more than {Girdles.Farthest} tiles, and it stands in one plot.");
        return rule;
    }

    /// <summary>The key places, resolved (decision 0054).</summary>
    public IReadOnlyList<KeyRule> Keys { get; }

    /// <summary>
    /// How many units of a bearing two key places keep apart beyond their degrees (KeyRule.ApartUnits): two bearings'
    /// error of 4.1 degrees each (1,493 units) and two tiles' rounding at 100 tiles out (147), rounded up.
    /// </summary>
    public const int KeyMargin = 1700;

    /// <summary>Every salt and generator a structure draws with in a plot, by its role name, for the test that none is shared.</summary>
    public IEnumerable<(string Role, int Salt, int Octaves)> Salts =>
        All.SelectMany(r => new[] { ($"structures.{r.Kind.Name}", r.Generator, 1), ($"structures.{r.Kind.Name}.plots", r.Roll, 1), ($"structures.{r.Kind.Name}.cost", r.Cost, 1) });

    public StructureRules(WorldTables tables, BiomeRules biomes)
    {
        var all = new List<StructureRule>();
        var names = new HashSet<string>();
        foreach (StructureKind kind in tables.Structures)
        {
            if (!names.Add(kind.Name)) throw Refused($"Two structures are named '{kind.Name}'.");
            var sites = new List<(int, int, int)>();
            var inWorld = new List<(int, int, int)>();
            var onIsle = new List<(int, int)>();
            int inMass = -1;
            foreach (StructureSite site in kind.Sites)
            {
                int biome = biomes.IndexOf(site.Biome);
                if (biome < 0) throw Refused($"The structure '{kind.Name}' stands in the biome '{site.Biome}', which there is none of.");
                if (site.InMass.Length > 0)
                {
                    // A hollow in a mass of harder rock (decision 0181): placed with its mass (Masses.cs), and in no plot.
                    if (kind.Sites.Length != 1 || kind.Ringed?.Room == null || !biomes.Biomes[biome].OfPlaces || Tiles.Named(site.InMass) is not { Layer: TileLayer.Wall } || site.Weight < 0 || site.OneIn != 0 || site.Count != 0 || site.InWorld != 0)
                        throw Refused($"The structure '{kind.Name}' is a hollow in '{site.InMass}': a room in that rock, felt as a biome of places, and in no other place.");
                    inMass = biome;
                    continue;
                }
                if (biomes.Biomes[biome].OfPlaces) throw Refused($"The structure '{kind.Name}' stands in '{site.Biome}', a biome of places, which no map has: it is felt where a place is, never where one stands.");
                if (biomes.Biomes[biome].Open == null) throw Refused($"The structure '{kind.Name}' stands in '{site.Biome}', which is solid rock.");
                bool first = biomes.Biomes[biome].Zone == 0;
                if (site.ByShore != kind.Sites[0].ByShore || site.ByShore.To < site.ByShore.From) throw Refused($"The structure '{kind.Name}' lies so near the sea in all its sites alike.");
                if (site.OnIsle > 0)
                {
                    // So many of it on each isle of a land (IsleMarks.cs), a small place, and nothing else said of how many there are.
                    if (first || !kind.Small || site.OneIn != 0 || site.InWorld != 0 || site.Count != 0) throw Refused($"The structure '{kind.Name}' stands so many times on each isle of '{site.Biome}': it is a small one, and nothing else says how many there are.");
                    onIsle.Add((biome, site.OnIsle));
                    sites.Add((biome, 0, 0));
                    continue;
                }
                bool counted = !first && site.InWorld > 0;
                if (counted && ((site.OneIn != 0 && !site.OnBorder && !kind.Small) || site.Count != 0 || site.Apart < 1))
                    throw Refused($"The structure '{kind.Name}' stands in '{site.Biome}' so many times in the world (InWorld), at least a plot apart, and then not one plot in so many (but on a border, or for a small place), nor so many times in the first area.");
                if (site.OnBorder != kind.Sites[0].OnBorder || (site.OnBorder && first)) throw Refused($"The structure '{kind.Name}' stands where two lands of the island meet, or does not, in all its sites alike.");
                if (counted) inWorld.Add((biome, site.InWorld, site.Apart));
                else if (first ? site.Count < 1 || site.OneIn != 0 || site.InWorld != 0 : site.OneIn < 1 || site.Count != 0)
                    throw Refused(first
                        ? $"The structure '{kind.Name}' stands in '{site.Biome}', of the first area, so many times (Count at least 1), not one plot in so many."
                        : $"The structure '{kind.Name}' stands in '{site.Biome}' one plot in so many (OneIn at least 1), not so many times.");
                sites.Add((biome, site.Count, site.OneIn));
            }
            Legend(kind);
            ushort floor = Tiles.None;
            if (kind.Floor.Length > 0)
            {
                if (Tiles.Named(kind.Floor) is not { Layer: TileLayer.Ground } named)
                    throw Refused($"The structure '{kind.Name}' has a floor of '{kind.Floor}', which is no ground.");
                floor = named.Id;
            }
            if (kind.Form == StructureForm.Stamp) Stamp(kind);
            if (kind.Form == StructureForm.Grown) Grown(kind);
            if (kind.Form == StructureForm.Joined) Joined(kind);
            if (kind.Form == StructureForm.Mined && (kind.Mine is not { StepLeast: >= 7, AcrossLeast: >= 2, DownLeast: >= 2, Draws: >= 1 } mine || mine.AcrossMost < mine.AcrossLeast || mine.DownMost < mine.DownLeast || mine.StepMost < mine.StepLeast))
                throw Refused($"The mine '{kind.Name}' says how its line runs (Mine), over a grid of two crossings each way at the least, seven tiles apart at the least.");
            // A ringed place's floor is its outermost band feet stand on: its doors and the place to stand lie on it.
            if (kind.Form == StructureForm.Ringed) floor = Ringed(kind);
            // One that stands in plots fits inside a plot by Plots.Reach (Plot.cs), however its form lays it.
            int room = Plots.Size - 2 * Plots.Reach;
            if (kind.PlotsAcross > 1)
            {
                // Laid over plots beside each other (decision 0137): a stamp there is a set number of, as broad as they hold and no higher than one.
                if (kind.Form != StructureForm.Stamp || kind.Turns || inWorld.Count == 0 || inWorld.Count != sites.Count) throw Refused($"The structure '{kind.Name}' lies over {kind.PlotsAcross} plots: it is a stamp that is not turned, and there are so many of it in the world (InWorld).");
                if (kind.Rows[0].Length > kind.PlotsAcross * Plots.Size - 2 * Plots.Reach || kind.Rows.Length > room) throw Refused($"The structure '{kind.Name}' is broader than {kind.PlotsAcross} plots hold, or higher than one.");
            }
            else if ((inWorld.Count > 0 || onIsle.Count > 0 || sites.Any(s => s.Item3 > 0)) && Across(kind) > room)
                throw Refused($"The structure '{kind.Name}' stands in plots, but may be {Across(kind)} tiles across, more than the {room} a plot holds.");
            if (kind.Lined.Length > 0 && (inMass < 0 || Tiles.Named(kind.Lined) is not { Layer: TileLayer.Wall } lining || Tiles.RockOf(lining.Id) != Tiles.Named(kind.Sites[0].InMass)!.Id))
                throw Refused($"The structure '{kind.Name}' has '{kind.Lined}' along its walls, which is no rock of the layer it is a hollow in, or it is none.");
            all.Add(new StructureRule(kind) { Sandy = kind.Legend.Any(static l => l.Ground.Length > 0 && Tiles.Named(l.Ground) is { } g && Tiles.IsWarmSand(g.Id)), Lined = kind.Lined.Length > 0 ? Tiles.Named(kind.Lined)!.Id : Tiles.None, Index = all.Count, Sites = [.. sites], InWorld = [.. inWorld], OnIsle = [.. onIsle], ByShore = kind.Sites.Length > 0 ? kind.Sites[0].ByShore : (0, 0), InMass = inMass, Girdle = Girded(kind), ByTheGate = kind.Sites.Any(s => s.ByTheGate), OnBorder = kind.Sites.Any(s => s.OnBorder), Floor = floor });
        }
        All = all;
        AnyGirdle = all.Exists(r => r.Girdle != null);

        var keys = new List<KeyRule>();
        foreach (KeyPlace key in tables.Keys)
        {
            int structure = all.FindIndex(r => r.Kind.Name == key.Structure);
            if (structure < 0) throw Refused($"A key place is the structure '{key.Structure}', which there is none of.");
            StructureKind kind = all[structure].Kind;
            int zone = -1;
            for (int z = 0; z < biomes.Zones.Count; z++)
                if (biomes.Zones[z].Kind.Name == key.Zone) zone = z;
            if (zone < 0 || zone + 2 >= biomes.Zones.Count) throw Refused($"The key place '{key.Structure}' stands at the edge of the zone '{key.Zone}', which has no band and no zone beyond it.");
            if (biomes.Zones[zone + 1].Biomes.Any(b => biomes.Biomes[b].Open != null) || !biomes.Zones[zone + 2].Biomes.Any(b => biomes.Biomes[b].Open != null))
                throw Refused($"The key place '{key.Structure}' leads from the zone '{key.Zone}' through a band of solid rock into a zone that opens.");
            List<Door> doors = Door.In(kind.Rows);
            if (kind.Form != StructureForm.Stamp || kind.Turns || doors.Count != 2 || !doors.Any(d => d.Dy == -1) || !doors.Any(d => d.Dy == 1))
                throw Refused($"The key place '{key.Structure}' is a stamp that does not turn by itself, with two doors: its way out on its top edge, its way in on its bottom.");
            // A bearing is within about 4.1 degrees of the true angle, and a tile at the outer door's radius rounds it by
            // at most another 0.41: two bearings that differ by this many units are Apart degrees apart, door to door.
            int apart = (int)((long)Math.Clamp(key.Apart, 0, 360) * Bearing.Turn / 360) + KeyMargin;
            if (key.Count < 0 || key.Apart < 0 || key.Apart >= 360 || (long)key.Count * apart > Bearing.Turn || key.Beyond < 0)
                throw Refused($"The key place '{key.Structure}' stands so many times, so far apart as fits round a turn with {KeyMargin * 360.0 / Bearing.Turn:0.0} degrees more between each, and ends at least 0 tiles past the band.");
            keys.Add(new KeyRule(key, structure, zone, apart));
        }
        Keys = keys;
    }

    /// <summary>
    /// The most tiles across or down a kind's form may lay it. A ringed place: its lobes' row, as far as they stray, and
    /// a lobe's breadth either end, with the ring of '?' round it.
    /// </summary>
    public static int Across(StructureKind kind) => kind.Form switch
    {
        StructureForm.Grown => kind.Grown!.Slots * kind.Grown.SlotSize,
        StructureForm.Joined => kind.Spread,
        StructureForm.Mined => Mined.Across(kind.Mine!),
        StructureForm.Ringed when kind.Ringed!.Room is { } room => room.Across,
        StructureForm.Ringed => (kind.Ringed!.Lobes - 1) * kind.Ringed.Step + 2 * kind.Ringed.Strays + 2 * kind.Ringed.Largest + 1 + 2,
        _ => Math.Max(kind.Rows.Length, kind.Rows[0].Length),
    };

    /// <summary>The place in the table of the structure of this name, or -1 if there is none.</summary>
    public int IndexOf(string name)
    {
        for (int i = 0; i < All.Count; i++)
            if (All[i].Kind.Name == name) return i;
        return -1;
    }

    // A structure's own letters: each a letter no other is, each layer a tile of that layer or a relative letter of it.
    static void Legend(StructureKind kind)
    {
        var seen = new HashSet<char>();
        foreach (StructureLetter own in kind.Legend)
        {
            if (Letters.Known(own.Letter) || !seen.Add(own.Letter))
                throw Refused($"The structure '{kind.Name}' adds the letter '{own.Letter}', which is a letter already.");
            // (Rock under the open sky stands on what the sky is over, or there would be a hole in the day: decision 0176. And a spring on the ground of whatever rock it is set in.)
            if (own.Wall.Length > 0 && own.Ground.Length > 0 && own.Wall != "spring-wall" && Tiles.Named(own.Wall) is not { Built: true } && Tiles.Named(own.Ground) is not { Sky: true })
                throw Refused($"The structure '{kind.Name}' gives its letter '{own.Letter}' a wall and a ground: a wall stands on its own.");
            Layer(kind, own.Letter, own.Ground, TileLayer.Ground, "GP");
            Layer(kind, own.Letter, own.Wall, TileLayer.Wall, "WS");
            Layer(kind, own.Letter, own.Object, TileLayer.Object, "L");
            Layer(kind, own.Letter, own.DryObject, TileLayer.Object, "");
            Layer(kind, own.Letter, own.Over, TileLayer.Floor, "");
            if (own.Life.Length > 0 && (own.Wall.Length > 0 || own.Object.Length > 0 || Creatures.Named(own.Life) == null)) throw Refused($"The structure '{kind.Name}' has '{own.Life}' live at its letter '{own.Letter}': a creature, on ground with nothing on it.");
            if (own.DryObject.Length > 0 && (own.Object.Length == 0 || !kind.Sites.All(s => s.OnBorder) || Tiles.Named(own.Object) is not { } damp || damp.Blocks != Tiles.Named(own.DryObject)!.Blocks))
                throw Refused($"The structure '{kind.Name}' gives its letter '{own.Letter}' another object toward the dry land: it stands on borders alone, and the two stop feet alike.");
        }
    }

    static void Layer(StructureKind kind, char letter, string part, TileLayer layer, string relative)
    {
        if (part.Length == 0 || (part.Length == 1 && relative.Contains(part[0]))) return;
        if (Tiles.Named(part) is not { } tile) throw Refused($"The structure '{kind.Name}' gives its letter '{letter}' '{part}', which is no tile.");
        if (tile.Layer != layer) throw Refused($"The structure '{kind.Name}' gives its letter '{letter}' '{part}' as its {layer.ToString().ToLowerInvariant()}, which it is not.");
    }

    // A stamp: rows of one length, every letter meaning something, one place to stand, and doors on its edge.
    static void Stamp(StructureKind kind)
    {
        string[] rows = kind.Rows;
        if (rows.Length == 0 || rows[0].Length == 0 || rows.Any(r => r.Length != rows[0].Length))
            throw Refused($"The stamp '{kind.Name}' is rows of one length.");
        int width = rows[0].Length, height = rows.Length, stand = 0;
        List<Door> doors = Door.In(rows);
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                char letter = rows[y][x];
                if (!Letters.Known(letter) && !kind.Legend.Any(l => l.Letter == letter))
                    throw Refused($"The stamp '{kind.Name}' has the letter '{letter}', which means nothing.");
                if (letter == Letters.Go) stand++;
                if (letter == Letters.Door && !doors.Any(d => d.X == x && d.Y == y))
                    throw Refused($"The stamp '{kind.Name}' has a door at ({x}, {y}), which is not on its edge, or is at a corner.");
            }
        foreach ((string[] map, string what) in new[] { (kind.Things, "what stands on it"), (kind.Moss, "its moss") })
            if (map.Length > 0 && (map.Length != height || map.Any(r => r.Length != width))) throw Refused($"The stamp '{kind.Name}' has a map of {what} of another size than its rows.");
        foreach (char thing in string.Concat(kind.Things).Distinct())
            if (thing != '.' && !(Letters.Fixed(thing)?.Object is > 0) && !kind.Legend.Any(l => l.Letter == thing && l.Object.Length > 0))
                throw Refused($"The stamp '{kind.Name}' has '{thing}' standing on it, which is no letter with an object.");
        if (kind.Moss.Length > 0 && string.Concat(kind.Moss).Any(c => c != '.' && c is < '0' or > '9')) throw Refused($"The stamp '{kind.Name}' says how far its moss has grown in digits.");
        if ((kind.Things.Length > 0 || kind.Moss.Length > 0) && kind.Turns) throw Refused($"The stamp '{kind.Name}' is written in several maps, and so is not turned.");
        if (kind.GroundStates.Length > 0 && (kind.GroundStates.Length != height || kind.GroundStates.Any(r => r.Length != width || r.Any(c => c != '.' && c is not (>= '0' and <= '9') and not (>= 'a' and <= 'z')))))
            throw Refused($"The stamp '{kind.Name}' has a map of its ground's states of another size than its rows, or with something in it that is no digit nor letter.");
        foreach ((string tile, (int X, int Y, int State)[] places) in kind.Sets)
        {
            if (Tiles.Named(tile) == null) throw Refused($"The stamp '{kind.Name}' lays '{tile}', which is no tile.");
            if (kind.Turns) throw Refused($"The stamp '{kind.Name}' is laid tile by tile, and so is not turned.");
            foreach ((int x, int y, int state) in places)
                if (x < 0 || y < 0 || x >= width || y >= height || state is < 0 or > 255 || rows[y][x] == Letters.Keep) throw Refused($"The stamp '{kind.Name}' lays '{tile}' at ({x}, {y}), which is none of its tiles, or in no state a tile can have.");
        }
        if (stand != 1) throw Refused($"The stamp '{kind.Name}' has one place to stand ('{Letters.Go}'), not {stand}.");
        if (doors.Count == 0) throw Refused($"The stamp '{kind.Name}' has a door on its edge ('{Letters.Door}').");
    }

    // A grown structure: a rule, a grid of at least one slot, rooms that fit a slot with their walls, at least one room.
    static void Grown(StructureKind kind)
    {
        if (kind.Grown is not { } rule) throw Refused($"The grown structure '{kind.Name}' says how it grows (Grown).");
        if (rule.Slots < 1 || rule.Smallest < 1 || rule.Largest < rule.Smallest || rule.Largest > rule.SlotSize - 2)
            throw Refused($"The grown structure '{kind.Name}' has slots, and rooms from 1 tile across that fit a slot with their walls.");
        if (rule.FewestRooms < 1 || rule.MostRooms < rule.FewestRooms || rule.LightOneIn < 0 || rule.LifeOneIn < 0)
            throw Refused($"The grown structure '{kind.Name}' grows at least one room, the fewest first, and holds lights and life one room in so many or none.");
    }

    // A joined structure: pieces, each rows of one length whose letters mean something, with doors on its edge and
    // ground inside each; at least one entry, each with one place to stand, and no other piece with one.
    static void Joined(StructureKind kind)
    {
        if (kind.Pieces.Length == 0) throw Refused($"The joined structure '{kind.Name}' has pieces.");
        if (!kind.Pieces.Any(p => p.Entry)) throw Refused($"The joined structure '{kind.Name}' has a piece to enter by (Entry).");
        for (int n = 0; n < kind.Pieces.Length; n++)
        {
            StructurePiece piece = kind.Pieces[n];
            string[] rows = piece.Rows;
            string name = $"Piece {n + 1} of the joined structure '{kind.Name}'";
            if (rows.Length == 0 || rows[0].Length == 0 || rows.Any(r => r.Length != rows[0].Length)) throw Refused($"{name} is rows of one length.");
            if (rows[0].Length > kind.Spread || rows.Length > kind.Spread || piece.Weight < 1) throw Refused($"{name} fits the structure's spread, and is chosen at least once in so many.");
            int stand = 0;
            for (int y = 0; y < rows.Length; y++)
                for (int x = 0; x < rows[0].Length; x++)
                {
                    char letter = rows[y][x];
                    if (!Letters.Known(letter) && !kind.Legend.Any(l => l.Letter == letter)) throw Refused($"{name} has the letter '{letter}', which means nothing.");
                    if (letter == Letters.Go) stand++;
                }
            if (stand != (piece.Entry ? 1 : 0)) throw Refused($"{name} has {(piece.Entry ? "one place" : "no place")} to stand ('{Letters.Go}'), not {stand}.");
            List<Door> doors = Door.In(rows);
            if (doors.Count == 0 || doors.Count != rows.Sum(r => r.Count(c => c == Letters.Door))) throw Refused($"{name} has doors, each on its edge and none at a corner.");
            foreach ((int x, int y, int dx, int dy) in doors)
            {
                char inside = rows[y - dy][x - dx];
                bool ground = Letters.Fixed(inside) is { Wall: Tiles.None, Ground: not Tiles.None } || "GPLC@".Contains(inside);
                if (!ground) throw Refused($"{name} has ground inside its door at ({x}, {y}).");
            }
        }
    }

    // A ringed place (decision 0070): its numbers, lobes that never part nor pinch, bands in order (a wall only on the
    // outside, a ground feet stand on inside the walls, no ground that is not under the sky inside one that is, no ground
    // feet stand on inside one they do not: an island), and
    // what is strewn of its band's ground. Each of its letters names its tiles (a place is laid the same in any biome).
    // It gives back the place's floor: the ground of its outermost band feet stand on.
    static ushort Ringed(StructureKind kind)
    {
        if (kind.Ringed is not { } rule) throw Refused($"The ringed place '{kind.Name}' says how it grows (Ringed).");
        string name = $"The ringed place '{kind.Name}'";
        if (rule.Room is { } room)
        {
            if (room.AcrossLeast < 2 || room.AcrossMost < room.AcrossLeast || room.DownLeast < 2 || room.DownMost < room.DownLeast || room.MoreLeast < 0 || room.MoreMost < room.MoreLeast || room.BlocksLeast < 0 || room.BlocksMost < room.BlocksLeast)
                throw Refused($"{name} is a room with a chamber of 2 tiles or more either way of its middle, and so many smaller ones and blocks of rock, the least of each first.");
            if (rule.Doors != 0 || rule.Bands.Length != 1) throw Refused($"{name} is a room in the rock: it has no door, and one band.");
        }
        else if (rule.Lobes < 1 || rule.Smallest < 2 || rule.Largest < rule.Smallest || rule.Step < 0 || rule.Strays < 0)
            throw Refused($"{name} has a lobe at least, of a radius from 2 tiles, its smallest first, set apart and strayed by 0 or more.");
        // One with none is shut: rock of its own all round it, which one digs into (decision 0213: a geode).
        bool shut = rule.Room == null && rule.Doors == 0 && rule.Bands.Length > 1 && Letters.Lay(rule.Bands[0].Letter, null, kind.Legend) is { Wall: not Tiles.None };
        if (rule.Room == null && rule.Doors is not (1 or 2) && !shut) throw Refused($"{name} has one door or two, not {rule.Doors}; or none, if its outermost band is rock.");
        if (!Enum.IsDefined(rule.Lies)) throw Refused($"{name} lies across, down or either way.");
        if (kind.Floor.Length > 0) throw Refused($"{name} names no floor: its floor is its outermost band feet stand on.");
        if (rule.Bands.Length == 0) throw Refused($"{name} has bands.");
        for (int k = 0; k < rule.Bands.Length; k++)
        {
            bool last = k == rule.Bands.Length - 1;
            if (last ? rule.Bands[k].Deep != 0 : rule.Bands[k].Deep < 1)
                throw Refused($"{name} has bands at least a tile deep, and a last band of 0 that fills the middle.");
        }
        // The neck between two neighbouring lobes is wider than its bands are deep, however they stray.
        int deep = rule.Bands.Take(rule.Bands.Length - 1).Sum(b => b.Deep);
        long far2 = (long)(rule.Step + 2 * rule.Strays) * (rule.Step + 2 * rule.Strays) + 4L * rule.Strays * rule.Strays;
        if (rule.Room == null && rule.Lobes > 1 && 4L * rule.Smallest * rule.Smallest - far2 < 4L * (deep + 1) * (deep + 1))
            throw Refused($"{name} has lobes that may part or pinch: their neck must be wider than its bands are deep ({deep}).");

        (ushort Ground, ushort Wall, ushort Object) Meant(char letter, string what)
        {
            if (letter is Letters.Keep or Letters.Door or Letters.Go || Letters.IsRelative(letter))
                throw Refused($"{name} has {what} '{letter}', a letter it cannot be.");
            try
            {
                return Letters.Lay(letter, null, kind.Legend) ?? throw Refused($"{name} has {what} '{letter}', which lays nothing.");
            }
            catch (InvalidOperationException)
            {
                throw Refused($"{name} has {what} '{letter}', which means nothing: a ringed place's letters name their tiles, the same in any biome.");
            }
        }

        if (rule.Room is { BlocksMost: > 0 } rocky && Meant(rocky.Rock, "blocks of").Wall == Tiles.None) throw Refused($"{name} has blocks of '{rocky.Rock}' left in it, which is no rock.");

        bool inside = false, sky = false, water = false;
        ushort floor = Tiles.None;
        var meant = new (ushort Ground, ushort Wall, ushort Object)[rule.Bands.Length];
        for (int k = 0; k < rule.Bands.Length; k++)
        {
            meant[k] = Meant(rule.Bands[k].Letter, "a band");
            (ushort ground, ushort wall, ushort obj) = meant[k];
            if (obj != Tiles.None) throw Refused($"{name} has a band '{rule.Bands[k].Letter}' that lays an object: what stands on a band is strewn.");
            if (wall != Tiles.None)
            {
                if (inside) throw Refused($"{name} has a band of wall '{rule.Bands[k].Letter}' inside a band that is not: a wall is an outer shell only.");
                continue;
            }
            if (!inside && Tiles.NoFooting(ground)) throw Refused($"{name} has, inside its walls, a band '{rule.Bands[k].Letter}' feet do not stand on: its doors lead onto it.");
            if (water && !Tiles.NoFooting(ground))
                throw Refused($"{name} has a band '{rule.Bands[k].Letter}' feet stand on inside one they do not: an island no door reaches.");
            water |= Tiles.NoFooting(ground);
            if (!inside) floor = ground;
            inside = true;
            if (sky && !Tiles.IsSky[ground]) throw Refused($"{name} has a band '{rule.Bands[k].Letter}' not under the sky inside one that is: the sky of a place is whole, with no moat.");
            sky |= Tiles.IsSky[ground];
        }
        if (!inside) throw Refused($"{name} has a band feet stand on.");

        // Its pool, if it has one (decision 0081): water under the same sky as the band it lies in, which feet stand on.
        int poolBand = -1;
        ushort poolGround = Tiles.None;
        if (rule.Pool is { } pool)
        {
            poolBand = Array.FindIndex(rule.Bands, b => b.Letter == pool.On);
            if (poolBand < 0 || meant[poolBand].Wall != Tiles.None || Tiles.NoFooting(meant[poolBand].Ground))
                throw Refused($"{name} has a pool on '{pool.On}', which is no band of it that feet stand on.");
            if (rule.Bands.Any(b => b.Letter == pool.Letter)) throw Refused($"{name} has a pool of '{pool.Letter}', which is a band of it: a pool's letter is its own.");
            (ushort ground, ushort wall, ushort obj) = Meant(pool.Letter, "a pool of");
            if (wall != Tiles.None || obj != Tiles.None || ground == Tiles.None || !Tiles.IsEdge[ground] && !Tiles.IsWade[ground])
                throw Refused($"{name} has a pool of '{pool.Letter}', which is not water alone: a ground that is an edge, or one that is waded, with nothing on it.");
            if (Tiles.IsSky[ground] != Tiles.IsSky[meant[poolBand].Ground])
                throw Refused($"{name} has a pool of '{pool.Letter}' that is not under the same sky as the band it lies in: the sky of a place is whole.");
            if (pool.In < 1 || pool.Of < pool.In || pool.BlobsLeast < 1 || pool.BlobsMost < pool.BlobsLeast || pool.AcrossLeast < 1 || pool.AcrossMost < pool.AcrossLeast
                || pool.DownLeast < 1 || pool.DownMost < pool.DownLeast || pool.StepLeast < 0 || pool.StepMost < pool.StepLeast || pool.StepMost > pool.AcrossLeast
                || pool.Strays < 0 || pool.Least < 4 || pool.Inset < 1)
                throw Refused($"{name} has a pool in so many places of so many, of one blob or more, each 1 or more across and down, its steps no longer than a blob is across, of 4 tiles or more, inset by 1 or more.");
            poolGround = ground;
            water = true;
        }

        if (rule.Strewn.Length > 0 && rule.Strewn[0].Else) throw Refused($"{name} strews '{rule.Strewn[0].Letter}' only where the line before it laid nothing, and there is none before it.");
        foreach (RingStrewn strewn in rule.Strewn)
        {
            bool onPool = rule.Pool is { } lies && lies.Letter == strewn.On;
            RingPool? onPatch = Array.Find(rule.Patches, q => q.Letter == strewn.On); // (or on a patch of another ground in one of its bands, decision 0213)
            int on = onPool ? poolBand : Array.FindIndex(rule.Bands, b => b.Letter == (onPatch?.On ?? strewn.On));
            if (on < 0 || meant[on].Wall != Tiles.None) throw Refused($"{name} strews '{strewn.Letter}' on '{strewn.On}', which is no band of it, or a wall.");
            ushort onGround = onPool ? poolGround : onPatch != null ? Meant(strewn.On, "a patch of").Ground : meant[on].Ground;
            // A stamp is its rows, all of one length, its first letter the line's own; else the one letter.
            string[] rows = strewn.Rows.Length > 0 ? strewn.Rows : [strewn.Letter.ToString()];
            if (rows.Any(r => r.Length != rows[0].Length || r.Length == 0) || !rows.Any(r => r.Contains(strewn.Letter)))
                throw Refused($"{name} strews '{strewn.Letter}' as a stamp whose rows are of one length, its own letter among them.");
            foreach (string row in rows)
                foreach (char letter in row)
                {
                    if (letter == Letters.Keep || (letter == strewn.On && rows.Length > 1)) continue;
                    (ushort ground, ushort wall, ushort obj) = Meant(letter, "a thing strewn");
                    // An outcrop is rock and nothing else; an island, ground nobody stands on, with what stands on it or bare.
                    if (strewn.Where is RingWhere.Outcrop or RingWhere.DryOutcrop)
                    {
                        if (wall == Tiles.None || Tiles.NoFooting(onGround)) throw Refused($"{name} strews '{letter}' in an outcrop, which is rock that stands where feet did.");
                        continue;
                    }
                    if (strewn.Where == RingWhere.Island)
                    {
                        if (wall != Tiles.None || (!Tiles.NoFooting(ground) && !kind.Legend.Any(l => l.Letter == letter && l.CutOff)) || ground == Tiles.None || !Tiles.NoFooting(onGround) || Tiles.IsSky[ground] != Tiles.IsSky[onGround]) throw Refused($"{name} strews '{letter}' in an island, which is ground nobody stands on, or is said to be cut off, out in the water and under the same sky.");
                        continue;
                    }
                    if (kind.Legend.Any(l => l.Letter == letter && l.Life.Length > 0) && ground == onGround) continue; // a creature, on nothing
                    if (strewn.Where == RingWhere.FromBank ? wall != Tiles.None || Tiles.NoFooting(ground) || !(Tiles.NoFooting(onGround) || Tiles.IsWade[onGround]) || (obj != Tiles.None && Tiles.Of(obj).Blocks) : obj == Tiles.None || wall != Tiles.None || ground != onGround)
                        throw Refused($"{name} strews '{letter}', which is not an object on its band's own ground.");
                }
            // A stamp never closes in a tile of its own that feet stand on (review 3, N1): each such tile is joined to the
            // stamp's edge through others, or the guard, which trusts a stamp ringed by ground, would keep it unreached.
            if (rows.Length > 2 && rows[0].Length > 2)
            {
                int wide = rows[0].Length, high = rows.Length;
                bool Stands(int x, int y) => rows[y][x] == Letters.Keep || !Tiles.Of(Meant(rows[y][x], "a thing strewn").Object).Blocks;
                var joined = new bool[wide * high];
                for (bool more = true; more;)
                {
                    more = false;
                    for (int y = 0; y < high; y++)
                        for (int x = 0; x < wide; x++)
                        {
                            if (joined[y * wide + x] || !Stands(x, y)) continue;
                            bool edge = x == 0 || y == 0 || x == wide - 1 || y == high - 1;
                            if (!edge && !joined[y * wide + x - 1] && !joined[y * wide + x + 1] && !joined[(y - 1) * wide + x] && !joined[(y + 1) * wide + x]) continue;
                            joined[y * wide + x] = more = true;
                        }
                }
                for (int y = 1; y < high - 1; y++)
                    for (int x = 1; x < wide - 1; x++)
                        if (Stands(x, y) && !joined[y * wide + x])
                            throw Refused($"{name} strews '{strewn.Letter}' as a stamp that closes in a tile of its own that feet stand on.");
            }
            bool count = strewn.OneIn == 0;
            if (strewn.OneIn < 0 || strewn.Most < 0 || strewn.Apart < 0 || (count && (strewn.Least < 0 || strewn.Most < strewn.Least || strewn.Most < 1)))
                throw Refused($"{name} strews '{strewn.Letter}' one tile in so many, or a count from its least to its most, kept apart by 0 or more.");
            // The rules of nature (decision 0080).
            if (strewn.GroupLeast < 0 || strewn.GroupMost < strewn.GroupLeast || (strewn.GroupMost > 0 && strewn.GroupLeast < 1) || strewn.Spread < 1 || strewn.GroupsApart < 0)
                throw Refused($"{name} strews '{strewn.Letter}' in groups of 1 or more, its least first, spread by 1 or more, groups apart by 0 or more.");
            if (strewn.From < 0 || strewn.To < 0 || (strewn.To > 0 && strewn.From > strewn.To))
                throw Refused($"{name} strews '{strewn.Letter}' from a depth in its band to one no shallower.");
            foreach ((string letters, int within, string what) in new[] { (strewn.Near, strewn.Within, "near"), (strewn.Off, strewn.Clear, "clear of") })
            {
                if (letters.Length > 0 && within is < 1 or > Forms.Strewing.Far)
                    throw Refused($"{name} strews '{strewn.Letter}' {what} things within 1 to {Forms.Strewing.Far} tiles, not {within}.");
                foreach (char letter in letters) Meant(letter, $"a thing '{strewn.Letter}' is strewn {what},");
            }
            if (strewn.In < 0 || strewn.Of < strewn.In || (strewn.In == 0) != (strewn.Of == 0)) throw Refused($"{name} strews '{strewn.Letter}' in so many places of so many.");
            if (!Enum.IsDefined(strewn.Where)) throw Refused($"{name} strews '{strewn.Letter}' anywhere, at the water, off shore, from the bank, as an outcrop at it or as an island.");
            if (strewn.Where is not (RingWhere.Anywhere or RingWhere.Heart) && !water) throw Refused($"{name} strews '{strewn.Letter}' by the water, and has none.");
            if (strewn.Where is RingWhere.OffShore or RingWhere.Island && !Tiles.NoFooting(onGround))
                throw Refused($"{name} strews '{strewn.Letter}' off shore on '{strewn.On}', which is not water.");
        }
        return floor;
    }

    static InvalidOperationException Refused(string sentence) => new($"The world's tables will not do: {sentence}");
}
