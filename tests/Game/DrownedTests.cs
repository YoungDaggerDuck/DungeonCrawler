// The drowned room (Game.Sim's Drowned, decision 0228): a chain that lets the water out, from the rim in; what lies on its floor; a heavy lid; and the water that comes back, from the middle out, and washes whoever is still there onto the ledge.

using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;
using Tests.Support;

namespace Tests.Game;

public static class DrownedTests
{
    const int TS = World.TS;

    // A world of seed 1, and the drowned room near its home, the world made round it, with somebody at the post.
    static (GameSession S, Laid Place, DrownedRoom Room) AtThePost(int seed = 1)
    {
        GameSession s = NewGame.Start(seed);
        Laid p = SiteLookTests.In(s.Generation.Plan!, "drowned-room");
        s.Generation.EnsureAround((p.X + 10) * TS, (p.Y + 8) * TS);
        Stands(s, p.X + DrownedPlan.PostX + 0.5, p.Y + DrownedPlan.PostY + 1.5);
        s.Spawning.Quiet = true;
        s.Player.MaxHealth = s.Player.Health = 400;
        For(s, 0.2);
        return (s, p, s.Drowned.All.Single(r => r.X == p.X && r.Y == p.Y));
    }

    static void Stands(GameSession s, double x, double y) => s.Player.StandAt(x * TS, y * TS);

    static void For(GameSession s, double seconds)
    {
        for (int tick = 0; tick < seconds * 60; tick++) s.Step();
    }

    static void Presses(GameSession s)
    {
        s.Input = s.Input with { InteractPressed = true };
        s.Step();
        s.Input = s.Input with { InteractPressed = false };
    }

    static bool Dry(GameSession s, Laid p, int x, int y) => s.World.GetTile(TileLayer.Ground, p.X + x, p.Y + y) == Tiles.DrownedFloor;

    static ushort At(GameSession s, Laid p, int x, int y) => s.World.GetTile(TileLayer.Object, p.X + x, p.Y + y);

    static int DryTiles(GameSession s, Laid p)
    {
        int n = 0;
        for (int y = 0; y < DrownedPlan.BasinHigh; y++)
            for (int x = 0; x < DrownedPlan.BasinWide; x++) if (Dry(s, p, DrownedPlan.BasinX + x, DrownedPlan.BasinY + y)) n++;
        return n;
    }

    static void Slays(GameSession s)
    {
        foreach (Mob mob in s.Mobs.All.Where(m => m.OfWater && m.Alive).ToArray()) { mob.SafeFor = 0; s.Fighting.Land(mob, new Hit(9999, 0, 0, s.Player)); }
    }

