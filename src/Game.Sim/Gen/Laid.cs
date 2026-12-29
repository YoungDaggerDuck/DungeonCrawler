// A structure as it is placed (decision 0052): the rectangle of letters its form laid (a stamp turned, rooms grown,
// pieces joined), where in the world its first tile is, and the biome it is laid in, resolved once into the three
// layers of every tile it writes, with a mask for '?', where it writes nothing and the cave stays. Every chunk it
// touches stamps its own part from this in the Lay pass, so one placed across chunks is the same whichever is made
// first. It also keeps what its letters mark: its doors on its edge, where /go stands the player, and its places
// for creatures.
//
// A list of what generation placed says what was placed, not what is there now: the player may have dug or built
// since, and what is there is read from the tiles.

using Engine;
using Game.Content;
using Game.Gen.Forms;

namespace Game.Gen;

public sealed class Laid
{
    readonly ushort[] ground, wall, obj;
    readonly bool[] writes;

    // What it lays over its ground, and the states of its layers (Cell): made only for a structure that has any (decisions 0120, 0121).
    ushort[]? over;
    byte[]? groundState, objState, overState, wallState;

    // Its '?' tiles that reach its edge through other '?' tiles: the cave round it comes in there; the rest it walls in.
    readonly bool[] outside;

    /// <summary>True for one with crystals in it that lies in no mass of harder rock: which colour they are its middle says.</summary>
    public bool Crystal { get; private set; }

    int hue = -1;

    /// <summary>Which of the four colours that is (Hues.cs).</summary>
    public int HueOf(Plan plan) => hue >= 0 ? hue : hue = Masses.HueAt(plan, Middle.X, Middle.Y);

    /// <summary>True for a small place, which nothing keeps far off (StructureKind.Small).</summary>
    public bool Small { get; }

    /// <summary>Its kind, by its place in the table of structures.</summary>
    public int Kind { get; }

    /// <summary>The biome it is laid in, by its place in the tables.</summary>
    public int Biome { get; }

    /// <summary>Its first tile, the north-west corner of its rectangle, and its size, in tiles.</summary>
    public int X { get; }
    public int Y { get; }
    public int Width { get; }
    public int Height { get; }

    /// <summary>Its rows of letters, as its form laid them, the northmost first.</summary>
    public IReadOnlyList<string> Rows { get; }

    /// <summary>Its doors: the '+' letters on its edge, each a way in that a passage joins.</summary>
    public IReadOnlyList<Door> Doors { get; }

    /// <summary>Where the console's /go stands the player ('@').</summary>
    public (int X, int Y) Go { get; }

    /// <summary>Its places for creatures ('C'), in reading order.</summary>
    public IReadOnlyList<(int X, int Y)> Creatures { get; }

    /// <summary>Where a creature its own legend names lives from the first (StructureLetter.Life), and which, by its number.</summary>
    public IReadOnlyList<(int X, int Y, ushort Kind)> Lives { get; } = [];

    /// <summary>The bays round it (Clearing.cs): hollows against its edge in a few places, opened with the cave round it.</summary>
    public IReadOnlyList<Chamber> Bays { get; }

