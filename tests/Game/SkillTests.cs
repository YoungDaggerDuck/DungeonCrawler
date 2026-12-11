// The skills (decision 0035): experience comes from doing each thing, a level from the experience as the table
// says, and each level a little more of what the skill does; a level gained is told; and it is all saved and
// hashed. The page that shows them is drawn by SkillsView and swapped in by the interface (InterfaceTests).

using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class SkillTests
{
    // An earth wall east of the player, and the hall's stone walls round them.
    static readonly TextMap Room = new(
        "########",
        "#......#",
        "#..@e..#",
        "#......#",
        "########");

    // A long hall to walk, shoot and fight in.
    static readonly TextMap Hall = new(
        "##############################",
        "#............................#",
        "#.@..........................#",
        "#............................#",
        "##############################");

    [Test]
    public static void ALevelComesFromExperienceAsTheTableSays()
    {
        Check.Equal(0, Skills.ExperienceFor(1), "Level 1 takes no experience.");
        Check.Equal(10, Skills.ExperienceFor(2), "Level 2 takes 10.");
        Check.Equal(30, Skills.ExperienceFor(3), "Level 3 takes 30.");
        Check.Equal(100, Skills.ExperienceFor(5), "Level 5 takes 100.");
        Check.Equal(450, Skills.ExperienceFor(10), "Level 10 takes 450.");
        for (int level = 1; level < Skills.MostLevel; level++)
        {
            int at = Skills.ExperienceFor(level + 1);
            Check.Equal(level, Skills.LevelOf(at - 1), $"One short of level {level + 1}'s experience is still level {level}.");
            Check.Equal(level + 1, Skills.LevelOf(at), $"Level {level + 1}'s experience is level {level + 1}.");
        }
        Check.Equal(Skills.MostLevel, Skills.LevelOf(int.MaxValue / 2), "No experience goes past the most level.");
        Check.Near(1.16, Skills.Times(Skill.Digging, 5), 1e-9, "Digging at level 5 takes 16% more from a tile.");
        Check.Near(1.12, Skills.Times(Skill.Melee, 5), 1e-9, "Melee at level 5 harms 12% more.");
        Check.Near(1.12, Skills.Times(Skill.Ranged, 5), 1e-9, "Ranged at level 5 harms 12% more.");
        Check.Near(1.04, Skills.Times(Skill.Walking, 5), 1e-9, "Walking at level 5 is 4% faster.");
        Check.Equal(1.0, Skills.Times(Skill.Digging, 1), "Level 1 gives nothing more.");
    }

    // Digs the earth wall east of the player with the wooden pick until it breaks, and says how many strikes it took.
    static int DigTheEarthWall(Play play)
    {
        int strikes = 0;
        double left = 1;
        play.Hold(Items.WoodPick).PointAt(4, 2).Use();
        for (int tick = 0; tick < 600 && play.World.IsWall(4, 2); tick++)
        {
            play.Step(GameSession.Tick);
            double now = play.Session.Digging.HealthLeft(4, 2);
            if (now < left - 1e-9 || !play.World.IsWall(4, 2)) strikes++;
            left = now;
        }
        play.Use(false).Step(GameSession.Tick);
        return strikes;
    }

    [Test]
    public static void EachStrikeThatHurtsATileTeachesDigging()
    {
        // Earth: 150 health, 1 threshold; the wooden pick's 50 harm takes 49 a strike: four strikes break it.
        var play = new Play(Room).Give(Items.WoodPick);
        int strikes = DigTheEarthWall(play);
        Check.Equal(4, strikes, "At level 1 the earth wall takes four strikes.");
        Check.Equal(4, play.Player.ExperienceIn(Skill.Digging), "Each strike that hurt or broke it gave one experience in digging.");

        // A strike the tool is too weak for teaches nothing: stone wants 81 and the pick gives 50.
        play.Stand(1.5, 2.5).Hold(Items.WoodPick).PointAt(0, 2).Use().Step(1).Use(false).Step(GameSession.Tick);
        Check.That(play.World.IsWall(0, 2), "The stone wall stands.");
        Check.Equal(4, play.Player.ExperienceIn(Skill.Digging), "Striking stone in vain teaches nothing.");
    }

    [Test]
    public static void ALevelOfDiggingTakesMoreFromATile()
    {
        // At level 5, a strike takes 49 × 1.16 = 57 of the earth's 150: three strikes break it.
        var play = new Play(Room).Give(Items.WoodPick);
        play.Player.Train(Skill.Digging, Skills.ExperienceFor(5));
        Check.Equal(5, play.Player.LevelIn(Skill.Digging), "Trained to level 5.");
        play.Hold(Items.WoodPick).PointAt(4, 2).Use();
        play.StepUntil(() => play.Session.Digging.HealthLeft(4, 2) < 1, 2);
        Check.Near((150 - 57) / 150.0, play.Session.Digging.HealthLeft(4, 2), 1e-9, "One strike takes 57 of its 150.");
        play.Use(false).Step(0.5);
        var again = new Play(Room).Give(Items.WoodPick);
        again.Player.Train(Skill.Digging, Skills.ExperienceFor(5));
        Check.Equal(3, DigTheEarthWall(again), "Three strikes break it.");
    }

    [Test]
    public static void ABlowOrAShotThatLandsTeachesMeleeOrRanged()
    {
        var play = new Play(Hall).Give(Items.WoodSword).Give(Items.WoodBow);
        Mob near = play.Spawn(Creatures.Mossback, 3.7, 2.5);
        play.Hold(Items.WoodSword).AimAt(3.7, 2.5).Use().Step(GameSession.Tick).Use(false);
        Check.That(play.StepUntil(() => near.Health < near.MaxHealth, 1), "The blow lands on the mossback.");
        Check.Equal(Skills.MeleeExperience, play.Player.ExperienceIn(Skill.Melee), "A blow that lands on one creature teaches melee its experience.");
        Check.Equal(0, play.Player.ExperienceIn(Skill.Ranged), "And teaches ranged nothing.");

        var archer = new Play(Hall).Give(Items.WoodSword).Give(Items.WoodBow);
        Mob far = archer.Spawn(Creatures.Mossback, 8.5, 2.5);
        archer.Hold(Items.WoodBow).AimAt(8.5, 2.5).Use().Step(GameSession.Tick).Use(false);
        Check.That(archer.StepUntil(() => far.Health < far.MaxHealth, 3), "The arrow lands on the mossback.");
        Check.Equal(Skills.RangedExperience, archer.Player.ExperienceIn(Skill.Ranged), "A shot that lands teaches ranged its experience.");
        Check.Equal(0, archer.Player.ExperienceIn(Skill.Melee), "And teaches melee nothing.");
    }

    [Test]
    public static void WalkingTeachesWalkingATileAtATimeAndALevelWalksFaster()
    {
        var play = new Play(Hall);
        double from = play.Player.Body.X;
        play.Walk(1, 0).Step(1.5).Walk(0, 0).Step(1);
        double gone = play.Player.Body.X - from;
        Check.That(gone > 5 * World.TS, $"The player walked some way east ({gone / World.TS:0.0} tiles).");
        Check.Equal((int)Math.Floor(gone / World.TS + 1e-9), play.Player.ExperienceIn(Skill.Walking), "One experience in walking for each whole tile walked.");

        // At level 11 walking is 10% faster: in the same time, a tenth further, near enough.
        double Walked(int level)
        {
            var walker = new Play(Hall);
            walker.Player.Train(Skill.Walking, Skills.ExperienceFor(level));
            double start = walker.Player.Body.X;
            walker.Walk(1, 0).Step(1.0);
            return walker.Player.Body.X - start;
        }
        double ratio = Walked(11) / Walked(1);
        Check.That(ratio > 1.08 && ratio < 1.12, $"At level 11 a second's walk goes a tenth further than at level 1 ({ratio:0.000} times).");
    }

    [Test]
    public static void ALevelGainedIsToldOnce()
    {
        var play = new Play(Room);
        int Told() => play.Notes.Count(n => n.Kind == NoteKind.LevelUp);
        play.Player.Train(Skill.Digging, 9);
        Check.Equal(0, Told(), "Nine experience is still level 1: nothing is told.");
        play.Player.Train(Skill.Digging, 1);
        Check.Equal(1, Told(), "The tenth makes level 2, and it is told.");
        Check.Equal("Digging is now level 2.", play.Notes.Last(n => n.Kind == NoteKind.LevelUp).Text, "In a sentence that names the skill and the level.");
        play.Player.Train(Skill.Digging, 0);
        play.Player.Train(Skill.Digging, -5);
        Check.Equal(10, play.Player.ExperienceIn(Skill.Digging), "Nothing, or less than nothing, teaches nothing.");
        play.Player.Train(Skill.Digging, 1000);
        Check.Equal(2, Told(), "A great deal at once is told once, at the level it reaches.");
        Check.Equal($"Digging is now level {play.Player.LevelIn(Skill.Digging)}.", play.Notes.Last(n => n.Kind == NoteKind.LevelUp).Text, "Naming that level.");
    }

    [Test]
    public static void SkillsAreSavedAndHashed()
    {
        var trained = new Play(Hall);
        trained.Player.Train(Skill.Ranged, 37);
        trained.Walk(1, 0).Step(0.3).Walk(0, 0).Step(GameSession.Tick);
        var untrained = new Play(Hall);
        untrained.Walk(1, 0).Step(0.3).Walk(0, 0).Step(GameSession.Tick);
        Check.That(trained.Session.Hash() != untrained.Session.Hash(), "Experience is in the session's hash.");

        SavedWorld saved = WorldJson.Read(WorldJson.Write(trained.Session, 1, Plan.GenVersion, "a test"));
        PlayerState kept = trained.Player.Keep();
        Check.Equal(37, saved.Player.Experience[(int)Skill.Ranged], "Experience in ranged is saved.");
        Check.Equal(kept.Experience[(int)Skill.Walking], saved.Player.Experience[(int)Skill.Walking], "And in walking.");
        Check.Equal(kept.Walked, saved.Player.Walked, "And how far it has walked towards the next, to the bit.");
    }
}
