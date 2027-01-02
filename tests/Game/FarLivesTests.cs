// What is alive in the far lands (milestone 30): penguins that go their own ways about a pond and slip on its ice once in a while, and only there; snow that falls wherever Whitefell lies, and a field of caps that answers whoever walks in it, far from the middle of the world as near it.

using System.Text.Json;
using Engine;
using Engine.Platform;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Saves;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;
using Tests.Support;

namespace Tests.Game;

public static class FarLivesTests
{
    const int TS = World.TS;

    // A room of snow with a pond of ice in it, and some penguins on that; the player stands off in a corner.
    static (Play Play, List<Mob> Birds) Pond(bool ice, int birds = 8, int luck = 1)
    {
        string wall = new('#', 44), row = "#" + new string('.', 42) + "#";
        var rows = new List<string> { wall, "#@" + row[2..] };
        for (int k = 0; k < 27; k++) rows.Add(row);
        rows.Add(wall);
        var play = new Play(new TextMap([.. rows]), luck);
        for (int y = 1; y < 29; y++)
            for (int x = 1; x < 43; x++) play.World.SetTile(TileLayer.Ground, x, y, ice && x is > 8 and < 38 && y is > 7 and < 24 ? Tiles.PondIce : Tiles.Snow);
        var all = new List<Mob>();
        for (int k = 0; k < birds; k++) all.Add(play.Session.Mobs.Spawn(Creatures.Penguin, (14 + 5 * (k % 4)) * TS, (12 + 5 * (k / 4)) * TS));
        return (play, all);
    }

    [Test]
    public static void PenguinsSlipOnIceNowAndThenAndNowhereElse()
    {
        foreach (bool ice in new[] { true, false })
        {
            (Play play, List<Mob> birds) = Pond(ice);
            int slips = 0, looked = 0;
            var was = new double[birds.Count];
            double longest = 0;
            var from = new (double X, double Y)[birds.Count];
            for (int tick = 0; tick < 60 * 600; tick++)
            {
                play.Session.Step();
                for (int k = 0; k < birds.Count; k++)
                {
                    Mob bird = birds[k];
                    if (bird.Slipping > 0)
                    {
                        Check.That(Slip.Smooth(play.World, bird.Body.X, bird.Body.Y), "One that has slipped lies on ice all the while.");
                        if (was[k] <= 0)
                        {
                            slips++;
                            from[k] = (bird.Body.X, bird.Body.Y);
                            if (birds.Any(o => o != bird && o.Held > 1)) looked++;
                        }
                        longest = Math.Max(longest, Math.Sqrt((bird.Body.X - from[k].X) * (bird.Body.X - from[k].X) + (bird.Body.Y - from[k].Y) * (bird.Body.Y - from[k].Y)) / TS);
                    }
                    was[k] = bird.Slipping;
                }
            }
            Console.WriteLine($"    {(ice ? "on ice" : "on snow")}: {slips} slips of {birds.Count} penguins in 10 minutes, {looked} of them seen by another, the longest slide {longest:0.0} tiles");
            if (!ice) Check.Equal(0, slips, "Nobody slips on snow.");
            else
            {
                Check.That(slips is >= 4 and <= 60, $"Of eight penguins on ice one slips now and then, and not all the time: {slips} times in ten minutes.");
                Check.That(looked * 2 >= slips, $"The others see it, more often than not: {looked} of {slips}.");
                Check.That(longest is > 1.5 and < 6, $"It slides a good way, and not over the whole pond: {longest:0.0} tiles.");
            }
        }
    }

    [Test]
    public static void PenguinsGoTheirOwnWaysAndStayTogether()
    {
        (Play play, List<Mob> birds) = Pond(ice: true, birds: 5);
        double widest = 0;
        int rows = 0, seen = 0, alone = 0;
        for (int tick = 0; tick < 60 * 300; tick++)
        {
            play.Session.Step();
            if (tick % 60 != 0) continue;
            seen++;
            // How far the one that is most by itself is from the next of them. (Two that go off together are in company.)
            double off = birds.Max(b => birds.Where(o => o != b).Min(o => Math.Sqrt((b.Body.X - o.Body.X) * (b.Body.X - o.Body.X) + (b.Body.Y - o.Body.Y) * (b.Body.Y - o.Body.Y)))) / TS;
            widest = Math.Max(widest, off);
            if (off > 6) alone++;
            // In a row all of them that go would go one way.
            (double X, double Y)[] ways = [.. birds.Select(b => (b.Body.VX, b.Body.VY)).Where(v => v.VX * v.VX + v.VY * v.VY > 16).Select(v => (v.VX / Math.Sqrt(v.VX * v.VX + v.VY * v.VY), v.VY / Math.Sqrt(v.VX * v.VX + v.VY * v.VY)))];
            if (ways.Length >= 3 && Math.Sqrt(ways.Average(w => w.X) * ways.Average(w => w.X) + ways.Average(w => w.Y) * ways.Average(w => w.Y)) > 0.9) rows++;
        }
        Console.WriteLine($"    the one most by itself is {widest:0.0} tiles from the next at the most, and more than 6 in {alone} of {seen} seconds; all going one way in {rows}");
        Check.That(widest < 12 && alone * 10 < seen, $"None of them stays by itself: {widest:0.0} tiles from the next at the most, and more than 6 in {alone} of {seen} seconds.");
        Check.That(rows * 20 < seen, $"They do not go in a row (the owner, 1 January 2027): all one way in {rows} of {seen} seconds.");
    }

