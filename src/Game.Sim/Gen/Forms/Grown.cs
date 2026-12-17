// A grown structure (decision 0052; its rule is Content's GrownRule): rooms grown by rules from a square grid of slots,
// laid as letters like any other form (Laid.cs resolves them in the biome it is placed in).
//
// The walk begins at a slot on the grid's edge, chosen by the structure's generator, and goes on from the slot it is
// in to a neighbour not yet entered, chosen by the generator, or, where none is left, back to the slot it came from;
// a room grows in each slot entered, until so many rooms stand or no slot is left to enter. Each step enters a slot
// or leaves one, so the walk takes at most 2 · slots² steps (MostSteps). A room is so large inside, set somewhere in
// its slot with its walls ('W') inside the slot too, and is joined to the room it was entered from by a way of ground
// ('G') one tile wide, across then down or down then across, walled where it passes through the cave. The first room
// has a way straight out across the grid's edge to a door ('+'), and the place /go stands the player ('@'). Every slot
// entered is the biome's rock but for its room and ways, so the whole is a mass of rock with rooms cut in it; a slot
// never entered is the cave ('?'). One room in so many holds a light ('L') and one in so many a place for a creature
// ('C').

using Engine;
using Game.Content;

namespace Game.Gen.Forms;

public static class Grown
{
    /// <summary>The most steps the walk over a grid of so many slots a side may take: each slot entered once and left once.</summary>
    public static int MostSteps(int slots) => 2 * slots * slots;

    /// <summary>A grown structure's letters, from its own generator.</summary>
    public static string[] Lay(StructureRule rule, Mulberry32 random) => Lay(rule.Kind.Grown!, random, out _, out _);

    /// <summary>A grown structure's letters from its rule, how many steps its walk took and how many rooms it grew.</summary>
    public static string[] Lay(GrownRule rule, Mulberry32 random, out int steps, out int grew)
    {
        int slots = rule.Slots, size = rule.SlotSize, side = slots * size;
        var letters = new char[side, side];
        for (int y = 0; y < side; y++)
            for (int x = 0; x < side; x++) letters[x, y] = Letters.Keep;

        // The first slot: one on the grid's edge, and which edge its door is on.
        int edge = random.Below(4), along = random.Below(slots);
        (int sx, int sy, int dx, int dy) = edge switch
        {
            0 => (along, 0, 0, -1),
            1 => (slots - 1, along, 1, 0),
            2 => (along, slots - 1, 0, 1),
            _ => (0, along, -1, 0),
        };
        int wanted = random.Between(rule.FewestRooms, Math.Min(rule.MostRooms, slots * slots));

        // The walk, and a room in each slot entered, joined to the room it was entered from.
        var rooms = new List<(int X0, int Y0, int X1, int Y1)>();
        var entered = new bool[slots, slots];
        var path = new Stack<(int Sx, int Sy, int Room)>();
        rooms.Add(Room(rule, random, sx, sy, letters));
        entered[sx, sy] = true;
        path.Push((sx, sy, 0));
        steps = 0;
        Span<(int, int)> next = stackalloc (int, int)[4];
        while (rooms.Count < wanted && path.Count > 0 && steps < MostSteps(slots))
        {
            steps++;
            (int cx, int cy, int from) = path.Peek();
            int count = 0;
            foreach ((int ox, int oy) in (ReadOnlySpan<(int, int)>)[(0, -1), (1, 0), (0, 1), (-1, 0)])
                if (cx + ox >= 0 && cx + ox < slots && cy + oy >= 0 && cy + oy < slots && !entered[cx + ox, cy + oy]) next[count++] = (cx + ox, cy + oy);
            if (count == 0)
            {
                path.Pop();
                continue;
            }
            (int nx, int ny) = next[random.Below(count)];
            entered[nx, ny] = true;
            rooms.Add(Room(rule, random, nx, ny, letters));
            Way(letters, Middle(rooms[from]), Middle(rooms[^1]), random.Below(2) == 0);
            path.Push((nx, ny, rooms.Count - 1));
        }

        // Every slot entered is rock but for its room and ways: the warren is a mass of rock with its rooms cut in it.
        for (int y = 0; y < side; y++)
            for (int x = 0; x < side; x++)
                if (entered[x / size, y / size] && letters[x, y] == Letters.Keep) letters[x, y] = Letters.Wall;

        // The way out of the first room, straight across the grid's edge to its door.
        (int mx, int my) = Middle(rooms[0]);
        (int ex, int ey) = dx != 0 ? (dx < 0 ? 0 : side - 1, my) : (mx, dy < 0 ? 0 : side - 1);
        Way(letters, (mx, my), (ex, ey), across: dx != 0);
        letters[ex, ey] = Letters.Door;
        letters[mx, my] = Letters.Go;

        // What the rooms hold: a light in a corner, a place for a creature beside the middle.
        for (int i = 0; i < rooms.Count; i++)
        {
            (int x0, int y0, int x1, int y1) = rooms[i];
            if (rule.LightOneIn > 0 && random.Below(rule.LightOneIn) == 0) letters[x0, y0] = Letters.Light;
            if (rule.LifeOneIn > 0 && random.Below(rule.LifeOneIn) == 0 && letters[x1, y1] == Letters.Ground) letters[x1, y1] = Letters.Creature;
        }

        grew = rooms.Count;
        var rows = new string[side];
        var row = new char[side];
        for (int y = 0; y < side; y++)
        {
            for (int x = 0; x < side; x++) row[x] = letters[x, y];
            rows[y] = new string(row);
        }
        return rows;
    }

