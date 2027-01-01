// The ground's picture: everything that lies flat. The hub is TerrainPainter.cs.
//
// A pixel is one of these, decided in this order:
//   under a wall     along the wall's open sides, the floor beside it run on a few pixels under it and
//                    shaded: rock does not reach the edges of its tiles (TerrainPainter.Shape.cs), and this
//                    is what shows past its rounded corners and between its stones. Further in, the wall's
//                    darkest tone, which is never seen
//   ground           its own tile's ground, unless a higher-ranking ground beside it bulges in; darker at
//                    the rim of a ground that lies over a lower one, and in the shadow of a wall (Shadow)
//   a pit            dark, with the cut edge of the ground showing along its north side
//                    (but in rimstone, whose pools are laid over its floor: TerrainPainter.Pans.cs)
//   water            by how far it lies from its bank: a wet line, shallows, its body, its deep (TerrainPainter.Water.cs)
//
// Grass has more to it (decision 0079, TerrainPainter.Grass.cs): clover in drifts, blotches and
// bare earth showing through, each from the pixel's place alone; and where it lies over a lower ground it ends in
// blades, a toothed edge lit towards the upper left, read from the eight tiles round it as every edge is.
//
// The caves' own grounds (earth, stone, rimstone, loam, ash: decision 0174, TerrainPainter.Plain.cs) are sheets with patches in them, and where two of them meet the line between them is worked out for the tile, close to its edge and curved.
//
// Then the small details go on: cracks and stones on plain ground (never the same one in two tiles side by
// side), and plates at the foot of slate. Last, an object that lies flat (roots, loose stones, a stump, chips,
// a moss sprout) is laid over its own tile's ground (FlatObjects): it reads its own tile alone, so a change repaints it
// whole.

