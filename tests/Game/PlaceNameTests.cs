// The name of the biome felt where the player stands (decision 0060): it shows at the top of the window once they have
// been in a biome for a second, for three seconds, and fades; walking along a border it does not flicker. A natural
// place is felt from its own ground (decision 0073), so its name and its song change near where the light does, both
// ways, and never fall back to the cave's across it.

using Engine;
using Engine.Testing;
using Game.Audio;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Ui;
using Game.Worlds;

namespace Tests.Game;

public static class PlaceNameTests
{
    [Test]
    public static void TheNameOfAFeltBiomeShowsWhenThePlayerComesIntoIt()
    {
        var h = new Hands(NewGame.Start(1));
        h.Session.Spawning.Quiet = true;
        h.For(2);
        Check.That(!h.Interface.Place.Showing, "A world begun is not named: the player begins where they are.");
        h.Say("/go mossdeep");
        h.For(0.9);
        Check.That(!h.Interface.Place.Showing, "Under a second in mossdeep, it is not named yet.");
        h.For(0.2);
        Check.That(h.Interface.Place.Showing && h.Interface.Place.Text == "Mossdeep", $"After a second, its name shows: '{h.Interface.Place.Text}'.");
        h.For(2.8);
        Check.That(h.Interface.Place.Showing && h.Interface.Place.Fade == 1, "For three seconds it shows whole.");
        h.For(0.7);
        Check.That(!h.Interface.Place.Showing, "By four and a half seconds it has faded.");

        // Walking to and fro over a border between two felt biomes, a crossing every half second, it never names either.
        BiomeKind earthy = TestTables.Earthy with { Felt = new() { Counts = [("earth-wall", 1), ("earth-ground", 1)], AtLeast = 1000, Rank = 1 } };
        BiomeKind stony = TestTables.Stony with { Felt = new() { Counts = [("stone-wall", 1), ("stone-ground", 1)], AtLeast = 1000, Rank = 1 } };
        WorldTables tables = TestTables.Ringed(1, earthy, stony);
        tables = tables with { Biomes = [.. tables.Biomes.Select(b => b.Zone == "ring" ? b : b with { Felt = null })] };
        var rows = new string[96];
        for (int y = 0; y < 96; y++) rows[y] = new string('.', 48) + new string(',', 48);
        var play = new Play(new TextMap(rows), tables: tables);
        var place = new PlaceName();
        play.Stand(47.5, 40.5);
        Check.Equal(play.Session.Rules.IndexOf("earthy"), play.Session.Felt.At(47, 40), "West of the chunk's edge, the earthy biome is felt.");
        Check.Equal(play.Session.Rules.IndexOf("stony"), play.Session.Felt.At(48, 40), "East of it, the stony one.");
        place.Frame(GameSession.Tick, play.Session);
        for (int crossing = 0; crossing < 40; crossing++)
        {
            play.Stand(crossing % 2 == 0 ? 48.5 : 47.5, 40.5);
            for (int f = 0; f < 30; f++)
            {
                place.Frame(GameSession.Tick, play.Session);
                Check.That(!place.Showing, "Crossing a border every half second, no name flickers up.");
            }
        }
        play.Stand(48.5, 40.5);
        for (int f = 0; f < 70; f++) place.Frame(GameSession.Tick, play.Session);
        Check.That(place.Showing && place.Text == "Stony", "Staying over the border for a second, its biome is named.");
    }

    // A session in a world of a plan's chunks round a placed place, a chunk and more out from it, which feels it.
    static GameSession Round(Plan plan, Laid laid)
    {
        var world = new World(plan.Seed);
        for (int cy = Num.FloorDiv(laid.Y - 24, Chunk.Size); cy <= Num.FloorDiv(laid.Y + laid.Height + 24, Chunk.Size); cy++)
            for (int cx = Num.FloorDiv(laid.X - 32, Chunk.Size); cx <= Num.FloorDiv(laid.X + laid.Width + 32, Chunk.Size); cx++)
                world.AddChunk(ChunkGen.Make(plan, cx, cy));
        var session = new GameSession(world, new Mulberry32(1), laid.X * World.TS, laid.Y * World.TS, plan);
        session.Spawning.Quiet = true;
        return session;
    }

