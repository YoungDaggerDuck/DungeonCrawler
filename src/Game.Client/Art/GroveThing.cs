// One thing that stands in the Blushgrove, as GroveDrawings.g.cs holds them (ObjectArt.Grove.cs paints them).

namespace Game.Art;

/// <summary>A thing of the Blushgrove: its picture, how far north of its tile's south edge its base line is, and whether it throws a shadow (within the house the floor has the shade of all that stands there in it).</summary>
public sealed record GroveThing(Drawing Drawing, int Back, bool Casts);
