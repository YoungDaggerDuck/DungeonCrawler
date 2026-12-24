// The tools, as the owner drew them (decision 0113): a square of sixteen each, its head to the upper left and its grip to the
// lower right, in a slot and in the hand alike. The rows are the owner's own shapes, written out by a script
// (ToolArt.g.cs); a material is another eight colours in the same places. A bow in use is seen from its side, drawn here.
//
// In a hand a tool is turned round it through a swing (Turned), sixteen ways, as the side-view sandboxes turn theirs (the
// owner: "like terraria!"). It is turned from a copy four times the size, its corners rounded first, so that its edges stay
// clean lines. The hand that holds it is part of the picture.

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ToolArt
{
    /// <summary>The pixel of a tool's picture that is in the hand, near its butt.</summary>
    const int HandX = 11, HandY = 11;

    /// <summary>How many ways a tool may point: 0 is east, then as the clock turns.</summary>
    public const int Ways = 16;

    /// <summary>The side of a turned picture, and the pixel of it that is the hand's.</summary>
    public const int Side = 37, Middle = 18;

    // The way each picture points as it is drawn: a tool up and to the left, a bow in use to the right.
    const int ToolPoints = 10, BowPoints = 0;

    /// <summary>The tool an item is, or null for what is none.</summary>
    public static PixelCanvas? Paint(ushort item) => item switch
    {
        Items.WoodSword => Sprites.Sprite(WoodSwordRows, WoodTones()),
        Items.StoneSword => Sprites.Sprite(StoneSwordRows, StoneTones()),
        Items.WoodPick => Sprites.Sprite(WoodPickRows, WoodTones()),
        Items.StonePick => Sprites.Sprite(StonePickRows, StoneTones()),
        Items.WoodBow => Sprites.Sprite(WoodBowRows, WoodTones()),
        _ => WandArt.Paint(item),
    };

    /// <summary>A bow in use, seen from its side: its string to the archer, its belly away to the right.</summary>
    static PixelCanvas BowInUse() => Sprites.Sprite(
    [
        "lo.....",
        "srr....",
        "s.pr...",
        "s..pr..",
        "s..prr.",
        "s...prr",
        "s....yy",
        "s....yy",
        "s....yo",
        "s...prr",
        "s..prr.",
        "s..pr..",
        "s.pr...",
        "srr....",
        "lo.....",
    ], WoodTones());

    /// <summary>The tool an item is, held in a hand and pointing a way; null for what is no tool.</summary>
    public static PixelCanvas? Turned(ushort item, int way)
    {
        bool bow = item == Items.WoodBow;
        if ((bow ? BowInUse() : Paint(item)) is not { } plain) return null;
        (double handX, double handY) = bow ? (5.5, 7.5) : (HandX + 0.5, HandY + 0.5);
        PixelCanvas fine = Doubled(Doubled(plain));
        double turn = (way - (bow ? BowPoints : ToolPoints)) * 2 * Math.PI / Ways, cos = Math.Cos(turn), sin = Math.Sin(turn);
        var picture = new PixelCanvas(Side, Side);
        for (int y = 0; y < Side; y++)
            for (int x = 0; x < Side; x++)
            {
                // Where this pixel was before the turn.
                double u = x - Middle, v = y - Middle;
                int fx = (int)Math.Floor((handX + u * cos + v * sin) * 4), fy = (int)Math.Floor((handY - u * sin + v * cos) * 4);
                if (fx < 0 || fy < 0 || fx >= fine.Width || fy >= fine.Height || fine.GetPacked(fx, fy) == 0) continue;
                picture.SetPixel(x, y, fine.GetPixel(fx, fy));
            }
        // The hand, closed round the grip.
        foreach ((int x, int y, string tone) in new[] { (0, 0, "#f6c391"), (1, 0, "#f6c391"), (0, 1, "#f6c391"), (1, 1, "#d99468") }) picture.SetPixel(Middle + x - 1, Middle + y - 1, Rgba.Hex(tone));
        return picture;
    }

    // A picture twice the size with its diagonal steps smoothed: a pixel's quarter takes the colour of the two beside it
    // where those agree and the two across from them do not.
    static PixelCanvas Doubled(PixelCanvas of)
    {
        uint At(int x, int y) => x < 0 || y < 0 || x >= of.Width || y >= of.Height ? 0 : of.GetPacked(x, y);
        var twice = new PixelCanvas(of.Width * 2, of.Height * 2);
        Span<uint> to = twice.Edit();
        for (int y = 0; y < of.Height; y++)
            for (int x = 0; x < of.Width; x++)
            {
                uint p = At(x, y), up = At(x, y - 1), right = At(x + 1, y), left = At(x - 1, y), down = At(x, y + 1);
                int i = y * 2 * twice.Width + x * 2;
                to[i] = left == up && left != down && up != right ? up : p;
                to[i + 1] = up == right && up != left && right != down ? right : p;
                to[i + twice.Width] = down == left && down != right && left != up ? left : p;
                to[i + twice.Width + 1] = right == down && right != up && down != left ? down : p;
            }
        return twice;
    }
}
