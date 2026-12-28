// The cracks in what is being dug (the hub is WorldRenderer.cs). They are part of what they are in, never something laid over the picture: the owner, 28 December 2026, "Cracks when mining sometimes appear above player head though! Let's make sure this is layered
// correctly!" So each is drawn with its thing, in the pass and at the depth of that:
//
//   a wall            right after the walls and before the light, on its face, or on its top if it has no face, as deep as the wall: so what stands before it covers them, and they are as dark as the rock is
//   what stands       in its own picture, on its own pixels (ArtLibrary.Cracked), in its place among all that stands
//   what lies flat    on the ground, under all that stands: boards, chips, a shell and the stone it lies in
//
// Nothing of it is kept but the pictures.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Art.Terrain;
using Game.Content;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class WorldRenderer
{
    /// <summary>What is hurt, as the scene found it (Scene.Cracks); nothing for a world drawn with no scene.</summary>
    public List<Crack>? Cracks { get; set; }

    // On the ground: what is laid there, and what lies there flat and is painted with it.
    void DrawCracksOnGround(in View view)
    {
        if (Cracks == null) return;
        foreach (Crack crack in Cracks)
        {
            if (crack.Layer == TileLayer.Wall || crack.Layer == TileLayer.Object && !PaintedFlat(crack.X, crack.Y)) continue;
            renderer.DrawImage(art.Cracks(crack.Stage), view.TileX(crack.X), view.TileY(crack.Y), TS * view.S, TS * view.S);
        }
    }

    // In the stone of the floor and what lies in it, over the middle of that.
    void DrawCracksInStone(in View view, in StandingTile thing, int stage)
    {
        TileKind kind = Tiles.Of(thing.Kind);
        renderer.DrawImage(art.Cracks(stage), view.TileX(thing.X) + (kind.Wide - 1) * TS / 2 * view.S, view.TileY(thing.Y) - (kind.Deep - 1) * TS / 2 * view.S, TS * view.S, TS * view.S);
    }

    // Whether what is at a tile is painted with the ground (as the baker of chunks tells it).
    bool PaintedFlat(int x, int y) => world.GetTile(TileLayer.Object, x, y) is var kind && Tiles.Of(kind).Flat && !ObjectArt.Stands(kind, ObjectArt.PictureAt(kind, x, y, 0));

    // In the walls, right after they are drawn: pixel for pixel over what is painted of the wall, and as deep as it, so that no more of a crack is seen than of its wall; and nothing of it where the wall itself goes into the black.
    void DrawCracksOnWalls(in View view, double south, double span)
    {
        if (Cracks == null) return;
        renderer.Depth = DepthMode.Read;
        int s = view.S;
        foreach (Crack crack in Cracks)
        {
            (int cx, int cy) = (Num.FloorDiv(crack.X, Chunk.Size), Num.FloorDiv(crack.Y, Chunk.Size));
            if (crack.Layer != TileLayer.Wall || !world.IsWall(crack.X, crack.Y) || !baked.TryGetValue(Key(cx, cy), out BakedChunk? chunk)) continue;
            // (A wall's cell in its chunk's picture: TopRise rows of its top above its tile, and then the tile, which is its face or, where it has none, more of its top.)
            int down = TerrainPainter.IsFaced(world, crack.X, crack.Y) ? Look.TopRise : 0;
            (int left, int top) = ((crack.X - cx * Chunk.Size) * TerrainPainter.BlockWidth, (crack.Y - cy * Chunk.Size) * TerrainPainter.BlockHeight + down);
            (int px, int py) = (view.TileX(crack.X), view.TileY(crack.Y) + (down - Look.TopRise) * s);
            PixelCanvas cracks = art.Cracks(crack.Stage);
            renderer.Z = (south - (crack.Y + 1) * TS) / span;
            for (int y = 0; y < TS; y++)
                for (int x = 0; x < TS; x++)
                {
                    if (cracks.GetPixel(x, y) is not { A: > 0 } here || chunk.Walls.GetPixel(left + x, top + y) is not { A: > 0 } own) continue;
                    renderer.FillRect(px + x * s, py + y * s, s, s, ArtLibrary.InCrack(own, here));
                }
        }
        renderer.Depth = DepthMode.Off;
        renderer.Z = 0;
    }

    // How badly what stands at a tile is hurt: 0 for not at all.
    int CrackedAt(int x, int y)
    {
        if (Cracks != null)
            foreach (Crack crack in Cracks)
                if (crack.X == x && crack.Y == y && crack.Layer == TileLayer.Object) return crack.Stage;
        return 0;
    }
}
