// How far round the player the world is there, alive and ready to be seen: every distance of the kind in one place (decision 0151; the owner, 25 December 2026: "we always load things at least up to 15 tiles out of view in
// every direction", and "substantial active area buffer beyond viewable area! Also covering active things, enemies etc.!"). Each is in tiles from the player, across or down, and is the least there is: chunks are whole, so it
// is mostly up to fifteen more.
//
//     ring     tiles   what holds within it
//     Seen     28      no window shows the world farther than this (the client holds it: Camera.Floor). Most show 13 to 15 tiles to a side, and 8 up and down
//     Ready    48      all is ready to be seen: whoever lives at a place of their own is there and about their day (the Blushgrove, Amberhollow, the keepers' house, moss), and the client has painted it (WorldRenderer.PaintAhead) and
//                      has its waters moving. What lies Buffer (20) tiles past the edges of a view is looked at each frame for whatever of it reaches in
//     Made     64      every chunk is made (Generation.Around), a chunk past what is painted, whose edge is drawn from its neighbours
//     Active   80      creatures, drops, fires and all else that moves of itself is stepped (Keeping.Active)
//     Kept     96      what stays in the world; what is farther is put away as it is, and comes back as it was (Keeping.Loaded)
//
// Creatures that roam come in the band between the first two (Spawning.Near and Far): out of every window's sight, and in a part of the world that is already there. RingsTests holds that each lies in the next, and that Ready is
// at least fifteen tiles past the broadest view; InSightTests, that nothing a frame shows was missing from the edge of the frame before.

using Engine;
using Game.Worlds;

namespace Game.Sim;

public static class Rings
{
    /// <summary>No window shows the world farther from the player than this.</summary>
    public const int Seen = Spawning.Shown;

    /// <summary>Within this all is alive and painted, long before it is seen.</summary>
    public const int Ready = Made - Chunk.Size;

    /// <summary>Within this the world is made.</summary>
    public const int Made = Generation.Around * Chunk.Size;

    /// <summary>Within this whatever moves of itself is stepped.</summary>
    public const int Active = Keeping.Active * Chunk.Size;

    /// <summary>Within this the world stays as it is; what is farther is put away.</summary>
    public const int Kept = Keeping.Loaded * Chunk.Size;

    /// <summary>How far past the broadest view all is ready, every way.</summary>
    public const int Buffer = Ready - Seen;

    /// <summary>What has come within Ready is let go only when it is so much farther: nobody who walks to and fro over the line makes anything come and go.</summary>
    public const int Leaves = Ready + 8;

    /// <summary>True if a body is in a rectangle of tiles, or no more than so many tiles from it, across or down.</summary>
    public static bool Within(Body body, int x, int y, int wide, int high, int tiles)
    {
        double px = body.X / World.TS, py = body.Y / World.TS;
        return px > x - tiles && py > y - tiles && px < x + wide + tiles && py < y + high + tiles;
    }
}
