// The try aimed at a place (decision 0074; Spawning.cs is the hub). A natural place is small beside the band: a pond's
// bank is hit by about one try in two hundred drawn anywhere in it. So once a beat, before anything is drawn, the
// grounds of the lines of places that could pass on their wait, cap and purse are looked for in the census: every
// chunk of the band's square that counts any of them is listed with that count (GroundsNear). It reads at most
// AimedMost chunks' counts, draws nothing, and is a function of the world's tiles and the player's tile, so it works in
// a world made by hand as in a planned one and plans nothing. A line of a place passes AnyCouldPass only where a chunk
// listed counts its own grounds.
//
// If the beat's tries brought nothing and flooded nothing, one more is aimed (AimAtAPlace): a chunk of the list is drawn
// (no draw where there is one), then a number below its count (no draw for one), and the try is that tile of the chunk,
// in reading order, among those whose ground is listed. It is held to all that any place is: in the band, standable,
// the lines in table order, no lit, closed home, the group. So a beat still floods at most once, and draws only by
// the saved state.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Spawning
{
    /// <summary>The most chunks the band's square can touch, across times down: the length of the list of grounds near.</summary>
    public const int AimedMost = (2 * Far / Chunk.Size + 2) * (2 * Far / Chunk.Size + 2);

    /// <summary>A counter for tests, a session's own: tries aimed at a place.</summary>
    public int Aimed { get; private set; }

    // By line: whether it could pass on its wait, cap and purse, and, for a line of a place, whether a chunk of the band's
    // square counts its grounds. Worked out afresh at each beat.
    readonly bool[] ready;
    readonly bool[] placeNear;

    // The grounds aimed at, by tile id and as a list; the chunks that count them, each with its count.
    readonly bool[] aimedGround = new bool[Tiles.Count];
    readonly ushort[] aimedGrounds = new ushort[Tiles.Count];
    readonly (int Cx, int Cy, int Count)[] aimedChunks = new (int, int, int)[AimedMost];
    int aimedGroundCount, aimedChunkCount;

    // The grounds of the lines of places that could pass, and the chunks of the band's square that count them.
    void GroundsNear(int px, int py, bool small)
    {
        IReadOnlyList<SpawnLine> lines = s.SpawnRules.All;
        for (int k = 0; k < aimedGroundCount; k++) aimedGround[aimedGrounds[k]] = false;
        aimedGroundCount = aimedChunkCount = 0;
        for (int i = 0; i < lines.Count; i++)
        {
            ready[i] = lines[i].OfPlace && lines[i].Small == small && Ready(lines[i]);
            placeNear[i] = false;
            if (!ready[i]) continue;
            foreach (ushort ground in lines[i].On)
                if (!aimedGround[ground])
                {
                    aimedGround[ground] = true;
                    aimedGrounds[aimedGroundCount++] = ground;
                }
        }
        if (aimedGroundCount == 0) return;

        int cx0 = Num.FloorDiv(px - Far, Chunk.Size), cx1 = Num.FloorDiv(px + Far, Chunk.Size);
        int cy0 = Num.FloorDiv(py - Far, Chunk.Size), cy1 = Num.FloorDiv(py + Far, Chunk.Size);
        for (int cy = cy0; cy <= cy1; cy++)
            for (int cx = cx0; cx <= cx1; cx++)
            {
                if (s.Census.Counted(cx, cy) is not { } counts) continue;
                int count = 0;
                for (int k = 0; k < aimedGroundCount; k++) count += counts[aimedGrounds[k]];
                if (count == 0) continue;
                aimedChunks[aimedChunkCount++] = (cx, cy, count);
                for (int i = 0; i < lines.Count; i++)
                {
                    if (!ready[i] || placeNear[i]) continue;
                    foreach (ushort ground in lines[i].On)
                        if (counts[ground] > 0)
                        {
                            placeNear[i] = true;
                            break;
                        }
                }
            }
    }

    // One try at a tile of a place's ground near, drawn from the list; held to everything a try in the band is.
    void AimAtAPlace(int px, int py)
    {
        if (aimedChunkCount == 0) return;
        Aimed++;
        (int cx, int cy, int count) = aimedChunks[aimedChunkCount == 1 ? 0 : s.Random.Below(aimedChunkCount)];
        int n = count == 1 ? 0 : s.Random.Below(count);
        int x0 = cx * Chunk.Size, y0 = cy * Chunk.Size;
        for (int i = 0; i < Chunk.Size * Chunk.Size; i++)
        {
            int x = x0 + i % Chunk.Size, y = y0 + i / Chunk.Size;
            if (!aimedGround[s.World.GetTile(TileLayer.Ground, x, y)] || n-- > 0) continue;
            if (!InBand(x, y, px, py) || !Standable(x, y)) return;
            if (Choose(x, y, small: false) is not { } line) return;
            if (!InLitHome(x, y)) Bring(line, x, y, px, py);
            return;
        }
    }
}
