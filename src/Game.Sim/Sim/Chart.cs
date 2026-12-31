// What the player has seen of the world, for the map they always have with them (decision 0155; the owner, 25 December 2026: "I think the map should be something you always have (om M click)"). It is filled in as they walk: what can be seen from where they stand,
// that is what lies open round them as far as a window shows, and the rock about it, but nothing behind a wall or a shut door. For each tile it keeps the one thing a map would show there: the wall, or what stands on the ground if it stands in the way, or else
// what is laid on the ground, or the ground. Beside that it holds the places they have found, and marks of their own.
//
// It decides nothing, and nothing in the rules reads it but what somebody at the tavern asks (whether a place has been found). So it is not hashed; it is saved beside the world: the tiles in a file of their own (Saves/ChartFile.cs), the places and the marks in
// world.json. A sheet of it once handed to a save is never changed again, but copied first, so that the save's worker may take its time.

using Engine;
using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Game.Sim;

public sealed class Chart
{
    /// <summary>How far off a tile is seen, across and down, and how far one can go to it round corners, in tiles: about what a window shows.</summary>
    public const int Across = 15, Down = 10, Round = 19;

    /// <summary>How many ticks lie between two looks; and the most marks of their own the player can set.</summary>
    public const int LooksEvery = 8, MarksMost = 12;

    const int Wide = 2 * Across + 1, High = 2 * Down + 1;

    sealed class Sheet
    {
        public ushort[] Kinds = new ushort[Chunk.Area];
        public bool Shared;
    }

    readonly GameSession s;
    readonly Dictionary<(int X, int Y), Sheet> sheets = [];
    readonly List<ChartPlace> places = [];
    readonly List<(int X, int Y)> marks = [];
    readonly List<ChartPlace> told = [];
    readonly byte[] steps = new byte[Wide * High];
    readonly int[] queue = new int[Wide * High];
    (int X, int Y) stood = (int.MinValue, 0);
    long looked = long.MinValue / 2;
    int inside = -1;

    internal Chart(GameSession session) => s = session;

    /// <summary>Goes up each time something new is on it.</summary>
    public int Version { get; private set; }

    /// <summary>True while it holds something no save has written.</summary>
    public bool Unsaved { get; private set; }

    /// <summary>How many tiles of a chunk's size have something on them.</summary>
    public int Sheets => sheets.Count;

    /// <summary>The places found, the first found first; and the player's own marks, in tiles.</summary>
    public IReadOnlyList<ChartPlace> Places => places;

    /// <summary>The places they have only been told of, by the hermit (decision 0215): each until they have found it.</summary>
    public IReadOnlyList<ChartPlace> Told => told;

    /// <summary>True for a place they have found or been told of.</summary>
    public bool Knows(ChartPlace place) => places.Contains(place) || told.Contains(place);

    /// <summary>Somebody tells them of a place: it goes on to their map as one they have still to find.</summary>
    public void Tell(ChartPlace place)
    {
        if (Knows(place)) return;
        told.Add(place);
        Version++;
    }

    /// <summary>The kind of structure or hollow the player stood in at the last look round, by its place in the tables; -1 for none.</summary>
    public int Inside => inside;

    /// <summary>What Inside is on the strand, where goblins have come ashore: that is no structure, and has no number.</summary>
    public const int Ashore = -2;

    public IReadOnlyList<(int X, int Y)> Marks => marks;

    /// <summary>What a map shows on a tile: a kind of wall, of thing or of ground; Tiles.None where nothing has been seen.</summary>
    public ushort At(int x, int y) => sheets.TryGetValue((Num.FloorDiv(x, Chunk.Size), Num.FloorDiv(y, Chunk.Size)), out Sheet? sheet) ? sheet.Kinds[Num.FloorMod(y, Chunk.Size) * Chunk.Size + Num.FloorMod(x, Chunk.Size)] : Tiles.None;

