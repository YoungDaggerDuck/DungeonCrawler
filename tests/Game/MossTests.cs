// Moss that lives (milestone 19, decision 0121): it draws back from fire and creeps in again, and from no other light; heaped in a way it stops feet until fire opens it, and never closes on a body; a lamp that is failing flares and dies, and
// the moss with it. And the way up to the temple, which shows all of it with no word, can be walked by somebody who comes with empty hands.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class MossTests
{
    const int TS = World.TS;

    // A floor of slabs with moss grown to its most all over it, and the player in the middle.
    static GameSession Carpet(int wide = 24, int high = 16)
    {
        World world = new TextMap([.. Enumerable.Repeat(new string(',', wide), high)]).ToWorld();
        for (int y = 0; y < high; y++)
            for (int x = 0; x < wide; x++)
            {
                world.SetTile(TileLayer.Ground, x, y, Tiles.TempleFloor);
                world.SetTile(TileLayer.Floor, x, y, Tiles.MossCarpet, Moss.State(Moss.Most, Moss.Most));
            }
        var s = new GameSession(world, new Mulberry32(1), 4.5 * TS, 8.5 * TS);
        s.Spawning.Quiet = true;
        return s;
    }

    static void For(GameSession s, double seconds)
    {
        for (int i = 0; i < seconds * 60; i++) s.Step();
    }

    static int LevelAt(GameSession s, int x, int y) => s.World.GetTile(TileLayer.Floor, x, y) == Tiles.MossCarpet ? Moss.Now(s.World.GetState(TileLayer.Floor, x, y)) : -1;

    [Test]
    public static void MossDrawsBackFromFireAndGrowsAgain()
    {
        GameSession s = Carpet();
        s.World.SetTile(TileLayer.Object, 12, 8, Tiles.Torch);
        For(s, 1);
        foreach ((int dx, int dy) in new[] { (0, 0), (2, 0), (-2, 1), (0, -2), (1, 2) }) Check.Equal(0, LevelAt(s, 12 + dx, 8 + dy), $"A second after a torch is set down no moss is left {dx} and {dy} tiles from it.");
        Check.That(LevelAt(s, 15, 8) is > 0 and < Moss.Most, "Three tiles from it a little is left.");
        Check.Equal(Moss.Most, LevelAt(s, 17, 8), "And five tiles from it as much as ever.");
        s.World.SetTile(TileLayer.Object, 12, 8, Tiles.None);
        For(s, 1);
        Check.That(LevelAt(s, 12, 8) is >= 0 and < 3, "With the torch taken away it creeps in, slower than it went.");
        For(s, 6);
        Check.Equal(Moss.Most, LevelAt(s, 12, 8), "And is as it was some seconds later.");
    }

    [Test]
    public static void OnlyFireDrivesMossBack()
    {
        foreach ((ushort light, bool fire) in new[] { (Tiles.TempleLamp, false), (Tiles.Glowcap, false), (Tiles.DeadLamp, false), (Tiles.FireLamp, true), (Tiles.Torch, true) })
        {
            GameSession s = Carpet();
            s.World.SetTile(TileLayer.Object, 12, 8, light);
            For(s, 1);
            Check.Equal(fire ? 0 : Moss.Most, LevelAt(s, 13, 8), $"Beside a '{Tiles.Of(light).Name}' moss {(fire ? "is gone" : "stays")}.");
        }
    }

    [Test]
    public static void AThicketOpensForFireAndClosesAgainButOnNobody()
    {
        GameSession s = Carpet();
        s.World.SetTile(TileLayer.Object, 12, 8, Tiles.MossThicket);
        For(s, 0.5);
        Check.That(Body.Blocked(s.World, 12, 8), "Moss heaped in a way stops feet.");
        Check.Equal(Strike.TooWeak, s.Digging.Strike(12, 8, 140), "No pick clears it.");
        s.World.SetTile(TileLayer.Object, 12, 10, Tiles.Torch);
        For(s, 1);
        Check.That(!Body.Blocked(s.World, 12, 8), "A torch two tiles off opens it.");
        Check.Equal(Tiles.MossThicketLow, s.World.GetTile(TileLayer.Object, 12, 8), "It is low then, and still there.");
        s.Player.StandAt(12.5 * TS, 8.5 * TS);
        s.World.SetTile(TileLayer.Object, 12, 10, Tiles.None);
        For(s, 10);
        Check.That(!Body.Blocked(s.World, 12, 8), "It never closes on somebody who stands in it.");
        s.Player.StandAt(9.5 * TS, 8.5 * TS);
        For(s, 1);
        Check.That(Body.Blocked(s.World, 12, 8), "Once they have gone it closes.");
    }

    [Test]
    public static void AFailingLampTakesTheMossWithIt()
    {
        GameSession s = Carpet();
        s.World.SetTile(TileLayer.Object, 12, 8, Tiles.FailingLamp);
        int least = Moss.Most, most = 0, flares = 0;
        bool burnt = true;
        for (int i = 0; i < 60 * 30; i++)
        {
            s.Step();
            bool burns = s.World.GetTile(TileLayer.Object, 12, 8) == Tiles.FailingLamp;
            if (burns && !burnt) flares++;
            burnt = burns;
            if (i < 60 * 10) continue;
            (least, most) = (Math.Min(least, LevelAt(s, 14, 8)), Math.Max(most, LevelAt(s, 14, 8)));
        }
        Check.That(flares is >= 2 and <= 4, $"In half a minute it flares up some times ({flares}).");
        Check.That(least == 0 && most == Moss.Most, $"Each time the moss beside it goes, and each time it comes all the way back ({least} to {most}).");
    }

    [Test]
    public static void MossIsClearedByHandAndStaysGone()
    {
        GameSession s = Carpet();
        s.Player.StandAt(12.5 * TS, 8.5 * TS);
        for (int i = 0; i < 40; i++)
        {
            s.Input = new PlayerInput { AimX = 13.5 * TS, AimY = 8.5 * TS, UseHeld = i is > 2 and < 30, UsePressed = i == 3 };
            s.Step();
        }
        Check.Equal(Tiles.None, s.World.GetTile(TileLayer.Floor, 13, 8), "A press on moss clears a tile of it.");
        For(s, 10);
        Check.Equal(Tiles.None, s.World.GetTile(TileLayer.Floor, 13, 8), "It does not come back.");
        Check.Equal(Moss.Most, LevelAt(s, 14, 8), "The rest of it is as it was.");
    }

    [Test]
    public static void TheWayUpShowsWhatFireDoes()
    {
        (World world, Laid laid) = TempleTests.Alone();
        (int tx, int ty) = laid.Find(Tiles.Torch) ?? throw new CheckFailedException("A torch burns on the way up.");
        int bare = 0, deep = 0;
        for (int y = ty - 5; y <= ty + 5; y++)
            for (int x = tx - 7; x <= tx + 7; x++)
            {
                if (world.GetTile(TileLayer.Floor, x, y) != Tiles.MossCarpet) continue;
                int far2 = (x - tx) * (x - tx) + (y - ty) * (y - ty), now = Moss.Now(world.GetState(TileLayer.Floor, x, y));
                if (far2 <= 5) { bare++; Check.Equal(0, now, $"As it is first seen no moss lies by the torch, at ({x}, {y})."); }
                if (far2 >= 16 && now >= 5) deep++;
            }
        Check.That(bare >= 15 && deep >= 15, $"There is a ring of bare stone about it ({bare} tiles), and deep moss about that ({deep}).");
        Check.That(laid.Find(Tiles.FailingLamp) != null && laid.Find(Tiles.DeadLamp) != null && laid.Find(Tiles.PotOfTorches) != null, "Past it are a failing lamp, and a dead one with torches by it.");

        // Nobody gets to the temple from below but through the moss, and with a torch before it they do.
        var s = new GameSession(world, new Mulberry32(1), 24.5 * TS, 53.5 * TS);
        s.Spawning.Quiet = true;
        s.Player.StandAt(20.5 * TS, 40.5 * TS);
        For(s, 1);
        Check.That(Hands.WayTo(world, (24, 53), (x, y) => (x, y) == (20, 25)) == null, "The way is shut by moss.");
        world.SetTile(TileLayer.Object, 19, 38, Tiles.Torch);
        For(s, 1.5);
        Check.That(Hands.WayTo(world, (24, 53), (x, y) => (x, y) == (20, 25)) != null, "A torch before it opens the way.");
    }

    [Test]
    public static void MossIsPaintedTheSameWhereverItIsSeenFrom()
    {
        // A carpet whose depth differs from tile to tile: each tile's picture joins its neighbours', whichever is painted first.
        World world = Carpet().World;
        for (int y = 0; y < 16; y++)
            for (int x = 0; x < 24; x++) world.SetTile(TileLayer.Floor, x, y, Tiles.MossCarpet, Moss.State(Hash.Below(x >> 1, y >> 1, 5, 7), 6));
        var art = new ArtLibrary();
        PixelCanvas whole = Overview.Paint(world, art, 0, 0, 24, 16), part = Overview.Paint(world, art, 7, 5, 9, 7);
        for (int y = 0; y < 6 * TS; y++)
            for (int x = 0; x < 9 * TS; x++)
                Check.Equal(whole.GetPacked(7 * TS + x, 5 * TS + y + Look.TopRise), part.GetPacked(x, y + Look.TopRise), $"The pixel ({x}, {y}) of a part is the whole's.");
        Repo.SaveShot("temple/moss.png", whole);
    }
}
