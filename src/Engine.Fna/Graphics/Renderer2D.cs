// The GPU renderer. For now it only clears the screen and reads it back, which is what a screenshot and the
// first GPU test need. Batches, blend modes, depth modes and canvases arrive with the renderer milestone.

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Engine.Graphics;

public sealed class Renderer2D(GraphicsDevice device)
{
    public GraphicsDevice Device => device;

    /// <summary>The size of the screen in window pixels.</summary>
    public int ScreenWidth => device.PresentationParameters.BackBufferWidth;
    public int ScreenHeight => device.PresentationParameters.BackBufferHeight;

    /// <summary>Fills the whole screen with one colour.</summary>
    public void Clear(Rgba colour) => device.Clear(new Color { PackedValue = colour.Packed });

    /// <summary>Reads the screen back as a picture: what a screenshot saves and what a GPU test looks at.</summary>
    public PixelCanvas ReadScreen()
    {
        int w = ScreenWidth, h = ScreenHeight;
        var data = new Color[w * h];
        device.GetBackBufferData(data);
        var canvas = new PixelCanvas(w, h);
        Span<uint> pixels = canvas.Edit();
        for (int i = 0; i < data.Length; i++) pixels[i] = data[i].PackedValue;
        return canvas;
    }
}
