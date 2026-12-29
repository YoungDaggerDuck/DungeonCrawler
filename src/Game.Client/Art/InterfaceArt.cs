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
    /// <summary>A slot's side, and the focus marks' (two pixels outside the slot all round), in art pixels.</summary>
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

    /// <summary>Letters, as most are; an answer of the console; a refusal or a warning; a level gained (decision 0035).</summary>
    public static Rgba Letters => Palette.Bone[3];
    public static Rgba Answer => Palette.Stone[5];
    public static Rgba Warning => Palette.Copper[4];
    public static Rgba Gain => Palette.Flame[4];

    /// <summary>Letters of what is there but not shown now: a tab not chosen.</summary>
    public static Rgba Dim => Palette.Stone[4];

    /// <summary>Paints one of the interface's pictures.</summary>
    public static PixelCanvas Paint(InterfacePicture which) => which switch
    {
        InterfacePicture.Well => Well(Palette.Ink.WithAlpha(200), Palette.Stone[1], Palette.Stone[3]),
        InterfacePicture.HeldWell => Well(Palette.Ink.WithAlpha(215), Palette.Bone[3], Palette.Bone[3]),
        InterfacePicture.HoverWell => Well(Palette.Stone[1].WithAlpha(225), Palette.Stone[1], Palette.Stone[4]),
        InterfacePicture.Focus => Focus(),
        InterfacePicture.Pointer => Pointer(),
        InterfacePicture.Heart => Rows(HeartRows, Palette.Flame[2], Palette.Flame[1], Palette.Flame[0], Palette.Flame[1]),
        InterfacePicture.HeartEmpty => Rows(HeartRows, Palette.Stone[2], Palette.Stone[1], Palette.Stone[0], Palette.Stone[2]),
        InterfacePicture.Droplet => Rows(DropletRows, Palette.Cloth[4], Palette.Cloth[3], Palette.Cloth[2], Palette.Cloth[3]),
        InterfacePicture.DropletEmpty => Rows(DropletRows, Palette.Stone[2], Palette.Stone[1], Palette.Stone[0], Palette.Stone[2]),
        InterfacePicture.ShapeHead => Shape(["....####....", "..########..", ".##########.", ".###....###.", ".##......##.", ".##......##.", ".###....###.", "..##....##.."]),
        InterfacePicture.ShapeBody => Shape(["..###..###..", ".####..####.", "############", "##.######.##", "...######...", "...######...", "...######...", "...######..."]),
        InterfacePicture.ShapeLegs => Shape(["..########..", "..########..", "..###..###..", "..###..###..", "..###..###..", "..###..###..", "..###..###..", ".####..####."]),
        InterfacePicture.ShapeTrinket => Shape(["....####....", "...#....#...", "...#....#...", "....#..#....", ".....##.....", "....####....", "...######...", "....####...."]),
        InterfacePicture.ShapeRing => Shape(["....####....", "...######...", "....####....", "...#....#...", "..#......#..", "..#......#..", "..#......#..", "..#......#..", "...#....#...", "....####....", "............", "............"]),
        InterfacePicture.ShapeEnchantment => Shape([".....##.....", "....####....", "...##..##...", "..##....##..", "..##....##..", "...##..##...", "....####....", ".....##....."]),
        InterfacePicture.FromChest => LittleChest(),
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

    // Four corners, each two arms four pixels long, two pixels outside the slot: the world's target mark in a warm tone.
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

    /// <summary>A heart's and a droplet's picture's size, in art pixels: the layout's cell.</summary>
    public const int CellWide = 9, CellHigh = 8;

    // A heart, lit from the upper left: 'L' its light, 'm' its body, 'd' its shade, 'e' its edge.
    static readonly string[] HeartRows =
    [
        ".ee...ee.",
        "eLme.emme",
        "eLmmmmmmd",
        "emmmmmmmd",
        ".emmmmmd.",
        "..emmmd..",
        "...emd...",
        "....d....",
    ];

    // A droplet, the same way, in a cell as wide as a heart's.
    static readonly string[] DropletRows =
    [
        "....e....",
        "...emm...",
        "..eLmmm..",
        "..eLmmd..",
        ".emmmmmd.",
        ".emmmmmd.",
        "..emmmd..",
        "...ddd...",
    ];

    static PixelCanvas Rows(string[] rows, Rgba light, Rgba body, Rgba shade, Rgba edge)
    {
        var picture = new PixelCanvas(rows[0].Length, rows.Length);
        for (int y = 0; y < rows.Length; y++)
            for (int x = 0; x < rows[y].Length; x++)
            {
                Rgba? c = rows[y][x] switch { 'L' => light, 'm' => body, 'd' => shade, 'e' => edge, _ => null };
                if (c is { } colour) picture.SetPixel(x, y, colour);
            }
        return picture;
    }

    // A faint shape of what an empty gear slot takes: a step lighter than the slot's inside, no more.
    /// <summary>How broad and high the little chest is that says where something comes from.</summary>
    public const int FromChestWide = 8, FromChestHigh = 6;

    static readonly string[] littleChest = [".llllll.", "lmmmmmml", "mmmmmmmm", "iiibbiii", "dddbbddd", "dddddddd"];

    static PixelCanvas LittleChest()
    {
        var picture = new PixelCanvas(FromChestWide, FromChestHigh);
        for (int y = 0; y < FromChestHigh; y++)
            for (int x = 0; x < FromChestWide; x++)
                if (littleChest[y][x] is not '.' and var c)
                    picture.SetPixel(x, y, Rgba.Hex(c switch { 'l' => "#c9955d", 'm' => "#a16b41", 'i' => "#8c91a2", 'b' => "#f0bc4c", _ => "#6b402d" }));
        return picture;
    }

    static PixelCanvas Shape(string[] rows)
    {
        var picture = new PixelCanvas(rows[0].Length, rows.Length);
        for (int y = 0; y < rows.Length; y++)
            for (int x = 0; x < rows[y].Length; x++)
                if (rows[y][x] == '#') picture.SetPixel(x, y, Palette.Stone[2]);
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
