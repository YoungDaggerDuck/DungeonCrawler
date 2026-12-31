// Rooms for mock-ups to be staged in, painted by the game itself, unlit, one pixel to an art pixel: build/shots/stages/. The small ones
// are eight tiles by seven, two rows of their rock at the top, with what lies there (tools/mockups/look_slimes.py plays on them); the places
// are read from tools/mockups/stages/, as one picture (*.txt) or in layers (*.layers) for a building to be set down among the game's own things.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Worlds;

namespace Tests.Game;

public static class StageShots
{
    static void Stage(ArtLibrary art, string name, ushort wall, ushort ground, params (int X, int Y, ushort Kind)[] things)
    {
        var world = new World(5);
        for (int cy = -1; cy <= 1; cy++)
            for (int cx = -1; cx <= 1; cx++)
            {
                var chunk = new Chunk(cx, cy);
                Array.Fill(chunk.Tiles(TileLayer.Ground), ground);
                world.AddChunk(chunk);
            }
        if (wall != Tiles.None)
            for (int y = -6; y <= 1; y++)
                for (int x = -6; x <= 14; x++) world.SetTile(TileLayer.Wall, x, y, wall);
        foreach ((int x, int y, ushort kind) in things) world.SetTile(Tiles.Of(kind).Layer, x, y, kind);
        PixelCanvas picture = Overview.Paint(world, art, 0, 0, 8, 7);
        Repo.SaveShot($"stages/{name}.png", picture);
        Check.That(picture.Width == 8 * World.TS && picture.Height == 7 * World.TS + Look.TopRise, $"The stage '{name}' is painted.");
    }

    /// <summary>The larger rooms, written as text maps beside the mock-ups that stand in them (tools/mockups/stages/): `look_ruins.py`, `look_temple.py`.</summary>
    [Test]
    public static void TheCavesPlacesAreStagedIn()
    {
        var art = new ArtLibrary();
        foreach (string file in Directory.GetFiles(Path.Combine(Repo.Root, "tools", "mockups", "stages"), "*.txt").Order(StringComparer.Ordinal))
        {
            // Its edge runs on for a few tiles, so that rock at the edge of the picture is rock beyond it too.
            string[] rows = File.ReadAllLines(file);
            const int past = 4;
            string[] wide = [.. rows.Select(row => new string(row[0], past) + row + new string(row[^1], past))];
            World world = new TextMap([.. Enumerable.Repeat(wide[0], past), .. wide, .. Enumerable.Repeat(wide[^1], past)]).ToWorld();
            PixelCanvas picture = Overview.Paint(world, art, past, past, rows[0].Length, rows.Length);
            Repo.SaveShot($"stages/{Path.GetFileNameWithoutExtension(file)}.png", picture);
            Check.That(picture.Width == rows[0].Length * World.TS, $"The cave '{file}' is painted.");
        }
    }

