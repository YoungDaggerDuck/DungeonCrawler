// Renderer2D as a painter (IPainter), and the three things only the GPU has: the depth mode, the depth of
// what is drawn, and a tint. The hub is Renderer2D.cs.
//
// The painter state belongs to the canvas being drawn into (GpuCanvas.cs), so drawing into another canvas for
// a while does not disturb it.

namespace Engine.Graphics;

public sealed partial class Renderer2D
{
    const uint WhitePacked = 0xFFFFFFFFu;

    readonly Dictionary<(int Radius4, int OffsetX4, int OffsetY4), PixelCanvas> discs = [];

    public void Save() => Target.Saved.Push(Target.State);

    public void Restore()
    {
        if (Target.Saved.Count > 0) Target.State = Target.Saved.Pop();
    }

    public void Translate(double x, double y) => Target.State.M = Target.State.M.Translate(x, y);

    public void Scale(double x, double y) => Target.State.M = Target.State.M.Scale(x, y);

    public void Rotate(double radians) => Target.State.M = Target.State.M.Rotate(radians);

    public double Alpha
    {
        get => Target.State.Alpha / 255.0;
        set => Target.State.Alpha = (uint)Num.Clamp(Num.RoundToInt(value * 255), 0, 255);
    }

    public BlendMode Blend
    {
        get => Target.State.Blend;
        set => Target.State.Blend = value;
    }

    public bool Smooth
    {
        get => Target.State.Smooth;
        set => Target.State.Smooth = value;
    }

    /// <summary>How draws use the depth buffer. Only a canvas with a depth buffer can leave Off.</summary>
    public DepthMode Depth
    {
        get => Target.State.Depth;
        set
        {
            if (value != DepthMode.Off && !Target.HasDepth)
                throw new InvalidOperationException("This canvas has no depth buffer, so only DepthMode.Off can be used on it.");
            Target.State.Depth = value;
        }
    }

    /// <summary>The depth of what is drawn next, from 0 (nearest) to 1 (farthest). Of two equal depths the later drawn wins.</summary>
    public double Z
    {
        get => Target.State.Z;
        set => Target.State.Z = Num.Clamp(value, 0, 1);
    }

    /// <summary>A colour that everything drawn is multiplied by: how what stands takes its light. White leaves things as they are.</summary>
    public Rgba Tint
    {
        get => Target.State.Tint;
        set => Target.State.Tint = value;
    }

    /// <summary>
    /// A tint to each corner of every picture drawn while it is set, in place of Tint, and blended between them: a thing drawn in parts takes its light
    /// without a step where two parts meet, since both have the same light at the corners they share. Nothing for Tint.
    /// </summary>
    public (Rgba NorthWest, Rgba NorthEast, Rgba SouthWest, Rgba SouthEast)? Corners { get; set; }

    public void ClipRect(double x, double y, double w, double h)
    {
        ref PainterState s = ref Target.State;
        s.M.PixelBounds(x, y, w, h, out int x0, out int y0, out int x1, out int y1);
        s.ClipX0 = Math.Max(s.ClipX0, x0);
        s.ClipY0 = Math.Max(s.ClipY0, y0);
        s.ClipX1 = Math.Min(s.ClipX1, x1);
        s.ClipY1 = Math.Min(s.ClipY1, y1);
    }

    public void FillRect(double x, double y, double w, double h, Rgba colour)
    {
        // A rectangle is the one white pixel, tinted. It lives in the atlas with the pictures, so rectangles
        // and pictures share a batch. Both corners sample the pixel's middle, so smoothing cannot reach its rim.
        GpuImages.Slot slot = Images.Locate(white);
        Submit(slot.Texture, slot.X + 0.5, slot.Y + 0.5, slot.X + 0.5, slot.Y + 0.5, x, y, w, h, colour.Packed);
        slot.BatchSerial = BatchSerial;
    }

    public void ClearRect(double x, double y, double w, double h)
    {
        ref PainterState s = ref Target.State;
        BlendMode blend = s.Blend;
        s.Blend = BlendMode.Copy;
        FillRect(x, y, w, h, Rgba.Clear);
        Target.State.Blend = blend;
    }

    public void FillCircle(double cx, double cy, double radius, Rgba colour)
    {
        if (radius <= 0) return;
        ref PainterState s = ref Target.State;
        // The disc is painted on the CPU by PixelCanvas's own rule, once for its radius and for where its
        // middle falls within a pixel (to a quarter), and drawn as a picture on whole pixels.
        double px = s.M.ApplyX(cx, cy), py = s.M.ApplyY(cx, cy), r = radius * s.M.ScaleFactor;
        double wholeX = Math.Floor(px), wholeY = Math.Floor(py);
        int r4 = Math.Max(1, Num.RoundToInt(r * 4)), ox4 = (int)((px - wholeX) * 4), oy4 = (int)((py - wholeY) * 4);
        int reach = (r4 + 3) / 4 + 1;

        if (!discs.TryGetValue((r4, ox4, oy4), out PixelCanvas? disc))
        {
            if (discs.Count >= 256) discs.Clear();
            disc = new PixelCanvas(reach * 2 + 1, reach * 2 + 1);
            disc.FillCircle(reach + ox4 / 4.0, reach + oy4 / 4.0, r4 / 4.0, Rgba.White);
            discs[(r4, ox4, oy4)] = disc;
        }

        Affine m = s.M;
        s.M = Affine.Identity;
        SubmitImage(Images, disc, 0, 0, disc.Width, disc.Height, wholeX - reach, wholeY - reach, disc.Width, disc.Height, colour.Packed);
        Target.State.M = m;
    }

    public void DrawImage(PixelCanvas image, double x, double y) =>
        SubmitImage(Images, image, 0, 0, image.Width, image.Height, x, y, image.Width, image.Height, WhitePacked);

    public void DrawImage(PixelCanvas image, double x, double y, double w, double h) =>
        SubmitImage(Images, image, 0, 0, image.Width, image.Height, x, y, w, h, WhitePacked);

    public void DrawImage(PixelCanvas image, double sx, double sy, double sw, double sh, double dx, double dy, double dw, double dh) =>
        SubmitImage(Images, image, sx, sy, sw, sh, dx, dy, dw, dh, WhitePacked);

    /// <summary>A whole canvas, its top-left corner at (x, y).</summary>
    public void DrawImage(GpuCanvas canvas, double x, double y) =>
        DrawImage(canvas, 0, 0, canvas.Width, canvas.Height, x, y, canvas.Width, canvas.Height);

    /// <summary>A whole canvas into a rectangle.</summary>
    public void DrawImage(GpuCanvas canvas, double x, double y, double w, double h) =>
        DrawImage(canvas, 0, 0, canvas.Width, canvas.Height, x, y, w, h);

    /// <summary>A part of a canvas into a rectangle. A canvas cannot be drawn into itself.</summary>
    public void DrawImage(GpuCanvas canvas, double sx, double sy, double sw, double sh, double dx, double dy, double dw, double dh)
    {
        if (canvas == target) throw new InvalidOperationException("A canvas cannot be drawn into itself.");
        if (canvas.Target == null) throw new InvalidOperationException("The back buffer cannot be drawn from.");
        Submit(canvas.Target, sx, sy, sx + sw, sy + sh, dx, dy, dw, dh, WhitePacked);
    }
}
