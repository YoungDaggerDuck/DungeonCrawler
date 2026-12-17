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
        Check.Equal(25, count, "All twenty-five reference pictures are named.");

        // Every part the lab measures is cut from a picture the manifest names.
        using var parts = System.Text.Json.JsonDocument.Parse(File.ReadAllText(Path.Combine(folder, "parts.json")));
        foreach (System.Text.Json.JsonElement part in parts.RootElement.GetProperty("parts").EnumerateArray())
        {
            string from = part.GetProperty("picture").GetString()!, name = part.GetProperty("name").GetString()!;
            Check.That(File.Exists(Path.Combine(folder, from)), $"The part '{name}' is cut from a picture that is there ('{from}').");
            Check.That(File.Exists(Path.Combine(folder, "parts", name + ".png")), $"The part '{name}' has been cut out (tools/artlab/prepare_references.py).");
        }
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
        foreach ((char letter, string name) in new[] { ('~', "still water"), ('=', "spring water") })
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
            // A place under the sky shows a tenth of its screen and more in day; the pond, in the dark, its lilies' light.
            int share = name.Contains("(pond)", StringComparison.Ordinal) ? 50 : 10;
            Check.That(seen * share > picture.Width * picture.Height, $"The screen '{name}' shows a {(share == 10 ? "tenth" : "fiftieth")} and more lit, by the day or by its own lights ({100.0 * seen / (picture.Width * picture.Height):F1} %).");
        }

        // The rules are kept with the places' things and surfaces among ours, the new parts are read, and no group is
        // under its pin.
        List<Subject> references = Subjects.References();
        foreach (string part in new[] { "tree-pink", "tree-green", "grass-forest-a", "grass-forest-b", "grass-lit-meadow", "water-forest" })
            Check.That(references.Any(r => r.Name == part), $"The reference part '{part}' is read.");
        Check.That(references.Where(r => r.Kind == "tree").All(r => r.Picture.Pixels.ToArray().Any(p => p == 0)), "A reference tree is cut out of its sheet.");
        List<Subject> ours = Subjects.Ours();
        foreach (string name in new[] { "floor-grass", "water-spring", "tree-blossom-1", "flowers", "pale-lily" })
            Check.That(ours.Any(o => o.Name == name), $"Our '{name}' is among what the lab measures.");
        LabResult result = Lab.Run(ours, references);
        foreach (RuleResult rule in result.Rules) Check.That(rule.Passed, $"The rule '{rule.Name}' is kept: {rule.Detail}");
    }

    [Test]
    public static void TheEdgeSheetShowsThreeEdgesBesideTheReferences()
    {
        // The plan's §1, the owner's question: the meadow's north edge and its middle three ways, and the two references.
        List<(string Name, PixelCanvas Picture)> screens = Subjects.PlaceEdges();
        Check.Equal(3 * 2 + 2, screens.Count, "Three edges, each an edge and a middle, and two references.");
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
        Check.That(rockLight[1] > 0.25, $"With black tops, the rock beside the place is lit ({rockLight[1]:F2}).");
        WallLook turf = TerrainLooks.Wall(Tiles.TurfrockWall);
        GroundLook grass = TerrainLooks.Ground(Tiles.SkyGrass);
        foreach (Rgba tone in new[] { turf.Mid, turf.Light, turf.Glint })
        {
            Check.That(tone.G > tone.R && tone.G > tone.B, $"The turf's top is of the leaf's greens ({tone}).");
            Check.That(grass.Tones.All(t => Math.Abs(t.R - tone.R) + Math.Abs(t.G - tone.G) + Math.Abs(t.B - tone.B) > 60), $"The turf's top stands off the sky grass beside it ({tone}).");
        }
    }
}
