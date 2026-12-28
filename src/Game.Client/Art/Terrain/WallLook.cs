// What a kind of wall looks like, as data: the tones of its front face, the tones of the stones its top
// shows, the rubble it leaves on the floor at its foot, and what its front is built of (decision 0190).
// TerrainLooks.cs is the table; TerrainPainter.Walls.cs paints from it.

using Engine.Graphics;

namespace Game.Art.Terrain;

public sealed record WallLook
{
    // The front face, from its cracks to its glints.
    public required Rgba Crack { get; init; }
    public required Rgba Shade { get; init; }
    public required Rgba Mid { get; init; }
    public required Rgba Light { get; init; }
    public required Rgba Glint { get; init; }

    /// <summary>
    /// The stones a wall's top shows: the darker tone, and the light one. For rock of stones the light one is well lighter than the face, or nobody can tell what is a wall's top and what its front (the owner, 28 December 2026: "still a
    /// little difficult to tell top of wall apart from side"), and yet no lighter than the darkest tone of the floor. (Decision 0188.)
    /// </summary>
    public required Rgba RimDark { get; init; }
    public required Rgba RimLight { get; init; }

    /// <summary>The rubble at a wall's foot, painted onto the ground beside it.</summary>
    public required Rgba Rubble { get; init; }

    /// <summary>For a wall that is built and not rock (decision 0111): how it is painted instead.</summary>
    public BuiltLook? Built { get; init; }

    /// <summary>For basalt that stands in columns (decision 0172): how it is painted instead.</summary>
    public ColumnLook? Columns { get; init; }

    /// <summary>For rock that is painted as one rock, from its top down its front (decision 0180): what it is like. And for slate: its stack of plates.</summary>
    public RockSheet? Rock { get; init; }
    public SlateLook? Slate { get; init; }

    /// <summary>For natural rock of blocks or of stones (decision 0190): what it is made of, as light finds it. The tones above are of the rock as one sees it in plain light: for a map, for the rubble it leaves, for what lies beside it.</summary>
    public StuffLook? Stuff { get; init; }

    /// <summary>For rock that is one mass and has broken (decision 0190: stone, and dirt): how its front is built.</summary>
    public MassLook? Mass { get; init; }

    /// <summary>For rock that dripping water has left (rimstone), and for rock that is boulders in rows: how its front is built.</summary>
    public DripLook? Drips { get; init; }
    public CobbleLook? Cobbles { get; init; }

    /// <summary>What grows on it or lies on it: moss, ash, turf.</summary>
    public CoverLook? Cover { get; init; }

    /// <summary>What its front is carved from (TerrainPainter.Carving.cs), or null for rock that is painted otherwise. Walls side by side whose rock is carved from one look have one front.</summary>
    public object? Carved => Mass ?? Drips ?? (object?)Cobbles;

    /// <summary>True for natural rock, whose front goes up Look.FrontRise over its tile and stands in the ground (decision 0190): all but what is built.</summary>
    public bool Natural => Built == null;
}
