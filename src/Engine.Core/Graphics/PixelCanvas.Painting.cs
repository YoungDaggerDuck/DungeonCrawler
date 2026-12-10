// PixelCanvas as a painter (IPainter). The hub is PixelCanvas.cs.
//
// A pixel is painted when its centre is inside the shape, which is the GPU's own rule, so the same calls give
// the same pixels on a canvas and on the screen. The arithmetic of colour is in whole numbers (Blending.cs).
// Places are doubles put through the transform; with whole-number places and scales they land exactly.

namespace Engine.Graphics;

public sealed partial class PixelCanvas
{
    struct State
    {
        public Affine M;
        public int ClipX0, ClipY0, ClipX1, ClipY1; // the clip, in pixels: from 0 up to but not including 1
        public uint Alpha;                          // 0 to 255
        public BlendMode Blend;
        public bool Smooth;
    }

    State state = new() { M = Affine.Identity, Alpha = 255 };
    readonly Stack<State> saved = new();

    /// <summary>Puts the painter state back to how a new canvas has it: no transform, no clip, opaque, SourceOver.</summary>
    public void ResetState()
    {
        saved.Clear();
        state = new State { M = Affine.Identity, Alpha = 255, ClipX1 = Width, ClipY1 = Height };
    }

    public void Save() => saved.Push(state);

    public void Restore()
    {
        if (saved.Count > 0) state = saved.Pop();
    }

    public void Translate(double x, double y) => state.M = state.M.Translate(x, y);

    public void Scale(double x, double y) => state.M = state.M.Scale(x, y);

    public void Rotate(double radians) => state.M = state.M.Rotate(radians);

    public double Alpha
    {
        get => state.Alpha / 255.0;
        set => state.Alpha = (uint)Num.Clamp(Num.RoundToInt(value * 255), 0, 255);
    }

    public BlendMode Blend
    {
        get => state.Blend;
        set => state.Blend = value;
    }

    public bool Smooth
    {
        get => state.Smooth;
        set => state.Smooth = value;
    }

    public void ClipRect(double x, double y, double w, double h)
    {
        Bounds(x, y, w, h, out int x0, out int y0, out int x1, out int y1);
        state.ClipX0 = Math.Max(state.ClipX0, x0);
        state.ClipY0 = Math.Max(state.ClipY0, y0);
        state.ClipX1 = Math.Min(state.ClipX1, x1);
        state.ClipY1 = Math.Min(state.ClipY1, y1);
    }

    public void FillRect(double x, double y, double w, double h, Rgba colour) =>
        Paint(null, colour.Packed, 0, 0, 1, 1, x, y, w, h, clear: false);

    public void ClearRect(double x, double y, double w, double h) =>
        Paint(null, 0, 0, 0, 1, 1, x, y, w, h, clear: true);

    public void DrawImage(PixelCanvas image, double x, double y) =>
        Paint(image, 0, 0, 0, image.Width, image.Height, x, y, image.Width, image.Height, clear: false);

    public void DrawImage(PixelCanvas image, double x, double y, double w, double h) =>
        Paint(image, 0, 0, 0, image.Width, image.Height, x, y, w, h, clear: false);

    public void DrawImage(PixelCanvas image, double sx, double sy, double sw, double sh, double dx, double dy, double dw, double dh) =>
        Paint(image, 0, sx, sy, sw, sh, dx, dy, dw, dh, clear: false);

    public void FillCircle(double cx, double cy, double radius, Rgba colour)
    {
        if (radius <= 0) return;
        double px = state.M.ApplyX(cx, cy), py = state.M.ApplyY(cx, cy);
        double r = radius * state.M.ScaleFactor, rr = r * r;
        int x0 = Math.Max(state.ClipX0, (int)Math.Floor(px - r)), x1 = Math.Min(state.ClipX1, (int)Math.Ceiling(px + r));
        int y0 = Math.Max(state.ClipY0, (int)Math.Floor(py - r)), y1 = Math.Min(state.ClipY1, (int)Math.Ceiling(py + r));
        if (x0 >= x1 || y0 >= y1) return;

        uint s = WithAlpha(colour.Packed);
        for (int y = y0; y < y1; y++)
        {
            double dy = y + 0.5 - py;
            for (int x = x0; x < x1; x++)
            {
                double dx = x + 0.5 - px;
                if (dx * dx + dy * dy > rr) continue;
                ref uint d = ref pixels[y * Width + x];
                d = Blending.Blend(state.Blend, s, d);
            }
        }
        Version++;
    }

    uint WithAlpha(uint packed) => state.Alpha == 255 ? packed : Blending.Scale(packed, state.Alpha);

    void Bounds(double x, double y, double w, double h, out int x0, out int y0, out int x1, out int y1) =>
        state.M.PixelBounds(x, y, w, h, out x0, out y0, out x1, out y1);

