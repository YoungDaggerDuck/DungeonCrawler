// What the lab looks at: our own art, painted fresh in the scenes it is to be judged in, and the measured
// parts of the owner's reference pictures (docs/art/references/parts, cut out by
// tools/artlab/prepare_references.py). This file holds the world's subjects; the interface's, shown but not
// scored, are in Subjects.Interface.cs.
//
// Our terrain is painted by the game's own painter from small worlds written as text, so what is measured is
// what the game shows. Colour is compared under a torch (Subject.Lit).

using System.Text.Json;
using Engine.Graphics;
using Game.Art;
using Game.Art.Terrain;
using Game.Content;
using Game.Sim;
using Game.Gen;
using Game.Rendering;
using Game.Worlds;

namespace ArtLab;

public static partial class Subjects
{
    const int TS = World.TS;

    /// <summary>The colour of a torch's light, which our art is put under to be compared with lit screens.</summary>
    public static readonly Rgba TorchLight = Tiles.Of(Tiles.Torch).Light!.Colour;

    static readonly Lazy<string> root = new(() =>
    {
        for (DirectoryInfo? at = new(AppContext.BaseDirectory); at != null; at = at.Parent)
            if (File.Exists(Path.Combine(at.FullName, "sandbox.slnx"))) return at.FullName;
        throw new InvalidOperationException("The art lab must run from inside the repository, below sandbox.slnx.");
    });

    /// <summary>The repository's root.</summary>
    public static string Root => root.Value;

    public static string PathOf(params string[] parts) => Path.Combine([Root, .. parts]);

    // ---- The references ----

    /// <summary>The measured parts of the reference pictures, as parts.json lists them.</summary>
    public static List<Subject> References()
    {
        string folder = PathOf("docs", "art", "references");
        // The pictures that may be followed closely: the owner's own (references.json, decision 0077).
        using JsonDocument manifest = JsonDocument.Parse(File.ReadAllText(Path.Combine(folder, "references.json")));
        var followed = manifest.RootElement.GetProperty("pictures").EnumerateArray()
            .Where(p => p.TryGetProperty("mayBeFollowedClosely", out JsonElement may) && may.GetBoolean())
            .Select(p => p.GetProperty("file").GetString()!).ToHashSet();
        using JsonDocument document = JsonDocument.Parse(File.ReadAllText(Path.Combine(folder, "parts.json")));
        var subjects = new List<Subject>();
        foreach (JsonElement part in document.RootElement.GetProperty("parts").EnumerateArray())
        {
            string name = part.GetProperty("name").GetString()!;
            var marks = new Dictionary<string, int[]>();
            if (part.TryGetProperty("marks", out JsonElement given))
                foreach (JsonProperty mark in given.EnumerateObject())
                    marks[mark.Name] = [.. mark.Value.EnumerateArray().Select(v => v.GetInt32())];
            string mask = Path.Combine(folder, "parts", name + ".mask.png");
            subjects.Add(new Subject(name, part.GetProperty("group").GetString()!, part.GetProperty("kind").GetString()!,
                Png.Read(Path.Combine(folder, "parts", name + ".png")))
            {
                Exact = part.TryGetProperty("exact", out JsonElement exact) && exact.GetBoolean(),
                Marks = marks,
                MayBeFollowedClosely = followed.Contains(part.GetProperty("picture").GetString()!),
                Shape = part.TryGetProperty("mask", out _) ? Png.Read(mask) : null,
                ShownOnly = part.TryGetProperty("shown", out JsonElement shown) ? [.. shown.EnumerateArray().Select(v => v.GetString()!)] : [],
            });
        }
        return subjects;
    }

    // ---- Our own art ----

    static World Map(params string[] rows) => new TextMap(rows).ToWorld();

    static string[] Rows(int count, char letter) => [.. Enumerable.Repeat(new string(letter, 16), count)];

    static PixelCanvas Part(PixelCanvas of, int x, int y, int width, int height)
    {
        var part = new PixelCanvas(width, height);
        part.Blend = BlendMode.Copy;
        part.DrawImage(of, x, y, width, height, 0, 0, width, height);
        return part;
    }

