// A render target with its own painter state (engine guide §5.3): somewhere on the GPU to draw into, and to
// draw from afterwards. The screen is one, the size of the back buffer, and it alone has a depth buffer.
// Renderer2D does the drawing: Begin(screen), PushTarget and PopTarget, Present.

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Engine.Graphics;

/// <summary>What a painter on the GPU keeps: the same as PixelCanvas keeps, and the depth mode, the depth and the tint.</summary>
struct PainterState
{
    public Affine M;
    public int ClipX0, ClipY0, ClipX1, ClipY1;
    public uint Alpha; // 0 to 255
    public BlendMode Blend;
    public bool Smooth;
    public DepthMode Depth;
    public double Z;
    public Rgba Tint;
}

public sealed class GpuCanvas : IDisposable
{
    readonly Renderer2D renderer;

    /// <summary>Nothing for the back buffer itself, which only Present draws into.</summary>
    internal RenderTarget2D? Target { get; }

    internal PainterState State;
    internal readonly Stack<PainterState> Saved = new();

    public int Width { get; }
    public int Height { get; }
    public bool HasDepth { get; }

    /// <summary>A canvas of its own size. Only a canvas made with depth can be drawn to in the Cut and Read modes.</summary>
    public GpuCanvas(Renderer2D renderer, int width, int height, bool depth = false)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(width, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(height, 1);
        this.renderer = renderer;
        Width = width;
        Height = height;
        HasDepth = depth;
        Target = new RenderTarget2D(renderer.Device, width, height, false, SurfaceFormat.Color,
            depth ? DepthFormat.Depth24 : DepthFormat.None, 0, RenderTargetUsage.PreserveContents);
        ResetState();
    }

    // The back buffer, for Present.
    internal GpuCanvas(Renderer2D renderer, int width, int height, bool depth, bool backBuffer)
    {
        _ = backBuffer;
        this.renderer = renderer;
        Width = width;
        Height = height;
        HasDepth = depth;
        ResetState();
    }

    /// <summary>Puts the painter state back to how a new canvas has it: no transform, no clip, opaque, SourceOver.</summary>
    public void ResetState()
    {
        Saved.Clear();
        State = new PainterState
        {
            M = Affine.Identity, ClipX1 = Width, ClipY1 = Height, Alpha = 255, Tint = Rgba.White,
        };
    }

    /// <summary>Reads the canvas back as a picture: for screenshots and for tests.</summary>
    public PixelCanvas Read()
    {
        renderer.Flush();
        var data = new Color[Width * Height];
        if (Target != null) Target.GetData(data);
        else renderer.Device.GetBackBufferData(data);
        var picture = new PixelCanvas(Width, Height);
        Span<uint> pixels = picture.Edit();
        for (int i = 0; i < data.Length; i++) pixels[i] = data[i].PackedValue;
        return picture;
    }

    public void Dispose() => Target?.Dispose();
}
