// The trees' pictures (decision 0276, which amends 0090, 0103 and 0135; Art/ObjectArt.Trees.cs): each has its shapes and stands on its foot, none has a line round it, and each is lit from the upper left and deep below.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Rendering;
using Tests.Support;

namespace Tests.Game;

public static class TreeArtTests
{
    // Each kind of tree, and how broad and how high it may be.
    static readonly (ushort Kind, int Designs, int WideLeast, int WideMost, int HighLeast, int HighMost)[] kinds =
    [
        (Tiles.LeafTree, 3, 64, 80, 74, 86), (Tiles.Birch, 3, 44, 56, 76, 88), (Tiles.GoldenBirch, 3, 44, 56, 76, 88), (Tiles.BlossomTree, 3, 66, 82, 80, 92), (Tiles.BareTree, 3, 58, 78, 74, 88), (Tiles.Greatfern, 8, 50, 60, 54, 64),
        (Tiles.Spruce, 4, 30, 46, 56, 74), (Tiles.YoungTree, 4, 28, 50, 34, 48), (Tiles.YoungSpruce, 3, 22, 32, 30, 46), (Tiles.AmberTree, 3, 64, 80, 74, 86),
        (Tiles.SnowyTree, 3, 64, 80, 74, 86), (Tiles.MossyTree, 3, 64, 80, 74, 86), (Tiles.AppleTree, 2, 64, 80, 74, 86), (Tiles.PearTree, 2, 64, 80, 74, 86), (Tiles.PlumTree, 2, 64, 80, 74, 86),
    ];

    [Test]
    public static void EveryTreeHasItsShapesAndStandsOnItsFoot()
    {
        foreach ((ushort kind, int designs, int wideLeast, int wideMost, int highLeast, int highMost) in kinds)
        {
            string name = Tiles.Of(kind).Name;
            Check.Equal(designs, ObjectArt.Designs(kind), $"The {name} has {designs} designs.");
            Check.That(ObjectArt.Frames(kind) == 1 && ObjectArt.Mirrors(kind) == 1, $"The {name} has one picture a design and is never mirrored.");
            for (int design = 0; design < designs; design++)
            {
                Picture tree = ObjectArt.Paint(kind, design);
                (int wide, int high) = BoxOf(tree.Colour);
                Console.WriteLine($"    {name} {design + 1}: {wide} by {high}");
                Check.That(wide >= wideLeast && wide <= wideMost && high >= highLeast && high <= highMost, $"Design {design + 1} of the {name} is {wideLeast} to {wideMost} across and {highLeast} to {highMost} high ({wide} by {high}).");
                Check.That(Enumerable.Range(-3, 7).Any(d => tree.Colour.GetPixel(tree.OriginX + d, tree.OriginY - 8).A > 0), $"Design {design + 1} of the {name} stands on its trunk's foot.");
                Check.That(Math.Max(tree.OriginX, tree.Width - tree.OriginX) <= WorldRenderer.SideMargin * Look.TS, $"The {name} reaches no further to a side than the renderer looks for what stands.");
                Check.That(tree.Ground != null == (kind == Tiles.BlossomTree), $"Only what has fallen from a cherry lies round a tree's foot, and the {name} brings nothing else (decision 0194).");
                Check.That(kind is Tiles.YoungTree or Tiles.YoungSpruce || WorldRenderer.HidesThem(kind, tree), $"The {name} is tall enough to be seen through while the player stands behind it.");
                Check.That(tree.Colour.Pixels.ToArray().All(p => p == 0 || p >> 24 == 255), "Every pixel of it is wholly there or not.");
                for (int other = design + 1; other < designs; other++)
                    Check.That(!Pixels.Equal(tree.Colour, ObjectArt.Paint(kind, other).Colour), $"Designs {design + 1} and {other + 1} of the {name} differ.");
            }
        }
    }

    [Test]
    public static void NoTreeHasALineRoundIt()
    {
        // (What they were drawn from had one: its outermost pixels were some forty steps of light under those beside them, all round. Theirs is one tone of its own ramp deeper than what it goes round, and only away from the light: the owner, 1 January 2027, "a subtle outline (where it makes sense!)".)
        foreach ((ushort kind, int designs, _, _, _, _) in kinds)
            for (int design = 0; design < designs; design++)
            {
                PixelCanvas tree = ObjectArt.Paint(kind, design).Colour;
                (double edge, double within, double lit, double away) = (0, 0, 0, 0);
                (int edges, int lits, int aways) = (0, 0, 0);
                for (int y = 0; y < tree.Height * 3 / 5; y++)
                    for (int x = 0; x < tree.Width; x++)
                    {
                        if (!On(tree, x, y)) continue;
                        bool up = !On(tree, x, y - 1) || !On(tree, x - 1, y), down = !On(tree, x, y + 1) || !On(tree, x + 1, y);
                        if (!up && !down) continue;
                        // The pixel two farther in, away from what is open.
                        int dx = !On(tree, x - 1, y) ? 2 : !On(tree, x + 1, y) ? -2 : 0, dy = !On(tree, x, y - 1) ? 2 : !On(tree, x, y + 1) ? -2 : 0;
                        if (!On(tree, x + dx, y + dy)) continue;
                        double light = Light(tree.GetPixel(x, y));
                        (edge, within, edges) = (edge + light, within + Light(tree.GetPixel(x + dx, y + dy)), edges + 1);
                        if (up && !down) (lit, lits) = (lit + light, lits + 1);
                        else if (down && !up) (away, aways) = (away + light, aways + 1);
                    }
                string name = $"{Tiles.Of(kind).Name} {design + 1}";
                Console.WriteLine($"    {name}: its edge {edge / edges:F0}, within it {within / edges:F0}; toward the light {lit / lits:F0}, away from it {away / aways:F0}");
                Check.That(edge / edges > within / edges * 0.68, $"The edge of {name} is no darker than what it goes round ({edge / edges:F0}, {within / edges:F0}).");
                Check.That(lit / lits > away / aways + 4, $"The edge of {name} is the lighter where it looks to the light ({lit / lits:F0}, {away / aways:F0}).");
            }
    }

