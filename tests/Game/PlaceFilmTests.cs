// The walk into a natural place and out again, filmed and heard (decisions 0072, 0073 and 0075; the owner's words:
// "some places like groves, meadows, etc. should almost feel like you got outside! And the above then maybe back
// 'under ground' feel!"). The player walks from the cave in through a meadow's first door to its middle and out through
// its second, through the window's own frame: the light at their own tile rises over several tiles going in and falls
// going out, never at a cut; the wind is heard before the meadow is seen, and is gone before the walk ends; and the
// meadow is alive with motewings when the player stands at its middle (decision 0074). A screen in the middle of a
// meadow is day, and one at a pond is the cave's; a pond walked to is alive with mudhops.

using Engine;
using Engine.Audio;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Audio;
using Game.Client;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Sim;
using Game.Ui;
using Game.Worlds;

namespace Tests.Game;

public static class PlaceFilmTests
{
    const int TS = World.TS;
    static readonly string Folder = Repo.PathOf("build", "shots", "places");

    // The game's tables with its critter lines alone, and no wait: so that a walk finds a place alive as a player who has
    // played past the first two minutes does, and no creature of the cave comes for the player to disturb the walk.
    static readonly WorldTables Critters = WorldTables.Game with { Spawns = [.. Spawns.All.Where(r => Creatures.Named(r.Creature)!.Critter).Select(r => r with { After = 0 })] };

    // The creatures of a kind the window's view shows.
    // True for one of a meadow's animals: a critter that keeps to the grass under the sky and nothing else.
    static bool OfTheMeadow(Mob m) => m.Kind.Critter && m.Kind.Keeps.SequenceEqual(["sky-grass", "sky-dark-grass", "sky-earth"]);

    // How many of a creature the window shows; of every critter, for Creatures.None (a meadow's animals, decision 0083).
    static int InView(Hands h, ushort creature)
    {
        View view = h.View;
        return h.Session.Mobs.All.Count(m => (creature == Creatures.None ? OfTheMeadow(m) : m.Kind.Id == creature) && m.Body.X >= view.Left && m.Body.X <= view.Right && m.Body.Y >= view.Top && m.Body.Y <= view.Bottom);
    }

    // How bright a light is against full day: its mean against the sun's.
    static double Bright(Rgba light) => (light.R + light.G + light.B) / (double)(Daylight.Sun.R + Daylight.Sun.G + Daylight.Sun.B);

