// What a kind of ground looks like, as data: its tones, how grainy and patchy it is, and the small drawn
// details scattered over it. TerrainLooks.cs is the table; TerrainPainter.Ground.cs paints from it.
//
// A ground with a Tile (decision 0088) is a tile repeated, in a few designs with slight variance. One with none is not
// painted tile by tile: every pixel takes its tone from its place in the world, so texture runs across tile borders with
// no seam and no repeat (docs/decisions/0013-terrain-from-the-world.md).

using Engine.Graphics;

namespace Game.Art.Terrain;

public sealed record GroundLook
{
    /// <summary>
    /// Its four tones from dark to light, each about a twelfth brighter than the last. The ground's body is
    /// the third, and the body of the darker patches that drift across it the second; the grain is single
    /// pixels a tone either side of the body.
    /// </summary>
    public required Rgba[] Tones { get; init; }

    /// <summary>For still water in rimstone, which lies in a floor of this look (decision 0182): how it is painted over it. Null for any other ground.</summary>
    public PanLook? Pans { get; init; }

    /// <summary>For sand blown over the floor of its own rock: that floor, a ground of whole plates, which comes out of it a plate at a time (TerrainPainter.Blown.cs, decision 0185). None for any other ground.</summary>
    public ushort Over { get; init; }

    /// <summary>The tone of its rim where it lies over a lower-ranking ground, and of ground at the edge of a wall's shadow.</summary>
    public required Rgba Edge { get; init; }

    /// <summary>
    /// Ground in the shadow of a wall, and ground at a wall's very foot, which is darker still. Each turns
    /// towards plum as it darkens, as shade does (engine guide §6), and neither is near black.
    /// </summary>
    public required Rgba Shadow { get; init; }
    public required Rgba DeepShadow { get; init; }

    /// <summary>What becomes of its colour before a front of natural rock (decision 0190, TerrainPainter.Foot.cs): which way its hue leans in that shade, by channel, and how deep the shade is, 1 for as deep as it is on stone and earth. A pale polished floor has a light one, of the hue its own shadow has.</summary>
    public (float R, float G, float B, float Deep) Foot { get; init; } = (1, 1, 1, 1);

    /// <summary>How much of each of its colours is left where rock keeps the sun off it (TerrainPainter.Foot.cs): cool on grass and earth; on sand warm, the shade everything has that stands on it (ObjectArt.SandShade).</summary>
    public (float R, float G, float B) Sunless { get; init; } = (0.54f, 0.60f, 0.72f);

    /// <summary>For grass: four tones of its blades, dark to light, some of which stand up over the foot of a wall behind it (decision 0190, TerrainPainter.Cover.cs).</summary>
    public Rgba[]? Skirt { get; init; }

    /// <summary>Pixels in a thousand that are a tone lighter than the body, and as many again that are a tone darker.</summary>
    public int Grain { get; init; } = 165;

    /// <summary>How much of the ground is patch, from 0 (none) to 255 (all), and how large patches are (2^shift pixels).</summary>
    public int Patches { get; init; } = 96;
    public int PatchShift { get; init; } = 4;

    /// <summary>
    /// Long soft swaths a tone lighter and a tone darker than the body, laid over the patches: how much of the ground
    /// is swath, from 0 (none) to 255, and how large they are (2^shift pixels down, twice that across). Grass out of doors
    /// has them, where it grows longer or lies in the lee; most grounds none.
    /// </summary>
    public int Swaths { get; init; }
    public int SwathShift { get; init; } = 6;

    /// <summary>
    /// Blades in a thousand pairs of pixels down: a stroke two pixels high, its tip a tone lighter and its foot a tone
    /// darker, as grass stands. Grass has them; most grounds none.
    /// </summary>
    public int Blades { get; init; }

    // ---- Grass, as the owner drew it (decision 0079). Each is off unless a look says otherwise, so no other ground moves. ----

    /// <summary>
    /// Small dark patches a tone under the body, a few pixels across: how much of the ground is blotch, from 0 (none)
    /// to about 255. They are what makes grass mottled where the swaths make it roll.
    /// </summary>
    public int Blotches { get; init; }

    /// <summary>
    /// The lie of the land: broad drifts a tone lighter and hollows a tone darker, some five tiles across, over the
    /// swaths. So much of the field's low end and of its high end, of 255, is hollow and drift. 0 for none.
    /// </summary>
    public int Lie { get; init; }

    /// <summary>
    /// The ground as a tile repeated, in a few designs with slight variance (decision 0088): when there is one, every
    /// pixel of the body is the tile's, and the grain, patches, swaths, lie, blotches, clover, blades and bare earth are
    /// not drawn. Its rim, shadow and edge of blades where it meets another ground are drawn as before.
    /// </summary>
    public TileLook? Tile { get; init; }

    /// <summary>Clover: leaves of three leaflets that grow in drifts, a few tiles across, with bare grass between. Nothing for none.</summary>
    public CloverLook? Clover { get; init; }

    /// <summary>
    /// True if the ground ends in blades where it lies over a lower-ranking ground: its edge is toothed, in clumps two
    /// pixels wide that reach out up to three, their tips lit towards the upper left and in shade away from it. Only
    /// grass does: an edge of rock is never roughened (decision 0022), and this touches no wall.
    /// </summary>
    public bool Fringe { get; init; }

    /// <summary>
    /// Bare earth showing through, in patches a tile or two across: how many of the places a patch may lie hold one,
    /// from 0 (none) to 1,024 (all; about a seventh of the ground is then earth), the earth's four tones from dark to
    /// light, and the tone of earth in the shade of the blades at its edge. Where a
    /// ground meets another of its own material with another Bare (grass and grass under the sky), the two run into
    /// each other over half a tile, so no tile's edge shows.
    /// </summary>
    public int Bare { get; init; }
    public Rgba[] BareTones { get; init; } = [];
    public Rgba BareEdge { get; init; }

    /// <summary>
    /// The caves' plain grounds (decision 0174): a sheet drawn in a hand of its own, patches of the same a shade darker and paler and of what else belongs in it, and a curved edge where it meets another of them. When there is one, the body is it alone;
    /// the rim and the shadow of a wall are drawn as before.
    /// </summary>
    public PlainLook? Plain { get; init; }

    /// <summary>For water, its tones by how far out from its bank a pixel lies (TerrainPainter.Water.cs); else nothing.</summary>
    public WaterLook? Water { get; init; }

    /// <summary>Small drawn details, and how many tiles in a thousand carry one.</summary>
    public Decal[] Decals { get; init; } = [];
    public int DecalTiles { get; init; } = 140;
}

/// <summary>A small drawn detail on the ground: rows of letters in the tones of the ground it lies on.</summary>
public sealed record Decal(string Name, string[] Rows, Pal Palette)
{
    public int Width { get; } = Rows.Max(r => r.Length);
    public int Height => Rows.Length;

    /// <summary>Its pixels, row by row, packed as a canvas holds them. 0 is empty.</summary>
    public uint[] Pixels { get; } = Pack(Rows, Palette);

    static uint[] Pack(string[] rows, Pal palette)
    {
        int width = rows.Max(r => r.Length);
        var pixels = new uint[width * rows.Length];
        for (int j = 0; j < rows.Length; j++)
            for (int i = 0; i < rows[j].Length; i++)
                if (rows[j][i] is not ('.' or ' ')) pixels[j * width + i] = palette[rows[j][i]].Packed;
        return pixels;
    }
}