    /// <summary>A picture as it looks under a light of one colour: each channel multiplied, as the game's light does it.</summary>
    public static PixelCanvas Under(PixelCanvas picture, Rgba light)
    {
        var lit = new PixelCanvas(picture.Width, picture.Height);
        for (int y = 0; y < picture.Height; y++)
            for (int x = 0; x < picture.Width; x++)
            {
                Rgba c = picture.GetPixel(x, y);
                if (c.A == 0) continue;
                lit.SetPixel(x, y, new Rgba((byte)Rgba.Mul255(c.R, light.R), (byte)Rgba.Mul255(c.G, light.G), (byte)Rgba.Mul255(c.B, light.B), c.A));
            }
        return lit;
    }

    // A subject measured and held to the rules, none of whose measures is scored against the references.
    static Subject Shown(Subject subject) => subject with { Unscored = [.. Measures.All.Select(m => m.Name)] };

    static Subject Surface(string name, string kind, PixelCanvas picture, params string[] unscored) =>
        new(name, "terrain", kind, picture) { Ours = true, Lit = Under(picture, TorchLight), Unscored = unscored };

    // A surface out of doors, lit by full day as the references of places under the sky are (Daylight.Sun).
    static Subject Outdoors(string name, string kind, PixelCanvas picture, params string[] unscored) =>
        new(name, "terrain", kind, picture) { Ours = true, Lit = Under(picture, Daylight.Sun), Unscored = unscored };

    // A stretch of plain ground of one kind, ten tiles by six.
    static PixelCanvas Floor(char letter)
    {
        var ground = new PixelCanvas(16 * TS, 16 * TS);
        TerrainPainter.PaintGround(Map(Rows(16, letter)), ground, 0, 0, 0, 0, 15, 15);
        return Part(ground, 3 * TS, 5 * TS, 10 * TS, 6 * TS);
    }

    // A row of fourteen walls of one kind, each showing its face, side by side: the faces alone, without
    // the band of top above them.
    static PixelCanvas Faces(char letter)
    {
        World world = Map([.. Rows(2, letter), .. Rows(6, '.')]);
        var walls = new PixelCanvas(16 * TerrainPainter.BlockWidth, 16 * TerrainPainter.BlockHeight);
        TerrainPainter.PaintWalls(world, walls, 0, 0, 0, 0, 15, 15);
        return Part(walls, TerrainPainter.BlockWidth, TerrainPainter.BlockHeight + Look.TopRise, 14 * TerrainPainter.BlockWidth, TS);
    }

    // A wall of one kind with the floor at its foot, as the game shows it.
    static Subject WallAndFloor(string name, char wall, ArtLibrary art)
    {
        World world = Map([.. Rows(2, wall), .. Rows(6, '.')]);
        PixelCanvas picture = Overview.Paint(world, art, 1, 1, 12, 4);
        return new Subject(name, "terrain", "wall-and-floor", picture)
        {
            // Six rows of top are seen over every front, by the owner's word (decision 0188), where the references show
            // four or five: how many rows show is shown and not scored.
            Ours = true, Lit = Under(picture, TorchLight), Unscored = ["lip-rows"],
            Marks = new Dictionary<string, int[]>
            {
                ["top"] = [0, TerrainPainter.BandHigh - 1], ["face"] = [TerrainPainter.BandHigh + 2, TerrainPainter.BandHigh + 16], ["floor"] = [Look.BlockHigh + 4, Look.BlockHigh + 22],
            },
        };
    }

    // One wall of a kind alone on open ground: its own picture, its top over its face. Where its rounded
    // outline is clear nothing is measured, as nothing of a reference block's surroundings is. A block alone has no more
    // than a dark seam in its top, where the references' have more (decision 0188): so how dark its top is, is shown and
    // not scored, and a rule holds it to that. Nor how much of it is top: he wanted fronts taller and less of the top.
    static Subject Block(string name, char wall)
    {
        World world = Map(".....", ".....", ".." + wall + "..", ".....", ".....");
        PixelCanvas picture = TerrainPainter.BlockAlone(world, 2, 2);
        return new Subject(name, "terrain", "block", picture)
        {
            Ours = true, Lit = Under(picture, TorchLight), Unscored = ["top-dark", "top-share"],
            Marks = new Dictionary<string, int[]> { ["face"] = [TerrainPainter.BandHigh, Look.BlockHigh - 1] },
        };
    }