    // The tile at the end of the shortest walk of `steps` from a door outwards, off the place's rectangle: of those that
    // far, the one furthest from the rectangle (the first in the order they were found of those as far).
    static (int X, int Y)? Out(World world, Laid laid, Door door, int steps)
    {
        var seen = new Dictionary<(int, int), int> { [(door.X, door.Y)] = 0 };
        var edge = new Queue<(int X, int Y)>();
        edge.Enqueue((door.X, door.Y));
        (int X, int Y)? best = null;
        int bestFar = -1;
        while (edge.Count > 0)
        {
            (int x, int y) = edge.Dequeue();
            int at = seen[(x, y)];
            if (at == steps)
            {
                int far = Math.Max(Math.Max(laid.X - x, x - (laid.X + laid.Width - 1)), Math.Max(laid.Y - y, y - (laid.Y + laid.Height - 1)));
                if (far > bestFar) (best, bestFar) = ((x, y), far);
                continue;
            }
            foreach ((int dx, int dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
            {
                (int, int) next = (x + dx, y + dy);
                if (seen.ContainsKey(next) || laid.Covers(next.Item1, next.Item2) || Body.Blocked(world, next.Item1, next.Item2)) continue;
                seen[next] = at + 1;
                edge.Enqueue(next);
            }
        }
        return best;
    }

    /// <summary>
    /// What is wrong with the light read tile by tile along a walk in and out of a place, given the first and the last
    /// tile walked that is under the sky: going in, from the last tile under a twentieth of full before the sky to the
    /// first over four fifths, it must rise over at least 5 tiles; it must hold while the place is crossed; going out it
    /// must fall back over at least 5; and it must never change by more than two fifths from one tile to the next. (The
    /// cave on either side may be lit by what grows there: only the dark next to the place is the place's.) Nothing if
    /// all is well.
    /// </summary>
    public static List<string> Slope(IReadOnlyList<double> light, int firstSky, int lastSky)
    {
        var wrong = new List<string>();
        int darkBefore = -1, darkAfter = -1, firstBright = -1, lastBright = -1;
        for (int i = firstSky; i >= 0 && darkBefore < 0; i--)
            if (light[i] < 0.05) darkBefore = i;
        for (int i = lastSky; i < light.Count && darkAfter < 0; i++)
            if (light[i] < 0.05) darkAfter = i;
        for (int i = Math.Max(darkBefore, 0); i < light.Count && firstBright < 0; i++)
            if (light[i] > 0.8) firstBright = i;
        for (int i = darkAfter < 0 ? light.Count - 1 : darkAfter; i >= 0 && lastBright < 0; i--)
            if (light[i] > 0.8) lastBright = i;
        if (firstBright < 0) return ["it never reaches four fifths of full day"];
        if (darkBefore < 0 || firstBright - darkBefore < 5) wrong.Add($"going in, it rises from dark to day over {(darkBefore < 0 ? "no" : firstBright - darkBefore)} tiles, not 5 or more");
        if (darkAfter < 0 || darkAfter - lastBright < 5) wrong.Add($"going out, it falls from day to dark over {(darkAfter < 0 ? "no" : darkAfter - lastBright)} tiles, not 5 or more");
        // (Crossing, the day lies in pools: under a cloud and in standing shade at once it is Daylight.Least of full.)
        for (int i = firstBright; i <= lastBright; i++)
            if (light[i] < Daylight.Least - 0.03)
            {
                wrong.Add($"crossing, it drops to {light[i]:F2} at the {i}th tile");
                break;
            }
        for (int i = 1; i < light.Count; i++)
            if (Math.Abs(light[i] - light[i - 1]) > 0.4)
            {
                wrong.Add($"from the {i - 1}th tile to the next it changes by {Math.Abs(light[i] - light[i - 1]):F2}, more than two fifths");
                break;
            }
        return wrong;
    }

    [Test]
    public static void ACutInTheLightIsCaught()
    {
        // The checks of the walk, given a hard edge (the rim's ramp and the bounce taken out): all three fail.
        // The cave before is lit by something that grows there, then dark next to the place, as in a real walk.
        double[] hard = [0.9, 0.6, 0.3, 0.1, 0, 0, 0, 0, 0, 0.9, 0.95, 0.9, 0.92, 0.9, 0, 0, 0, 0, 0, 0];
        List<string> wrong = Slope(hard, 9, 13);
        Check.Equal(3, wrong.Count, $"A cut in the light fails the rise, the fall and the step from tile to tile: {string.Join("; ", wrong)}.");
        double[] slope = [0.9, 0.6, 0.3, 0.1, 0, 0.01, 0.03, 0.08, 0.2, 0.42, 0.7, 0.9, 0.95, 0.9, 0.92, 0.9, 0.7, 0.45, 0.2, 0.08, 0.03, 0.01];
        Check.Equal(0, Slope(slope, 9, 16).Count, $"A slope passes: {string.Join("; ", Slope(slope, 9, 16))}.");
    }

    [GpuTest]
    public static void TheWalkIntoAMeadowAndOutIsASlopeNotACut(Renderer2D renderer)
    {
        // The first seed from 1 whose plan places a meadow within five plots of the start with both its doors walked to
        // from its middle and 15 tiles out beyond each.
        const int OutBy = 15;
        int seed = 0;
        Hands? hands = null;
        Laid? meadow = null;
        (int X, int Y) start = default, end = default, middle = default;
        Door doorIn = default!, doorOut = default!;
        for (int s = 1; s <= 40 && hands == null; s++)
        {
            var plan = new Plan(s);
            int kind = plan.Structures.IndexOf("meadow");
            Laid? laid = plan.PlacedIn(-320, -320, 319, 319).Where(l => l.Kind == kind && l.Doors.Count >= 2).MinBy(l => Math.Abs(l.X) + Math.Abs(l.Y));
            if (laid == null) continue;
            GameSession session = NewGame.Start(s, tables: Critters);
            (int mx, int my) = (laid.X + laid.Width / 2, laid.Y + laid.Height / 2);
            session.Generation.EnsureAround((mx + 0.5) * TS, (my + 0.5) * TS);
            World world = session.World;
            (int X, int Y)? centre = null;
            for (int y = laid.Y; y < laid.Y + laid.Height; y++)
                for (int x = laid.X; x < laid.X + laid.Width; x++)
                    if (Tiles.IsSky[world.GetTile(TileLayer.Ground, x, y)] && !Body.Blocked(world, x, y) &&
                        (centre == null || (x - mx) * (x - mx) + (y - my) * (y - my) < (centre.Value.X - mx) * (centre.Value.X - mx) + (centre.Value.Y - my) * (centre.Value.Y - my)))
                        centre = (x, y);
            // In by either door, so long as no ground under the sky lies within what the window shows of where the walk
            // begins or ends (20 by 11 tiles round it): the wind is to be heard before the meadow is seen, and not where
            // the walk ends.
            bool SkySeen((int X, int Y) at)
            {
                for (int y = at.Y - 6; y <= at.Y + 6; y++)
                    for (int x = at.X - 11; x <= at.X + 11; x++)
                        if (Tiles.IsSky[world.GetTile(TileLayer.Ground, x, y)]) return true;
                return false;
            }
            // And where the walk ends no ground under the sky lies within hearing, this meadow's or another place's: the
            // way out goes on, five tiles at a time, until none does. (The world is made round each place asked of first.)
            bool SkyHeard((int X, int Y) at)
            {
                session.Generation.EnsureAround((at.X + 0.5) * TS, (at.Y + 0.5) * TS);
                int reach = (int)Soundscape.Hearing + 1;
                for (int y = at.Y - reach; y <= at.Y + reach; y++)
                    for (int x = at.X - reach; x <= at.X + reach; x++)
                        if ((x - at.X) * (x - at.X) + (y - at.Y) * (y - at.Y) <= reach * reach && Tiles.IsSky[world.GetTile(TileLayer.Ground, x, y)]) return true;
                return false;
            }
            (int X, int Y)? Quiet(Door door)
            {
                for (int by = OutBy; by <= OutBy + 30; by += 5)
                    if (Out(world, laid, door, by) is { } at && !SkySeen(at) && !SkyHeard(at)) return at;
                return null;
            }
            (int X, int Y) from = default, to = default;
            int inBy = -1;
            for (int d = 0; d < 2 && inBy < 0 && centre != null; d++)
            {
                if (Out(world, laid, laid.Doors[d], OutBy) is not { } a || SkySeen(a) || Quiet(laid.Doors[1 - d]) is not { } b) continue;
                if (Hands.WayTo(world, a, (x, y) => (x, y) == centre) == null || Hands.WayTo(world, centre.Value, (x, y) => (x, y) == b) == null) continue;
                (from, to, inBy) = (a, b, d);
            }
            if (inBy < 0) continue;
            (seed, meadow, start, end, middle, doorIn, doorOut) = (s, laid, from, to, centre!.Value, laid.Doors[inBy], laid.Doors[1 - inBy]);
            var bank = SoundLibrary.Make();
            var mixer = new Mixer(bank, Music.Make());
            var scape = new Soundscape(bank, mixer, 11);
            scape.SetVolumes(Settings.DefaultMusic, Settings.DefaultSounds);
            session.Player.StandAt((from.X + 0.5) * TS, (from.Y + 0.5) * TS);
            // The walk would raise the walking skill as it goes, and its note would stand over the frames: the skill is
            // raised before the window is, to a level the walk does not leave, so neither its note nor its cue is there.
            session.Player.Train(Skill.Walking, Skills.ExperienceFor(14));
            hands = new Hands(session, wide: 640, high: 360, sound: scape);
        }
        Check.That(hands != null && meadow != null, "Some seed from 1 to 40 places a meadow within five plots that is walked through.");
        Console.WriteLine($"    seed {seed}: the meadow at ({meadow!.X}, {meadow.Y}), {meadow.Width} by {meadow.Height}; in from ({start.X}, {start.Y}) by its door at ({doorIn.X}, {doorIn.Y}), out by ({doorOut.X}, {doorOut.Y}) to ({end.X}, {end.Y})");
        Hands h = hands!;
        Soundscape heard = h.Playing.Sound!;
        Mixer mix = heard.Mixer!;
        h.For(1.5); // the camera comes to the player, the place's name settles

        var art = new ArtLibrary();
        using var shots = new WindowShots(renderer, art, h, Path.Combine(Folder, "walk"));
        var day = new LightField();
        var light = new List<double>();
        var walked = new List<(int X, int Y)>();
        int firstSky = -1, lastSky = -1;
        var frames = new List<PixelCanvas>();
        var sound = new List<float>();
        var block = new float[Mixer.Block * 2];
        long owed = 0;
        int wind = Array.FindIndex(Ambience.All, rule => rule.Sound == "wind.grass");
        int windStarts = heard.Ambient(wind).Started, frame = 0;
        int? firstWindFrame = null, lastWindFrame = null;
        var windGains = new List<double>();
        var windPans = new List<double>();
        bool skyShownAtFirstWind = false;
        int mostWings = 0;
        (int X, int Y) Tile() => (Num.FloorToInt(h.Player.Body.X / TS), Num.FloorToInt(h.Player.Body.Y / TS));
        bool SkyShown()
        {
            View view = h.View;
            for (int y = (int)Math.Floor(view.Top / TS); y <= (int)Math.Floor(view.Bottom / TS); y++)
                for (int x = (int)Math.Floor(view.Left / TS); x <= (int)Math.Floor(view.Right / TS); x++)
                    if (Tiles.IsSky[h.World.GetTile(TileLayer.Ground, x, y)]) return true;
            return false;
        }
        void Each(Hands _)
        {
            for (owed += Tape.Rate / 60; owed >= Mixer.Block; owed -= Mixer.Block)
            {
                mix.Render(block);
                sound.AddRange(block);
            }
            if (heard.Ambient(wind).Started > windStarts)
            {
                windStarts = heard.Ambient(wind).Started;
                if (firstWindFrame == null)
                {
                    firstWindFrame = frame;
                    skyShownAtFirstWind = SkyShown();
                }
                lastWindFrame = frame;
                if (lastSky >= 0 && light.Count - 1 > lastSky)
                {
                    windGains.Add(heard.Ambient(wind).Gain);
                    // The pan as seen from the meadow's side: positive if it comes from the side the meadow's middle is on
                    // (nothing said where the middle is straight behind, within three tiles across).
                    double across = middle.X - Tile().X;
                    windPans.Add(Math.Abs(across) <= 3 ? 1 : heard.Ambient(wind).Pan * Math.Sign(across));
                }
                Console.WriteLine($"      wind at {frame / 60.0:F1} s at ({Tile().X}, {Tile().Y}), {heard.Ambient(wind).Gain:F3} from {heard.Ambient(wind).Pan:F2}, of {heard.Ambient(wind).Count} tiles");
            }
            // The day at the player's own tile, as the light field gives it and the screen shows it: the day alone, without
            // the small light the player carries or the cave's own lights (a glowcap by the way out is the cave's, not
            // the place's), over a field round the tile wide enough that it is exact (three bounces and the blend).
            if (walked.Count == 0 || walked[^1] != Tile())
            {
                walked.Add(Tile());
                day.Begin(h.World, Tile().X - 6, Tile().Y - 6, 13, 13);
                day.AddDaylight(h.Session.Clock);
                day.Finish();
                light.Add(Bright(day.ShownAt(Tile().X + 0.5, Tile().Y + 0.5)));
                if (Tiles.IsSky[h.World.GetTile(TileLayer.Ground, Tile().X, Tile().Y)])
                {
                    if (firstSky < 0) firstSky = light.Count - 1;
                    lastSky = light.Count - 1;
                }
            }
            // A frame every third of a second, once the name of what is held has faded (review 2, N3): the walk's first
            // half second is heard and measured, and not filmed.
            if (frame % 20 == 0 && h.Interface.HeldFor <= 0) frames.Add(shots.Save($"{frames.Count:D3}"));
            mostWings = Math.Max(mostWings, InView(h, Creatures.None));
            frame++;
        }
        h.AfterFrame = Each;
        // A moment stood where the walk begins, as a player stops at a sound: the meadow is heard before it is seen.
        h.For(3);
        bool through = true;
        foreach ((int X, int Y) goal in new[] { (doorIn.X, doorIn.Y), middle, (doorOut.X, doorOut.Y), end })
        {
            List<(int X, int Y)>? way = Hands.WayTo(h.World, Tile(), (x, y) => (x, y) == goal);
            through &= way != null && h.Follow(way);
        }
        int arrived = frame;
        // The last seconds of the walk out: stood where it ends, 15 tiles past the door or as many more as it takes to be out of hearing.
        h.For(3);
        h.AfterFrame = null;
        Check.That(h.Interface.Notes.Lines.Count == 0, "No note stood over the walk's frames.");
        Check.That(through && Tile() == end, $"The player walked in by the first door, to the middle and out by the second, to ({end.X}, {end.Y}): at ({Tile().X}, {Tile().Y}).");
        Console.WriteLine($"    critters: crossing, the window showed {mostWings} of the meadow's animals at most at once; {h.Session.Spawning.Came} came, {h.Session.Spawning.Aimed} tries aimed");

        Console.WriteLine($"    the light at the player's tile, {light.Count} tiles walked, under the sky from the {firstSky}th to the {lastSky}th: {string.Join(" ", light.Select(l => l.ToString("F2", System.Globalization.CultureInfo.InvariantCulture)))}");
        Check.That(firstSky >= 0, "The walk crossed ground under the sky.");
        List<string> wrong = Slope(light, firstSky, lastSky);
        Check.That(wrong.Count == 0, $"Into the meadow and out, the light is a slope, not a cut: {string.Join("; ", wrong)}.");

        // The sound: the wind is heard first while the meadow is still off the screen, and not in the walk's last seconds.
        double seconds = frame / 60.0;
        Console.WriteLine($"    the wind: first at {firstWindFrame / 60.0:F1} s (the sky {(skyShownAtFirstWind ? "on" : "off")} the screen), last at {lastWindFrame / 60.0:F1} s of {seconds:F1}; {mix.Counters.MostVoices} voices at the most, {mix.Counters.GaveWay} gave way");
        Check.That(firstWindFrame != null && !skyShownAtFirstWind, "The wind is first heard while the meadow is still off the screen.");
        Check.That(lastWindFrame != null && lastWindFrame < arrived, "No wind is heard in the last seconds of the walk out, stood where it ends.");
        // (A tile or two past the sky as many tiles of it are still within hearing as inside: the first gust there may be
        // as loud as the meadow's. The last heard is fainter, and none is louder than the one before.)
        Check.That(windGains.Count >= 1 && windGains[^1] < Soundscape.AmbientLevel && windGains.All(g => g <= Soundscape.AmbientLevel + 1e-9) && windGains.Zip(windGains.Skip(1)).All(p => p.Second <= p.First + 1e-9) && windPans.All(p => p > 0),
            $"Past the last tile under the sky the wind falls behind: no louder than in the meadow and fainter by the last, each no louder than the one before, from the meadow's side ({string.Join(", ", windGains.Select(g => g.ToString("F3", System.Globalization.CultureInfo.InvariantCulture)))}).");
        Check.Equal(0, mix.Counters.GaveWay, "No voice gave way in the walk.");

        Directory.CreateDirectory(Path.Combine(Repo.PathOf("build", "sounds"), "places"));
        float[] faded = [.. sound];
        int fade = Math.Min(faded.Length / 2, Tape.At(0.02));
        for (int i = 0; i < fade; i++)
            for (int c = 0; c < 2; c++)
                faded[faded.Length - (i + 1) * 2 + c] *= (float)Fades.Rise(i / (double)fade);
        Wav.Write(Repo.PathOf("build", "sounds", "places", "walk.wav"), faded, 2);

        // Back into the meadow, to the animal of its own nearest its middle (decision 0083): a still of it alive.
        Mob? wing = h.Session.Mobs.All.Where(OfTheMeadow).MinBy(m => Math.Abs(m.Body.X / TS - middle.X) + Math.Abs(m.Body.Y / TS - middle.Y));
        Check.That(wing != null, $"Animals came to the meadow ({h.Session.Mobs.All.Count(OfTheMeadow)}).");
        (int wx, int wy) = (Num.FloorToInt(wing!.Body.X / TS), Num.FloorToInt(wing.Body.Y / TS));
        // (to stand off it by more than any animal's shyness, four tiles, so it does not run from the small window)
        List<(int X, int Y)>? toWing = Hands.WayTo(h.World, Tile(), (x, y) => Math.Abs(x - wx) <= 6 && Math.Abs(y - wy) <= 2 && Math.Abs(x - wx) + Math.Abs(y - wy) >= 5);
        Check.That(toWing != null && h.Follow(toWing), "The player walked back to an animal of the meadow.");
        h.For(0.5);
        int alive = InView(h, Creatures.None);
        Repo.SaveShot("places/meadow-alive.png", shots.Draw());
        Console.WriteLine($"    critters: by the nearest animal the window shows {alive}");
        Check.That(alive > 0, $"Walked back into the meadow, the window shows its animals ({alive}).");

        // A still at the meadow's north rim, where the rays of the day stand.
        int column = meadow.X + meadow.Width / 2, rim = meadow.Y;
        while (rim < meadow.Y + meadow.Height && !Tiles.IsSky[h.World.GetTile(TileLayer.Ground, column, rim)]) rim++;
        // (To the tile three in from the rim or one beside it: a thing may stand on the very tile.)
        List<(int X, int Y)>? toRim = Hands.WayTo(h.World, Tile(), (x, y) => Math.Abs(x - column) <= 1 && Math.Abs(y - (rim + 3)) <= 1);
        Check.That(toRim != null && h.Follow(toRim), $"The player walked back to the meadow's north rim ({column}, {rim + 3}).");
        h.For(1.5);
        Repo.SaveShot("places/meadow-north-rim.png", shots.Draw());
        Check.That(shots.World.RaysDrawn > 0, $"At the meadow's north rim the rays of the day show ({shots.World.RaysDrawn}).");

        const int perRow = 4, gap = 6;
        int wide = h.Wide / 2, high = h.High / 2, rows = (frames.Count + perRow - 1) / perRow;
        var sheet = new PixelCanvas(perRow * (wide + gap) + gap, rows * (high + gap) + gap) { Smooth = true };
        sheet.Fill(Rgba.Hex("#2a2438"));
        for (int i = 0; i < frames.Count; i++) sheet.DrawImage(frames[i], gap + i % perRow * (wide + gap), gap + i / perRow * (high + gap), wide, high);
        Repo.SaveShot("places/walk-film.png", sheet);
    }

    [GpuTest]
    public static void AMeadowScreenIsDayAndAPondScreenIsCave(Renderer2D renderer)
    {
        // A 480 by 270 screen at the middle of the first meadow, and of the first pond, that the plans of the seeds from 1
        // place, drawn as the window draws the world under the game's light.
        var art = new ArtLibrary();
        double DarkShare(string kind, string shot)
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                var plan = new Plan(seed);
                int index = plan.Structures.IndexOf(kind);
                Laid? laid = plan.PlacedIn(-320, -320, 319, 319).Where(l => l.Kind == index).MinBy(l => Math.Abs(l.X) + Math.Abs(l.Y));
                if (laid == null) continue;
                GameSession session = NewGame.Start(seed);
                session.Spawning.Quiet = true;
                double mx = laid.X + laid.Width / 2.0, my = laid.Y + laid.Height / 2.0;
                session.Generation.EnsureAround(mx * TS, my * TS);
                session.Player.StandAt(mx * TS, my * TS);
                var h = new Hands(session, art, wide: 480, high: 270);
                h.For(1.5);
                using var shots = new WindowShots(renderer, art, h, Folder);
                using var canvas = new GpuCanvas(renderer, h.Wide, h.High, depth: true);
                using var world = new WorldRenderer(h.World, renderer, art);
                renderer.Begin(canvas);
                h.Playing.DrawWorld(world, h.Session.Clock);
                renderer.End();
                PixelCanvas picture = canvas.Read();
                Repo.SaveShot($"places/{shot}.png", picture);
                int dark = 0;
                for (int y = 0; y < picture.Height; y++)
                    for (int x = 0; x < picture.Width; x++)
                    {
                        Rgba p = picture.GetPixel(x, y);
                        if (Math.Max(p.R, Math.Max(p.G, p.B)) < 32) dark++;
                    }
                double share = dark / (double)(picture.Width * picture.Height);
                Console.WriteLine($"    seed {seed}: the {kind} at ({laid.X}, {laid.Y}), its screen {share:P0} dark");
                return share;
            }
            Check.That(false, $"Some seed from 1 to 40 places a {kind}.");
            return 0;
        }
        Check.That(DarkShare("meadow", "meadow-screen") < 0.1, "Under a tenth of a meadow's screen is dark: it is day.");
        Check.That(DarkShare("pond", "pond-screen") > 1 / 3.0, "More than a third of a pond's screen is dark: it is the cave's.");
    }

