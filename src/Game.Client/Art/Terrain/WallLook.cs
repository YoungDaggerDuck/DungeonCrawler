// What a kind of wall looks like, as data: the tones of its front face, the tones of the stones its top
// shows, and the rubble it leaves on the floor at its foot. The shapes are the same for every kind (the lumps
// of a face, the stones of a top), so that where two kinds meet their stones can lie among each other.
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

    /// <summary>For rock of stones: the edge of a top, where it catches the light. The face's brightest tone if it is not said.</summary>
    public Rgba? Lip { get; init; }

    /// <summary>The rubble at a wall's foot, painted onto the ground beside it.</summary>
    public required Rgba Rubble { get; init; }

    /// <summary>For rock of stones whose joints have in stretches grown shut with the pale stone that dripping water leaves (rimstone, decision 0180): that stone's tones, dark to light.</summary>
    public Rgba[]? Filled { get; init; }

    /// <summary>For a wall that is built and not rock (decision 0111): how it is painted instead.</summary>
    public BuiltLook? Built { get; init; }

    /// <summary>For basalt that stands in columns (decision 0172): how it is painted instead.</summary>
    public ColumnLook? Columns { get; init; }

    /// <summary>For rock that is painted as one rock, from its top down its front (decision 0180): what it is like. And for slate: its stack of plates.</summary>
    public RockSheet? Rock { get; init; }
    public SlateLook? Slate { get; init; }

    /// <summary>For natural rock of blocks or of stones (decision 0190): what it is made of, as light finds it. The tones above are of the rock as one sees it in plain light: for a map, for the rubble it leaves, for what lies beside it.</summary>
    public StuffLook? Stuff { get; init; }

    /// <summary>What the edge of its top is made of, where that is not the rock itself: turf.</summary>
    public StuffLook? TopStuff { get; init; }

    /// <summary>For rock that is one mass and has broken (decision 0190: stone, and dirt): how its front is built.</summary>
    public MassLook? Mass { get; init; }

    /// <summary>True for rock whose stones may lie among the next rock's (decision 0022): not what is built, nor columns, nor rock that is painted as one, nor rock that is one mass.</summary>
    public bool OfStones => Built == null && Columns == null && Rock == null && Slate == null && Mass == null;

    /// <summary>True for natural rock, whose front goes up Look.FrontRise over its tile and stands in the ground (decision 0190): all but what is built.</summary>
    public bool Natural => Built == null;
}