    /// <summary>Things of the game as they are drawn, for a mock-up to stand among its own (`sprites/name.originX.originY.png`, and what glows of them).</summary>
    [Test]
    public static void ThingsMockUpsStandAmong()
    {
        var art = new ArtLibrary();
        foreach ((string name, ushort kind, int designs) in new[] { ("glowcap", Tiles.Glowcap, 4), ("torch", Tiles.Torch, 1), ("fern", Tiles.Fern, 3), ("boulder", Tiles.Boulder, 4), ("workbench", Tiles.Workbench, 1), ("amber", Tiles.AmberCaps, 4), ("mushrooms", Tiles.Mushrooms, 3), ("bush", Tiles.Bush, 3), ("tallgrass", Tiles.TallGrass, 3), ("fanleaf", Tiles.Fanleaf, 2), ("bloodthorn", Tiles.MagentaFlowers, 3), ("dewbud", Tiles.PeachFlowers, 3), ("lotus", Tiles.BlueSpikes, 3), ("veilorchid", Tiles.PinkFlowers, 3), ("nightshade", Tiles.VioletFlowers, 3), ("starbloom", Tiles.WhiteFlowers, 3), ("sunburst", Tiles.Flowers, 3),
            ("broadleaf", Tiles.LeafTree, 3), ("birch", Tiles.Birch, 2), ("bare-tree", Tiles.BareTree, 4), ("tree-stump", Tiles.TreeStump, 4), ("spruce", Tiles.Spruce, 2), ("log-west", Tiles.LogShortWest, 3), ("log-east", Tiles.LogShortEast, 3),
            ("sea-rock", Tiles.SeaRock, 8), ("strand-boulder", Tiles.StrandBoulder, 8), ("lily-pads", Tiles.LilyPads, 6), ("reeds", Tiles.Reeds, 3), ("pampas", Tiles.Pampas, 3), ("sedge", Tiles.Sedge, 3), ("furnace", Tiles.Furnace, 1), ("furnace-lit", Tiles.FurnaceLit, 1), ("anvil", Tiles.Anvil, 1), ("loose-stones", Tiles.LooseStones, 3),
            ("lump-small", Tiles.LumpFirst, 3), ("lump-small-earth", (ushort)(Tiles.LumpFirst + 4), 3), ("lump-middle", (ushort)(Tiles.LumpFirst + Tiles.LumpRocks), 3), ("lump-middle-earth", (ushort)(Tiles.LumpFirst + Tiles.LumpRocks + 4), 3) })
            for (int i = 0; i < designs; i++)
            {
                Picture picture = art.Object(kind, ObjectArt.PictureAt(kind, i * 3, i * 7, 0));
                Repo.SaveShot($"sprites/{name}-{i}.{picture.OriginX}.{picture.OriginY}.png", picture.Colour);
                if (picture.Glow is { } glow) Repo.SaveShot($"sprites/{name}-{i}-glow.{picture.OriginX}.{picture.OriginY}.png", glow);
                if (picture.Ground is { } ground) Repo.SaveShot($"sprites/{name}-{i}-ground.{picture.OriginX}.{picture.OriginY}.png", ground);
                if (picture.Cast is { } cast) Repo.SaveShot($"sprites/{name}-{i}-cast.{picture.OriginX}.{picture.OriginY}.png", cast);
            }
        // The owner's lanternflower, which has no place of its own yet (decision 0091).
        for (int i = 0; i < ObjectArt.LanternflowerDesigns; i++)
        {
            Picture picture = ObjectArt.Lanternflower(i);
            Repo.SaveShot($"sprites/lanternflower-{i}.{picture.OriginX}.{picture.OriginY}.png", picture.Colour);
        }
        // The owner's licensed lotus (decision 0100): the last of the pads' designs.
        Picture lotus = ObjectArt.LilyPads(ObjectArt.LilyPadsDesigns - 1);
        Repo.SaveShot($"sprites/lotus-0.{lotus.OriginX}.{lotus.OriginY}.png", lotus.Colour);
        foreach (ushort kind in new[] { Creatures.WhiteRabbit, Creatures.Rabbit, Creatures.Fox, Creatures.Fawn, Creatures.Butterfly, Creatures.Bluebird })
            foreach (Facing facing in Enum.GetValues<Facing>())
                for (int i = 0; i < CreatureArt.Frames(kind); i++)
                {
                    Picture picture = CreatureArt.Paint(kind, facing, i);
                    Repo.SaveShot($"creatures/{Creatures.Of(kind).Name}-{facing}-{i}.{picture.OriginX}.{picture.OriginY}.png", picture.Colour);
                }
        // The explorer as the game draws them: standing, and the eight steps of the walk, each way (`sprites/explorer-South-0…8`).
        foreach (global::Game.Sim.Heading heading in Enum.GetValues<global::Game.Sim.Heading>())
            for (int i = 0; i <= FigureArt.Steps; i++)
            {
                Picture picture = art.Figure(FigureLook.Player, heading, i == 0 ? FigurePose.Stand : FigurePose.Walk + (i - 1));
                Repo.SaveShot($"sprites/explorer-{heading}-{i}.{picture.OriginX}.{picture.OriginY}.png", picture.Colour);
            }
        // And striking with what is in their hand, in nine parts: the figure, with where its hand is, which way what it holds points, and whether that is behind them; and the fingers round it.
        foreach (global::Game.Sim.Heading heading in Enum.GetValues<global::Game.Sim.Heading>())
            for (int i = 0; i < FigureArt.Blows; i++)
            {
                FigurePose pose = FigurePose.Blow + i;
                Picture picture = art.Figure(FigureLook.Player, heading, pose);
                (int x, int y, bool beyond) = art.Figures.Hand(heading, pose);
                Repo.SaveShot($"sprites/blow-{heading}-{i}_{x}_{y}_{FigureArt.Way(heading, i)}_{(beyond ? 1 : 0)}.{picture.OriginX}.{picture.OriginY}.png", picture.Colour);
                if (art.Fist(FigureLook.Player, heading, pose, pose, 0) is { } fist) Repo.SaveShot($"sprites/fist-{heading}-{i}.{fist.OriginX}.{fist.OriginY}.png", fist.Colour);
            }
        Check.That(File.Exists(Repo.PathOf("build", "shots", "sprites")) || Directory.Exists(Repo.PathOf("build", "shots", "sprites")), "The things are painted.");
    }

