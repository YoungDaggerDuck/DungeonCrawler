// The player's layers (decision 0177): whatever they wear is put together from pieces, and looks to the pixel as it did before there were nine of them. The owner, 27 December 2026: "I don't want to change the look of ANYTHING or any animation by implementing this! Just want it to be scalable but look as it
// does now!" So every outfit of that day is laid together here from every side, in every pose, walking while it strikes, bathing, and held against a hash that was taken from the four layers there were before (tests/Golden/figures.txt).
// It was taken again on 29 December 2026, when a torch came to be held close to the body and a pick over the head: every other pose was as it was, each by its own hash.

using System.Text;
using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Sim;

namespace Tests.Game;

public static class FigureLayersTests
{
    static readonly ushort[] Heads = [Items.None, Items.BlossomHat, Items.MossHood, Items.GlowcapCrown, Items.FishersHat, Items.FlowerWreath, Items.CaptainsHat], Bodies = [Items.None, Items.BlossomRobe, Items.MossTunic],
        Legs = [Items.None, Items.BlossomSandals, Items.MossLeggings, Items.Waders];

    /// <summary>Every outfit there was on 27 December 2026, with a name each.</summary>
    static IEnumerable<(string Name, FigureLook Look)> Outfits()
    {
        yield return ("bathing", FigureLook.Bathing);
        foreach (ushort head in Heads)
            foreach (ushort body in Bodies)
                foreach (ushort legs in Legs)
                    foreach (bool ravens in new[] { false, true })
                        yield return ($"{NameOf(head)} {NameOf(body)} {NameOf(legs)}{(ravens ? " ravens" : "")}", FigureLook.Wearing(head, body, legs, ravens));
        static string NameOf(ushort item) => item == Items.None ? "own" : Items.Of(item).Name;
    }

    static ulong Mixed(ulong h, ulong value) => (h ^ value) * 1099511628211UL;

    static ulong Mixed(ulong h, Picture? picture)
    {
        if (picture == null) return Mixed(h, 7);
        h = Mixed(Mixed(Mixed(Mixed(h, (ulong)picture.Width), (ulong)picture.Height), (ulong)(picture.OriginX + 100)), (ulong)(picture.OriginY + 100));
        foreach (uint pixel in picture.Colour.Pixels) h = Mixed(h, pixel);
        return h;
    }

    // Everything one is seen in while wearing this: standing, walking, striking, holding, sitting; the upper part of a use over legs that walk, lifted as a step lifts it; and the fist closed round what is held.
    static ulong HashOf(FigureParts parts, FigureLook look)
    {
        ulong h = 14695981039346656037UL;
        // In the hot spring they are only ever seen from the front, their eyes shut.
        if (look == FigureLook.Bathing) return Mixed(h, parts.Whole(look, Heading.South, FigurePose.Shut, FigurePose.Shut));
        foreach (Heading heading in Enum.GetValues<Heading>())
        {
            for (FigurePose pose = FigurePose.Stand; pose <= FigurePose.SitDrink; pose++)
            {
                // (How they shoot is held by rules of its own, and how they dig beside rock: BowTests, StrokeTests.)
                if (pose is >= FigurePose.Nock and <= FigurePose.Aim4 or >= FigurePose.Dig and <= FigurePose.Peck4) continue;
                h = Mixed(h, parts.Whole(look, heading, pose, pose));
                h = Mixed(h, parts.Head(look, heading, pose));
                if (pose is >= FigurePose.Blow and <= FigurePose.Draw) h = Mixed(h, parts.Fist(look, heading, pose, pose));
            }
            foreach (FigurePose pose in (ReadOnlySpan<FigurePose>)[FigurePose.Blow3, FigurePose.Out, FigurePose.Draw, FigurePose.Bear])
                for (int step = 0; step < 8; step++) h = Mixed(h, parts.Whole(look, heading, pose, FigurePose.Walk + step, step % 4 != 0 ? 1 : 0));
        }
        return h;
    }

    [Test]
    public static void EveryOutfitLooksAsItDid()
    {
        var parts = new FigureParts();
        (string Name, FigureLook Look)[] outfits = [.. Outfits()];
        var lines = new string[outfits.Length];
        Parallel.For(0, outfits.Length, k => lines[k] = $"{HashOf(parts, outfits[k].Look):x16}  {outfits[k].Name}");
        string now = string.Join('\n', lines) + "\n";
        Directory.CreateDirectory(Repo.PathOf("build", "golden"));
        File.WriteAllText(Repo.PathOf("build", "golden", "figures.txt"), now);
        string[] was = File.ReadAllText(Repo.PathOf("tests", "Golden", "figures.txt"), Encoding.UTF8).Split('\n', StringSplitOptions.RemoveEmptyEntries);
        string[] differ = [.. was.Except(lines).Select(l => l[18..])];
        Check.Equal(outfits.Length, was.Length, "As many outfits are kept as there were.");
        Check.That(differ.Length == 0, $"Every outfit looks to the pixel as it is kept; {differ.Length} do not, first {(differ.Length > 0 ? differ[0] : "")}.");
    }

