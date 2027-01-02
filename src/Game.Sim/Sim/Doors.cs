// Doors (decision 0117). A door is two kinds of tile, one shut and one open (TileKind.Opens, Shuts), and this is what turns one
// into the other: it opens by itself for the player as they walk up to it, and shuts behind them once they are past and nobody
// stands in it. Creatures open none. A door beside another opens and shuts with it, so that two are one double door.
//
// A doorway is a tile wide and a player half of one, so one who walks at it a little to one side is eased into line with it
// (Aside), and not stopped by its frame.
//
// Which doors stand open is worked out from the tiles, as the census is, and never saved: a world opened again has the open
// doors its tiles say, and shuts those the player is not at on the first tick.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed class Doors
{
    /// <summary>How far ahead of the player's body, the way they walk, a door opens; and how near they keep it open, in art pixels.</summary>
    public const double Ahead = 9, Keeps = 21;

    readonly GameSession s;
    readonly List<(int X, int Y)> open = [];

    public Doors(GameSession session)
    {
        s = session;
        foreach (Chunk chunk in s.World.Chunks) Find(chunk);
        s.World.ChunkAdded += Find;
        s.World.ChunkRemoved += chunk => open.RemoveAll(d => Num.FloorDiv(d.X, Chunk.Size) == chunk.Cx && Num.FloorDiv(d.Y, Chunk.Size) == chunk.Cy);
        s.World.TileChanged += Changed;
    }

    /// <summary>
    /// The way the player is eased this tick, across the way they walk, to come through the doorway ahead of them: a part of a
    /// walk, or nothing.
    /// </summary>
    public (double X, double Y) Aside { get; private set; }

    /// <summary>The doors that stand open.</summary>
    public IReadOnlyList<(int X, int Y)> Open => open;

    void Find(Chunk chunk)
    {
        ushort[] objects = chunk.Tiles(TileLayer.Object);
        for (int i = 0; i < Chunk.Area; i++)
            if (Tiles.ShutOf[objects[i]] != Tiles.None) open.Add((chunk.Cx * Chunk.Size + i % Chunk.Size, chunk.Cy * Chunk.Size + i / Chunk.Size));
    }

    void Changed(TileChange change)
    {
        if (change.Layer != TileLayer.Object) return;
        bool was = Tiles.ShutOf[change.Before] != Tiles.None, now = Tiles.ShutOf[change.After] != Tiles.None;
        if (was && !now) open.Remove((change.X, change.Y));
        else if (now && !was) open.Add((change.X, change.Y));
    }

    /// <summary>One tick, before the player moves: what they walk up to opens, and what they have left shuts.</summary>
    public void Step(in PlayerInput input)
    {
        Body body = s.Player.Body;
        Aside = default;
        if (s.Player.Alive)
        {
            // Each way they walk by itself, so that one who walks along a wall opens no door in it.
            if (input.MoveX != 0) OpenAt(body with { X = body.X + Math.Sign(input.MoveX) * Ahead });
            if (input.MoveY != 0) OpenAt(body with { Y = body.Y + Math.Sign(input.MoveY) * Ahead });
            if (input.MoveX == 0 && input.MoveY != 0) Aside = (Off(body.X, body.Y + Math.Sign(input.MoveY) * Ahead, body.HalfW, down: true), 0);
            if (input.MoveY == 0 && input.MoveX != 0) Aside = (0, Off(body.Y, body.X + Math.Sign(input.MoveX) * Ahead, body.HalfH, down: false));
        }
        // And for whoever walks with the player, who comes after them (decision 0148).
        if (s.Company.With is { } friend && (Math.Abs(friend.Body.VX) > 4 || Math.Abs(friend.Body.VY) > 4))
        {
            if (Math.Abs(friend.Body.VX) > 4) OpenAt(friend.Body with { X = friend.Body.X + Math.Sign(friend.Body.VX) * Ahead });
            if (Math.Abs(friend.Body.VY) > 4) OpenAt(friend.Body with { Y = friend.Body.Y + Math.Sign(friend.Body.VY) * Ahead });
        }
        for (int i = open.Count - 1; i >= 0; i--)
        {
            (int x, int y) = open[i];
            if (!Kept(x, y)) Turn(x, y, Tiles.ShutOf, Cues.DoorShuts);
        }
    }

    // How a body has to go across its way to be clear of the frame of an open door ahead: -1, 1, or 0 if there is none, or it is
    // clear already. `across` is where its middle is across its way, `along` where it is about to be along it.
    double Off(double across, double along, double half, bool down)
    {
        int row = Num.FloorToInt(along / World.TS);
        for (int side = -1; side <= 1; side += 2)
        {
            int column = Num.FloorToInt((across + side * half) / World.TS);
            if (Tiles.ShutOf[s.World.GetTile(TileLayer.Object, down ? column : row, down ? row : column)] == Tiles.None) continue;
            double off = (column + 0.5) * World.TS - across;
            return Math.Abs(off) > World.TS / 2.0 - half - 0.5 ? Math.Sign(off) * Eases : 0;
        }
        return 0;
    }

    /// <summary>How strongly one is eased into line with a doorway, as a share of their walk.</summary>
    public const double Eases = 0.7;

    /// <summary>Opens the door on a tile, if it is a shut one, for somebody who is about to walk through it (Wayfinding.cs).</summary>
    internal void OpensFor(int x, int y)
    {
        if (!Turn(x, y, Tiles.OpenOf, Cues.DoorOpens)) return;
        foreach ((int dx, int dy) in Beside) Turn(x + dx, y + dy, Tiles.OpenOf, "");
    }

    void OpenAt(in Body body)
    {
        int x0 = Num.FloorToInt((body.X - body.HalfW) / World.TS), x1 = Num.FloorToInt((body.X + body.HalfW) / World.TS);
        int y0 = Num.FloorToInt((body.Y - body.HalfH) / World.TS), y1 = Num.FloorToInt((body.Y + body.HalfH) / World.TS);
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                if (!body.Covers(x, y) || !Turn(x, y, Tiles.OpenOf, Cues.DoorOpens)) continue;
                // Its other half with it.
                foreach ((int dx, int dy) in Beside) Turn(x + dx, y + dy, Tiles.OpenOf, "");
            }
    }

    static readonly IReadOnlyList<(int X, int Y)> Beside = [(1, 0), (-1, 0), (0, 1), (0, -1)];

    // Turns a door into what a table has for it, and says so; nothing for a tile the table has nothing for.
    bool Turn(int x, int y, IReadOnlyList<ushort> into, string cue)
    {
        ushort becomes = into[s.World.GetTile(TileLayer.Object, x, y)];
        if (becomes == Tiles.None) return false;
        s.World.SetTile(TileLayer.Object, x, y, becomes);
        s.Sounds.At(cue, (x + 0.5) * World.TS, (y + 0.5) * World.TS);
        return true;
    }

    // True while the player is at a door, or anyone is in it.
    bool Kept(int x, int y)
    {
        Body player = s.Player.Body;
        if (s.Company.With is { } friend && (friend.Body.Covers(x, y) || Math.Abs(friend.Body.X - (x + 0.5) * World.TS) < 18 && Math.Abs(friend.Body.Y - (y + 0.5) * World.TS) < 18)) return true;
        if (s.Player.Alive)
        {
            double dx = Math.Max(0, Math.Max(x * World.TS - player.X, player.X - (x + 1) * World.TS)), dy = Math.Max(0, Math.Max(y * World.TS - player.Y, player.Y - (y + 1) * World.TS));
            if (dx * dx + dy * dy <= Keeps * Keeps) return true;
        }
        if (player.Covers(x, y) || s.Hermit.Near(x, y)) return true;
        foreach (Mob mob in s.Mobs.All)
            if (mob.Body.Covers(x, y)) return true;
        return false;
    }
}