    // Strips across the edges of the tops of a room's walls, as the game shows them, each with the dark along
    // one long side as the references' are: the west wall's top, the top of the south wall, and the band above
    // the north wall's face. A top is seen half a tile in, and a little more where a stone reaches further, so
    // each strip runs from the room's edge to past that.
    static IEnumerable<Subject> Rims(ArtLibrary art)
    {
        string[] rows = [.. Rows(3, 'e'), .. Enumerable.Repeat("eee..........eee", 8), .. Rows(3, 'e')];
        PixelCanvas room = Overview.Paint(Map(rows), art, 0, 0, 16, rows.Length);
        // The picture has Look.TopRise rows above the first tile, for the tops of its first row of walls.
        Subject Rim(string name, int x, int y, int width, int height)
        {
            PixelCanvas picture = Part(room, x, y + Look.TopRise, width, height);
            // (How long its edge runs straight is shown and not scored: that of the owner's own choice goes in and out by whole slabs, decision 0188.)
            return new Subject(name, "terrain", "rim", picture) { Ours = true, Lit = Under(picture, TorchLight), Unscored = ["edge-run"] };
        }
        yield return Rim("rim-clay-west", 2 * TS + 2, 4 * TS, TS, 5 * TS);
        yield return Rim("rim-clay-south", 4 * TS + 4, 11 * TS - Look.TopRise, 120, 16);
        yield return Rim("rim-clay-north", 4 * TS + 4, 2 * TS - 16, 120, 16);
    }

