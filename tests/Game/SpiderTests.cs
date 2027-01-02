// The spiders, the hare with antlers and the small cloud (decisions 0268 and 0269): each does what its card said of it, and what they leave does what is said of that. How they look is SpiderFilmTests'.

using Engine;
using Engine.Platform;
using Engine.Testing;
using Game.Content;
using Game.Saves;
using Game.Sim;
using Game.Worlds;
using Tests.Support;

namespace Tests.Game;

public static class SpiderTests
{
    const int TS = World.TS;

    static (Play Play, GameSession S) Broad(int seed = 1)
    {
        Play play = MannerTests.Broad(seed);
        play.Session.Spawning.Quiet = true;
        return (play, play.Session);
    }

    static Mob Near(Play play, ushort kind, double x, double y = 0) => play.Session.Mobs.Spawn(kind, play.Player.Body.X + x * TS, play.Player.Body.Y + y * TS);
    static double Far(Play play, Mob mob) => Math.Sqrt(Math.Pow(mob.Body.X - play.Player.Body.X, 2) + Math.Pow(mob.Body.Y - play.Player.Body.Y, 2)) / TS;

    static void Runs(Play play, double seconds, Action? each = null)
    {
        for (int k = 0; k < seconds * 60; k++)
        {
            play.Player.Health = play.Player.MaxHealth;
            each?.Invoke();
            play.Session.Step();
        }
    }

    [Test]
    public static void ACaveSpiderComesDownAndGoesUpAgainWhenItIsHurt()
    {
        (Play play, GameSession s) = Broad();
        Mob spider = Near(play, Creatures.CaveSpider, 6);
        Runs(play, 1);
        Check.That(spider.State == MobState.Idle && spider.Airborne, "It waits under the roof.");
        Check.That(!s.Fighting.Land(spider, new Hit(30, 0, 0, play.Player)) && spider.Health == spider.MaxHealth, "Nobody reaches it there.");
        play.Player.StandAt(spider.Body.X - 2 * TS, spider.Body.Y);
        Check.That(play.StepUntil(() => spider.State == MobState.Chase && spider.Held <= 0 && !spider.Airborne, 1), "With somebody under it it is down in half a second.");
        int bites = 0, ran = 0, stood = 0;
        s.Fighting.Landed += h => { if (h.Target is Player) bites++; };
        Runs(play, 8, () =>
        {
            if (spider.State != MobState.Chase) return;
            if (Math.Abs(spider.Body.X - spider.PreviousX) + Math.Abs(spider.Body.Y - spider.PreviousY) > 0.5) ran++; else stood++;
        });
        Check.That(bites >= 2, $"It bites ({bites} times in eight seconds).");
        Check.That(ran > 60 && stood > 60, $"It runs, and stops dead, and runs ({ran} ticks and {stood}).");
        // Hurt, it is up its thread, and comes down before them.
        spider.SafeFor = 0;
        spider.Health = spider.MaxHealth * 0.5;
        Check.That(play.StepUntil(() => { play.Player.Health = play.Player.MaxHealth; return spider.State == MobState.Climbs; }, 4), "Hurt, it goes up.");
        bool out_ = false;
        Check.That(play.StepUntil(() => { play.Player.Health = play.Player.MaxHealth; out_ |= spider.StateTime > Climb.Up && spider.Airborne && !s.Fighting.Land(spider, new Hit(5, 0, 0, play.Player)); return spider.State == MobState.Chase; }, Climb.Whole + 0.5) && out_, "Up there nobody reaches it.");
        Check.That(Far(play, spider) < 2.8, $"And it comes down right before them ({Far(play, spider):0.0} tiles).");
        int times = 1;
        bool was = false;
        Runs(play, 20, () => { bool now = spider.State == MobState.Climbs; if (now && !was) times++; was = now; });
        Check.That(times is >= 2 and <= 4, $"It does so again only after a while ({times} times in all).");
    }

