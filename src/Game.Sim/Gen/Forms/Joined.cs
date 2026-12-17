// A joined structure (decision 0052; its pieces are Content's StructurePiece): pieces written as text, joined at their
// doors, laid as letters like any other form (Laid.cs resolves them in the biome it is placed in).
//
// It begins with an entry piece, chosen by weight and turned as the structure's generator says; one of its doors,
// chosen too, is the way in, and nothing is joined in a strip three tiles wide straight out of it, so it stays a way
// out. Each other door, in the order they were opened, is met by a piece: one chosen by weight among the pieces that
// are not entries, turned, that has a door facing it; set so that its door lies beside the open one; if it overlaps
// no piece, keeps off the strip and leaves the whole no wider nor higher than the kind's Spread, it is joined there,
// and its other doors are opened in turn. A door is given at most MostTries pieces, and no more than MostPieces are
// joined; a door no piece meets becomes the wall beside it. Two doors met become the floor inside them. If the way in
// is not on the edge of the whole, a way of its floor, walled, runs straight out to it.

using Engine;
using Game.Content;

namespace Game.Gen.Forms;

public static class Joined
{
    /// <summary>How many pieces a door is given at most, and how many pieces are joined at most.</summary>
    public const int MostTries = 8, MostPieces = 24;

    /// <summary>A joined structure's letters, from its own generator.</summary>
    public static string[] Lay(StructureRule rule, Mulberry32 random) => Lay(rule.Kind, random, out _, out _, out _, out _);

    /// <summary>
    /// A joined structure's letters, the pieces joined (each a rectangle of the letters), the doors met (each pair of
    /// tiles), how many pieces were tried and how many doors were opened.
    /// </summary>
    public static string[] Lay(StructureKind kind, Mulberry32 random, out List<(int X, int Y, int Width, int Height)> pieces,
        out List<(int AX, int AY, int BX, int BY)> met, out int tries, out int opened)
    {
        var placed = new List<(int X, int Y, string[] Rows)>();
        var open = new Queue<(int X, int Y, int Dx, int Dy)>();
        var shut = new List<(int X, int Y, int Dx, int Dy)>();
        met = [];
        tries = 0;

        StructurePiece[] entries = [.. kind.Pieces.Where(p => p.Entry)], others = [.. kind.Pieces.Where(p => !p.Entry)];
        if (others.Length == 0) others = kind.Pieces;
        string[] first = Turned(Pick(entries, random), kind, random);
        placed.Add((0, 0, first));
        List<(int X, int Y, int Dx, int Dy)> firstDoors = DoorsOf(first);
        (int X, int Y, int Dx, int Dy) wayIn = firstDoors[random.Below(firstDoors.Count)];
        foreach (var door in firstDoors)
            if (door != wayIn) open.Enqueue(door);
        opened = open.Count;
        (int x0, int y0, int x1, int y1) box = (0, 0, first[0].Length - 1, first.Length - 1);

        while (open.Count > 0)
        {
            var door = open.Dequeue();
            bool joined = false;
            for (int t = 0; t < MostTries && !joined && placed.Count < MostPieces; t++)
            {
                tries++;
                string[] rows = Turned(Pick(others, random), kind, random);
                List<(int X, int Y, int Dx, int Dy)> doors = DoorsOf(rows), facing = [.. doors.Where(d => d.Dx == -door.Dx && d.Dy == -door.Dy)];
                if (facing.Count == 0) continue;
                var meets = facing[random.Below(facing.Count)];
                int px = door.X + door.Dx - meets.X, py = door.Y + door.Dy - meets.Y, width = rows[0].Length, height = rows.Length;
                (int x0, int y0, int x1, int y1) grown = (Math.Min(box.x0, px), Math.Min(box.y0, py), Math.Max(box.x1, px + width - 1), Math.Max(box.y1, py + height - 1));
                if (grown.x1 - grown.x0 + 1 > kind.Spread || grown.y1 - grown.y0 + 1 > kind.Spread) continue;
                if (placed.Any(p => px < p.X + p.Rows[0].Length && p.X < px + width && py < p.Y + p.Rows.Length && p.Y < py + height)) continue;
                if (Strip(wayIn, px, py, width, height)) continue;
                placed.Add((px, py, rows));
                met.Add((door.X, door.Y, px + meets.X, py + meets.Y));
                foreach (var d in doors)
                    if (d != meets)
                    {
                        open.Enqueue((px + d.X, py + d.Y, d.Dx, d.Dy));
                        opened++;
                    }
                box = grown;
                joined = true;
            }
            if (!joined) shut.Add(door);
        }

        // The letters of the whole: the cave where no piece is, each piece as it is written.
        int across = box.x1 - box.x0 + 1, down = box.y1 - box.y0 + 1;
        var letters = new char[across, down];
        for (int y = 0; y < down; y++)
            for (int x = 0; x < across; x++) letters[x, y] = Letters.Keep;
        pieces = [];
        foreach ((int px, int py, string[] rows) in placed)
        {
            pieces.Add((px - box.x0, py - box.y0, rows[0].Length, rows.Length));
            for (int j = 0; j < rows.Length; j++)
                for (int i = 0; i < rows[0].Length; i++) letters[px - box.x0 + i, py - box.y0 + j] = rows[j][i];
        }
        char At(int x, int y) => letters[x - box.x0, y - box.y0];
        void Set(int x, int y, char c) => letters[x - box.x0, y - box.y0] = c;
        // Doors met become the floor inside them; doors no piece met, the wall beside them.
        foreach ((int ax, int ay, int bx, int by) in met)
        {
            Set(ax, ay, FloorInside(At, ax, ay, bx - ax, by - ay));
            Set(bx, by, FloorInside(At, bx, by, ax - bx, ay - by));
        }
        foreach ((int x, int y, int dx, int dy) in shut) Set(x, y, At(x + Math.Abs(dy), y + Math.Abs(dx)));
        // The way in, straight out to the edge of the whole if it is not on it, walled with the wall beside it.
        char floor = FloorInside(At, wayIn.X, wayIn.Y, wayIn.Dx, wayIn.Dy), wall = At(wayIn.X + Math.Abs(wayIn.Dy), wayIn.Y + Math.Abs(wayIn.Dx));
        (int ex, int ey) = (wayIn.X, wayIn.Y);
        while (ex + wayIn.Dx >= box.x0 && ex + wayIn.Dx <= box.x1 && ey + wayIn.Dy >= box.y0 && ey + wayIn.Dy <= box.y1)
        {
            Set(ex, ey, floor);
            (ex, ey) = (ex + wayIn.Dx, ey + wayIn.Dy);
            foreach (int side in (ReadOnlySpan<int>)[-1, 1])
                if (At(ex + side * Math.Abs(wayIn.Dy), ey + side * Math.Abs(wayIn.Dx)) == Letters.Keep) Set(ex + side * Math.Abs(wayIn.Dy), ey + side * Math.Abs(wayIn.Dx), wall);
        }
        Set(ex, ey, Letters.Door);

        var result = new string[down];
        var row = new char[across];
        for (int y = 0; y < down; y++)
        {
            for (int x = 0; x < across; x++) row[x] = letters[x, y];
            result[y] = new string(row);
        }
        return result;
    }

