// The GPU renderer (engine guide §5.3). Every draw is one quad, its corners put through the current
// transform on the CPU, gathered into batches of up to 2,048 and drawn with one of two effects that come with
// FNA: BasicEffect, or AlphaTestEffect for the cut-out depth mode. There are no shaders of our own.
//
// This file is the hub: the device, the targets, the batch and the counters.
//   Renderer2D.Painting.cs   the painter (IPainter), and the depth mode, the depth and the tint
//   Renderer2D.Text.cs       text
//   GpuCanvas.cs             render targets;  GpuImages.cs   the GPU's copies of pictures
//
// A frame:  Begin(screen) ... PushTarget(other) ... PopTarget() ... Present(screen, background).
// A batch ends only when the texture, the blend, the sampling, the clip or the depth mode changes, or when it
// is full. Batches counts them, and a test checks the count.

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Factor = Microsoft.Xna.Framework.Graphics.Blend; // the painter's own Blend property hides FNA's enum

namespace Engine.Graphics;

public sealed partial class Renderer2D : IPainter, IDisposable
{
    /// <summary>How many quads a batch holds.</summary>
    public const int MaxQuads = 2048;

    readonly VertexPositionColorTexture[] vertices = new VertexPositionColorTexture[MaxQuads * 4];
    readonly short[] indices = new short[MaxQuads * 6];
    readonly BasicEffect basic;
    readonly AlphaTestEffect cut;
    readonly BlendState[] blends;
    readonly RasterizerState raster = new() { CullMode = CullMode.None, ScissorTestEnable = true };
    readonly Stack<GpuCanvas> targets = new();
    readonly PixelCanvas white = new(1, 1);

    GpuCanvas? target;
    GpuCanvas? screen;
    GpuCanvas? backBuffer;

    // The batch being gathered.
    int quads;
    Texture2D? batchTexture;
    BlendMode batchBlend;
    bool batchSmooth;
    DepthMode batchDepth;
    Rectangle batchClip;

    public GraphicsDevice Device { get; }

    /// <summary>The GPU's copies of pictures.</summary>
    public GpuImages Images { get; }

    /// <summary>The GPU's copies of glyphs: an atlas of their own.</summary>
    public GpuImages Glyphs { get; }

    /// <summary>Batches drawn since Begin.</summary>
    public int Batches { get; private set; }

    /// <summary>Quads drawn since Begin.</summary>
    public int Quads { get; private set; }

    /// <summary>Pictures and glyphs uploaded since Begin.</summary>
    public int Uploads => Images.Uploads + Glyphs.Uploads;

    /// <summary>How many times an atlas has filled and started over.</summary>
    public int AtlasRestarts => Images.Restarts + Glyphs.Restarts;

    /// <summary>Goes up with every batch drawn: how GpuImages knows whether a picture is waiting in this one.</summary>
    internal int BatchSerial { get; private set; }

    public Renderer2D(GraphicsDevice device)
    {
        Device = device;
        Images = new GpuImages(this, pageSize: 2048, maxPages: 4);
        Glyphs = new GpuImages(this, pageSize: 1024, maxPages: 1);
        white.Fill(Rgba.White);

        for (int i = 0; i < MaxQuads; i++)
        {
            // Corners in the order top-left, top-right, bottom-left, bottom-right.
            int v = i * 4, n = i * 6;
            indices[n] = (short)v;
            indices[n + 1] = (short)(v + 1);
            indices[n + 2] = (short)(v + 2);
            indices[n + 3] = (short)(v + 2);
            indices[n + 4] = (short)(v + 1);
            indices[n + 5] = (short)(v + 3);
        }

        basic = new BasicEffect(device) { TextureEnabled = true, VertexColorEnabled = true, LightingEnabled = false };
        cut = new AlphaTestEffect(device) { VertexColorEnabled = true, AlphaFunction = CompareFunction.Greater, ReferenceAlpha = 127 };

        // The blend modes as FNA's factors: colour source and destination, then alpha source and destination.
        blends =
        [
            Factors(Factor.One, Factor.InverseSourceAlpha, Factor.One, Factor.InverseSourceAlpha),                       // SourceOver
            Factors(Factor.One, Factor.One, Factor.One, Factor.One),                                                     // Lighter
            Factors(Factor.InverseDestinationAlpha, Factor.One, Factor.InverseDestinationAlpha, Factor.One),             // DestinationOver
            Factors(Factor.DestinationAlpha, Factor.InverseSourceAlpha, Factor.Zero, Factor.One),                        // SourceAtop
            Factors(Factor.DestinationAlpha, Factor.Zero, Factor.DestinationAlpha, Factor.Zero),                         // SourceIn
            Factors(Factor.One, Factor.Zero, Factor.One, Factor.Zero),                                                   // Copy
            Factors(Factor.Zero, Factor.InverseSourceAlpha, Factor.Zero, Factor.InverseSourceAlpha),                     // DestinationOut
            Factors(Factor.DestinationColor, Factor.Zero, Factor.Zero, Factor.One),                                      // Multiply
            Factors(Factor.DestinationColor, Factor.SourceColor, Factor.Zero, Factor.One),                               // Overlight
        ];

        static BlendState Factors(Factor colourSource, Factor colourDestination, Factor alphaSource, Factor alphaDestination) => new()
        {
            ColorSourceBlend = colourSource, ColorDestinationBlend = colourDestination,
            AlphaSourceBlend = alphaSource, AlphaDestinationBlend = alphaDestination,
        };
    }

