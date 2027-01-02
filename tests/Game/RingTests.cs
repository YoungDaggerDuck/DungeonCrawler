// What is made at the jeweller's bench (decision 0205; Game.Content's GemRings.cs, Items.Rings.cs): twenty-eight rings, one to a gem and a metal, each with its picture, its recipe and one line that says what it does; two worn at a time in slots of their own, and what they give added up; what
// each of the seven does, measured by playing it; the charm that draws what is dropped; and the compass, whose needle points where one has said home is.

using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Ui;
using Game.Worlds;

namespace Tests.Game;

public static class RingTests
{
    const int TS = World.TS;

    static int Gem(RingGift gift) => Array.FindIndex(GemRings.All, r => r.Gift == gift);

    // A broad floor, the player in its middle, looking east.
    static Play Broad(int seed = 1)
    {
        string[] map = [.. Enumerable.Range(0, 15).Select(y => string.Concat(Enumerable.Range(0, 25).Select(x => x is 0 or 24 || y is 0 or 14 ? '#' : ',')))];
        return new Play(new TextMap(map), seed).Stand(8.5, 7.5);
    }

    static Play Wearing(Play play, RingGift gift, params Metal[] bands)
    {
        for (int i = 0; i < bands.Length; i++) play.Player.Bag.Put(Bag.FirstRingSlot + i, new ItemStack(GemRings.Of(Gem(gift), bands[i]), 1));
        return play;
    }

    // Somebody with a great deal of health, who is put back where they stood before each blow.
    static Mob Stands(Play play, double x, double y)
    {
        Mob mob = play.Spawn(Creatures.Mossback, x, y);
        mob.Health = mob.MaxHealth = 1e6;
        return mob;
    }

    static double Lost(Mob mob) => mob.MaxHealth - mob.Health;

    // What one blow of a stone sword does to whoever stands before the player.
    static double Blow(Play play)
    {
        Mob mob = Stands(play, 9.7, 7.5);
        play.Session.Fighting.Gather();
        play.Session.Fighting.Blow(play.Player, Blows.Named("stone-sword")!, 1, 0);
        double lost = Lost(mob);
        mob.Health = 0;
        play.Step(1);
        return lost;
    }

    // What one shot of a kind does.
    static double Shot(Play play, string kind)
    {
        Mob mob = Stands(play, 10.5, 7.5);
        play.Session.Flight.Loose(Shots.Named(kind)!, play.Player, play.Player.Body.X, play.Player.Body.Y, 1, 0);
        play.StepUntil(() => Lost(mob) > 0, 3);
        return Lost(mob);
    }

    [Test]
    public static void ThereIsARingForEachGemInEachMetal()
    {
        ItemKind[] rings = [.. Items.All.Where(i => i.Wear == Wear.Ring && GemRings.At(i.Id) != null)];
        Check.Equal(Gems.Count * Items.Metals, rings.Length, "Seven gems in four metals are twenty-eight rings.");
        var pictures = new HashSet<string>();
        foreach (ItemKind ring in rings)
        {
            (int gem, Metal metal) = GemRings.At(ring.Id)!.Value;
            RecipeKind recipe = Recipes.Named(ring.Name)!;
            Check.That(recipe.Station == "jewellers-bench" && recipe.Needs.Contains((Gems.Names[gem], 1)) && recipe.Needs.Contains((Items.NameOf(metal) + "-bar", 2)), $"{ring.Title} is made at the jeweller's bench, of its gem and two bars of its metal.");
            Check.That(ring.Says.Length > 0 && !ring.Says.Contains('{'), $"{ring.Title} says what it does: {ring.Says}.");
            var picture = ItemArt.Paint(ring.Id);
            Check.That(picture.Width <= 16 && picture.Height <= 16 && pictures.Add(string.Concat(Enumerable.Range(0, picture.Width * picture.Height).Select(i => picture.GetPixel(i % picture.Width, i / picture.Width).ToString()))), $"{ring.Title} has a picture of its own.");
        }
        foreach (RingKind kind in GemRings.All)
            for (int m = 1; m < Items.Metals; m++)
                Check.That(kind.Gift == RingGift.Mends ? kind.Much[m] < kind.Much[m - 1] : kind.Much[m] > kind.Much[m - 1], $"Each metal is better than the one before it ({kind.Gift}).");
    }