    // What a letter of a layered stage's second map stands for.
    static readonly Dictionary<char, ushort> Things = new()
    {
        ['P'] = Tiles.Greatfern, ['T'] = Tiles.LeafTree, ['B'] = Tiles.Birch, ['Y'] = Tiles.YoungTree, ['s'] = Tiles.Flowers, ['w'] = Tiles.WhiteFlowers, ['p'] = Tiles.PinkFlowers, ['v'] = Tiles.VioletFlowers,
        ['m'] = Tiles.MagentaFlowers, ['c'] = Tiles.PeachFlowers, ['b'] = Tiles.BlueSpikes, ['R'] = Tiles.Boulder, ['o'] = Tiles.Pebbles, ['g'] = Tiles.Glowcap, ['L'] = Tiles.LogShortWest,
        ['l'] = Tiles.LogShortEast, ['u'] = Tiles.TreeStump, ['f'] = Tiles.Fern, ['t'] = Tiles.Torch, ['q'] = Tiles.LilyPads, ['1'] = Tiles.TallGrass, ['2'] = Tiles.Bush, ['3'] = Tiles.LeafClump, ['4'] = Tiles.LooseStones, ['5'] = Tiles.Mushrooms, ['6'] = Tiles.Sedge, ['7'] = Tiles.Greatfern, ['8'] = Tiles.BlossomTree, ['9'] = Tiles.AmberCaps, ['F'] = Tiles.Fanleaf,
    };

