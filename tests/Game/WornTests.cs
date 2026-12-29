// What is worn, as it is seen on the explorer (decision 0138; the owner, 23 December 2026: "Maybe an armor set or something", and "New armor way better than old! Fix old in a better style like the new one!"): every piece there is changes how they look, any
// goes with any other, in every way they stand, walk, strike, carry a flame, cheer and sit. A sheet of it all is build/shots/worn.png.

using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Sim;

namespace Tests.Game;

public static class WornTests
{
    static readonly (string Name, ushort Head, ushort Body, ushort Legs, bool Ravens)[] Ways =
    [
        ("nothing", 0, 0, 0, false), ("the hat", Items.BlossomHat, 0, 0, false), ("hat and robe", Items.BlossomHat, Items.BlossomRobe, 0, false), ("the Blossom set", Items.BlossomHat, Items.BlossomRobe, Items.BlossomSandals, false),
        ("the moss set", Items.MossHood, Items.MossTunic, Items.MossLeggings, false), ("the crown and a robe", Items.GlowcapCrown, Items.BlossomRobe, Items.MossLeggings, false), ("a tunic alone", 0, Items.MossTunic, 0, false),
        ("the cloak of ravens", 0, 0, 0, true), ("and with the moss set", Items.MossHood, Items.MossTunic, Items.MossLeggings, true), ("and with the Blossom set", Items.BlossomHat, Items.BlossomRobe, Items.BlossomSandals, true),
        ("copper", Items.CopperHelmet, Items.CopperBreastplate, Items.CopperLeggings, false), ("bronze", Items.BronzeHelmet, Items.BronzeBreastplate, Items.BronzeLeggings, false), ("a helmet of copper and their own coat", Items.CopperHelmet, 0, 0, false), ("bronze under a straw hat", Items.BlossomHat, Items.BronzeBreastplate, 0, false),
        ("the tunic and leggings of bronze", 0, Items.MossTunic, Items.BronzeLeggings, false), ("bronze under the cloak", Items.BronzeHelmet, Items.BronzeBreastplate, Items.BronzeLeggings, true),
    ];

    [Test]
    public static void EveryPieceIsSeenOnWhoeverWearsIt()
    {
        var plain = new ArtLibrary();
        foreach (ItemKind kind in Items.All)
        {
            if (kind.Wear is not (Wear.Head or Wear.Body or Wear.Legs) && !kind.Ravens) continue;
            FigureLook look = kind.Ravens ? FigureLook.Wearing(0, 0, 0, ravens: true) : FigureLook.Wearing(kind.Wear == Wear.Head ? kind.Id : (ushort)0, kind.Wear == Wear.Body ? kind.Id : (ushort)0, kind.Wear == Wear.Legs ? kind.Id : (ushort)0);
            foreach (Heading heading in Enum.GetValues<Heading>())
                Check.That(!plain.Figure(look, heading).Colour.SamePixels(plain.Figure(FigureLook.Player, heading).Colour), $"{kind.Title} is seen on them from the {heading}.");
        }
    }

    [Test]
    public static void UnderTheCloakNeitherPackNorScarfIsSeen()
    {
        // The owner, 25 December 2026: "we dont show bedroom or backpack when cloak is worn! Same with scarf actually". The bedroll is the one green thing on whoever wears a coat, the scarf's end the one red thing seen from behind.
        var art = new ArtLibrary();
        static int Many(Picture picture, Func<Rgba, bool> of)
        {
            int many = 0;
            for (int y = 0; y < picture.Colour.Height; y++)
                for (int x = 0; x < picture.Colour.Width; x++)
                    if (picture.Colour.GetPixel(x, y) is { A: > 0 } c && of(c)) many++;
            return many;
        }
        static bool Green(Rgba c) => c.G > c.R + 12 && c.G > c.B + 24;
        static bool Red(Rgba c) => c.R > 170 && c.G < 100 && c.B < 100;
        FigureLook coat = FigureLook.Wearing(0, 0, 0), cloak = FigureLook.Wearing(0, 0, 0, ravens: true);
        Check.That(Many(art.Figure(coat, Heading.North), Green) > 8 && Many(art.Figure(coat, Heading.North), Red) > 4, "Without it both are seen from behind.");
        foreach (Heading heading in Enum.GetValues<Heading>())
            for (FigurePose pose = FigurePose.Stand; pose < FigurePose.Walk + 8; pose++)
            {
                Check.Equal(0, Many(art.Figure(cloak, heading, pose), Green), $"No bedroll from the {heading}, {pose}.");
                if (heading == Heading.North) Check.That(Many(art.Figure(cloak, heading, pose), Red) < 3, $"No scarf from behind, {pose}: the edge of a mitten at the most.");
            }
    }

    [Test]
    public static void ASheetOfThemAll()
    {
        var art = new ArtLibrary();
        const int cell = 46, high = 54;
        var sheet = new PixelCanvas(cell * 17, high * Ways.Length);
        Span<uint> ground = sheet.Edit();
        for (int i = 0; i < ground.Length; i++) ground[i] = new Rgba(104, 140, 84).Packed;
        for (int j = 0; j < Ways.Length; j++)
        {
            FigureLook look = FigureLook.Wearing(Ways[j].Head, Ways[j].Body, Ways[j].Legs, Ways[j].Ravens);
            int column = 0;
            void Show(Picture picture)
            {
                int x = column++ * cell + cell / 2 - picture.OriginX, y = j * high + high - 7 - picture.OriginY;
                Lay(sheet, picture.Colour, x, y);
                if (picture.Glow != null) Lay(sheet, picture.Glow, x, y);
            }
            foreach (Heading heading in Enum.GetValues<Heading>()) Show(art.Figure(look, heading));
            Show(art.Figure(look, Heading.South, FigurePose.Walk));
            Show(art.Figure(look, Heading.East, FigurePose.Walk));
            Show(art.Figure(look, Heading.West, FigurePose.Walk4));
            foreach (FigurePose pose in (ReadOnlySpan<FigurePose>)[FigurePose.Blow1, FigurePose.Blow6]) Show(art.Figure(look, Heading.East, pose));
            Show(art.Figure(look, Heading.South, FigurePose.Blow4));
            foreach ((Heading heading, int step) in (ReadOnlySpan<(Heading, int)>)[(Heading.South, -1), (Heading.East, -1), (Heading.West, 0), (Heading.North, 2)])
            {
                int at = column * cell + cell / 2, up = step == 2 ? 1 : 0;
                Show(art.Bearing(look, heading, step >= 0 ? FigurePose.Walk + step : FigurePose.Bear, up));
                (int fx, int fy) = FigureArt.FlameAt(art.Figures, look, heading);
                Lay(sheet, art.CarriedFlame(j, heading == Heading.West ? 2 : 0), at + fx - FigureArt.FlameX, j * high + high - 7 + fy - up - FigureArt.FlameHeight);
            }
            Show(art.Figure(look, Heading.South, FigurePose.Cheer));
            Show(art.Figure(look, Heading.South, FigurePose.Sit));
            Show(art.Figure(look, Heading.East, FigurePose.SitDrink));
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
