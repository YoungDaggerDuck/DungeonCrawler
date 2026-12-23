// A part of a figure (FigureArt.cs): rows of colour keys and where they lie on the frame a figure is laid out in, 16 wide and 24 tall, the middle of its feet at (8, 22).

namespace Game.Art;

readonly record struct FigurePart(int X, int Y, string[] Rows);