    // Everything rectangular goes through here: a flat colour (source null) or a part of a picture, into a
    // rectangle, under the transform, the clip, the alpha and the blend.
    void Paint(PixelCanvas? source, uint colour, double sx, double sy, double sw, double sh,
        double dx, double dy, double dw, double dh, bool clear)
    {
        if (dw == 0 || dh == 0 || (source != null && (sw <= 0 || sh <= 0))) return;
        if (ReferenceEquals(source, this)) source = Clone();

        Bounds(dx, dy, dw, dh, out int x0, out int y0, out int x1, out int y1);
        x0 = Math.Max(x0, state.ClipX0);
        y0 = Math.Max(y0, state.ClipY0);
        x1 = Math.Min(x1, state.ClipX1);
        y1 = Math.Min(y1, state.ClipY1);
        if (x0 >= x1 || y0 >= y1) return;

        Affine m = state.M;
        BlendMode blend = clear ? BlendMode.Copy : state.Blend;
        uint flat = clear ? 0 : WithAlpha(colour);
        bool level = m.IsAxisAligned;
        Affine inverse = level ? Affine.Identity : m.Inverse();

        // Where the rectangle's first corner lands, and how far it reaches, when the sides are level.
        double left = m.A * dx + m.E, top = m.D * dy + m.F;
        double across = m.A * dw, down = m.D * dh;

        // The quick path: a picture copied pixel for pixel onto whole-number places.
        if (source != null && level && !state.Smooth && across == sw && down == sh &&
            left == Math.Floor(left) && top == Math.Floor(top) && sx == Math.Floor(sx) && sy == Math.Floor(sy))
        {
            int offX = (int)sx - (int)left, offY = (int)sy - (int)top;
            for (int y = y0; y < y1; y++)
            {
                int v = y + offY;
                if ((uint)v >= (uint)source.Height) continue;
                for (int x = x0; x < x1; x++)
                {
                    int u = x + offX;
                    if ((uint)u >= (uint)source.Width) continue;
                    uint s = source.pixels[v * source.Width + u];
                    if (state.Alpha != 255) s = Blending.Scale(s, state.Alpha);
                    ref uint d = ref pixels[y * Width + x];
                    d = Blending.Blend(blend, s, d);
                }
            }
            Version++;
            return;
        }

        int srcX0 = 0, srcY0 = 0, srcX1 = 0, srcY1 = 0;
        if (source != null)
        {
            // The part's own edges: samples are held inside them, as the border round an atlas entry does.
            srcX0 = Math.Max(0, (int)Math.Floor(sx));
            srcY0 = Math.Max(0, (int)Math.Floor(sy));
            srcX1 = Math.Min(source.Width, (int)Math.Ceiling(sx + sw)) - 1;
            srcY1 = Math.Min(source.Height, (int)Math.Ceiling(sy + sh)) - 1;
            if (srcX1 < srcX0 || srcY1 < srcY0) return;
        }

        for (int y = y0; y < y1; y++)
        {
            for (int x = x0; x < x1; x++)
            {
                double tx, ty;
                if (level)
                {
                    tx = (x + 0.5 - left) / across;
                    ty = (y + 0.5 - top) / down;
                }
                else
                {
                    double ux = inverse.ApplyX(x + 0.5, y + 0.5), uy = inverse.ApplyY(x + 0.5, y + 0.5);
                    tx = (ux - dx) / dw;
                    ty = (uy - dy) / dh;
                    if (tx < 0 || tx >= 1 || ty < 0 || ty >= 1) continue;
                }

                uint s = flat;
                if (source != null)
                {
                    double u = sx + tx * sw, v = sy + ty * sh;
                    if (state.Smooth)
                    {
                        double fu = u - 0.5, fv = v - 0.5;
                        int u0 = (int)Math.Floor(fu), v0 = (int)Math.Floor(fv);
                        uint fx = (uint)((fu - u0) * 256), fy = (uint)((fv - v0) * 256);
                        int ua = Math.Clamp(u0, srcX0, srcX1), ub = Math.Clamp(u0 + 1, srcX0, srcX1);
                        int va = Math.Clamp(v0, srcY0, srcY1), vb = Math.Clamp(v0 + 1, srcY0, srcY1);
                        s = Blending.Bilinear(
                            source.pixels[va * source.Width + ua], source.pixels[va * source.Width + ub],
                            source.pixels[vb * source.Width + ua], source.pixels[vb * source.Width + ub], fx, fy);
                    }
                    else
                    {
                        int ui = Math.Clamp((int)Math.Floor(u), srcX0, srcX1), vi = Math.Clamp((int)Math.Floor(v), srcY0, srcY1);
                        s = source.pixels[vi * source.Width + ui];
                    }
                    if (state.Alpha != 255) s = Blending.Scale(s, state.Alpha);
                }

                ref uint d = ref pixels[y * Width + x];
                d = Blending.Blend(blend, s, d);
            }
        }
        Version++;
    }
}
