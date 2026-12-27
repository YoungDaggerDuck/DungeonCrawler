// How a thing that lies in the sand of the shore is written out (decision 0168; FindDrawings.g.cs, by tools/mockups/export_finds.py): what is seen of it with the sand that lies before it, the sand behind it, and its shade, which lies on the sand before it too; all three with one corner. ObjectArt.Finds.cs makes pictures of them.

namespace Game.Art;

/// <summary>`Itself` with its foot; `Behind` the sand at its back, or nothing; `Shade` rows of its shade, '#' where it lies, or nothing.</summary>
public sealed record FindDrawing(Drawing Itself, Drawing? Behind, string[]? Shade);
