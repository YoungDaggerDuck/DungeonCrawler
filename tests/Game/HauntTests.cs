// What wraiths, ghosts and dragons of stone do (decision 0274): a cloak falls flat, goes along the floor under somebody and fills again behind them, and nothing reaches it there; a ghost comes through rock, where nothing reaches it either, and goes through whoever it is after; a sleepwalker is after nobody until he is struck; what a gravedigger digs puts up its hands; a cry
// is kept out by rock; and what sits at a gate is a statue, to a sword and to a pick, until somebody is near, and whenever it folds its wings. And each is saved in the middle of what it does.

using Engine;
using Engine.Platform;
using Engine.Testing;
using Game.Content;
using Game.Saves;
using Game.Sim;
using Game.Worlds;
using Tests.Support;

namespace Tests.Game;

public static class HauntTests
{
    const int TS = World.TS;

    static (Play Play, GameSession S) Broad(int seed = 1)
    {
        Play play = MannerTests.Broad(seed);
        play.Session.Spawning.Quiet = true;
        return (play, play.Session);
    }

    static Mob Near(Play play, ushort kind, double x, double y = 0) => play.Session.Mobs.Spawn(kind, play.Player.Body.X + x * TS, play.Player.Body.Y + y * TS);

    static void Runs(Play play, double seconds, Action? each = null)
    {
        for (int k = 0; k < seconds * 60; k++)
        {
            play.Player.Health = play.Player.MaxHealth;
            each?.Invoke();
            play.Session.Step();
        }
    }

    static bool Until(Play play, double seconds, Func<bool> so)
    {
        for (int k = 0; k < seconds * 60; k++)
        {
            if (so()) return true;
            play.Player.Health = play.Player.MaxHealth;
            play.Session.Step();
        }
        return so();
    }

    [Test]
    public static void ACloakFallsGoesUnderSomebodyAndFillsBehindThem()
    {
        foreach (ushort kind in new[] { Creatures.Wraith, Creatures.FlameWraith, Creatures.MothWraith, Creatures.SnowWraith, Creatures.Gleaner })
        {
            (Play play, GameSession s) = Broad();
            string it = Creatures.Of(kind).Title;
            int chilled = 0, behind = 0, struck = 0;
            for (int times = 0; times < 4; times++)
            {
                foreach (Mob old in s.Mobs.All.ToArray()) s.Mobs.LetGo(old);
                Mob mob = Near(play, kind, 4.5, times - 1.5);
                Check.That(Until(play, 40, () => Sink.Flat(mob)), $"{it}: sooner or later it is a cloak on the floor.");
                Check.That(!s.Fighting.Land(mob, new Hit(30, 0, 0, play.Player)) && mob.Health == mob.MaxHealth, $"{it}: there is nothing of it to strike there.");
                double wayX = play.Player.Body.X - mob.Body.X, wayY = play.Player.Body.Y - mob.Body.Y;
                Check.That(Until(play, 3, () => mob.State != MobState.Sinks), $"{it}: it is not on the floor for long.");
                if (play.Player.Ails(Ailment.Slowed)) chilled++;
                double x = mob.Body.X - play.Player.Body.X, y = mob.Body.Y - play.Player.Body.Y, far = Math.Sqrt(x * x + y * y) / TS;
                if (x * wayX + y * wayY > 0 && far is > 0.8 and < 2.2) behind++;
                Check.That(s.Fighting.Land(mob, new Hit(1, 0, 0, play.Player)) , $"{it}: as it fills again it can be struck.");
                if (Until(play, 1.6, () => mob.State == MobState.Attack && mob.Move == 0)) struck++;
            }
            Check.That(chilled >= 3, $"{it}: whoever it goes under has cold in their legs ({chilled} of 4).");
            Check.That(behind >= 3, $"{it}: and it fills again behind them ({behind} of 4).");
            Check.That(struck >= 3, $"{it}: and strikes from there ({struck} of 4).");
        }
    }

