// The ring's rock under the picks (decision 0046; the review of milestone 12, M1): what its words say of each kind
// is what a pick does to it. A stone pick breaks mossrock in four strikes and basalt, slowly, in twenty; a wooden
// pick rings off both; nothing breaks deeprock. The numbers are each wall's health and threshold against a pick's
// harm (Digging.Strike: a strike does the harm less the threshold, and none at or under it).

using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class RingRockTests
{
    // Mossrock (k) on loam (j), basalt (b) on ash (h), deeprock (d).
    static readonly TextMap Ring = new(
        "dddddddddd",
        "d@jjjjhhhd",
        "djjjjjhhhd",
        "dkjjjhhbhd",
        "djjjjjhhhd",
        "dddddddddd");

    // Strikes a wall with a pick until it breaks or seconds pass: how many strikes hurt it, and whether it broke.
    // Counted by what each tick did to the wall (its health left, and whether it stands), not by the sounds the
    // strikes make, whose names are the sound's to choose (the review of milestone 12, N11).
    static (int Hurt, int Broke, bool TooHard) Strike(ushort pick, double standX, double standY, int x, int y, double seconds)
    {
        var play = new Play(Ring).Give(pick).Hold(pick).Stand(standX, standY).PointAt(x, y).Use();
        int hurt = 0, broke = 0;
        for (int tick = 0; tick < (int)Math.Round(seconds / GameSession.Tick) && play.World.IsWall(x, y); tick++)
        {
            double before = play.Session.Digging.HealthLeft(x, y);
            play.Step(GameSession.Tick);
            if (!play.World.IsWall(x, y)) broke++;
            else if (play.Session.Digging.HealthLeft(x, y) < before) hurt++;
        }
        return (hurt, broke, play.Notes.Any(n => n.Kind == NoteKind.TooHard));
    }

    [Test]
    public static void AStonePickBreaksMossrockInFourAndBasaltInTwenty()
    {
        Check.Equal((3, 1, false), Strike(Items.StonePick, 2.5, 3.5, 1, 3, 3),
            "A stone pick breaks mossrock in four strikes: three that hurt it and one that breaks it (140 less 60, against 300).");
        Check.Equal((19, 1, false), Strike(Items.StonePick, 6.5, 3.5, 7, 3, 10),
            "A stone pick breaks basalt, slowly: in twenty strikes, nineteen that hurt it and one that breaks it (140 less 110, against 600).");
        Check.Equal((0, 0, true), Strike(Items.WoodPick, 2.5, 3.5, 1, 3, 1), "A wooden pick rings off mossrock: it is too hard for it.");
        Check.Equal((0, 0, true), Strike(Items.WoodPick, 6.5, 3.5, 7, 3, 1), "And off basalt.");
        (int hurt, int broke, _) = Strike(Items.StonePick, 1.5, 4.5, 0, 4, 2);
        Check.Equal((0, 0), (hurt, broke), "A stone pick neither hurts nor breaks deeprock: nothing digs the great wall.");
    }
}
