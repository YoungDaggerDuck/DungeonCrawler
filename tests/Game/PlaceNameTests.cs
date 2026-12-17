// The name of the biome felt where the player stands (decision 0060): it shows at the top of the window once they have
// been in a biome for a second, for three seconds, and fades; walking along a border it does not flicker.

using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Ui;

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
}
