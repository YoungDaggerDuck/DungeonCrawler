// The art lab as tests (tools/ArtLab; docs/art/process.md): the art keeps the owner's rules, and no group of it
// scores worse against the reference pictures than it was pinned at (docs/art/scores.json). The lab's report
// and sheets are written to build/artlab on every run: open them.
//
// The plain test measures terrain and things, which need no window. The GPU test adds whole screens of the
// running game, which only a window can make, and measures them against the references' screens.

using ArtLab;
using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Art.Terrain;
using Game.Client;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Worlds;

namespace Tests.Game;

public static class ArtLabTests
{
    static void Hold(LabResult result)
    {
        Pinned? pinned = Pinned.Load();
        Report.Write(result, Repo.PathOf("build", "artlab"), pinned);
        foreach (RuleResult rule in result.Rules)
            Check.That(rule.Passed, $"{rule.What} ({rule.Detail})");
        Check.That(pinned != null, "Scores have been pinned (tools/artlab.sh --pin).");
        foreach ((string group, double now, double was) in pinned!.Worse(result))
            Check.Fail($"The {group} art scores {now:0.00} against the references, worse than the {was:0.00} it was pinned at. " +
                       "Open build/artlab/report.md to see which measure moved; pin again only if the art is truly better.");
    }

    [Test]
    public static void TheArtKeepsItsRulesAndItsPinnedScores()
    {
        LabResult result = Lab.Run(Subjects.Ours(), Subjects.References());
        Check.That(result.Groups.ContainsKey("terrain") && result.Groups.ContainsKey("creatures"), "Terrain and creatures are both measured.");
        // The meadow's light lies in pools as the owner's does (decision 0085): the lit screen, trees, their dappled shade
        // and the rays with it, is as uneven as the owner's screens and edges are (since art round 25 the pools are the
        // trees' shade more than shade over bare grass, MeadowLightTests.AMeadowsLightLiesInPools).
        Reading pools = result.Readings.Single(r => r.Subject.Name == "meadow-screen" && r.Measure.Name == "pool-contrast");
        Check.That(pools.Target is { } span && pools.Value >= span.Low && pools.Value <= span.High,
            $"Our lit meadow's light lies in pools as the owner's does ({pools.Value:F2} against {pools.Target?.Low:F2} to {pools.Target?.High:F2}).");
        Hold(result);
    }

    [Test]
    public static void TheBiomeSheetShowsEveryBiomeAndABorderOfTheRing()
    {
        List<(string Name, PixelCanvas Picture)> screens = Subjects.Biomes();
        // Every biome of the map: a biome of places is on none (decision 0073), and its places are on the places' sheet.
        BiomeKind[] mapped = [.. Biomes.All.Where(k => k.Zone.Length > 0)];
        Check.Equal(mapped.Length + 1, screens.Count, "The biome sheet has a screen of each biome of the map, and one across a border of the ring.");
        // A band is shown where its own rock is seen, its faces over the cave, not as the black inside rock (the
        // review of milestone 12, S5: the rimstone's inner border showed none, the first area closing in its own rock).
        var plan = new Plan(1);
        for (int b = 0; b < plan.Rules.Biomes.Count; b++)
        {
            if (plan.Rules.Biomes[b].Open != null || plan.Rules.Biomes[b].OfPlaces) continue;
            (int x, int y) = Subjects.BandPlace(plan, b);
            int seen = Subjects.RockSeen(plan, x, y, plan.Rules.Biomes[b].Wall);
            Check.That(seen >= 8, $"The screen of {plan.Rules.Biomes[b].Kind.Title} shows the faces of its rock ({seen} of them, at ({x}, {y})).");
        }
        foreach (BiomeKind kind in mapped)
            Check.That(screens.Any(s => s.Name.StartsWith(kind.Title + ":", StringComparison.Ordinal)), $"The biome sheet shows {kind.Title}.");
        foreach ((string name, PixelCanvas picture) in screens)
        {
            // Unseen rock is black: a screen chosen well shows the cave, not only the inside of the rock.
            int seen = 0;
            for (int y = 0; y < picture.Height; y++)
                for (int x = 0; x < picture.Width; x++)
                {
                    Rgba c = picture.GetPixel(x, y);
                    if (Math.Max(c.R, Math.Max(c.G, c.B)) > 24) seen++;
                }
            double share = seen / (double)(picture.Width * picture.Height);
            Check.That(share >= 0.3, $"The screen '{name}' shows the cave, not only rock ({share:P0} of it is more than black).");
        }
    }

    [Test]
    public static void TheStructureSheetShowsEveryStructureInEveryBiomeItStandsIn()
    {
        List<(string Name, PixelCanvas Picture)> screens = Subjects.Structures();
        foreach (StructureKind kind in Structures.All)
            foreach (StructureSite site in kind.Sites)
            {
                string title = $"{kind.Title} in {Biomes.Named(site.Biome)!.Title}, at";
                Check.That(screens.Any(s => s.Name.StartsWith(title, StringComparison.Ordinal)), $"The structure sheet shows a {kind.Title.ToLowerInvariant()} in {Biomes.Named(site.Biome)!.Title}.");
            }
        foreach ((string name, PixelCanvas picture) in screens)
            Check.That(picture.Width >= Subjects.ScreenWide * 16 && picture.Height >= Subjects.ScreenHigh * 16 + 8, $"The screen '{name}' is at least a screen of the game, larger where its structure is.");
    }

