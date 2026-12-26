// What a tile is, for whoever looks for a place to put something for an errand (Herbal.Settles.cs, Errands.Lies.cs; decision 0158): bare, dry, wet, and how far in a place it is. Always worked out from what is really there, so that what has been built or dug since is seen; and the same place, looked at the
// same, gives the same tile.

using Engine;
using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Game.Sim;

static class Spots
{
    /// <summary>No wall there, and nothing on the ground.</summary>
    public static bool Bare(World world, int x, int y) => !world.IsWall(x, y) && world.GetTile(TileLayer.Object, x, y) == Tiles.None;

    /// <summary>Bare, and feet can stand there.</summary>
    public static bool Dry(World world, int x, int y) => Bare(world, x, y) && !Body.Blocked(world, x, y);

    /// <summary>Bare, and there is water one can fish in.</summary>
    public static bool Wet(World world, int x, int y) => Bare(world, x, y) && Fishes.WaterOf(world.GetTile(TileLayer.Ground, x, y)) != FishWater.None;

    /// <summary>How many tiles of the square round one are something, so many to each side.</summary>
    public static int Round(World world, int x, int y, int reach, Func<World, int, int, bool> asks)
    {
        int many = 0;
        for (int j = -reach; j <= reach; j++)
            for (int i = -reach; i <= reach; i++) many += asks(world, x + i, y + j) ? 1 : 0;
        return many;
    }

    /// <summary>True once all of a place is there: the player is near enough, and every chunk of it is made.</summary>
    public static bool Made(GameSession s, (int X, int Y, int Wide, int High) at)
    {
        if (at.Wide == 0 || !Rings.Within(s.Player.Body, at.X, at.Y, at.Wide, at.High, Rings.Ready)) return false;
        for (int y = at.Y; y < at.Y + at.High + Chunk.Size; y += Chunk.Size)
            for (int x = at.X; x < at.X + at.Wide + Chunk.Size; x += Chunk.Size)
                if (s.World.ChunkAt(Math.Min(x, at.X + at.Wide - 1), Math.Min(y, at.Y + at.High - 1)) == null) return false;
        return true;
    }

    /// <summary>How many steps each tile of a place is from where one comes in, for those with room about them; 0 for the rest, and for what one cannot walk to.</summary>
    public static int[] Steps(GameSession s, (int X, int Y, int Wide, int High) at)
    {
        World world = s.World;
        var far = new int[at.Wide * at.High];
        var queue = new Queue<(int X, int Y)>();
        (int X, int Y) from = (at.X + at.Wide / 2, at.Y + at.High / 2);
        if (s.Generation.Plan is { } plan)
            foreach (Laid laid in plan.PlacedIn(at.X, at.Y, at.X + at.Wide - 1, at.Y + at.High - 1))
                if (laid.X == at.X && laid.Y == at.Y) from = laid.Go;
        if (Dry(world, from.X, from.Y)) queue.Enqueue(from);
        while (queue.Count > 0)
        {
            (int x, int y) = queue.Dequeue();
            int now = far[(y - at.Y) * at.Wide + x - at.X];
            foreach ((int dx, int dy) in (ReadOnlySpan<(int, int)>)[(1, 0), (-1, 0), (0, 1), (0, -1)])
            {
                int nx = x + dx - at.X, ny = y + dy - at.Y;
                if (nx < 0 || ny < 0 || nx >= at.Wide || ny >= at.High || (nx + at.X, ny + at.Y) == from || far[ny * at.Wide + nx] != 0 || !Dry(world, nx + at.X, ny + at.Y)) continue;
                far[ny * at.Wide + nx] = now + 1;
                queue.Enqueue((nx + at.X, ny + at.Y));
            }
        }
        for (int y = 0; y < at.High; y++)
            for (int x = 0; x < at.Wide; x++)
                if (far[y * at.Wide + x] > 0 && Round(world, at.X + x, at.Y + y, 1, Dry) < 5) far[y * at.Wide + x] = 0;
        return far;
    }
}