    static void Stand(GameSession session, double x, double y) => session.Player.StandAt(x * World.TS, y * World.TS);

    [Test]
    public static void TheNameAndTheSongChangeNearTheThresholdOfDaylight()
    {
        // Seed 1's glade in its first area, and the grove of its ring nearest the start: walked across through the
        // middle at a walk, west to east from 20 tiles before to 20 tiles past, the name settled on (and the song, which
        // follows it) changes within 9 tiles of the first tile under the sky going in, and of the last going out;
        // between, never back to the cave's.
        var plan = new Plan(1);
        foreach (string kind in new[] { "glade", "grove" })
        {
            int index = plan.Structures.IndexOf(kind);
            Laid laid = plan.PlacedIn(-1200, -1200, 1199, 1199).Where(l => l.Kind == index).MinBy(l => Math.Abs(l.X) + Math.Abs(l.Y))!;
            GameSession session = Round(plan, laid);
            int felt = session.Rules.IndexOf(kind == "glade" ? "meadow" : "grove");
            int row = laid.Y + laid.Height / 2;
            var place = new PlaceName();
            const double walk = 4.5; // tiles a second
            double x = laid.X - 20.5;
            Stand(session, x, row + 0.5);
            place.Frame(GameSession.Tick, session);
            double? firstSky = null, lastSky = null, cameIn = null, wentOut = null;
            bool fellBack = false;
            for (; x < laid.X + laid.Width + 20; x += walk * GameSession.Tick)
            {
                Stand(session, x, row + 0.5);
                place.Frame(GameSession.Tick, session);
                if (Tiles.IsSky[session.World.GetTile(TileLayer.Ground, (int)Math.Floor(x), row)])
                {
                    firstSky ??= x;
                    lastSky = x;
                }
                if (place.Biome == felt)
                {
                    if (wentOut != null) fellBack = true;
                    cameIn ??= x;
                    Check.Equal(Music.Daylight, Music.For(session.Rules.Biomes[felt].Kind), "Where the place is felt, the song is daylight's.");
                }
                else if (cameIn != null) wentOut ??= x;
            }
            Check.That(firstSky != null && cameIn != null && wentOut != null, $"The {kind} was walked into, felt, and walked out of.");
            double into = cameIn!.Value - firstSky!.Value, outOf = wentOut!.Value - lastSky!.Value;
            Console.WriteLine($"    {kind} at ({laid.X}, {laid.Y}): named {into:0.0} tiles past the first sky tile going in, and let go {outOf:0.0} past the last going out");
            Check.That(Math.Abs(into) <= 9, $"Going into the {kind}, its name and song come within 9 tiles of the first tile under the sky ({into:0.0}).");
            Check.That(outOf >= -9 && outOf <= 9, $"Going out, the cave's come back within 9 tiles of the last ({outOf:0.0}).");
            Check.That(!fellBack, $"Across the {kind} the name never goes back to the cave's and in again.");

            // Along its outline, a tile in from its rectangle's north edge, west to east: it is named once at most, and
            // let go once at most, for each stretch of its own ground there: an outline with a bay of the cave's ground in it
            // is left and come back to by who walks that bay, and nowhere does the name come and go between.
            int changes = 0, was = -2, stretches = 0;
            bool on = false;
            var along = new PlaceName();
            for (double ax = laid.X - 4.5; ax < laid.X + laid.Width + 4; ax += walk * GameSession.Tick)
            {
                Stand(session, ax, laid.Y + 1.5);
                along.Frame(GameSession.Tick, session);
                bool here = session.Felt.At((int)Math.Floor(ax), laid.Y + 1) == felt;
                if (here && !on) stretches++;
                on = here;
                if (along.Biome != was && was != -2) changes++;
                was = along.Biome;
            }
            Check.That(changes <= 2 * Math.Max(1, stretches), $"Walking along the {kind}'s outline its name does not flap ({changes} changes, {stretches} stretches of its ground).");
        }
    }
}