    [Test]
    public static void TheWaterSinksFromTheRimInAndComesBackFromTheMiddleOut()
    {
        (GameSession s, Laid p, DrownedRoom room) = AtThePost();
        Check.Equal(0, DryTiles(s, p), "all of it is under water");
        Check.Equal(Tiles.None, At(s, p, DrownedPlan.ChestX, DrownedPlan.ChestY), "and what is in it is out of reach");
        Presses(s);
        For(s, Drowned.PullsFor + Drowned.SinksFor * 0.5);
        Check.That(DryTiles(s, p) == 0 && DrownedPlan.Height(room.Level) is > 0 and < 0.5 * DrownedPlan.Deep, "at first it only sinks");
        For(s, Drowned.SinksFor * 0.35);
        Check.That(Dry(s, p, DrownedPlan.BasinX, DrownedPlan.BasinY + 1) && Dry(s, p, DrownedPlan.BasinX + DrownedPlan.BasinWide - 1, DrownedPlan.BasinY + DrownedPlan.BasinHigh - 1), "the last of it is a film: its corners fall dry first");
        Check.That(!Dry(s, p, DrownedPlan.BasinX + 6, DrownedPlan.BasinY + 4) && DryTiles(s, p) is > 20 and < 110, $"while its middle is under water; {DryTiles(s, p)} tiles are dry");
        For(s, Drowned.SinksFor * 0.15 + 0.1);
        Check.Equal(DrownedPlan.BasinWide * (DrownedPlan.BasinHigh - 1), DryTiles(s, p), "all of it is out");
        Check.Equal(Tiles.DrownedChest, At(s, p, DrownedPlan.ChestX, DrownedPlan.ChestY), "the chest stands there");
        foreach ((string pot, int x, int y) in DrownedPlan.Pots) Check.Equal(Tiles.Named(pot)!.Id, At(s, p, x, y), $"and the pot at {x}, {y}");
        Check.That(s.Drops.All.Count(d => d.Item == Items.Coin) == DrownedPlan.Coins.Length, "coins lie about");
        Check.That(s.Drops.All.Count(d => Fishes.Named(Items.Of(d.Item).Name) != null) == DrownedPlan.Fish.Length, "and fish");
        Check.Equal(DrownedPlan.Slimes.Length, s.Mobs.All.Count(m => m.OfWater), "and not every puddle is one");
        For(s, Drowned.OutFor + Drowned.RisesFor * 0.14);
        Check.That(!Dry(s, p, DrownedPlan.BasinX + 6, DrownedPlan.BasinY + 4) && Dry(s, p, DrownedPlan.BasinX, DrownedPlan.BasinY + 1), "it comes back from the middle");
        For(s, Drowned.RisesFor);
        Check.That(DryTiles(s, p) == 0 && room.Phase == DrownedPhase.Full && !s.Mobs.All.Any(m => m.OfWater), "and all is under water again, and what lives in it with it");
        Check.That(s.Drops.All.All(d => s.World.GetTile(TileLayer.Ground, (int)Math.Floor(d.Body.X / TS), (int)Math.Floor(d.Body.Y / TS)) != Tiles.DrownedWater), "what floats lies on the ledge");
    }

    [Test]
    public static void WhoeverIsStillDownThereIsWashedOut()
    {
        (GameSession s, Laid p, _) = AtThePost();
        Presses(s);
        For(s, Drowned.PullsFor + Drowned.SinksFor + 0.2);
        Slays(s);
        For(s, Drowned.OutFor - 1);
        Stands(s, p.X + 10.0, p.Y + 8.2);
        For(s, 0.1);
        double was = s.Player.Health;
        for (int tick = 0; tick < 60 * 5 && s.Player.Health >= was; tick++) s.Step();
        Check.That(s.Player.Health < was && s.Player.Health > was - 2 * Drowned.Washes, $"it costs something, once: {was} and then {s.Player.Health}");
        For(s, 1);
        (int x, int y) = ((int)Math.Floor(s.Player.Body.X / TS), (int)Math.Floor(s.Player.Body.Y / TS));
        Check.That(Wayfinding.Open(s.World, x, y) && s.World.GetTile(TileLayer.Ground, x, y) is not (Tiles.DrownedWater or Tiles.DrownedFloor), $"and one is on the ledge, at {x - p.X}, {y - p.Y}");
        For(s, Drowned.RisesFor);
        Check.That(s.Player.Health > was - 2 * Drowned.Washes, "and stays there");
    }

    [Test]
    public static void OneRunsFasterThanItComes()
    {
        (GameSession s, Laid p, DrownedRoom room) = AtThePost();
        Presses(s);
        For(s, Drowned.PullsFor + Drowned.SinksFor + 0.2);
        Slays(s);
        For(s, Drowned.OutFor - 0.6);
        // From beside the drain, as it comes up.
        Stands(s, p.X + 10.0, p.Y + 9.0);
        double was = s.Player.Health;
        s.Input = s.Input with { MoveY = 1 };
        for (int tick = 0; tick < 600 && room.Phase != DrownedPhase.Full; tick++)
        {
            if (s.Player.Body.Y > (p.Y + 12.6) * TS) s.Input = s.Input with { MoveY = 0 };
            s.Step();
        }
        Check.Equal(was, s.Player.Health, "whoever runs is out of it before it has them");
    }

