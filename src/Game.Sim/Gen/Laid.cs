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

    // Its '?' tiles that reach its edge through other '?' tiles: the cave round it comes in there; the rest it walls in.
    readonly bool[] outside;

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

    /// <summary>The bays round it (Clearing.cs): hollows against its edge in a few places, opened with the cave round it.</summary>
    public IReadOnlyList<Chamber> Bays { get; }

    /// <summary>A structure laid from its letters, its first tile at (x, y), in a biome; its bays placed with a salt (the seed's).</summary>
    public Laid(StructureRule rule, IReadOnlyList<string> letters, int x, int y, int biomeIndex, BiomeRule biome, int salt = 0)
    {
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
        for (int j = 0; j < Height; j++)
            for (int i = 0; i < Width; i++)
            {
                char letter = letters[j][i];
                int at = j * Width + i;
                if (Letters.Lay(letter, biome, rule.Kind.Legend, rule.Floor) is { } layers)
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

    /// <summary>The letters a kind's form lays, drawn from its own generator.</summary>
    public static string[] LettersOf(StructureRule rule, Mulberry32 random) => rule.Kind.Form switch
    {
        StructureForm.Stamp => Stamp.Lay(rule, random),
        StructureForm.Grown => Grown.Lay(rule, random),
        StructureForm.Joined => Joined.Lay(rule, random),
        StructureForm.Ringed => Ringed.Lay(rule, random),
        _ => throw new NotSupportedException($"The form {rule.Kind.Form} is not laid yet."),
    };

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
    public (ushort Ground, ushort Wall, ushort Object)? At(int x, int y)
    {
        if (!Covers(x, y)) return null;
        int at = (y - Y) * Width + (x - X);
        return writes[at] ? (ground[at], wall[at], obj[at]) : null;
    }

    /// <summary>Its middle tile.</summary>
    public (int X, int Y) Middle => (X + Width / 2, Y + Height / 2);
}