    [Test]
    public static void TwoAreWornInSlotsOfTheirOwnAndAddUp()
    {
        Bag bag = Broad().Player.Bag;
        ushort ruby = GemRings.Of(Gem(RingGift.Melee), Metal.Copper);
        Check.Equal(2, Bag.GearWear.Count(w => w == Wear.Ring), "Two slots are for rings.");
        Check.Equal(Bag.PastGear - 2, Bag.FirstRingSlot, "They are the last of the gear's.");
        static bool Fits(int slot, ushort item) => Bag.Fits(slot, new ItemStack(item, 1));
        Check.That(Fits(Bag.FirstRingSlot, ruby) && Fits(Bag.FirstRingSlot + 1, ruby), "A ring goes into either.");
        Check.That(!Fits(Bag.FirstRingSlot, Items.LodeCharm) && !Fits(Bag.FirstGear + 3, ruby), "Nothing else goes there, and a ring goes nowhere else that is worn.");
        Check.Equal(0.0, bag.FromRings(RingGift.Melee), "With none worn they give nothing.");
        bag.Put(Bag.FirstRingSlot, new ItemStack(ruby, 1));
        bag.Put(Bag.FirstRingSlot + 1, new ItemStack(GemRings.Of(Gem(RingGift.Melee), Metal.Steel), 1));
        Check.Near(0.35, bag.FromRings(RingGift.Melee), 1e-9, "A ruby in copper and one in steel are 10 and 25 per cent more.");
        bag.Put(3, new ItemStack(ruby, 1));
        Check.Near(0.35, bag.FromRings(RingGift.Melee), 1e-9, "One that lies in the bag gives nothing.");
    }

    [Test]
    public static void RubyIsForBlowsEmeraldForShotsAndAmethystForWands()
    {
        double blow = Blow(Broad()), arrow = Shot(Broad(), "arrow"), seed = Shot(Broad(), "star-calf");
        Check.That(blow > 0 && arrow > 0 && seed > 0, $"A blow, an arrow and a wand's star all harm ({blow:0.0}, {arrow:0.0}, {seed:0.0}).");
        foreach ((RingGift gift, string name) in new[] { (RingGift.Melee, "ruby"), (RingGift.Ranged, "emerald"), (RingGift.Magic, "amethyst") })
        {
            double Share(double with, double without) => with / without - 1;
            double b = Share(Blow(Wearing(Broad(), gift, Metal.Steel)), blow), a = Share(Shot(Wearing(Broad(), gift, Metal.Steel), "arrow"), arrow), w = Share(Shot(Wearing(Broad(), gift, Metal.Steel), "star-calf"), seed);
            Check.Near(gift == RingGift.Melee ? 0.25 : 0, b, 0.002, $"What a steel ring with a {name} adds to a blow.");
            Check.Near(gift == RingGift.Ranged ? 0.25 : 0, a, 0.002, $"What it adds to an arrow ({name}).");
            Check.Near(gift == RingGift.Magic ? 0.25 : 0, w, 0.002, $"What it adds to a wand's star ({name}).");
        }
        Check.Equal("hex, goblin-fire, cold-flame, candle-flame, own-hex, bloom-seed, leaf, star-calf, small-light, spark, bubble, dust-devil, gong-ring, opal-light, opal-red, opal-blue, opal-green, opal-gold, opal-violet",
            string.Join(", ", Shots.All.Where(k => k.Magic).Select(k => k.Name)), "These shots are magic: what the three wands and a hexer's staff loose, what a hexer, a goblin witch and two of the wraiths throw, and what is cast with the arms of decision 0285 (an opal staff throws any of five).");
    }