    // (The quiet isles are quiet: three there, and none of them often.)
    [Test]
    public static void EveryFarLandHasManyWhoFight()
    {
        foreach ((string land, int least) in new[] { ("whitefell", 6), ("reedmere", 9), ("underglow", 7), ("isle-of-fire", 9), ("isle-of-ruins", 11), ("palm-isle", 6), ("quiet-isle", 3) })
        {
            string[] there = [.. Spawns.All.Where(r => r.Biome == land).Select(r => r.Creature).Distinct().Where(c => !Creatures.All.First(k => k.Name == c).Critter)];
            Check.That(there.Length >= least, $"in {land} there are at least {least} sorts of those who fight, and there are {there.Length}: {string.Join(", ", there)}");
        }
    }

    [Test]
    public static void OneThatHasSlippedIsSavedAsItLies()
    {
        (Play play, List<Mob> birds) = Pond(ice: true);
        play.StepUntil(() => birds.Any(b => b.Slipping is > 1 and < 3), 60 * 400);
        Mob bird = birds.First(b => b.Slipping is > 1 and < 3);
        using var memory = new MemoryStream();
        using (var w = new Utf8JsonWriter(memory)) ThingsJson.WriteMob(w, bird);
        var notes = new JsonNotes();
        Mob read = ThingsJson.ReadMob(JsonFields.Parse(memory.ToArray(), notes, "mob"), () => bird.Id)!;
        Check.That(bird.Slipping == read.Slipping, $"It lies there for as long as it would have: {read.Slipping:0.00} s, not {bird.Slipping:0.00}.");
        Check.Equal(Hashing.Mob(0, bird), Hashing.Mob(0, read), "And all of it is as it was.");
    }

    [Test]
    public static void SnowFallsAndCapsAnswerFarFromHome()
    {
        var h = new Hands(NewGame.Start(1));
        h.Say("/go whitefell").For(1.5);
        Check.That(Tiles.IsWhitefell(h.World.GetTile(TileLayer.Ground, Num.FloorToInt(h.Player.Body.X / TS), Num.FloorToInt(h.Player.Body.Y / TS))), "One is in Whitefell.");
        Check.That(Math.Abs(h.Player.Body.X) + Math.Abs(h.Player.Body.Y) > 200 * TS, "Which lies far from the middle of the world.");
        Check.That(h.Playing.Scene.Temple.Lights.Count > 60, $"Snow falls there: {h.Playing.Scene.Temple.Lights.Count} flakes.");
        h.Say("/go underglow").For(1.5);
        Check.That(h.Playing.Scene.Temple.Lights.Count > 40, $"Spores rise in the Underglow: {h.Playing.Scene.Temple.Lights.Count}.");
        // A step on the threads sends a ring of light out through them, brightest where it began and soon gone.
        int most = 0;
        for (int k = 0; k < 90; k++)
        {
            h.Down((k / 30) switch { 0 => Keys.D, 1 => Keys.S, _ => Keys.A });
            h.Frame();
            h.Up(Keys.D, Keys.S, Keys.A);
            most = Math.Max(most, h.Playing.Scene.Temple.Rings.Count);
        }
        Check.That(most > 0, "Each step there sends a ring of light out.");
        h.For(2);
        Check.Equal(0, h.Playing.Scene.Temple.Rings.Count, "And it is gone two seconds later.");
    }

    [Test]
    public static void ARingOfLightGoesOutFromWhereItBegan()
    {
        var view = new TempleView();
        Check.That(view.Answer(0, 0) == 0, "With none there is no light more.");
        view.Rings.Add(new TempleView.Ring(0, 0, 0.5, 1));
        double at = TempleView.AnswersGo * 0.5;
        Check.That(view.Answer(at, 0) > 0.3, $"Half a second on it is {at:0} pixels out: {view.Answer(at, 0):0.00}.");
        Check.That(view.Answer(2.6 * at, 0) < 0.05, "It has not come farther yet.");
        Check.That(view.Answer(at, 0) > view.Answer(at * 0.55, 0) * 1.2, "And it is a ring: nearer in there is less.");
    }
}