    [Test]
    public static void AWeaverPullsInWhomeverHerThreadMeets()
    {
        (Play play, GameSession s) = Broad(4);
        Mob weaver = Near(play, Creatures.WhiteWeaver, 5);
        int pulled = 0, bitten = 0, webs = 0;
        double from = 0;
        bool was = false;
        var near = new List<double>();
        s.Fighting.Landed += h => { if (h.Target is Player && h.Harm > 10) bitten++; };
        (double X, double Y) home = (play.Player.Body.X, play.Player.Body.Y);
        Runs(play, 45, () =>
        {
            bool now = play.Player.Going.Kind == GoingKind.Drawn;
            if (now && !was) (pulled, from) = (pulled + 1, Far(play, weaver));
            if (!now && was) near.Add(from - Far(play, weaver));
            was = now;
            webs = Math.Max(webs, s.Clouds.All.Count(c => c.Kind.Name == "web"));
            if (!now && Far(play, weaver) < 1.4 && weaver.State == MobState.Chase && weaver.Rest > 0.3) play.Player.StandAt(home.X, home.Y);
        });
        Check.That(pulled >= 3, $"Her thread has whoever stands there ({pulled} times).");
        Check.That(near.Count > 0 && near.Average() > 1, $"And brings them in to her, {near.DefaultIfEmpty(0).Average():0.0} tiles at a time.");
        Check.That(bitten >= 3, $"Where she bites them ({bitten} times).");
        Check.That(webs >= 1, "And she leaves webs on the ground.");
        // In one of them somebody goes slowly, and is not hurt by it.
        s.Mobs.LetGo(weaver);
        Runs(play, 16);
        play.Player.StandAt(home.X, home.Y);
        s.Clouds.Begins(CloudKinds.Named("web")!, home.X, home.Y + 6, Near(play, Creatures.WhiteWeaver, 20));
        double had = play.Player.Health;
        Runs(play, 1);
        Check.That(play.Player.Ails(Ailment.Slowed) && play.Player.Health == had, "A web holds one up, and that is all.");
    }

    [Test]
    public static void ASkaterComesAcrossTheWater()
    {
        (Play play, GameSession s) = Broad(2);
        int px = Num.FloorToInt(play.Player.Body.X / TS), py = Num.FloorToInt(play.Player.Body.Y / TS);
        for (int y = -6; y <= 6; y++)
            for (int x = 2; x <= 9; x++) s.World.SetTile(TileLayer.Ground, px + x, py + y, Tiles.Named("pool-water")!.Id);
        Mob skater = Near(play, Creatures.Skater, 6);
        int over = 0, hits = 0, slides = 0;
        bool ran = false;
        s.Fighting.Landed += h => { if (h.Target is Player) hits++; };
        Runs(play, 20, () =>
        {
            if (Tiles.IsEdge[s.World.GetTile(TileLayer.Ground, Num.FloorToInt(skater.Body.X / TS), Num.FloorToInt(skater.Body.Y / TS))]) over++;
            bool now = Charge.Running(skater);
            if (now && !ran) slides++;
            ran = now;
            play.Player.StandAt((px + 0.5) * TS, (py + 0.5) * TS);
        });
        Check.That(over > 300, $"It is out on the water for a good part of it ({over / 60.0:0} of twenty seconds).");
        Check.That(slides >= 5 && hits >= 3, $"And comes across it ({slides} times, {hits} met).");
    }

    [Test]
    public static void APetalSpiderIsAFlowerUntilSomebodyIsBesideIt()
    {
        foreach (ushort kind in new[] { Creatures.PetalSpider, Creatures.PetalSpiderGold, Creatures.PetalSpiderWhite, Creatures.PetalSpiderViolet })
        {
            (Play play, GameSession s) = Broad();
            Mob petal = Near(play, kind, 4);
            Runs(play, 3);
            Check.That(petal.State == MobState.Idle, "From four tiles off it is a flower.");
            int bites = 0;
            s.Fighting.Landed += h => { if (h.Target is Player) bites++; };
            play.Player.StandAt(petal.Body.X - 1.5 * TS, petal.Body.Y);
            Runs(play, 6);
            Check.That(petal.State != MobState.Idle && bites >= 1 && play.Player.Ails(Ailment.Poisoned), $"Beside it one finds out ({bites} bites).");
            play.Player.StandAt(petal.Body.X - 12 * TS, petal.Body.Y);
            Check.That(play.StepUntil(() => petal.State == MobState.Idle, 4), "Left alone it sits down again.");
        }
    }