    /// <summary>What it shows on a rectangle of tiles, row by row into `into`: for whoever draws it.</summary>
    public void Copy(int left, int top, int wide, int high, Span<ushort> into)
    {
        into[..(wide * high)].Clear();
        for (int cy = Num.FloorDiv(top, Chunk.Size); cy * Chunk.Size < top + high; cy++)
            for (int cx = Num.FloorDiv(left, Chunk.Size); cx * Chunk.Size < left + wide; cx++)
            {
                if (!sheets.TryGetValue((cx, cy), out Sheet? sheet)) continue;
                int x0 = Math.Max(left, cx * Chunk.Size), x1 = Math.Min(left + wide, (cx + 1) * Chunk.Size), y0 = Math.Max(top, cy * Chunk.Size), y1 = Math.Min(top + high, (cy + 1) * Chunk.Size);
                for (int y = y0; y < y1; y++) sheet.Kinds.AsSpan((y - cy * Chunk.Size) * Chunk.Size + x0 - cx * Chunk.Size, x1 - x0).CopyTo(into[((y - top) * wide + x0 - left)..]);
            }
    }

    /// <summary>The rectangle of tiles that everything on it lies in; nothing if there is nothing on it.</summary>
    public (int X, int Y, int Wide, int High)? Bounds
    {
        get
        {
            if (sheets.Count == 0) return null;
            int x0 = int.MaxValue, y0 = int.MaxValue, x1 = int.MinValue, y1 = int.MinValue;
            foreach ((int x, int y) in sheets.Keys) (x0, y0, x1, y1) = (Math.Min(x0, x), Math.Min(y0, y), Math.Max(x1, x), Math.Max(y1, y));
            return (x0 * Chunk.Size, y0 * Chunk.Size, (x1 - x0 + 1) * Chunk.Size, (y1 - y0 + 1) * Chunk.Size);
        }
    }

    /// <summary>True if a place of a kind has been found.</summary>
    public bool Found(string name)
    {
        foreach (ChartPlace place in places)
            if (place.Name == name) return true;
        return false;
    }

    /// <summary>Sets a mark on a tile, or takes one away that is within `near` tiles of it. A mark too many takes the oldest away.</summary>
    public void Mark(int x, int y, int near)
    {
        for (int k = 0; k < marks.Count; k++)
            if (Math.Abs(marks[k].X - x) <= near && Math.Abs(marks[k].Y - y) <= near)
            {
                marks.RemoveAt(k);
                return;
            }
        if (marks.Count == MarksMost) marks.RemoveAt(0);
        marks.Add((x, y));
    }

    // A look round, a few times a second: at once where the player has come to another tile, and now and then where they stand, for what has been dug or built.
    internal void Step()
    {
        if (s.TickNo % LooksEvery != 0) return;
        (int X, int Y) at = (Num.FloorToInt(s.Player.Body.X / World.TS), Num.FloorToInt(s.Player.Body.Y / World.TS));
        if (at == stood && s.TickNo - looked < 5 * LooksEvery) return;
        (stood, looked) = (at, s.TickNo);
        Look(at.X, at.Y);
        Finds(at.X, at.Y);
    }

    /// <summary>What can be seen from a tile goes on to the map.</summary>
    public void Look(int x, int y)
    {
        World world = s.World;
        Array.Clear(steps);
        int left = x - Across, top = y - Down, from = 0, to = 0;
        steps[Down * Wide + Across] = 1;
        queue[to++] = Down * Wide + Across;
        Put(x, y, KindAt(world, x, y));
        while (from < to)
        {
            int i = queue[from++], u = i % Wide, v = i / Wide, far = steps[i];
            for (int dv = -1; dv <= 1; dv++)
                for (int du = -1; du <= 1; du++)
                {
                    int a = u + du, b = v + dv;
                    if ((uint)a >= Wide || (uint)b >= High || steps[b * Wide + a] != 0) continue;
                    int tx = left + a, ty = top + b;
                    if (world.ChunkAt(tx, ty) == null) continue;
                    bool shut = Shuts(world, tx, ty);
                    // Not through the corner where two walls meet.
                    if (du != 0 && dv != 0 && !shut && Shuts(world, tx, ty - dv) && Shuts(world, tx - du, ty)) continue;
                    steps[b * Wide + a] = (byte)(shut ? 255 : far + 1);
                    Put(tx, ty, KindAt(world, tx, ty));
                    if (!shut && far + 1 < Round) queue[to++] = b * Wide + a;
                }
        }
    }

    // Whether one cannot look past a tile: a wall, or a door that is shut.
    static bool Shuts(World world, int x, int y) => world.IsWall(x, y) || world.GetTile(TileLayer.Object, x, y) is not Tiles.None and var thing && Tiles.Of(thing) is { Opens.Length: > 0, Blocks: true };

