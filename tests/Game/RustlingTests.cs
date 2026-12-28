// Plants that give way to whoever walks through them, and the wind (decision 0192; Life/Rustling.cs, Rendering/Breeze.cs, Art/Pliant.cs). The owner, 28 December 2026: "give all shrubs etc. a nice shake when player walks through ... Also trees and
// flowers need to move just a little bit in the wind". Pictures of a walk through a row of them are in build/shots/plants/row/.

using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Life;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class RustlingTests
{
    const int TS = World.TS;

    // A broad meadow under the sky, so many tiles of it, and what is to stand in it.
    static World Meadow(int across, int down, params (int X, int Y, ushort Kind)[] things)
    {
        World world = new TextMap([.. Enumerable.Repeat(new string('^', across), down)]).ToWorld();
        foreach ((int x, int y, ushort kind) in things) world.SetTile(TileLayer.Object, x, y, kind);
        return world;
    }

    [Test]
    public static void GrassIsPushedTheWayOneGoesSwingsBackAndComesToRest()
    {
        World world = Meadow(30, 9, (8, 4, Tiles.TallGrass), (12, 4, Tiles.Fern), (16, 4, Tiles.Flowers), (20, 4, Tiles.Boulder), (8, 7, Tiles.TallGrass));
        var play = new Play(world, (5, 4));
        var h = new Hands(play.Session);
        h.Session.Spawning.Quiet = true;
        h.RestPointer().For(0.5);
        Rustling plants = h.Playing.Rustling;
        Check.Equal(0, plants.Moving, "Nothing moves before anybody walks.");
        float most = 0, least = 0;
        int heard = 0;
        h.AfterFrame = _ =>
        {
            most = Math.Max(most, plants.BendOf(8, 4));
            least = Math.Min(least, plants.BendOf(8, 4));
            heard += plants.Rustled.Count;
            Check.Equal(0f, plants.BendOf(8, 7), "Grass nobody walks through stands as it was.");
        };
        h.LeftStick(1, 0).For(3.2).LeftStick(0, 0);
        Check.That(most is > 3 and < 9, $"Going east through it one pushes grass some pixels to the east ({most:0.0}).");
        Check.That(least < -1.5, $"And once one is past it swings back over to the west ({least:0.0}).");
        Check.That(heard is >= 3 and <= 6, $"Each of the three one went through was heard as one came to it, and the boulder was not ({heard}).");
        Check.Equal(0f, plants.BendOf(20, 4), "A boulder does not give way.");
        h.For(3);
        h.AfterFrame = null;
        Check.Equal(0, plants.Moving, "In three seconds all of it is at rest again, and nothing is kept of it.");
        // Up the screen it goes to the side one is not on.
        h.Player.StandAt(8.75 * TS, 6.5 * TS);
        h.For(2);
        float west = 0;
        h.AfterFrame = _ => west = Math.Min(west, plants.BendOf(8, 4));
        h.LeftStick(0, -1).For(0.8).LeftStick(0, 0);
        Check.That(west < -2, $"Walking up past its east side one pushes it to the west ({west:0.0}).");
        h.AfterFrame = null;
    }

    [Test]
    public static void WhatAPickStrikesShakes()
    {
        World world = Meadow(16, 12, (8, 6, Tiles.LeafTree));
        var play = new Play(world, (7, 6));
        var h = new Hands(play.Session);
        h.Session.Spawning.Quiet = true;
        h.Player.Bag.Put(0, new ItemStack(Items.StonePick, 1));
        h.Hold(Items.StonePick).PointAtTile(8, 6).For(0.5);
        float most = 0;
        h.AfterFrame = _ => most = Math.Max(most, h.Playing.Rustling.BendOf(8, 6));
        h.Button().For(0.3).Button(false);
        Check.That(most > 2, $"A tree struck from the west leans to the east ({most:0.0}).");
        h.For(2.5);
        h.AfterFrame = null;
        Check.Equal(0, h.Playing.Rustling.Moving, "And stands still again.");
    }

    [Test]
    public static void TheWindIsLightComesInGustsAndNeverUnderRock()
    {
        Check.Equal(0f, Breeze.Over(Tiles.StoneGround), "There is no wind over a cave's floor,");
        Check.Equal(0f, Breeze.Over(Tiles.Loam), "nor over loam under rock,");
        Check.Equal(1f, Breeze.Over(Tiles.SkyGrass), "and all of it over a meadow.");
        Check.That(Breeze.Over(Tiles.ShoreSand) > 1 && Breeze.Over(Tiles.SilverGrass) is > 0 and < 1, "By the sea there is more, and in the silver meadow less.");
        double sum = 0, least = 1, most = 0, step = 0;
        int calm = 0, fresh = 0, n = 0;
        for (int x = 0; x < 40; x += 3)
            for (int y = 0; y < 24; y += 3)
                for (double clock = 7200; clock < 7260; clock += 0.05) // (after two hours of play)
                {
                    float now = Breeze.At(x, y, clock);
                    step = Math.Max(step, Math.Abs(Breeze.At(x, y, clock + 1 / 60.0) - now));
                    (sum, least, most, n) = (sum + now, Math.Min(least, now), Math.Max(most, now), n + 1);
                    if (now < 0.35) calm++;
                    if (now > 0.7) fresh++;
                }
        Console.WriteLine($"    the wind over a meadow, a minute: {least:0.00} to {most:0.00} of a fresh one, {sum / n:0.00} on the mean; calm {100.0 * calm / n:0} % of the time, fresh {100.0 * fresh / n:0} %; at most {step:0.000} in a frame");
        Check.That(most <= 1.1 && least >= -0.2, $"It is never more than a fresh wind, and hardly ever blows back ({least:0.00} to {most:0.00}).");
        Check.That(calm > n * 0.35 && fresh > n * 0.03 && fresh < n * 0.3, $"Mostly it is calm, and now and then a gust goes over ({100.0 * calm / n:0} % and {100.0 * fresh / n:0} % of the time).");
        Check.That(step < 0.06, $"Nothing starts: from one frame to the next it changes by a little ({step:0.000}).");
        // A tree's crown goes aside by two pixels at the most, and grass by three.
        var art = new ArtLibrary();
        foreach ((ushort kind, int pixels) in new[] { (Tiles.LeafTree, 2), (Tiles.Birch, 2), (Tiles.Flowers, 2), (Tiles.TallGrass, 3), (Tiles.Bush, 2) })
        {
            Pliant ply = art.Object(kind, 0).Ply!;
            Check.That(Math.Abs(ply.Aside(0, (float)most * ply.Wind)) <= pixels, $"The wind moves the top of {Tiles.Of(kind).Name} by {pixels} pixels at the most.");
            Check.Equal(0, ply.Aside(art.Object(kind, 0).OriginY - 1, 8), $"And the foot of {Tiles.Of(kind).Name} stays where it is, however hard it is pushed.");
        }
    }

    // Each row goes aside whole, by whole pixels, so a bent plant is the plant itself: no pixel is lost, none is new, and what it stands on is as it was.
    [GpuTest]
    public static void ABentPlantIsThePlantItself(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        World world = Meadow(12, 7, (3, 4, Tiles.TallGrass), (6, 4, Tiles.Flowers), (9, 4, Tiles.Fern));
        var session = new Play(world, (0, 0)).Session;
        PixelCanvas Seen(double clock, float wind)
        {
            using var canvas = new GpuCanvas(renderer, 12 * TS, 7 * TS, depth: true);
            using var drawn = new WorldRenderer(world, renderer, art) { Lit = false, Wind = wind };
            renderer.Begin(canvas);
            drawn.Draw(new View(12 * TS, 7 * TS, 1, 0, 0), clock, []);
            renderer.End();
            return canvas.Read();
        }
        PixelCanvas still = Seen(0, 0);
        Check.That(Same(still, Seen(3.7, 0)), "With no wind nothing moves.");
        int moved = 0;
        for (double clock = 0; clock < 12; clock += 0.5)
        {
            PixelCanvas windy = Seen(clock, 1);
            if (Same(still, windy)) continue;
            moved++;
            for (int k = 0; k < 3; k++)
            {
                int x = 3 + 3 * k, y = 4;
                Picture picture = art.Object(world.GetTile(TileLayer.Object, x, y), ObjectArt.PictureAt(world.GetTile(TileLayer.Object, x, y), x, y, 0));
                for (int row = 0; row < picture.OriginY; row++)
                {
                    int at = (y + 1) * TS - picture.OriginY + row, own = 0;
                    if (at < 0) continue;
                    // Somewhere within three pixels to a side the whole row is there as it is painted.
                    bool there = false;
                    for (int aside = -3; aside <= 3 && !there; aside++)
                    {
                        there = true;
                        for (int u = 0; u < picture.Width && there; u++)
                        {
                            Rgba c = picture.Colour.GetPixel(u, row);
                            if (c.A < 255) continue;
                            own++;
                            there = windy.GetPacked((int)((x + 0.5) * TS) - picture.OriginX + u + aside, at) == c.Packed;
                        }
                    }
                    Check.That(there || own == 0, $"The row {row} of {Tiles.Of(world.GetTile(TileLayer.Object, x, y)).Name} is there whole at {clock:0.0} s.");
                }
            }
        }
        Check.That(moved > 6, $"The wind moved them in {moved} of 24 moments.");

        static bool Same(PixelCanvas a, PixelCanvas b) => a.Pixels.SequenceEqual(b.Pixels);
    }

    [GpuTest]
    public static void ThroughARowOfPlants(Renderer2D renderer)
    {
        ushort[] kinds = [Tiles.TallGrass, Tiles.Fern, Tiles.Flowers, Tiles.WhiteFlowers, Tiles.SeedGrass, Tiles.Reeds, Tiles.Foxtails, Tiles.PinkFlowers, Tiles.Mushrooms, Tiles.Glowcap];
        World world = Meadow(40, 16, [.. kinds.Select((kind, k) => (8 + 2 * k, 8, kind)), (12, 5, Tiles.LeafTree), (20, 5, Tiles.Birch), (15, 9, Tiles.Bush), (21, 9, Tiles.Bush)]);
        var h = new Hands(new Play(world, (6, 8)).Session, wide: 960, high: 540);
        h.Session.Spawning.Quiet = true;
        h.RestPointer().For(6);
        using var window = new WindowShots(renderer, new ArtLibrary(), h, Repo.PathOf("build", "shots", "plants", "row"));
        int n = 0, bent = 0;
        h.AfterFrame = _ =>
        {
            if (n % 6 == 0) window.Save($"{n / 6:000}", false);
            bent = Math.Max(bent, h.Playing.Rustling.Moving);
            n++;
        };
        h.LeftStick(1, 0).For(5.2).LeftStick(0, 0).For(1.2);
        h.AfterFrame = null;
        Check.That(bent >= 2, $"More than one plant moves at a time behind whoever walks through a row of them ({bent}).");
    }
}