    /// <summary>The size of the back buffer in window pixels.</summary>
    public int ScreenWidth => Device.PresentationParameters.BackBufferWidth;
    public int ScreenHeight => Device.PresentationParameters.BackBufferHeight;

    /// <summary>
    /// The screen's canvas: the size of the back buffer, with a depth buffer. Ask for it each frame: when the
    /// window's size has changed, it is made again at the new size.
    /// </summary>
    public GpuCanvas Screen
    {
        get
        {
            if (screen == null || screen.Width != ScreenWidth || screen.Height != ScreenHeight)
            {
                screen?.Dispose();
                screen = new GpuCanvas(this, ScreenWidth, ScreenHeight, depth: true);
            }
            return screen;
        }
    }

    GpuCanvas Target => target ?? throw new InvalidOperationException("Nothing can be drawn before Begin.");

    /// <summary>Starts a frame on a canvas: clears it to transparent (and its depth to the farthest), and resets its painter state and the counters.</summary>
    public void Begin(GpuCanvas canvas)
    {
        if (target != null) throw new InvalidOperationException("Begin was called again before End or Present.");
        Batches = 0;
        Quads = 0;
        Images.Uploads = 0;
        Glyphs.Uploads = 0;
        canvas.ResetState();
        Bind(canvas);
        Clear();
    }

    /// <summary>Draws into another canvas for a while, with that canvas's own painter state. Its contents are kept.</summary>
    public void PushTarget(GpuCanvas canvas)
    {
        targets.Push(Target);
        Bind(canvas);
    }

    public void PopTarget() => Bind(targets.Pop());

    /// <summary>Makes the whole of the current canvas transparent, and its depth the farthest.</summary>
    public void Clear()
    {
        Flush();
        ClearOptions what = Target.HasDepth ? ClearOptions.Target | ClearOptions.DepthBuffer : ClearOptions.Target;
        Device.Clear(what, new Color(0, 0, 0, 0), 1f, 0);
    }

    /// <summary>Ends a frame without showing it: what was drawn stays on its canvases.</summary>
    public void End()
    {
        Flush();
        targets.Clear();
        target = null;
        Device.SetRenderTarget(null);
    }

    /// <summary>Ends the frame and shows a canvas on the window, over a background colour.</summary>
    public void Present(GpuCanvas canvas, Rgba background)
    {
        End();
        if (backBuffer == null || backBuffer.Width != ScreenWidth || backBuffer.Height != ScreenHeight)
            backBuffer = new GpuCanvas(this, ScreenWidth, ScreenHeight, depth: false, backBuffer: true);
        backBuffer.ResetState();
        Bind(backBuffer);
        Device.Clear(new Color { PackedValue = background.Packed });
        DrawImage(canvas, 0, 0);
        Flush();
        target = null;
    }

    /// <summary>Reads the window's back buffer as a picture: what a screenshot saves.</summary>
    public PixelCanvas ReadBackBuffer()
    {
        Flush();
        backBuffer ??= new GpuCanvas(this, ScreenWidth, ScreenHeight, depth: false, backBuffer: true);
        if (backBuffer.Width != ScreenWidth || backBuffer.Height != ScreenHeight)
            backBuffer = new GpuCanvas(this, ScreenWidth, ScreenHeight, depth: false, backBuffer: true);
        return backBuffer.Read();
    }

    void Bind(GpuCanvas canvas)
    {
        Flush();
        target = canvas;
        Device.SetRenderTarget(canvas.Target);
        Matrix projection = Matrix.CreateOrthographicOffCenter(0, canvas.Width, canvas.Height, 0, 0, 1);
        basic.Projection = projection;
        cut.Projection = projection;
    }

