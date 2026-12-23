// Moss that lives (decision 0121; the owner: "a pathway to the ruins giving hints about torches removing moss"). Moss over a floor (`moss-carpet`) draws back from fire, quickly, and creeps in
// again where there is none, slowly; where it is heaped in a way (`moss-thicket`) it stops feet while it is grown, and no longer once it has drawn back. Whatever burns keeps it off: a torch, a
// lamp with fire in it (TileKind.Fire). The temple's own lamps, which are no fire, do not.
//
// All of it is in the tiles: how far moss has grown and how far it would is its tile's state (Content's Moss), so it is saved and hashed with the world. It moves on a beat, by the count of ticks
// and the place alone, and only near the player: what nobody sees stands as it was left. Nothing here draws a chance.
//
// A failing lamp is two kinds of tile by turns, burning and out, by the count of ticks too.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed class Overgrowth(GameSession s)
{
    /// <summary>How far from the player moss moves, in tiles across or down: a little further than a window ever shows (Spawning.Shown).</summary>
    public const int Within = Spawning.Shown + 2;

    /// <summary>Ticks from one look at it to the next. At each, moss near a fire draws back by a level.</summary>
    public const int Beat = 6;

    /// <summary>Beats between two levels as it creeps in, each tile in its own turn; and where the waking stone makes it grow.</summary>
    public const int InBeats = 7, SwellBeats = 2;

    /// <summary>How far a thicket's moss must have grown for it to stand whole, to stand at all, and to close again once it has been open.</summary>
    public const int Whole = 5, Stands = 3, Closes = 4;

    /// <summary>Ticks a failing lamp burns, and is out, by turns.</summary>
    public const int Burns = 250, Fails = 330;

    /// <summary>How many beats pass between two sounds of moss, at the least.</summary>
    const int SoundBeats = 8;

    readonly List<(int X, int Y)> fires = [];

    // When moss was last heard, in beats: for the ear alone, neither saved nor hashed.
    long heard = -SoundBeats;

    /// <summary>One tick: on a beat, everything near the player moves on by a level at the most.</summary>
    public void Step()
    {
        if (s.TickNo % Beat != 0) return;
        long beat = s.TickNo / Beat;
        int px = Num.FloorToInt(s.Player.Body.X / World.TS), py = Num.FloorToInt(s.Player.Body.Y / World.TS);
        int cx0 = Num.FloorDiv(px - Within, Chunk.Size), cx1 = Num.FloorDiv(px + Within, Chunk.Size), cy0 = Num.FloorDiv(py - Within, Chunk.Size), cy1 = Num.FloorDiv(py + Within, Chunk.Size);
        bool any = s.Waking.Swells;
        for (int cy = cy0; cy <= cy1; cy++)
            for (int cx = cx0; cx <= cx1; cx++)
            {
                if (s.Census.Count(cx, cy, Tiles.FailingLamp) + s.Census.Count(cx, cy, Tiles.FailingLampOut) > 0) Lamps(cx, cy);
                any |= s.Census.Count(cx, cy, Tiles.MossCarpet) > 0;
            }
        if (!any) return;

        fires.Clear();
        for (int cy = cy0 - 1; cy <= cy1 + 1; cy++)
            for (int cx = cx0 - 1; cx <= cx1 + 1; cx++)
                if (s.World.GetChunk(cx, cy) is { } chunk)
                    foreach (int at in s.Census.LightsIn(cx, cy))
                        if (Tiles.IsFire[chunk.Tiles(TileLayer.Object)[at]]) fires.Add((chunk.TileX + at % Chunk.Size, chunk.TileY + at / Chunk.Size));

        (int back, int into, int bx, int by, int ix, int iy) = (0, 0, 0, 0, 0, 0);
        for (int cy = cy0; cy <= cy1; cy++)
            for (int cx = cx0; cx <= cx1; cx++)
            {
                if (s.World.GetChunk(cx, cy) is not { } chunk || (!s.Waking.Swells && s.Census.Count(cx, cy, Tiles.MossCarpet) == 0)) continue;
                for (int at = 0; at < Chunk.Area; at++)
                {
                    int x = chunk.TileX + at % Chunk.Size, y = chunk.TileY + at / Chunk.Size;
                    if (Math.Abs(x - px) > Within || Math.Abs(y - py) > Within) continue;
                    int moved = Move(chunk, at, x, y, beat);
                    if (moved < 0) (back, bx, by) = (back + 1, bx + x, by + y);
                    else if (moved > 0) (into, ix, iy) = (into + 1, ix + x, iy + y);
                }
            }
        if (beat - heard < SoundBeats || Math.Max(back, into) < 3) return;
        heard = beat;
        if (back >= into) s.Sounds.At(Cues.MossBack, (bx / (double)back + 0.5) * World.TS, (by / (double)back + 0.5) * World.TS);
        else s.Sounds.At(Cues.MossIn, (ix / (double)into + 0.5) * World.TS, (iy / (double)into + 0.5) * World.TS);
    }

    // One tile: a level nearer to what it should be. It gives back which way it went, or 0.
    int Move(Chunk chunk, int at, int x, int y, long beat)
    {
        ushort floor = chunk.Tiles(TileLayer.Floor)[at];
        int swell = s.Waking.Swells ? s.Waking.SwellAt(x, y) : 0;
        int now = 0, would = 0;
        if (floor == Tiles.MossCarpet)
        {
            byte state = chunk.States(TileLayer.Floor)[at];
            (now, would) = (Moss.Now(state), Moss.Would(state));
        }
        else if (swell == 0 || floor != Tiles.None || !Tiles.IsTempleFloor(chunk.Tiles(TileLayer.Ground)[at]) || chunk.Tiles(TileLayer.Wall)[at] != Tiles.None) return 0;

        int want = Math.Max(would, swell);
        if (want > 0) want = Math.Min(want, Moss.Kept(Nearest(x, y)));
        int next = now > want ? now - 1
            : now < want && (beat + Hash.Below(x, y, 0x6055, InBeats)) % (swell > would ? SwellBeats : InBeats) == 0 ? now + 1 : now;
        if (next != now)
        {
            // Moss that only the stone made grow is gone when it has withered.
            if (next == 0 && would == 0) s.World.SetTile(TileLayer.Floor, x, y, Tiles.None);
            else s.World.SetTile(TileLayer.Floor, x, y, Tiles.MossCarpet, Moss.State(next, would));
        }
        ushort obj = chunk.Tiles(TileLayer.Object)[at];
        if (obj == Tiles.MossThicket)
        {
            byte drawing = (byte)(next >= Whole ? 0 : 1);
            if (next < Stands) s.World.SetTile(TileLayer.Object, x, y, Tiles.MossThicketLow);
            else if (chunk.States(TileLayer.Object)[at] != drawing) s.World.SetTile(TileLayer.Object, x, y, Tiles.MossThicket, drawing);
        }
        else if (obj == Tiles.MossThicketLow && next >= Closes && !Stood(x, y)) s.World.SetTile(TileLayer.Object, x, y, Tiles.MossThicket, (byte)(next >= Whole ? 0 : 1));
        return Math.Sign(next - now);
    }

    // How far the nearest fire is, in tiles, squared.
    int Nearest(int x, int y)
    {
        int nearest = int.MaxValue;
        foreach ((int fx, int fy) in fires) nearest = Math.Min(nearest, (fx - x) * (fx - x) + (fy - y) * (fy - y));
        return nearest;
    }

    // Whether anybody is on a tile: moss never closes on a body.
    bool Stood(int x, int y)
    {
        if (s.Player.Body.Covers(x, y)) return true;
        foreach (Mob mob in s.Mobs.All)
            if (mob.Body.Covers(x, y)) return true;
        return false;
    }

    // The failing lamps of a chunk, each lit or out by the count of ticks and its place.
    void Lamps(int cx, int cy)
    {
        if (s.World.GetChunk(cx, cy) is not { } chunk) return;
        ushort[] objects = chunk.Tiles(TileLayer.Object);
        for (int at = 0; at < Chunk.Area; at++)
        {
            if (objects[at] is not (Tiles.FailingLamp or Tiles.FailingLampOut)) continue;
            int x = chunk.TileX + at % Chunk.Size, y = chunk.TileY + at / Chunk.Size;
            ushort now = (s.TickNo + Hash.Below(x, y, 0x1A3F, Burns + Fails)) % (Burns + Fails) < Burns ? Tiles.FailingLamp : Tiles.FailingLampOut;
            if (now == objects[at]) continue;
            s.World.SetTile(TileLayer.Object, x, y, now);
            s.Sounds.At(now == Tiles.FailingLamp ? Cues.LampFlares : Cues.LampDies, (x + 0.5) * World.TS, (y + 0.5) * World.TS);
        }
    }
}