    [Test]
    public static void AWolpertingerZigzagsKicksAndGlidesOff()
    {
        (Play play, GameSession s) = Broad(7);
        Mob hare = Near(play, Creatures.Wolpertinger, 6);
        int kicks = 0, glides = 0, flat = 0, turns = 0;
        double farthest = 0, side = 0;
        MobState was = MobState.Idle;
        (double X, double Y) left = default;
        s.Fighting.Landed += h => { if (h.Target is Player) kicks++; };
        Runs(play, 40, () =>
        {
            if (hare.State == MobState.Glides && was != MobState.Glides) (glides, left) = (glides + 1, (hare.Body.X, hare.Body.Y));
            if (hare.State != MobState.Glides && was == MobState.Glides)
            {
                farthest = Math.Max(farthest, Math.Sqrt(Math.Pow(hare.Body.X - left.X, 2) + Math.Pow(hare.Body.Y - left.Y, 2)) / TS);
                if (hare.Dazed) flat++;
            }
            if (hare.State == MobState.Glides && hare.StateTime is > 0.1 and < 0.7) Check.That(!s.Fighting.Land(hare, new Hit(5, 0, 0, play.Player)), "In the air nobody reaches it.");
            was = hare.State;
            // (To which side of the way to them it goes, hop after hop.)
            if (hare.State == MobState.Chase && hare.HopFor > 0.1)
            {
                double dx = play.Player.Body.X - hare.Body.X, dy = play.Player.Body.Y - hare.Body.Y, now = dx * (hare.Body.Y - hare.PreviousY) - dy * (hare.Body.X - hare.PreviousX);
                if (now * side < 0) turns++;
                if (now != 0) side = now;
            }
        });
        Check.That(turns > 12, $"It goes this way and that ({turns} times).");
        Check.That(kicks >= 4 && glides >= 5, $"It kicks ({kicks}), and is off ({glides} times).");
        Check.That(farthest is > 2.5 and < 5 && flat >= glides - 1, $"Some way off ({farthest:0.0} tiles) it comes down flat, each time ({flat}).");
    }

    [Test]
    public static void ADrizzleRainsOnOneAndItsBoltFallsWhereOneWas()
    {
        (Play play, GameSession s) = Broad(5);
        int px = Num.FloorToInt(play.Player.Body.X / TS), py = Num.FloorToInt(play.Player.Body.Y / TS);
        foreach ((int x, int y) in new[] { (1, 0), (-1, 1) }) s.World.SetTile(TileLayer.Object, px + x, py + y, Tiles.Torch);
        Mob cloud = Near(play, Creatures.Drizzle, 4);
        s.Fires.Light(play.Player.Body.X, play.Player.Body.Y + 30);
        int hits = 0, bolts = 0;
        bool wet = false, was = false;
        s.Fighting.Landed += h => { if (h.Target is Player) hits++; };
        Runs(play, 22, () =>
        {
            wet |= s.World.GetTile(TileLayer.Object, px + 1, py) == Tiles.WetTorch && s.World.GetTile(TileLayer.Object, px - 1, py + 1) == Tiles.WetTorch;
            bool now = cloud.State == MobState.Attack;
            if (now && !was) bolts++;
            was = now;
        });
        Check.That(Far(play, cloud) < 2 && wet, "It stays over somebody, and puts out the torches about them.");
        Check.That(bolts >= 3 && hits >= bolts - 1, $"Whoever stands still has each of its bolts ({hits} of {bolts}).");
        // Whoever goes on as it gathers itself has none.
        hits = bolts = 0;
        int way = 1;
        Runs(play, 30, () =>
        {
            bool now = cloud.State == MobState.Attack;
            if (now && !was) (bolts, way) = (bolts + 1, play.Player.Body.X < (px + 0.5) * TS ? 1 : -1);
            was = now;
            play.Session.Input.MoveX = now ? way : 0;
        });
        Check.That(bolts >= 3 && hits == 0, $"Whoever walks on has none ({hits} of {bolts}).");
        s.Mobs.LetGo(cloud);
        play.Session.Input.MoveX = 0;
        Runs(play, 26);
        Check.That(s.World.GetTile(TileLayer.Object, px + 1, py) == Tiles.Torch, "And a torch is dry after a while, and burns.");
    }

