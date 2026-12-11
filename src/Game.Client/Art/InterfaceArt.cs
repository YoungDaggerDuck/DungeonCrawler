// The interface's pictures, painted in code (engine guide §6, §9): the wells the slots are, the held slot's
// pale rim, the gamepad's focus, and the pointer. They use the shared ramps and nothing of the world's: no
// pure black (Palette.Void) and no gloom, which are for what is not seen. Nothing here has a dark outline;
// the one dark ring in the interface is round its letters (Ui/Lettering.cs).
//
// Panels and buttons are any size, so they are drawn as rectangles by the views (Ui), in the tones named here.

using Engine.Graphics;

namespace Game.Art;

public static class InterfaceArt
{
    /// <summary>A slot's side, and the focus marks' (a pixel outside the slot all round), in art pixels.</summary>
    public const int Slot = 20, FocusSide = Slot + 4;

    // ---- The tones of panels and buttons ----

    /// <summary>A panel: indigo, nearly opaque, so that it reads against the cave's black.</summary>
    public static readonly Rgba PanelFill = Palette.Stone[0].WithAlpha(235);

    /// <summary>A panel's rim: lit along its top and left, in shade along its bottom and right.</summary>
    public static Rgba PanelLight => Palette.Stone[3];
    public static Rgba PanelShade => Palette.Stone[1];

    /// <summary>A button, raised: its face, and its face under the pointer.</summary>
    public static Rgba ButtonFace => Palette.Stone[1];
    public static Rgba ButtonHover => Palette.Stone[2];

    /// <summary>What covers the world while the game is paused.</summary>
    public static readonly Rgba Veil = Palette.Ink.WithAlpha(150);

    /// <summary>Letters, as most are; an answer of the console; a refusal or a warning.</summary>
    public static Rgba Letters => Palette.Bone[3];
    public static Rgba Answer => Palette.Stone[5];
    public static Rgba Warning => Palette.Copper[4];

    /// <summary>Paints one of the interface's pictures.</summary>
    public static PixelCanvas Paint(InterfacePicture which) => which switch
    {
        InterfacePicture.Well => Well(Palette.Ink.WithAlpha(200), Palette.Stone[1], Palette.Stone[3]),
        InterfacePicture.HeldWell => Well(Palette.Ink.WithAlpha(215), Palette.Bone[3], Palette.Bone[3]),
        InterfacePicture.HoverWell => Well(Palette.Stone[1].WithAlpha(225), Palette.Stone[1], Palette.Stone[4]),
        InterfacePicture.Focus => Focus(),
        InterfacePicture.Pointer => Pointer(),
        _ => throw new ArgumentOutOfRangeException(nameof(which)),
    };

    // A well: its inside, the rim along its top and left (in the shade of its own wall, being sunk), and the rim
    // along its bottom and right (the lip that catches the light from the upper left). Its corners are cut.
    static PixelCanvas Well(Rgba inside, Rgba topLeft, Rgba bottomRight)
    {
        var picture = new PixelCanvas(Slot, Slot);
        for (int y = 0; y < Slot; y++)
        {
            for (int x = 0; x < Slot; x++)
            {
                bool corner = (x == 0 || x == Slot - 1) && (y == 0 || y == Slot - 1);
                if (corner) continue;
                bool rim = x == 0 || y == 0 || x == Slot - 1 || y == Slot - 1;
                picture.SetPixel(x, y, !rim ? inside : x == 0 || y == 0 ? topLeft : bottomRight);
            }
        }
        return picture;
    }

    // Four corners, each two arms three pixels long, a pixel outside the slot: the world's target mark in a warm tone.
    static PixelCanvas Focus()
    {
        var picture = new PixelCanvas(FocusSide, FocusSide);
        Rgba warm = Palette.Flame[4];
        const int arm = 4, far = FocusSide - 1;
        for (int i = 0; i < arm; i++)
        {
            foreach ((int x, int y) in new[] { (i, 0), (0, i), (far - i, 0), (far, i), (i, far), (0, far - i), (far - i, far), (far, far - i) })
                picture.SetPixel(x, y, warm);
        }
        return picture;
    }

    // An arrow eight wide and eleven high, its point at (0, 0): pale, its lower right edge a step darker, a glint
    // at the point. Drawn by rows: '#' the pale body, 'e' the darker edge, '*' the glint.
    static PixelCanvas Pointer()
    {
        string[] rows =
        [
            "*.......",
            "##......",
            "###.....",
            "####....",
            "#####...",
            "######..",
            "#######.",
            "####eeee",
            "##e#e...",
            "#e.#e...",
            "e...ee..",
        ];
        var picture = new PixelCanvas(rows[0].Length, rows.Length);
        for (int y = 0; y < rows.Length; y++)
        {
            for (int x = 0; x < rows[y].Length; x++)
            {
                Rgba? colour = rows[y][x] switch
                {
                    '#' => Palette.Bone[3],
                    'e' => Palette.Bone[1],
                    '*' => Palette.Bone[4],
                    _ => null,
                };
                if (colour is { } c) picture.SetPixel(x, y, c);
            }
        }
        return picture;
    }
}
