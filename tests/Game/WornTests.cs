// What is worn, as it is seen on the explorer (decision 0138; the owner, 23 December 2026: "Maybe an armor set or something", and "New armor way better than old! Fix old in a better style like the new one!"): every piece there is changes how they look, any
// goes with any other, in every way they stand, walk, strike, carry a flame, cheer and sit. A sheet of it all is build/shots/worn.png.

using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;

namespace Tests.Game;

public static class WornTests
{
    static readonly (string Name, ushort Head, ushort Body, ushort Legs)[] Ways =
    [
        ("nothing", 0, 0, 0), ("the hat", Items.BlossomHat, 0, 0), ("hat and robe", Items.BlossomHat, Items.BlossomRobe, 0), ("the Blossom set", Items.BlossomHat, Items.BlossomRobe, Items.BlossomSandals),
        ("the moss set", Items.MossHood, Items.MossTunic, Items.MossLeggings), ("the crown and a robe", Items.GlowcapCrown, Items.BlossomRobe, Items.MossLeggings), ("a tunic alone", 0, Items.MossTunic, 0),
    ];

    [Test]
    public static void EveryPieceIsSeenOnWhoeverWearsIt()
    {
        var plain = new ArtLibrary();
        foreach (ItemKind kind in Items.All)
        {
            if (kind.Wear is not (Wear.Head or Wear.Body or Wear.Legs)) continue;
            FigureLook look = plain.Dressed(kind.Wear == Wear.Head ? kind.Id : (ushort)0, kind.Wear == Wear.Body ? kind.Id : (ushort)0, kind.Wear == Wear.Legs ? kind.Id : (ushort)0);
            foreach (Facing facing in Enum.GetValues<Facing>())
                Check.That(!plain.Figure(look, facing).Pixels.SequenceEqual(plain.Figure(FigureLook.Player, facing).Pixels), $"{kind.Title} is seen on them from the {facing}.");
        }
    }

    [Test]
    public static void ASheetOfThemAll()
    {
        var art = new ArtLibrary();
        const int cell = 34, high = 40;
        var sheet = new PixelCanvas(cell * 17, high * Ways.Length);
        Span<uint> ground = sheet.Edit();
        for (int i = 0; i < ground.Length; i++) ground[i] = new Rgba(104, 140, 84).Packed;
        for (int j = 0; j < Ways.Length; j++)
        {
            FigureLook look = art.Dressed(Ways[j].Head, Ways[j].Body, Ways[j].Legs);
            int column = 0;
            void Show(PixelCanvas picture, int feetX, int feetY, PixelCanvas? over = null)
            {
                int x = column++ * cell + cell / 2 - feetX, y = j * high + high - 5 - feetY;
                Lay(sheet, picture, x, y);
                if (over != null) Lay(sheet, over, x, y);
            }
            foreach (Facing facing in Enum.GetValues<Facing>()) Show(art.Figure(look, facing), FigureArt.FeetX, FigureArt.FeetY);
            Show(art.Walking(look, Facing.Front, 0), FigureArt.FeetX, FigureArt.FeetY);
            Show(art.Walking(look, Facing.Side, 0), FigureArt.FeetX, FigureArt.FeetY);
            Show(art.Walking(look, Facing.Side, 2, true), FigureArt.FeetX, FigureArt.FeetY);
            foreach (int arm in (ReadOnlySpan<int>)[1, 5]) Show(art.Using(look, Facing.Side, arm), FigureArt.UseFeetX, FigureArt.UseFeetY);
            Show(art.Using(look, Facing.Front, 4), FigureArt.UseFeetX, FigureArt.UseFeetY);
            foreach ((Facing facing, int step, bool west) in (ReadOnlySpan<(Facing, int, bool)>)[(Facing.Front, -1, false), (Facing.Side, -1, false), (Facing.Side, 0, true), (Facing.Back, 2, false)])
            {
                int at = column * cell + cell / 2;
                Picture bears = art.Bearing(look, facing, step, west);
                Show(bears.Colour, bears.OriginX, bears.OriginY, bears.Glow);
                (int fx, int fy) = FigureArt.FlameAt(look, facing);
                Lay(sheet, art.CarriedFlame(j, facing == Facing.Side && step >= 0 ? 2 : 0), at + (west ? -fx - 1 : fx) - FigureArt.FlameX, j * high + high - 5 + fy - FigureArt.FlameHeight);
            }
            Show(art.Cheering(look), FigureArt.UseFeetX, FigureArt.UseFeetY);
            Show(art.Sitting(look), FigureArt.FeetX, FigureArt.FeetY - FigureArt.Folded);
        }
        Repo.SaveShot("worn.png", sheet);
    }

    // Lays a picture over another, as much of each pixel as there is of it.
    static void Lay(PixelCanvas into, PixelCanvas picture, int x, int y)
    {
        for (int j = 0; j < picture.Height; j++)
            for (int i = 0; i < picture.Width; i++)
            {
                uint p = picture.GetPacked(i, j);
                if (p >> 24 == 0 || (uint)(x + i) >= (uint)into.Width || (uint)(y + j) >= (uint)into.Height) continue;
                Rgba under = into.GetPixel(x + i, y + j);
                double left = 1 - (p >> 24) / 255.0;
                into.SetPixel(x + i, y + j, new Rgba((byte)Math.Min(255, (p & 255) + under.R * left), (byte)Math.Min(255, (p >> 8 & 255) + under.G * left), (byte)Math.Min(255, (p >> 16 & 255) + under.B * left)));
            }
    }
}
