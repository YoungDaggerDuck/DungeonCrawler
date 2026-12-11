// The least size a window may be made (engine guide §4, Platform): below it, a window's interface would no
// longer fit. Set through SDL on the window FNA opened.

using SDL3;

namespace Engine.Platform;

public static class WindowLimits
{
    /// <summary>Keeps a window, given by its SDL handle (FNA's GameWindow.Handle), at least this size. False if it could not be set.</summary>
    public static bool SetLeast(IntPtr window, int width, int height) =>
        window != IntPtr.Zero && SDL.SDL_SetWindowMinimumSize(window, width, height);
}
