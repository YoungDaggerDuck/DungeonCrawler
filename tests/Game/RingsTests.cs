// The rings round the player (decision 0151; the owner, 25 December 2026: "make sure in robust, scalable, professional way we have substantial active area buffer beyond viewable area! Also covering active things, enemies etc.! Likely
// a good bit more than 15 tiles"): how far the world is there, painted and alive, past what any window shows. That each lies well inside the next; that a player who walks never comes near the edge of one; and that the large places
// are alive before their nearest edge can be seen, whichever side one comes from.

using Engine;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class RingsTests
{
    const int TS = World.TS;

    [Test]
    public static void EachRingLiesWellInsideTheNext()
    {
        Check.That(Rings.Ready >= Rings.Seen + 15, $"All is ready at least fifteen tiles past the broadest view there can be ({Rings.Ready} and {Rings.Seen}).");
        Check.That(Rings.Made >= Rings.Ready + Chunk.Size, $"What is painted has its neighbours: the world is made a chunk further ({Rings.Made}).");
        Check.That(Rings.Active >= Rings.Made + Chunk.Size && Rings.Kept >= Rings.Active + Chunk.Size, $"What is made is alive ({Rings.Active}), and is kept a chunk further still ({Rings.Kept}).");
        Check.That(Rings.Leaves > Rings.Ready && Rings.Leaves < Rings.Made + Chunk.Size, "What is let go when it is far off is let go only when it is a good way farther than it came.");
        Check.That(Spawning.Near > Rings.Seen && Spawning.Far < Rings.Ready, $"Creatures come of themselves past every view, and where the world is ready ({Spawning.Near} to {Spawning.Far}).");
        Check.That(Overgrowth.Within >= Rings.Ready && Keepers.Near >= Rings.Ready, "Moss and the keepers' houses go by the same ring.");
        // And in an ordinary window: how much there is beyond its edges.
        foreach ((int w, int h) in new[] { (1280, 720), (1920, 1080), (2560, 1440), (3440, 1440), (1366, 768) })
        {
            int s = Camera.ScaleFor(w, h);
            double across = w / (2.0 * s) / TS, down = h / (2.0 * s) / TS;
            Console.WriteLine($"    a window of {w} by {h} shows {across:0.0} tiles to a side and {down:0.0} up and down; past its nearer edges all is ready for {Rings.Ready - across:0} tiles, made for {Rings.Made - across:0}, alive for {Rings.Active - across:0}, kept for {Rings.Kept - across:0}");
            Check.That(Rings.Ready - across >= 15 && Rings.Ready - down >= 15, $"At {w} by {h} there are fifteen tiles and more beyond every edge.");
        }
    }

    [Test]
    public static void WhoeverRunsNeverComesNearTheEdgeOfTheWorldThatIsThere()
    {
        // Straight on through four hundred tiles, as fast as anybody can go and then twice that, east and then south: what a window could show is always there, with twenty tiles to spare.
        foreach ((int dx, int dy) in new[] { (1, 0), (0, 1), (1, 1) })
        {
            GameSession s = NewGame.Start(5);
            double at = 8;
            const double pace = 240.0 / 60;
            for (int tick = 0; tick < 1500; tick++, at += pace)
            {
                s.Player.StandAt(dx * at + 8, dy * at + 8);
                s.Step();
                int px = Num.FloorToInt(s.Player.Body.X / TS), py = Num.FloorToInt(s.Player.Body.Y / TS);
                foreach ((int i, int j) in new[] { (-1, -1), (1, -1), (-1, 1), (1, 1), (1, 0), (-1, 0), (0, 1), (0, -1) })
                    if (s.World.ChunkAt(px + i * Rings.Ready, py + j * Rings.Ready) == null)
                        Check.That(false, $"At tick {tick}, {Rings.Ready} tiles from ({px}, {py}) towards ({i}, {j}), the world is made.");
            }
        }
    }

    [Test]
    public static void TheLargePlacesAreAliveBeforeTheyCanBeSeen()
    {
        for (int seed = 1; seed <= 3; seed++)
        {
            foreach (string name in new[] { "blushgrove", "amberhollow" })
            {
                var plan = new Plan(seed);
                Laid laid = plan.Landmarks.Everywhere().Single(l => l.Kind == plan.Structures.IndexOf(name));
                (int midX, int midY) = (laid.X + laid.Width / 2, laid.Y + laid.Height / 2);
                foreach ((int x, int y, string side) in new[]
                {
                    (laid.X - Rings.Ready + 1, midY, "west"), (laid.X + laid.Width + Rings.Ready - 2, midY, "east"), (midX, laid.Y - Rings.Ready + 1, "north"), (midX, laid.Y + laid.Height + Rings.Ready - 2, "south"),
                })
                {
                    GameSession s = NewGame.Start(seed);
                    s.Player.StandAt((x + 0.5) * TS, (y + 0.5) * TS);
                    s.Step();
                    s.Step();
                    if (name == "blushgrove")
                    {
                        Check.That(s.Blushgrove.State is { } grove && (grove.X, grove.Y) == (laid.X, laid.Y) && s.Blushgrove.Near, $"Seed {seed}'s Blushgrove is alive for whoever comes from the {side}, {Rings.Ready - 1} tiles before its edge.");
                        Check.That(!s.Blushgrove.Here, "Though nobody is in it.");
                        continue;
                    }
                    Check.That(s.Tavern.State is { } st && (st.X, st.Y) == (laid.X, laid.Y) && s.Tavern.Near && st.People.Count > 0, $"Seed {seed}'s tavern has its people for whoever comes from the {side}, {Rings.Ready - 1} tiles before its edge.");
                    Check.That(!s.Tavern.Here, "Though the player is not there.");
                    s.Player.StandAt((x + (side == "west" ? -3 : side == "east" ? 3 : 0) + 0.5) * TS, (y + (side == "north" ? -3 : side == "south" ? 3 : 0) + 0.5) * TS);
                    s.Step();
                    Check.That(!s.Tavern.Near && s.Tavern.State!.People.Count == 0, "And farther off than that nobody is kept there.");
                }
            }
        }
    }
}