    [Test]
    public static void TheReferencePartsAreThereInEveryGroup()
    {
        List<Subject> references = Subjects.References();
        Check.That(references.Count >= 20, $"The parts of the reference pictures are there ({references.Count}).");
        foreach (string group in Lab.Groups)
            Check.That(references.Any(r => r.Group == group), $"There are reference parts in the group '{group}'.");
        Check.That(references.Where(r => r.Kind == "sprite").All(r => r.Picture.Pixels.ToArray().Any(p => p == 0)), "A reference sprite is cut out of its background.");
    }

    [Test]
    public static void EveryReferencePictureIsTheOneItsManifestNames()
    {
        // The lab's targets come from these pictures. If one is swapped or lost, that must be seen here and
        // not show up as a score that moved for no reason.
        string folder = Repo.PathOf("docs", "art", "references");
        using var manifest = System.Text.Json.JsonDocument.Parse(File.ReadAllText(Path.Combine(folder, "references.json")));
        int count = 0;
        foreach (System.Text.Json.JsonElement picture in manifest.RootElement.GetProperty("pictures").EnumerateArray())
        {
            string file = picture.GetProperty("file").GetString()!;
            string path = Path.Combine(folder, file);
            Check.That(File.Exists(path), $"The reference picture '{file}' is in docs/art/references.");
            byte[] bytes = File.ReadAllBytes(path);
            Check.Equal(picture.GetProperty("bytes").GetInt32(), bytes.Length, $"'{file}' is as long as its manifest says.");
            Check.Equal(picture.GetProperty("sha256").GetString()!, Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(bytes)), $"'{file}' has the SHA-256 its manifest gives.");
            Check.That(Lab.Groups.Contains(picture.GetProperty("group").GetString()), $"'{file}' is in one of the three groups.");
            count++;
        }
        Check.Equal(27, count, "All twenty-seven reference pictures are named: twenty-five of other people's work, and the owner's own two.");
        // Only the owner's own two may be followed closely (decision 0077), and the study (04) is not one of them.
        string[] followed = [.. manifest.RootElement.GetProperty("pictures").EnumerateArray()
            .Where(p => p.TryGetProperty("mayBeFollowedClosely", out System.Text.Json.JsonElement may) && may.GetBoolean()).Select(p => p.GetProperty("file").GetString()!)];
        Check.That(followed.Length == 2 && followed.All(f => f.StartsWith("owner/", StringComparison.Ordinal)), $"Only the owner's own two pictures may be followed closely ({string.Join(", ", followed)}).");

        // Every part the lab measures is cut from a picture the manifest names.
        using var parts = System.Text.Json.JsonDocument.Parse(File.ReadAllText(Path.Combine(folder, "parts.json")));
        foreach (System.Text.Json.JsonElement part in parts.RootElement.GetProperty("parts").EnumerateArray())
        {
            string from = part.GetProperty("picture").GetString()!, name = part.GetProperty("name").GetString()!;
            Check.That(File.Exists(Path.Combine(folder, from)), $"The part '{name}' is cut from a picture that is there ('{from}').");
            Check.That(File.Exists(Path.Combine(folder, "parts", name + ".png")), $"The part '{name}' has been cut out (tools/artlab/prepare_references.py).");
            if (part.TryGetProperty("mask", out _))
                Check.That(File.Exists(Path.Combine(folder, "parts", name + ".mask.png")), $"The mask of the part '{name}' has been cut out.");
        }

