// The great bell (Game.Sim's Sites.Bell.cs, decision 0234): what answers its note is on the map, what sleeps near it wakes, and it is not rung again before it is still.

using Engine.Input;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;
using Tests.Support;

namespace Tests.Game;

public static class BellTests
{
    const int TS = World.TS;

    static (GameSession S, int X, int Y) Before(int seed)
    {
        GameSession s = NewGame.Start(seed);
        Laid p = SiteLookTests.In(s.Generation.Plan!, "great-bell");
        s.Generation.EnsureAround(p.Middle.X * TS, p.Middle.Y * TS);
        s.Spawning.Quiet = true;
        (int x, int y) = (p.X + BellPlan.BellX, p.Y + BellPlan.BellY);
        Check.Equal(Tiles.GreatBell, s.World.GetTile(TileLayer.Object, x, y), "there it hangs");
        s.Player.StandAt((x + 0.5) * TS, (y + 1.6) * TS);
        for (int k = 0; k < 6; k++) s.Step();
        return (s, x, y);
    }

    static void E(GameSession s)
    {
        s.Input = s.Input with { InteractPressed = true };
        s.Step();
        s.Input = s.Input with { InteractPressed = false };
    }

    [Test]
    public static void WhatAnswersIsOnTheMapAndEverythingHearsIt()
    {
        for (int seed = 1; seed <= 4; seed++)
        {
            (GameSession s, int x, int y) = Before(seed);
            // Something that sleeps ten tiles off, and something out of its hearing.
            (int X, int Y) Place(int least, int most) => (from dy in Enumerable.Range(-most, 2 * most + 1) from dx in Enumerable.Range(-most, 2 * most + 1) where dx * dx + dy * dy >= least * least && dx * dx + dy * dy <= most * most && Wayfinding.Open(s.World, x + dx, y + dy) select (x + dx, y + dy)).First();
            foreach (Mob mob in s.Mobs.All.ToArray()) s.Mobs.LetGo(mob);
            (int nx, int ny) = Place(9, 17);
            (int fx, int fy) = Place(24, 34);
            Mob near = s.Mobs.Spawn(Creatures.Mossback, (nx + 0.5) * TS, (ny + 0.5) * TS), far = s.Mobs.Spawn(Creatures.Mossback, (fx + 0.5) * TS, (fy + 0.5) * TS);
            int told = s.Chart.Told.Count + s.Chart.Places.Count;
            E(s);
            Check.Equal(1, s.Sites.Bells.Count, $"seed {seed}: it is rung");
            bool woke = false;
            for (int tick = 0; tick < 60 * (Sites.BellHeard / Sites.BellGoes + 0.2); tick++)
            {
                s.Step();
                woke |= near.State != MobState.Idle;
            }
            Check.That(woke && far.State == MobState.Idle, $"seed {seed}: what is near wakes, and what is far does not");
            int answers = 0, missing = 0;
            for (int dy = -Sites.BellHeard + 1; dy < Sites.BellHeard; dy++)
                for (int dx = -Sites.BellHeard + 1; dx < Sites.BellHeard; dx++)
                {
                    if (dx * dx + dy * dy >= (Sites.BellHeard - 1) * (Sites.BellHeard - 1)) continue;
                    ushort wall = s.World.GetTile(TileLayer.Wall, x + dx, y + dy), thing = wall == Tiles.None ? s.World.GetTile(TileLayer.Object, x + dx, y + dy) : wall;
                    if (!Sites.Answers(wall, thing, s.World.GetState(TileLayer.Object, x + dx, y + dy))) continue;
                    answers++;
                    if (s.Chart.At(x + dx, y + dy) != thing) missing++;
                }
            Console.WriteLine($"  seed {seed}: {answers} tiles answer, {s.Chart.Told.Count + s.Chart.Places.Count - told} places");
            Check.That(answers >= 5 && missing == 0, $"seed {seed}: all that answers is on the map: {answers}, {missing} of it not");
            // It hums, and will not be rung again; then it will.
            E(s);
            Check.Equal(1, s.Sites.Bells.Count, "it still hums");
            for (int tick = 0; tick < 60 * Sites.BellHumsFor && s.Sites.Bells.Count > 0; tick++)
            {
                s.Player.Health = s.Player.MaxHealth;
                s.Step();
            }
            Check.Equal(0, s.Sites.Bells.Count, "it comes to rest");
        }
    }

    [Test]
    public static void ItIsKeptWhileItHums() => SavedOn.Ends("a bell that hums", 2, s =>
    {
        Laid p = SiteLookTests.In(s.Generation.Plan!, "great-bell");
        s.Generation.EnsureAround(p.Middle.X * TS, p.Middle.Y * TS);
        s.Spawning.Quiet = true;
        s.Player.StandAt((p.X + BellPlan.BellX + 0.5) * TS, (p.Y + BellPlan.BellY + 1.6) * TS);
        for (int k = 0; k < 6; k++) s.Step();
        E(s);
        for (int k = 0; k < 60; k++) s.Step();
        Check.That(s.Sites.Bells.Count == 1, "it hums");
    }, (s, _) => s.Spawning.Quiet = true, 400);
}
