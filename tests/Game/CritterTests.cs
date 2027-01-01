// Critters (decision 0074): harmless creatures of natural places. They are hostile to none and none to them, never
// notice or chase, only wander, keeping to their grounds; a motewing flies over water and fences, a mudhop does not.

using Engine;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class CritterTests
{
    const int TS = World.TS;

    // A field of one ground with earth round it, the player at its west edge.
    static string[] Field(char ground, int wide = 30, int high = 20)
    {
        var rows = new string[high];
        for (int y = 0; y < high; y++)
            rows[y] = y < 3 || y >= high - 3 ? new string('.', wide) : "..." + new string(ground, wide - 6) + "...";
        rows[high / 2] = "@" + rows[high / 2][1..];
        return rows;
    }

    [Test]
    public static void ACritterIsNeverHitNeverChasesAndKeepsToItsGround()
    {
        // A sword swung through a mudhop lands nothing, takes nothing and trains nothing. (A motewing is an insect, and a blade is its end: decision 0270, NetTests.)
        var play = new Play(new TextMap(Field('_'))).Give(Items.StoneSword);
        play.Stand(5.5, 10.5);
        Mob wing = play.Spawn(Creatures.Mudhop, 6.4, 10.5);
        int landed = 0;
        play.Session.Fighting.Landed += _ => landed++;
        int melee = play.Player.ExperienceIn(Skill.Melee);
        play.Hold(Items.StoneSword);
        for (int i = 0; i < 12; i++)
        {
            play.AimAt(wing.Body.X / TS, wing.Body.Y / TS).Use().Step(0.25).Use(false).Step(0.1);
            Check.Equal(MobState.Idle, wing.State, "A critter struck at is never anything but idle.");
        }
        Check.That(landed == 0 && wing.Health == wing.MaxHealth && wing.Alive, $"No blow lands on a critter ({landed}), and it is unhurt.");
        Check.Equal(melee, play.Player.ExperienceIn(Skill.Melee), "Swinging at it trains nothing.");
        Check.Equal(0, play.Session.Drops.All.Count, "Nothing drops from it.");

        // A mossback beside a mudhop does not go for it, and the mudhop never goes for the player.
        var side = new Play(new TextMap(Field('_')));
        side.Stand(4.5, 10.5);
        Mob hop = side.Spawn(Creatures.Mudhop, 5.5, 10.5);
        for (int t = 0; t < 60 * 60; t++)
        {
            side.Step(GameSession.Tick);
            if (hop.State != MobState.Idle) Check.That(false, $"Beside the player for a minute, a critter stays idle ({hop.State} at {t / 60.0:F1} s).");
        }
        Check.That(side.Player.Health == side.Player.MaxHealth, "The player is untouched.");

        // Ten minutes on a meadow: six motewings, and none has left the sky grass; on a bank, three mudhops none the silt.
        foreach ((char ground, ushort creature, int count) in new[] { ('^', Creatures.Motewing, 6), ('_', Creatures.Mudhop, 3) })
        {
            var field = new Play(new TextMap(Field(ground, 40, 24)));
            field.Stand(0.5, 12.5);
            var critters = Enumerable.Range(0, count).Select(i => field.Spawn(creature, 10.5 + i * 3, 8.5 + i % 3 * 3)).ToList();
            var from = critters.Select(m => (m.Body.X, m.Body.Y)).ToList();
            ushort own = new TextMap([ground.ToString()]).ToWorld().GetTile(TileLayer.Ground, 0, 0);
            for (int t = 0; t < 60 * 600; t++)
            {
                field.Step(GameSession.Tick);
                if (t % 30 != 0) continue;
                foreach (Mob m in critters)
                {
                    ushort under = field.World.GetTile(TileLayer.Ground, Num.FloorToInt(m.Body.X / TS), Num.FloorToInt(m.Body.Y / TS));
                    if (under != own) Check.That(false, $"A {m.Kind.Name} keeps to its ground: at {t / 60.0:F0} s it stood on {Tiles.Of(under).Name}.");
                }
            }
            int moved = critters.Where((m, i) => Math.Abs(m.Body.X - from[i].X) + Math.Abs(m.Body.Y - from[i].Y) > TS).Count();
            Check.That(moved == count && critters.All(m => m.State == MobState.Idle), $"The {Creatures.Of(creature).Name}s wandered ({moved} of {count} a tile and more) and stayed idle.");
        }
    }

    [Test]
    public static void AMotewingCrossesWaterAndAMudhopDoesNot()
    {
        // Sky grass, a strip of still water four tiles wide, sky grass: each pushed east for three seconds.
        var rows = new string[9];
        for (int y = 0; y < rows.Length; y++) rows[y] = new string('^', 8) + new string('~', 4) + new string('^', 8);
        var play = new Play(new TextMap(rows));
        foreach ((ushort creature, bool crosses) in new[] { (Creatures.Motewing, true), (Creatures.Mudhop, false) })
        {
            Mob mob = play.Spawn(creature, 6.5, 4.5);
            Body body = mob.Body;
            for (int t = 0; t < 180; t++) body.Step(play.World, 400, 0, Body.Drag, GameSession.Tick);
            double reached = body.X / TS;
            Console.WriteLine($"    a {Creatures.Of(creature).Name} pushed east from the bank reaches {reached:F1}");
            Check.That(crosses ? reached > 13 : reached < 8, crosses ? $"A motewing flies over the water ({reached:F1})." : $"A mudhop is stopped at the water's edge ({reached:F1}).");
            play.Session.Mobs.LetGo(mob);
        }
        Check.That((Creatures.Of(Creatures.Motewing).Flies, Creatures.Of(Creatures.Mudhop).Flies) == (true, false), "The motewing flies; the mudhop does not.");
    }
}