    [GpuTest]
    public static void APondWalkedToIsAlive(Renderer2D renderer)
    {
        // Seed 1's first-area pond, with the critter lines and no wait: the player stands 36 tiles off for half a minute,
        // as one walking by would be in the band, then walks to its door. Mudhops are on its bank, in sight.
        GameSession session = NewGame.Start(1, tables: Critters);
        Plan plan = session.Generation.Plan!;
        Laid pond = plan.PlacedIn(-120, -120, 120, 120).First(l => l.Kind == plan.Structures.IndexOf("pond"));
        session.Player.StandAt((pond.Go.X + 36 + 0.5) * TS, (pond.Go.Y + 0.5) * TS);
        for (int t = 0; t < 30 * 60; t++) session.Step();
        session.Generation.EnsureAround((pond.Go.X + 0.5) * TS, (pond.Go.Y + 0.5) * TS);
        session.Player.StandAt((pond.Go.X + 0.5) * TS, (pond.Go.Y + 0.5) * TS);
        var art = new ArtLibrary();
        // A window of 960 by 540 at its fitting scale shows 480 by 270 art pixels, as one of 1920 by 1080 does.
        var h = new Hands(session, art, wide: 960, high: 540);
        h.For(1.5);
        int hops = InView(h, Creatures.Mudhop);
        // Then a few steps towards the nearest, so that it stands in the small light the player carries.
        Mob? nearest = session.Mobs.All.Where(m => m.Kind.Id == Creatures.Mudhop).MinBy(m => Math.Abs(m.Body.X - session.Player.Body.X) + Math.Abs(m.Body.Y - session.Player.Body.Y));
        if (nearest != null)
        {
            (int mx, int my) = (Num.FloorToInt(nearest.Body.X / TS), Num.FloorToInt(nearest.Body.Y / TS));
            List<(int X, int Y)>? way = Hands.WayTo(h.World, (Num.FloorToInt(session.Player.Body.X / TS), Num.FloorToInt(session.Player.Body.Y / TS)), (x, y) => Math.Abs(x - mx) + Math.Abs(y - my) <= 2);
            if (way != null) h.Follow(way);
            h.For(0.5);
        }
        using var shots = new WindowShots(renderer, art, h, Folder);
        Repo.SaveShot("places/pond-alive.png", shots.Draw());
        Console.WriteLine($"    critters: the window showed {hops} mudhops at seed 1's pond's door ({pond.X}, {pond.Y}); {session.Spawning.Came} came, {session.Spawning.Aimed} tries aimed");
        Check.That(hops > 0, $"At the pond's door, the window shows mudhops ({hops}).");
    }

