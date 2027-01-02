// What the far lands give (decision 0282): everything that grows there and can be picked gives something, leaves something of its own, and grows again from that; each land has things of its own; what they are good for; what some who live there lose without being hurt; and cold, which slows whoever a snowball or an arrow of ice hits.

using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;
using Tests.Support;

namespace Tests.Game;

public static class HarvestTests
{
    static ushort ObjectAt(Play play) => play.World.GetTile(TileLayer.Object, 4, 1);

    static Play Before(ushort thing)
    {
        var play = new Play(new TextMap("^^^^^^^^^^", "^@^^^^^^^^", "^^^^^^^^^^"));
        play.World.SetTile(TileLayer.Object, 4, 1, thing);
        return play.Stand(2.5, 1.5).PointAt(4, 1);
    }

    [Test]
    public static void WhatIsPickedInAFarLandGrowsAgain()
    {
        int quickest = int.MaxValue, slowest = 0;
        foreach (Harvest h in Harvests.All)
        {
            TileKind plant = Tiles.Named(h.Plant)!, left = Tiles.Named(h.Tile)!;
            Check.Equal(h.Tile, plant.Leaves, $"{h.Plant} leaves something of its own.");
            Check.That(plant.Blocks == left.Blocks && plant.Blocks == h.Stands, $"What is left of {h.Plant} stops feet as it did.");
            Play play = Before(plant.Id).Use();
            Check.That(play.StepUntil(() => ObjectAt(play) == left.Id, 4), $"A bare hand picks {h.Plant}, and leaves {h.Tile} ({Tiles.Of(ObjectAt(play)).Name}).");
            play.Use(false);
            if (plant.Drops.Length > 0)
                Check.That(play.Session.Drops.All.Any(d => d.Item == Items.Named(plant.Drops)!.Id) || play.Player.Bag.CountOf(Items.Named(plant.Drops)!.Id) > 0, $"{h.Plant} gives {plant.Drops}.");
            play.Stand(1.5, 1.5).PointAt(0, 0);
            int at = -1;
            for (int t = 0; t < (int)(h.Within + 5) * 60 && at < 0; t++)
            {
                play.Session.Step();
                if (ObjectAt(play) != left.Id) at = t / 60;
            }
            Check.Equal(plant.Id, ObjectAt(play), $"{h.Plant} is whole again from what was left of it.");
            Check.That(at >= h.After - 2 && at <= h.Within + 2, $"{h.Plant} takes {h.After / 60:0} to {h.Within / 60:0} minutes ({at} s).");
            (quickest, slowest) = (Math.Min(quickest, at), Math.Max(slowest, at));
        }
        Console.WriteLine($"    {Harvests.All.Length} plants of the far lands grow again, in {quickest / 60.0:0.0} to {slowest / 60.0:0.0} minutes");
    }

    [Test]
    public static void NothingThatGrowsInAFarLandIsGoneForGood()
    {
        // Whatever is strewn there and picked by hand comes back: a land is to be as green at the end of a game as it was at its start.
        var back = new HashSet<string>(Growths.All.Select(static g => g.Becomes));
        foreach (string land in new[] { "whitefell", "reedmere", "underglow", "isle-of-fire", "isle-of-ruins", "palm-isle", "quiet-isle" })
        {
            BiomeKind biome = Biomes.All.First(b => b.Name == land);
            string[] gone = [.. biome.Loose.Select(static l => l.Object).Distinct().Where(n => Tiles.Named(n) is { Family: "leaf", Health: 1 } kind && !back.Contains(n) && !kind.Flat)];
            Check.That(gone.Length == 0, $"{biome.Title}: what grows there and is picked grows again, but for {string.Join(", ", gone)}.");
        }
    }

    [Test]
    public static void EachLandHasThingsOfItsOwn()
    {
        var given = new Dictionary<string, string[]>
        {
            ["Whitefell"] = ["snowball", "ice", "frost-shard", "fur", "frost-dust", "penguin-down", "frostberries", "saffron", "fir-resin"], ["Reedmere"] = ["peat", "amber", "cattail", "cotton-grass", "strider-quill"],
            ["the Underglow"] = ["lantern-bulb", "spore-dust", "glow-wing", "fiddleheads", "stalk-wood", "cap-leather", "snail-silver"], ["the isle of fire"] = ["charwood", "obsidian", "pumice", "sulphur"],
            ["the isle of ruins"] = ["ivory-stone", "cypress-wood", "marble-dust", "old-gold"], ["the palm isle"] = ["bananas", "pineapple", "coconut", "coral", "parrot-feather"], ["the quiet isles"] = ["apple", "pear", "plum"],
        };
        string[] sources = [.. Tiles.All.SelectMany(static t => new[] { t.Drops, t.Also }), .. Creatures.All.SelectMany(static c => new[] { c.Drops, c.Also, c.Treasure, c.Loses })];
        foreach ((string land, string[] things) in given)
            foreach (string thing in things)
            {
                ItemKind? item = Items.Named(thing);
                Check.That(item != null && Items.IsHarvest(item.Id), $"{thing} is a thing one can have.");
                Check.That(sources.Contains(thing), $"{thing} is given by something in {land}.");
                Check.That(item!.Worth > 0 && item.Says.Length is > 0 and < 90, $"{thing} is worth something, and its card says what it is.");
            }
        // And all forty have a picture of their own.
        var seen = new HashSet<string>();
        for (ushort id = Items.Snowball; Items.IsHarvest(id); id++)
        {
            PixelCanvas picture = ItemArt.Paint(id);
            var pixels = new System.Text.StringBuilder();
            int on = 0;
            for (int y = 0; y < picture.Height; y++)
                for (int x = 0; x < picture.Width; x++)
                {
                    Rgba c = picture.GetPixel(x, y);
                    if (c.A > 0) on++;
                    pixels.Append(c.R).Append(',').Append(c.G).Append(',').Append(c.B).Append(',').Append(c.A).Append(';');
                }
            Check.That(on > 30 && seen.Add(pixels.ToString()), $"{Items.Of(id).Name} has a picture, and no other has the same.");
        }
    }