    /// <summary>A structure laid from its letters, its first tile at (x, y), in a biome; its bays placed with a salt (the seed's); and for one on a border, the map, which says how near it lies to either land, tile by tile.</summary>
    public Laid(StructureRule rule, IReadOnlyList<string> letters, int x, int y, int biomeIndex, BiomeRule biome, int salt = 0)
    {
        Small = rule.Kind.Small;
        foreach (StructureLetter letter in rule.Kind.Legend)
            if (letter.CutOff) cut.Add(letter.Letter);
        Crystal = rule.InMass < 0 && rule.Kind.Legend.Any(static l => l.Object.StartsWith("crystal-", StringComparison.Ordinal));
        Kind = rule.Index;
        Biome = biomeIndex;
        (X, Y, Width, Height) = (x, y, letters[0].Length, letters.Count);
        Rows = letters;
        ground = new ushort[Width * Height];
        wall = new ushort[Width * Height];
        obj = new ushort[Width * Height];
        writes = new bool[Width * Height];
        var creatures = new List<(int, int)>();
        (int, int)? go = null;
        // What each of its letters means, looked up once.
        var means = new (bool Known, (ushort, ushort, ushort)? Layers)[128];
        (ushort Ground, ushort Wall, ushort Object)? Means(char letter)
        {
            ref (bool Known, (ushort, ushort, ushort)? Layers) kept = ref means[letter];
            // (Its own rock letter is the rock it has round it, for one that has that: decision 0202.)
            if (!kept.Known) kept = (true, letter == Letters.Wall && rule.Girdle is { } round ? (round.Under, round.Wall, Tiles.None) : Letters.Lay(letter, biome, rule.Kind.Legend, rule.Floor));
            return kept.Layers;
        }
        for (int j = 0; j < Height; j++)
            for (int i = 0; i < Width; i++)
            {
                char letter = letters[j][i];
                int at = j * Width + i;
                if (Means(letter) is { } layers)
                {
                    (ground[at], wall[at], obj[at]) = layers;
                    writes[at] = true;
                }
                switch (letter)
                {
                    case Letters.Go:
                        go ??= (x + i, y + j);
                        break;
                    case Letters.Creature:
                        creatures.Add((x + i, y + j));
                        break;
                }
            }
        if (rule.Kind.Legend.Any(l => l.Life.Length > 0))
        {
            var lives = new List<(int, int, ushort)>();
            for (int j = 0; j < Height; j++)
                for (int i = 0; i < Width; i++)
                    foreach (StructureLetter own in rule.Kind.Legend)
                        if (own.Letter == letters[j][i] && own.Life.Length > 0) lives.Add((x + i, y + j, Game.Content.Creatures.Named(own.Life)!.Id));
            Lives = lives;
        }
        if (rule.Kind.Things.Length > 0 || rule.Kind.Moss.Length > 0 || rule.Kind.Sets.Length > 0 || rule.Kind.Legend.Any(l => l.State != 0 || l.Over.Length > 0))
        {
            var states = new byte[128];
            var overs = new ushort[128];
            foreach (StructureLetter own in rule.Kind.Legend) (states[own.Letter], overs[own.Letter]) = (own.State, own.Over.Length > 0 ? Tiles.Named(own.Over)!.Id : Tiles.None);
            (over, groundState, objState, overState) = (new ushort[Width * Height], new byte[Width * Height], new byte[Width * Height], new byte[Width * Height]);
            for (int j = 0; j < Height; j++)
                for (int i = 0; i < Width; i++)
                {
                    int at = j * Width + i;
                    if (!writes[at]) continue;
                    over[at] = overs[letters[j][i]];
                    if (StateOf(letters[j][i]) is var state and > 0)
                    {
                        if (wall[at] != Tiles.None) (wallState ??= new byte[Width * Height])[at] = state;
                        else (obj[at] != Tiles.None ? objState : groundState)[at] = state;
                    }
                    if (rule.Kind.Things.Length > 0 && rule.Kind.Things[j][i] is var thing and not '.' && Means(thing) is { } stands)
                        (obj[at], objState[at]) = (stands.Object, StateOf(thing));
                    // Which part of a picture over several tiles this one is: how far it lies from that picture's west and north sides.
                    TileKind under = Tiles.Of(ground[at]);
                    if (under.Across > 1 || under.Down > 1)
                    {
                        int left = 0, up = 0;
                        while (left < under.Across - 1 && i - left > 0 && ground[at - left - 1] == ground[at]) left++;
                        while (up < under.Down - 1 && j - up > 0 && ground[at - (up + 1) * Width] == ground[at]) up++;
                        groundState[at] = (byte)(up * under.Across + left);
                    }
                    if (rule.Kind.Moss.Length > 0 && rule.Kind.Moss[j][i] is var grown and > '0' and <= '9' && wall[at] == Tiles.None)
                    {
                        int most = grown - '0';
                        if (most > 1) most = Math.Clamp(most + Hash.Below(x + i, y + j, salt ^ Parts.Moss, 3) - 1, 1, Moss.Most);
                        (over[at], overState[at]) = (Tiles.MossCarpet, Moss.State(most, most));
                    }
                }
            foreach ((int mx, int my, int piece) in rule.Kind.Marks) objState[my * Width + mx] = (byte)piece;
            for (int j = 0; j < rule.Kind.GroundStates.Length; j++)
                for (int i = 0; i < Width; i++)
                    if (rule.Kind.GroundStates[j][i] is var said and not '.') groundState[j * Width + i] = (byte)(said <= '9' ? said - '0' : said - 'a' + 10);
            foreach ((string tile, (int X, int Y, int State)[] places) in rule.Kind.Sets)
            {
                TileKind set = Tiles.Named(tile)!;
                (ushort[] layer, byte[] state) = set.Layer switch
                {
                    TileLayer.Ground => (ground, groundState), TileLayer.Wall => (wall, groundState), TileLayer.Floor => (over, overState), _ => (obj, objState),
                };
                foreach ((int sx, int sy, int st) in places) (layer[sy * Width + sx], state[sy * Width + sx]) = (set.Id, (byte)st);
            }
            // Fire that burns where it stands has kept the moss back all along (decision 0121).
            for (int j = 0; j < Height; j++)
                for (int i = 0; i < Width; i++)
                    if (Tiles.IsFire[obj[j * Width + i]])
                        for (int v = Math.Max(0, j - Moss.Reach); v <= Math.Min(Height - 1, j + Moss.Reach); v++)
                            for (int u = Math.Max(0, i - Moss.Reach); u <= Math.Min(Width - 1, i + Moss.Reach); u++)
                                if (over[v * Width + u] == Tiles.MossCarpet && overState[v * Width + u] is var moss)
                                    overState[v * Width + u] = Moss.State(Math.Min(Moss.Now(moss), Moss.Kept((u - i) * (u - i) + (v - j) * (v - j))), Moss.Would(moss));
            byte StateOf(char letter) => states[letter];
        }
        // A door on the edge is a way in, out across that edge; one inside is only ground. A door lies on the floor
        // inside it, where that is a floor it lays (a gate's way out on its rimstone, its way in on its stone).
        Doors = [.. Door.In(letters).Select(d => d.Moved(x, y))];
        foreach (Door door in Doors)
        {
            int at = (door.Y - y) * Width + (door.X - x), inside = (door.Y - door.Dy - y) * Width + (door.X - door.Dx - x);
            if (writes[at] && writes[inside] && wall[inside] == Tiles.None && ground[inside] != Tiles.None) ground[at] = ground[inside];
        }
        outside = new bool[Width * Height];
        var edge = new Queue<int>();
        for (int j = 0; j < Height; j++)
            for (int i = 0; i < Width; i++)
                if ((i == 0 || j == 0 || i == Width - 1 || j == Height - 1) && !writes[j * Width + i])
                {
                    outside[j * Width + i] = true;
                    edge.Enqueue(j * Width + i);
                }
        while (edge.Count > 0)
        {
            int at = edge.Dequeue(), i = at % Width, j = at / Width;
            foreach ((int di, int dj) in (ReadOnlySpan<(int, int)>)[(1, 0), (-1, 0), (0, 1), (0, -1)])
            {
                int ni = i + di, nj = j + dj, n = nj * Width + ni;
                if (ni < 0 || nj < 0 || ni >= Width || nj >= Height || writes[n] || outside[n]) continue;
                outside[n] = true;
                edge.Enqueue(n);
            }
        }
        Creatures = creatures;
        Go = go ?? (x + Width / 2, y + Height / 2);
        Bays = Clearing.BaysOf(x, y, Width, Height, salt ^ Parts.ClearingBays);
    }

