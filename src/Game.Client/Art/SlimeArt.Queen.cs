// The queen of the petal slimes (SlimeArt.cs is the hub; decision 0158): the body of a petal slime nearly twice as broad, blossoms strewn in the jelly, a petal older than the tavern stood up on her head (FlowerDrawings, written from tools/mockups/herbals.py), and a face that has never been told no: heavy lids with lashes, cheeks, and
// a small mouth. Nothing of her is outlined but by her own darkest tone, as they all are.

using Engine.Graphics;

namespace Game.Art;

public static partial class SlimeArt
{
    static readonly Rgba Lid = Rgba.Hex("#a83a70"), Cheek = Rgba.Hex("#f2668e"), Within = Rgba.Hex("#ffd6e2");

    // Where the blossoms lie in her, from her middle, as parts of her half breadth and of her height.
    static readonly (double A, double V)[] strewnIn = [(-0.62, 0.30), (0.66, 0.42), (0.30, 0.78), (-0.28, 0.12), (0.52, 0.14), (-0.70, 0.62)];

    static readonly string[] Blossom = [".w.", "wyw", ".w."];

    sealed partial class Easel
    {
        public void PaintQueen()
        {
            int left = off > 0 ? 1 : 0;
            foreach ((double a, double v) in strewnIn)
            {
                (int x0, int v0) = ((int)Math.Round(a * half * 0.86), (int)Math.Round(v * high));
                for (int j = 0; j < 3; j++)
                    for (int i = 0; i < 3; i++)
                        if (Blossom[j][i] != '.' && on.TryGetValue((x0 + i - 1, v0 + 1 - j), out var p) && !p.Edge) At(x0 + i - 1, v0 + 1 - j, Blossom[j][i] == 'y' ? tone[3] : Within);
            }
            if (facing != Facing.Back && mood != SlimeMood.None) PaintHerFace(facing == Facing.Side ? (int)Math.Round(wide * 0.16) : 0, (int)Math.Round(high * 0.42));
            // Her crown sits a little into her, and sways after her.
            int sways = (t % 8) switch { 2 or 3 => 1, 6 or 7 => 2, _ => 0 };
            PixelCanvas crown = PackedPicture.Of(FlowerDrawings.Stands(FlowerDrawings.Crown + sways));
            int fx = FlowerDrawings.Feet[2 * (FlowerDrawings.Crown + sways)], fy = FlowerDrawings.Feet[2 * (FlowerDrawings.Crown + sways) + 1];
            for (int y = 0; y < crown.Height; y++)
                for (int x = 0; x < crown.Width; x++)
                    if (crown.GetPixel(x, y) is { A: > 0 } c) At(headX + x - fx - left + 1, top - 3 + fy - y, c);
        }

        void PaintHerFace(int x, int level)
        {
            bool shut = mood == SlimeMood.Shut || high <= 12, angry = mood is SlimeMood.Angry or SlimeMood.Gape, turned = x != 0;
            int gap = Math.Max(4, (int)Math.Round(wide * 0.17));
            for (int side = -1; side <= 1; side += 2)
            {
                // The eye turned from us is a pixel narrower.
                int across = turned && side > 0 ? 2 : 3, from = side < 0 ? x - gap - 2 : x + gap - (turned ? 1 : 0), foot = Math.Max(1, level - 3);
                if (shut)
                {
                    for (int i = 0; i < 4; i++) At(from - (side < 0 ? 0 : 1) + i, level, Eye);
                    At(side < 0 ? from - 1 : from + 3, level - 1, Eye);
                }
                else
                {
                    for (int j = 0; j < 5; j++)
                        for (int i = 0; i < across; i++)
                            if (!angry || j < 4 || (side < 0 ? i == 0 : i == across - 1)) At(from + i, foot + j, Eye);
                    At(from + (side < 0 ? 0 : across > 2 ? 1 : 0), foot + 3, Shine, lit: true);
                    At(from + (side < 0 ? 1 : across > 2 ? 2 : 1), foot + 1, tone[2]);
                    // The lid, and two lashes at its outer end.
                    for (int i = 0; i < across; i++) At(from + i, foot + (angry && (side < 0 ? i > 0 : i < across - 1) ? 4 : 5), Lid);
                    int outer = side < 0 ? from - 1 : from + across;
                    At(outer, foot + 5, Eye);
                    if (!turned || side < 0) At(outer + side, foot + 6, Eye);
                }
                // Cheeks.
                for (int i = 0; i < 3; i++)
                    if (on.TryGetValue((from + side + i, foot - 2), out var p) && !p.Edge) At(from + side + i, foot - 2, Cheek);
            }
            int mouth = level - 5;
            if (mouth <= 0) return;
            if (mood == SlimeMood.Gape)
            {
                for (int j = 0; j < 4; j++)
                    for (int i = -2 + (j == 3 ? 1 : 0); i < 4 - (j == 3 ? 1 : 0); i++) At(x + i, mouth + 1 - j, Eye);
                return;
            }
            // Small, and turned down at one end: she is not amused.
            At(x, mouth, Lid);
            At(x + 1, mouth, Lid);
            At(x + (angry ? -1 : 2), mouth + (angry ? -1 : 1), Lid);
            if (angry) At(x + 2, mouth - 1, Lid);
        }
    }
}