    /// <summary>
    /// Our art as subjects. `frames` are whole screens of the running game, an art pixel to a pixel, which
    /// only something with a window can make: the tests pass them in, and without them the cohesive group
    /// is not measured.
    /// </summary>
    public static List<Subject> Ours(IEnumerable<(string Name, PixelCanvas Frame)>? frames = null)
    {
        var art = new ArtLibrary();
        var subjects = new List<Subject>
        {
            // (The caves' plain grounds are the owner's choice of three rounds, calmer than what the references show: decision 0174. So how busy they are is shown and not scored.)
            Surface("floor-clay", "floor", Floor('.'), "grain", "specks", "details"),
            Surface("floor-slate", "floor", Floor(','), "lit-colour", "grain", "specks", "details"),
            // (Nor how busy a front is: the owner chose the calmer of what he was shown, decision 0188.)
            Surface("face-clay", "face", Faces('e'), "grain", "specks", "details"),
            Surface("face-slate", "face", Faces('#'), "lit-colour", "grain", "specks", "details"),
            WallAndFloor("wall-and-floor-clay", 'e', art),
            Block("block-clay", 'e'),
            Block("block-slate", '#'),
            // Rimstone has no likeness among the references: it is held to every rule, and shown, but no measure
            // of it is scored, so that it neither lifts nor lowers what the references are matched by.
            Shown(Surface("floor-rimstone", "floor", Floor(';'))),
            Shown(Surface("face-rimstone", "face", Faces('%'))),
            Shown(Block("block-rimstone", '%')),
            // The ring's kinds and the great wall's (decisions 0046 and 0047): held to every rule and shown, unscored,
            // until the owner has judged them.
            Shown(Surface("floor-loam", "floor", Floor('j'))),
            Shown(Surface("floor-ash", "floor", Floor('h'))),
            Shown(Surface("face-mossrock", "face", Faces('k'))),
            Shown(Surface("face-basalt", "face", Faces('b'))),
            Shown(Surface("face-deeprock", "face", Faces('d'))),
            Shown(Block("block-mossrock", 'k')),
            Shown(Block("block-basalt", 'b')),
            Shown(Block("block-deeprock", 'd')),
        };
        subjects.AddRange(Rims(art));
        // Natural places (milestone 16): grass out of doors, under the day as the references show it, against stretches
        // of grass from references 02 and 05; blossom trees against those of reference 09, but for the count of colours
        // and of lone pixels, which a JPEG's noise makes meaningless. Silt, petalfall, both waters (the pond's lies in the
        // dark, and the skywell's spring holds the sky, unlike the one dark forest pool of the references), the bare tree
        // and the greatfern are shown.
        // Since milestone 17 grass and the meadow's tree follow the owner's own pictures (decision 0077): where those
        // and references 02, 05 and 09 differ about a meadow, the owner's win. So both are shown here and scored in the
        // group 'owner' (Subjects.Owner.cs).
        subjects.Add(Shown(Outdoors("floor-grass", "grass", Floor('^')) with { Tiled = TerrainLooks.Ground(Tiles.SkyGrass).Tile != null }));
        subjects.Add(Shown(Outdoors("floor-petalfall", "grass", Floor('\'')) with { Tiled = TerrainLooks.Ground(Tiles.SkyPetalfall).Tile != null }));
        // The skywell's sand, a drawn tile (decision 0104).
        subjects.Add(Shown(Outdoors("floor-silt", "floor", Floor('-')) with { Tiled = TerrainLooks.Ground(Tiles.SkySilt).Tile != null }));
        subjects.Add(Shown(Outdoors("water-still", "water", Floor('~'))));
        // The spring's floor, a tile repeated, is seen through it (decision 0108).
        subjects.Add(Shown(Outdoors("water-spring", "water", Floor('=')) with { Tiled = TerrainLooks.Ground(Tiles.SpringWater).Water?.Clear != null }));
        subjects.Add(Shown(Outdoors("water-pool", "water", Floor('&'))));
        // The cherry is the owner's own tree in bloom (decision 0135): held to the rules and shown, not scored against another's.
        for (int design = 0; design < ObjectArt.TreeDesigns; design++)
            subjects.Add(Shown(new Subject($"tree-blossom-{design + 1}", "terrain", "tree", art.Object(Tiles.BlossomTree, design).Colour) { Ours = true }));
        subjects.Add(Shown(new Subject("tree-bare", "terrain", "tree", art.Object(Tiles.BareTree).Colour) { Ours = true }));
        // The meadow's broadleaf and birch and the skywell's palms are the owner's own trees (decisions 0090 and 0103).
        foreach ((string name, ushort kind) in new[] { ("tree-leaf", Tiles.LeafTree), ("birch", Tiles.Birch), ("golden-birch", Tiles.GoldenBirch), ("palm", Tiles.Greatfern) })
            for (int design = 0; design < ObjectArt.Designs(kind); design++)
                subjects.Add(Shown(new Subject($"{name}-{design + 1}", "terrain", "tree", art.Object(kind, design * ObjectArt.Frames(kind)).Colour) { Ours = true, Licensed = true }));
        // The other trees and what a felled one leaves: held to the rules and shown, scored beside the owner's.
        foreach ((string name, ushort kind) in new[] { ("spruce", Tiles.Spruce), ("young-tree", Tiles.YoungTree), ("young-spruce", Tiles.YoungSpruce) })
            for (int design = 0; design < ObjectArt.Designs(kind); design++)
                subjects.Add(Shown(new Subject($"{name}-{design + 1}", "terrain", "tree", art.Object(kind, design).Colour) { Ours = true }));
        foreach ((string side, Heading heading) in new[] { ("front", Heading.South), ("side", Heading.East), ("back", Heading.North) })
            subjects.Add(new Subject($"figure-{side}", "creatures", "sprite", art.Figure(FigureLook.Player, heading).Colour) { Ours = true });
        subjects.Add(new Subject("torch", "creatures", "object", art.Object(Tiles.Torch).Colour) { Ours = true });
        subjects.Add(new Subject("fence", "creatures", "object", art.Object(Tiles.Fence).Colour) { Ours = true });
        // What lies flat is held to the rules of what stands, though it is painted with the ground.
        subjects.Add(new Subject("roots", "creatures", "object", art.Object(Tiles.Roots).Colour) { Ours = true });
        subjects.Add(new Subject("loose-stones", "creatures", "object", art.Object(Tiles.LooseStones).Colour) { Ours = true });
        // The glowcap is new (decision 0049): held to the rules and shown, unscored until the owner has judged it.
        subjects.Add(Shown(new Subject("glowcap", "creatures", "object", art.Object(Tiles.Glowcap).Colour) { Ours = true }));
        // What roots cut and stones taken leave (decision 0066): held to the rules and shown, unscored until the owner
        // has judged them.
        subjects.Add(Shown(new Subject("root-stump", "creatures", "object", art.Object(Tiles.RootStump).Colour) { Ours = true }));
        subjects.Add(Shown(new Subject("stone-chips", "creatures", "object", art.Object(Tiles.StoneChips).Colour) { Ours = true }));
        // The plant's first two stages (decision 0067): shown, unscored, for the owner to judge.
        subjects.Add(Shown(new Subject("moss-sprout", "creatures", "object", art.Object(Tiles.MossSprout).Colour) { Ours = true }));
        subjects.Add(Shown(new Subject("moss-clump", "creatures", "object", art.Object(Tiles.MossClump).Colour) { Ours = true }));
        // What grows in natural places (decision 0076): held to the rules and shown, for the owner to judge.
        foreach (ushort kind in new[] { Tiles.Reeds, Tiles.PaleLily, Tiles.SpikeStems })
            subjects.Add(Shown(new Subject(Tiles.Of(kind).Name, "creatures", "object", art.Object(kind).Colour) { Ours = true }));
        // What stands in a meadow and at a skywell's water (review 1): each design held to the rules and shown.
        foreach (ushort kind in new[] { Tiles.Bush, Tiles.Boulder, Tiles.TallGrass, Tiles.SeedGrass, Tiles.Pampas, Tiles.Foxtails, Tiles.Sedge, Tiles.Fanleaf, Tiles.Fern, Tiles.LeafClump, Tiles.Pebbles, Tiles.Mushrooms, Tiles.CutGrass, Tiles.CutFern, Tiles.CutBush, Tiles.MushroomSpawn,
            Tiles.Flowers, Tiles.WhiteFlowers, Tiles.PinkFlowers, Tiles.VioletFlowers, Tiles.MagentaFlowers, Tiles.PeachFlowers, Tiles.BlueSpikes, Tiles.FlowerStems, Tiles.TreeStump, Tiles.LilyPads, Tiles.CutReeds, Tiles.CutFanleaf, Tiles.AmberCaps })
            for (int design = 0; design < ObjectArt.Designs(kind); design++)
                subjects.Add(Shown(new Subject($"{Tiles.Of(kind).Name}-{design + 1}", "creatures", "object", art.Object(kind, design).Colour) { Ours = true }));
        // The lanternflower, which no kind grows yet (decision 0091): held to the rules and shown.
        for (int design = 0; design < ObjectArt.LanternflowerDesigns; design++)
            subjects.Add(Shown(new Subject($"lanternflower-{design + 1}", "creatures", "object", ObjectArt.Lanternflower(design).Colour) { Ours = true }));
        // A fallen log, whole, as it lies over its tiles (decision 0084): each design held to the rules and shown.
        for (int design = 0; design < ObjectArt.LogDesigns + ObjectArt.ShortLogDesigns; design++)
            subjects.Add(Shown(new Subject($"log-{design + 1}", "creatures", "object",
                design < ObjectArt.LogDesigns ? ObjectArt.WholeLog(design) : ObjectArt.WholeShortLog(design - ObjectArt.LogDesigns).Colour) { Ours = true }));
        // Items that are not also objects in the world: held to the rules, as every thing is.
        foreach (ItemKind item in Items.All.Where(i => i.Id != Items.None && i.Places is not ("torch" or "fence")))
            subjects.Add(new Subject($"item-{item.Name}", "creatures", "object", art.Item(item.Id)) { Ours = true });
        // A creature that wears another's figure in tints of its own (the cinderback) is held to the rules and shown:
        // its shape is scored through the figure it wears. A critter is shown too.
        foreach (CreatureKind creature in Creatures.All.Where(c => c.Id != Creatures.None))
            foreach (Facing facing in Enum.GetValues<Facing>())
                for (int frame = 0; frame < CreatureArt.Frames(creature.Id); frame++)
                {
                    string name = $"{creature.Name}-{facing.ToString().ToLowerInvariant()}{(frame > 0 ? $"-{frame + 1}" : "")}";
                    // The owner's licensed turkey (decision 0099) is drawn with its own dark edge, as its sheet has it.
                    var subject = new Subject(name, "creatures", "sprite", art.Creature(creature.Id, facing, frame: frame).Colour) { Ours = true, Licensed = creature.Id == Creatures.Turkey };
                    // A critter (decision 0074) is a speck beside the references' figures: held to the rules and shown.
                    // So is a back of stone, with or without fire in it (decision 0170, the owner's): it is grey because it is a stone, as no beast of the references is.
                    subjects.Add(creature.Figure.Length > 0 || creature.Critter || creature.Id is Creatures.Bees or Creatures.LeggedChest or Creatures.Oreback || BackArt.Of(creature.Id) is BackStuff.Glowcaps or BackStuff.Fire ? Shown(subject) : subject);
                }
        foreach ((string name, PixelCanvas frame) in frames ?? [])
            subjects.Add(new Subject(name, "cohesive", "scene", frame) { Ours = true, Exact = false });
        subjects.AddRange(Interface(art));
        subjects.AddRange(Owner(art, References()));
        return subjects;
    }

