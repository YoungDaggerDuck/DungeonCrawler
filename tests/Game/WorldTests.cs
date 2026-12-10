// The world: tiles in chunks, the one door for change and its events, the hash, and maps written as text.

using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Tests.Game;

public static class WorldTests
{
    static World Small() => new TextMap(
        "#####",
        "#...#",
        "#.e.#",
        "#####").ToWorld();

    [Test]
    public static void AMapWrittenAsTextBecomesTiles()
    {
        World world = Small();
        Check.Equal(Tiles.StoneWall, world.GetTile(TileLayer.Wall, 0, 0), "A '#' is a stone wall.");
        Check.Equal(Tiles.StoneGround, world.GetTile(TileLayer.Ground, 0, 0), "Stone ground lies under a stone wall.");
        Check.Equal(Tiles.EarthGround, world.GetTile(TileLayer.Ground, 1, 1), "A '.' is earth ground.");
        Check.Equal(Tiles.None, world.GetTile(TileLayer.Wall, 1, 1), "A '.' has no wall.");
        Check.Equal(Tiles.EarthWall, world.GetTile(TileLayer.Wall, 2, 2), "An 'e' is an earth wall.");
        Check.That(world.IsWall(2, 2) && !world.IsOpen(2, 2), "A wall is a wall and is not open.");
        Check.That(world.IsOpen(1, 1), "Ground with no wall is open.");
        Check.Equal(Tiles.None, world.GetTile(TileLayer.Ground, 100, 100), "Where there is no chunk there is nothing.");
        Check.That(!world.IsOpen(100, 100), "Where there is no chunk nothing is open.");
    }

    [Test]
    public static void AMapCanSitWestAndNorthOfZero()
    {
        var map = new TextMap("#.", ".@");
        World world = map.ToWorld(-17, -33);
        Check.Equal(Tiles.StoneWall, world.GetTile(TileLayer.Wall, -17, -33), "The map's first letter is at its origin.");
        Check.Equal(Tiles.EarthGround, world.GetTile(TileLayer.Ground, -16, -32), "The map's last letter is one tile east and south.");
        Check.Equal((1, 1), map.Mark('@'), "A mark's place is kept.");
        Check.Equal(4, world.ChunkCount, "A map across a chunk corner makes four chunks.");
    }

    [Test]
    public static void SetTileRaisesChangingThenWritesThenRaisesChanged()
    {
        World world = Small();
        var log = new List<string>();
        world.TileChanging += c => log.Add($"changing {c.Before}>{c.After} now {world.GetTile(c.Layer, c.X, c.Y)}");
        world.TileChanged += c => log.Add($"changed {c.Before}>{c.After} now {world.GetTile(c.Layer, c.X, c.Y)}");

        bool changed = world.SetTile(TileLayer.Wall, 2, 2, Tiles.None);

        Check.That(changed, "Removing a wall is a change.");
        Check.Equal(2, log.Count, "One change raises two events.");
        Check.Equal($"changing {Tiles.EarthWall}>{Tiles.None} now {Tiles.EarthWall}", log[0], "TileChanging comes first, while the old tile is still there.");
        Check.Equal($"changed {Tiles.EarthWall}>{Tiles.None} now {Tiles.None}", log[1], "TileChanged comes after the tile is written.");
    }

    [Test]
    public static void SettingATileToWhatItIsDoesNothing()
    {
        World world = Small();
        int events = 0;
        world.TileChanging += _ => events++;
        world.TileChanged += _ => events++;
        Check.That(!world.SetTile(TileLayer.Wall, 2, 2, Tiles.EarthWall), "Setting a tile to itself is not a change.");
        Check.That(!world.SetTile(TileLayer.Wall, 500, 500, Tiles.EarthWall), "A place with no chunk cannot be changed.");
        Check.Equal(0, events, "Nothing changed, so no event was raised.");
        Check.That(world.SetTile(TileLayer.Object, 1, 1, Tiles.Fence, 3), "Setting a tile with a state is a change.");
        Check.Equal((byte)3, world.GetState(TileLayer.Object, 1, 1), "The state is kept.");
        Check.That(world.SetTile(TileLayer.Object, 1, 1, Tiles.Fence, 4), "Changing only the state is a change.");
        Check.Equal(4, events, "Two changes raised four events.");
    }

    [Test]
    public static void TheHashTellsWorldsApartAndIgnoresTheOrderOfChunks()
    {
        var map = new TextMap(Enumerable.Repeat(new string('.', 40), 40).ToArray());
        World a = map.ToWorld();
        var b = new World(0);
        foreach (Chunk chunk in a.Chunks.Reverse()) b.AddChunk(chunk);
        Check.Equal(a.Hash(), b.Hash(), "The same chunks added in another order give the same hash.");

        ulong before = a.Hash();
        a.SetTile(TileLayer.Wall, 20, 20, Tiles.EarthWall);
        Check.That(a.Hash() != before, "One tile changed changes the hash.");
        a.SetTile(TileLayer.Wall, 20, 20, Tiles.None);
        Check.Equal(before, a.Hash(), "Changing it back gives the first hash again.");
    }

    [Test]
    public static void ChunksComingAndGoingRaiseEvents()
    {
        var world = new World(0);
        int added = 0, removed = 0;
        world.ChunkAdded += _ => added++;
        world.ChunkRemoved += _ => removed++;
        world.AddChunk(new Chunk(3, -2));
        Check.Equal(1, added, "Adding a chunk raises ChunkAdded.");
        Check.That(world.GetChunk(3, -2) != null && world.ChunkAt(3 * 16 + 5, -2 * 16 + 5) != null, "The chunk is found by its place and by a tile in it.");
        Check.That(world.RemoveChunk(3, -2) && removed == 1, "Removing it raises ChunkRemoved.");
        Check.That(!world.RemoveChunk(3, -2), "It cannot be removed twice.");
    }

    [Test]
    public static void TheTableOfTilesIsInOrderAndNamed()
    {
        for (int i = 0; i < Tiles.Count; i++)
        {
            TileKind kind = Tiles.Of((ushort)i);
            Check.Equal(i, (int)kind.Id, "A tile's id is its line in the table.");
            Check.Equal(kind, Tiles.Named(kind.Name), "A tile is found by its name.");
            Check.That(kind.Name == kind.Name.ToLowerInvariant() && !kind.Name.Contains(' '), $"The name '{kind.Name}' is lower case with dashes.");
        }
        Check.That(Tiles.Named("no-such-tile") == null, "A name that is not in the table finds nothing.");
    }
}
