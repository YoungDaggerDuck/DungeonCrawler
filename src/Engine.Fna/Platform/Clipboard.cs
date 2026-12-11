// The system's clipboard (engine guide §4, Platform), through SDL as FNA carries it. What can be pasted is
// read as text; a clipboard that holds none, or cannot be read, gives "".

using SDL3;

namespace Engine.Platform;

public static class Clipboard
{
    /// <summary>The text on the clipboard, or "" if there is none.</summary>
    public static string Text()
    {
        try
        {
            return SDL.SDL_GetClipboardText() ?? "";
        }
        catch (Exception e) when (e is DllNotFoundException or EntryPointNotFoundException)
        {
            return "";
        }
    }
}