    [Test]
    public static void ItsLidGivesThreeTimesAndWhatIsBrokenStaysSo()
    {
        (GameSession s, Laid p, DrownedRoom room) = AtThePost();
        Presses(s);
        For(s, Drowned.PullsFor + Drowned.SinksFor + 0.2);
        Slays(s);
        (string pot, int px, int py) = DrownedPlan.Pots[1];
        s.World.SetTile(TileLayer.Object, p.X + px, p.Y + py, Tiles.None);
        Stands(s, p.X + DrownedPlan.ChestX + 1, p.Y + DrownedPlan.ChestY + 1.5);
        For(s, 0.1);
        for (int k = 1; k <= Drowned.LidTurns; k++)
        {
            Presses(s);
            Check.Equal(k, room.Turns, "it gives a little");
            if (k < Drowned.LidTurns)
            {
                Presses(s);
                Check.Equal(k, room.Turns, "one heave at a time");
            }
            For(s, Drowned.GivesFor + 0.05);
        }
        Check.That(s.Chests.Shown && s.Chests.Open == (p.X + DrownedPlan.ChestX, p.Y + DrownedPlan.ChestY), "its window is open");
        Chest chest = s.Chests.In(p.X + DrownedPlan.ChestX, p.Y + DrownedPlan.ChestY)!;
        Check.That(chest.Holds(Items.SnailShell), "the snail shell is the first thing in it");
        int coins = s.Drops.All.Count(d => d.Item == Items.Coin);
        For(s, Drowned.OutFor + Drowned.RisesFor);
        Stands(s, p.X + DrownedPlan.PostX + 0.5, p.Y + DrownedPlan.PostY + 1.5);
        For(s, 0.2);
        Check.Equal(DrownedPhase.Full, room.Phase, "it is full again");
        Check.That(s.Chests.Open == null && chest.Holds(Items.SnailShell), "what nobody took is in it yet, under the water");
        int before = s.Drops.All.Sum(d => d.Item == Items.Coin ? d.Count : 0) + s.Player.Bag.CountInSlots(Items.Coin);
        Presses(s);
        For(s, Drowned.PullsFor + Drowned.SinksFor + 0.2);
        Check.Equal(before, s.Drops.All.Sum(d => d.Item == Items.Coin ? d.Count : 0) + s.Player.Bag.CountInSlots(Items.Coin), "coins lie there once");
        Check.Equal(Tiles.None, At(s, p, px, py), "a pot that was broken is broken");
        Check.That(!s.Mobs.All.Any(m => m.OfWater), "and what was slain is gone");
        Check.Equal((byte)Drowned.LidTurns, s.World.GetState(TileLayer.Object, p.X + DrownedPlan.ChestX, p.Y + DrownedPlan.ChestY), "the chest stands open");
        Check.That(coins > 0, "there were coins");
    }

    [Test]
    public static void ItIsKeptAsItIs()
    {
        foreach (double after in new[] { 3.0, Drowned.PullsFor + Drowned.SinksFor + Drowned.OutFor + 2.5 })
            SavedOn.Ends($"a drowned room {after:0.0} s after the chain", 1, s =>
            {
                Laid p = SiteLookTests.In(s.Generation.Plan!, "drowned-room");
                s.Generation.EnsureAround((p.X + 10) * TS, (p.Y + 8) * TS);
                Stands(s, p.X + DrownedPlan.PostX + 0.5, p.Y + DrownedPlan.PostY + 1.5);
                s.Spawning.Quiet = true;
                For(s, 0.3);
                Presses(s);
                For(s, after);
            }, (s, _) => s.Spawning.Quiet = true, 500);
    }
}
