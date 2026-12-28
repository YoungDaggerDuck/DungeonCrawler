// Critters drawn and heard (decision 0074): every creature has its three facings in every frame it has, the motewing's
// wings beating between two; a motewing hovers and bobs over its shadow and a mudhop hops as it moves, by the clock and
// out of step by their ids; and a mudhop within hearing calls now and then, never oftener than its wait, which the
// world never knows of.

using Engine;
using Engine.Audio;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Audio;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class CritterArtTests
{
    const int TS = World.TS;

    static readonly Lazy<SoundBank> Library = new(SoundLibrary.Make);

    [Test]
    public static void EveryCreatureHasItsThreeFacings()
    {
        var art = new ArtLibrary();
        foreach (CreatureKind creature in Creatures.All.Skip(1))
        {
            int frames = CreatureArt.Frames(creature.Id);
            int expected = creature.Name switch { "motewing" or "butterfly" or "rabbit" or "white-rabbit" => 2, "fawn" or "fox" or "leaf-creature" => 3, "bluebird" => 4, "turkey" => 10, "lamp-snail" => 2, _ when Creatures.IsGemBeetle(creature.Id) => 2, _ => 1 };
            Check.Equal(expected, frames, $"The {creature.Name} has {frames} frames: two for wings, for a hop and for a crawl, three for a walk, four for a bird.");
            foreach (Facing facing in Enum.GetValues<Facing>())
                for (int frame = 0; frame < frames; frame++)
                {
                    Picture picture = art.Creature(creature.Id, facing, frame: frame), mirrored = art.Creature(creature.Id, facing, mirrored: true, frame: frame);
                    Check.That(picture.Width > 0 && picture.Height > 0, $"The {creature.Name} has a picture facing {facing} in frame {frame}.");
                    Check.That(mirrored.Width == picture.Width && mirrored.Height == picture.Height, $"The {creature.Name} mirrored is as big ({facing}, frame {frame}).");
                    PixelCanvas colour = picture.Colour;
                    for (int y = 0; y < colour.Height; y++)
                        for (int x = 0; x < colour.Width; x++)
                            if (colour.GetPixel(x, y).A is not (0 or 255))
                                Check.That(false, $"The {creature.Name}'s picture ({facing}, frame {frame}) has hard edges: ({x}, {y}) is half there.");
                }
            string? refused = null;
            try { _ = CreatureArt.Paint(creature.Id, Facing.Front, frames); }
            catch (ArgumentOutOfRangeException e) { refused = e.Message; }
            Check.That(refused != null, $"A frame the {creature.Name} has not is refused.");
        }
        // A sheet for the owner: each critter in each facing and frame, on a tile of grass, eight times its size.
        var tiles = new List<PixelCanvas>();
        foreach (ushort critter in Creatures.All.Where(c => c.Critter).Select(c => c.Id))
            foreach (Facing facing in Enum.GetValues<Facing>())
                for (int frame = 0; frame < CreatureArt.Frames(critter); frame++)
                {
                    var tile = new PixelCanvas(24, 24);
                    tile.Fill(Rgba.Hex("#4f8a3c"));
                    PixelCanvas figure = art.Creature(critter, facing, frame: frame).Colour;
                    tile.DrawImage(figure, (24 - figure.Width) / 2, 24 - figure.Height - 2);
                    tiles.Add(Pixels.Enlarged(tile, 8));
                }
        Repo.SaveShot("places/critters.png", Pixels.Row(8, [.. tiles]));

        foreach (Facing facing in Enum.GetValues<Facing>())
        {
            PixelCanvas open = art.Creature(Creatures.Motewing, facing).Colour, up = art.Creature(Creatures.Motewing, facing, frame: 1).Colour;
            Check.That(open.Width == up.Width && open.Height == up.Height && Pixels.Hash(open) != Pixels.Hash(up),
                $"The motewing's two frames are one size and differ: its wings open and beaten up ({facing}).");
        }

        // The meadow's animals (decision 0083): what walks has two steps that differ from each other and from standing;
        // a rabbit that moves is stretched and hops no higher than four pixels; a bluebird in flight from the player
        // shows its wings, up and down, and is over ten pixels up; standing, nothing is lifted but what hovers.
        foreach (ushort walker in new[] { Creatures.Fawn, Creatures.Fox, Creatures.LeafCreature })
            foreach (Facing facing in Enum.GetValues<Facing>())
            {
                ulong stand = Pixels.Hash(art.Creature(walker, facing).Colour), one = Pixels.Hash(art.Creature(walker, facing, frame: 1).Colour), two = Pixels.Hash(art.Creature(walker, facing, frame: 2).Colour);
                Check.That(stand != one && one != two && stand != two, $"A {Creatures.Of(walker).Name}'s standing and its two steps differ ({facing}).");
            }
        var steps = new HashSet<int>();
        double highest = 0;
        for (int t = 0; t < 240; t++)
        {
            steps.Add(CreatureArt.FrameAt(Creatures.Fawn, t / 60.0, 3, moving: true));
            highest = Math.Max(highest, CreatureArt.Lift(Creatures.Rabbit, t / 60.0, 3, moving: true));
            Check.That(CreatureArt.FrameAt(Creatures.Bluebird, t / 60.0, 3, moving: true, fleeing: true) >= 2, "A bluebird in flight shows its flight frames.");
        }
        Check.That(steps.SetEquals([1, 2]), "A fawn walking shows its two steps, turn about.");
        Check.Equal(0, CreatureArt.FrameAt(Creatures.Fawn, 1.0, 3), "And standing, it stands.");
        Check.That(highest > 3 && highest <= CreatureArt.RabbitHopHigh, $"A rabbit hops four pixels high at the most ({highest:F1}).");
        Check.Equal(1, CreatureArt.FrameAt(Creatures.Rabbit, 1.0, 3, moving: true), "And is stretched while it moves.");
        Check.That(CreatureArt.Lift(Creatures.Bluebird, 1.0, 3, moving: true, fleeing: true) > 10 && CreatureArt.Lift(Creatures.Bluebird, 1.0, 3, moving: false) == 0, "A bluebird in flight is over ten pixels up, and on the ground it stands.");
        Check.That(CreatureArt.Lift(Creatures.Butterfly, 1.0, 3, moving: false) > 2 && CreatureArt.Lift(Creatures.Fawn, 1.0, 3, moving: true) == 0, "A butterfly hovers; a fawn walks on the ground.");

        // A bird sits on things (decision 0083): a bluebird stopped on a boulder's tile, at three places in the tile, is
        // drawn with its feet on the stone's top, in front of the stone, with no shadow on the grass; one on bare grass
        // stands on the ground; a motewing over a boulder hovers as it does anywhere.
        foreach ((double dx, double dy) in new[] { (0.2, 0.2), (0.5, 0.5), (0.8, 0.9) })
        {
            var perch = new Play(new TextMap("^^^^^^^^^^^^", "^@^^^^^^^^^^", "^^^^^^^^^^^^", "^^^^^^^^^^^^"));
            perch.World.SetTile(TileLayer.Object, 6, 2, Tiles.Boulder);
            Mob bird = perch.Spawn(Creatures.Bluebird, 6 + dx, 2 + dy), onGrass = perch.Spawn(Creatures.Bluebird, 9.5, 2.5), wing = perch.Spawn(Creatures.Motewing, 6 + dx, 2 + dy);
            var sitting = new Scene(art);
            sitting.Build(perch.Session, 1);
            Mover sat = sitting.Movers.Single(m => m.Order == 3 && m.Id == bird.Id), stood = sitting.Movers.Single(m => m.Order == 3 && m.Id == onGrass.Id), hovering = sitting.Movers.Single(m => m.Order == 3 && m.Id == wing.Id);
            int top = 3 * TS - ObjectArt.PerchHeight(Tiles.Boulder);
            Check.That(Math.Abs(sat.Y - sat.H - top) < 1e-9, $"A bluebird on a boulder's tile stands on the stone's top, wherever in the tile it stopped ({sat.Y - sat.H:F1} against {top}).");
            Check.That(sat.Y > 3 * TS && sat.ShadowWidth == 0, "It is drawn in front of the stone, and casts no shadow on the grass.");
            Check.That(stood.H == 0 && stood.ShadowWidth > 0, "A bluebird on bare grass stands on the ground.");
            Check.That(hovering.H > 2 && hovering.H < 8, "A motewing over a boulder hovers as it does anywhere.");
        }

        // The scene: two motewings and a mudhop on a meadow, over ten seconds of ticks.
        var play = new Play(new TextMap(
            "^^^^^^^^^^^^",
            "^@^^^^^^^^^^",
            "^^^^^^^^^^^^",
            "^^^^^^^^^^^^"));
        Mob a = play.Spawn(Creatures.Motewing, 4.5, 1.5), b = play.Spawn(Creatures.Motewing, 6.5, 1.5), hop = play.Spawn(Creatures.Mudhop, 9.5, 2.5);
        var scene = new Scene(art);
        var heights = new List<double>();
        int frameChanges = 0, outOfStep = 0, lastFrame = -1;
        double hopHighest = 0;
        int hopStood = 0, hopRose = 0;
        for (int t = 0; t < 600; t++)
        {
            play.Session.Step();
            scene.Build(play.Session, 1);
            Mover wa = scene.Movers.Single(m => m.Order == 3 && m.Id == a.Id), wb = scene.Movers.Single(m => m.Order == 3 && m.Id == b.Id);
            Mover mh = scene.Movers.Single(m => m.Order == 3 && m.Id == hop.Id);
            heights.Add(wa.H);
            int frame = CreatureArt.FrameAt(Creatures.Motewing, play.Session.Clock, a.Id);
            if (lastFrame >= 0 && frame != lastFrame) frameChanges++;
            lastFrame = frame;
            if (frame != CreatureArt.FrameAt(Creatures.Motewing, play.Session.Clock, b.Id) || Math.Abs(wa.H - wb.H) > 0.5) outOfStep++;
            Check.That(ReferenceEquals(wa.Picture, art.Creature(Creatures.Motewing, Heading(a), Heading(a) == Facing.Side && a.Heading == global::Game.Sim.Heading.West, frame).Colour),
                $"The motewing is drawn in the frame of the clock ({frame}).");
            bool moving = hop.Body.X != hop.PreviousX || hop.Body.Y != hop.PreviousY;
            if (!moving) { if (mh.H != 0) Check.That(false, $"A mudhop standing is on the ground ({mh.H:0.0})."); hopStood++; }
            else if (mh.H > 0) hopRose++;
            hopHighest = Math.Max(hopHighest, mh.H);
        }
        Check.That(heights.All(h => h >= CreatureArt.HoverHigh - CreatureArt.HoverBob - 0.01 && h <= CreatureArt.HoverHigh + CreatureArt.HoverBob + 0.01) && heights.Max() - heights.Min() > 1,
            $"A motewing hovers over its shadow and bobs ({heights.Min():0.0} to {heights.Max():0.0} pixels).");
        Check.That(frameChanges >= 100, $"Its wings beat ({frameChanges} changes in ten seconds).");
        Check.That(outOfStep > 150, $"Two motewings side by side are out of step ({outOfStep} ticks of 600).");
        Check.That(hopHighest <= CreatureArt.HopHigh + 0.01, $"A mudhop's hop is low ({hopHighest:0.0} pixels).");
        Console.WriteLine($"  critters drawn: the motewing from {heights.Min():0.0} to {heights.Max():0.0} pixels up, {frameChanges} wing beats in 10 s; the mudhop stood {hopStood} ticks, rose on {hopRose}");

        Check.That(hopRose > 10, $"A mudhop that moves hops off the ground ({hopRose} ticks of {hopRose + hopStood}).");
    }

    static Facing Heading(Mob mob) => mob.Heading switch
    {
        global::Game.Sim.Heading.South => Facing.Front,
        global::Game.Sim.Heading.North => Facing.Back,
        _ => Facing.Side,
    };

    [Test]
    public static void AMudhopWithinHearingCallsNoOftenerThanItsWait()
    {
        // A bank of silt, the player at its west end: a mudhop 6 tiles off, within hearing, and one 40 off, past it.
        var play = new Play(new TextMap(
            "_______________________________________________",
            "_@_____________________________________________",
            "_______________________________________________"));
        GameSession session = play.Session;
        Mob near = play.Spawn(Creatures.Mudhop, 7.5, 1.5);
        play.Spawn(Creatures.Mudhop, 45.5, 1.5);
        Check.Equal("call.mudhop", Creatures.Of(Creatures.Mudhop).Call, "A mudhop calls.");
        Check.That(Library.Value.Named("call.mudhop") is { } call && call.Takes.Count > 0, "Its call is in the library.");
        foreach (CreatureKind kind in Creatures.All.Where(k => k.Call.Length > 0))
            Check.That(SoundNames.All().Contains(kind.Call), $"The {kind.Name}'s call is a name of the content's ({kind.Call}).");
        double wait = Soundscape.CallWait(near.Id);
        Check.That(wait >= Soundscape.CallShortest && wait <= Soundscape.CallLongest, $"Its wait is {Soundscape.CallShortest} to {Soundscape.CallLongest} s ({wait:0.0}).");

        ulong hash = session.Hash();
        uint chance = session.Random.State;
        var mixer = new Mixer(Library.Value);
        var scape = new Soundscape(Library.Value, mixer, 11);
        scape.Listen(session);
        var block = new float[Mixer.Block * 2];
        long owed = 0;
        const double Seconds = 120;
        for (int f = 0; f < Seconds * 60; f++)
        {
            scape.Frame(1 / 60.0);
            for (owed += Tape.Rate / 60; owed >= Mixer.Block; owed -= Mixer.Block) mixer.Render(block);
        }
        Console.WriteLine($"  critters heard: a mudhop within hearing called {scape.Calls} times in {Seconds} s, its wait {wait:0.0} s");
        Check.That(scape.Calls <= (int)(Seconds / wait) + 1, $"It calls no oftener than its wait ({scape.Calls} in {Seconds} s).");
        Check.That(scape.Calls >= (int)(Seconds / wait) - 1, $"And it calls once a wait, the one past hearing never ({scape.Calls}).");
        Check.Equal(0, mixer.Counters.GaveWay, "No voice gave way.");
        Check.Equal(hash, session.Hash(), "The world knows nothing of it.");
        Check.Equal(chance, session.Random.State, "And draws nothing for it.");

        // A frame of it makes nothing.
        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int f = 0; f < 240 * 4; f++) scape.Frame(1 / 60.0);
        Check.Equal(0L, GC.GetAllocatedBytesForCurrentThread() - before, "Frames of calls heard make nothing new, in bytes all told.");
    }
}