    [Test]
    public static void WhatTheyLeaveIsGoodForSomething()
    {
        // A ball of silk: whoever it hits hardly gets anywhere.
        (Play play, GameSession s) = Broad(3);
        Mob goblin = Near(play, Creatures.Goblin, 4);
        play.Give(Items.SilkBall, 3).Hold(Items.SilkBall).AimAt(goblin.Body.X / TS, goblin.Body.Y / TS).Use();
        Check.That(play.StepUntil(() => { play.AimAt(goblin.Body.X / TS, goblin.Body.Y / TS); return goblin.BoundFor > 2; }, 2.5), "A ball of silk ties up whoever it hits.");
        // A bowstring: a bow is ready the sooner.
        double Ready(bool worn)
        {
            (Play p, GameSession q) = Broad(3);
            p.Give(Items.WoodBow).Give(Items.Arrow, 40).Hold(Items.WoodBow);
            if (worn) q.Player.Bag.Put(Bag.FirstGear + 3, new ItemStack(Items.SilkString, 1));
            int shots = 0;
            q.Input.UseHeld = true;
            (q.Input.AimX, q.Input.AimY) = (q.Player.Body.X + 60, q.Player.Body.Y);
            int was = 0;
            for (int k = 0; k < 1200; k++) { q.Step(); int now = q.Player.Bag.CountInSlots(Items.Arrow); if (k > 0 && now < was) shots++; was = now; }
            return shots;
        }
        double plain = Ready(false), strung = Ready(true);
        Check.That(strung > plain * 1.1, $"With a string of silk a bow shoots oftener ({plain} and {strung} times in twenty seconds).");
        // Gloves: a wand takes less.
        double Takes(bool worn)
        {
            (Play p, GameSession q) = Broad(3);
            p.Give(Items.HexersStaff).Hold(Items.HexersStaff);
            if (worn) q.Player.Bag.Put(Bag.FirstGear + 3, new ItemStack(Items.WeaversGloves, 1));
            p.Ticks(2);
            double had = q.Player.Glow;
            p.AimAt(q.Player.Body.X / TS + 5, q.Player.Body.Y / TS).Use();
            return had - q.Player.Glow;
        }
        Check.Near(Takes(false) * 0.75, Takes(true), 0.1, "And in a weaver's gloves one casts for three quarters of the Glow.");
    }

    [Test]
    public static void InASkatersBubbleOneWadesThroughDeepWaterAndBreathesNoSpores()
    {
        (Play play, GameSession s) = Broad(3);
        int px = Num.FloorToInt(play.Player.Body.X / TS), py = Num.FloorToInt(play.Player.Body.Y / TS);
        for (int y = -4; y <= 4; y++)
            for (int x = 2; x <= 6; x++) s.World.SetTile(TileLayer.Ground, px + x, py + y, Tiles.Named("pool-water")!.Id);
        play.Session.Input.MoveX = 1;
        Runs(play, 3);
        Check.That(play.Player.Body.X < (px + 2) * TS, "Without it still water stops one.");
        s.Player.Bag.Put(Bag.FirstGear + 3, new ItemStack(Items.AirBubble, 1));
        bool under = false;
        Runs(play, 4, () => under |= play.Player.Under);
        Check.That(under && play.Player.Body.X > (px + 7) * TS, "With it one walks through, on its bottom.");
        play.Session.Input.MoveX = 0;
        Mob stoolie = Near(play, Creatures.Stoolie, 20);
        s.Clouds.Begins(CloudKinds.Named("spores")!, play.Player.Body.X, play.Player.Body.Y, stoolie);
        double had = play.Player.Health;
        Runs(play, 1.5);
        Check.That(!play.Player.Ails(Ailment.Slowed) && play.Player.Health == had, "And spores do nothing to them.");
        // Taken off out there, it is as with any water that stops bearing one.
        play.Player.StandAt((px + 1.5) * TS, (py + 0.5) * TS);
        play.Session.Input.MoveX = 1;
        Runs(play, 1.6);
        play.Session.Input.MoveX = 0;
        Check.That(play.Player.Under, "They are in the middle of it.");
        s.Player.Bag.Put(Bag.FirstGear + 3, ItemStack.Empty);
        Runs(play, 2);
        Check.That(!play.Player.OnWater && !play.Player.Body.Overlaps(s.World, play.Player.Body.X, play.Player.Body.Y), "Taken off, one is carried back to dry ground.");
    }

    [Test]
    public static void RainOutOfABottleMakesThingsGrow()
    {
        (Play play, GameSession s) = Broad(3);
        int px = Num.FloorToInt(play.Player.Body.X / TS), py = Num.FloorToInt(play.Player.Body.Y / TS);
        s.World.SetTile(TileLayer.Object, px + 4, py, Tiles.Named("cut-grass")!.Id);
        s.World.SetTile(TileLayer.Object, px - 6, py, Tiles.Named("cut-grass")!.Id);
        s.World.SetTile(TileLayer.Object, px + 4, py + 1, Tiles.Torch);
        play.Give(Items.RainBottle, 2).Hold(Items.RainBottle).AimAt(px + 4.5, py + 0.5).Use().Ticks(4);
        play.Use(false);
        Check.That(play.StepUntil(() => s.Clouds.All.Any(c => c.Kind.Rains), 2), "It rains where the bottle broke.");
        Check.That(s.Rain.At((px + 4.5) * TS, (py + 0.5) * TS) && !s.Rain.At((px - 5.5) * TS, (py + 0.5) * TS), "There, and not elsewhere.");
        Runs(play, 29);
        Check.That(s.World.GetTile(TileLayer.Object, px + 4, py) == Tiles.Named("tall-grass")!.Id, "What was cut there has grown.");
        Check.That(s.World.GetTile(TileLayer.Object, px - 6, py) == Tiles.Named("cut-grass")!.Id, "What was cut elsewhere has not.");
    }

