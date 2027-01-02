// Bakes a chunk: paints its ground and its walls, and lists what stands in it, what gives light, and where a ray of
// daylight falls at an opening's north rim (decision 0072) (engine guide §5.7). Everything it makes comes from the tiles alone, so it can be thrown away and made again
// exactly: the world is the only truth.
//
// The painting is TerrainPainter's (Game.Client/Art/Terrain). A pixel depends on the tiles up to two tiles
// from it, so baking reads that far past the chunk's edge, and a change makes the tiles within that reach of
// it out of date, in whichever chunks they lie. Only those tiles are painted again.
//
// The baking is done on the CPU and knows nothing of the GPU, so the overview (Overview.cs) can use it with
// no window.

using Engine;
using Game.Art;
using Game.Art.Terrain;
using Game.Content;
using Game.Worlds;

namespace Game.Rendering;

public static class ChunkBaker
{
    /// <summary>How far a change reaches: the tiles within this many tiles of it are painted again.</summary>
    public const int Reach = TerrainPainter.Reads;

    /// <summary>
    /// Paints whatever of a baked chunk is out of date, and makes its lists afresh. With `rows`, it paints
    /// that many rows of tiles at most and leaves the rest out of date, so that a chunk not yet wanted can
    /// be painted a strip at a time. It gives back whether the chunk is now wholly up to date; until it is,
    /// it is not to be drawn.
    /// </summary>
    public static bool Bake(World world, BakedChunk baked, int rows = int.MaxValue)
    {
        if (baked.Dirty)
        {
            int x0 = baked.Cx * Chunk.Size, y0 = baked.Cy * Chunk.Size;
            (int dx0, int dy0, int dx1, int dy1) = baked.DirtyTiles;
            int last = (int)Math.Min((long)dy0 + rows - 1, dy1);
            baked.SetGlows(AnyEmbers(world, x0, y0));
            TerrainPainter.PaintGround(world, baked.Ground, x0, y0, x0 + dx0, y0 + dy0, x0 + dx1, y0 + last, baked.Glows ? baked.GroundGlow : null);
            TerrainPainter.OpenRifts(world, baked.Ground, x0, y0, x0 + dx0, y0 + dy0, x0 + dx1, y0 + last);
            TerrainPainter.PaintWalls(world, baked.Walls, x0, y0, x0 + dx0, y0 + dy0, x0 + dx1, y0 + last, baked.Glows ? baked.WallGlow : null, baked.WallRelief);
            baked.SeeWhatShows(dx0, dy0, dx1, last);
            if (last < dy1)
            {
                baked.MarkPaintedDownTo(last);
                return false;
            }
            baked.MarkClean();
        }
        List(world, baked);
        return true;
    }

    // True if any basalt in a chunk, or a tile past it, is hot (decision 0172), or there is earth or rock of the Underglow.
    static bool AnyEmbers(World world, int x0, int y0)
    {
        for (int y = y0 - 1; y <= y0 + Chunk.Size; y++)
            for (int x = x0 - 1; x <= x0 + Chunk.Size; x++)
                if (world.GetTile(TileLayer.Ground, x, y) is Tiles.Threadsoil or Tiles.Lava || world.GetTile(TileLayer.Wall, x, y) == Tiles.GillrockWall || (world.GetTile(TileLayer.Ground, x, y) == Tiles.ColumnGround && Basalt.Heat(world.GetState(TileLayer.Ground, x, y)) > 0)
                    || (world.GetTile(TileLayer.Wall, x, y) == Tiles.ColumnWall && Basalt.Heat(world.GetState(TileLayer.Wall, x, y)) > 0)) return true;
        return false;
    }