    // ---- Stress scenes: for looking at, and for the tests of the terrain's rules ----

    /// <summary>Every kind of meeting the terrain has, in one small world: for the sheet, where a wrong join shows at once.</summary>
    public static readonly TextMap Meetings = new(
        "##########eeeeeeeeee####",
        "#......,,,,,....e.....e#",
        "#..e...,,,,,..........e#",
        "#......,,  ,...ee.....e#",
        "#.##...,,  ,...ee..#..e#",
        "#.##..........     ...e#",
        "#......e#e....     ...e#",
        "#.,,,..............#.#e#",
        "#.,,,....#.........###e#",
        "#.....t..#.,,,.t......e#",
        "#eeeee...#.,,,........e#",
        "########################");

    /// <summary>
    /// Every case a wall is seen in (docs/art/walls.md), in one small world: blocks alone and in twos, thin
    /// walls both ways, a thick block, tunnels one tile wide east to west and north to south, and rooms
    /// with their walls seen from inside.
    /// </summary>
    public static readonly TextMap Walls = new(
        "eeeeeeeeeeeeeeeeeeeeeeee",
        "e........eeeeeeeeeeeeeee",
        "e..#.....e............ee",
        "e........eeeeee.eeeeeeee",
        "e....ee..eeeeee.eeeeeeee",
        "e....ee..eeeeee.eeeeeeee",
        "e.e......eeeeee.eeeeeeee",
        "e.e......e............ee",
        "e.e..e.e.eeeeeeeeeeeeeee",
        "e........e,,,,,,,,,,,,ee",
        "e..eee...e,,,,#,,,,,,,ee",
        "e........e,,,,,,,,,,,,ee",
        "eeeeeeeeeeeeeeeeeeeeeeee");