    [Test]
    public static void ColdSlowsWhoeverItHits()
    {
        // A goblin that an arrow has hit runs at whoever shot it: how far it gets in a second, after a plain one and after one of ice. One of the snow does not mind.
        double Gets(string arrow, ushort creature)
        {
            var play = new Play(new TextMap([.. Enumerable.Repeat(new string('.', 30), 9)]), seed: 4);
            play.Stand(3.5, 4.5);
            Mob mob = play.Spawn(creature, 16.5, 4.5);
            play.Session.Flight.Loose(Shots.Named(arrow)!, play.Player, mob.Body.X - 20, mob.Body.Y, 1, 0);
            play.Step(0.5);
            double from = mob.Body.X;
            play.Step(1.2);
            return from - mob.Body.X;
        }
        double warm = Gets("arrow", Creatures.Goblin), cold = Gets("ice-arrow", Creatures.Goblin), home = Gets("ice-arrow", Creatures.SnowGoblin), homeWarm = Gets("arrow", Creatures.SnowGoblin);
        Console.WriteLine($"    in 1.2 s a goblin gets {warm:0} pixels, and {cold:0} with cold in it; one of the snow {homeWarm:0}, and {home:0}");
        Check.That(cold < 0.8 * warm, $"Whoever an arrow of ice has hit gets less far ({cold:0} pixels for {warm:0}).");
        Check.That(Math.Abs(home - homeWarm) < 0.1 * homeWarm + 4, $"Who is at home in the cold does not mind it ({home:0} pixels for {homeWarm:0}).");
    }

    [Test]
    public static void SomeLoseWhatTheyHaveWithoutBeingHurt()
    {
        // Down comes off a penguin when it falls over, and only then; a quill off a strider that flies up; silver lies behind a snail.
        int Lost(ushort creature, string thing, string ground, double seconds, bool near)
        {
            int lost = 0;
            for (int seed = 1; seed <= 6; seed++)
            {
                var play = new Play(new TextMap([.. Enumerable.Repeat(new string('.', 24), 13)]), seed: seed);
                for (int y = 0; y < 13; y++) for (int x = 0; x < 24; x++) play.World.SetTile(TileLayer.Ground, x, y, Tiles.Named(ground)!.Id);
                play.Stand(near ? 12.5 : 0.5, near ? 7.5 : 0.5);
                for (int k = 0; k < 4; k++) play.Spawn(creature, 11.5 + k, 6.5);
                for (int t = 0; t < seconds * 60; t++)
                {
                    play.Session.Step();
                    if (near && t % 240 == 0 && play.Session.Mobs.All.Count > 0) play.Player.StandAt(play.Session.Mobs.All[(t / 240) % play.Session.Mobs.All.Count].Body.X + 12, play.Session.Mobs.All[(t / 240) % play.Session.Mobs.All.Count].Body.Y);
                }
                ushort item = Items.Named(thing)!.Id;
                lost += play.Session.Drops.All.Where(d => d.Item == item).Sum(static d => d.Count) + play.Player.Bag.CountOf(item);
            }
            return lost;
        }
        int down = Lost(Creatures.Penguin, "penguin-down", "pond-ice", 300, false), quills = Lost(Creatures.MereStrider, "strider-quill", "marsh-grass", 120, true), silver = Lost(Creatures.CapSnail, "snail-silver", "threadsoil", 300, false);
        Console.WriteLine($"    six times four of each: {down} tufts of down in five minutes of ice, {quills} quills in two minutes of being startled, {silver} pieces of silver in five minutes");
        Check.That(down > 0 && quills > 0 && silver > 0, "Each of them loses something now and then.");
        Check.That(down < 60 && silver < 80, "And not at every step.");
    }

    [Test]
    public static void WhatIsMadeOfThemIsMade()
    {
        foreach ((string recipe, string makes, int count) in new[] { ("ice-arrows", "ice-arrow", 15), ("resin-torches", "torch", 3), ("cattail-torches", "torch", 2), ("cotton-bandages", "bandage", 1), ("glow-drops", "night-drops", 1), ("coconut-milk", "coconut-milk", 1) })
        {
            var play = new Play(new TextMap("^^^^^^", "^@^^^^", "^^^^^^"));
            RecipeKind kind = Recipes.Named(recipe)!;
            foreach ((string need, int many) in kind.Needs) play.Give(Items.Named(need)!.Id, many);
            play.Ask(Order.Craft(kind.Id)).Ticks(2);
            Check.Equal(count, play.Player.Bag.CountOf(Items.Named(makes)!.Id), $"Of what {recipe} needs one makes so many of {makes}.");
        }
    }
}