    [Test]
    public static void SkinHairAndEyesAreColoursAndNoPictures()
    {
        var parts = new FigureParts();
        // Whatever they wear, another skin, other hair and other eyes change the colour of some pixels and the shape of none; and each changes only what is of it.
        foreach ((string name, FigureLook look) in Outfits().Where((_, k) => k % 7 == 1))
            foreach (Heading heading in Enum.GetValues<Heading>())
            {
                Picture own = parts.Whole(look, heading, FigurePose.Stand, FigurePose.Stand);
                for (int k = 0; k < 3; k++)
                {
                    FigureLook other = k == 0 ? look with { Skin = 3 } : k == 1 ? look with { HairColour = 2 } : look with { Eyes = 6 };
                    Picture seen = parts.Whole(other, heading, FigurePose.Stand, FigurePose.Stand);
                    Check.That(seen.Width == own.Width && seen.Height == own.Height && seen.OriginX == own.OriginX && seen.OriginY == own.OriginY, $"In {name}, {heading}: of another colour they are the same shape.");
                    int changed = 0;
                    for (int i = 0; i < seen.Colour.Pixels.Length; i++)
                    {
                        Check.Equal(own.Colour.Pixels[i] == 0, seen.Colour.Pixels[i] == 0, $"In {name}, {heading}: the same pixels are theirs.");
                        if (own.Colour.Pixels[i] != seen.Colour.Pixels[i]) changed++;
                    }
                    if (k == 2) Check.That(heading == Heading.North ? changed == 0 : changed is > 0 and < 10, $"In {name}, {heading}: other eyes are {changed} pixels, and none from behind.");
                    if (k == 1 && heading == Heading.North && (look.Hat == 0 || FigureDrawings.Names[(int)FigureLayer.Hat][look.Hat] is "crown" or "wreath")) Check.That(changed > 8, $"In {name}: from behind their hair is another ({changed} pixels).");
                }
            }
        Check.That(FigureDrawings.Skins.Length > 3 && FigureDrawings.Hairs.Length > 3 && FigureDrawings.Eyes.Length > 3, "There are some of each.");
    }

    [Test]
    public static void EverythingWornIsAPieceThatIsThere()
    {
        // A line of the table names its pieces, and each is another picture than their own, from every side.
        var parts = new FigureParts();
        foreach (FigureWear wear in FigureWears.All)
            foreach (Heading heading in Enum.GetValues<Heading>())
                Check.That(!parts.Whole(FigureLook.Player.With(wear.Item), heading, FigurePose.Stand, FigurePose.Stand).Colour.SamePixels(parts.Whole(FigureLook.Player, heading, FigurePose.Stand, FigurePose.Stand).Colour), $"{Items.Of(wear.Item).Title} is seen on them from the {heading}.");
        foreach (ItemKind kind in Items.All.Where(k => k.Wear is Wear.Head or Wear.Body or Wear.Legs)) Check.That(FigureWears.Of(kind.Id) != null, $"{kind.Title} is worn, so it has a line in FigureWears.");
        bool refused = false;
        try { FigureWears.Number(FigureLayer.Hat, "bowler"); }
        catch (InvalidOperationException wrong) { refused = wrong.Message.Contains("bowler") && wrong.Message.Contains("tricorn"); }
        Check.That(refused, "A name nobody wrote out is refused, with the names there are.");
    }

    [Test]
    public static void AnyPieceGoesWithAnyOther()
    {
        // What nobody has worn together yet: every hat over free hair's forms, every pair of boots with every pair of leggings, every scarf with every coat, with a pack and without. There is no hole between two layers, and nothing hangs in the air. Saved to be looked at: build/shots/figure/mixed.png.
        var parts = new FigureParts();
        byte Of(FigureLayer layer, int k) => (byte)(k % FigureDrawings.Names[(int)layer].Length);
        const int across = 12, cell = 48, high = 56;
        var looks = new List<FigureLook>();
        for (int k = 0; k < 4 * across; k++)
            looks.Add(new FigureLook(Feet: Of(FigureLayer.Feet, k), Legs: Of(FigureLayer.Legs, k / 4 + k), Body: (byte)(k / 2 % 3), Neck: k % 5 == 4 ? FigureLook.None : Of(FigureLayer.Neck, k + 1), Pack: k % 3 == 2 ? FigureLook.None : (byte)0, Hat: (byte)(k % 9 == 8 ? FigureLook.None : k % 9), Skin: (byte)(k % 5), HairColour: (byte)(k % 6), Eyes: (byte)(k % 11)));
        var sheet = new PixelCanvas(across * cell, 4 * 4 * high);
        sheet.Fill(Rgba.Hex("#5b6a4a"));
        for (int k = 0; k < looks.Count; k++)
            foreach (Heading heading in Enum.GetValues<Heading>())
            {
                FigureLook look = looks[k].Hat == 4 ? looks[k] with { Hat = 0 } : looks[k];
                Picture whole = parts.Whole(look, heading, FigurePose.Walk + k % 8, FigurePose.Walk + k % 8);
                sheet.DrawImage(whole.Colour, k % across * cell + cell / 2 - whole.OriginX, (k / across * 4 + (int)heading) * high + high - 6 - whole.OriginY);
                Check.Equal(1, PiecesOf(whole.Colour), $"{look}, {heading}: they are one piece.");
            }
        Repo.SaveShot("figure/mixed.png", Pixels.Enlarged(sheet, 2));
    }

    // How many separate patches of more than three pixels a picture is, corners joining.
    static int PiecesOf(PixelCanvas picture)
    {
        var seen = new bool[picture.Width * picture.Height];
        int pieces = 0;
        for (int start = 0; start < seen.Length; start++)
        {
            if (seen[start] || picture.Pixels[start] == 0) continue;
            var todo = new Stack<int>([start]);
            seen[start] = true;
            int size = 0;
            while (todo.TryPop(out int at))
            {
                size++;
                for (int dy = -1; dy <= 1; dy++)
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        int x = at % picture.Width + dx, y = at / picture.Width + dy, i = y * picture.Width + x;
                        if (x < 0 || y < 0 || x >= picture.Width || y >= picture.Height || seen[i] || picture.Pixels[i] == 0) continue;
                        seen[i] = true;
                        todo.Push(i);
                    }
            }
            if (size > 3) pieces++;
        }
        return pieces;
    }
}