    /// <summary>
    /// Every new kind of wall and ground meeting each other and clay, slate and rimstone (decisions 0046 and 0047):
    /// mossrock (k) on loam (j), basalt (b) on ash (h), deeprock (d) on rimstone ground (;), and a glowcap (g).
    /// Where a wall of one biome stands on another biome's ground, the owner sees it here.
    /// </summary>
    public static readonly TextMap Borders = new(
        "kkkkkkkkbbbbbbbbdddddddd",
        "kjjjjgjkhhhhhhhbd;;;;;;d",
        "kjjkkjjbbhhhhhbb;;;dd;;d",
        "kjjjjjjjjhhhhhhh;;;dd;;d",
        "k...kk...,,bb,,,;;%%;;;d",
        "k.......j,,,,,,h;;%%;;;d",
        "keeee...jjjj,,,hhh;;;;;d",
        "k#e.e##.jjjgjjhhhhh;;;dd",
        "k.......kkkk..bbbb.....d",
        "k.,,,,.........;;;;....d",
        "kkkkkkkkbbbbbbbbdddddddd");

    /// <summary>The stress scenes, painted as the overview paints them, with their names.</summary>
    public static List<(string Name, PixelCanvas Picture)> Stress()
    {
        var art = new ArtLibrary();
        var scenes = new List<(string, PixelCanvas)>
        {
            ("meetings", Overview.Paint(Meetings.ToWorld(), art, 0, 0, Meetings.Width, Meetings.Height)),
            ("walls", Overview.Paint(Walls.ToWorld(), art, 0, 0, Walls.Width, Walls.Height)),
            ("borders", Overview.Paint(Borders.ToWorld(), art, 0, 0, Borders.Width, Borders.Height)),
        };
        // A scattering of everything: nothing here is designed, so whatever can go wrong with a neighbour does.
        var random = new Engine.Mulberry32(2026);
        var rows = new string[14];
        for (int y = 0; y < rows.Length; y++)
            rows[y] = new string([.. Enumerable.Range(0, 24).Select(_ => "......,,,ee## "[random.Below(14)])]);
        scenes.Add(("scattered", Overview.Paint(new TextMap(rows).ToWorld(), art, 0, 0, 24, 14)));
        return scenes;
    }
}