    /// <summary>
    /// Stages in layers (tools/mockups/stages/*.layers): the game's own ground, trees, flowers, rocks and daylight, for a mock-up to be set down among them so
    /// that nothing round it is anybody's but the game's. The first map is the ground, `x` a built floor, `w` a built wall and `v` one that has
    /// fallen, all under the sky; the second, after a
    /// blank line, what stands. Saved to stages/name/: `ground` (floor tiles as stone, so that the grass laps over them), `plain` (stone alone), `grass` and `earth`
    /// (what shows where a slab is gone), `light` and `rays` (the day on a grey and on a black picture), and each thing as `thing-n.tileX.tileY.originX.originY`.
    /// </summary>
    [Test]
    public static void StagesInLayers()
    {
        var art = new ArtLibrary();
        foreach (string file in Directory.GetFiles(Path.Combine(Repo.Root, "tools", "mockups", "stages"), "*.layers").Order(StringComparer.Ordinal))
        {
            string name = Path.GetFileNameWithoutExtension(file);
            // (SANDBOX_STAGES=shells,lagoon paints those alone.)
            if (Environment.GetEnvironmentVariable("SANDBOX_STAGES") is { } only && !only.Split(',').Contains(name)) continue;
            // (What a stage held before it was drawn anew is not to stand in it still.)
            if (Repo.PathOf("build", "shots", "stages", name) is var before && Directory.Exists(before)) Directory.Delete(before, true);
            string[] lines = File.ReadAllLines(file);
            int gap = Array.IndexOf(lines, "");
            string[] ground = lines[..gap], things = lines[(gap + 1)..];
            // A place in a cave says at its end what its floor and its walls lie on: `under j`, for loam. Else it is under the sky, on grass.
            char bed = '^';
            if (things.Length > 0 && things.FirstOrDefault(l => l.StartsWith("under ", StringComparison.Ordinal)) is { } said) (bed, things) = (said[6], [.. things.Where(l => l != said)]);
            // (`let A turf-earth-wall`: a letter of this stage's own, in either map, for any kind of tile by its name; ` 3` after it, its state, and after that the ground it lies on.)
            var own = things.Where(l => l.StartsWith("let ", StringComparison.Ordinal)).Select(l => l.Split(' ')).ToDictionary(q => q[1][0], q => (Kind: Tiles.Named(q[2])!, On: q.Length > 4 ? q[4] : Tiles.Named(q[2])!.Layer == TileLayer.Wall ? Tiles.Named(q[2])!.Under : "", State: q.Length > 3 ? byte.Parse(q[3], System.Globalization.CultureInfo.InvariantCulture) : (byte)0));
            things = [.. things.Where(l => !l.StartsWith("let ", StringComparison.Ordinal))];
            int wide = ground[0].Length, high = ground.Length;
            const int past = 8;
            World Made(Func<char, char> letter, bool built, bool all = false)
            {
                char At(int x, int y) => ground[Math.Clamp(y - past, 0, high - 1)][Math.Clamp(x - past, 0, wide - 1)] is var c && all && own.ContainsKey(c) ? bed : letter(own.ContainsKey(c) ? bed : c);
                string[] rows = [.. Enumerable.Range(0, high + 2 * past).Select(y => new string([.. Enumerable.Range(0, wide + 2 * past).Select(x => At(x, y))]))];
                World world = new TextMap(rows).ToWorld(-past, -past);
                for (int y = 0; y < high; y++)
                    for (int x = 0; x < wide; x++)
                    {
                        if (ground[y][x] == '*') world.SetTile(TileLayer.Ground, x, y, Tiles.SkyDarkGrass);
                        if (ground[y][x] == 'Z') world.SetTile(TileLayer.Ground, x, y, Tiles.SkyEarth);
                        if (ground[y][x] == 'w' && built) world.SetTile(TileLayer.Wall, x, y, Tiles.CastleWall);
                        if (ground[y][x] == 'x' && built && letter('x') == '^') world.SetTile(TileLayer.Floor, x, y, Tiles.OakFloor);
                    }
                for (int y = -past; all && y < high + past; y++)
                    for (int x = -past; x < wide + past; x++)
                        if (own.TryGetValue(ground[Math.Clamp(y, 0, high - 1)][Math.Clamp(x, 0, wide - 1)], out var its))
                        {
                            // (Rock lies on its own ground: under the roof or open to the sky, as it does in the world.)
                            if (its.On.Length > 0) world.SetTile(TileLayer.Ground, x, y, Tiles.Named(its.On)!.Id);
                            world.SetTile(its.Kind.Layer, x, y, its.Kind.Id, its.State);
                        }
                return world;
            }

            World lapped = Made(c => c is 'x' or 'v' ? ',' : c is 'w' or '*' or 'Z' ? bed : c, built: true, all: true);
            PixelCanvas picture = Overview.Paint(lapped, art, 0, 0, wide, high);
            World standing = Made(c => c is 'x' or 'v' ? ',' : c is 'w' or '*' or 'Z' ? bed : c, built: true, all: true);
            for (int y = 0; y < things.Length; y++)
                for (int x = 0; x < things[y].Length; x++)
                    if (own.TryGetValue(things[y][x], out var stands)) standing.SetTile(stands.Kind.Layer, x, y, stands.Kind.Id, stands.State);
            int n = 0;
            for (int y = 0; y < things.Length; y++)
                for (int x = 0; x < things[y].Length; x++)
                {
                    if (!(own.TryGetValue(things[y][x], out var thing) && (thing.Kind.Id is var kind) && kind != Tiles.None) && !Things.TryGetValue(things[y][x], out kind)) continue;
                    // (A fence has its picture by what it goes on to.)
                    Picture p = art.Object(kind, WorldRenderer.ObjectFrame(new StandingTile(x, y, kind, ObjectArt.ShapeAt(standing, kind, x, y)), 0));
                    int left = x * World.TS + World.TS / 2 - p.OriginX, top = (y + 1) * World.TS - p.OriginY + Look.TopRise;
                    if (p.Ground is { } under) picture.DrawImage(under, left, top);
                    if (p.Cast is { } cast) picture.DrawImage(cast, left, top);
                    Repo.SaveShot($"stages/{name}/thing-{n}.{x}.{y}.{p.OriginX}.{p.OriginY}.png", p.Colour);
                    if (p.Glow is { } glow) Repo.SaveShot($"stages/{name}/glow-{n}.{x}.{y}.{p.OriginX}.{p.OriginY}.png", glow);
                    n++;
                }
            Repo.SaveShot($"stages/{name}/ground.png", picture);
            Repo.SaveShot($"stages/{name}/plain.png", Overview.Paint(Made(_ => ',', built: false), art, 0, 0, wide, high));
            World bare = Made(_ => '^', built: false);
            Repo.SaveShot($"stages/{name}/grass.png", Overview.Paint(bare, art, 0, 0, wide, high));
            for (int y = -past; y < high + past; y++)
                for (int x = -past; x < wide + past; x++) bare.SetTile(TileLayer.Ground, x, y, Tiles.SkyEarth);
            Repo.SaveShot($"stages/{name}/earth.png", Overview.Paint(bare, art, 0, 0, wide, high));
            World day = Made(c => c is 'x' or 'v' or 'w' or '*' or 'Z' ? bed : c, built: true, all: true);
            foreach ((string what, Rgba tone) in new[] { ("light", new Rgba(128, 128, 128)), ("rays", new Rgba(0, 0, 0)) })
            {
                var flat = new PixelCanvas(picture.Width, picture.Height);
                flat.Fill(tone);
                Repo.SaveShot($"stages/{name}/{what}.png", ArtLab.Subjects.Lit(day, flat, 0, 0, wide, high));
            }
            Check.That(n > 0, $"The stage '{name}' has things standing in it.");
        }
    }