    [Test]
    public static void TopazMakesOneHitInSoManyCountDouble()
    {
        Play play = Wearing(Broad(), RingGift.Twice, Metal.Steel, Metal.Steel);
        double untrained = Blow(Broad()) / play.Player.Times(Skill.Melee);
        int twice = 0;
        const int times = 400;
        Mob mob = Stands(play, 9.7, 7.5);
        (double x, double y) = (mob.Body.X, mob.Body.Y);
        for (int k = 0; k < times; k++)
        {
            double was = mob.Health, plain = untrained * play.Player.Times(Skill.Melee);
            (mob.Body.X, mob.Body.Y, mob.SafeFor) = (x, y, 0);
            play.Session.Fighting.Gather();
            play.Session.Fighting.Blow(play.Player, Blows.Named("stone-sword")!, 1, 0);
            double lost = was - mob.Health;
            Check.That(lost > 0.8 * plain && lost < 1.25 * plain || lost > 1.7 * plain && lost < 2.4 * plain, $"A hit counts once, or twice before the armour takes its share, never anything else ({lost:0.00} against {plain:0.00}).");
            if (lost > 1.5 * plain) twice++;
        }
        Check.That(twice > 0.40 * times - 40 && twice < 0.40 * times + 40, $"With two of steel four hits in ten count double ({twice} of {times}).");
        // Nobody without one asks for that chance, or every fight there was would go otherwise.
        double Next(Play one)
        {
            Blow(one);
            return one.Session.Random.Between(0.0, 1.0);
        }
        Check.Equal(Next(Broad()), Next(Wearing(Broad(), RingGift.Ranged, Metal.Steel)), "Without a topaz a blow draws no more chance than it did.");
    }

    [Test]
    public static void AquamarineGivesHeartsBackInAFightToo()
    {
        Play play = Wearing(Broad(), RingGift.Mends, Metal.Steel);
        play.Player.Health = 40;
        play.Step(9.5);
        Check.Near(40, play.Player.Health, 1e-9, "Not before its ten seconds are up.");
        play.Step(1);
        Check.Near(50, play.Player.Health, 1e-9, "Then a heart comes back.");
        for (int k = 0; k < 10; k++)
        {
            // Struck now and then all the while.
            double was = play.Player.Health;
            play.Session.Fighting.Land(play.Player, new Hit { Harm = 1, Slight = true });
            Check.That(play.Player.Health < was, "They are struck.");
            play.Step(1);
        }
        Check.That(play.Player.Health > 50 - 10 + 5, $"Struck each second, they have had one more all the same ({play.Player.Health:0.0}).");
        Play two = Wearing(Broad(), RingGift.Mends, Metal.Copper, Metal.Copper);
        two.Player.Health = 40;
        two.Step(10.1);
        Check.Near(50, two.Player.Health, 1e-9, "Two of copper, twenty seconds each, are one every ten.");
        two.Player.Health = two.Player.MaxHealth;
        two.Step(9);
        two.Player.Health -= 30;
        two.Step(5);
        Check.Near(two.Player.MaxHealth - 30, two.Player.Health, 1e-9, "In full health nothing is gathered for later.");
    }

    [Test]
    public static void SapphireFillsGlowFaster()
    {
        double Filled(Play play)
        {
            play.Command("/glow 1");
            double was = play.Player.Glow;
            play.Step(6);
            return play.Player.Glow - was;
        }
        double plain = Filled(Broad()), with = Filled(Wearing(Broad(), RingGift.Glow, Metal.Steel));
        Check.That(plain > 0, $"Glow comes back by itself ({plain:0.0} in six seconds).");
        Check.Near(1.70, with / plain, 0.03, $"With a sapphire in steel it does seven tenths faster ({with:0.0}).");
    }

