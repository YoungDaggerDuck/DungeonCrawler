// What places give of themselves (decision 0075): the soundscape scans the tiles within hearing twice a second, and
// each line of the ambience may play once a wait, seldomer and fainter as fewer of its tiles are near. A meadow is
// heard as wind, a grove as birds and leaves, a pond as water; a bare cave and grass in the dark are not. Nothing of
// it touches the world, and a frame of it makes nothing.

using Engine;
using Engine.Audio;
using Engine.Testing;
using Game.Audio;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class AmbienceTests
{
    static readonly Lazy<SoundBank> Library = new(SoundLibrary.Make);

    static int Line(string sound) => Array.FindIndex(Ambience.All, rule => rule.Sound == sound);

    // A session stood still for some seconds of frames, heard through a soundscape over an offline mixer that mixes as
    // many blocks as the frames take.
    static (Soundscape Scape, Mixer Mixer) Stood(GameSession session, double seconds, uint seed = 7)
    {
        var mixer = new Mixer(Library.Value);
        var scape = new Soundscape(Library.Value, mixer, seed);
        scape.Listen(session);
        var block = new float[Mixer.Block * 2];
        long owed = 0;
        for (int f = 0; f < seconds * 60; f++)
        {
            scape.Frame(1 / 60.0);
            for (owed += Tape.Rate / 60; owed >= Mixer.Block; owed -= Mixer.Block) mixer.Render(block);
        }
        return (scape, mixer);
    }

    // Seed 1's world with the player stood where /go puts them at a place of this name.
    static GameSession At(string place)
    {
        GameSession session = NewGame.Start(1);
        session.Spawning.Quiet = true;
        session.Orders.Add(Order.Command($"/go {place}"));
        session.Step();
        return session;
    }

    // A text map's session: earth walls round a field of some ground, the player at '@'.
    static GameSession Field(params string[] rows) => new Play(new TextMap(rows)).Session;

    static string Started(Soundscape scape) => string.Join(", ", Ambience.All.Select((rule, i) => $"{rule.Sound} {scape.Ambient(i).Started} of {scape.Ambient(i).Count} tiles"));

    [Test]
    public static void StandingInAMeadowIsHeardAndInABareCaveIsNot()
    {
        const double Seconds = 10;
        int wind = Line("wind.grass"), far = Line("bird.far"), rustle = Line("rustle.bough"), song = Line("bird.song"), lap = Line("lap.water");
        void Heard(string where, Soundscape scape, Mixer mixer)
        {
            Console.WriteLine($"    {where}: {Started(scape)}; {mixer.Counters.MostVoices} voices at the most");
            for (int i = 0; i < Ambience.All.Length; i++)
                Check.That(scape.Ambient(i).Started <= (int)(Seconds / Ambience.All[i].Shortest) + 1,
                    $"{where}: \"{Ambience.All[i].Sound}\" starts no oftener than its wait allows ({scape.Ambient(i).Started}).");
            Check.Equal(0, mixer.Counters.GaveWay, $"{where}: no voice gave way.");
            Check.That(mixer.Counters.MostVoices <= 8, $"{where}: never more than 8 voices sounded ({mixer.Counters.MostVoices}).");
        }

        (Soundscape s, Mixer m) = Stood(At("meadow"), Seconds);
        Heard("in a meadow", s, m);
        Check.That(s.Ambient(wind).Started >= 2, "A meadow is heard as wind over its grass.");
        // Two meadows in three have a pool (decision 0081), whose water laps as any water does; one with none has no
        // water to hear. A field of pool water made by hand is heard too.
        GameSession meadow = At("meadow");
        int px = (int)Math.Floor(meadow.Player.Body.X / World.TS), py = (int)Math.Floor(meadow.Player.Body.Y / World.TS), pool = 0;
        for (int y = py - 40; y <= py + 40; y++)
            for (int x = px - 40; x <= px + 40; x++)
                if (meadow.World.GetTile(TileLayer.Ground, x, y) == Tiles.PoolWater) pool++;
        Console.WriteLine($"    the meadow stood in has {pool} tiles of pool within 40, and {s.Ambient(lap).Count} tiles heard lapping");
        if (pool == 0) Check.That(s.Ambient(lap).Count == 0, "A meadow with no pool has no water to hear.");
        // (Eight tiles of it are little water: each time its wait is over it may stay quiet. So one listens longer.)
        (Soundscape ps, _) = Stood(Field("eeeeeeeeeeee", "e^^^^^^^^^^e", "e^@^^&&&&^^e", "e^^^^&&&&^^e", "e^^^^^^^^^^e", "eeeeeeeeeeee"), 3 * Seconds);
        Check.That(ps.Ambient(lap).Count >= 8 && ps.Ambient(lap).Started >= 1, $"Beside a pool its water is heard lapping ({ps.Ambient(lap).Count} tiles, {ps.Ambient(lap).Started} started).");

        (s, m) = Stood(At("grove"), Seconds);
        Heard("in a grove", s, m);
        Check.That(s.Ambient(rustle).Started >= 1 && s.Ambient(song).Started >= 1, "A grove is heard as leaves rustling and a bird singing.");

        (s, m) = Stood(At("pond"), Seconds);
        Heard("at a pond", s, m);
        Check.That(s.Ambient(lap).Started >= 3, "A pond is heard as water lapping.");
        Check.That(s.Ambient(wind).Count == 0, "A pond in the dark has no wind.");

        (s, m) = Stood(Field(
            "##########",
            "#........#",
            "#...@....#",
            "#........#",
            "##########"), Seconds);
        Heard("in a cave of earth", s, m);
        Check.That(Enumerable.Range(0, Ambience.All.Length).All(i => s.Ambient(i).Started == 0 && s.Ambient(i).Count == 0) && m.Counters.MostVoices == 0, "A bare cave of earth is heard as nothing.");

        var dark = new string[24];
        for (int y = 0; y < dark.Length; y++) dark[y] = y is 0 or 23 ? new string('#', 30) : "#" + new string('"', 28) + "#";
        dark[12] = "#" + new string('"', 13) + "@" + new string('"', 14) + "#";
        (s, m) = Stood(Field(dark), Seconds);
        Heard("on grass in the dark", s, m);
        Check.That(s.Ambient(wind).Count == 0 && s.Ambient(far).Count == 0 && s.Ambient(wind).Started == 0, "Grass that is not under the sky gives no wind and no far birds.");

        // A field under the sky to the east is heard from the east; the same field 12 tiles off is fainter than underfoot, its wind is not heard at 16 (it is soft: decision 0248), though its birds are, and
        // at 20 there is nothing of it.
        string[] Open(int standX)
        {
            var rows = new string[30];
            for (int y = 0; y < rows.Length; y++)
            {
                var row = new char[80];
                for (int x = 0; x < 80; x++) row[x] = x == 0 || x == 79 || y == 0 || y == 29 ? '#' : x >= 44 && x < 62 && y >= 6 && y < 24 ? '^' : '.';
                rows[y] = new string(row);
            }
            rows[15] = rows[15][..standX] + "@" + rows[15][(standX + 1)..];
            return rows;
        }
        (Soundscape east, _) = Stood(Field(Open(36)), 60);
        Console.WriteLine($"    a field to the east: {Started(east)}, last from {east.Ambient(wind).Pan:F2}");
        Check.That(east.Ambient(wind).Started > 0 && east.Ambient(wind).Pan > 0.3, $"A field to the east is heard from the east ({east.Ambient(wind).Pan:F2}).");
        (Soundscape under, _) = Stood(Field(Open(53)), 60);
        (Soundscape off, _) = Stood(Field(Open(32)), 60);
        (Soundscape far16, _) = Stood(Field(Open(28)), 60);
        (Soundscape away, _) = Stood(Field(Open(24)), 60);
        Console.WriteLine($"    underfoot: {Started(under)}, at {under.Ambient(wind).Gain:F3}; 12 tiles off: {Started(off)}, at {off.Ambient(wind).Gain:F3}; 16 tiles off: {Started(far16)}; 20 tiles off: {Started(away)}");
        Check.That(off.Ambient(wind).Count < under.Ambient(wind).Count, "Fewer of a field 12 tiles off are within hearing than of one underfoot.");
        Check.That(off.Ambient(wind).Started > 0 && off.Ambient(wind).Gain < under.Ambient(wind).Gain / 2, "The wind of a field 12 tiles off is heard, and fainter than underfoot.");
        Check.That(far16.Ambient(wind).Count > 0 && far16.Ambient(wind).Started == 0 && far16.Ambient(far).Started > 0, "Of a field 16 tiles off the birds are heard and the wind is not.");
        Check.That(away.Ambient(wind).Count > 0 && away.Ambient(wind).Started == 0 && away.Ambient(far).Started == 0, "A field 20 tiles off, within hearing, would be too faint to hear under anything: nothing of it is played.");
    }

    [Test]
    public static void TheWorldPlaysOutTheSameWithOrWithoutAmbience()
    {
        // A walk into seed 1's glade and through it, heard and unheard: the world, and the session's chance, are the same.
        (ulong Hash, uint Chance) Walked(Soundscape? scape)
        {
            var h = new Hands(NewGame.Start(1), sound: scape);
            h.For(0.3).Say("/go glade").For(0.5);
            h.Down(Keys.D).For(2).Up(Keys.D).Down(Keys.S).For(1.5).Up(Keys.S).For(4);
            return (h.Session.Hash(), h.Session.Random.State);
        }
        var mixer = new Mixer(Library.Value);
        var heard = new Soundscape(Library.Value, mixer, 3);
        (ulong hash, uint chance) = Walked(heard);
        Check.Equal(Walked(null), (hash, chance), "The world plays out the same with the ambience heard or not.");
        Check.That(heard.Scans > 0 && Enumerable.Range(0, Ambience.All.Length).Sum(i => heard.Ambient(i).Started) > 0, "The walk was heard.");

        // Twice a second a scan reads the square within hearing, 45 by 45 tiles; a frame of it makes nothing.
        GameSession session = At("glade");
        var scape = new Soundscape(Library.Value, new Mixer(Library.Value), 5);
        scape.Listen(session);
        for (int f = 0; f < 120; f++) scape.Frame(1 / 60.0);
        int scans = scape.Scans;
        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int f = 0; f < 240; f++) scape.Frame(1 / 60.0);
        long made = GC.GetAllocatedBytesForCurrentThread() - before;
        Check.Equal(0L, made, "240 frames of the ambience, scanning and playing, make nothing new, in bytes all told.");
        Check.Equal(8, scape.Scans - scans, "Four seconds hold eight scans: two a second.");
        Check.Equal(45 * 45, scape.ScanRead, "A scan reads the square of 45 by 45 tiles round the listener.");
    }
}