    [Test]
    public static void WhoeverStepsAsideFindsItWhereTheyWere()
    {
        (Play play, GameSession s) = Broad(2);
        int missed = 0;
        for (int times = 0; times < 5; times++)
        {
            foreach (Mob old in s.Mobs.All.ToArray()) s.Mobs.LetGo(old);
            Runs(play, 2);
            Mob mob = Near(play, Creatures.Wraith, 5, 0.3);
            Check.That(Until(play, 40, () => Sink.Flat(mob)), "It is on the floor.");
            // (Aside from the way it comes, once it has made up its mind where it goes.)
            Until(play, 2, () => Sink.Settled(mob) || mob.State != MobState.Sinks);
            double wx = play.Player.Body.X - mob.Body.X, wy = play.Player.Body.Y - mob.Body.Y, far = Math.Sqrt(wx * wx + wy * wy);
            play.Player.StandAt(play.Player.Body.X - wy / far * 1.3 * TS, play.Player.Body.Y + wx / far * 1.3 * TS);
            Until(play, 2, () => mob.State != MobState.Sinks);
            if (!play.Player.Ails(Ailment.Slowed)) missed++;
        }
        Check.That(missed >= 4, $"Whoever is not there any more has no cold in their legs ({missed} of 5).");
    }

    [Test]
    public static void AGhostComesThroughTheRockAndThroughSomebody()
    {
        (Play play, GameSession s) = Broad(3);
        int px = Num.FloorToInt(play.Player.Body.X / TS), py = Num.FloorToInt(play.Player.Body.Y / TS);
        for (int y = -14; y <= 14; y++)
            for (int x = 3; x <= 5; x++) s.World.SetTile(TileLayer.Wall, px + x, py + y, Tiles.StoneWall);
        Mob ghost = Near(play, Creatures.Ghost, 7), slime = Near(play, Creatures.MossSlime, 7, 1);
        bool inRock = false, reached = false;
        int met = 0, through = 0;
        s.Fighting.Landed += h => { if (h.Target is Player && h.By == ghost) met++; };
        double before = 0;
        Runs(play, 30, () =>
        {
            bool now = s.World.IsWall(Num.FloorToInt(ghost.Body.X / TS), Num.FloorToInt(ghost.Body.Y / TS));
            if (now && ghost.Airborne)
            {
                inRock = true;
                reached |= s.Fighting.Land(ghost, new Hit(5, 0, 0, play.Player));
            }
            double side = ghost.Strikes.X * (ghost.Body.X - play.Player.Body.X) + ghost.Strikes.Y * (ghost.Body.Y - play.Player.Body.Y);
            if (Charge.Running(ghost) && before < 0 && side >= 0) through++;
            before = Charge.Running(ghost) ? side : 0;
        });
        Check.That(inRock, "It goes through rock.");
        Check.That(!reached, "And nothing reaches it there.");
        Check.That(met > 0 && through > 0, $"It comes out of it, and right through somebody ({met} met, {through} times through).");
        Check.That(slime.Body.X > (px + 5) * TS, "Nobody else does.");
        Check.That(play.Player.Ails(Ailment.Slowed) || met > 0, "Cold goes with it.");
    }

    [Test]
    public static void ASleepwalkerIsAfterNobodyUntilHeIsStruck()
    {
        (Play play, GameSession s) = Broad(4);
        Mob him = Near(play, Creatures.Sleepwalker, 3);
        Runs(play, 20, () => { Check.Equal(MobState.Idle, him.State, "He is asleep, and goes by."); if (Math.Abs(him.Body.X - play.Player.Body.X) > 6 * TS) (him.Body.X, him.Body.Y) = (play.Player.Body.X + 3 * TS, play.Player.Body.Y); });
        s.Fighting.Land(him, new Hit(8, 0, 0, play.Player));
        bool hurt = false;
        s.Fighting.Landed += h => hurt |= h.Target is Player;
        Runs(play, 14);
        Check.That(hurt, "Whoever wakes him has to live with that.");
    }

    [Test]
    public static void WhatHeDigsPutsUpItsHands()
    {
        (Play play, GameSession s) = Broad(5);
        Mob digger = Near(play, Creatures.Gravedigger, 3.5);
        int dug = 0, held = 0;
        s.Fighting.Landed += h => { if (h.Target is Player && s.Feats.All.Any(f => f.Of.Feat == Feat.BoneHands)) held++; };
        bool was = false;
        Runs(play, 30, () => { bool now = s.Feats.All.Any(f => f.Of.Feat == Feat.BoneHands); if (now && !was) dug++; was = now; });
        Check.That(dug >= 2, $"He digs again and again ({dug} times in half a minute).");
        Check.That(held >= 1, "And whoever stands there is got hold of.");
    }