    [Test]
    public static void MoonstoneIsHeartsForAsLongAsItIsWorn()
    {
        Play play = Broad();
        double most = play.Player.MaxHealth;
        Wearing(play, RingGift.Hearts, Metal.Steel, Metal.Copper).Step(0.1);
        Check.Near(most + 5 * Player.PerHeart, play.Player.MaxHealth, 1e-9, "A moonstone in steel and one in copper are five hearts more.");
        Check.Near(most, play.Player.Health, 1e-9, "They come empty.");
        play.Player.Health = play.Player.MaxHealth;
        SavedWorld saved = WorldJson.Read(WorldJson.Write(play.Session, 1, Plan.GenVersion, "a test"));
        Play again = Broad();
        again.Player.Resume(saved.Player);
        Check.Near(play.Player.MaxHealth, again.Player.MaxHealth, 1e-9, "Saved and loaded with them on, the hearts are there from the first moment.");
        Check.Near(play.Player.Health, again.Player.Health, 1e-9, "And what is in them.");
        play.Player.GiveHearts(1);
        Check.Near(most + 6 * Player.PerHeart, play.Player.MaxHealth, 1e-9, "One given for good is one more beside them.");
        play.Player.Bag.Put(Bag.FirstRingSlot, ItemStack.Empty);
        play.Step(0.1);
        Check.Near(most + 2 * Player.PerHeart, play.Player.MaxHealth, 1e-9, "With the ring off, its hearts are gone.");
        Check.That(play.Player.Health <= play.Player.MaxHealth, "And what was in them.");

        // They are shown: more than one row holds go into a second, and what is under the hearts moves down.
        Layout layout = Layout.For(1280, 720);
        double glow = layout.Droplets.Y, friend = layout.Friend.Y;
        layout.HeartsShown = VitalsView.HeartsFor(most + 8 * Player.PerHeart);
        Check.Equal(18, layout.HeartsShown, "Two moonstones in steel make eighteen hearts of ten.");
        Check.That(layout.HeartCell(11).Y == layout.HeartCell(0).Y && layout.HeartCell(12).Y > layout.HeartCell(0).Y && layout.HeartCell(12).X == layout.HeartCell(0).X, "The thirteenth begins a second row.");
        Check.That(layout.Droplets.Y > glow && layout.Friend.Y > friend && layout.HeartCell(17).Bottom <= layout.Droplets.Y, "And the droplets are under both.");
    }

    [Test]
    public static void ACompassPointsWhereOneHasSaidHomeIs()
    {
        Play play = Broad().Give(Items.Compass).Hold(Items.Compass);
        Check.Equal(play.Player.Wake, play.Player.Home, "Until it is told, home is where they began.");
        play.Stand(14.5, 4.5).PointAt(16, 4).Use().Step(0.6);
        Check.Equal((14.5 * TS, 4.5 * TS), play.Player.Home, "Used, home is where they stand.");
        Check.Equal(1, play.Notes.Count(n => n.Kind == NoteKind.Told), "They are told once, however long the button is held.");
        SavedWorld saved = WorldJson.Read(WorldJson.Write(play.Session, 1, Plan.GenVersion, "a test"));
        Play again = Broad();
        again.Player.Resume(saved.Player);
        Check.Equal(play.Player.Home, again.Player.Home, "It is saved.");
        for (int way = 0; way < 16; way++)
            Check.That(way == 0 || !Same(ItemArt.Pointing(way), ItemArt.Pointing(0)), $"The needle's picture {way} sixteenths round is one of its own.");
    }

    static bool Same(global::Engine.Graphics.PixelCanvas a, global::Engine.Graphics.PixelCanvas b)
    {
        for (int y = 0; y < a.Height; y++)
            for (int x = 0; x < a.Width; x++)
                if (a.GetPixel(x, y) != b.GetPixel(x, y)) return false;
        return true;
    }

    [Test]
    public static void TheCharmDrawsWhatLiesWithinSixTiles()
    {
        double Off(bool charm)
        {
            Play play = Broad();
            if (charm) play.Player.Bag.Put(Bag.FirstGear + 3, new ItemStack(Items.LodeCharm, 1));
            play.Session.Drops.Spawn(Items.Stone, 1, 13.5 * TS, 7.5 * TS);
            play.Step(4);
            return play.Player.Bag.CountOf(Items.Stone);
        }
        Check.Equal(0.0, Off(false), "A stone five tiles off stays where it lies.");
        Check.Equal(1.0, Off(true), "With the charm of lodestone on, it comes.");
    }

    [Test]
    public static void WhatARingGathersIsSavedAndHashed()
    {
        Play play = Wearing(Broad(), RingGift.Mends, Metal.Iron);
        play.Player.Health = 40;
        play.Step(5);
        Play other = Wearing(Broad(), RingGift.Mends, Metal.Iron);
        other.Player.Health = 40;
        other.Step(5);
        Check.Equal(other.Session.Hash(), play.Session.Hash(), "The same play is the same to the bit.");
        SavedWorld saved = WorldJson.Read(WorldJson.Write(play.Session, 1, Plan.GenVersion, "a test"));
        Check.That(saved.Player.RingMending is > 0.3 and < 0.5, $"Five seconds of twelve are gathered, and saved ({saved.Player.RingMending:0.00}).");
    }
}
