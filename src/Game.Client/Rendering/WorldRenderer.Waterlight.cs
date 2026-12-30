// The light that warm water gives (decision 0176): what is milky with chalk shines a little by itself, and so the ground about a lagoon is lit by it, softly and from many places, and that about a hot spring in whatever colour its water has; and where water comes out of a rock it is bright at its foot. Both are still, and kept as every still light's is
// until a tile changes near it. Which tiles they are, a chunk's lists say (ChunkBaker.List). WorldRenderer.cs is the hub.

using Engine.Graphics;
using Game.Content;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class WorldRenderer
{
    // How far each reaches, in tiles, in what colour, and how brightly; a fall reaches the farther the more springs run together into it.
    const double WaterReach = 6.0, WaterStrength = 0.62, FallReach = 2.2, FallMore = 0.5, FallStrength = 0.5;
    static readonly Rgba waterColour = new(97, 184, 194), fallColour = new(184, 240, 250);

    // And the still pools in rimstone (decision 0182), each of every other tile of them.
    const double PoolReach = 7.5, PoolStrength = 0.17;
    static readonly Rgba poolColour = new(92, 204, 204);

    // A hot spring's (decision 0220), in the colour its water has just there: of one tile in four, since a stamp of this reach takes a millisecond to make, and a spring comes into view all at once.
    const double SpringStrength = 0.38;

    Rgba SpringColour(int x, int y)
    {
        if (Waters != null)
            for (int k = 0; k < Waters.Count; k++)
                if (Waters[k].Kind == Tiles.HotSpring && Waters[k].Wet((x + 0.5) * World.TS, (y + 0.5) * World.TS)) return Waters[k].Glow(poolColour, (x + 0.5) * World.TS, (y + 0.5) * World.TS);
        return poolColour;
    }

    readonly Dictionary<(int X, int Y), LightStamp> waterStamps = [];

    void DropWaterStamps(Predicate<LightStamp> stale)
    {
        if (waterStamps.Count == 0) return;
        List<(int, int)>? gone = null;
        foreach (var (place, stamp) in waterStamps)
            if (stale(stamp)) (gone ??= []).Add(place);
        if (gone != null)
            foreach ((int, int) place in gone) waterStamps.Remove(place);
    }

    void LightWaters(BakedChunk chunk, int tx0, int ty0, int tx1, int ty1)
    {
        foreach ((int x, int y, int fall) in chunk.WaterLights)
        {
            bool spring = fall == ChunkBaker.SpringLight, pool = fall == ChunkBaker.PoolLight || spring;
            double reach = pool ? PoolReach : fall > 0 ? FallReach + FallMore * Math.Min(fall, 5) : WaterReach;
            if (x + reach < tx0 - LightMargin || x - reach > tx1 + LightMargin + 1 || y + reach < ty0 - LightMargin || y - reach > ty1 + LightMargin + 1) continue;
            if (!waterStamps.TryGetValue((x, y), out LightStamp? stamp) || stamp.Reach != reach)
            {
                stamp = new LightStamp();
                // A fall's lies at the middle of its foot, on the ground before the rock it comes out of.
                stamp.Make(world, fall > 0 ? x + fall / 2.0 : x + 0.5, y + 0.25, reach, soft: true);
                waterStamps[(x, y)] = stamp;
                StampsMade++;
            }
            light.Add(stamp, spring ? SpringColour(x, y) : pool ? poolColour : fall > 0 ? fallColour : waterColour, spring ? SpringStrength : pool ? PoolStrength : fall > 0 ? FallStrength : WaterStrength);
        }
    }
}
