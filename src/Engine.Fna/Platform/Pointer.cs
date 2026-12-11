// The pointer's shape (engine guide §4, Platform): a picture painted in code, made the system's own cursor so
// that it moves as fast as the hand does, with no frame of lag. It is enlarged by a whole number, pixel for
// pixel, as everything else is. If the system will not take it, the system's own arrow stays, and Set says so.
//
// SDL is given the picture's pixels as they are kept (PixelCanvas: R, G, B, A in that order in memory); the
// pointer's pixels are wholly there or not, so premultiplied and straight alpha are the same.

using System.Runtime.InteropServices;
using Engine.Graphics;
using SDL3;

namespace Engine.Platform;

public sealed class Pointer : IDisposable
{
    IntPtr cursor, surface;
    GCHandle pinned;

    /// <summary>True once a picture of ours is the cursor.</summary>
    public bool IsOurs => cursor != IntPtr.Zero;

    /// <summary>
    /// Makes a picture, enlarged `scale` times, the cursor, with its point at (hotX, hotY) of the picture
    /// before it is enlarged. False if the system would not take it; the cursor is then the system's arrow.
    /// </summary>
    public bool Set(PixelCanvas picture, int scale, int hotX, int hotY)
    {
        scale = Math.Max(1, scale);
        int w = picture.Width * scale, h = picture.Height * scale;
        var pixels = new uint[w * h];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                pixels[y * w + x] = picture.Pixels[y / scale * picture.Width + x / scale];
        try
        {
            GCHandle handle = GCHandle.Alloc(pixels, GCHandleType.Pinned);
            IntPtr made = SDL.SDL_CreateSurfaceFrom(w, h, SDL.SDL_PixelFormat.SDL_PIXELFORMAT_ABGR8888, handle.AddrOfPinnedObject(), w * 4);
            IntPtr next = made == IntPtr.Zero ? IntPtr.Zero : SDL.SDL_CreateColorCursor(made, hotX * scale + scale / 2, hotY * scale + scale / 2);
            if (next == IntPtr.Zero || !SDL.SDL_SetCursor(next))
            {
                if (next != IntPtr.Zero) SDL.SDL_DestroyCursor(next);
                if (made != IntPtr.Zero) SDL.SDL_DestroySurface(made);
                handle.Free();
                return false;
            }
            Release();
            (cursor, surface, pinned) = (next, made, handle);
            return true;
        }
        catch (Exception e) when (e is DllNotFoundException or EntryPointNotFoundException)
        {
            return false;
        }
    }

    // Lets go of the cursor that was ours, its picture and the pixels under it.
    void Release()
    {
        if (cursor != IntPtr.Zero) SDL.SDL_DestroyCursor(cursor);
        if (surface != IntPtr.Zero) SDL.SDL_DestroySurface(surface);
        if (pinned.IsAllocated) pinned.Free();
        (cursor, surface) = (IntPtr.Zero, IntPtr.Zero);
    }

    public void Dispose() => Release();
}
