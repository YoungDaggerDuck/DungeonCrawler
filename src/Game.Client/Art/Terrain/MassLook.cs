// What rock is like that is one mass and has broken (decision 0190): stone, and dirt. The caves' own two, which the owner had drawn anew on 28 December 2026: "some of our walls still look a bit flat ... especially the rocks and dirt"; stone "2", dirt "2", and then both softer ("Perfect!").
// TerrainPainter.Mass.cs carves it. The other rocks are made of stones that lie among each other (TerrainPainter.Faces.cs), as they always were.
//
// A front is blocks side by side, each with a side turned one way, a broad face, and a side turned the other; some are broken across, and what is below the break stands out as a ledge. Lengths are in art pixels; a share is of blocks, from 0 to 1. What it is made of is its StuffLook.

namespace Game.Art.Terrain;

public sealed record MassLook
{
    /// <summary>How broad a block is, how much that varies, and how crooked its sides are.</summary>
    public required float Pitch { get; init; }
    public required float Stray { get; init; }
    public required float Crooked { get; init; }

    /// <summary>How far a block stands out, and how broad the sides of it are that turn away: from, to.</summary>
    public required (float From, float To) Out { get; init; }
    public required (float From, float To) Side { get; init; }

    /// <summary>How broad a groove is, and the share of them that are no more than a line where two sides meet.</summary>
    public required float Cleft { get; init; }
    public required float Closed { get; init; }

    /// <summary>How much a face is turned to either side of an edge down it.</summary>
    public required float Ridge { get; init; }

    /// <summary>The share of blocks that are broken across, how far what is below stands out, and how many of those hang over instead.</summary>
    public required float Cracks { get; init; }
    public required float Ledge { get; init; }
    public required float Hangs { get; init; }

    /// <summary>How much of a block's top is seen over its edge; how uneven the tops are, block by block; and how crumbled the brim is.</summary>
    public required float Cap { get; init; }
    public required float Tall { get; init; }
    public float Brim { get; init; }

    /// <summary>How much deeper or less deep one block goes into the ground than the next.</summary>
    public required float Foot { get; init; }

    /// <summary>The share of places before it where a stone sits half sunk in the ground, and how large those are.</summary>
    public required float Sunk { get; init; }
    public required float Large { get; init; }

    /// <summary>The share of places in its front where a stone sticks (dirt).</summary>
    public float Sticks { get; init; }

    /// <summary>The caves' stone, and their dirt.</summary>
    public static readonly MassLook Stone = new()
    {
        Pitch = 13.5f, Stray = 0.27f, Crooked = 0.8f, Out = (2.8f, 5.0f), Side = (2.2f, 4.4f), Cleft = 1.6f, Closed = 0.22f, Ridge = 0.16f, Cracks = 0.5f, Ledge = 1.5f, Hangs = 0.1f,
        Cap = 2.2f, Tall = 2.6f, Foot = 2.4f, Sunk = 0.476f, Large = 1.35f,
    };

    /// <summary>The rock of Mossdeep, broad and calm under its moss; the dark rock of the ash land, sharp and broken; the coast's, worn round; and what turf grows on: earth with stones in it, and blocks.</summary>
    public static readonly MassLook Mossy = Stone with
    {
        Pitch = 15, Crooked = 1.2f, Out = (2.8f, 4.6f), Side = (3.0f, 4.8f), Cleft = 1.4f, Closed = 0.35f, Ridge = 0.12f, Cracks = 0.35f, Cap = 1.6f, Tall = 2.4f, Brim = 0.5f,
    };

    public static readonly MassLook Dark = Stone with
    {
        Pitch = 13, Stray = 0.34f, Crooked = 1.6f, Out = (2.6f, 5.4f), Closed = 0.2f, Ridge = 0.28f, Cracks = 0.8f, Ledge = 2.0f, Hangs = 0.12f, Cap = 1.4f, Tall = 3.0f, Brim = 0.2f, Foot = 2.6f, Sunk = 0.56f, Large = 1.4f,
    };

    public static readonly MassLook Coast = Stone with
    {
        Pitch = 16, Crooked = 1.2f, Out = (2.8f, 4.6f), Side = (3.2f, 5.2f), Cleft = 1.3f, Closed = 0.35f, Ridge = 0.12f, Cracks = 0.45f, Ledge = 1.7f, Cap = 1.6f, Tall = 2.8f, Brim = 0.6f, Foot = 2.6f, Large = 1.5f,
    };

    public static readonly MassLook TurfBlocks = Stone with
    {
        Pitch = 14, Crooked = 1.2f, Out = (2.8f, 4.6f), Side = (2.8f, 4.8f), Cleft = 1.5f, Closed = 0.3f, Ridge = 0.14f, Cap = 1.6f, Tall = 2.4f, Brim = 0.5f, Foot = 2.5f,
    };

    /// <summary>Ice in great clear blocks (milestone 30): broad faces that turn hard at their edges, hardly any grooves.</summary>
    public static readonly MassLook Ice = Stone with
    {
        Pitch = 15, Stray = 0.34f, Crooked = 0.5f, Out = (2.4f, 5.2f), Side = (2.6f, 5.4f), Cleft = 0.9f, Closed = 0.75f, Ridge = 0.42f, Cracks = 0.45f, Ledge = 1.4f, Hangs = 0.05f, Cap = 1.8f, Tall = 2.8f, Foot = 2.2f, Sunk = 0.3f, Large = 1.2f,
    };

    public static readonly MassLook Dirt = new()
    {
        Pitch = 14.5f, Stray = 0.33f, Crooked = 1.7f, Out = (2.0f, 3.0f), Side = (3.0f, 4.6f), Cleft = 0.8f, Closed = 1.0f, Ridge = 0, Cracks = 0.85f, Ledge = 1.3f, Hangs = 0.15f,
        Cap = 1.4f, Tall = 1.8f, Brim = 0.9f, Foot = 2.2f, Sunk = 0.392f, Large = 1.4f, Sticks = 0.16f,
    };

    public static readonly MassLook TurfEarth = Dirt with { Sticks = 0.30f };
}