    // A place on a border leans to either land (decision 0175): nearer the dry one a letter may lay another thing, and a ground that says how green it is, is green toward the damp one. Where the one gives way to the other is uneven, tile by tile.
    // It is asked of a place that has found its spot, and of no other: it asks the biome map of every tile it reads.
    public void Lean(StructureKind kind, BiomeMap map, int salt)
    {
        IReadOnlyList<string> letters = Rows;
        for (int j = 0; j < Height; j++)
            for (int i = 0; i < Width; i++)
            {
                int at = j * Width + i;
                if (!writes[at]) continue;
                string dry = "";
                foreach (StructureLetter own in kind.Legend)
                    if (own.Letter == letters[j][i]) dry = own.DryObject;
                bool greens = ground[at] != Tiles.None && Tiles.Of(ground[at]).Greens;
                if (dry.Length == 0 && !greens) continue;
                double damp = map.Damp(X + i, Y + j) + 0.16 * (Noise.VNoise((X + i) / 3.0, (Y + j) / 3.0, salt ^ Parts.Leans) - 0.5);
                if (dry.Length > 0 && damp < 0.5) obj[at] = Tiles.Named(dry)!.Id;
                if (!greens) continue;
                if (groundState == null) (over, groundState, objState, overState) = (new ushort[writes.Length], new byte[writes.Length], new byte[writes.Length], new byte[writes.Length]);
                groundState[at] = (byte)Math.Floor(Tiles.MostGreens * Num.Clamp((damp - GreenFrom) / (GreenTo - GreenFrom), 0, 1) + 0.5);
            }
    }

    // From how much of the damp land on such a ground begins to be green, and where it is wholly so.
    const double GreenFrom = 0.74, GreenTo = 1.02;