    [GpuTest]
    public static void AGroveGatheredBloomsAgain(Renderer2D renderer)
    {
        // Seed 1's nearest grove (/go grove), quiet: the trees and flowers round the player gathered and picked with a
        // stone pick's harm, from where the player stands, and what fell taken up. A still of it bare, and another
        // fifteen minutes on (/time pass), all in bloom again (decision 0076).
        var art = new ArtLibrary();
        GameSession session = NewGame.Start(1);
        session.Spawning.Quiet = true;
        var h = new Hands(session, art, wide: 960, high: 540);
        h.Say("/go grove");
        h.For(1.5);
        int px = Num.FloorToInt(session.Player.Body.X / TS), py = Num.FloorToInt(session.Player.Body.Y / TS);
        var trees = new List<(int X, int Y)>();
        var flowers = new List<(int X, int Y)>();
        // (The grove's door is on its grass and its trees stand on the petals within: as far as the window shows.)
        for (int y = py - 8; y <= py + 8; y++)
            for (int x = px - 14; x <= px + 14; x++)
            {
                ushort thing = session.World.GetTile(TileLayer.Object, x, y);
                if (thing == Tiles.BlossomTree && trees.Count < 4) trees.Add((x, y));
                if (thing == Tiles.Flowers && flowers.Count < 12) flowers.Add((x, y));
            }
        Check.That(trees.Count >= 2, $"Trees stand round the grove's door ({trees.Count}), and flowers ({flowers.Count}).");
        int harm = Items.Of(Items.StonePick).Harm;
        foreach ((int x, int y) in trees)
            while (session.World.GetTile(TileLayer.Object, x, y) == Tiles.BlossomTree)
                session.Digging.Strike(x, y, harm, 1, (session.Player.Body.X, session.Player.Body.Y));
        foreach ((int x, int y) in flowers) session.Digging.Strike(x, y, harm);
        h.For(1);
        for (int tries = 0; tries < 16 && session.Drops.All.Count > 0; tries++)
        {
            Drop drop = session.Drops.All.MinBy(d => Math.Abs(d.Body.X - session.Player.Body.X) + Math.Abs(d.Body.Y - session.Player.Body.Y))!;
            h.WalkTo(drop.Body.X / TS, drop.Body.Y / TS);
            h.For(0.3);
        }
        h.WalkTo(px + 0.5, py + 0.5);
        h.For(Notes.Shown + Notes.Fades + 0.2);
        using var shots = new WindowShots(renderer, art, h, Folder);
        Check.That(trees.All(p => session.World.GetTile(TileLayer.Object, p.X, p.Y) == Tiles.BareTree), "The trees gathered stand bare.");
        Check.That(session.Player.Bag.CountOf(Items.Blossom) >= trees.Count, $"Their blossoms were taken up ({session.Player.Bag.CountOf(Items.Blossom)} from {trees.Count} trees).");
        Repo.SaveShot("places/grove-gathered.png", shots.Draw(pointer: false));
        foreach (string span in new[] { "8m", "7m" })
        {
            h.Say($"/time pass {span}");
            Check.That(h.Until(() => session.Passing == 0, 30), $"{span} passes.");
        }
        // The console's words fade in real time: let them go, as the garden's still does (GrowthFilmTests).
        h.For(12);
        Repo.SaveShot("places/grove-again.png", shots.Draw(pointer: false));
        Console.WriteLine($"    places: in seed 1's grove, {trees.Count} trees gathered and {flowers.Count} flowers picked; 15 minutes on, " +
            $"{trees.Count(p => session.World.GetTile(TileLayer.Object, p.X, p.Y) == Tiles.BlossomTree)} trees and {flowers.Count(p => session.World.GetTile(TileLayer.Object, p.X, p.Y) == Tiles.Flowers)} flowers again");
        Check.That(trees.All(p => session.World.GetTile(TileLayer.Object, p.X, p.Y) == Tiles.BlossomTree), "Fifteen minutes on, every tree is in bloom again.");
        Check.That(flowers.All(p => session.World.GetTile(TileLayer.Object, p.X, p.Y) == Tiles.Flowers), "And every flower has flowered again.");
    }
}