    // A room in a slot: so large inside, set somewhere in the slot with its walls inside it too. Its inside, as tiles.
    static (int X0, int Y0, int X1, int Y1) Room(GrownRule rule, Mulberry32 random, int sx, int sy, char[,] letters)
    {
        int width = random.Between(rule.Smallest, rule.Largest), height = random.Between(rule.Smallest, rule.Largest);
        int x0 = sx * rule.SlotSize + 1 + random.Below(rule.SlotSize - width - 1), y0 = sy * rule.SlotSize + 1 + random.Below(rule.SlotSize - height - 1);
        for (int y = y0 - 1; y <= y0 + height; y++)
            for (int x = x0 - 1; x <= x0 + width; x++)
            {
                bool inside = x >= x0 && x < x0 + width && y >= y0 && y < y0 + height;
                if (inside) letters[x, y] = Letters.Ground;
                else if (letters[x, y] == Letters.Keep) letters[x, y] = Letters.Wall;
            }
        return (x0, y0, x0 + width - 1, y0 + height - 1);
    }

    static (int X, int Y) Middle((int X0, int Y0, int X1, int Y1) room) => ((room.X0 + room.X1) / 2, (room.Y0 + room.Y1) / 2);

    // A way of ground one tile wide from one tile to another, across then down or down then across, walled where it
    // passes through the cave.
    static void Way(char[,] letters, (int X, int Y) from, (int X, int Y) to, bool across)
    {
        (int X, int Y) bend = across ? (to.X, from.Y) : (from.X, to.Y);
        Line(letters, from, bend);
        Line(letters, bend, to);
    }

    static void Line(char[,] letters, (int X, int Y) from, (int X, int Y) to)
    {
        int sx = Math.Sign(to.X - from.X), sy = Math.Sign(to.Y - from.Y);
        int side0 = letters.GetLength(0), side1 = letters.GetLength(1);
        for (int x = from.X, y = from.Y; ; x += sx, y += sy)
        {
            letters[x, y] = Letters.Ground;
            for (int j = -1; j <= 1; j++)
                for (int i = -1; i <= 1; i++)
                    if (x + i >= 0 && x + i < side0 && y + j >= 0 && y + j < side1 && letters[x + i, y + j] == Letters.Keep) letters[x + i, y + j] = Letters.Wall;
            if (x == to.X && y == to.Y) break;
        }
    }
}