    [Test]
    public static void ACrownIsLightAboveAndDeepBelow()
    {
        foreach (ushort kind in new[] { Tiles.LeafTree, Tiles.Birch, Tiles.GoldenBirch, Tiles.BlossomTree, Tiles.AmberTree, Tiles.YoungTree, Tiles.Spruce })
            for (int design = 0; design < ObjectArt.Designs(kind); design++)
            {
                PixelCanvas tree = ObjectArt.Paint(kind, design).Colour;
                Picture whole = ObjectArt.Paint(kind, design);
                (double over, double under, double west, double east) = (0, 0, 0, 0);
                (int overs, int unders, int wests, int easts) = (0, 0, 0, 0);
                for (int x = 0; x < tree.Width; x++)
                {
                    // To the sides of its trunk: the first twelve pixels of a column from above, and the last four of it, where leaves hang out of the crown.
                    if (Math.Abs(x - whole.OriginX) < 11) continue;
                    int[] rows = [.. Enumerable.Range(0, tree.Height).Where(y => On(tree, x, y))];
                    if (rows.Length < 20) continue;
                    foreach (int y in rows[..12]) (over, overs) = (over + Light(tree.GetPixel(x, y)), overs + 1);
                    foreach (int y in rows[^4..]) (under, unders) = (under + Light(tree.GetPixel(x, y)), unders + 1);
                    foreach (int y in rows)
                        if (x < tree.Width * 2 / 5) (west, wests) = (west + Light(tree.GetPixel(x, y)), wests + 1);
                        else if (x > tree.Width * 3 / 5) (east, easts) = (east + Light(tree.GetPixel(x, y)), easts + 1);
                }
                string name = $"{Tiles.Of(kind).Name} {design + 1}";
                Console.WriteLine($"    {name}: above {over / overs:F0}, below {under / unders:F0}; west {west / wests:F0}, east {east / easts:F0}");
                Check.That(west / wests > east / easts + 6, $"The side of {name} that looks to the light is the lighter.");
                if (kind != Tiles.Spruce) Check.That(over / overs > under / unders, $"The top of {name} is lighter than what lies under it.");
            }
    }

    [Test]
    public static void ABareCherryIsTheOneThatWasInBloom()
    {
        // Gathered and in bloom again, it stays the same tree: the same trunk, tile for tile.
        Check.Equal(ObjectArt.Designs(Tiles.BlossomTree), ObjectArt.Designs(Tiles.BareTree), "A cherry has a bare tree of its own for each of its designs.");
        for (int design = 0; design < ObjectArt.Designs(Tiles.BlossomTree); design++)
        {
            Picture bloom = ObjectArt.Paint(Tiles.BlossomTree, design), bare = ObjectArt.Paint(Tiles.BareTree, design);
            for (int up = 4; up < 12; up++)
                for (int x = -12; x <= 12; x++)
                    Check.That(At(bloom, x, up) == At(bare, x, up), $"The trunk of the cherry {design + 1} is the same in bloom and bare ({x} across, {up} up).");
        }

        static Rgba At(Picture p, int x, int up) => On(p.Colour, p.OriginX + x, p.OriginY - up) ? p.Colour.GetPixel(p.OriginX + x, p.OriginY - up) : new Rgba(0, 0, 0, 0);
    }

    static bool On(PixelCanvas p, int x, int y) => x >= 0 && y >= 0 && x < p.Width && y < p.Height && p.GetPixel(x, y).A > 0;

    static double Light(Rgba c) => 0.299 * c.R + 0.587 * c.G + 0.114 * c.B;

    // The box of what a picture holds: its width and height in pixels that are there.
    static (int Width, int Height) BoxOf(PixelCanvas picture)
    {
        int x0 = picture.Width, x1 = -1, y0 = picture.Height, y1 = -1;
        for (int y = 0; y < picture.Height; y++)
            for (int x = 0; x < picture.Width; x++)
                if (picture.GetPixel(x, y).A > 0) (x0, x1, y0, y1) = (Math.Min(x0, x), Math.Max(x1, x), Math.Min(y0, y), Math.Max(y1, y));
        return (x1 - x0 + 1, y1 - y0 + 1);
    }
}
