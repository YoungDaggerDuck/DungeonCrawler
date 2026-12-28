// The small lights of ore and of the furnace (decision 0187): a white star now and then on a nugget in a wall and on the rounds of a lump, as marble has (WorldRenderer.Polish.cs), which the owner asked for ("maybe give the ores more of a 'white star' little sheen like we did marble"); and the
// sparks that go up from a fire that melts something. WorldRenderer.cs is the hub.
//
// Each star has a moment of its own by the clock and by its place: most of the time it is not there, then it grows, a pixel, a cross, sometimes a larger one, and goes. It is only where there is light for it to throw back. Nothing of it is kept.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Art.Terrain;
using Game.Content;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class WorldRenderer
{
    /// <summary>Stars drawn on ore in the last frame: for tests to read.</summary>
    public int OreStarsDrawn { get; private set; }

    static readonly Rgba starLight = Rgba.Hex("#fffcf4");

    // Of so many places of a hundred that could have a star, so many ever do; how long it is from one to the next, in seconds, and for how much of that it is there: rarer than on marble, for ore has many more places close together, and it is to be a glint now and then and no glitter.
    const int StarShare = 62;
    const double StarEvery = 6, StarLasts = 0.26;

    // How far a star's arms reach at a moment, in pixels; under 0 when it is not there, which one in four never is.
    static int StarArm(int x, int y, double clock)
    {
        if (Hash.Below(x, y, 0x0EE1, 100) >= StarShare) return -1;
        double z = clock / StarEvery * (Hash.Hash2(x, y, 0x0EE3) < 0.4 ? 2 : 1) + Hash.Hash2(x, y, 0x0EE4);
        z -= Math.Floor(z);
        if (z >= StarLasts) return -1;
        int full = Hash.Hash2(x, y, 0x0EE2) < 0.5 ? 2 : 1;
        return Math.Min(full, (int)Math.Floor((full + 1) * Math.Sin(Math.PI * z / StarLasts) - 0.01));
    }

    // A pixel, or a cross of one or two to each side, its ends fainter; its middle on an art pixel of the world as it is drawn.
    void StarAt(in View view, int x, int y, int arm)
    {
        int s = view.S, left = view.TileX(0) + x * s, top = view.TileY(0) + y * s;
        if (left < -3 * s || top < -3 * s || left >= view.Width + 3 * s || top >= view.Height + 3 * s) return;
        for (int k = -arm; k <= arm; k++)
        {
            Rgba white = Math.Abs(k) == 2 ? starLight.WithAlpha(140) : starLight;
            renderer.FillRect(left + k * s, top, s, s, white);
            if (k != 0) renderer.FillRect(left, top + k * s, s, s, white);
        }
        OreStarsDrawn++;
    }

    // On the ore in the walls, with the walls and before the light, which then lies on them as on the wall: where the wall's picture shows metal there, and it is not in the dark of a top.
    void DrawOreStars(in View view, double clock)
    {
        OreStarsDrawn = 0;
        foreach (BakedChunk chunk in seen)
            foreach ((int x, int y, int row) in chunk.Stars)
            {
                int arm = StarArm(x, y, clock);
                if (arm < 0) continue;
                int lx = x - chunk.Cx * BakedChunk.Pixels, v = y - row * TS + Look.TopRise;
                ushort wall = world.GetTile(TileLayer.Wall, Num.FloorDiv(x, TS), row);
                if (!Tiles.IsOre(wall) || !TerrainPainter.IsGlint(chunk.Walls.GetPacked(lx, (row - chunk.Cy * Chunk.Size) * TerrainPainter.BlockHeight + v), wall) || !Bright(LightOn((x + 0.5) / TS, row + (v >= Look.TopRise ? 1.4 : 0)))) continue;
                StarAt(view, x, y, arm);
            }
    }

    // On the lumps, once everything stands: behind whatever stands before them, and no brighter than they are.
    void DrawLumpStars(in View view, double clock, double south, double span)
    {
        renderer.Depth = DepthMode.Read;
        foreach (Stander stander in standers)
        {
            if (!Tiles.IsLump(stander.Tile.Kind)) continue;
            // (A great one's foot is on the line between its tiles.)
            int footX = stander.Tile.X * TS + (Tiles.IsBroad[stander.Tile.Kind] ? TS : TS / 2), footY = (stander.Tile.Y + 1) * TS;
            foreach ((int dx, int dy) in ObjectArt.StarsOf(stander.Tile.Kind, stander.Number))
            {
                int arm = StarArm(footX + dx, footY + dy, clock);
                if (arm < 0) continue;
                Rgba lit = LightOn((footX + dx) / (double)TS, stander.Tile.Y + 0.6);
                if (!Bright(lit)) continue;
                (renderer.Z, renderer.Tint) = ((south - footY) / span, lit);
                StarAt(view, footX + dx, footY + dy, arm);
            }
        }
        (renderer.Tint, renderer.Depth) = (Rgba.White, DepthMode.Off);
    }

    // Enough light for something to throw back.
    static bool Bright(Rgba light) => light.R * 3 + light.G * 6 + light.B > 850;

    // Three sparks at a time out of a furnace's bowl, each on its way up for as long as the fire takes to come round, going from yellow to red and out.
    void DrawFurnaceSparks(in View view, double clock, double south, double span)
    {
        int s = view.S;
        foreach (Stander stander in standers)
        {
            if (stander.Tile.Kind != Tiles.FurnaceLit) continue;
            (int x, int y) = (stander.Tile.X, stander.Tile.Y);
            renderer.Z = (south - (y + 1) * TS) / span;
            for (int q = 0; q < 3; q++)
            {
                double u = clock / 2 + q / 3.0 + 0.17 * q + Hash.Hash2(x, y, 0x0EE8);
                u -= Math.Floor(u);
                if (u > 0.8) continue;
                double fade = 1 - 0.5 * u;
                int sx = (int)Math.Floor((q - 1) * 2.6 + 2 * Math.Sin(2 * Math.PI * u + 2 * q)), sy = -(int)Math.Floor(23 + 22 * u);
                renderer.FillRect(view.TileX(x) + (TS / 2 + sx) * s, view.TileY(y + 1) + sy * s, s, s, new Rgba((byte)(255 * fade), (byte)((190 - 90 * u) * fade), (byte)((90 - 50 * u) * fade)));
            }
        }
    }
}
