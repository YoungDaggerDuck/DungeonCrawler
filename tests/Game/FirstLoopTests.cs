// The first loop of gathering and making (decision 0037): roots cut for wood, loose stones taken up by hand, a
// workbench that stops feet and not shots, a stone pick that breaks the stone a wooden pick rings off, and
// rimstone past the first area that rings off the stone pick too.
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class FirstLoopTests
{
    const int TS = World.TS;

    static readonly TextMap Cave = new(
        "eeeeeeeeeeee",
        "e@.r....o..e",
        "e........#.e",
        "e...%%.....e",
        "e....O.....e",
        "eeeeeeeeeeee");

    [Test]
    public static void AWoodenPickCutsRootsForWood()
    {
        var play = new Play(Cave).Give(Items.WoodPick).Hold(Items.WoodPick);
        Check.That(Tiles.Of(Tiles.Roots).Flat && !Tiles.Of(Tiles.Roots).Blocks, "Roots lie flat and block nothing.");
        play.Stand(2.5, 1.5).PointAt(3, 1).Use().Step(GameSession.Tick);
        Check.Equal(Tiles.RootStump, play.World.GetTile(TileLayer.Object, 3, 1), "One strike of a wooden pick cuts the roots, and leaves their stump (decision 0066).");
        Drop wood = play.Session.Drops.All.Single();
        int cut = wood.Count;
        Check.That(wood.Item == Items.Wood && cut is 2 or 3, $"They leave two or three wood: {cut}.");
        play.Use(held: false);
        Check.That(play.StepUntil(() => play.Player.Bag.CountOf(Items.Wood) == cut, 3), "Which are taken up.");

        // Bare hands do it too, at twenty strikes.
        var bare = new Play(Cave).HoldNothing().Stand(2.5, 1.5).PointAt(3, 1).Use();
        int strikes = 0;
        bare.Session.Sounds.Heard += sound => { if (sound.Name is "dig.wood" or "break.wood") strikes++; };
        Check.That(bare.StepUntil(() => bare.World.GetTile(TileLayer.Object, 3, 1) == Tiles.RootStump, 20), "Bare hands cut roots in the end.");
        Check.Equal(20, strikes, "At a strike of 2 against their health of 40.");
    }

    [Test]
    public static void BareHandsTakeLooseStones()
    {
        var play = new Play(Cave).HoldNothing();
        Check.That(Tiles.Of(Tiles.LooseStones).Flat && !Tiles.Of(Tiles.LooseStones).Blocks, "Loose stones lie flat and block nothing.");
        play.Stand(7.5, 1.5).PointAt(8, 1).Use().Step(GameSession.Tick);
        Check.Equal(Tiles.StoneChips, play.World.GetTile(TileLayer.Object, 8, 1), "One strike of bare hands takes up loose stones, and leaves chips (decision 0066).");
        Check.Equal((Items.Stone, 1), (play.Session.Drops.All.Single().Item, play.Session.Drops.All.Single().Count), "They leave one stone.");
        play.Use(held: false);
        Check.That(play.StepUntil(() => play.Player.Bag.CountOf(Items.Stone) == 1, 3), "Which is taken up.");
        Check.Equal(Tiles.LooseStones, play.World.GetTile(TileLayer.Object, 5, 4), "Loose stones lie on slate too.");
        Check.Equal(Tiles.StoneGround, play.World.GetTile(TileLayer.Ground, 5, 4), "On its own ground.");
    }

    [Test]
    public static void TheStonePickDigsStoneInEightStrikesAndRingsOffRimstone()
    {
        // The wooden pick still rings off stone: the first playable is as it was.
        var wooden = new Play(Cave).Give(Items.WoodPick).Hold(Items.WoodPick).Stand(8.5, 1.5).PointAt(9, 2).Use();
        wooden.Step(1);
        Check.Equal(Tiles.StoneWall, wooden.World.GetTile(TileLayer.Wall, 9, 2), "A wooden pick does nothing to stone.");
        Check.That(wooden.Notes.Any(n => n.Kind == NoteKind.TooHard), "It is too hard for it.");

        var play = new Play(Cave).Give(Items.StonePick).Hold(Items.StonePick).Stand(8.5, 1.5).PointAt(9, 2).Use();
        int hurt = 0, broke = 0;
        play.Session.Sounds.Heard += sound => { if (sound.Name == "dig.stone") hurt++; else if (sound.Name == "break.stone") broke++; };
        Check.That(play.StepUntil(() => !play.World.IsWall(9, 2), 5), "A stone pick breaks stone.");
        Check.Equal((7, 1), (hurt, broke), "In eight strikes: seven that hurt it, and one that breaks it (140 less the threshold of 81, against 445).");
        Check.Equal(Items.Stone, play.Session.Drops.All.Single().Item, "And the stone is left.");

        // Earth takes two strikes of it.
        var earth = new Play(Cave).Give(Items.StonePick).Hold(Items.StonePick).Stand(1.5, 2.5).PointAt(0, 2).Use();
        int earthStrikes = 0;
        earth.Session.Sounds.Heard += sound => { if (sound.Name is "dig.earth" or "break.earth") earthStrikes++; };
        Check.That(earth.StepUntil(() => !earth.World.IsWall(0, 2), 3) && earthStrikes == 2, $"A stone pick breaks earth in two strikes ({earthStrikes}).");

        // Rimstone is harder than it can strike.
        var rim = new Play(Cave).Give(Items.StonePick).Hold(Items.StonePick).Stand(3.5, 3.5).PointAt(4, 3).Use();
        rim.Step(1);
        Check.Equal(Tiles.RimstoneWall, rim.World.GetTile(TileLayer.Wall, 4, 3), "A stone pick does nothing to rimstone.");
        Check.That(rim.Notes.Any(n => n.Kind == NoteKind.TooHard && n.Text == "Too hard for the stone pick."), "And the player is told it is too hard.");
        // The next pick opens it (decision 0184), and nothing but a pick of metal does.
        Check.Equal("copper-pick, bronze-pick, iron-pick, steel-pick, powder-pick", string.Join(", ", Items.All.Where(i => i.Harm > Tiles.Of(Tiles.RimstoneWall).Threshold).Select(i => i.Name)), "Of all there is, five picks break rimstone: the first area stays closed until one has the first of them.");
        // (The fifth only whoever digs in the harder rock has, far outside it: decision 0284.)
        Check.That(Rares.All.Single(static r => r.Item == "powder-pick").From.All(static who => Spawns.All.Where(line => line.Creature == who || line.With == who).All(static line => line.Biome is "slate-hollows" or "deeprock-hollows")), "Nobody round home has a powder pick.");
        var copper = new Play(Cave).Give(Items.CopperPick).Hold(Items.CopperPick).Stand(3.5, 3.5).PointAt(4, 3).Use();
        Check.That(copper.StepUntil(() => !copper.World.IsWall(4, 3), 6), "A copper pick breaks rimstone.");
    }

    [Test]
    public static void AWorkbenchStopsFeetAndNotShots()
    {
        var play = new Play(Cave).Give(Items.Workbench).Hold(Items.Workbench).Stand(4.5, 2.5).PointAt(6, 2).Use();
        play.Step(GameSession.Tick);
        Check.Equal(Tiles.Workbench, play.World.GetTile(TileLayer.Object, 6, 2), "A workbench is set down where the player points.");
        Check.Equal(0, play.Player.Bag.CountOf(Items.Workbench), "And leaves the bag.");
        play.Use(held: false).Walk(1, 0).Step(1.5);
        Check.That(play.Player.Body.X < 6 * TS, "A workbench stops the player walking into it.");

        play.Stand(4.5, 2.5).Give(Items.WoodBow).Hold(Items.WoodBow).AimAt(10.5, 2.5).Walk(0, 0).Use().Step(GameSession.Tick);
        play.Use(held: false);
        Shot arrow = play.Session.Flight.All.Single();
        Check.That(play.StepUntil(() => !play.Session.Flight.All.Contains(arrow) || arrow.X > 7 * TS, 2) && arrow.X > 7 * TS, "An arrow flies over it, as over a fence.");
    }
}