    /// <summary>The doors of rows of letters: each '+' on their edge, and the way out of it.</summary>
    public static List<(int X, int Y, int Dx, int Dy)> DoorsOf(IReadOnlyList<string> rows)
    {
        var doors = new List<(int, int, int, int)>();
        int width = rows[0].Length, height = rows.Count;
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                if (rows[y][x] != Letters.Door) continue;
                int dx = x == 0 ? -1 : x == width - 1 ? 1 : 0, dy = y == 0 ? -1 : y == height - 1 ? 1 : 0;
                if ((dx == 0) != (dy == 0)) doors.Add((x, y, dx, dy));
            }
        return doors;
    }

    // A piece chosen by weight.
    static StructurePiece Pick(StructurePiece[] pieces, Mulberry32 random)
    {
        int roll = random.Below(pieces.Sum(p => p.Weight));
        foreach (StructurePiece piece in pieces)
        {
            if (roll < piece.Weight) return piece;
            roll -= piece.Weight;
        }
        return pieces[^1];
    }

    // A piece's rows, in one of eight turnings if the structure's pieces may turn.
    static string[] Turned(StructurePiece piece, StructureKind kind, Mulberry32 random) =>
        Stamp.Turned(piece.Rows, kind.Turns ? random.Below(Stamp.Turnings) : 0);

    // True if a piece set at (x, y) would come into the strip three tiles wide straight out of the way in.
    static bool Strip((int X, int Y, int Dx, int Dy) wayIn, int x, int y, int width, int height)
    {
        const int Far = 1 << 16;
        (int sx0, int sx1) = wayIn.Dx < 0 ? (wayIn.X - Far, wayIn.X - 1) : wayIn.Dx > 0 ? (wayIn.X + 1, wayIn.X + Far) : (wayIn.X - 1, wayIn.X + 1);
        (int sy0, int sy1) = wayIn.Dy < 0 ? (wayIn.Y - Far, wayIn.Y - 1) : wayIn.Dy > 0 ? (wayIn.Y + 1, wayIn.Y + Far) : (wayIn.Y - 1, wayIn.Y + 1);
        return x <= sx1 && x + width - 1 >= sx0 && y <= sy1 && y + height - 1 >= sy0;
    }

    // The floor inside a door, a step in from it: that letter if it is plain ground of a piece, else the biome's ground.
    static char FloorInside(Func<int, int, char> at, int x, int y, int dx, int dy)
    {
        char inside = at(x - dx, y - dy);
        return inside is Letters.Go or Letters.Creature or Letters.Light or Letters.Door or Letters.Keep ? Letters.Ground : inside;
    }
}