using System.Buffers;
using Engine;
using Engine.Graphics;
using Game.Content;
using Game.Worlds;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    // What a pixel of the ground's picture is, kept while a rectangle is painted so that details know where
    // they may go: the kind of ground if it is plain ground, that with Shaded set if it is ground in a rim or
    // in shade, or NotGround.
    const ushort NotGround = ushort.MaxValue, Shaded = 0x8000;

    // Widths, in eighths of a pixel.
    const int EdgeWidth = 10;    // the darker rim of a ground lying over a lower one, and of ground at a pit

    // A tile beside the one being painted: where, its ground and rank, and whether that ground ends in blades (GroundLook.Fringe).
    readonly record struct Near(int Ox, int Oy, ushort Kind, int Rank, bool Fringe = false);

    /// <summary>
    /// Paints the ground of the tiles from (tx0, ty0) to (tx1, ty1) into a picture in which the tile
    /// (originTx, originTy) has its corner at (0, 0). Every pixel of those tiles is written. `glow`, if there is one, is as large, and takes what of the ground
    /// shines by itself.
    /// </summary>
    public static void PaintGround(World world, PixelCanvas into, int originTx, int originTy, int tx0, int ty0, int tx1, int ty1, PixelCanvas? glow = null)
    {
        int cells = Around.Cells(tx0, ty0, tx1, ty1);
        int wide = (tx1 - tx0 + 1) * TS, high = (ty1 - ty0 + 1) * TS;
        ushort[] tiles = ArrayPool<ushort>.Shared.Rent(cells * 2);
        ushort[] what = ArrayPool<ushort>.Shared.Rent(wide * high);
        byte[] patched = ArrayPool<byte>.Shared.Rent(cells * 2);
        try
        {
            PatchesOver(patched.AsSpan(0, cells), tx0 - Reads, ty0 - Reads, tx1 - tx0 + 1 + 2 * Reads, ty1 - ty0 + 1 + 2 * Reads);
            Span<byte> green = patched.AsSpan(cells, cells);
            if (!Greens(world, green, tx0 - Reads, ty0 - Reads, tx1 - tx0 + 1 + 2 * Reads)) green = default;
            var around = new Around(world, tx0, ty0, tx1, ty1, tiles.AsSpan(0, cells), tiles.AsSpan(cells, cells)) { Patched = patched.AsSpan(0, cells), Greened = green };
            Span<uint> pixels = into.Edit();
            for (int ty = ty0; ty <= ty1; ty++)
                for (int tx = tx0; tx <= tx1; tx++)
                    GroundTile(around, tx, ty, pixels[(((ty - originTy) * TS) * into.Width + (tx - originTx) * TS)..], into.Width,
                        what.AsSpan(((ty - ty0) * TS) * wide + (tx - tx0) * TS), wide);
            MossOver(around, tx0, ty0, tx1, ty1, pixels[(((ty0 - originTy) * TS) * into.Width + (tx0 - originTx) * TS)..], into.Width, what, wide);
            Details(around, tx0, ty0, tx1, ty1, pixels[(((ty0 - originTy) * TS) * into.Width + (tx0 - originTx) * TS)..], into.Width, what, wide);
            int first = ((ty0 - originTy) * TS) * into.Width + (tx0 - originTx) * TS;
            Slabs(world, around, what, wide, pixels[first..], into.Width, tx0, ty0, tx1, ty1);
            if (glow != null)
            {
                Span<uint> shining = glow.Edit();
                for (int y = 0; y < high; y++) shining.Slice(first + y * into.Width, wide).Clear();
                ColumnFloors(world, around, pixels[first..], shining[first..], into.Width, tx0, ty0, tx1, ty1);
                ThreadsShine(around, pixels[first..], shining[first..], into.Width, tx0, ty0, tx1, ty1);
                LavaShines(around, pixels[first..], shining[first..], into.Width, tx0, ty0, tx1, ty1);
            }
            else ColumnFloors(world, around, pixels[first..], default, into.Width, tx0, ty0, tx1, ty1);
            Landings(world, into, originTx, originTy, tx0, ty0, tx1, ty1);
            Floors(world, into, originTx, originTy, tx0, ty0, tx1, ty1);
            RailTiles(world, into, originTx, originTy, tx0, ty0, tx1, ty1);
            Patches(world, into, originTx, originTy, tx0, ty0, tx1, ty1);
            FlatObjects(world, into, originTx, originTy, tx0, ty0, tx1, ty1);
            FenceShadows(world, into, originTx, originTy, tx0, ty0, tx1, ty1);
            FootShade(around, tx0, ty0, tx1, ty1, pixels[first..], into.Width);
            TreeShade(world, pixels[first..], into.Width, tx0, ty0, tx1, ty1);
        }
        finally
        {
            ArrayPool<ushort>.Shared.Return(tiles);
            ArrayPool<ushort>.Shared.Return(what);
            ArrayPool<byte>.Shared.Return(patched);
        }
    }

    // How green each tile of a rectangle is and one more, 0 for one of no ground that says (TileKind.Greens); false if none does.
    static bool Greens(World world, Span<byte> into, int x0, int y0, int wide)
    {
        bool any = false;
        for (int k = 0; k < into.Length; k++)
        {
            int x = x0 + k % wide, y = y0 + k / wide;
            ushort ground = world.GetTile(TileLayer.Ground, x, y);
            into[k] = ground != Tiles.None && Tiles.Of(ground).Greens ? (byte)(1 + world.GetState(TileLayer.Ground, x, y)) : (byte)0;
            any |= into[k] != 0;
        }
        return any;
    }

    // The pictures of the objects that lie flat, by kind and number (ObjectArt.PictureAt), painted once: a table like the looks.
    static readonly Picture[]?[] flat = [.. Tiles.All.Select(k => k.Layer == TileLayer.Object && k.Flat
        ? Enumerable.Range(0, ObjectArt.Pictures(k.Id)).Select(i => ObjectArt.FlatPicture(k.Id, i)).ToArray() : null)];

    // Every object that lies flat on a tile of the range, laid over that tile's ground where its picture is. Where
    // the ground under a pixel of it lies in a wall's shadow, that pixel is taken down its own ramp as far as the
    // shadow is deep (StepDown), so roots at the foot of a face lie in its shadow as the floor does.
    static void FlatObjects(World world, PixelCanvas into, int originTx, int originTy, int tx0, int ty0, int tx1, int ty1)
    {
        Span<uint> pixels = into.Edit();
        for (int ty = ty0; ty <= ty1; ty++)
        {
            for (int tx = tx0; tx <= tx1; tx++)
            {
                ushort obj = world.GetTile(TileLayer.Object, tx, ty);
                if (obj == Tiles.None || flat[obj] is not { } pictures || world.IsWall(tx, ty)) continue;
                if (obj == Tiles.Duckweed)
                {
                    WeedOver(world, into, originTx, originTy, tx, ty);
                    continue;
                }
                Picture picture = pictures[ObjectArt.ByState(obj) ? ObjectArt.ShapeAt(world, obj, tx, ty) : ObjectArt.PictureAt(obj, tx, ty, 0)];
                // A tile with no ground under it (the unseen) has no shadow to lie in.
                ushort ground = world.GetTile(TileLayer.Ground, tx, ty);
                GroundLook? look = ground == Tiles.None ? null : TerrainLooks.Ground(ground);
                uint edge = look == null ? 0 : Pack(look.Edge), shadow = look == null ? 0 : Pack(look.Shadow), deep = look == null ? 0 : Pack(look.DeepShadow);
                (int sx, int sy) = ObjectArt.FlatSpot(picture);
                PixelCanvas sprite = picture.Colour;
                int x0 = (tx - originTx) * TS + sx, y0 = (ty - originTy) * TS + sy;
                for (int v = 0; v < sprite.Height; v++)
                {
                    for (int u = 0; u < sprite.Width; u++)
                    {
                        Rgba c = sprite.GetPixel(u, v);
                        int x = x0 + u, y = y0 + v;
                        if (c.A == 0 || x < 0 || y < 0 || x >= into.Width || y >= into.Height) continue;
                        uint under = pixels[y * into.Width + x];
                        int steps = look == null ? 0 : under == deep ? 2 : under == shadow || under == edge ? 1 : 0;
                        pixels[y * into.Width + x] = Pack(steps == 0 ? c : StepDown(c, steps));
                    }
                }
            }
        }
    }

    // The ramps the pictures of what lies flat are painted from.
    public static readonly Rgba[][] FlatRamps = [Palette.Wood, Palette.Stone, Palette.Leaf, Palette.Bloom, Palette.Blossom, Palette.Bone, Palette.Flame,
        Palette.Canopy, Palette.Meadow, Palette.Fieldstone, Palette.Mushroom, Palette.Bark, Palette.Buttercup, Palette.Daisy, Palette.Rose, Palette.Spire, Palette.Magenta, Palette.Peach, Palette.Lilac, Palette.Pad,
        Palette.PondPad, Palette.PadBud, Palette.LilyPad, Palette.Lotus, Palette.LotusHeart];

    // A tone of a flat object's picture taken so many steps down its own ramp: in a shadow, it stays of its ramp.
    static Rgba StepDown(Rgba c, int steps)
    {
        foreach (Rgba[] ramp in FlatRamps)
        {
            int i = Array.IndexOf(ramp, c);
            if (i >= 0) return ramp[Math.Max(0, i - steps)];
        }
        return c;
    }

    // One tile. `pixels` and `what` start at the tile's first pixel; a row down is `stride` or `whatStride` on.
    static void GroundTile(in Around a, int tx, int ty, Span<uint> pixels, int stride, Span<ushort> what, int whatStride)
    {
        ushort wall = a.Wall(tx, ty);
        if (wall == Tiles.None)
        {
            OpenTile(a, tx, ty, pixels, stride, what, whatStride);
            ShoreBank(a, tx, ty, pixels, stride);
            PanTile(a, tx, ty, pixels, stride, what, whatStride);
            MirrorFront(a, tx, ty, pixels, stride);
        }
        else if (wall == Unknown) Fill(pixels, stride, what, whatStride, Pack(Palette.Void), NotGround);
        else UnderWall(a, tx, ty, wall, pixels, stride, what, whatStride);
    }

    // As far in from a tile's edge as the outline of a wall ever stands back, and a pixel and a half more, in eighths; and that of natural rock.
    const int FootReach = Wobble.SwayReach + 22, NaturalReach = 54;

    // Under a wall: the floor of the nearest open tile, run on under the wall's edge and shaded where the
    // rock stands, and the wall's darkest tone further in.
    static void UnderWall(in Around a, int tx, int ty, ushort wall, Span<uint> pixels, int stride, Span<ushort> what, int whatStride)
    {
        uint under = Pack(TerrainLooks.Wall(wall).Crack);
        // Natural rock stands back by some pixels, a piece at a time, most of all at its foot; and the feet of columns up to half a step.
        bool one = TerrainLooks.Wall(wall).Natural;
        int opens = Opens(a, tx, ty), reach = one ? NaturalReach : FootReach;
        for (int ly = 0; ly < TS; ly++)
        {
            what.Slice(ly * whatStride, TS).Fill(NotGround);
            for (int lx = 0; lx < TS; lx++)
            {
                int depth = Depth(lx, ly, opens, CornerRadius), at = ly * stride + lx;
                if (depth > reach)
                {
                    pixels[at] = under;
                    continue;
                }

                ushort ground = Tiles.None;
                int nearest = int.MaxValue;
                for (int oy = -1; oy <= 1; oy++)
                {
                    for (int ox = -1; ox <= 1; ox++)
                    {
                        if ((ox == 0 && oy == 0) || a.IsWall(tx + ox, ty + oy)) continue;
                        int d = Distance(lx, ly, ox, oy);
                        if (d < nearest) (nearest, ground) = (d, a.Ground(tx + ox, ty + oy));
                    }
                }
                if (ground == Tiles.None)
                {
                    pixels[at] = Pack(Palette.Void); // beside a pit
                    continue;
                }

                // Under the rock's own edge the floor is as dark as at a wall's foot, and for a pixel or two
                // out from it, where a rounded corner lets it show, it is in the wall's shadow.
                GroundLook look = TerrainLooks.Ground(ground);
                int wx = tx * TS + lx, wy = ty * TS + ly, outside = Wobble.Sway(wx, wy) - depth;
                if (one)
                {
                    // As much of the floor shows here as the rock leaves free: it is the floor itself, a little in the rock's shade at its sides and behind it. (At its foot: FootShade.)
                    Rgba floor = Rgba.Unpack(look.Plain?.At(wx, wy) ?? GroundColour(look, TerrainLooks.Texture(ground), wx, wy));
                    pixels[at] = Pack(!a.IsWall(tx, ty + 1) && ly >= TS - 7 ? floor : Palette.Between(floor, look.Shadow, 0.40));
                    continue;
                }
                pixels[at] = Pack(outside < 4 ? look.DeepShadow : outside < 14 ? look.Shadow : look.Edge);
            }
        }
    }

    static void Fill(Span<uint> pixels, int stride, Span<ushort> what, int whatStride, uint colour, ushort kind)
    {
        for (int ly = 0; ly < TS; ly++)
        {
            pixels.Slice(ly * stride, TS).Fill(colour);
            what.Slice(ly * whatStride, TS).Fill(kind);
        }
    }

    // ---- Open ground, and pits ----

    static void OpenTile(in Around a, int tx, int ty, Span<uint> pixels, int stride, Span<ushort> what, int whatStride)
    {
        ushort own = a.Ground(tx, ty);
        int rank = Tiles.Of(own).Rank;

        // The neighbours, by what they do to this tile: grounds that rank higher bulge in, and those that
        // rank lower are bulged over. What is under a wall does neither.
        Span<Near> higher = stackalloc Near[8], lower = stackalloc Near[8];
        int higherCount = 0, lowerCount = 0;
        GroundLook? ownLook = own == Tiles.None ? null : TerrainLooks.Ground(own);
        // Among the caves' plain grounds there is no bulge: which of them a pixel is of is worked out for the whole tile (PlainRound).
        bool sands = own != Tiles.None && (IsCoastSand(own) || ownLook!.Plain != null || MeetsSand(own)) && GrassOnSand(a, tx, ty), plainOwn = ownLook?.Plain != null || sands;
        // Nor between sand and the plates it is blown over: which of the two a pixel is of goes by whole plates (TerrainPainter.Blown.cs).
        bool blown = Blown(a, tx, ty, out ushort sand, out ushort bared);
        for (int oy = -1; oy <= 1; oy++)
        {
            for (int ox = -1; ox <= 1; ox++)
            {
                if (ox == 0 && oy == 0) continue;
                int nx = tx + ox, ny = ty + oy;
                if (a.Wall(nx, ny) != Tiles.None) continue;
                ushort ground = a.Ground(nx, ny);
                if (plainOwn && ground != Tiles.None && (TerrainLooks.Ground(ground).Plain != null || sands && (IsCoastSand(ground) || MeetsSand(ground)))) continue;
                if (blown && ground != Tiles.None && (TerrainLooks.Material(ground) == bared || TerrainLooks.Ground(ground).Over == bared)) continue;
                int other = Tiles.Of(ground).Rank;
                if (other > rank) higher[higherCount++] = new Near(ox, oy, ground, other, TerrainLooks.Ground(ground).Fringe);
                else if (other < rank) lower[lowerCount++] = new Near(ox, oy, ground, other, ground != Tiles.None && TerrainLooks.Ground(ground).Fringe);
            }
        }
        // A wall beside this tile throws a shadow on it (Shadow). South of this tile a wall throws none that
        // is seen: the ground there is behind the wall's top.
        int walls = (Shades(a, tx, ty - 1) ? North : 0) | (Shades(a, tx - 1, ty) ? West : 0) | (Shades(a, tx + 1, ty) ? East : 0)
            | (Shades(a, tx - 1, ty - 1) ? NorthWest : 0) | (Shades(a, tx + 1, ty - 1) ? NorthEast : 0);
        ushort north = a.Ground(tx, ty - 1);

        // Water is painted by how far it lies from its bank, which may be two tiles off (TerrainPainter.Water.cs).
        WaterLook? water = own == Tiles.None ? null : TerrainLooks.Ground(own).Water;
        GroundLook? northBank = water != null && a.Wall(tx, ty - 1) == Tiles.None && north != Tiles.None && TerrainLooks.Ground(north).Water == null
            ? TerrainLooks.Ground(north) : null;

        // Water sunk into the ground as a hole is drawn by its tiles alone (decision 0088, TerrainPainter.Sunken.cs).
        if (water?.Sunken is { } sunk)
        {
            SunkenTile(a, tx, ty, TerrainLooks.Ground(own), sunk, TerrainLooks.Material(own), pixels, stride, what, whatStride);
            return;
        }

        // A water whose shore is drawn round (decision 0081): this tile's own, or a neighbour's. Then the shore is not
        // the tiles' edge, and neither the bank's bulge into the water nor its edge of blades at the tile's side is drawn:
        // RoundShore says of every pixel, here and in the tiles beside, which side of the shore it lies on.
        ushort roundWater = water is { Round: true } ? own : Tiles.None, bank = Tiles.None;
        if (roundWater == Tiles.None && water == null)
        {
            for (int k = 0; k < lowerCount; k++)
                if (lower[k].Kind != Tiles.None && TerrainLooks.Ground(lower[k].Kind).Water is { Round: true }) roundWater = lower[k].Kind;
            if (roundWater != Tiles.None)
            {
                int kept = 0;
                for (int k = 0; k < lowerCount; k++)
                    if (lower[k].Kind != roundWater) lower[kept++] = lower[k];
                lowerCount = kept;
            }
        }
        // Ground that touches such a water at a corner alone is wet from there too, if the water wets its shore: or its wet edge ends along the tile's.
        ushort wets = Tiles.None;
        if (roundWater == Tiles.None && water == null && ownLook?.Plain != null && !a.IsWall(tx, ty))
            for (int k = 0; k < 4 && wets == Tiles.None; k++)
                if (IsWater(a, tx + 2 * (k & 1) - 1, ty + (k & 2) - 1) && a.Ground(tx + 2 * (k & 1) - 1, ty + (k & 2) - 1) is var near && TerrainLooks.Ground(near).Water is { Round: true, Wets: true }) wets = near;
        if (roundWater != Tiles.None && water != null)
        {
            // The bank's ground: the highest-ranking ground beside this water tile, which lies over its edge.
            int best = -1;
            for (int k = 0; k < higherCount; k++)
                if (higher[k].Rank > best) (best, bank) = (higher[k].Rank, higher[k].Kind);
            higherCount = 0;
        }

        // Grounds drawn as a tile lap over this one by the autotile's rules (TerrainPainter.Autotile.cs), not by the bulge;
        // and a ground drawn as a tile draws no rim of its own where it lies over a lower one: the lap is its edge.
        bool laps = own != Tiles.None && !sands && AnyLaps(a, tx, ty);
        if (laps)
        {
            int kept = 0;
            for (int k = 0; k < higherCount; k++)
                if (!Laps(a, tx + higher[k].Ox, ty + higher[k].Oy, rank, TerrainLooks.Texture(own), out _)) higher[kept++] = higher[k];
            higherCount = kept;
        }
        if (ownLook?.Tile != null)
        {
            int kept = 0;
            for (int k = 0; k < lowerCount; k++)
                if (lower[k].Kind == Tiles.None || !Laps(a, tx, ty, lower[k].Rank, TerrainLooks.Texture(lower[k].Kind), out _)) lower[kept++] = lower[k];
            lowerCount = kept;
        }

        Span<ushort> plains = stackalloc ushort[plainOwn ? Meets * Meets : 0];
        bool mixed = plainOwn && PlainRound(a, tx, ty, plains, sands);
        (byte, byte) patches = plainOwn || blown ? PatchesRound(a, tx, ty) : default;
        PlainLook? slabs = blown ? TerrainLooks.Ground(bared).Plain : null;

        if (higherCount == 0 && lowerCount == 0 && walls == 0 && own != Tiles.None && water == null && roundWater == Tiles.None && !laps && !mixed && !blown)
        {
            // Plain ground all the way across: most tiles are this.
            GroundLook plain = TerrainLooks.Ground(own);
            if (plain.Plain is { } sheet)
            {
                ushort material = TerrainLooks.Material(own);
                for (int ly = 0; ly < TS; ly++)
                    for (int lx = 0; lx < TS; lx++)
                    {
                        pixels[ly * stride + lx] = PlainColour(a, sheet, tx * TS + lx, ty * TS + ly, patches);
                        what[ly * whatStride + lx] = material;
                    }
                return;
            }
            ushort ownMaterial = TerrainLooks.Material(own), ownTexture = TerrainLooks.Texture(own);
            for (int ly = 0; ly < TS; ly++)
            {
                for (int lx = 0; lx < TS; lx++)
                {
                    int px = tx * TS + lx, py = ty * TS + ly;
                    pixels[ly * stride + lx] = plain.Bare > 0 && Earth(a, plain, ownTexture, px, py) is { } earth ? earth : GroundColour(plain, ownTexture, px, py);
                    what[ly * whatStride + lx] = ownMaterial;
                }
            }
            // A rare detail painted into it (decision 0096): here, on plain ground all the way across; for a ground whose
            // details lie near water, more often within two tiles of it (decision 0108).
            plain.Tile?.PaintDetail(tx, ty, pixels, stride, plain.Tile.DetailsNearWaterOneIn > 0 && WaterWithin2(a, tx, ty));
            return;
        }

        // On the floor of clear water, a thing now and then (decision 0108).
        FloorThing thing = roundWater != Tiles.None && own == roundWater && water!.Clear is { } clear ? ThingIn(a, tx, ty, clear) : default;

        for (int ly = 0; ly < TS; ly++)
        {
            for (int lx = 0; lx < TS; lx++)
            {
                int wx = tx * TS + lx, wy = ty * TS + ly, at = ly * stride + lx;
                if (laps && (walls == 0 || Shadow(lx, ly, walls, wx, wy) == 0))
                {
                    ushort over = LappedBy(a, tx, ty, lx, ly);
                    if (over != Tiles.None)
                    {
                        // The higher ground, its own tile running on; its outermost pixel its darkest tone, an edge. (Not an oasis' sand's: that thins out, and has no edge.)
                        GroundLook overLook = TerrainLooks.Ground(over);
                        bool rim = (lx > 0 && LappedBy(a, tx, ty, lx - 1, ly) != over) || (lx < TS - 1 && LappedBy(a, tx, ty, lx + 1, ly) != over)
                            || (ly > 0 && LappedBy(a, tx, ty, lx, ly - 1) != over) || (ly < TS - 1 && LappedBy(a, tx, ty, lx, ly + 1) != over);
                        pixels[at] = rim ? Pack(overLook.Over != Tiles.None ? overLook.Edge : overLook.Tile!.Ramp[0]) : GroundColour(overLook, TerrainLooks.Texture(over), wx, wy);
                        what[ly * whatStride + lx] = rim ? (ushort)(TerrainLooks.Material(over) | Shaded) : TerrainLooks.Material(over);
                        continue;
                    }
                    if (UnderLap(a, tx, ty, lx, ly, own))
                    {
                        pixels[at] = Pack(ownLook!.Shadow);
                        what[ly * whatStride + lx] = (ushort)(TerrainLooks.Material(own) | Shaded);
                        continue;
                    }
                }
                int bulge = Wobble.Bulge(wx, wy);

                int round = int.MaxValue;
                if (roundWater != Tiles.None)
                {
                    GroundLook pool = TerrainLooks.Ground(roundWater);
                    double reach = pool.Water!.RoundReach;
                    round = RoundShore(a, tx, ty, lx, ly, reach) - bulge;
                    if (round > 0 && (walls == 0 || Shadow(lx, ly, walls, wx, wy) == 0))
                    {
                        // Water, in its own tile or in the bank's. A bank lies north of it where the shore is within
                        // four pixels up: there the cut of earth shows.
                        int below = int.MaxValue;
                        GroundLook? north4 = null;
                        if (round < 40)
                            for (int up = 1; up <= 4 && north4 == null; up++)
                            {
                                if (RoundShore(a, tx, ty, lx, ly - up, reach) - Wobble.Bulge(wx, wy - up) > 0) continue;
                                ushort over = own == roundWater ? bank : own;
                                if (over != Tiles.None) (north4, below) = (TerrainLooks.Ground(over), up * 8 - 4);
                            }
                        // Further in than the weighing tells apart, the water is as far out as its nearest tile of bank.
                        // (A tight weighing tells apart less far in: Sure, decision 0108.)
                        if (own == roundWater) round = Outward(round, Shore(a, tx, ty, lx, ly), bulge, reach);
                        pixels[at] = WaterColour(pool, pool.Water!, TerrainLooks.Material(roundWater), round, north4, below, wx, wy, out bool body, own == roundWater ? thing : default);
                        what[ly * whatStride + lx] = body ? TerrainLooks.Material(roundWater) : (ushort)(TerrainLooks.Material(roundWater) | Shaded);
                        continue;
                    }
                    if (round <= 0 && own == roundWater && bank != Tiles.None)
                    {
                        // The bank, drawn over a water tile's corner: its ground as it is anywhere, ending in a blade's tip.
                        GroundLook over = TerrainLooks.Ground(bank);
                        ushort bankTexture = TerrainLooks.Texture(bank);
                        bool tip = over.Fringe && round > -BladeTip - Teeth(wx, wy, tx, ty, 0, 1);
                        pixels[at] = tip ? Pack(over.Edge)
                            : over.Plain is { } sheet ? PlainColour(a, sheet, wx, wy)
                            : over.Bare > 0 && Earth(a, over, bankTexture, wx, wy) is { } bare ? bare : GroundColour(over, bankTexture, wx, wy);
                        if (!tip && TerrainLooks.Ground(roundWater).Water! is { Warms: { } lit } glows)
                        {
                            Warmed(ref pixels[at], lit, round, wx, wy);
                            if (glows.Bank is { } side) Banked(a, ref pixels[at], side, glows.RoundReach, round, bulge, tx, ty, lx, ly, wx, wy, false);
                        }
                        what[ly * whatStride + lx] = tip ? (ushort)(TerrainLooks.Material(bank) | Shaded) : TerrainLooks.Material(bank);
                        continue;
                    }
                }

                // The ground here is this tile's own, unless a higher-ranking one beside it bulges in; a ground that
                // ends in blades reaches further by its teeth (Teeth, TerrainPainter.Grass.cs). `towards` is the way
                // from this pixel to the lower ground at the edge it is nearest: for the light on a blade's tip.
                ushort basis = mixed ? plains[(ly + Before) * Meets + lx + Before] : own;
                int joint = 0;
                if (blown && (!mixed || basis == bared))
                {
                    (int mx, int my, _) = slabs!.PieceAt(wx, wy);
                    basis = Bare(a, tx, ty, bared, mx, my) ? bared : sand;
                    // Where the stone ends at a joint that has worn away, the joint is still to be told.
                    if (basis == bared && slabs.NextAt(wx, wy) is { } next && !Bare(a, tx, ty, bared, next.X, next.Y)) joint = -2;
                }
                ushort material = basis;
                // Where both grounds end in blades (fallen petals on grass, beside grass) there is no edge of blades
                // between them: grass does not hang over grass (review 1, S6). `grassy` says the nearest edge is such.
                int materialRank = rank, depth = int.MaxValue, towardsX = 0, towardsY = 0, bladeShade = 0;
                bool ownFringe = ownLook != null && ownLook.Fringe, grassy = false;
                for (int k = 0; k < higherCount; k++)
                {
                    int d = Distance(lx, ly, higher[k].Ox, higher[k].Oy);
                    bool blades = higher[k].Fringe && !ownFringe;
                    int reach = blades ? bulge + Teeth(wx, wy, tx, ty, higher[k].Ox, higher[k].Oy) : bulge;
                    if (d >= reach)
                    {
                        // Just past the blades, on their side away from the light: a pixel of this ground in their shade.
                        if (blades && d < reach + BladeTip && LiesToTheLight(higher[k].Ox, higher[k].Oy)) bladeShade = 2;
                        continue;
                    }
                    if (higher[k].Rank > materialRank || (higher[k].Rank == materialRank && reach - d > depth))
                        (material, materialRank, depth, towardsX, towardsY, grassy) = (higher[k].Kind, higher[k].Rank, reach - d, -higher[k].Ox, -higher[k].Oy, higher[k].Fringe && ownFringe);
                }
                if (material == basis && lowerCount > 0)
                {
                    int low = int.MaxValue;
                    for (int k = 0; k < lowerCount; k++)
                    {
                        int d = Distance(lx, ly, lower[k].Ox, lower[k].Oy) + (ownFringe && !lower[k].Fringe ? Teeth(wx, wy, tx, ty, lower[k].Ox, lower[k].Oy) : 0);
                        if (d < low) (low, towardsX, towardsY, grassy) = (d, lower[k].Ox, lower[k].Oy, ownFringe && lower[k].Fringe);
                    }
                    depth = bulge + low;
                }

                if (material == Tiles.None)
                {
                    pixels[at] = HoleColour(a, tx, ty, lx, ly, north, a.IsWall(tx, ty - 1), bulge, wx, wy);
                    what[ly * whatStride + lx] = NotGround;
                    continue;
                }

                GroundLook look = TerrainLooks.Ground(material);
                // A ground and its open-air kind are one material (decision 0072): one salt, one kind for the details.
                ushort texture = TerrainLooks.Texture(material);
                bool based = material == basis;
                material = TerrainLooks.Material(material);
                if (water != null && material == own)
                {
                    int shade = walls == 0 ? 0 : Shadow(lx, ly, walls, wx, wy);
                    if (shade == 0)
                    {
                        int shore = Shore(a, tx, ty, lx, ly);
                        int @out = shore == int.MaxValue ? int.MaxValue : shore - bulge;
                        int below = northBank == null ? int.MaxValue : (2 * ly + 1) * 4 - bulge;
                        pixels[at] = WaterColour(look, water, material, @out, northBank, below, wx, wy, out bool body);
                        what[ly * whatStride + lx] = body ? material : (ushort)(material | Shaded);
                        continue;
                    }
                }
                int inShadow = walls == 0 ? 0 : Shadow(lx, ly, walls, wx, wy);
                // At a round shore the ground's edge is where the shore is, not at the tile's side.
                if (round <= 0 && material == own && -round < depth) (depth, grassy, towardsX, towardsY) = (-round - (look.Fringe ? Teeth(wx, wy, tx, ty, 0, 1) : 0), false, 1, 1);
                if (look.Fringe && !grassy && depth < BladeTip && inShadow == 0)
                {
                    // The outermost pixel of a ground that ends in blades: a lit tip where the lower ground lies towards
                    // the light, the blade's shaded underside where it hangs over ground away from it.
                    pixels[at] = Pack(LiesToTheLight(towardsX, towardsY) ? look.Tones[^1] : look.Edge);
                    what[ly * whatStride + lx] = (ushort)(material | Shaded);
                    continue;
                }
                // (Beside what shines its edge is lit, not dark.)
                int dark = Math.Max(!look.Fringe && depth < EdgeWidth && !(round <= 0 && roundWater != Tiles.None && TerrainLooks.Ground(roundWater).Water!.Warms != null) ? 1 : 0, inShadow);
                if (dark == 0 && based && look.Plain is { } hand)
                {
                    int laid = mixed ? Laid(plains, lx, ly) : 0;
                    if (mixed && Side(plains, lx, ly, out int shaded) is var side && (side != 0 || shaded != 0))
                    {
                        pixels[at] = side != 0 ? side : PlainColour(a, hand, wx, wy, patches, shaded);
                        what[ly * whatStride + lx] = (ushort)(material | Shaded);
                        continue;
                    }
                    if (mixed && hand.Rimes) laid += Rime(a, wx, wy);
                    pixels[at] = PlainColour(a, hand, wx, wy, patches, laid + joint);
                    if (wets != Tiles.None) round = RoundShore(a, tx, ty, lx, ly, TerrainLooks.Ground(wets).Water!.RoundReach) - bulge;
                    if (round is <= 0 and > WetMost && TerrainLooks.Ground(wets != Tiles.None ? wets : roundWater).Water! is { Wets: true } shores)
                    {
                        if (shores.Warms is { } warm) Warmed(ref pixels[at], warm, round, wx, wy);
                        if (shores.Bank is { } bankTones) Banked(a, ref pixels[at], bankTones, shores.RoundReach, round, bulge, tx, ty, lx, ly, wx, wy, shores.Warms == null);
                        else Wet(ref pixels[at], round, wx, wy);
                    }
                    what[ly * whatStride + lx] = laid != 0 ? (ushort)(material | Shaded) : material;
                    continue;
                }
                if (dark == 0 && mixed && look.Plain == null)
                {
                    // (Sand that grass hangs over: in its shade, a pixel or so.)
                    uint sandy = GroundColour(look, texture, wx, wy);
                    int under = Laid(plains, lx, ly);
                    pixels[at] = under < 0 ? Pack(Palette.Between(Rgba.Unpack(sandy), look.Shadow, under < -1 ? 0.62 : 0.34)) : sandy;
                    what[ly * whatStride + lx] = under < 0 ? (ushort)(material | Shaded) : material;
                    continue;
                }
                // In the shade of blades that hang over this ground (water has its own line there).
                if (material == own && bladeShade > dark && water == null) dark = bladeShade;
                pixels[at] = dark != 0 ? Pack(dark == 1 ? look.Edge : dark == 2 ? look.Shadow : look.DeepShadow)
                    : look.Bare > 0 && Earth(a, look, texture, wx, wy) is { } earth ? earth : GroundColour(look, texture, wx, wy);
                what[ly * whatStride + lx] = dark != 0 ? (ushort)(material | Shaded) : material;
            }
        }
        // Beside a round water, the details of a ground whose details lie near water (decision 0108): wherever one falls
        // wholly on this ground.
        if (water == null && roundWater != Tiles.None && ownLook?.Tile is { DetailsNearWaterOneIn: > 0 } tile)
            tile.PaintDetail(tx, ty, pixels, stride, true, what, whatStride, TerrainLooks.Material(own));
    }

    // How far from a shore that wets it ground may be wet, in eighths of a pixel (under 0: out from the water).
    const int WetMost = -76;

    // Ground wet at a shore (WaterLook.Wets): dark for some six pixels, and on that, in places, a little chalk dried white. Moss lies over it as over any other ground.
    static void Wet(ref uint pixel, int round, int wx, int wy)
    {
        double uneven = Noise.VNoise(wx / 15.0, wy / 15.0, 0x3E70) - 0.5;
        if (round <= -(48 + 48 * uneven)) return;
        Rgba c = Rgba.Unpack(pixel);
        (double r, double g, double b) = (c.R * 0.70, c.G * 0.72, c.B * 0.78);
        if (round is <= -10 and > -44 && Noise.VNoise(wx / 4.5, wy / 4.5, 0x3E71) > 0.66 && Hash.Hash2(wx, wy, 0x3E72) < 0.75) (r, g, b) = (r * 0.62 + 64.6, g * 0.62 + 73, b * 0.62 + 71.4);
        pixel = Pack(new Rgba((byte)r, (byte)g, (byte)b));
    }

    // Ground that ends at a water a little under it (WaterLook.Bank): where the water lies south of it one sees the side of the bank, four pixels of it, uneven as it has been washed out, with light along its brink; anywhere else it is only wet.
    static void Banked(in Around a, ref uint pixel, Rgba[] bank, double reach, int round, int bulge, int tx, int ty, int lx, int ly, int wx, int wy, bool wets)
    {
        for (int down = 1; down <= BankHigh; down++)
        {
            if (RoundShore(a, tx, ty, lx, ly + down, reach) - bulge <= 0) continue;
            double rough = Noise.VNoise(wx / 3.1, wy / 2.2, 0x3E74);
            if (down == BankHigh) pixel = Pack(Palette.Between(Rgba.Unpack(pixel), bank[3], 0.62));
            else pixel = Pack(down == 1 ? bank[0] : rough > 0.66 ? bank[2] : rough < 0.28 ? bank[0] : bank[1]);
            return;
        }
        if (!wets || round <= -(20 + 22 * Noise.VNoise(wx / 9.0, wy / 9.0, 0x3E75))) return;
        Rgba c = Rgba.Unpack(pixel);
        pixel = Pack(new Rgba((byte)(c.R * 0.76), (byte)(c.G * 0.78), (byte)(c.B * 0.80)));
    }

    const int BankHigh = 4;

    // Ground lit by what lies beside it (WaterLook.Warms): three flat steps, each uneven at its edge.
    static void Warmed(ref uint pixel, Rgba warm, int round, int wx, int wy)
    {
        double away = -round / 8.0 + 2.6 * (Noise.VNoise(wx / 7.0, wy / 7.0, 0x3E76) - 0.5);
        if (away < 8.6) pixel = Pack(Palette.Between(Rgba.Unpack(pixel), warm, round > -9 ? 0.60 : away < 2.6 ? 0.40 : away < 5.4 ? 0.24 : 0.12));
    }

    // True if a tile within two of (tx, ty) is water.
    static bool WaterWithin2(in Around a, int tx, int ty)
    {
        for (int oy = -2; oy <= 2; oy++)
            for (int ox = -2; ox <= 2; ox++)
                if (IsWater(a, tx + ox, ty + oy)) return true;
        return false;
    }

    /// <summary>
    /// How deep in a wall's shadow the pixel (lx, ly) of an open tile is, from 0 (none) to 2, given which of
    /// the tiles north, west and east of it and across its two far corners hold walls. The light comes from
    /// the upper left (engine guide §6). So the ground at the foot of a face is in shadow for a pixel and
    /// shaded for two or three more; the ground east of a wall, on its far side from the light, the same;
    /// and the ground west of a wall has only a thin line where the two meet. A shadow thins out by single
    /// pixels at its edge, which is the one place where tones are mixed: the edge of a shadow is soft. (The
    /// third and darkest tone is for the floor under the rock's own edge: UnderWall.)
    /// </summary>
    static int Shadow(int lx, int ly, int walls, int wx, int wy)
    {
        int shadow = 0;
        if ((walls & North) != 0) shadow = Fall(ly, Hash.Below(wx, wy, 0xF007, 100));
        if ((walls & West) != 0) shadow = Math.Max(shadow, Fall(lx, Hash.Below(wx, wy, 0xF008, 100)));
        if ((walls & East) != 0)
            shadow = Math.Max(shadow, lx == TS - 1 ? (Hash.Below(wx, wy, 0xF009, 100) < 75 ? 1 : 0) : lx == TS - 2 && Hash.Below(wx, wy, 0xF009, 100) < 18 ? 1 : 0);
        // A wall across the north-west corner alone: its shadow falls into this tile's corner.
        if ((walls & (NorthWest | North | West)) == NorthWest)
        {
            int away = Root[(2 * lx + 1) * (2 * lx + 1) + (2 * ly + 1) * (2 * ly + 1)];
            shadow = Math.Max(shadow, away < 10 ? 2 : away < 26 && Hash.Below(wx, wy, 0xF00B, 100) < 70 ? 1 : 0);
        }
        // And across the north-east corner alone: only where the two meet.
        if ((walls & (NorthEast | North | East)) == NorthEast && Root[(31 - 2 * lx) * (31 - 2 * lx) + (2 * ly + 1) * (2 * ly + 1)] < 10)
            shadow = Math.Max(shadow, 1);
        return shadow;
    }

    // A shadow by how many pixels out from the wall that throws it: dark for one, shaded for the next, and
    // thinning out over two more.
    static int Fall(int away, int chance) => away == 0 ? 2 : away == 1 ? 1 : away == 2 ? (chance < 60 ? 1 : 0) : away == 3 && chance < 22 ? 1 : 0;

    // True if a wall stands at a place whose shade is painted on the ground beside it: what is built. Natural rock has another (TerrainPainter.Foot.cs), and what is beyond the edge of the world shades nothing.
    static bool Shades(in Around a, int tx, int ty) => a.Wall(tx, ty) is var wall && wall is not (Tiles.None or Unknown) && !TerrainLooks.Wall(wall).Natural;

    // Plain ground: a body tone, a tone darker in the patches that drift across it, and a grain of single
    // pixels a tone lighter and a tone darker strewn over both; for grass, long soft swaths a tone either way under the
    // patches, and blades two pixels high, lit at the tip. The kind is the material (TerrainLooks.Material).
    static uint GroundColour(GroundLook look, ushort kind, int wx, int wy)
    {
        // A ground drawn as a tile (decision 0088): the tile's design, and nothing else. One of the caves' plain grounds asked by itself: its sheet, with no patch in it.
        if (look.Tile is { } tile) return tile.At(wx, wy);
        if (look.Plain is { } plain) return plain.At(wx, wy);
        int body = 2;
        if (look.Patches > 0)
        {
            int drift = Noise.Lattice(wx, wy, look.PatchShift, 0x6A0 + kind) * 2 + Noise.Lattice(wx, wy, look.PatchShift - 2, 0x6B0 + kind);
            if (drift < look.Patches * 3) body = 1;
        }
        if (look.Swaths > 0)
        {
            // Long soft swaths, twice as long across as down, their edges dithered over a few steps of the noise so that
            // they come and go softly: the lighter take the body up a tone, the darker down one.
            int swath = (Noise.Lattice(wx >> 1, wy, look.SwathShift - 1, 0x6C0 + kind) * 3 + Noise.Lattice(wx >> 1, wy, look.SwathShift - 2, 0x6C1 + kind)) / 4;
            int dither = Hash.Below(wx, wy, 0x6C2, 16);
            if (swath + dither > 255 - look.Swaths / 2 + 8) body++;
            else if (swath - dither < look.Swaths / 2 - 8) body--;
        }
        if (look.Lie > 0)
        {
            // The lie of the land: broad light drifts and darker hollows, some five tiles across, a tone either way
            // over the swaths, their edges dithered. Read at thirteen sixteenths, as every lattice of a texture is.
            int lx = wx * 13 >> 4, ly = wy * 13 >> 4;
            // One lattice (a second, finer one cost a fifth of a chunk's painting and showed little). Hollows are
            // broader than drifts: grass is mostly its middle tones and its shade, with the light in places.
            int lie = Noise.Lattice(lx, ly, 6, 0x6C4 + kind);
            int dither = Hash.Below(wx, wy, 0x6C6, 28);
            if (lie + dither > 290 - look.Lie) body++;
            else if (lie - dither < look.Lie + 6) body--;
        }
        // What grass alone has (TerrainPainter.Grass.cs): blotches and clover. Nothing for any other ground. (Bare
        // earth showing through it is asked first, by whoever has the tiles: Earth.)
        if (look.Clover != null || look.Blotches > 0)
        {
            if (Grass(look, kind, wx, wy, ref body, out _) is { } grown) return grown;
        }
        if (look.Blades > 0)
        {
            // A blade: two pixels down in a column, its pair of rows offset by the column, so blades never line up.
            int shifted = wy + (int)(Hash.Bits(wx, 0, 0x6D1) & 1);
            if (Hash.Below(wx, shifted >> 1, 0x6D0, 1000) < look.Blades)
                return Pack(look.Tones[Math.Clamp((shifted & 1) == 0 ? body + 1 : body - 1, 0, look.Tones.Length - 1)]);
        }
        int grain = Hash.Below(wx, wy, 0x5BEC, 1000);
        int tone = grain < look.Grain ? body + 1 : grain < look.Grain * 2 ? body - 1 : body;
        return Pack(look.Tones[Math.Clamp(tone, 0, look.Tones.Length - 1)]);
    }

    // A hole in the ground: rock that goes down (TerrainPainter.Holes.cs).
    // ---- Small details ----

    // Cracks and stones on plain ground, and what came off a wall of slate and lies at its foot. A detail belongs to a tile
    // and may reach into the tiles east and south of it, so tiles a step north and west of the rectangle are
    // gone through too.
    // A detail lies on bare earth as on the grass round it (earth is of grass's material): a tuft or two breaks a patch,
    // which is meant (review 1, N6).
    static void Details(in Around a, int tx0, int ty0, int tx1, int ty1, Span<uint> pixels, int stride, Span<ushort> what, int whatStride)
    {
        int wide = (tx1 - tx0 + 1) * TS, high = (ty1 - ty0 + 1) * TS;
        for (int ty = ty0 - 1; ty <= ty1; ty++)
        {
            for (int tx = tx0 - 1; tx <= tx1; tx++)
            {
                if (a.IsWall(tx, ty)) continue;
                ushort ground = a.Ground(tx, ty);
                if (ground == Tiles.None) continue;
                ground = TerrainLooks.Material(ground);
                int x = (tx - tx0) * TS, y = (ty - ty0) * TS;

                if (a.IsFaced(tx, ty - 1))
                {
                    WallLook wall = TerrainLooks.Wall(a.Wall(tx, ty - 1));
                    if (wall.Slate is { } slate) SlatePlates(slate, tx, ty - 1, x, y, pixels, stride, what, whatStride, wide, high);
                }

                if (DetailOf(ground, tx, ty) is not { } decal) continue;
                bool mirrored = (Hash.Bits(tx, ty, 0xDEC3) & 1) != 0;
                int dx = x + Hash.Below(tx, ty, 0xDEC4, TS), dy = y + Hash.Below(tx, ty, 0xDEC5, TS);
                for (int j = 0; j < decal.Height; j++)
                {
                    for (int i = 0; i < decal.Width; i++)
                    {
                        uint colour = decal.Pixels[j * decal.Width + (mirrored ? decal.Width - 1 - i : i)];
                        int px = dx + i, py = dy + j;
                        if (colour == 0 || (uint)px >= (uint)wide || (uint)py >= (uint)high) continue;
                        if (what[py * whatStride + px] == ground) pixels[py * stride + px] = colour; // plain ground of its own kind only
                    }
                }
            }
        }
    }

    /// <summary>
    /// The small detail a tile of a kind of ground carries, or nothing. How many tiles carry one drifts over a
    /// few tiles, thick here and bare there. Two tiles side by side never carry the same one: a tile chooses
    /// from the half of the list that goes with its place, as the squares of a chessboard go. A ground open to the
    /// sky carries what the ground it is the open-air kind of would (TerrainLooks.Material).
    /// </summary>
    public static Decal? DetailOf(ushort ground, int tx, int ty)
    {
        ground = TerrainLooks.Material(ground);
        GroundLook look = TerrainLooks.Ground(ground);
        if (look.Decals.Length == 0) return null;
        int density = Noise.Lattice(tx, ty, 2, 0xDECA + ground);
        if (Hash.Below(tx, ty, 0xDEC1, 128_000) >= look.DecalTiles * density) return null;
        int half = (tx + ty) & 1, choices = (look.Decals.Length + 1 - half) / 2;
        return choices == 0 ? null : look.Decals[Hash.Below(tx, ty, 0xDEC2, choices) * 2 + half];
    }
}
