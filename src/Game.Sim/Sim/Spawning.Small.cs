// The round for insects and small animals (decision 0270; Spawning.cs is the hub): between two beats of the director's there is one for them alone, with a purse of their own, so that a dozen fireflies never keep a fox away, nor a fox a butterfly. Their lines stand in the same table (Spawns.Small.cs) and hold by the
// same rules; but one that flies or swims may come over water, and a round begins with a few tries each aimed at one line of a place that is near, on that line's own grounds, since a pond is small beside the meadow it lies in.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Spawning
{
    /// <summary>The most of them in the world at once, how many tries in a round are aimed at a line of a place and how many are anywhere, and once in how many a golden one comes, with nothing worn.</summary>
    public const int MostSmall = 26, SmallAimed = 3, SmallTries = 4, GoldenOneIn = 160;

    void Smalls()
    {
        if (Quiet || !s.Player.Alive || s.Passing > 0 || s.Waking.State != null) return;
        int px = Num.FloorToInt(s.Player.Body.X / World.TS), py = Num.FloorToInt(s.Player.Body.Y / World.TS);
        CountRoaming();
        if (smallAll >= MostSmall) return;
        GroundsNear(px, py, small: true);
        if (!AnyCouldPass(px, py, small: true)) return;
        for (int i = 0; i < SmallAimed; i++)
            if (AimForALine(px, py)) return;
        for (int i = 0; i < SmallTries; i++)
        {
            int x = px + s.Random.Between(-Far, Far), y = py + s.Random.Between(-Far, Far);
            if (!InBand(x, y, px, py) || s.World.ChunkAt(x, y) == null || s.World.IsWall(x, y)) continue;
            if (Choose(x, y, small: true) is not { } line || !Airy(line, x, y)) continue;
            Bring(line, x, y, px, py);
            return;
        }
    }

    // One try for one of the lines of places that are near (GroundsNear has said which): a chunk of the band that counts its grounds, and one of those tiles in it. True if it brought somebody.
    bool AimForALine(int px, int py)
    {
        int many = 0;
        for (int i = 0; i < placeNear.Length; i++) if (placeNear[i]) many++;
        if (many == 0) return false;
        int pick = many == 1 ? 0 : s.Random.Below(many), at = 0;
        while (!placeNear[at] || pick-- > 0) at++;
        SpawnLine line = s.SpawnRules.All[at];
        int all = 0;
        for (int k = 0; k < aimedChunkCount; k++) all += Counted(line, aimedChunks[k].Cx, aimedChunks[k].Cy);
        if (all == 0) return false;
        // (By tiles, so that a chunk with a corner of the pond in it is no more looked at than that.)
        int n = s.Random.Below(all), chunk = 0;
        for (; n >= Counted(line, aimedChunks[chunk].Cx, aimedChunks[chunk].Cy); chunk++) n -= Counted(line, aimedChunks[chunk].Cx, aimedChunks[chunk].Cy);
        int x0 = aimedChunks[chunk].Cx * Chunk.Size, y0 = aimedChunks[chunk].Cy * Chunk.Size;
        for (int i = 0; i < Chunk.Size * Chunk.Size; i++)
        {
            int x = x0 + i % Chunk.Size, y = y0 + i / Chunk.Size;
            if (Array.IndexOf(line.On, s.World.GetTile(TileLayer.Ground, x, y)) < 0 || n-- > 0) continue;
            if (!InBand(x, y, px, py) || s.World.IsWall(x, y) || !Airy(line, x, y) || !Holds(line, x, y) || s.Random.Below(line.OneIn) != 0 || InLitHome(x, y)) return false;
            Bring(line, x, y, px, py);
            return true;
        }
        return false;
    }

    int Counted(SpawnLine line, int cx, int cy)
    {
        if (s.Census.Counted(cx, cy) is not { } counts) return 0;
        int all = 0;
        foreach (ushort ground in line.On) all += counts[ground];
        return all;
    }

    /// <summary>How near a chest a mouse lives, in tiles.</summary>
    public const int LivesBy = 8;

    bool AChestNear(int x, int y)
    {
        for (int j = y - LivesBy; j <= y + LivesBy; j++)
            for (int i = x - LivesBy; i <= x + LivesBy; i++)
                if (s.World.GetTile(TileLayer.Object, i, j) is var tile && tile != Tiles.None && Tiles.Of(tile).Stores) return true;
        return false;
    }

    // Whether one of a line's can be at a place: over water and pits too, if it flies or swims.
    bool Airy(SpawnLine line, int x, int y)
    {
        if (s.World.ChunkAt(x, y) == null) return false;
        Layers there = Collision.At(s.World, x, y);
        return Creatures.Of(line.Creature).Flies ? (there & Layers.Terrain) == 0 : there == Layers.None;
    }

    // What is felt at a place, and for one over water what is felt on the nearest bank of it: a place is felt from the ground one stands on (decision 0073), and a duck is at home in the meadow its pool is in.
    int FeltAshore(int x, int y)
    {
        if (!Tiles.IsEdge[s.World.GetTile(TileLayer.Ground, x, y)]) return s.Felt.At(x, y);
        for (int far = 1; far <= Shore; far++)
            for (int k = 0; k < 4; k++)
            {
                int bx = x + (k == 0 ? far : k == 1 ? -far : 0), by = y + (k == 2 ? far : k == 3 ? -far : 0);
                ushort ground = s.World.GetTile(TileLayer.Ground, bx, by);
                if (ground != Tiles.None && !Tiles.IsEdge[ground] && !s.World.IsWall(bx, by)) return s.Felt.At(bx, by);
            }
        return -1;
    }
    const int Shore = 12;

    // Whether this one is golden. With Linnea's pin on it is so more often.
    bool IsGolden() => s.Random.Below(Math.Max(1, (int)Math.Round(GoldenOneIn / Math.Max(1, s.Player.Bag.Of(static k => k.Gilds))))) == 0;
}
