// What the player builds (decisions 0109 to 0112): floors laid over the ground and taken up again, fences that join, walls
// that are built, and that all of it can be made. How it looks is BuildKitShots'.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Art.Terrain;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class BuildKitTests
{
    const int TS = World.TS;

    static readonly ushort[] Floors = [Tiles.OakFloor, Tiles.PalmFloor, Tiles.CherryFloor, Tiles.PineFloor];
    static readonly ushort[] Fences = [Tiles.Fence, Tiles.PicketFence, Tiles.WattleFence];

    static Play Field() => new Play(new TextMap(
        "^^^^^^^^^^",
        "^@^^^^^^=^",
        "^^^^^#^^^^",
        "^^^^^^^^^^")).Stand(2.5, 1.5);

    [Test]
    public static void AFloorIsLaidOverTheGroundAndTheGroundStays()
    {
        foreach (ushort floor in Floors)
        {
            Play play = Field();
            TileKind kind = Tiles.Of(floor);
            Building building = play.Session.Building;
            Check.That(building.Place(kind, 4, 1), $"{kind.Title} are laid on open ground.");
            Check.Equal(floor, play.World.GetTile(TileLayer.Floor, 4, 1), "They are there.");
            Check.Equal(Tiles.SkyGrass, play.World.GetTile(TileLayer.Ground, 4, 1), "The grass is still under them, so the day still falls there.");
            Check.That(play.Session.Census.Lit(4, 1), "And it is lit as ground under the sky is.");
            Check.That(!building.CanPlace(kind, 4, 1) && !building.CanPlace(Tiles.Of(Tiles.OakFloor), 4, 1), "A floor is not laid on a floor.");
            Check.That(!building.CanPlace(kind, 8, 1) && !building.CanPlace(kind, 5, 2), "Nor on water, nor inside a wall.");
            Check.That(building.CanPlace(kind, 2, 1), "It may be laid under the player's own feet.");
            Check.That(building.Place(Tiles.Of(Tiles.Torch), 4, 1) && building.CanPlace(Tiles.Of(Tiles.TimberWall), 4, 1) == false, "A torch stands on it.");
        }
    }

    [Test]
    public static void AFloorGoesUnderWhatThePlayerPutAndNeverUnderWhatGrows()
    {
        Play play = Field();
        TileKind floor = Tiles.Of(Tiles.OakFloor);
        foreach (ushort put in new[] { Tiles.Torch, Tiles.Workbench, Tiles.Fence, Tiles.PicketFence, Tiles.WattleFence })
        {
            play.World.SetTile(TileLayer.Object, 6, 1, put);
            Check.That(play.Session.Building.CanPlace(floor, 6, 1), $"Boards go under a {Tiles.Of(put).Name}.");
        }
        foreach (ushort grows in new[] { Tiles.LeafTree, Tiles.Flowers, Tiles.TallGrass, Tiles.Roots, Tiles.MossSprout, Tiles.TreeStump })
        {
            play.World.SetTile(TileLayer.Object, 6, 1, grows);
            Check.That(!play.Session.Building.CanPlace(floor, 6, 1), $"Boards never go under {Tiles.Of(grows).Name}.");
        }
        // And nothing is planted on boards, whatever is under them.
        play.World.SetTile(TileLayer.Object, 6, 1, Tiles.None);
        play.World.SetTile(TileLayer.Ground, 6, 1, Tiles.EarthGround);
        Check.That(play.Session.Building.CanPlace(Tiles.Of(Tiles.MossSprout), 6, 1), "Moss is planted on earth.");
        play.World.SetTile(TileLayer.Floor, 6, 1, Tiles.OakFloor);
        Check.That(!play.Session.Building.CanPlace(Tiles.Of(Tiles.MossSprout), 6, 1), "And not on boards laid over it.");
    }

    [Test]
    public static void AHoldThatBreaksAFenceLeavesTheBoardsItStoodOn()
    {
        Play play = Field();
        play.Give(Items.WoodPick).Hold(Items.WoodPick).PointAt(4, 1);
        play.World.SetTile(TileLayer.Floor, 4, 1, Tiles.OakFloor);
        play.World.SetTile(TileLayer.Object, 4, 1, Tiles.WattleFence);
        play.Use().Step(180);
        Check.Equal(Tiles.None, play.World.GetTile(TileLayer.Object, 4, 1), "The fence is broken.");
        Check.Equal(Tiles.OakFloor, play.World.GetTile(TileLayer.Floor, 4, 1), "Three seconds on, still held, the boards are whole.");
        play.Use(false).Step(2);
        play.Use();
        Check.That(play.StepUntil(() => play.World.GetTile(TileLayer.Floor, 4, 1) == Tiles.None, 3), "A new press on the boards takes them up.");
        Check.Equal(Tiles.SkyGrass, play.World.GetTile(TileLayer.Ground, 4, 1), "And the grass is there again.");
        play.Use(false).Walk(1, 0);
        Check.That(play.StepUntil(() => play.Player.Bag.CountOf(Items.OakFloor) == 1, 4), "The boards come back whole.");

        // The hold is the player's state: kept, and in their hash.
        PlayerState kept = play.Player.Keep();
        Check.That(kept.HeldFloor, "That the hold began on a floor is kept.");
        Check.That(Hashing.Player(0, kept, play.Player.Wake) != Hashing.Player(0, kept with { HeldFloor = false }, play.Player.Wake), "And hashed.");
    }

    [Test]
    public static void HandsAndSwordsLeaveAFloorAlone()
    {
        foreach (ushort held in new[] { Items.None, Items.WoodSword })
        {
            Play play = Field();
            if (held != Items.None) play.Give(held).Hold(held);
            play.World.SetTile(TileLayer.Floor, 4, 1, Tiles.PineFloor);
            play.PointAt(4, 1).Use().Step(240);
            Check.Equal(Tiles.PineFloor, play.World.GetTile(TileLayer.Floor, 4, 1), "Four seconds of it, the boards are there.");
            Check.That(play.Notes.All(n => n.Kind != NoteKind.TooHard), "And nothing rang off them: a house is lived in.");
        }
    }

    [Test]
    public static void FeetOnBoardsSoundOfWood()
    {
        Play play = Field();
        for (int x = 0; x < 8; x++) play.World.SetTile(TileLayer.Floor, x, 1, Tiles.OakFloor);
        play.Walk(1, 0).Step(60);
        string wood = TileSounds.Of(Tiles.Of(Tiles.OakFloor)).Step, grass = TileSounds.Of(Tiles.Of(Tiles.SkyGrass)).Step;
        Check.That(play.Sounds.Contains(wood) && !play.Sounds.Contains(grass), "Steps on boards over grass are steps on wood.");
    }

    static World Laid(ushort kind, params (int X, int Y)[] places)
    {
        World world = new TextMap([.. Enumerable.Repeat(new string('^', 16), 12)]).ToWorld();
        foreach ((int x, int y) in places) world.SetTile(TileLayer.Object, x, y, kind);
        return world;
    }

    [Test]
    public static void AFenceAloneIsAPostAndJoinsWhateverStandsBesideIt()
    {
        foreach (ushort kind in Fences)
        {
            string name = Tiles.Of(kind).Name;
            World world = Laid(kind, (4, 4));
            Check.Equal(0, FenceShape.At(world, kind, 4, 4).Number, $"A {name} alone is a post.");
            foreach (ushort other in Fences)
            {
                world.SetTile(TileLayer.Object, 5, 4, other);
                FenceShape west = FenceShape.At(world, kind, 4, 4), east = FenceShape.At(world, other, 5, 4);
                Check.That(west is { East: true, West: false, North: false, South: false, Bare: false } && east is { West: true, East: false, Bare: false }, $"A {name} and a {Tiles.Of(other).Name} join, each with its post.");
            }
            world.SetTile(TileLayer.Object, 5, 4, Tiles.None);
            foreach ((int dx, int dy) in new[] { (0, -1), (1, 0), (0, 1), (-1, 0) })
            {
                world.SetTile(TileLayer.Wall, 4 + dx, 4 + dy, Tiles.StoneWall);
                FenceShape s = FenceShape.At(world, kind, 4, 4);
                Check.Equal((dy < 0, dx > 0, dy > 0, dx < 0), (s.North, s.East, s.South, s.West), $"A {name} joins a wall on that side alone.");
                world.SetTile(TileLayer.Wall, 4 + dx, 4 + dy, Tiles.None);
            }
            world.SetTile(TileLayer.Object, 5, 4, Tiles.Torch);
            Check.Equal(0, FenceShape.At(world, kind, 4, 4).Number, $"A {name} does not join a torch.");
        }
    }

    [Test]
    public static void ALongRunGoesWithoutMostOfItsPosts()
    {
        (int, int)[] across = [.. Enumerable.Range(1, 11).Select(x => (x, 4))], down = [.. Enumerable.Range(1, 9).Select(y => (4, y))];
        foreach (ushort kind in Fences)
        {
            string name = Tiles.Of(kind).Name;
            World row = Laid(kind, across), column = Laid(kind, down);
            bool[] bare = [.. across.Select(p => FenceShape.At(row, kind, p.Item1, p.Item2).Bare)], away = [.. down.Select(p => FenceShape.At(column, kind, p.Item1, p.Item2).Bare)];
            Check.That(!bare[0] && !bare[^1] && !away[0] && !away[^1], $"A run of {name} has a post at each end.");
            Check.That(bare.Count(b => b) >= 4 && away.Count(b => b) >= 5, $"And goes without the posts it can ({bare.Count(b => !b)} posts of {bare.Length} across, {away.Count(b => !b)} of {away.Length} away).");
            // A crossing has its post.
            row.SetTile(TileLayer.Object, 5, 5, kind);
            Check.That(!FenceShape.At(row, kind, 5, 4).Bare, $"A {name} that another joins from the side has its post.");
        }
        World ranch = Laid(Tiles.Fence, across);
        for (int x = 1; x <= 11; x++)
        {
            FenceShape s = FenceShape.At(ranch, Tiles.Fence, x, 4);
            if (s.Bare) continue;
            Check.That(x == 11 || s.EastSpan == (FenceShape.At(ranch, Tiles.Fence, x + 1, 4).Bare ? 2 : 1), "A cross runs to the next post, one tile off or two.");
        }
    }

    [Test]
    public static void AFenceIsSeenFromTheHeightABlockIs()
    {
        // The owner: "compare to regular world walls/block etc. to make sure the top-down angle is similarly high". A block
        // is eight pixels of top over sixteen of face; a fence stands well under it. And nothing shows through the ranch's
        // boards where they run away up the screen ("there is a see-through line ... remove that").
        foreach (ushort kind in Fences)
        {
            for (int n = 0; n < FenceShape.Count; n++)
            {
                FenceShape shape = FenceShape.Of(n);
                Picture picture = ObjectArt.FencePicture(kind, n);
                int top = 0;
                while (Enumerable.Range(0, TS).All(x => picture.Colour.GetPixel(x, top).A == 0)) top++;
                int over = picture.OriginY - TS - top;
                Check.That(over <= 4, $"A {Tiles.Of(kind).Name} (shape {n}) rises {over} pixels over its own tile, where a block's top rises {Look.TopRise}.");
                if (!(shape is { Bare: true, North: true, South: true, East: false })) continue;
                for (int y = 0; y < TS; y++)
                {
                    int first = Enumerable.Range(0, TS).First(x => picture.Colour.GetPixel(x, y + picture.OriginY - TS).A != 0);
                    int last = Enumerable.Range(0, TS).Last(x => picture.Colour.GetPixel(x, y + picture.OriginY - TS).A != 0);
                    Check.That(Enumerable.Range(first, last - first + 1).All(x => picture.Colour.GetPixel(x, y + picture.OriginY - TS).A != 0), $"No line of ground shows through a {Tiles.Of(kind).Name} running away (row {y}).");
                }
            }
        }
    }

    [Test]
    public static void ABuiltWallsTopIsAsThickAcrossTheScreenAsDownItAndNeverBlack()
    {
        foreach (ushort kind in new[] { Tiles.CastleWall, Tiles.TimberWall })
        {
            string name = Tiles.Of(kind).Name;
            World world = new TextMap([.. Enumerable.Repeat(new string('^', 16), 12)]).ToWorld();
            for (int y = 3; y < 8; y++)
                for (int x = 3; x < 8; x++) world.SetTile(TileLayer.Wall, x, y, kind);
            world.SetTile(TileLayer.Wall, 11, 4, kind);
            PixelCanvas alone = TerrainPainter.BlockAlone(world, 11, 4), inside = TerrainPainter.BlockAlone(world, 5, 5), foot = TerrainPainter.BlockAlone(world, 5, 7);
            Check.Equal(TS * 2, alone.Height, "Its picture is a tile of top over a tile of face (decision 0118).");
            for (int y = 0; y < alone.Height; y++)
                for (int x = 0; x < TS; x++)
                {
                    Check.That(alone.GetPixel(x, y).A == 255 && foot.GetPixel(x, y).A == 255, $"A {name} alone is a whole block: sixteen rows of top over sixteen of face.");
                    Check.That((inside.GetPixel(x, y).A == 255) == (y < TS), $"A {name} with walls all round shows a tile of its top.");
                    if (y < TS) Check.That(inside.GetPixel(x, y) is { } c && c.R + c.G + c.B > 90, $"And it is paved, never black ({c}).");
                }
            // The owner's word: a run across the screen as thick on top as one down it. Its top's far edge and the lip over its face are
            // sixteen rows apart, as the two edges of a run down the screen are sixteen columns apart, with the same middle between them.
            World ring = new TextMap([.. Enumerable.Repeat(new string('^', 16), 12)]).ToWorld();
            for (int i = 2; i <= 9; i++)
                foreach ((int x, int y) in new[] { (i, 2), (i, 9), (2, i), (9, i) }) ring.SetTile(TileLayer.Wall, x, y, kind);
            PixelCanvas across = TerrainPainter.BlockAlone(ring, 5, 9), down = TerrainPainter.BlockAlone(ring, 2, 5);
            int Tone(PixelCanvas of, int x, int y) => of.GetPixel(x, y).R + of.GetPixel(x, y).G + of.GetPixel(x, y).B;
            double Row(int y) => Enumerable.Range(0, TS).Average(x => Tone(across, x, y));
            double Column(int x) => Enumerable.Range(0, TS).Average(y => Tone(down, x, y));
            Check.That(Row(0) > Row(7) && Row(TS - 1) > Row(7), $"Across the screen its top is edged a tile apart ({Row(0):0}, {Row(7):0}, {Row(TS - 1):0}).");
            // (Its east side is turned from the light.)
            Check.That(Column(0) > Column(7) && Math.Abs(Column(TS - 1) - Column(7)) > 20, $"And down it ({Column(0):0}, {Column(7):0}, {Column(TS - 1):0}).");
            // Beside rock, which is half a tile lower, it ends square and shows its face over the rock's top.
            ring.SetTile(TileLayer.Wall, 5, 10, Tiles.StoneWall);
            Check.That(TerrainPainter.BlockAlone(ring, 5, 9).GetPixel(5, TS + 3).A == 255, "Over rock it still shows its face.");
        }
    }

    [Test]
    public static void WhatStandsRightBehindABuiltWallShowsThrough()
    {
        PixelCanvas whole = ItemArt.Paint(Items.Stone), showing = new ArtLibrary().Showing(whole);
        int there = 0, shown = 0;
        for (int y = 0; y < whole.Height; y++)
            for (int x = 0; x < whole.Width; x++)
            {
                if (whole.GetPixel(x, y).A != 0) there++;
                if (showing.GetPixel(x, y).A == 0) continue;
                shown++;
                Check.Equal(whole.GetPixel(x, y), showing.GetPixel(x, y), "Each pixel shown is the thing's own.");
            }
        Check.That(Math.Abs(shown - there / 2.0) <= there * 0.05, $"Every other pixel of it shows ({shown} of {there}).");
    }

    [Test]
    public static void AHouseLitFromWithinKeepsItsCorners()
    {
        // A room of built walls in the dark with a torch in it: the outer corner of its top is lit. A room of rock's is not.
        double Corner(ushort wall)
        {
            var world = new World(1);
            for (int cy = -1; cy <= 1; cy++)
                for (int cx = -1; cx <= 1; cx++)
                {
                    var chunk = new Chunk(cx, cy);
                    Array.Fill(chunk.Tiles(TileLayer.Ground), Tiles.EarthGround);
                    world.AddChunk(chunk);
                }
            for (int i = 2; i <= 8; i++)
                foreach ((int x, int y) in new[] { (i, 2), (i, 8), (2, i), (8, i) }) world.SetTile(TileLayer.Wall, x, y, wall);
            var light = new LightField();
            light.Begin(world, -8, -8, 28, 28);
            var stamp = new LightStamp();
            stamp.Make(world, 5.5, 5.5, 7.5);
            light.Add(stamp, new Rgba(255, 214, 160), 1);
            light.Finish();
            Rgba c = light.ShownAt(2.2, 1.7); // the north-west corner's top, half a tile up the screen
            return c.R + c.G + c.B;
        }
        double built = Corner(Tiles.TimberWall), rock = Corner(Tiles.StoneWall);
        Console.WriteLine($"    the corner of a lit house: {built:0} of 765; of a room of rock, {rock:0}");
        Check.That(built > 90 && rock < built / 2, $"A house keeps its corners in the dark ({built:0}), where rock falls away into black ({rock:0}).");
    }

    [Test]
    public static void EverythingBuiltCanBeMadeFromWhatTheWorldGives()
    {
        // What a tile or a creature drops, then what can be made of that, until nothing new can be.
        var had = new HashSet<string>(Tiles.All.Select(t => t.Drops).Where(d => d.Length > 0));
        // (A thing placed drops itself: it is had only once it is made.)
        had.RemoveWhere(d => Items.Named(d) is { Places.Length: > 0 } && d is not ("earth" or "stone" or "moss"));
        for (bool more = true; more;)
        {
            more = false;
            foreach (RecipeKind recipe in Recipes.All)
                if (recipe.Needs.All(n => had.Contains(n.Item)) && (recipe.ByHand || had.Contains(recipe.Station)) && had.Add(recipe.Makes)) more = true;
        }
        foreach (string built in new[] { "fence", "picket-fence", "wattle-fence", "oak-floor", "palm-floor", "cherry-floor", "pine-floor", "castle-wall", "timber-wall", "oak-door", "palm-door", "cherry-door", "pine-door", "castle-door" })
        {
            Check.That(had.Contains(built), $"The {built} can be made from what the world gives.");
            Check.That(Items.Named(built) is { } item && Tiles.Named(item.Places) is { } tile && tile.Drops == built, $"Taken up again, the {built} comes back whole.");
        }
        // The owner: each tree its own floor.
        foreach ((string tree, string floor) in new[] { ("leaf-tree", "oak-floor"), ("greatfern", "palm-floor"), ("bare-tree", "cherry-floor"), ("spruce", "pine-floor") })
            Check.That(Recipes.All.Single(r => r.Makes == floor).Needs is [var need] && need.Item == Tiles.Named(tree)!.Drops, $"The wood of a {tree} makes {floor}, and nothing else is needed.");
    }
}
