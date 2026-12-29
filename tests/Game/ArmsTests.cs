// What is made of copper and of bronze (milestone 26, decision 0196): each kind of weapon is a way to fight, and each whole set gives something of its own. A sword strikes all before it; a dagger goes twice as deep in a back; a spear reaches through all who stand in line, and not
// through a wall; a hammer puts them off their attack; an axe fells trees and digs nothing; the miner's set digs faster and finds more ore; the first blow of a fight glances off the guard's.

using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class ArmsTests
{
    const int TS = World.TS;

    static readonly string[] Metals = ["copper", "bronze"];

    // A broad floor, the player in its middle, looking east.
    static Play Broad(int seed = 1)
    {
        string[] map = [.. Enumerable.Range(0, 15).Select(y => string.Concat(Enumerable.Range(0, 25).Select(x => x is 0 or 24 || y is 0 or 14 ? '#' : ',')))];
        return new Play(new TextMap(map), seed).Stand(8.5, 7.5);
    }

    // Somebody who has a great deal of health and does not stir by themselves for the moment it takes.
    static Mob Stands(Play play, double x, double y)
    {
        Mob mob = play.Spawn(Creatures.Mossback, x, y);
        mob.Health = mob.MaxHealth = 1000;
        return mob;
    }

    static double Lost(Mob mob) => mob.MaxHealth - mob.Health;

    // Strikes east with a blow, at once.
    static int Strikes(Play play, string blow)
    {
        play.Session.Fighting.Gather();
        return play.Session.Fighting.Blow(play.Player, Blows.Named(blow)!, 1, 0);
    }

    [Test]
    public static void ASwordStrikesAllBeforeIt()
    {
        foreach (string metal in Metals)
        {
            Play play = Broad();
            Mob[] before = [Stands(play, 9.6, 6.8), Stands(play, 9.8, 7.5), Stands(play, 9.6, 8.2)];
            Mob behind = Stands(play, 7.3, 7.5);
            Check.Equal(3, Strikes(play, metal + "-sword"), $"A sword of {metal} strikes all three who stand before it.");
            Check.That(before.All(m => Lost(m) > 15) && Lost(behind) == 0, "Each of them is hurt, and whoever stands behind is not.");
        }
    }

    [Test]
    public static void ADaggerGoesTwiceAsDeepInABack()
    {
        foreach (string metal in Metals)
        {
            double front = 0, back = 0;
            for (int seed = 1; seed <= 20; seed++)
            {
                foreach (bool behind in new[] { false, true })
                {
                    // From a tile before it or behind it, whichever way it looks.
                    Play play = Broad(seed);
                    Mob mob = Stands(play, 12.5, 7.5);
                    (double hx, double hy) = mob.Heading switch { Heading.East => (1.0, 0.0), Heading.West => (-1.0, 0.0), Heading.South => (0.0, 1.0), _ => (0.0, -1.0) };
                    double side = behind ? -1 : 1;
                    play.Stand(12.5 + side * hx, 7.5 + side * hy);
                    bool deep = false;
                    play.Session.Fighting.Landed += hit => deep = hit.Deep;
                    play.Session.Fighting.Gather();
                    Check.Equal(1, play.Session.Fighting.Blow(play.Player, Blows.Named(metal + "-dagger")!, -side * hx, -side * hy), "The stab lands.");
                    Check.Equal(behind, deep, "A stab in a back is told as one, and no other.");
                    if (behind) back += Lost(mob);
                    else front += Lost(mob);
                }
            }
            Check.Near(2, back / front, 0.01, $"A dagger of {metal} does twice as much to one that looks away.");
        }
    }

    [Test]
    public static void ASpearGoesThroughAllInLineAndNotThroughAWall()
    {
        foreach (string metal in Metals)
        {
            Play play = Broad();
            Mob near = Stands(play, 9.4, 7.5), far = Stands(play, 10.7, 7.5), aside = Stands(play, 10.0, 9.0), beyond = Stands(play, 12.6, 7.5);
            Check.Equal(2, Strikes(play, metal + "-spear"), $"A spear of {metal} goes through two who stand one behind the other.");
            Check.That(Lost(near) > 10 && Lost(far) > 10 && Lost(aside) == 0 && Lost(beyond) == 0, "Nobody beside its line is hit, nor anybody farther than it is long.");
            play = Broad();
            play.World.SetTile(TileLayer.Wall, 9, 7, Tiles.StoneWall);
            Mob hidden = Stands(play, 10.6, 7.5);
            Strikes(play, metal + "-spear");
            Check.Equal(0.0, Lost(hidden), "It does not go through a wall.");
        }
    }

    [Test]
    public static void AHammerIsSlowAndPutsThemOffTheirAttack()
    {
        foreach (string metal in Metals)
        {
            BlowKind blow = Blows.Named(metal + "-hammer")!;
            ushort hammer = Items.Named(metal + "-hammer")!.Id;
            Check.That(blow.Breaks && Items.Of(hammer).Swing > 0.8, "A hammer is heavy and slow.");
            Play play = Broad();
            Mob mob = play.Spawn(Creatures.Mossback, 12.5, 7.5);
            mob.Health = mob.MaxHealth = 1000;
            Check.That(play.StepUntil(() => { play.Player.Health = play.Player.MaxHealth; return mob.WindingUp; }, 14), "It makes ready to strike.");
            bool put = false;
            play.Session.Fighting.Landed += hit => put |= hit.PutOff;
            play.Session.Fighting.Land(mob, new Hit(blow.Harm, 0, 0, play.Player, Breaks: blow.Breaks));
            Check.That(put && mob.Dazed, "Struck with a hammer as it makes ready, it forgets what it was about to do.");
            // In hand, it comes down a moment after it is lifted, and no sooner.
            play = Broad().Give(hammer).Hold(hammer).PointAt(10, 7);
            Mob stands = Stands(play, 9.5, 7.5);
            play.Use().Step(blow.LandsAt * 0.6);
            Check.Equal(0.0, Lost(stands), "It is lifted first.");
            play.Step(blow.LandsAt * 0.6 + 0.05);
            Check.That(Lost(stands) > 20, "And then it comes down.");
        }
    }

    [Test]
    public static void AnAxeFellsTreesAndDigsNothing()
    {
        foreach ((string metal, int strokes) in new[] { ("copper", 2), ("bronze", 1) })
        {
            ushort axe = Items.Named(metal + "-axe")!.Id;
            var play = new Play(new TextMap("^^^^^^^^", "^@^^^^^^", "^^^^^^^^"));
            play.World.SetTile(TileLayer.Object, 3, 1, Tiles.LeafTree);
            play.Give(axe).Hold(axe).Stand(1.5, 1.5).PointAt(3, 1).Use();
            play.Step(Items.Of(axe).Swing * (strokes - 1) + 0.2);
            Check.Equal(Tiles.None, play.World.GetTile(TileLayer.Object, 3, 1), $"An axe of {metal} fells a tree in {strokes} stroke(s).");
            Check.That(play.Session.Drops.All.Any(d => d.Item == Items.Named("wood")!.Id) || play.Player.Bag.CountInSlots(Items.Named("wood")!.Id) > 0, "It gives its wood.");
            play = Broad().Give(axe).Hold(axe);
            play.World.SetTile(TileLayer.Wall, 10, 7, Tiles.EarthWall);
            play.PointAt(10, 7).Use().Step(5);
            Check.Equal(Tiles.EarthWall, play.World.GetTile(TileLayer.Wall, 10, 7), "It digs nothing, not even earth.");
        }
    }

    [Test]
    public static void EachMetalIsStrongerThanTheOneBefore()
    {
        foreach (string kind in new[] { "sword", "dagger", "spear", "hammer", "axe" })
            Check.That(Blows.Named("bronze-" + kind)!.Harm > Blows.Named("copper-" + kind)!.Harm, $"A {kind} of bronze does more than one of copper.");
        Check.That(Blows.Named("copper-sword")!.Harm > Blows.Named("stone-sword")!.Harm, "And a sword of copper more than one of stone.");
        Check.That(Shots.Named("bronze-arrow")!.Harm > Shots.Named("copper-arrow")!.Harm && Shots.Named("copper-arrow")!.Harm > Shots.Named("arrow")!.Harm, "The same for bows.");
    }

    [Test]
    public static void EachIsDrawnInEveryWayItIsHeld()
    {
        for (int k = 0; k < 2 * Items.ArmKinds; k++)
        {
            ushort item = (ushort)(Items.FirstArm + k);
            string name = Items.Of(item).Name;
            Check.That(ToolArt.Paint(item) is { Width: 16, Height: 16 }, $"The {name} has a picture for the bag.");
            for (int way = 0; way < ToolArt.Ways; way++)
            {
                PixelCanvas turned = ToolArt.Turned(item, way)!;
                int seen = turned.Pixels.ToArray().Count(p => p >> 24 != 0);
                Check.That(seen > 30, $"The {name} is seen whichever way it points ({way}: {seen} pixels).");
            }
            bool over = Items.ArmOf(item) is (5 or 6, _);
            for (int place = 0; place < 5; place++) Check.Equal(over, ToolArt.Chopped(item, true, place) != null && ToolArt.Chopped(item, false, place) != null, $"The {name} is {(over ? "" : "not ")}swung over the head.");
        }
    }

    // Puts a whole set on.
    static Play Wearing(Play play, params ushort[] pieces)
    {
        foreach (ushort item in pieces)
            for (int i = Bag.FirstGear; i < Bag.AllSlots; i++)
                if (play.Player.Bag[i].IsEmpty && Bag.Fits(i, new ItemStack(item, 1))) { play.Player.Bag.Put(i, new ItemStack(item, 1)); break; }
        return play;
    }

    [Test]
    public static void TheMinersSetDigsFasterAndFindsMoreOre()
    {
        int Strokes(bool set, out int ore)
        {
            Play play = Broad().Give(Items.CopperPick).Hold(Items.CopperPick);
            if (set) Wearing(play, Items.LampCap, Items.LampJacket, Items.CopperBoots);
            Check.Equal(set, play.Player.Bag.WornSet?.Name == "miner", "All three pieces make the miner's set.");
            int strokes = 0;
            play.World.SetTile(TileLayer.Wall, 10, 7, Tiles.DeeprockWall);
            play.PointAt(10, 7).Use();
            play.Session.Sounds.Heard += sound => { if (sound.Name == "swing.light") strokes++; };
            play.Step(7);
            play.Use(false).Step(0.5);
            // And a block of ore, the same luck for both.
            ushort vein = Tiles.Named("stone-copper-wall")!.Id;
            play = Broad(7);
            if (set) Wearing(play, Items.LampCap, Items.LampJacket, Items.CopperBoots);
            play.World.SetTile(TileLayer.Wall, 10, 7, vein);
            while (play.World.GetTile(TileLayer.Wall, 10, 7) == vein) play.Session.Digging.Strike(10, 7, 240);
            ore = play.Session.Drops.All.Where(d => d.Item == Items.CopperOre).Sum(d => d.Count);
            return strokes;
        }
        int plain = Strokes(false, out int few), worn = Strokes(true, out int many);
        Check.Near(1.25, worn / (double)plain, 0.07, $"With the miner's set one digs a quarter faster ({plain} strokes in seven seconds, {worn} with it).");
        Check.Equal(few + 1, many, "And a block of ore gives one piece more.");
    }

    [Test]
    public static void TheFirstBlowGlancesOffTheGuard()
    {
        Play play = Wearing(Broad(), Items.OwlHelmet, Items.FeatherMail, Items.BronzeGreaves);
        play.Ticks(2);
        Check.Equal("guard", play.Player.Bag.WornSet?.Name ?? "", "All three pieces make the guard's set.");
        Mob mob = Stands(play, 9.5, 7.5);
        double had = play.Player.Health;
        int glanced = 0;
        play.Session.Fighting.Landed += hit => glanced += hit.Glanced ? 1 : 0;
        bool Hits() => play.Session.Fighting.Land(play.Player, new Hit(20, 0, 0, mob));
        Check.That(Hits() && play.Player.Health == had && glanced == 1, "The first blow does no harm.");
        play.Session.Mobs.LetGo(mob);
        play.Step(0.8);
        Check.That(Hits() && play.Player.Health < had && glanced == 1, "The second does.");
        play.Step(Player.SoreFor + 0.2);
        had = play.Player.Health;
        Check.That(Hits() && play.Player.Health == had && glanced == 2, "Once nothing has struck them for a while, the next glances off again.");
    }
}
