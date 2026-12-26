// The pictures of what is played at the tavern (decision 0150): made once, when somebody first plays, from GameDrawings.g.cs. Ui/DiceView.cs puts them where they go.

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public sealed class GamePictures
{
    /// <summary>The box; the die at rest, by its side less one, and on its way; a small one of each number, from two on; a peg of the player's, of the other's, and one that is not kept yet.</summary>
    public readonly Picture Box = GroveArt.One(GameDrawings.Box);
    public readonly Picture[] Sides = GroveArt.All(GameDrawings.Sides), Rolls = GroveArt.All(GameDrawings.Rolls), Small = GroveArt.All(GameDrawings.Small), Pegs = GroveArt.All(GameDrawings.Pegs);

    /// <summary>How broad and high the box is, in art pixels.</summary>
    public const int Wide = GameDrawings.Wide, High = GameDrawings.High;

    /// <summary>Where the hole for a point is, and the frame for a head, from the box's upper left corner; `row` 0 is the player's.</summary>
    public static (int X, int Y) Hole(int row, int point) => (GameDrawings.PegsX[Math.Clamp(point, 0, TavernDice.Wins - 1)], GameDrawings.PegsY[row]);
    public static (int X, int Y, int Wide, int High) Frame(int row) => (GameDrawings.FrameX, GameDrawings.FramesY[row], GameDrawings.FrameWide, GameDrawings.FrameHigh);

    /// <summary>The felt, from the same corner.</summary>
    public static (int X, int Y, int Wide, int High) Felt => (GameDrawings.FeltX, GameDrawings.FeltY, GameDrawings.FeltWide, GameDrawings.FeltHigh);

    /// <summary>The row of a figure's picture its eyes are in: where it is another when they are shut. Kept once it was looked for.</summary>
    public int Eyes(PixelCanvas open, PixelCanvas shut)
    {
        if (eyes.TryGetValue(open, out int row)) return row;
        int first = -1, last = -1;
        for (int y = 0; y < Math.Min(open.Height, shut.Height); y++)
            for (int x = 0; x < Math.Min(open.Width, shut.Width); x++)
                if (open.GetPacked(x, y) != shut.GetPacked(x, y)) (first, last) = (first < 0 ? y : first, y);
        return eyes[open] = first < 0 ? open.Height / 3 : (first + last) / 2;
    }

    readonly Dictionary<PixelCanvas, int> eyes = [];
}
