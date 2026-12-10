// What both painters can do: PixelCanvas paints into a picture in memory, Renderer2D onto the screen. One
// piece of drawing code can therefore do either (engine guide §5.2).
//
// Coordinates are in the painter's own space, put through its transform. A pixel is painted when its centre
// is inside the shape. Scaling a picture samples the nearest pixel unless Smooth is set.

namespace Engine.Graphics;

public interface IPainter
{
    /// <summary>Keeps the transform, the clip, Alpha, Blend and Smooth, to be given back by Restore.</summary>
    void Save();

    void Restore();

    void Translate(double x, double y);

    void Scale(double x, double y);

    void Rotate(double radians);

    /// <summary>Narrows the clip to this rectangle. Under a turn, to the box round it.</summary>
    void ClipRect(double x, double y, double w, double h);

    /// <summary>Opacity from 0 to 1, multiplied into everything drawn.</summary>
    double Alpha { get; set; }

    BlendMode Blend { get; set; }

    /// <summary>Blend neighbouring pixels when a picture is scaled, instead of taking the nearest.</summary>
    bool Smooth { get; set; }

    void FillRect(double x, double y, double w, double h, Rgba colour);

    /// <summary>Makes the rectangle fully clear, whatever the blend.</summary>
    void ClearRect(double x, double y, double w, double h);

    /// <summary>A disc with a hard edge.</summary>
    void FillCircle(double cx, double cy, double radius, Rgba colour);

    /// <summary>The whole picture, its top-left corner at (x, y).</summary>
    void DrawImage(PixelCanvas image, double x, double y);

    /// <summary>The whole picture into a rectangle.</summary>
    void DrawImage(PixelCanvas image, double x, double y, double w, double h);

    /// <summary>A part of the picture into a rectangle.</summary>
    void DrawImage(PixelCanvas image, double sx, double sy, double sw, double sh, double dx, double dy, double dw, double dh);
}
