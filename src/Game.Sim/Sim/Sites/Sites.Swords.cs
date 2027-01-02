// Swords that stick in something until somebody pulls them out (decision 0238; Sites.cs is the hub): Whalebone in the sand of the hidden beach, and Honeysting in a hive, whose bees come out with it. There is one of each in a world. Its place is in the plan of every beach and
// every clearing with bees; once somebody has it, the others have none, which is seen to where nobody is looking.

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Sites
{
    // The tile, the sword in it, and what is there once it is out.
    static readonly (ushort Tile, ushort Sword, ushort Left)[] stuck = [(Tiles.SandSword, Items.Whalebone, Tiles.None), (Tiles.HiveSword, Items.Honeysting, Tiles.Hive)];

    // How often it is looked whether one that somebody has stands anywhere else, in ticks; and how far off that has to be to be taken away unseen, in tiles.
    const int LooksEvery = 60, Unseen = Sim.Rings.Seen + 3;

    bool PullsSword(int x, int y)
    {
        ushort tile = s.World.GetTile(TileLayer.Object, x, y);
        foreach ((ushort of, ushort sword, ushort left) in stuck)
        {
            if (of != tile) continue;
            (double fx, double fy) = ((x + 0.5) * TS, (y + 1) * TS);
            s.World.SetTile(TileLayer.Object, x, y, left);
            s.Shore.First(sword);
            s.Sounds.At(Cues.PickComes, fx, fy);
            Tell(SiteMoment.SwordComes, fx, fy, left);
            s.Giving.Give(sword, fx, fy - 12);
            // (They come out at once, and wait for nobody to have looked at it.)
            if (left == Tiles.Hive)
            {
                Rise(fx, fy - 8);
                stirred = RemembersFor;
            }
            return true;
        }
        return false;
    }

    // One that somebody has is nowhere else.
    void StepSwords()
    {
        if (s.TickNo % LooksEvery != 0) return;
        foreach ((ushort of, ushort sword, ushort left) in stuck)
        {
            if (!s.Shore.Had(sword)) continue;
            (int cx, int cy) = Keeping.ChunkOf(s.Player.Body.X, s.Player.Body.Y);
            for (int j = cy - Keeping.Loaded; j <= cy + Keeping.Loaded; j++)
                for (int i = cx - Keeping.Loaded; i <= cx + Keeping.Loaded; i++)
                {
                    if (s.Census.Count(i, j, of) == 0) continue;
                    for (int y = j * Chunk.Size; y < (j + 1) * Chunk.Size; y++)
                        for (int x = i * Chunk.Size; x < (i + 1) * Chunk.Size; x++)
                            if (s.World.GetTile(TileLayer.Object, x, y) == of && Math.Max(Math.Abs(x + 0.5 - s.Player.Body.X / TS), Math.Abs(y + 0.5 - s.Player.Body.Y / TS)) > Unseen) s.World.SetTile(TileLayer.Object, x, y, left);
                }
        }
    }
}