    /// <summary>Makes a chunk's lists afresh if they are out of date: what stands in it, what gives light, and the rest. No picture is needed for it, and none is painted.</summary>
    public static void List(World world, BakedChunk baked)
    {
        if (!baked.ListsStale) return;
        baked.ListsStale = false;
        int x0 = baked.Cx * Chunk.Size, y0 = baked.Cy * Chunk.Size;
        baked.WallRows = 0;
        baked.Objects.Clear();
        baked.Lights.Clear();
        baked.Rays.Clear();
        baked.ClearWater.Clear();
        baked.Embers.Clear();
        baked.Threads.Clear();
        baked.WaterLights.Clear();
        baked.Falls.Clear();
        baked.Stars.Clear();
        Chunk? chunk = world.GetChunk(baked.Cx, baked.Cy);
        if (chunk != null)
        {
            ushort[] walls = chunk.Tiles(TileLayer.Wall), objects = chunk.Tiles(TileLayer.Object), ground = chunk.Tiles(TileLayer.Ground);
            for (int ly = 0; ly < Chunk.Size; ly++)
            {
                for (int lx = 0; lx < Chunk.Size; lx++)
                {
                    int x = x0 + lx, y = y0 + ly, at = Chunk.Index(lx, ly);
                    if (walls[at] != Tiles.None) baked.WallRows |= 1 << ly;
                    if (Tiles.IsOre(walls[at])) TerrainPainter.OreStars(world, x, y, baked.Stars); // (whether it has a face is read of the tile south of it, as above)
                    if (walls[at] == Tiles.GillrockWall && world.GetTile(TileLayer.Wall, x, y + 1) == Tiles.None && TerrainPainter.HasShelves(x, y)) baked.Threads.Add((x, y, 1, true));
                    else if (walls[at] == Tiles.None && ground[at] is Tiles.Threadsoil or Tiles.Lava)
                    {
                        // (In runs of four at the most: what goes through them goes by their place.)
                        if (lx % 4 != 0 && baked.Threads.Count > 0 && baked.Threads[^1] is { Wall: false } before && before.Y == y && before.X + before.Many == x) baked.Threads[^1] = before with { Many = before.Many + 1 };
                        else baked.Threads.Add((x, y, 1, false));
                    }
                    // Basalt that is still hot (decision 0172): whether a wall of it has a face is read of the tile south of it, a change to which marks this chunk out of date (Reach).
                    if ((walls[at] == Tiles.ColumnWall || ground[at] == Tiles.ColumnGround) && TerrainPainter.Embers(world, x, y) is var hot and > 0) baked.Embers.Add((x, y, walls[at] != Tiles.None, hot));
                    // Water that comes out of a rock (decision 0176), and warm water that shines: every few tiles of it, where it lies a tile off its shore.
                    if (walls[at] == Tiles.SpringWall && SpringRun(world, x, y) is var run and > 0)
                    {
                        baked.Falls.Add((x, y, run));
                        baked.WaterLights.Add((x, y + 1, run));
                    }
                    if (ground[at] == Tiles.LagoonWater && walls[at] == Tiles.None && Num.FloorMod(x, 5) == 2 && Num.FloorMod(y + 2 * (Num.FloorDiv(x, 5) & 1), 4) == 1 && Warm(world, x - 1, y) && Warm(world, x + 1, y) && Warm(world, x, y - 1) && Warm(world, x, y + 1))
                        baked.WaterLights.Add((x, y, 0));
                    // The tile north of the chunk's first row is in the chunk above, which a change there marks out of date
                    // in this one (Reach), so the list is never stale.
                    // (Rock that grass grows on is open to the sky itself, decision 0202: the day comes in over it, so the tile at its foot is at the rim.)
                    if (Tiles.IsSky[ground[at]] && !Turfed(world, walls[at], x, y) && (!Tiles.IsSky[ly > 0 ? ground[at - Chunk.Size] : world.GetTile(TileLayer.Ground, x, y - 1)] || Turfed(world, ly > 0 ? walls[at - Chunk.Size] : world.GetTile(TileLayer.Wall, x, y - 1), x, y - 1))
                        && HasRay(x, y) && ground[at] != Tiles.SilverGrass && !Tiles.IsLagoon(ground[at]) && !Tiles.IsHall(ground[at]))
                        baked.Rays.Add((x, y));
                    // Clear water, for the light moving on it (Ripples). Its edges read the tiles round it, a change to which
                    // marks this chunk out of date (Reach).
                    if (walls[at] == Tiles.None && ground[at] != Tiles.None && TerrainLooks.Ground(ground[at]).Water?.Clear != null)
                        baked.ClearWater.Add((x, y, TerrainPainter.Edges(world, x, y)));
                    // What stands out of a wall's front (crystals, decision 0182), where it has one, and gives light. (Whether it has is read of the tile south of it, a change to which marks this chunk out of date: Reach.)
                    if (walls[at] != Tiles.None && ObjectArt.OnWall(walls[at]) && TerrainPainter.IsFaced(world, x, y))
                    {
                        baked.Lights.Add(new StandingTile(x, y, walls[at]));
                        baked.Objects.Add(new StandingTile(x, y, walls[at]));
                    }
                    if (ground[at] == Tiles.Lava && walls[at] == Tiles.None && Num.FloorMod(x, 3) == 1 && Num.FloorMod(y, 3) == 1) baked.WaterLights.Add((x, y, LavaLight));
                    if (ground[at] == Tiles.RimstonePool && walls[at] == Tiles.None && ((x ^ y) & 1) == 0) baked.WaterLights.Add((x, y, PoolLight));
                    if (ground[at] is Tiles.HotSpring or Tiles.ScaldWater && walls[at] == Tiles.None && ((x | y) & 1) == 0) baked.WaterLights.Add((x, y, SpringLight));
                    ushort obj = objects[at];
                    if (obj == Tiles.None) continue;
                    // A light is listed whether it stands or lies flat (a pale lily, decision 0076); one that lies flat was
                    // painted with the ground (TerrainPainter.Ground.cs), and stands in no list.
                    if (Tiles.Of(obj).Light != null) baked.Lights.Add(new StandingTile(x, y, obj));
                    if (Tiles.Of(obj).Unseen) continue; // another tile's picture (decision 0120)
                    if (Tiles.IsBroad[obj] && Tiles.PartOf(obj, chunk.States(TileLayer.Object)[at]).North > 0) continue; // its front row shows it (decision 0172)
                    // (but for the picture of a flat kind that stands all the same: the lotus, decision 0100)
                    if (Tiles.Of(obj).Flat && !ObjectArt.Stands(obj, ObjectArt.PictureAt(obj, x, y, 0))) continue;
                    baked.Objects.Add(new StandingTile(x, y, obj, ObjectArt.ShapeAt(world, obj, x, y)));
                }
            }
        }
        ListMoss(world, baked);
    }