    // The one thing a map shows on a tile.
    static ushort KindAt(World world, int x, int y)
    {
        if (world.GetTile(TileLayer.Wall, x, y) is not Tiles.None and var wall) return wall;
        ushort thing = world.GetTile(TileLayer.Object, x, y);
        if (thing != Tiles.None && Tiles.Of(thing) is { Blocks: true, Unseen: false }) return thing;
        return world.GetTile(TileLayer.Floor, x, y) is not Tiles.None and var floor ? floor : world.GetTile(TileLayer.Ground, x, y);
    }

    /// <summary>Puts something on it that the player has not seen themselves: what a sea chart shows (Shore.Calls.cs, decision 0168).</summary>
    internal void Draw(int x, int y, ushort kind) => Put(x, y, kind);

    void Put(int x, int y, ushort kind)
    {
        (int, int) key = (Num.FloorDiv(x, Chunk.Size), Num.FloorDiv(y, Chunk.Size));
        if (!sheets.TryGetValue(key, out Sheet? sheet))
        {
            if (kind == Tiles.None) return;
            sheets.Add(key, sheet = new Sheet());
        }
        int i = Num.FloorMod(y, Chunk.Size) * Chunk.Size + Num.FloorMod(x, Chunk.Size);
        if (sheet.Kinds[i] == kind) return;
        if (sheet.Shared) (sheet.Kinds, sheet.Shared) = ((ushort[])sheet.Kinds.Clone(), false);
        sheet.Kinds[i] = kind;
        Version++;
        Unsaved = true;
    }

    // The place the player has come into, if it is one and they have not been there.
    void Finds(int x, int y)
    {
        if (s.Generation.Plan is not { } plan) return;
        // (Where goblins have come ashore is no structure, but a place all the same: decision 0258.)
        if (plan.Landings?.At(x, y) is { } shore)
        {
            inside = Ashore;
            Finds(new ChartPlace(shore.Layout.Name, shore.X, shore.Y, shore.Layout.Wide, shore.Layout.High));
            return;
        }
        // (A room in harder rock is a place too, decision 0182; but only the kinds one seldom comes upon are put on a map.)
        MassHollow? room = plan.Masses?.HollowAt(x, y);
        int kind = room?.Rule.Index ?? plan.StructureAt(x, y), was = inside;
        inside = kind;
        if (kind < 0 || kind == was) return;
        if (room != null)
        {
            Laid there = room.Laid(plan);
            if (room.Rule.Kind.Sites[0].Weight <= 0) Finds(new ChartPlace(room.Rule.Kind.Name, there.X, there.Y, there.Width, there.Height));
            return;
        }
        foreach (Laid laid in plan.PlacedIn(x, y, x, y))
            Finds(new ChartPlace(plan.Structures.All[laid.Kind].Kind.Name, laid.X, laid.Y, laid.Width, laid.Height));
    }

    void Finds(ChartPlace place)
    {
        if (places.Contains(place)) return;
        places.Add(place);
        told.Remove(place);
        Version++;
    }

    // ---- for a save ----

    /// <summary>Every sheet of it as it stands now, for a save's worker: none of them changes any more.</summary>
    public List<(int Cx, int Cy, ushort[] Kinds)> Share()
    {
        var all = new List<(int, int, ushort[])>(sheets.Count);
        foreach (((int cx, int cy), Sheet sheet) in sheets)
        {
            sheet.Shared = true;
            all.Add((cx, cy, sheet.Kinds));
        }
        Unsaved = false;
        return all;
    }

    /// <summary>The save that was to write it did not: it is still to be written.</summary>
    public void NotSaved() => Unsaved = true;

    /// <summary>Puts back what a save held.</summary>
    public void Restore(IEnumerable<(int Cx, int Cy, ushort[] Kinds)> kept)
    {
        foreach ((int cx, int cy, ushort[] kinds) in kept) sheets[(cx, cy)] = new Sheet { Kinds = kinds };
        Version++;
    }

    public void Restore(IEnumerable<ChartPlace> found, IEnumerable<(int X, int Y)> marked, IEnumerable<ChartPlace> toldOf)
    {
        places.AddRange(found);
        told.AddRange(toldOf);
        marks.AddRange(marked);
        Version++;
    }
}
