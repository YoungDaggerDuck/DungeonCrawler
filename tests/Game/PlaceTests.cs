// Tests of natural places (milestone 16, decisions 0070 to 0076): their tiles first. Still water is ground that is an
// edge (decision 0071): feet stop at it as at a pit, a shot flies over it, nothing is built on it, and /go never lands
// in it. Every new letter lays what the table says.

using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class PlaceTests
{
    const int TS = World.TS;

    // A bank of earth, a pool of still water two tiles across, and a bank beyond it; a skywell's spring below.
    static readonly TextMap Pool = new(
        "##################",
        "#.......~~.......#",
        "#..@....~~.......#",
        "#.......~~.......#",
        "#.......==.......#",
        "##################");

    [Test]
    public static void FeetStopAtStillWaterAndAShotFliesOverIt()
    {
        World world = Pool.ToWorld();
        foreach ((int x, int y) in new[] { (8, 1), (9, 2), (8, 4) })
        {
            Check.Equal(Layers.Edge, Collision.At(world, x, y), $"Water at ({x}, {y}) is an edge: it stops feet and nothing else.");
            Check.That(Body.Blocked(world, x, y), $"And a body cannot step onto it at ({x}, {y}).");
            Check.That(!world.IsOpen(x, y), $"And it is nowhere to stand ({x}, {y}).");
        }
        Check.That(Tiles.IsEdge[Tiles.StillWater] && Tiles.IsEdge[Tiles.SpringWater] && !Tiles.IsEdge[Tiles.Silt], "Both waters are edges, and their banks are not.");

        var body = new Body { X = 3.5 * TS, Y = 2.5 * TS, HalfW = 4, HalfH = 3 };
        for (int i = 0; i < 180; i++) body.Step(world, 72 * Body.Drag, 0, Body.Drag, GameSession.Tick);
        Check.Near(8 * TS - 4, body.X, 0.01, "Walking east into the pool, a body stops at the water's edge.");

        var play = new Play(Pool).Give(Items.WoodBow).Hold(Items.WoodBow).AimAt(16, 2.5).Use();
        play.Step(GameSession.Tick);
        Check.Equal(1, play.Session.Flight.All.Count, "The bow looses an arrow.");
        Shot arrow = play.Session.Flight.All[0];
        play.Use(false);
        double furthest = 0;
        Check.That(play.StepUntil(() =>
        {
            furthest = Math.Max(furthest, arrow.X);
            return play.Session.Flight.All.Count == 0;
        }, 3), "The arrow comes to an end.");
        Check.That(furthest > 11 * TS, $"It flew over the water and on beyond it (to {furthest / TS:0.0} tiles).");
    }

    [Test]
    public static void NothingIsPlacedOnWaterAndGoNeverLandsInIt()
    {
        var play = new Play(Pool);
        foreach (ushort kind in new[] { Tiles.StoneWall, Tiles.Torch, Tiles.Workbench })
        {
            Check.That(!play.Session.Building.CanPlace(Tiles.Of(kind), 8, 2), $"No {Tiles.Of(kind).Name} is placed on still water.");
            Check.That(!play.Session.Building.CanPlace(Tiles.Of(kind), 9, 4), $"Nor on spring water.");
            Check.That(play.Session.Building.CanPlace(Tiles.Of(kind), 6, 2), $"A {Tiles.Of(kind).Name} is placed on the bank.");
        }

        // A pool in a world made from a plan: /go to its middle stands the player on its bank, never in it.
        GameSession s = NewGame.Start(1);
        (int px, int py) = (TileOf(s.Player.Body.X), TileOf(s.Player.Body.Y));
        // Generation's ground near the start, flooded with water: the world is what /go stands the player on.
        (int wx, int wy) = ChunkGen.OpenNear(s.Generation.Plan!, s.Generation.Plan!.Map.At(px, py).Biome, px + 4, py + 4, 8)!.Value;
        for (int j = -2; j <= 2; j++)
            for (int i = -2; i <= 2; i++)
                if (s.World.IsOpen(wx + i, wy + j)) s.World.SetTile(TileLayer.Ground, wx + i, wy + j, Tiles.StillWater);
        Note went = Run(s, $"/go {wx} {wy}");
        (int lx, int ly) = (TileOf(s.Player.Body.X), TileOf(s.Player.Body.Y));
        Check.That(went.Kind == NoteKind.Reply, $"/go to a pool's middle goes: {went.Text}");
        Check.That(s.World.GetTile(TileLayer.Ground, lx, ly) != Tiles.StillWater && s.World.IsOpen(lx, ly), $"It stands the player on its bank ({lx}, {ly}), not in the water.");
        Check.That(Math.Max(Math.Abs(lx - wx), Math.Abs(ly - wy)) >= 3, "Past the water, which reaches two tiles from the middle.");

        static int TileOf(double at) => (int)Math.Floor(at / TS);
    }

    [Test]
    public static void EveryNewLetterLaysWhatTheTableSays()
    {
        (char Letter, ushort Ground)[] grounds =
        [
            ('~', Tiles.StillWater), ('=', Tiles.SpringWater), ('_', Tiles.Silt), ('-', Tiles.SkySilt),
            ('"', Tiles.Grass), ('^', Tiles.SkyGrass), ('\'', Tiles.SkyPetalfall),
        ];
        foreach ((char letter, ushort ground) in grounds)
        {
            Check.Equal((ground, Tiles.None, Tiles.None), Letters.Fixed(letter), $"'{letter}' lays {Tiles.Of(ground).Name}, and nothing on it.");
            Check.Equal((ground, Tiles.None, Tiles.None), TextMap.Meaning(letter), $"A text map reads '{letter}' as {Tiles.Of(ground).Name}.");
            Check.That(Letters.Known(letter), $"'{letter}' is a letter of the table, which a structure's legend may not take.");
        }
        // Under the sky or not: one fact of one tile, which a band chooses by naming its ground.
        foreach ((char letter, ushort ground) in grounds)
            Check.Equal("=-^'".Contains(letter), Tiles.IsSky[ground], $"'{letter}' is {(Tiles.IsSky[ground] ? "" : "not ")}open to the sky.");
        Check.That(TileSounds.ByFamily.ContainsKey("grass") && TileSounds.ByFamily.ContainsKey("water") && TileSounds.ByFamily.ContainsKey("leaf") && TileSounds.ByFamily.ContainsKey("bough"),
            "The new families have their sounds, with names that exist.");
    }

    static Note Run(GameSession s, string line)
    {
        Note? answer = null;
        void Heard(Note note) => answer = note;
        s.Noted += Heard;
        s.Commands.Run(line);
        s.Noted -= Heard;
        return answer ?? throw new InvalidOperationException($"'{line}' was not answered.");
    }
}