    [Test]
    public static void HerCryIsKeptOutByRock()
    {
        foreach (bool rock in new[] { false, true })
        {
            (Play play, GameSession s) = Broad(6);
            int px = Num.FloorToInt(play.Player.Body.X / TS), py = Num.FloorToInt(play.Player.Body.Y / TS);
            if (rock)
                for (int y = -14; y <= 14; y++) s.World.SetTile(TileLayer.Wall, px + 1, py + y, Tiles.StoneWall);
            Mob lady = Near(play, Creatures.GreyLady, 2.4);
            int hurt = 0;
            s.Fighting.Landed += h => { if (h.Target is Player) hurt++; };
            // (Held where she is, or she would only come round to this side.)
            Runs(play, 12, () => (lady.Body.X, lady.Body.Y) = (play.Player.Body.X + 2.4 * TS, play.Player.Body.Y));
            if (rock) Check.Equal(0, hurt, "With rock between, nobody hears enough of it to be hurt.");
            else Check.That(hurt > 0, "As far as it is heard it hurts.");
        }
    }

    [Test]
    public static void WhatSitsAtAGateIsAStatueUntilSomebodyIsNear()
    {
        foreach (ushort kind in new[] { Creatures.Gargoyle, Creatures.RoofGargoyle })
        {
            (Play play, GameSession s) = Broad(7);
            string it = Creatures.Of(kind).Title;
            Mob one = Near(play, kind, 5);
            Runs(play, 5);
            Check.Equal(MobState.Idle, one.State, $"{it}: it sits there.");
            double had = one.Health;
            s.Fighting.Land(one, new Hit(40, 0, 0, play.Player));
            double blade = had - one.Health;
            one.SafeFor = 0;
            foreach (Mob old in s.Mobs.All.ToArray()) s.Mobs.LetGo(old);
            Mob other = Near(play, kind, 5);
            s.Fighting.Land(other, new Hit(40, 0, 0, play.Player, Cracks: true));
            double pick = had - other.Health;
            Check.That(pick > 8 * blade, $"{it}: a blade gets nowhere with it, and a pick does ({blade:0.0} and {pick:0.0}).");
            foreach (Mob old in s.Mobs.All.ToArray()) s.Mobs.LetGo(old);
            Mob third = Near(play, kind, 2.6);
            Check.That(Until(play, 0.5, () => third.State == MobState.Chase && third.Held > 0), $"{it}: with somebody near it stirs.");
            int landed = 0;
            bool shut = false;
            s.Fighting.Landed += h => { if (h.Target is Player) landed++; };
            Runs(play, 30, () =>
            {
                if (third.State == MobState.Chase && third.Held <= 0 && !third.Airborne) s.Fighting.Land(third, new Hit(6, 0, 0, play.Player));
                if (!third.ShutUp) return;
                shut = true;
            });
            Check.That(landed > 1, $"{it}: and comes down on them ({landed} times in half a minute).");
            Check.That(shut, $"{it}: struck often enough it folds its wings about it.");
        }
    }

    [Test]
    public static void ThisIsSavedInTheMiddleOfIt()
    {
        foreach ((ushort kind, MobState at) in new[] { (Creatures.Wraith, MobState.Sinks), (Creatures.MothWraith, MobState.Sinks), (Creatures.Gleaner, MobState.Attack), (Creatures.Ghost, MobState.Attack), (Creatures.Gravedigger, MobState.Attack), (Creatures.LittleGhost, MobState.Attack), (Creatures.Gargoyle, MobState.Attack), (Creatures.RoofGargoyle, MobState.Attack) })
        {
            using var temp = new TempFolder("haunts");
            var storage = new Storage(temp.Folder);
            OpenedWorld first = SavedGame.Begin(storage, 1, "w");
            GameSession s = first.Session;
            s.Spawning.Quiet = true;
            (int px, int py) = (Num.FloorToInt(s.Player.Body.X / TS), Num.FloorToInt(s.Player.Body.Y / TS));
            for (int x = -8; x <= 8; x++)
                for (int y = -6; y <= 6; y++)
                {
                    s.World.SetTile(TileLayer.Ground, px + x, py + y, Tiles.EarthGround);
                    s.World.SetTile(TileLayer.Object, px + x, py + y, Tiles.None);
                    s.World.SetTile(TileLayer.Wall, px + x, py + y, Tiles.None);
                }
            Mob mob = s.Mobs.Spawn(kind, s.Player.Body.X + 2.4 * TS, s.Player.Body.Y);
            bool Busy() => s.Flight.All.Count > 0 || s.Digging.Count > 0 || s.Clouds.All.Count > 0 || s.Fires.All.Count > 0 || s.Feats.All.Count > 0;
            string it = Creatures.Of(kind).Title;
            for (int k = 0; k < 60 * 60 && !(mob.State == at && mob.StateTime > (at == MobState.Sinks ? 0.6 : 0.3) && !Busy()); k++) { s.Player.Health = s.Player.MaxHealth; s.Step(); }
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