    [Test]
    public static void AnAntlerHitsHarderOnItsWayHomeAndALuckyFootBringsMore()
    {
        (Play play, GameSession s) = Broad(3);
        Mob post = Near(play, Creatures.Cactus, 4.5);
        post.MaxHealth = post.Health = 900;
        var harms = new List<double>();
        s.Fighting.Landed += h => { if (h.Target == post) harms.Add(h.Harm); };
        play.Give(Items.Antler).Hold(Items.Antler).AimAt(post.Body.X / TS, post.Body.Y / TS).Use().Ticks(4);
        play.Use(false);
        Runs(play, 3);
        Check.That(harms.Count == 2 && harms[1] > harms[0] * 1.6, $"It hits on its way out and on its way home ({string.Join(" and ", harms.Select(h => h.ToString("0")))}).");
        // (One in nine, and one in six with the foot.)
        Check.Equal(9, s.Spoils.Oftener(9), "Without it what is rare is as rare as it is.");
        s.Player.Bag.Put(Bag.FirstGear + 3, new ItemStack(Items.LuckyFoot, 1));
        Check.Equal(6, s.Spoils.Oftener(9), "With it, it comes half again as often.");
        Check.Equal(1, s.Spoils.Oftener(1), "And what always comes always comes.");
    }

    [Test]
    public static void WhatTheyAreAtIsSaved()
    {
        foreach ((ushort kind, MobState at) in new[] { (Creatures.CaveSpider, MobState.Climbs), (Creatures.WhiteWeaver, MobState.Attack), (Creatures.Skater, MobState.Attack), (Creatures.PetalSpider, MobState.Chase), (Creatures.Wolpertinger, MobState.Glides), (Creatures.Drizzle, MobState.Attack) })
        {
            using var temp = new TempFolder("spiders");
            var storage = new Storage(temp.Folder);
            OpenedWorld first = SavedGame.Begin(storage, 1, "w");
            GameSession s = first.Session;
            s.Spawning.Quiet = true;
            (int px, int py) = (Num.FloorToInt(s.Player.Body.X / TS), Num.FloorToInt(s.Player.Body.Y / TS));
            for (int x = -7; x <= 7; x++)
                for (int y = -5; y <= 5; y++)
                {
                    s.World.SetTile(TileLayer.Ground, px + x, py + y, Tiles.EarthGround);
                    s.World.SetTile(TileLayer.Object, px + x, py + y, Tiles.None);
                    s.World.SetTile(TileLayer.Wall, px + x, py + y, Tiles.None);
                }
            Mob mob = s.Mobs.Spawn(kind, s.Player.Body.X + 1.6 * TS, s.Player.Body.Y);
            if (kind == Creatures.CaveSpider) mob.Health *= 0.5;
            bool Busy() => s.Flight.All.Count > 0 || s.Digging.Count > 0 || s.Clouds.All.Count > 0 || s.Fires.All.Count > 0 || s.Feats.All.Count > 0;
            string it = $"The {Creatures.Of(kind).Name}";
            for (int k = 0; k < 60 * 60 && !(mob.State == at && mob.StateTime > 0.3 && !Busy()); k++) { s.Player.Health = s.Player.MaxHealth; s.Step(); }
            Check.That(mob.State == at && !Busy(), $"{it} is in the middle of it ({at}) as the world is saved.");
            first.Saving.SaveNow();
            ulong there = s.Hash();
            for (int k = 0; k < 400; k++) s.Step();
            ulong on = s.Hash();
            first.Dispose();
            OpenedWorld again = SavedGame.Open(storage, "w", newSeed: 2);
            Check.Equal(there, again.Session.Hash(), $"{it}: opened again it is as it was saved.");
            again.Session.Spawning.Quiet = true;
            for (int k = 0; k < 400; k++) again.Session.Step();
            Check.Equal(on, again.Session.Hash(), $"{it}: and plays on as it would have.");
            again.Dispose();
        }
    }
}
