// The window of a chest (decision 0169; Ui/ChestView.cs draws it): the chest itself, as one looks down into it. A frame of its wood, bound at the corners with its metal; across the top the edge of its lid, where its name stands; and inside it is dark. The sea's chest is of walnut bound with iron, the captain's of mahogany bound with brass, as they stand in the
// world (tools/mockups/finds.py has the same tones). Its wells are sunk into its wood, warmer than the bag's, so that one can tell the two apart at a glance.

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static class ChestPanelArt
{
    static readonly Rgba[] walnut = [Rgba.Hex("#241a22"), Rgba.Hex("#35262e"), Rgba.Hex("#48302f"), Rgba.Hex("#5e3e38"), Rgba.Hex("#775043"), Rgba.Hex("#926852"), Rgba.Hex("#ad8567")];
    static readonly Rgba[] mahogany = [Rgba.Hex("#221019"), Rgba.Hex("#371825"), Rgba.Hex("#50252f"), Rgba.Hex("#6a2f36"), Rgba.Hex("#8d4440"), Rgba.Hex("#b06050"), Rgba.Hex("#cf8768")];
    static readonly Rgba[] iron = [Rgba.Hex("#3b384c"), Rgba.Hex("#4f4c62"), Rgba.Hex("#67647b"), Rgba.Hex("#858298"), Rgba.Hex("#aaa8b9"), Rgba.Hex("#d6d5de")];
    static readonly Rgba[] brass = [Rgba.Hex("#52301f"), Rgba.Hex("#7f4d22"), Rgba.Hex("#ae722a"), Rgba.Hex("#d79c38"), Rgba.Hex("#f1c152"), Rgba.Hex("#fbe187")];

    // Of what a chest's window is: of what the chest is (decision 0207).
    static Rgba[] Wood(ushort chest) => Tiles.IsHomeChest(chest) ? [.. HomeDrawings.Woods[chest - Tiles.OakChest].Select(Rgba.Hex)] : chest == Tiles.CaptainsChest ? mahogany : walnut;
    static Rgba[] Metal(ushort chest) => Tiles.IsHomeChest(chest) ? [.. HomeDrawings.Bands[chest - Tiles.OakChest].Skip(1).Select(Rgba.Hex)] : chest == Tiles.CaptainsChest ? brass : iron;

    /// <summary>The whole window but for its wells: so broad and high, its lid as deep as that.</summary>
    public static PixelCanvas Panel(ushort chest, int wide, int high, int lid)
    {
        Rgba[] wood = Wood(chest), metal = Metal(chest);
        var p = new PixelCanvas(wide, high);
        // Inside: dark, darkest under the lid's edge and along the west side, which stand in the light.
        for (int y = 3; y < high - 3; y++)
            for (int x = 3; x < wide - 3; x++) p.SetPixel(x, y, (y < lid + 6 || x < 5 ? Rgba.Lerp(wood[0], Palette.Ink, 115) : wood[0]).WithAlpha(244));
        // The lid's edge: a board as long as the chest, its grain running along it.
        for (int y = 3; y < lid + 3; y++)
            for (int x = 3; x < wide - 3; x++) p.SetPixel(x, y, wood[Grain(x, y, y == 3 ? 4 : y >= lid + 1 ? 2 : 3)]);
        // Its frame: three boards deep, lit along the top and the left.
        for (int k = 0; k < 3; k++)
        {
            int lit = 6 - k, dark = 1 + k;
            for (int x = k; x < wide - k; x++)
            {
                p.SetPixel(x, k, wood[Grain(x, k * 7 + 1, lit)]);
                p.SetPixel(x, high - 1 - k, wood[Grain(x, k * 7 + 90, dark)]);
            }
            for (int y = k; y < high - k; y++)
            {
                p.SetPixel(k, y, wood[Grain(y, k * 7 + 40, lit - 1)]);
                p.SetPixel(wide - 1 - k, y, wood[Grain(y, k * 7 + 60, dark)]);
            }
        }
        // Metal round each corner, a nail in each arm of it; and a plate for the lock in the middle of the front.
        const int arm = 13;
        for (int corner = 0; corner < 4; corner++)
        {
            bool west = corner % 2 == 0, north = corner < 2;
            for (int along = 0; along < arm; along++)
                for (int k = 0; k < 4; k++)
                {
                    if (along == arm - 1 && k is 0 or 3) continue;
                    int tone = north ? k == 0 ? 5 : k == 3 ? 2 : 4 : k == 0 ? 1 : k == 3 ? 4 : 3, side = west ? k == 0 ? 5 : k == 3 ? 2 : 4 : k == 0 ? 1 : k == 3 ? 3 : 2;
                    p.SetPixel(west ? along : wide - 1 - along, north ? k : high - 1 - k, metal[tone]);
                    if (along >= 4) p.SetPixel(west ? k : wide - 1 - k, north ? along : high - 1 - along, metal[side]);
                }
            Nail(west ? 9 : wide - 11, north ? 1 : high - 3);
            Nail(west ? 1 : wide - 3, north ? 9 : high - 11);
        }
        int middle = wide / 2;
        for (int y = 0; y < 6; y++)
            for (int x = -7; x < 7; x++)
            {
                if (y is 0 or 5 && x is -7 or 6) continue;
                p.SetPixel(middle + x, high - 6 + y, brass[y == 0 || x == -7 ? 5 : y == 5 || x == 6 ? 1 : x + y < 0 ? 4 : 3]);
            }
        foreach ((int x, int y) in new[] { (-1, 2), (0, 2), (-1, 3), (0, 3), (0, 4) }) p.SetPixel(middle + x, high - 6 + y, brass[0]);
        // The corners are cut.
        foreach ((int x, int y) in new[] { (0, 0), (wide - 1, 0), (0, high - 1), (wide - 1, high - 1) }) p.SetPixel(x, y, Rgba.Clear);
        return p;

        void Nail(int x, int y)
        {
            p.SetPixel(x, y, metal[5]);
            p.SetPixel(x + 1, y, metal[3]);
            p.SetPixel(x, y + 1, metal[3]);
            p.SetPixel(x + 1, y + 1, metal[0]);
        }
    }

    // A tone of wood a step lighter or darker along runs of its grain.
    static int Grain(int along, int row, int tone)
    {
        double n = Hash.Hash2((along + row * 13) / 11, row, 0xC4E5);
        return Math.Clamp(tone + (n < 0.24 ? -1 : n > 0.82 ? 1 : 0), 0, 6);
    }

    /// <summary>A slot of the chest, sunk into its wood; and the same under the pointer.</summary>
    public static PixelCanvas Well(ushort chest, bool lit)
    {
        Rgba[] wood = Wood(chest);
        Rgba inside = (lit ? wood[2] : Rgba.Lerp(wood[0], Palette.Ink, 154)).WithAlpha(235);
        var p = new PixelCanvas(InterfaceArt.Slot, InterfaceArt.Slot);
        const int last = InterfaceArt.Slot - 1;
        for (int y = 0; y <= last; y++)
            for (int x = 0; x <= last; x++)
            {
                if (x is 0 or last && y is 0 or last) continue;
                p.SetPixel(x, y, x == 0 || y == 0 ? wood[lit ? 3 : 1] : x == last || y == last ? wood[lit ? 6 : 4] : inside);
            }
        return p;
    }
}
