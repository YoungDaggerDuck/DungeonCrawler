// A 2D transform, as a canvas keeps it: x' = A·x + C·y + E and y' = B·x + D·y + F.
// Both painters (PixelCanvas and Renderer2D) put every corner through one of these on the CPU.

namespace Engine.Graphics;

public readonly record struct Affine(double A, double B, double C, double D, double E, double F)
{
    public static readonly Affine Identity = new(1, 0, 0, 1, 0, 0);

    /// <summary>True when there is no turn or shear, so a rectangle stays a rectangle with level sides.</summary>
    public bool IsAxisAligned => B == 0 && C == 0;

    public Affine Translate(double x, double y) => new(A, B, C, D, E + A * x + C * y, F + B * x + D * y);

    public Affine Scale(double sx, double sy) => new(A * sx, B * sx, C * sy, D * sy, E, F);

    public Affine Rotate(double radians)
    {
        double cos = StableMath.Cos(radians), sin = StableMath.Sin(radians);
        return new(A * cos + C * sin, B * cos + D * sin, C * cos - A * sin, D * cos - B * sin, E, F);
    }

    public double ApplyX(double x, double y) => A * x + C * y + E;

    public double ApplyY(double x, double y) => B * x + D * y + F;

    /// <summary>How much lengths grow: 1 for no scaling. Exact for a uniform scale.</summary>
    public double ScaleFactor => Math.Sqrt(Math.Abs(A * D - B * C));

    /// <summary>
    /// The box of pixels whose centres a transformed rectangle can cover: from (x0, y0) up to but not
    /// including (x1, y1). A centre at p + 0.5 is inside [min, max) when ceil(min − 0.5) <= p < ceil(max − 0.5).
    /// </summary>
    public void PixelBounds(double x, double y, double w, double h, out int x0, out int y0, out int x1, out int y1)
    {
        double ax = ApplyX(x, y), ay = ApplyY(x, y);
        double bx = ApplyX(x + w, y), by = ApplyY(x + w, y);
        double cx = ApplyX(x, y + h), cy = ApplyY(x, y + h);
        double dx = ApplyX(x + w, y + h), dy = ApplyY(x + w, y + h);
        double minX = Math.Min(Math.Min(ax, bx), Math.Min(cx, dx)), maxX = Math.Max(Math.Max(ax, bx), Math.Max(cx, dx));
        double minY = Math.Min(Math.Min(ay, by), Math.Min(cy, dy)), maxY = Math.Max(Math.Max(ay, by), Math.Max(cy, dy));
        x0 = (int)Math.Ceiling(minX - 0.5);
        x1 = (int)Math.Ceiling(maxX - 0.5);
        y0 = (int)Math.Ceiling(minY - 0.5);
        y1 = (int)Math.Ceiling(maxY - 0.5);
    }

    public Affine Inverse()
    {
        double det = A * D - B * C;
        if (det == 0) return Identity;
        double a = D / det, b = -B / det, c = -C / det, d = A / det;
        return new(a, b, c, d, -(a * E + c * F), -(b * E + d * F));
    }
}