        // The parts were cut from parts.json as it is now: the script records the file's SHA-256 beside them, so a box
        // moved and not cut again is seen here, with no Python (what `prepare_references.py --check` says with it).
        using var cut = System.Text.Json.JsonDocument.Parse(File.ReadAllText(Path.Combine(folder, "parts", "cut.json")));
        byte[] partsJson = [.. File.ReadAllBytes(Path.Combine(folder, "parts.json")).Where(b => b != (byte)'\r')];
        Check.Equal(cut.RootElement.GetProperty("partsJson").GetString()!, Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(partsJson)),
            "The parts were cut from parts.json as it is: run tools/artlab/prepare_references.py after changing it, and commit the parts.");
    }

    // The parts of the owner's own pictures with nothing of ours beside them yet (milestone 17). It may only shrink: a
    // part leaves it when its thing is painted and named in Subjects.Beside.
    static readonly string[] NotYetPainted = [];


    [Test]
    public static void EveryOwnerPartHasOursBesideIt()
    {
        List<Subject> references = Subjects.References();
        List<Subject> ours = Subjects.Owner(new ArtLibrary(), references);
        List<string> waiting = Subjects.NotYetPainted(ours, references);
        foreach (string part in waiting)
            Check.That(NotYetPainted.Contains(part), $"The owner's part '{part}' has a thing of ours beside it (Subjects.Beside), or is on the list of those not yet painted.");
        foreach (string part in NotYetPainted)
            Check.That(waiting.Contains(part), $"'{part}' is painted now: take it off the list of those not yet painted, which only shrinks.");
        Console.WriteLine($"    {references.Count(r => r.Kind is "owner-thing" or "owner-grass" or "owner-water") - waiting.Count} of the owner's parts have ours beside them; {waiting.Count} are not yet painted");
        // What is beside a part stands on its foot, inside its canvas, and is the size of the part.
        foreach (Subject mine in ours.Where(o => o.Kind == "owner-thing"))
        {
            Subject theirs = references.First(r => r.Name == mine.Against);
            Check.That(mine.Picture.Width == theirs.Picture.Width && mine.Picture.Height == theirs.Picture.Height, $"Our '{mine.Name}' is painted in a canvas the size of the owner's part.");
            Check.That(mine.Shape != null && Measures.BoxOf(mine.Shape).Width > 0, $"Our '{mine.Name}' has its shape.");
        }
        Check.That(ours.Any(o => o.Kind == "owner-scene" && o.Picture.Width == 480 && o.Picture.Height == 270), "A screen of our meadow, the game's size, is set beside the owner's screens.");
    }

    [Test]
    public static void NoMatchAgainstAStudyReference()
    {
        // Only the owner's own art may be matched (decision 0077). Every other reference, the study of light and
        // foliage among them, is another's work: measured picture by picture, never set beside ours to pull ours to it.
        List<Subject> references = Subjects.References();
        foreach (Subject mine in Subjects.Ours().Where(o => o.Against != null))
        {
            Subject? theirs = references.FirstOrDefault(r => r.Name == mine.Against);
            Check.That(theirs != null && theirs.MayBeFollowedClosely, $"Our '{mine.Name}' is matched against '{mine.Against}', a part of the owner's own pictures.");
        }
        Check.That(references.Where(r => r.MayBeFollowedClosely).All(r => r.Group == "owner") && references.Count(r => r.MayBeFollowedClosely) >= 40,
            "The parts that may be followed closely are the owner's group, and no other.");
        Check.That(!references.First(r => r.Name == "scene-dark-forest").MayBeFollowedClosely, "The study, reference 04, may not be followed closely.");

        // And the lab refuses a match against any other part, should one ever be named.
        var grass = new PixelCanvas(24, 24);
        grass.Fill(new Rgba(80, 140, 60));
        var traced = new Subject("traced", "owner", "owner-thing", grass) { Ours = true, Against = "tree-green" };
        bool refused = false;
        try { Lab.Run([traced], references); }
        catch (InvalidOperationException e) { refused = e.Message.Contains("may not be followed closely", StringComparison.Ordinal); }
        Check.That(refused, "The lab refuses to match ours against a part of a picture that may not be followed closely, with a sentence.");

        // Nor may a part of another's picture be of a kind that ours take their targets from (review 1, S8).
        Check.That(references.Where(r => r.Kind.StartsWith("owner-", StringComparison.Ordinal)).All(r => r.MayBeFollowedClosely), "Every part of an owner's kind is of the owner's own pictures.");
        var study = new Subject("study-grass", "cohesive", "owner-grass", grass);
        refused = false;
        try { Lab.Run([], [.. references, study]); }
        catch (InvalidOperationException e) { refused = e.Message.Contains("may not be followed closely", StringComparison.Ordinal); }
        Check.That(refused, "The lab refuses a part of another's picture given an owner's kind, with a sentence.");
    }

    [Test]
    public static void TheMatchesSeeWhatTheyAreMeantToSee()
    {
        // A thing in its setting: a round crown in three greens on a trunk, on grass of two tones. Its shape is its own pixels.
        static (PixelCanvas Picture, PixelCanvas Shape) Thing(int radius, bool turned, bool flat)
        {
            var picture = new PixelCanvas(48, 48);
            var shape = new PixelCanvas(48, 48);
            Rgba Tone(int r, int g, int b)
            {
                if (flat) (r, g, b) = ((r + 80) / 2, (g + 120) / 2, (b + 60) / 2); // towards one middle tone: half the contrast
                return turned ? new Rgba((byte)b, (byte)r, (byte)g) : new Rgba((byte)r, (byte)g, (byte)b);
            }
            for (int y = 0; y < 48; y++)
                for (int x = 0; x < 48; x++)
                    picture.SetPixel(x, y, (x / 4 + y / 4) % 2 == 0 ? Tone(80, 140, 60) : Tone(90, 150, 60));
            int cy = 40 - radius;
            for (int y = 0; y < 48; y++)
                for (int x = 0; x < 48; x++)
                {
                    int dx = x - 24, dy = y - cy;
                    bool crown = dx * dx + dy * dy <= radius * radius, trunk = Math.Abs(dx) <= 1 && y > cy && y <= 42;
                    if (!crown && !trunk) continue;
                    Rgba c = !crown ? Tone(120, 80, 50) : dx + dy < -radius / 2 ? Tone(170, 210, 70) : dx + dy < radius / 2 ? Tone(60, 130, 50) : Tone(30, 70, 40);
                    picture.SetPixel(x, y, c);
                    shape.SetPixel(x, y, c);
                }
            return (picture, shape);
        }
        static Subject Of(string name, (PixelCanvas Picture, PixelCanvas Shape) thing, bool ours) =>
            new(name, "owner", "owner-thing", thing.Picture) { Ours = ours, Shape = thing.Shape, MayBeFollowedClosely = !ours };
        Subject theirs = Of("theirs", Thing(16, false, false), false);
        double Scored(string match, (PixelCanvas, PixelCanvas) mine)
        {
            Match m = Matches.All.First(x => x.Name == match);
            return m.Score(m.Of(Of("ours", mine, true), theirs)!.Value.Value);
        }
        foreach (string match in new[] { "palette-away", "palette-missed", "tone-spread", "shape-overlap" })
            Check.Near(1.0, Scored(match, Thing(16, false, false)), 1e-9, $"A picture against itself scores 1 by '{match}'.");
        Check.That(Scored("palette-away", Thing(16, true, false)) < 0.5, $"The same picture in another hue is no match by 'palette-away' ({Scored("palette-away", Thing(16, true, false)):F2}).");
        Check.That(Scored("palette-missed", Thing(16, true, false)) < 0.5, $"Nor by 'palette-missed' ({Scored("palette-missed", Thing(16, true, false)):F2}).");
        Check.That(Scored("tone-spread", Thing(16, false, true)) < 0.5, $"The same picture at half its contrast is no match by 'tone-spread' ({Scored("tone-spread", Thing(16, false, true)):F2}).");
        Check.That(Scored("shape-overlap", Thing(8, false, false)) < 0.5, $"The same thing at half the size is no match by 'shape-overlap' ({Scored("shape-overlap", Thing(8, false, false)):F2}).");
        Check.Near(1.0, Scored("palette-away", Thing(8, false, false)), 1e-9, "At half the size its colours are still the owner's.");

        // The shown matches say sizes and sides: ours and theirs.
        (double Value, double? Theirs) width = Matches.All.First(m => m.Name == "width").Of(Of("ours", Thing(8, false, false), true), theirs)!.Value;
        Check.That(width.Value == 17 && width.Theirs == 33, $"The width shown is ours beside theirs ({width.Value} and {width.Theirs}).");
        (double Value, double? Theirs) side = Matches.All.First(m => m.Name == "light-side").Of(Of("ours", Thing(16, false, false), true), theirs)!.Value;
        Check.That(side.Value > 1.5, $"A thing lit from the upper left has a 'light-side' over 1 ({side.Value:F2}).");

        // The scale of a texture: leaves of three pixels are like themselves further along than grain of one.
        var grain = new PixelCanvas(64, 64);
        var leaves = new PixelCanvas(64, 64);
        for (int y = 0; y < 64; y++)
            for (int x = 0; x < 64; x++)
            {
                grain.SetPixel(x, y, new Rgba(60, (byte)(120 + Hash.Below(x, y, 7, 60)), 50));
                leaves.SetPixel(x, y, new Rgba(60, (byte)(120 + Hash.Below(x / 3, y / 3, 7, 60)), 50));
            }
        Measure scale = Measures.All.First(m => m.Name == "texture-scale");
        double ofGrain = scale.Of(new Subject("grain", "owner", "owner-grass", grain))!.Value, ofLeaves = scale.Of(new Subject("leaves", "owner", "owner-grass", leaves))!.Value;
        Check.That(ofGrain < 1 && ofLeaves > 1.2 && ofLeaves < 3, $"Grain of single pixels has a texture scale under 1 ({ofGrain:F2}); leaves three pixels across, of between 1.2 and 3 ({ofLeaves:F2}).");

        // Form (review 1, S1). Grass of noise is no match for grass of leaves, though both lie inside any span wide
        // enough for all the owner's stretches; a thing lit from the lower right is no match for one lit from the upper
        // left; and a crown of noise is no match for a crown of three broad bands.
        Match texture = Matches.All.First(m => m.Name == "texture-off");
        Subject leafy = new("theirs", "owner", "owner-grass", leaves) { MayBeFollowedClosely = true };
        double Grass(PixelCanvas mine) => texture.Score(texture.Of(new Subject("ours", "owner", "owner-grass", mine) { Ours = true, Lit = mine }, leafy)!.Value.Value);
        Check.Near(1.0, Grass(leaves), 1e-9, "Grass against itself scores 1 by 'texture-off'.");
        Check.That(Grass(grain) < 0.5, $"Grass of noise is no match for grass of leaves by 'texture-off' ({Grass(grain):F2}).");

        (PixelCanvas Picture, PixelCanvas Shape) turnedRound = Thing(16, false, false), noisy = Thing(16, false, false);
        for (int y = 0; y < 48; y++)
            for (int x = 0; x < 48; x++)
            {
                if (noisy.Shape.GetPixel(x, y).A == 0) continue;
                // The crown's three tones, each where the one across the crown's middle was: the light from the lower right.
                (int fx, int fy) = (47 - x, 2 * (40 - 16) - y);
                Rgba across = fx >= 0 && fy >= 0 && fx < 48 && fy < 48 && noisy.Shape.GetPixel(fx, fy).A != 0 && Math.Abs(x - 24) > 1 ? noisy.Picture.GetPixel(fx, fy) : noisy.Picture.GetPixel(x, y);
                turnedRound.Picture.SetPixel(x, y, across);
            }
        for (int y = 0; y < 48; y++)
            for (int x = 0; x < 48; x++)
                if (noisy.Shape.GetPixel(x, y).A != 0)
                    noisy.Picture.SetPixel(x, y, Hash.Below(x, y, 11, 3) switch { 0 => new Rgba(170, 210, 70), 1 => new Rgba(60, 130, 50), _ => new Rgba(30, 70, 40) });
        static Subject Lit(string name, (PixelCanvas Picture, PixelCanvas Shape) thing, bool ours) =>
            new(name, "owner", "owner-thing", thing.Picture) { Ours = ours, Shape = thing.Shape, Lit = thing.Picture, MayBeFollowedClosely = !ours };
        double Formed(string match, (PixelCanvas, PixelCanvas) mine)
        {
            Match m = Matches.All.First(x => x.Name == match);
            return m.Score(m.Of(Lit("ours", mine, true), theirs)!.Value.Value);
        }
        Check.Near(1.0, Formed("light-side-off", Thing(16, false, false)), 1e-9, "A thing against itself scores 1 by 'light-side-off'.");
        Check.Near(1.0, Formed("lump-scale-off", Thing(16, false, false)), 1e-9, "And by 'lump-scale-off'.");
        Check.That(Formed("light-side-off", turnedRound) < 0.2, $"A thing lit from the lower right is no match for one lit from the upper left ({Formed("light-side-off", turnedRound):F2}).");
        Check.That(Formed("lump-scale-off", noisy) < 0.5, $"A crown of noise is no match for a crown of lumps ({Formed("lump-scale-off", noisy):F2}).");
    }

    [Test]
    public static void GrassOfNoiseScoresWorseThanOurs()
    {
        // The real lab, with our grass taken out and noise put in: every stretch of grass and the screen of meadow
        // painted as single pixels of the grass's own four body tones, by a hash. The readings of grass must fall: a
        // worse painting may never score better (review 1, S1; review 2, S1, where noise beat ours 6.20 to 5.84).
        List<Subject> ours = Subjects.Ours(), references = Subjects.References();
        Rgba[] tones = Palette.Meadow[1..5];
        static PixelCanvas Noise(PixelCanvas like, Rgba[] tones, Rgba light)
        {
            var noise = new PixelCanvas(like.Width, like.Height);
            for (int y = 0; y < like.Height; y++)
                for (int x = 0; x < like.Width; x++)
                {
                    Rgba c = tones[Hash.Below(x, y, 0x9015E, tones.Length)];
                    noise.SetPixel(x, y, new Rgba((byte)(c.R * light.R / 255), (byte)(c.G * light.G / 255), (byte)(c.B * light.B / 255)));
                }
            return noise;
        }
        bool Grassy(Subject s) => s.Kind == "owner-grass" || s.Name == "meadow-screen";
        List<Subject> noisy = [.. ours.Select(s => Grassy(s) ? s with { Picture = Noise(s.Picture, tones, Subjects.MeanDay), Lit = Noise(s.Lit, tones, Subjects.MeanDay) } : s)];
        double Total(LabResult result) => result.Readings.Where(r => r.Subject.Ours && Grassy(r.Subject) && r.Score != null).Sum(r => r.Score!.Value);
        LabResult ourRun = Lab.Run(ours, references), noiseRun = Lab.Run(noisy, references);
        double mine = Total(ourRun), theirs = Total(noiseRun);
        Console.WriteLine($"    the grass's scored readings, summed: ours {mine:F2}, noise {theirs:F2}");
        // Each reading, ours beside the noise's, so a measure that cannot tell them apart shows itself.
        foreach (var r in ourRun.Readings.Where(r => r.Subject.Ours && Grassy(r.Subject) && r.Score != null))
        {
            var n = noiseRun.Readings.FirstOrDefault(x => x.Subject.Name == r.Subject.Name && x.Measure.Name == r.Measure.Name);
            Console.WriteLine($"      {r.Subject.Name} {r.Measure.Name}: ours {r.Score:F2}, noise {n?.Score:F2}");
        }
        Check.That(theirs < mine - 1, $"Grass of noise scores well under ours ({theirs:F2} against {mine:F2}).");
    }

    [Test]
    public static void AScoreIsOneInsideWhatTheReferencesShowAndFallsAwayOutside()
    {
        var target = new Target(10, 20, 3);
        Check.Equal(1.0, Lab.Score(10, target), "At the low end of the target the score is 1.");
        Check.Equal(1.0, Lab.Score(15, target), "Inside the target the score is 1.");
        Check.Near(0.5, Lab.Score(25, target), 1e-9, "Half the target's width outside it the score is a half.");
        Check.Equal(0.0, Lab.Score(40, target), "A whole width outside and more, it is 0.");
        Check.Equal(1.0, Lab.Score(2, target, Sense.AtMost), "A fault that is less than the references show is as good as theirs.");
        Check.Near(0.5, Lab.Score(25, target, Sense.AtMost), 1e-9, "A fault that is more is scored as any other reading is.");
    }

    [Test]
    public static void TheMeasuresSeeWhatTheyAreMeantToSee()
    {
        // A thing with an ink outline, and the same thing ending in a darker shade of its own colour.
        var inked = new PixelCanvas(12, 12);
        var shaded = new PixelCanvas(12, 12);
        for (int y = 2; y < 10; y++)
            for (int x = 2; x < 10; x++)
            {
                bool edge = x == 2 || x == 9 || y == 2 || y == 9;
                inked.SetPixel(x, y, edge ? new Rgba(20, 15, 25) : new Rgba(200, 120, 60));
                shaded.SetPixel(x, y, edge ? new Rgba(130, 70, 40) : new Rgba(200, 120, 60));
            }
        Measure edgeBlack = Measures.All.First(m => m.Name == "edge-black");
        Check.Equal(100.0, edgeBlack.Of(new Subject("inked", "creatures", "sprite", inked))!.Value, "An ink outline is all near black.");
        Check.Equal(0.0, edgeBlack.Of(new Subject("shaded", "creatures", "sprite", shaded))!.Value, "A darker shade of the thing's own colour is not.");

        // A surface made of one tile repeated, and one that is not.
        var tiled = new PixelCanvas(96, 96);
        var free = new PixelCanvas(96, 96);
        for (int y = 0; y < 96; y++)
            for (int x = 0; x < 96; x++)
            {
                tiled.SetPixel(x, y, new Rgba((byte)(120 + Hash.Below(x % 16, y % 16, 1, 60)), 100, 80));
                free.SetPixel(x, y, new Rgba((byte)(120 + Hash.Below(x, y, 1, 60)), 100, 80));
            }
        Measure repeat = Measures.All.First(m => m.Name == "repeat");
        Check.That(repeat.Of(new Subject("tiled", "terrain", "floor", tiled))!.Value > 90, "A surface that is one tile over and over repeats.");
        Check.That(repeat.Of(new Subject("free", "terrain", "floor", free))!.Value < Lab.MostRepeat, "A surface with no two tiles alike does not.");

        // The edge of a rim, the dark above it: one that runs in stones, level for six pixels and drawn in
        // for two, and one roughened pixel by pixel.
        var stones = new PixelCanvas(96, 12);
        var grit = new PixelCanvas(96, 12);
        for (int x = 0; x < 96; x++)
        {
            int ofStones = x % 8 < 6 ? 4 : 5, ofGrit = 4 + x % 2;
            for (int y = 0; y < 12; y++)
            {
                stones.SetPixel(x, y, y < ofStones ? Rgba.Black : new Rgba(200, 120, 60));
                grit.SetPixel(x, y, y < ofGrit ? Rgba.Black : new Rgba(200, 120, 60));
            }
        }
        Measure run = Measures.All.First(m => m.Name == "edge-run"), alone = Measures.All.First(m => m.Name == "edge-alone");
        Subject inStones = new("stones", "terrain", "rim", stones), inGrit = new("grit", "terrain", "rim", grit);
        Check.Equal(4.0, Math.Round(run.Of(inStones)!.Value), "An edge that is level for six pixels and drawn in for two steps every four pixels.");
        Check.Equal(1.0, Math.Round(run.Of(inGrit)!.Value), "One roughened pixel by pixel steps at every pixel.");
        Check.Equal(0.0, alone.Of(inStones)!.Value, "No pixel of an edge in stones stands alone.");
        Check.Equal(100.0, alone.Of(inGrit)!.Value, "Every pixel of an edge in grit does.");
    }

    // A whole screen of the demo world, as the window shows it, an art pixel to a pixel: 480 by 270, which is
    // what the references' screens come to.
    static PixelCanvas Frame(Renderer2D renderer, WorldRenderer worldRenderer, ArtLibrary art, double x, double y)
    {
        var view = new View(480, 270, 1, Num.RoundToInt(x - 240), Num.RoundToInt(y - 135));
        Mover figure = new()
        {
            Picture = art.Figure(FigureLook.Player, Facing.Front), OriginX = FigureArt.FeetX, OriginY = FigureArt.FeetY,
            X = x, Y = y, Order = 4, ShadowWidth = 10,
        };
        MovingLight carried = new() { X = x, Y = y, Reach = LightKind.Carried.Reach, Colour = LightKind.Carried.Colour, Strength = 1 };
        using var canvas = new GpuCanvas(renderer, view.Width, view.Height, depth: true);
        renderer.Begin(canvas);
        worldRenderer.Draw(view, 0, [figure], [carried]);
        renderer.End();
        return canvas.Read();
    }

    [GpuTest]
    public static void TheLitScreenKeepsItsPinnedScoreAgainstTheReferenceScreens(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        (World world, double startX, double startY) = DemoWorld.Make();
        using var worldRenderer = new WorldRenderer(world, renderer, art);
        var frames = new List<(string, PixelCanvas)>
        {
            ("frame-start", Frame(renderer, worldRenderer, art, startX, startY)),
            ("frame-south", Frame(renderer, worldRenderer, art, startX - 3 * World.TS, startY + 7 * World.TS)),
        };
        foreach ((string name, PixelCanvas frame) in frames) Repo.SaveShot($"look/{name}.png", frame);

        LabResult result = Lab.Run(Subjects.Ours(frames), Subjects.References());
        Check.That(result.Groups.ContainsKey("cohesive"), "Whole screens are measured.");
        Hold(result);
    }

    [Test]
    public static void WaterIsNeverBlackAndShowsNoGrid()
    {
        // A wide pool of each water inside a bank of silt, under a rock wall at its north (decision 0071): no pixel of
        // the water is the black of what is not seen, nor the gloom it fades in through; and the open body, painted by
        // how far each pixel lies from the bank, shows no tile's square: the lab's repeat is under the rule's bound.
        foreach ((char letter, string name) in new[] { ('~', "still water"), ('=', "spring water"), ('&', "pool water") })
        {
            var rows = new string[28];
            for (int y = 0; y < rows.Length; y++)
                rows[y] = y < 2 ? new string('#', 28) : y is 2 or 27 ? new string('_', 28) : "_" + new string(letter, 26) + "_";
            rows[12] = "_" + new string(letter, 6) + "______" + new string(letter, 14) + "_";
            World world = new TextMap(rows).ToWorld();
            var ground = new PixelCanvas(28 * Look.TS, 28 * Look.TS);
            TerrainPainter.PaintGround(world, ground, 0, 0, 0, 0, 27, 27);
            uint[] black = [Palette.Void.Packed, .. Palette.Gloom.Select(g => g.Packed)];
            int water = 0;
            for (int ty = 0; ty < 28; ty++)
                for (int tx = 0; tx < 28; tx++)
                {
                    if (rows[ty][tx] != letter) continue;
                    for (int y = 0; y < Look.TS; y++)
                        for (int x = 0; x < Look.TS; x++)
                        {
                            water++;
                            uint p = ground.GetPacked(tx * Look.TS + x, ty * Look.TS + y);
                            if (black.Contains(p)) Check.That(false, $"No pixel of {name} is black or gloom, but ({tx}, {ty}) has one.");
                        }
                }
            Check.That(water > 20_000, $"The pool of {name} was painted ({water} pixels).");
            var body = new PixelCanvas(96, 96);
            for (int y = 0; y < 96; y++)
                for (int x = 0; x < 96; x++)
                    body.SetPixel(x, y, ground.GetPixel(14 * Look.TS + x, 14 * Look.TS + y));
            Measure repeat = Measures.All.First(m => m.Name == "repeat");
            double repeated = repeat.Of(new Subject(name, "terrain", "floor", body))!.Value;
            Console.WriteLine($"    {name}: repeat {repeated:F1} (the bound is {Lab.MostRepeat})");
            Check.That(repeated < Lab.MostRepeat, $"The body of {name} shows no grid: its repeat {repeated:F1} is under {Lab.MostRepeat}.");
        }
    }

    [Test]
    public static void ThePlacesSheetShowsEveryPlace()
    {
        // Each of the five as the first seed from 1 that holds all five places it, lit by the day and its own lights.
        List<(string Name, PixelCanvas Picture)> screens = Subjects.Places();
        int seed = Subjects.SeedWithEveryPlace();
        foreach (string kind in Subjects.PlaceKinds)
        {
            string title = Structures.All.First(k => k.Name == kind).Title;
            Check.That(screens.Any(s => s.Name.StartsWith($"{title} ({kind}), seed {seed}", StringComparison.Ordinal)), $"The places sheet shows the {kind} of seed {seed}.");
        }
        Console.WriteLine($"    seed {seed} holds all five places");
        foreach ((string name, PixelCanvas picture) in screens)
        {
            Check.That(picture.Width >= Subjects.ScreenWide * 16 && picture.Height >= Subjects.ScreenHigh * 16, $"The screen '{name}' is at least a screen of the game.");
            int seen = 0;
            for (int y = 0; y < picture.Height; y++)
                for (int x = 0; x < picture.Width; x++)
                {
                    Rgba c = picture.GetPixel(x, y);
                    if (Math.Max(c.R, Math.Max(c.G, c.B)) > 40) seen++;
                }
            // A place under the sky shows a tenth of its screen and more in day; the pond, in the dark, its lilies' light:
            // a pond has two to four lilies, and one with two (seed 1's, since generation version 82) shows 1.7 %.
            int share = name.Contains("(pond)", StringComparison.Ordinal) ? 100 : 10;
            Check.That(seen * share > picture.Width * picture.Height, $"The screen '{name}' shows a {(share == 10 ? "tenth" : "hundredth")} and more lit, by the day or by its own lights ({100.0 * seen / (picture.Width * picture.Height):F1} %).");
        }

        // The rules are kept with the places' things and surfaces among ours, the new parts are read, and no group is
        // under its pin.
        List<Subject> references = Subjects.References();
        foreach (string part in new[] { "tree-pink", "tree-green", "grass-forest-a", "grass-forest-b", "grass-lit-meadow", "water-forest" })
            Check.That(references.Any(r => r.Name == part), $"The reference part '{part}' is read.");
        Check.That(references.Where(r => r.Kind == "tree").All(r => r.Picture.Pixels.ToArray().Any(p => p == 0)), "A reference tree is cut out of its sheet.");
        List<Subject> ours = Subjects.Ours();
        foreach (string name in new[] { "floor-grass", "water-spring", "tree-blossom-1", "flowers-1", "blue-spikes-1", "pale-lily" })
            Check.That(ours.Any(o => o.Name == name), $"Our '{name}' is among what the lab measures.");
        LabResult result = Lab.Run(ours, references);
        foreach (RuleResult rule in result.Rules) Check.That(rule.Passed, $"The rule '{rule.Name}' is kept: {rule.Detail}");
    }

    [Test]
    public static void TheColouringsSheetShowsOursInEachPicturesColours()
    {
        // For owner.md: the owner said their second picture "has better coloring"; the game has had its colour since art
        // round 12, and the first picture's was round 11's. Ours is shown in both, each beside a tree of the owner's from
        // that picture, the shapes the same and only the colours turned.
        List<(string Name, PixelCanvas Picture)> strips = Subjects.Colourings();
        Check.Equal(4, strips.Count, "A tree of the owner's from each picture, each with ours beside it.");
        PixelCanvas then = strips[1].Picture, now = strips[3].Picture;
        Check.That(then.Width == now.Width && then.Height == now.Height, "Ours is the same picture in both colourings.");
        int differ = 0, shown = 0;
        for (int y = 0; y < now.Height; y++)
            for (int x = 0; x < now.Width; x++)
            {
                if (now.GetPixel(x, y).A == 0) continue;
                shown++;
                if (now.GetPixel(x, y) != then.GetPixel(x, y)) differ++;
                Check.Equal(now.GetPixel(x, y).A, then.GetPixel(x, y).A, "Only the colours are turned: the shape is the same.");
            }
        Check.That(differ > shown * 9 / 10, $"Nearly every pixel of grass and tree takes the other colouring ({differ} of {shown}).");
        // A tone of today's leaf becomes round 11's same tone.
        Check.Equal(Rgba.Hex("#438629"), Subjects.Turned(Solid(Palette.Canopy[3])).GetPixel(0, 0), "The leaf's fourth tone is turned to round 11's.");
        Check.Equal(Rgba.Hex("#307727"), Subjects.Turned(Solid(TerrainLooks.Ground(Tiles.Grass).Tones[0])).GetPixel(0, 0), "Grass's darkest body tone is turned to round 11's.");
        Check.Equal(Rgba.Hex("#2c6a26"), Subjects.Turned(Solid(TerrainLooks.Ground(Tiles.Grass).Edge)).GetPixel(0, 0), "Grass's edge, a tone of its own, is turned to round 11's.");
        static PixelCanvas Solid(Rgba colour)
        {
            var c = new PixelCanvas(1, 1);
            c.SetPixel(0, 0, colour);
            return c;
        }
    }

    [Test]
    public static void TheEdgeSheetShowsThreeEdgesBesideTheReferences()
    {
        // The plan's §1, the owner's question: the owner's two pictures where they end and the study, at a screen's size;
        // the meadow's north edge and its middle three ways; the edges as the lab measures them; and the two references.
        List<(string Name, PixelCanvas Picture)> screens = Subjects.PlaceEdges();
        Check.Equal(3 + 3 * 2 + 3 + 2, screens.Count, "The owner's two and the study whole; three edges, each an edge and a middle; the owner's two edges and the study's; and two references.");
        Check.That(screens.Take(3).All(s => s.Picture.Width == 480 && s.Picture.Height >= 270), "The owner's two pictures and the study open the sheet, each a screen of the game's size.");
        Check.That(screens.Skip(3).Take(6).All(s => s.Picture.Width == 480 && s.Picture.Height >= 270), "Ours are screens of the same size beside them.");
        Check.That(screens.Count(s => s.Name.Contains("reference", StringComparison.Ordinal)) == 2, "The references 02 and 05 are beside them.");

        // The three are three, not one picture thrice: by the fringe, the rock beside the place is unlit; with black tops
        // it is lit; turfed, its top is of the leaf's greens and stands off the sky grass beside it.
        double[] rockLight = new double[3];
        (string Name, WorldTables Tables)[] edges = Subjects.Edges();
        for (int e = 0; e < edges.Length; e++)
        {
            Laid? meadow = null;
            Plan? plan = null;
            for (int seed = 1; meadow == null; seed++)
            {
                plan = new Plan(seed, edges[e].Tables);
                int index = plan.Structures.IndexOf("meadow");
                meadow = plan.PlacedIn(-320, -320, 319, 319).Where(l => l.Kind == index).MinBy(l => Math.Abs(l.X) + Math.Abs(l.Y));
            }
            var world = new World(plan!.Seed);
            for (int cy = Num.FloorDiv(meadow.Y - 12, Chunk.Size); cy <= Num.FloorDiv(meadow.Y + meadow.Height + 12, Chunk.Size); cy++)
                for (int cx = Num.FloorDiv(meadow.X - 12, Chunk.Size); cx <= Num.FloorDiv(meadow.X + meadow.Width + 12, Chunk.Size); cx++)
                    world.AddChunk(ChunkGen.Make(plan, cx, cy));
            var light = new LightField();
            light.Begin(world, meadow.X - 6, meadow.Y - 6, meadow.Width + 12, meadow.Height + 12);
            light.AddDaylight(0);
            light.Finish();
            // The walls within two tiles of the place's own ground, by the light on the floor beside them.
            double sum = 0;
            int count = 0;
            for (int y = meadow.Y - 2; y < meadow.Y + meadow.Height + 2; y++)
                for (int x = meadow.X - 2; x < meadow.X + meadow.Width + 2; x++)
                {
                    if (!world.IsWall(x, y)) continue;
                    bool besidePlace = false;
                    for (int dy = -2; dy <= 2 && !besidePlace; dy++)
                        for (int dx = -2; dx <= 2 && !besidePlace; dx++)
                            besidePlace = Tiles.Of(world.GetTile(TileLayer.Ground, x + dx, y + dy)).Family == "grass" && !world.IsWall(x + dx, y + dy);
                    if (!besidePlace) continue;
                    (float r, float g, float b) = light.FloorOf(x, y + 1);
                    if (world.IsWall(x, y + 1)) continue;
                    sum += (r + g + b) / 3;
                    count++;
                }
            rockLight[e] = count == 0 ? 0 : sum / count;
            Console.WriteLine($"    {edges[e].Name.Split(':')[0]}: the floor at the foot of the rock beside the place, {rockLight[e]:F2} of full ({count} faces)");
        }
        Check.That(rockLight[0] < 0.12, $"By the fringe, the rock beside the place stands unlit ({rockLight[0]:F2}).");
        // (The rim's shade is deeper since decision 0085's second round: about a quarter of full day, less the clouds.)
        Check.That(rockLight[1] > 0.15 && rockLight[1] > 2 * rockLight[0], $"With black tops, the rock beside the place is lit ({rockLight[1]:F2}).");
        WallLook turf = TerrainLooks.Wall(Tiles.TurfrockWall);
        GroundLook grass = TerrainLooks.Ground(Tiles.SkyGrass);
        foreach (Rgba tone in new[] { turf.Mid, turf.Light, turf.Glint })
        {
            Check.That(tone.G > tone.R && tone.G > tone.B, $"The turf's top is of the leaf's greens ({tone}).");
            Check.That(grass.Tones.All(t => Math.Abs(t.R - tone.R) + Math.Abs(t.G - tone.G) + Math.Abs(t.B - tone.B) > 60), $"The turf's top stands off the sky grass beside it ({tone}).");
        }
    }
}
