// The game's sound, in its three layers (engine guide §10): the simulation says what happened and where, the
// content tables say which sound by family, the library says how each name sounds; the soundscape hears it from
// its side and fainter with distance, with a random source of its own. Every name is in the library and every
// sound in the library is named; nothing in the simulation draws for sound, so the world plays out the same
// with or without a listener; and what the player does in the game is heard.

using Engine;
using Engine.Audio;
using Engine.Testing;
using Game.Audio;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Ui;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class SoundTests
{
    const int TS = World.TS;

    // The library, made once for all the tests that want it.
    static readonly Lazy<SoundBank> Library = new(SoundLibrary.Make);

    // A room with earth along its east side.
    static readonly TextMap Room = new(
        "############",
        "#..........#",
        "#.@.....ee.#",
        "#..........#",
        "#..........#",
        "############");

    [Test]
    public static void EverySoundNamedAnywhereIsInTheLibraryAndEverySoundInItIsNamed()
    {
        SoundBank bank = Library.Value;
        string[] named = [.. SoundNames.All(), .. UiSounds.Names];
        foreach (string name in named)
            Check.That(bank.Named(name) != null, $"The sound \"{name}\", named by the content or the interface, is in the library.");
        foreach (Sound sound in bank.All)
            Check.That(named.Contains(sound.Name), $"The library's \"{sound.Name}\" is named by the content or the interface: nothing in it is unused.");
        foreach (TileKind tile in Tiles.All.Where(t => t.Id != Tiles.None))
            Check.That(TileSounds.ByFamily.ContainsKey(tile.Family), $"The tile '{tile.Name}' is of a family with sounds ('{tile.Family}').");
        foreach (CreatureKind creature in Creatures.All.Where(c => c.Id != Creatures.None))
            Check.That(BodySounds.ByFamily.ContainsKey(creature.Family), $"The creature '{creature.Name}' is of a family with sounds ('{creature.Family}').");
        foreach (Sound sound in bank.All)
            Check.That(sound.What.Length > 0, $"The library says what \"{sound.Name}\" is, for the list of renders.");
        foreach (string ui in UiSounds.Names)
            Check.That(bank.Named(ui)!.Ui, $"The interface's \"{ui}\" is heard in the middle, as the interface's.");
    }

    [Test]
    public static void NoSoundIsNamedOutsideTheTables()
    {
        // The simulation and the interface name sounds only through the tables (content's, and UiSounds), so the
        // test above, which reads the tables, reads every name there is.
        foreach (string file in Directory.EnumerateFiles(Repo.PathOf("src", "Game.Sim"), "*.cs", SearchOption.AllDirectories))
        {
            string code = string.Join('\n', File.ReadAllLines(file).Select(line => line.Split("//")[0]));
            Check.That(!System.Text.RegularExpressions.Regex.IsMatch(code, @"Sounds\.At\([^;]*"""), $"{Path.GetFileName(file)} names no sound in quotes: it asks a table.");
        }
        foreach (string file in Directory.EnumerateFiles(Repo.PathOf("src", "Game.Client"), "*.cs", SearchOption.AllDirectories))
        {
            string code = string.Join('\n', File.ReadAllLines(file).Select(line => line.Split("//")[0]));
            Check.That(!System.Text.RegularExpressions.Regex.IsMatch(code, @"\b(Sound|Ui|PlaySong|Cue\?\.Invoke)\([^;]*"""), $"{Path.GetFileName(file)} names no sound in quotes: it asks UiSounds.");
        }
    }

    [Test]
    public static void EveryRecipeMakesCleanTakesAtItsLevel()
    {
        foreach (Sound sound in Library.Value.All)
            for (int i = 0; i < sound.Takes.Count; i++)
            {
                Tape t = sound.Takes[i];
                // A sound a place gives of itself is a swell, and may be a little longer (decision 0075); and what there is one take of, one at a time, is a moment that
                // comes once (a great stone waking, decision 0122), and may ring out.
                double longest = sound.Name == Cues.PlaysBox ? 10 /* a music box plays its song out (decision 0146) */ : sound.Name is "wind.grass" or "wind.snow" or "wind.ruins" or "threads.hum" or "fire.far" or "insects.sing" ? 7.5 /* wind goes on, and so do insects: some of them lie over each other (decision 0249) */ : Ambience.Names.Contains(sound.Name) ? 3 : sound.Name is Cues.FallRushes or Cues.FireCrackles ? 3.6 /* swells too, that never stop where they are heard (decision 0137) */ : sound is { Most: 1, Takes.Count: 1 } ? 4.5 : 2.5;
                Check.That(t.Length > 100 && t.Seconds <= longest, $"Take {i} of \"{sound.Name}\" is a sound, and a short one ({t.Seconds:F2} s, {longest} at most).");
                Check.That(t[0] == 0 && t[t.Length - 1] == 0, $"Take {i} of \"{sound.Name}\" starts and ends in silence.");
                double peak = Levels.ToDb(t.PeakLevel());
                Check.That(peak <= -6 && peak > -25, $"Take {i} of \"{sound.Name}\" peaks between -25 and -6 dB ({peak:F1}).");
            }
    }

    [Test]
    public static void AnAmbientSoundNeverOutrunsItsVoices()
    {
        // A line of the ambience starts at most once a wait, so if its longest take, played at the slowest its pitch
        // strays to, is no longer than its most voices times its shortest wait, a new one never cuts the last short.
        int voices = 0, ofSites = 0;
        foreach (AmbientRule rule in Ambience.All)
        {
            Sound sound = Library.Value.Named(rule.Sound)!;
            double longest = sound.Takes.Max(t => t.Seconds) / Levels.FromSemitones(-sound.Stray);
            Check.That(sound.Most > 0 && longest <= sound.Most * rule.Shortest,
                $"\"{rule.Sound}\" lasts {longest:F2} s at its slowest, within {sound.Most} times its shortest wait of {rule.Shortest} s.");
            Check.That(rule.Shortest > 0 && rule.Longest >= rule.Shortest && rule.Full > 0, $"\"{rule.Sound}\" waits {rule.Shortest} to {rule.Longest} s and is full at {rule.Full} tiles.");
            Check.That(rule.Tile.Length > 0 ? Tiles.All.ToArray().Any(k => k.Name.StartsWith(rule.Tile, StringComparison.Ordinal)) : TileSounds.ByFamily.ContainsKey(rule.Family), $"\"{rule.Sound}\" is given by tiles there are ('{rule.Family}{rule.Tile}').");
            // (The sites' lie apart, decision 0213: of theirs only the one that takes the most counts.)
            // (And what one of the far lands gives lies together, and with nothing of another's.)
            string[] beside = new[] { new[] { "wind.snow", "ice.sings" }, ["frogs.marsh", "reeds.hush"], ["lava.blobs", "fire.far"], ["insects.sing", "bird.palms"] }.FirstOrDefault(land => land.Contains(rule.Sound)) ?? [rule.Sound];
            if (rule.Tile.Length > 0) ofSites = Math.Max(ofSites, beside.Sum(name => Library.Value.Named(name)!.Most));
            else voices += sound.Most;
        }
        // (Most of them are the natural places', decision 0075, and the sea's wash, decision 0162; and three a far land's own.)
        voices += ofSites;
        Check.That(voices <= 16, $"The ambience holds at most 16 of the mixer's {Mixer.MostVoices} voices ({voices}).");
    }

    // Plays a scripted run: digging, placing, a fight, walking. With a soundscape it is heard; without, it is not.
    static GameSession Scripted(Soundscape? listening)
    {
        var play = new Play(Room).Give(Items.WoodPick).Give(Items.Earth, 3).Give(Items.WoodSword);
        listening?.Listen(play.Session);
        play.Stand(6.5, 2.5).Hold(Items.WoodPick).AimAt(8.5, 2.5).Use().Step(2.5).Use(false);
        play.Walk(1, 0).Step(0.6).Walk(0, 0).Step(1);
        play.Hold(Items.Earth).AimAt(6.5, 4.5).Use().Step(0.1).Use(false);
        Mob mob = play.Spawn(Creatures.Mossback, 4.5, 3.5);
        play.Hold(Items.WoodSword).AimAt(mob.Body.X / TS, mob.Body.Y / TS).Use().Step(3).Use(false);
        play.Walk(-1, 0).Step(1.5).Walk(0, 0).Step(1);
        return play.Session;
    }

    [Test]
    public static void TheWorldPlaysTheSameWithAndWithoutAnyoneListening()
    {
        GameSession unheard = Scripted(null);
        var mixer = new Mixer(Library.Value);
        var scape = new Soundscape(Library.Value, mixer, 99);
        GameSession heard = Scripted(scape);
        Check.That(scape.Played > 10, $"The run was heard ({scape.Played} sounds played).");
        Check.Equal(unheard.Hash(), heard.Hash(), "The world plays out the same, to its hash, with and without anyone listening.");

        // Saying a sound draws nothing from the session's random source.
        GameSession session = NewGame.Start(3);
        uint before = session.Random.State;
        for (int i = 0; i < 50; i++) session.Sounds.At("dig.stone", 10, 10, 0.5);
        Check.Equal(before, session.Random.State, "The simulation draws no random number for sound.");
    }

    [Test]
    public static void ASoundIsHeardFromItsSideAndFainterWithDistance()
    {
        Check.That(Soundscape.Placed(0, 0) is { Gain: 1, Pan: 0 }, "A sound where the listener is is heard at full strength, in the middle.");
        Check.That(Soundscape.Placed(6 * TS, 0) is { Pan: > 0 } right && Soundscape.Placed(-6 * TS, 0) is { Pan: < 0 } left
            && Math.Abs(right.Pan + left.Pan) < 1e-12, "A sound to the east is heard from the right, one to the west from the left.");
        Check.That(Soundscape.Placed(21 * TS, 0)!.Value.Pan <= Soundscape.Leaning, "A sound far to one side never leaves the other ear.");
        double last = 2;
        for (double tiles = 0; tiles < Soundscape.Hearing; tiles += 0.5)
        {
            double gain = Soundscape.Placed(0, tiles * TS)!.Value.Gain;
            bool near = tiles <= Soundscape.Near;
            Check.That(gain > 0 && (near ? gain == 1 : gain < last), $"A sound {tiles} tiles away is heard, {(near ? "at full strength" : "fainter than one nearer")} ({gain:F3}).");
            last = gain;
        }
        foreach (double tiles in new[] { 3.0, 6, 10, 15, 20, 21.5 })
        {
            double want = Math.Pow((Soundscape.Hearing - tiles) / (Soundscape.Hearing - Soundscape.Near), 2);
            Check.That(Math.Abs(Soundscape.Placed(0, tiles * TS)!.Value.Gain - want) < 1e-9, $"At {tiles} tiles a sound is heard at the square of the way left to the edge of hearing ({want:F3}).");
        }
        Check.That(Soundscape.Placed(0, Soundscape.Hearing * TS) == null && Soundscape.Placed(30 * TS, 30 * TS) == null, "Past the edge of hearing a sound is not heard at all.");

        // Through the mixer: a sound to the east is louder in the right channel; one past the edge plays nothing.
        var mixer = new Mixer(Library.Value);
        var scape = new Soundscape(Library.Value, mixer, 5);
        GameSession session = new Play(Room).Session;
        scape.Listen(session);
        double ex = session.Player.Body.X, ey = session.Player.Body.Y;
        session.Sounds.At("break.stone", ex + 8 * TS, ey);
        var out_ = new float[Mixer.Block * 2 * 100];
        mixer.Render(out_);
        double leftRms = Measure.Rms(Measure.Channel(out_, 0)), rightRms = Measure.Rms(Measure.Channel(out_, 1));
        Check.That(rightRms > leftRms * 2, $"A stone breaking eight tiles east is heard from the right (right {rightRms:F4}, left {leftRms:F4}).");
        session.Sounds.At("break.stone", ex, ey + (Soundscape.Hearing + 1) * TS);
        Check.Equal(1, scape.TooFar, "One past the edge of hearing is let go.");
        Check.Equal(1, scape.Played, "Only the near one was played.");
        scape.Listen(null);
        // Through the mixer: a stone breaking 4 tiles away is louder than one 15 tiles away.
        double At(double tiles)
        {
            var m = new Mixer(Library.Value);
            var near = new Soundscape(Library.Value, m, 5);
            near.Listen(session);
            session.Sounds.At("break.stone", ex, ey + tiles * TS);
            near.Listen(null);
            var o = new float[Mixer.Block * 2 * 100];
            m.Render(o);
            return Measure.Rms(o);
        }
        double four = At(4), fifteen = At(15);
        Check.That(fifteen < four * 0.4 && fifteen > 0, $"A stone breaking 15 tiles away is heard fainter than one 4 tiles away ({fifteen:F4} against {four:F4}).");

        scape.Listen(session);
        session.Sounds.At("no.such.sound", ex, ey);
        Check.Equal(1, scape.Unknown, "A name the library does not have is counted, for tests to catch.");
    }

    [Test]
    public static void HearingMakesNothingNew()
    {
        // The game's thread, hearing the world and the interface and posting to the mixer: nothing made a sound.
        var mixer = new Mixer(Library.Value);
        var scape = new Soundscape(Library.Value, mixer, 8);
        // A session of its own: Play's keeps a list of what it heard, which grows.
        var session = new GameSession(Room.ToWorld(), new Mulberry32(1), 2.5 * TS, 2.5 * TS);
        scape.Listen(session);
        var block = new float[Mixer.Block * 2];
        void Hear(int times)
        {
            for (int i = 0; i < times; i++)
            {
                session.Sounds.At(TileSounds.ByFamily["stone"].Break, session.Player.Body.X + i % 40 * 4, session.Player.Body.Y);
                scape.Ui(UiSounds.Click);
                if (i % 8 == 0) mixer.Render(block);
            }
        }
        Hear(200);
        long before = GC.GetAllocatedBytesForCurrentThread();
        Hear(1000);
        Check.Equal(0L, GC.GetAllocatedBytesForCurrentThread() - before, "Hearing a thousand sounds of the world and the interface makes nothing.");
    }

    [Test]
    public static void TheSoundscapeChoosesWithARandomSourceOfItsOwn()
    {
        // Two soundscapes of one seed choose the same takes and pitches; of another seed, others.
        static List<MixOrder> Heard(uint seed)
        {
            var mixer = new Mixer(Library.Value, logRoom: 100);
            var scape = new Soundscape(Library.Value, mixer, seed);
            GameSession session = new Play(Room).Session;
            scape.Listen(session);
            for (int i = 0; i < 20; i++) session.Sounds.At("dig.earth", session.Player.Body.X, session.Player.Body.Y);
            mixer.Render(new float[Mixer.Block * 2]);
            return [.. Enumerable.Range(0, mixer.Logged).Select(i => mixer.LoggedAt(i).Order)];
        }
        List<MixOrder> a = Heard(1), b = Heard(1), c = Heard(2);
        Check.That(a.SequenceEqual(b), "The same seed chooses the same takes and the same strays.");
        Check.That(!a.SequenceEqual(c), "Another seed chooses otherwise.");
        Check.That(a.Select(o => o.Take).Distinct().Count() > 1 && a.Select(o => o.Rate).Distinct().Count() > 1, "Its takes and its pitch vary from one time to the next.");
    }

    [Test]
    public static void WhatThePlayerDoesInTheGameIsHeard()
    {
        // The game played through its window's code (Hands), heard through a soundscape into a mixer, which mixes
        // a block each frame as the device would.
        SoundBank bank = Library.Value;
        var mixer = new Mixer(bank, logRoom: 16384);
        var scape = new Soundscape(bank, mixer, 11);
        var play = new Play(Room).Give(Items.WoodPick).Give(Items.Earth, 3).Give(Items.WoodSword);
        var h = new Hands(play.Session, sound: scape);
        var block = new float[Mixer.Block * 2];
        double loudest = 0;
        h.AfterFrame = _ =>
        {
            mixer.Render(block);
            loudest = Math.Max(loudest, Measure.Peak(block));
        };
        play.Stand(6.5, 2.5);

        // Digging, the swing of the pick, and taking up what fell.
        h.Hold(Items.WoodPick).PointAtTile(8, 2).Button();
        Check.That(h.Until(() => !play.World.IsWall(8, 2), 5), "The pick digs the earth away.");
        h.Button(false);
        Check.That(h.Until(() => play.Session.Drops.All.Count == 0 || play.Player.Bag.CountOf(Items.Earth) > 3, 1) || h.WalkTo(8.5, 2.5), "What fell is taken up.");
        h.Until(() => play.Session.Drops.All.Count == 0, 3);

        // Walking, and placing.
        h.Down(Keys.A).For(0.8).Up(Keys.A);
        h.Hold(Items.Earth).PointAtTile(4, 4).Click().For(0.1);
        Check.That(play.World.IsWall(4, 4), "Earth is placed.");

        // A strike of a sword, and a hit.
        Mob mob = play.Spawn(Creatures.Mossback, h.Player.Body.X / TS + 1.2, h.Player.Body.Y / TS);
        h.Hold(Items.WoodSword).PointAt(mob.Body.X / TS, mob.Body.Y / TS).Button();
        h.Until(() => mob.Health < mob.MaxHealth, 3);
        h.Button(false).For(0.2);
        Check.That(mob.Health < mob.MaxHealth, "The sword hits the creature.");

        // The interface: the bag opened, a slot clicked, the bag shut.
        h.Tap(Keys.Tab).ClickAt(h.Layout.Slots[12]).Tap(Keys.Tab);

        // A level gained.
        play.Player.Train(Skill.Walking, 1_000_000);
        h.For(0.2);

        var heard = new HashSet<string>(Enumerable.Range(0, mixer.Logged).Select(i => mixer.LoggedAt(i).Order).Where(o => o.Kind == MixKind.Play).Select(o => bank[o.Sound].Name));
        foreach (string name in new[] { "dig.earth", "break.earth", "swing.light", "pickup", "step.earth", "place.earth", "swing.blade", "hurt.beast", "ui.open", "ui.click", "ui.shut", "level.up" })
            Check.That(heard.Contains(name), $"\"{name}\" was heard in the game (heard: {string.Join(", ", heard.Order())}).");
        Check.Equal(0, scape.Unknown, "Every sound the game made is in the library.");
        Check.That(loudest > 0.02, $"And it reached the speakers ({loudest:F3} at the loudest).");
    }
}
