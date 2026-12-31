// What creatures leave that is worth coming for (Game.Sim's Spoils, decision 0254): how often it comes, that it comes for certain in the end, that what there is only one of is left once, and that how often it was in vain is saved.

using Engine;
using Engine.Platform;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Worlds;
using Tests.Support;

namespace Tests.Game;

public static class SpoilsTests
{
    const int TS = World.TS;

    static readonly string[] open = [.. Enumerable.Repeat(new string('.', 40), 12), new string('.', 20) + "@" + new string('.', 19), .. Enumerable.Repeat(new string('.', 40), 12)];

    // One of a kind is brought and killed at a stroke. It says whether the item was left.
    static bool Kill(Play p, ushort kind, ushort item)
    {
        GameSession s = p.Session;
        int before = s.Drops.All.Where(d => d.Item == item).Sum(static d => d.Count);
        Mob mob = s.Mobs.Spawn(kind, s.Player.Body.X + 6 * TS, s.Player.Body.Y);
        s.Fighting.Land(mob, new Hit(99_999, 0, 0, s.Player));
        p.Step(0.05);
        Check.That(!mob.Alive, "It is dead.");
        return s.Drops.All.Where(d => d.Item == item).Sum(static d => d.Count) > before;
    }

    [Test]
    public static void ASwordThereIsOnlyOneOfIsLeftOnceAndForCertainInTheEnd()
    {
        CreatureKind kind = Creatures.Of(Creatures.Scorchback);
        Check.Equal("last-ember", kind.Treasure, "The Last Ember is a scorchback's.");
        var waits = new List<int>();
        for (int seed = 1; seed <= 30; seed++)
        {
            var p = new Play(new TextMap(open), seed: seed);
            p.Player.MaxHealth = p.Player.Health = 9999;
            int at = 0, found = 0;
            for (int n = 1; n <= 3 * kind.TreasureOneIn; n++)
                if (Kill(p, Creatures.Scorchback, Items.LastEmber) && ++found == 1) at = n;
            Check.Equal(1, found, $"It is left once in a world (seed {seed}).");
            Check.That(at <= 2 * kind.TreasureOneIn, $"And at the {2 * kind.TreasureOneIn}th at the latest (seed {seed}: the {at}th).");
            Check.That(p.Session.Shore.Had(Items.LastEmber), "The world remembers that somebody has it.");
            waits.Add(at);
        }
        waits.Sort();
        Console.WriteLine($"    the Last Ember: from the {waits[waits.Count / 2]}th scorchback as a rule, the {waits[0]}th at the soonest, the {waits[^1]}th at the latest");
        Check.That(waits[waits.Count / 2] >= 4 && waits.Distinct().Count() > 6, "That is chance, and not one of the first.");
    }

    [Test]
    public static void EveryTreasureIsAThingAndIsNotTooRare()
    {
        foreach (CreatureKind kind in Creatures.All)
        {
            if (kind.Treasure == "") continue;
            Check.That(Items.Named(kind.Treasure) != null, $"What a {kind.Name} has now and then is a thing there is ({kind.Treasure}).");
            Check.That(kind.TreasureOneIn is > 1 and <= 100, $"One {kind.Name} in a hundred has it at the least ({kind.TreasureOneIn}).");
        }
    }

    [Test]
    public static void HowOftenItWasInVainIsSaved()
    {
        using var temp = new TempFolder("spoils");
        var storage = new Storage(temp.Folder);
        int fell;
        using (OpenedWorld world = SavedGame.Begin(storage, 4, "w"))
        {
            GameSession s = world.Session;
            s.Spawning.Quiet = true;
            s.Player.MaxHealth = s.Player.Health = 9999;
            for (int k = 0; k < 3; k++)
            {
                Mob mob = s.Mobs.Spawn(Creatures.Scorchback, s.Player.Body.X + 2 * TS, s.Player.Body.Y);
                s.Fighting.Land(mob, new Hit(99_999, 0, 0, s.Player));
                for (int t = 0; t < 40; t++) s.Step();
            }
            fell = s.Spoils.InVain.GetValueOrDefault("scorchback");
            Check.Equal(3, fell, "Three have fallen, and none of them had it.");
            world.Saving.SaveNow();
        }
        using OpenedWorld again = SavedGame.Open(storage, "w", newSeed: 9);
        Check.Equal(fell, again.Session.Spoils.InVain.GetValueOrDefault("scorchback"), "The world still knows that.");
    }
}