    // Rock that grass grows on, or a spring in it (decisions 0202 and 0206).
    static bool Turfed(World world, ushort wall, int x, int y) => Tiles.IsTurfed(wall) || (wall == Tiles.SpringWall && Tiles.IsTurfed(Tiles.RockOf(wall, world.GetState(TileLayer.Wall, x, y))));

    /// <summary>What marks a light of a pool in rimstone (decision 0182) in the list of water that shines, where a fall has how many springs it is.</summary>
    public const int PoolLight = -1;

    /// <summary>And one of a hot spring's (decision 0220), whose colour goes with what somebody threw in.</summary>
    public const int SpringLight = -2, LavaLight = -9;

    static bool Warm(World world, int x, int y) => Tiles.IsWarm(world.GetTile(TileLayer.Ground, x, y));

    /// <summary>The most springs side by side whose water is one fall: a longer row of them is several.</summary>
    public const int LongestFall = 6;

    /// <summary>
    /// How many springs run together into one fall that begins at this one (decision 0176): those in a row from it east whose fronts are open; 0 if its own front is not, or it is not the first of them. A row longer than LongestFall is parted into falls of that many, counted from its west end.
    /// </summary>
    public static int SpringRun(World world, int x, int y)
    {
        bool Runs(int tx) => world.GetTile(TileLayer.Wall, tx, y) == Tiles.SpringWall && TerrainPainter.IsFaced(world, tx, y);
        if (!Runs(x)) return 0;
        int west = 0;
        while (Runs(x - west - 1) && west < 64) west++;
        if (west % LongestFall != 0) return 0;
        int many = 1;
        while (many < LongestFall && Runs(x + many)) many++;
        return many;
    }

    // Where moss may show, and what in the floor can shine. Moss comes to tiles and leaves them without anything of the ground being painted again.
    static void ListMoss(World world, BakedChunk baked)
    {
        baked.Mossy.Clear();
        baked.Petalled.Clear();
        baked.Shining.Clear();
        int x0 = baked.Cx * Chunk.Size, y0 = baked.Cy * Chunk.Size;
        if (world.GetChunk(baked.Cx, baked.Cy) is not { } chunk) return;
        ushort[] ground = chunk.Tiles(TileLayer.Ground), walls = chunk.Tiles(TileLayer.Wall);
        // Most chunks have no moss in them nor beside them, and are asked once.
        bool any = false;
        for (int y = y0 - 1; y <= y0 + Chunk.Size && !any; y++)
            for (int x = x0 - 1; x <= x0 + Chunk.Size && !any; x++) any = world.GetTile(TileLayer.Floor, x, y) == Tiles.MossCarpet;
        for (int at = 0; at < ground.Length; at++)
        {
            int x = x0 + at % Chunk.Size, y = y0 + at / Chunk.Size;
            if (any && MossCover.Shows(world, x, y)) baked.Mossy.Add((x, y));
            if (ground[at] is Tiles.GroveGrass or Tiles.GroveDarkGrass or Tiles.TavernGrass or Tiles.TavernEarth && walls[at] == Tiles.None) baked.Petalled.Add((x, y));
            if (walls[at] == Tiles.None && ground[at] is Tiles.TempleSign or Tiles.TempleChannelAcross or Tiles.TempleChannelDown or Tiles.HouseChannelAcross or Tiles.HouseChannelDown) baked.Shining.Add((x, y, ground[at], chunk.States(TileLayer.Ground)[at]));
        }
    }

    /// <summary>True for one rim tile of an opening in two, by a hash of its place: where a ray falls (decisions 0072 and 0085; it was one in three).</summary>
    public static bool HasRay(int x, int y) => Hash.Below(x, y, 0x5A7A, 2) == 0;
}