    /// <summary>The letters a kind's form lays, drawn from its own generator.</summary>
    public static string[] LettersOf(StructureRule rule, Mulberry32 random) => rule.Kind.Form switch
    {
        StructureForm.Stamp => Stamp.Lay(rule, random),
        StructureForm.Grown => Grown.Lay(rule, random),
        StructureForm.Joined => Joined.Lay(rule, random),
        StructureForm.Ringed => Ringed.Lay(rule, random),
        StructureForm.Mined => Mined.Lay(rule, random),
        _ => throw new NotSupportedException($"The form {rule.Kind.Form} is not laid yet."),
    };

    // How far each tile round it lies from what it writes: worked out for one that has rock of its own round it, when first asked (Girdles.cs).
    byte[]? girded;

    /// <summary>How far a tile lies from what it writes, in thirds of a tile, for one within Girdles.Farthest of its rectangle.</summary>
    internal int Girded(int x, int y)
    {
        girded ??= Girdles.Around((i, j) => writes[j * Width + i], Width, Height);
        return girded[(y - Y + Girdles.Farthest) * (Width + 2 * Girdles.Farthest) + x - X + Girdles.Farthest];
    }

    /// <summary>True if a tile is inside its rectangle.</summary>
    public bool Covers(int x, int y) => x >= X && x < X + Width && y >= Y && y < Y + Height;

    /// <summary>True if a tile is within so many tiles of its rectangle, across or down.</summary>
    public bool Near(int x, int y, int within) => x >= X - within && x < X + Width + within && y >= Y - within && y < Y + Height + within;

    /// <summary>True if it writes a tile within so many tiles of one, across or down: not on its '?', where the cave stays.</summary>
    public bool WritesNear(int x, int y, int within)
    {
        if (!Near(x, y, within)) return false;
        for (int j = Math.Max(y - within, Y); j <= Math.Min(y + within, Y + Height - 1); j++)
            for (int i = Math.Max(x - within, X); i <= Math.Min(x + within, X + Width - 1); i++)
                if (writes[(j - Y) * Width + (i - X)]) return true;
        return false;
    }

    /// <summary>
    /// True if a tile is in one of its bays (Clearing.cs), their edges moved by so much wander, and it does not shut it:
    /// a bay opens the cave round it and its '?' that reach its edge, never a tile it writes nor a pocket it walls in.
    /// </summary>
    public bool Hugs(int x, int y, double wander)
    {
        if (!Near(x, y, Clearing.AroundReach) || Shuts(x, y)) return false;
        for (int i = 0; i < Bays.Count; i++)
            if (Ways.Covers(Bays[i], x, y, wander)) return true;
        return false;
    }

    /// <summary>True for a tile it writes, or a '?' of it walled in by what it writes: a pocket no way from its edge reaches.</summary>
    public bool Shuts(int x, int y) => Covers(x, y) && !outside[(y - Y) * Width + (x - X)];

    /// <summary>What it lays at a tile of the world: its three layers, or nothing outside it and where it says '?'.</summary>
    /// <summary>True for a tile that its letter says nobody walks to from the door: an island.</summary>
    public bool CutOff(int x, int y) => Covers(x, y) && cut.Contains(Rows[y - Y][x - X]);

    readonly HashSet<char> cut = [];

    public (ushort Ground, ushort Wall, ushort Object)? At(int x, int y)
    {
        if (!Covers(x, y)) return null;
        int at = (y - Y) * Width + (x - X);
        return writes[at] ? (ground[at], wall[at], obj[at]) : null;
    }

    /// <summary>What it lays over the ground at a tile it writes, and the states of its ground, its object and that.</summary>
    public (ushort Over, byte GroundState, byte ObjectState, byte OverState) DetailAt(int x, int y)
    {
        if (over == null || !Covers(x, y)) return default;
        int at = (y - Y) * Width + (x - X);
        return (over[at], groundState![at], objState![at], overState![at]);
    }

    /// <summary>The state of the wall it lays at a tile it writes: which rock a spring is set in (Tiles.SpringIn).</summary>
    public byte WallStateAt(int x, int y) => wallState != null && Covers(x, y) ? wallState[(y - Y) * Width + (x - X)] : (byte)0;

    /// <summary>The first tile of the world, in reading order, where it lays an object of a kind; nothing if it lays none.</summary>
    public (int X, int Y)? Find(ushort kind)
    {
        int at = Array.IndexOf(obj, kind);
        return at < 0 ? null : (X + at % Width, Y + at / Width);
    }

    /// <summary>True if it lays a tile of a kind anywhere: a ground, a wall or an object.</summary>
    public bool Has(ushort kind) => Array.IndexOf(ground, kind) >= 0 || Array.IndexOf(obj, kind) >= 0 || Array.IndexOf(wall, kind) >= 0;

    /// <summary>Its middle tile.</summary>
    public (int X, int Y) Middle => (X + Width / 2, Y + Height / 2);
}