    /// <summary>Draws the batch that has been gathered so far.</summary>
    public void Flush()
    {
        if (quads == 0) return;
        Device.BlendState = blends[(int)batchBlend];
        Device.DepthStencilState = batchDepth switch
        {
            DepthMode.Cut => DepthStencilState.Default,
            DepthMode.Read => DepthStencilState.DepthRead,
            _ => DepthStencilState.None,
        };
        Device.RasterizerState = raster;
        Device.ScissorRectangle = batchClip;
        if (batchDepth == DepthMode.Cut)
        {
            cut.Texture = batchTexture;
            cut.CurrentTechnique.Passes[0].Apply();
        }
        else
        {
            basic.Texture = batchTexture;
            basic.CurrentTechnique.Passes[0].Apply();
        }
        Device.SamplerStates[0] = batchSmooth ? SamplerState.LinearClamp : SamplerState.PointClamp;
        Device.DrawUserIndexedPrimitives(PrimitiveType.TriangleList, vertices, 0, quads * 4, indices, 0, quads * 2);
        Quads += quads;
        quads = 0;
        Batches++;
        BatchSerial++;
    }

    // Adds one quad to the batch: a part of a texture, given in texels, into a rectangle in the painter's
    // space. The colour is premultiplied; the state's alpha and tint are applied to it here.
    void Submit(Texture2D texture, double u0, double v0, double u1, double v1,
        double dx, double dy, double dw, double dh, uint colour)
    {
        ref PainterState s = ref Target.State;
        if (s.ClipX1 <= s.ClipX0 || s.ClipY1 <= s.ClipY0) return;
        var clip = new Rectangle(s.ClipX0, s.ClipY0, s.ClipX1 - s.ClipX0, s.ClipY1 - s.ClipY0);

        if (quads > 0 && (texture != batchTexture || s.Blend != batchBlend || s.Smooth != batchSmooth ||
                          s.Depth != batchDepth || clip != batchClip || quads == MaxQuads))
            Flush();
        if (quads == 0)
        {
            batchTexture = texture;
            batchBlend = s.Blend;
            batchSmooth = s.Smooth;
            batchDepth = s.Depth;
            batchClip = clip;
        }

        // One colour to all of it, or one to each corner, which the GPU blends between.
        Color c = Tinted(colour, s.Tint, s.Alpha), ne = c, sw = c, se = c;
        if (Corners is { } corners)
        {
            c = Tinted(colour, corners.NorthWest, s.Alpha);
            ne = Tinted(colour, corners.NorthEast, s.Alpha);
            sw = Tinted(colour, corners.SouthWest, s.Alpha);
            se = Tinted(colour, corners.SouthEast, s.Alpha);
        }

        Affine m = s.M;
        float z = -(float)s.Z;
        double x1 = dx + dw, y1 = dy + dh;
        float tu0 = (float)(u0 / texture.Width), tv0 = (float)(v0 / texture.Height);
        float tu1 = (float)(u1 / texture.Width), tv1 = (float)(v1 / texture.Height);

        int v = quads * 4;
        vertices[v] = new VertexPositionColorTexture(new Vector3((float)m.ApplyX(dx, dy), (float)m.ApplyY(dx, dy), z), c, new Vector2(tu0, tv0));
        vertices[v + 1] = new VertexPositionColorTexture(new Vector3((float)m.ApplyX(x1, dy), (float)m.ApplyY(x1, dy), z), ne, new Vector2(tu1, tv0));
        vertices[v + 2] = new VertexPositionColorTexture(new Vector3((float)m.ApplyX(dx, y1), (float)m.ApplyY(dx, y1), z), sw, new Vector2(tu0, tv1));
        vertices[v + 3] = new VertexPositionColorTexture(new Vector3((float)m.ApplyX(x1, y1), (float)m.ApplyY(x1, y1), z), se, new Vector2(tu1, tv1));
        quads++;
    }

    static Color Tinted(uint colour, Rgba tint, uint alpha)
    {
        if (tint != Rgba.White)
        {
            uint r = Rgba.Mul255(colour & 0xFF, tint.R), g = Rgba.Mul255((colour >> 8) & 0xFF, tint.G);
            uint b = Rgba.Mul255((colour >> 16) & 0xFF, tint.B);
            colour = r | (g << 8) | (b << 16) | (colour & 0xFF000000u);
        }
        if (alpha != 255) colour = Blending.Scale(colour, alpha);
        return new Color { PackedValue = colour };
    }

    void SubmitImage(GpuImages images, PixelCanvas image, double sx, double sy, double sw, double sh,
        double dx, double dy, double dw, double dh, uint colour)
    {
        GpuImages.Slot slot = images.Locate(image);
        Submit(slot.Texture, slot.X + sx, slot.Y + sy, slot.X + sx + sw, slot.Y + sy + sh, dx, dy, dw, dh, colour);
        slot.BatchSerial = BatchSerial;
    }

    public void Dispose()
    {
        screen?.Dispose();
        Images.Dispose();
        Glyphs.Dispose();
        basic.Dispose();
        cut.Dispose();
        raster.Dispose();
        foreach (BlendState blend in blends) blend.Dispose();
    }
}