    [Test]
    public static void TheRoomsMockUpsAreStagedIn()
    {
        var art = new ArtLibrary();
        Stage(art, "hollows", Tiles.EarthWall, Tiles.EarthGround, (1, 2, Tiles.Roots), (6, 2, Tiles.LooseStones), (7, 2, Tiles.EarthWall));
        Stage(art, "meadow", Tiles.None, Tiles.SkyGrass, (0, 1, Tiles.LeafTree), (7, 1, Tiles.WhiteFlowers), (6, 0, Tiles.Flowers), (3, 0, Tiles.Boulder), (0, 6, Tiles.WhiteFlowers));
        Stage(art, "wet", Tiles.StoneWall, Tiles.StoneGround, (0, 2, Tiles.StillWater), (1, 2, Tiles.StillWater), (0, 3, Tiles.StillWater), (1, 3, Tiles.StillWater), (6, 2, Tiles.LooseStones));
        Stage(art, "mossdeep", Tiles.MossrockWall, Tiles.Loam, (0, 2, Tiles.Glowcap), (6, 2, Tiles.Glowcap), (3, 2, Tiles.Roots));
        Stage(art, "cinderways", Tiles.BasaltWall, Tiles.Ash, (0, 2, Tiles.LooseStones), (7, 2, Tiles.BasaltWall));
        Stage(art, "barrow", Tiles.StoneWall, Tiles.StoneGround, (1, 2, Tiles.Torch), (6, 2, Tiles.Torch), (0, 2, Tiles.StoneWall), (7, 2, Tiles.StoneWall));
        Stage(art, "rimstone", Tiles.RimstoneWall, Tiles.RimstoneGround, (0, 2, Tiles.RimstoneWall), (0, 3, Tiles.RimstoneWall), (0, 4, Tiles.RimstoneWall), (0, 5, Tiles.RimstoneWall), (0, 6, Tiles.RimstoneWall), (6, 2, Tiles.LooseStones));
        Stage(art, "den", Tiles.TurfEarthWall, Tiles.Grass, (0, 2, Tiles.TurfEarthWall), (7, 2, Tiles.TurfEarthWall), (1, 2, Tiles.Glowcap), (6, 2, Tiles.Glowcap));
    }
}
