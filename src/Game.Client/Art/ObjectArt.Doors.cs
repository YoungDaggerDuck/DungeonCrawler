// Doors (decision 0117), drawn in tools/mockups/look_doors.py and written out by export_doors.py into ObjectArt.Doors.g.cs: a
// farmhouse's braced planks, palm wood in louvres, blossom wood round paper, a cabin's planks with a window, and a castle's oak
// bound in iron under an arch. A door is as high as a wall, and its picture is chosen by what is round it (DoorShape) and by
// whether it is open. A shut one's paper or glass is its glow picture, lit only by what is behind it (Picture.Through).
//
// The order of a door's pictures: shut and alone, its left half, its right; the same three open; end on, end on and open to the
// east, and to the west; the sill that lies in an open doorway, for the first three; and its icon.

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ObjectArt
{
    /// <summary>True for a kind whose picture is chosen by what is round it: a door (DoorShape).</summary>
    public static bool IsDoor(ushort kind) => Tiles.IsDoor(kind);

    static DoorDrawing DrawingOf(ushort kind) => kind switch
    {
        Tiles.OakDoor or Tiles.OakDoorOpen => OakDrawing(),
        Tiles.PalmDoor or Tiles.PalmDoorOpen => PalmDrawing(),
        Tiles.CherryDoor or Tiles.CherryDoorOpen => CherryDrawing(),
        Tiles.PineDoor or Tiles.PineDoorOpen => PineDrawing(),
        Tiles.CastleDoor or Tiles.CastleDoorOpen => CastleDrawing(),
        _ => throw new ArgumentException($"The tile '{Tiles.Of(kind).Name}' is no door."),
    };

    static Picture DoorPicture(ushort kind, int number)
    {
        DoorDrawing drawing = DrawingOf(kind);
        DoorShape shape = DoorShape.Of(number);
        bool open = !Tiles.IsShut[kind];
        if (shape.EndOn)
        {
            PixelCanvas end = Sprites.Sprite(drawing.Pictures[!open ? 6 : shape.West ? 8 : 7], drawing.Tones);
            // Open, all of it stands against the wall to the north, three pixels into its tile, and is walked past to the south.
            return new Picture(end, 16, end.Height) { Back = open ? 13 : 0 };
        }
        string[] rows = drawing.Pictures[shape.Half + (open ? 3 : 0)];
        PixelCanvas colour = Sprites.Sprite(rows, drawing.Tones);
        PixelCanvas? through = null;
        for (int y = 0; y < rows.Length; y++)
            for (int x = 0; x < rows[y].Length; x++)
                if (drawing.Through.Contains(rows[y][x])) (through ??= new PixelCanvas(colour.Width, colour.Height)).SetPixel(x, y, colour.GetPixel(x, y));
        return new Picture(colour, 10, colour.Height, through)
        {
            Through = through != null, LitAt = 1.3, LitAcross = shape.Half switch { 1 => 1, 2 => 0, _ => 0.5 },
            Ground = open ? Sprites.Sprite(drawing.Pictures[9 + shape.Half], drawing.Tones) : null,
        };
    }

    /// <summary>A door's leaf in its frame, for a slot.</summary>
    internal static PixelCanvas DoorIcon(ushort kind) => Sprites.Sprite(DrawingOf(kind).Pictures[12], DrawingOf(kind).Tones);
}
