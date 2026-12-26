// A small thing painted into a drawn tile, flat as the grass's own marks (decision 0096, the owner, 19 December 2026: "a
// few rare built in pebbles, flowers, etc. scattered for a little more variance - but as part of the grass tile not on
// it"): a trio of daisies, a sprout with a pink bud, two flat pebbles. Nothing stands, nothing casts, nothing is taken
// away. TileLook.Details holds them and paints them (TileLook.Details.cs); the grass's are in TerrainLooks.

using Engine.Graphics;

namespace Game.Art.Terrain;

public sealed record TileDetail
{
    /// <summary>Its name, for tests and the art lab.</summary>
    public required string Name { get; init; }

    /// <summary>Its pixels, row by row: a letter of Colours, or '.' for the tile showing through.</summary>
    public required string[] Rows { get; init; }

    /// <summary>The colour of each letter.</summary>
    public required IReadOnlyDictionary<char, Rgba> Colours { get; init; }

    /// <summary>True for what grows (a flower, a sprout): the grass's bright blade tips cross its lowest row here and there, so it sits in the grass. A pebble lies whole.</summary>
    public bool Grows { get; init; }

    public int Width => Rows[0].Length;
    public int Height => Rows.Length;
}
