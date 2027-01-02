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
                Check.That(Until(play, 120, () => Sink.Flat(mob)), $"{it}: sooner or later it is a cloak on the floor.");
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

    // The owner, 1 January 2027: "The "death scythe" wraith maybe give it a life drain ability too?" (decision 0275).
    [Test]
    public static void WhatHisScytheTakesOfSomebodyIsHis()
    {
        (Play play, GameSession s) = Broad(11);
        Mob him = Near(play, Creatures.Gleaner, 3);
        him.Health = him.MaxHealth * 0.5;
        double had = him.Health, given = 0, lost = 0;
        int strokes = 0;
        s.Fighting.Drained += (who, _, much) => given += who == him ? much : 0;
        s.Fighting.Landed += h => { if (h.Target is Player && h.By == him) (lost, strokes) = (lost + h.Harm, strokes + 1); };
        Check.That(Until(play, 40, () => strokes > 0 && !Reap.Draws(him)), "He gets at somebody.");
        Check.That(given > 0 && Math.Abs(him.Health - had - given) < 1e-6, $"What he takes of them goes to him ({lost:0.0} taken, {given:0.0} given, {him.Health - had:0.0} more than he had).");
        him.Health = him.MaxHealth;
        Runs(play, 20, () => Check.That(him.Health <= him.MaxHealth, "And never more than he can hold."));
    }

    [Test]
    public static void HisThreadHoldsUntilItIsStretchedTooFarOrRockIsBetweenOrHeIsStruck()
    {
        for (int ends = 0; ends < 3; ends++)
        {
            (Play play, GameSession s) = Broad(12 + ends);
            Mob him = Near(play, Creatures.Gleaner, 3.4);
            him.Health = him.MaxHealth * 0.6;
            bool begun = Until(play, 90, () =>
            {
                // (Somebody who keeps three tiles off, where they stand.)
                double dx = play.Player.Body.X - him.Body.X, dy = play.Player.Body.Y - him.Body.Y, far = Math.Max(1, Math.Sqrt(dx * dx + dy * dy));
                if (him.State == MobState.Chase && far < 2.6 * TS) (him.Body.X, him.Body.Y) = (play.Player.Body.X - dx / far * 3.2 * TS, play.Player.Body.Y - dy / far * 3.2 * TS);
                return Reap.Draws(him);
            });
            Check.That(begun, "Sooner or later he holds out his hand, and has hold of somebody.");
            double had = him.Health, near = Apart(play, him), lost = 0;
            s.Fighting.Landed += h => lost += h.Target is Player && h.By == him ? h.Harm : 0;
            Runs(play, 0.9);
            Check.That(Reap.Draws(him) && lost > 5 && him.Health > had + 5, $"Whoever stands there loses some, and some more, and he has it ({lost:0.0} lost, {him.Health - had:0.0} his).");
            Check.That(Apart(play, him) < near - 2, $"And they are drawn nearer ({near:0.0} to {Apart(play, him):0.0} art pixels).");
            switch (ends)
            {
                case 0:
                    Check.That(s.Fighting.Land(him, new Hit(3, 0, 0, play.Player)) && !Reap.Out(him), "Any blow makes him let go.");
                    break;
                case 1:
                    // (It gives some way: whoever is a little farther off than it got to them at has it in them still.)
                    play.Player.StandAt(him.Body.X + 4.9 * TS, him.Body.Y);
                    play.Step(GameSession.Tick);
                    Check.That(Reap.Draws(him), "It stretches.");
                    play.Player.StandAt(him.Body.X + 6.5 * TS, him.Body.Y);
                    Runs(play, 0.35);
                    Check.That(!Reap.Out(him), "And stretched too far it parts.");
                    break;
                default:
                    int wx = Num.FloorToInt((him.Body.X + play.Player.Body.X) / 2 / TS), wy = Num.FloorToInt((him.Body.Y + play.Player.Body.Y) / 2 / TS);
                    for (int y = -2; y <= 2; y++)
                        for (int x = -2; x <= 2; x++)
                            if (!Touches(him, wx + x, wy + y) && !Touches(play.Player, wx + x, wy + y)) s.World.SetTile(TileLayer.Wall, wx + x, wy + y, Tiles.StoneWall);
                    Runs(play, 0.35);
                    Check.That(!Reap.Out(him), "As it does with rock between.");
                    break;
            }
        }
    }

    static double Apart(Play play, Mob mob) => Math.Sqrt(Math.Pow(play.Player.Body.X - mob.Body.X, 2) + Math.Pow(play.Player.Body.Y - mob.Body.Y, 2));
    static bool Touches(Being who, int tx, int ty) => Math.Abs(who.Body.X - (tx + 0.5) * TS) < 0.5 * TS + who.Body.HalfW && Math.Abs(who.Body.Y - (ty + 0.5) * TS) < 0.5 * TS + who.Body.HalfH;

    [Test]
    public static void AFireLeavesSomeOfItselfAlongTheFloorAndMothsBite()
    {
        (Play play, GameSession s) = Broad(13);
        Mob fire = Near(play, Creatures.FlameWraith, 5);
        Check.That(Until(play, 40, () => Sink.Flat(fire)), "It is on the floor.");
        int most = 0;
        Runs(play, 1.4, () => most = Math.Max(most, s.Clouds.All.Count(c => c.Kind.Name == "cold-trail")));
        Check.That(most >= 3, $"Where it has been it burns ({most} at once).");
        foreach (Mob old in s.Mobs.All.ToArray()) s.Mobs.LetGo(old);
        int bitten = 0, slid = 0;
        for (int times = 0; times < 4; times++)
        {
            Mob moth = Near(play, Creatures.MothWraith, 4.5, times - 1.5);
            bool bit = false;
            void Hurt(HitLanded h) => bit |= h.Target is Player && h.By == moth && Sink.Flat(moth);
            s.Fighting.Landed += Hurt;
            if (Until(play, 40, () => Sink.Flat(moth)))
            {
                slid++;
                play.Player.SafeFor = 0;
                Until(play, 2, () => !Sink.Flat(moth));
            }
            if (bit) bitten++;
            s.Fighting.Landed -= Hurt;
            s.Mobs.LetGo(moth);
            Runs(play, 2);
        }
        Check.That(slid == 4 && bitten >= 3, $"A great many of them go through somebody, and each bites a little ({bitten} of {slid}).");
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
            for (int k = 0; k < 300 * 60 && !(mob.State == at && mob.StateTime > (at == MobState.Sinks ? 0.6 : 0.3) && !Busy()); k++) { s.Player.Health = s.Player.MaxHealth; s.Step(); }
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
