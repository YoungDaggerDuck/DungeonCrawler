// The first playable, played (the brief's "first playable is done when"): a new game of seed 1, and a script
// that does each thing a new player can, with keys, a pointer and a gamepad, through the game's own frame
// (tests/Support/Hands.cs). It checks each as it goes:
//
//   walk a figure with three facings round a torch-lit first cave, by keyboard and mouse or gamepad;
//   dig through earth, fail to dig stone with a weak tool, pick up what falls, place it again;
//   set a torch and see the floor behind a wall stay dark;
//   loose an arrow that stops at a wall;
//   be noticed, chased and struck by a creature, strike it back, see it flash and be pushed, kill it and
//   take what it leaves;
//   die, and wake where they started.
//
// The script names each moment as it comes, so that FirstPlayableFilmTests.cs can take a frame of it through
// the real renderer. It finds its places from what stands in the first cave of the seed (Game.Gen's StartRoom) and its
// way through the cave by searching the world, so a change to generation does not break it.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class FirstPlayableTests
{
    public const int Seed = 1;
    const int TS = World.TS;

    // The tile a thing that stands is worked on from: one beside it, on open floor, the one nearest to the player; and the tile across it from there.
    static ((int X, int Y) From, (int X, int Y) Across) Beside(World world, Player player, (int X, int Y) at)
    {
        var from = new[] { (1, 0), (-1, 0), (0, 1), (0, -1) }.Select(d => (X: at.X + d.Item1, Y: at.Y + d.Item2)).Where(t => world.IsOpen(t.X, t.Y) && Hands.WayTo(world, TileOf(player.Body), (x, y) => (x, y) == t) != null || t == TileOf(player.Body))
            .MinBy(t => Math.Abs(t.X + 0.5 - player.Body.X / TS) + Math.Abs(t.Y + 0.5 - player.Body.Y / TS));
        return (from, (2 * at.X - from.X, 2 * at.Y - from.Y));
    }

    /// <summary>How much torchlight falls on a tile's floor, from every torch that stands near it. 0 is none: only what is carried shows it.</summary>
    public static double TorchLight(World world, int tx, int ty)
    {
        LightKind kind = Tiles.Of(Tiles.Torch).Light!;
        int reach = (int)Math.Ceiling(kind.Reach);
        var stamp = new LightStamp();
        double sum = 0;
        for (int y = ty - reach; y <= ty + reach; y++)
            for (int x = tx - reach; x <= tx + reach; x++)
            {
                if (world.GetTile(TileLayer.Object, x, y) != Tiles.Torch) continue;
                stamp.Make(world, x + 0.5, y + 0.5, kind.Reach);
                if (stamp.Covers(tx, ty)) sum += stamp.Share[(ty - stamp.Y0) * stamp.Size + (tx - stamp.X0)];
            }
        return sum;
    }

    static (int X, int Y) TileOf(in Body body) => (Num.FloorToInt(body.X / TS), Num.FloorToInt(body.Y / TS));

    static double Far(in Body a, in Body b) => Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y));

    /// <summary>
    /// Plays the first playable from a new game, checking each thing as it is done. `moment` is told the
    /// name of each thing as it happens; `afterFrame` is called after every frame.
    /// </summary>
    public static Hands Play(Action<Hands, string>? moment = null, ArtLibrary? art = null, Action<Hands>? afterFrame = null)
    {
        var h = new Hands(NewGame.Start(Seed), art) { AfterFrame = afterFrame };
        GameSession session = h.Session;
        World world = h.World;
        Player player = h.Player;
        Scene scene = h.Playing.Scene;
        void Moment(string name) => moment?.Invoke(h, name);
        double startX = player.Body.X, startY = player.Body.Y;

        // ---- A new game ----
        StartRoom room = session.Generation.Plan!.Room;
        Check.That(room.Covers(0, 0) && world.IsOpen(0, 0), "A new player stands in the first cave, on open ground.");
        Check.That(player.Bag.CountOf(Items.WoodPick) == 1 && player.Bag.CountOf(Items.Torch) == 8 && player.Bag.CountOf(Items.WoodSword) == 1 && player.Bag.CountOf(Items.WoodBow) == 1,
            "They carry a pick, eight torches, a sword and a bow.");
        double dimmest = double.MaxValue;
        foreach ((int x, int y) in room.Open)
            if (!room.Doors.Any(d => Math.Abs(d.X - x) + Math.Abs(d.Y - y) <= 3)) dimmest = Math.Min(dimmest, TorchLight(world, x, y));
        Check.That(dimmest > 0.1, $"It is torch-lit from end to end (its dimmest floor has {dimmest:0.00} of a torch's light).");
        Check.That(!session.Mobs.All.Any(m => room.Covers(TileOf(m.Body).X, TileOf(m.Body).Y)), "And nobody else is in it.");
        Moment("a new game");

        // ---- Walking, by keyboard: four sides, each lit from the same way ----
        h.PointAt(0.5, 2.5);
        foreach ((Keys key, Heading heading, int dx, int dy) in new[] { (Keys.A, Heading.West, -1, 0), (Keys.W, Heading.North, 0, -1), (Keys.D, Heading.East, 1, 0), (Keys.S, Heading.South, 0, 1) })
        {
            double x0 = player.Body.X, y0 = player.Body.Y;
            h.Down(key).For(0.5);
            double walked = (player.Body.X - x0) * dx + (player.Body.Y - y0) * dy;
            Check.Equal(heading, player.Heading, $"Holding {key}, the figure faces {heading}.");
            Check.That(player.Walking && walked > 24, $"And walks that way ({walked:0} pixels in half a second).");
            Check.That(scene.Movers.Any(m => Enumerable.Range(0, FigureArt.Steps).Any(step => ReferenceEquals(m.Picture, scene.Figure(heading, FigurePose.Walk + step)))), $"It is drawn facing {heading}.");
            if (key == Keys.W) Moment("walking");
            h.Up(key).For(0.2);
        }
        PixelCanvas front = scene.Figure(Heading.South), back = scene.Figure(Heading.North), east = scene.Figure(Heading.East), west = scene.Figure(Heading.West);
        Check.That(!front.SamePixels(back) && !front.SamePixels(east) && !back.SamePixels(east), "The figure is seen from its front, its back and its side.");
        Check.That(!east.SamePixels(west) && !west.SamePixels(Sprites.Mirrored(east)), "Facing west it is a picture of its own, not its other side mirrored: the light stays where it is.");

        // ---- Walking, by gamepad: the left stick walks, the right stick aims, the trigger uses ----
        h.RestPointer();
        double padX = player.Body.X;
        h.LeftStick(1, 0).For(0.4);
        Check.That(player.Body.X > padX + 18 && player.Heading == Heading.East, "The left stick walks the figure, and it faces the way it goes.");
        h.LeftStick(0, 0).RightStick(0, -1).For(0.1);
        Check.That(h.Playing.Controls.StickAims, "The right stick takes the aim.");
        (int px, int py) = TileOf(player.Body);
        Check.That(player.Target is { } aimed && aimed.X == px && aimed.Y < py, "Pushed up, it aims at a tile north of the figure, within reach.");
        h.Press(Buttons.RightShoulder);
        Check.Equal(1, player.Slot, "The right shoulder steps on a slot.");
        h.Press(Buttons.LeftShoulder);
        Check.Equal(0, player.Slot, "The left shoulder steps back.");
        h.Trigger(1).For(0.1);
        Check.That(player.SinceUse < 0.2 && player.Heading == Heading.North, "The right trigger uses what is held, towards the aim.");
        h.Trigger(0).RightStick(0, 0).LeftStick(-1, 0).For(0.4);
        h.LetGo().PointAt(0.5, 2.5).For(0.2);
        Check.That(!h.Playing.Controls.StickAims, "Moving the pointer takes the aim back.");

        // ---- Digging earth, and taking what falls ----
        (int X, int Y) earth = room.Earth[0];
        ((int X, int Y) from, _) = Beside(world, player, earth);
        Check.That(h.WalkTo(from.X + 0.5, from.Y + 0.5), "The player walks up to the earth that stands there.");
        h.Hold(Items.WoodPick).PointAtTile(earth.X, earth.Y).Button();
        bool cracked = false;
        Check.That(h.Until(() =>
        {
            if (!cracked && session.Digging.HealthLeft(earth.X, earth.Y) < 0.7)
            {
                cracked = true;
                Check.That(scene.Cracks.Count == 1, "Struck, the earth shows cracks.");
                Moment("digging earth");
            }
            return !world.IsWall(earth.X, earth.Y);
        }, 4), "A pick digs it away.");
        h.Button(false);
        Check.That(cracked, "It took more than one strike.");
        Check.That(h.Sounds.Contains("dig.earth") && h.Sounds.Contains("break.earth"), "Digging and breaking can be heard.");
        Check.That(h.WalkTo(earth.X + 0.5, earth.Y + 0.5), "The player walks where the earth was.");
        void Gathers(double atMost) => Check.That(h.Until(() =>
        {
            Drop? lies = session.Drops.All.FirstOrDefault(static d => d.Age > 0.3);
            if (lies == null) return session.Drops.All.Count == 0;
            h.WalkTowards(lies.Body.X / TS, lies.Body.Y / TS);
            return false;
        }, atMost), "And over what fell.");
        Gathers(6);
        h.LetGo();
        Check.Equal(1, player.Bag.CountOf(Items.Earth), "The earth that was dug is now carried.");
        Check.That(h.Sounds.Contains("pickup"), "Taking it can be heard.");
        Moment("through the earth");

        // ---- Stone is too hard for a first pick ----
        (int X, int Y) pillar = room.Pillar[0];
        (from, (int X, int Y) across) = Beside(world, player, pillar);
        Check.That(h.WalkTo(from.X + 0.5, from.Y + 0.5), "The player walks up to the stone.");
        (double stoodX, double stoodY) = (player.Body.X, player.Body.Y);
        h.Hold(Items.WoodPick).PointAtTile(pillar.X, pillar.Y).Button().For(1.6).Button(false);
        Check.Equal(Tiles.StoneWall, world.GetTile(TileLayer.Wall, pillar.X, pillar.Y), "After four strikes of a wooden pick, the stone still stands.");
        Check.Equal(1.0, session.Digging.HealthLeft(pillar.X, pillar.Y), "Without a scratch.");
        Check.That(h.Sounds.Count(s => s == "clank") >= 3, "Each strike rings off it.");
        Check.That(Math.Abs(player.Body.X - stoodX) + Math.Abs(player.Body.Y - stoodY) < 0.5, "And the player stands where they stood: nothing throws them back (decision 0248).");
        Moment("stone is too hard");

        // ---- Placing it again ----
        Check.That(h.WalkTo(Beside(world, player, earth).From.X + 0.5, Beside(world, player, earth).From.Y + 0.5), "The player goes back.");
        h.Hold(Items.Earth).PointAtTile(earth.X, earth.Y).Click();
        Check.Equal(Tiles.EarthWall, world.GetTile(TileLayer.Wall, earth.X, earth.Y), "Earth that was dug is placed again where it stood.");
        Check.Equal(0, player.Bag.CountOf(Items.Earth), "None is left.");
        Check.That(h.Sounds.Contains("place.earth"), "Placing can be heard.");
        Moment("earth placed again");

        // ---- A torch, and the floor behind a wall ----
        (from, across) = Beside(world, player, pillar);
        while (world.IsWall(across.X, across.Y)) across = (across.X + Math.Sign(across.X - from.X), across.Y + Math.Sign(across.Y - from.Y)); // (it may be more than one block deep)
        (int sideX, int sideY) = from.X == pillar.X ? (1, 0) : (0, 1);
        (int X, int Y) stands = new[] { (from.X + sideX, from.Y + sideY), (from.X - sideX, from.Y - sideY), (2 * from.X - pillar.X, 2 * from.Y - pillar.Y) }.First(t => world.IsOpen(t.Item1, t.Item2));
        Check.That(h.WalkTo(stands.X + 0.5, stands.Y + 0.5), "The player walks beside the pillar.");
        foreach ((int x, int y) in new[] { from })
            if (world.GetTile(TileLayer.Object, x, y) != Tiles.None) world.SetTile(TileLayer.Object, x, y, Tiles.None); // a loose stone may lie there
        double nearBefore = TorchLight(world, stands.X, stands.Y);
        h.Hold(Items.Torch).PointAtTile(from.X, from.Y).Click();
        Check.Equal(Tiles.Torch, world.GetTile(TileLayer.Object, from.X, from.Y), "They set a torch at the foot of it.");
        Check.Equal(7, player.Bag.CountOf(Items.Torch), "It came out of what they carry.");
        Check.That(TorchLight(world, stands.X, stands.Y) > nearBefore + 0.8, "The floor beside it is bright.");
        var alone = new LightStamp();
        alone.Make(world, from.X + 0.5, from.Y + 0.5, Tiles.Of(Tiles.Torch).Light!.Reach);
        double Share(int x, int y) => alone.Share[(y - alone.Y0) * alone.Size + (x - alone.X0)];
        Check.Equal(0.0, Share(across.X, across.Y), "The floor behind the stone takes none of it.");
        h.For(0.3);
        Moment("a torch, and the dark behind the stone");

        // ---- An arrow, to a wall ----
        // (Not so far up the screen from it that it lies under the hotbar, where a click is the hotbar's.)
        (int X, int Y) far = room.Open.Where(t => world.IsOpen(t.X, t.Y) && Math.Abs(t.Y - pillar.Y) <= 3 && Math.Max(Math.Abs(t.X - pillar.X), Math.Abs(t.Y - pillar.Y)) is >= 3 and <= 6 && Hands.WayTo(world, TileOf(player.Body), (x, y) => (x, y) == t) != null
            && Collision.FirstTile(world, (t.X + 0.5) * TS, (t.Y + 0.5) * TS, (pillar.X + 0.5) * TS, (pillar.Y + 0.5) * TS, Layers.Terrain) is { T: > 0.4 }).MaxBy(t => Math.Abs(t.X - pillar.X) + Math.Abs(t.Y - pillar.Y));
        Check.That(h.WalkTo(far.X + 0.5, far.Y + 0.5), "The player walks some way off.");
        double way0 = Math.Sqrt(Math.Pow((pillar.X + 0.5) * TS - player.Body.X, 2) + Math.Pow((pillar.Y + 0.5) * TS - player.Body.Y, 2));
        h.Hold(Items.WoodBow).PointAt(pillar.X + 0.5, pillar.Y + 0.5).Click();
        Check.Equal(1, session.Flight.All.Count, "The bow looses an arrow.");
        Shot arrow = session.Flight.All[0];
        double flown = 0;
        bool inFlight = false;
        Check.That(h.Until(() =>
        {
            flown = Math.Max(flown, Math.Sqrt((arrow.X - player.Body.X) * (arrow.X - player.Body.X) + (arrow.Y - player.Body.Y) * (arrow.Y - player.Body.Y)));
            if (!inFlight && flown > way0 / 2)
            {
                inFlight = true;
                Moment("an arrow");
            }
            return session.Flight.All.Count == 0;
        }, 2), "The arrow comes to an end.");
        Check.That(flown < way0 && flown > way0 - 1.5 * TS, $"It stopped at the stone ({flown / TS:0.0} tiles off, the stone's middle {way0 / TS:0.0}).");
        Check.That(h.Sounds.Contains("loose.bow") && h.Sounds.Contains("shot.lands"), "Loosing and landing can both be heard.");

        // ---- Out into the cave, to the first creature ----
        Plan plan = session.Generation.Plan!;
        World map = GenTests.Whole(Seed); // the cave as generation makes it: the player has yet to see it
        var lairs = new HashSet<(int, int)>(plan.Spawns.Select(static s => (s.X, s.Y)));
        List<(int X, int Y)>? way = Hands.WayTo(map, TileOf(player.Body), (x, y) => lairs.Contains((x, y)), 3000);
        Check.That(way != null, "There is a way on foot from the first cave to a creature's chamber.");
        Moment("setting out");
        int madeBefore = session.Generation.Made;
        bool Hunted() => session.Mobs.All.Any(static m => m.State is MobState.Chase or MobState.Attack);
        int halfWay = way!.Count / 2, steps = 0;
        h.Follow(way, () =>
        {
            if (TileOf(player.Body) == way[Math.Min(steps, way.Count - 1)]) steps++;
            if (steps == halfWay)
            {
                steps++;
                Moment("out in the cave");
            }
            return Hunted();
        });
        // If what lived there has wandered off, the player goes after the nearest until one of them notices.
        void Hunts() => Check.That(h.Until(() =>
        {
            if (Hunted()) return true;
            Mob? nearest = session.Mobs.All.Where(static m => m.Alive).MinBy(m => Far(m.Body, player.Body));
            if (nearest == null) return false;
            (int X, int Y) lair = TileOf(nearest.Body);
            List<(int X, int Y)>? after = Hands.WayTo(world, TileOf(player.Body), (x, y) => (x, y) == lair);
            if (after is { Count: > 0 }) h.WalkTowards(after[0].X + 0.5, after[0].Y + 0.5);
            else h.Frame();
            return false;
        }, 60), "Out in the cave, a creature notices the player.");
        Hunts();
        h.LetGo();
        Check.That(session.Generation.Made > madeBefore, $"The cave was made as they walked ({session.Generation.Made - madeBefore} more chunks over {way.Count} tiles).");
        Check.That(Far(player.Body, new Body { X = startX, Y = startY }) > 12 * TS, "They are a good way from where they started.");
        Mob mossback = session.Mobs.All.Where(static m => m.State is MobState.Chase or MobState.Attack).MinBy(m => Far(m.Body, player.Body))!;
        Moment("a creature of the cave");

        h.Hold(Items.WoodBow);
        Check.That(h.Until(() =>
        {
            h.PointAt(mossback.Body.X / TS, mossback.Body.Y / TS).Button();
            return mossback.Health < mossback.MaxHealth;
        }, 12), "An arrow hits it.");
        h.Button(false);
        Moment("shot");
        player.Health = player.MaxHealth;
        bool reared = false;
        Check.That(h.Until(() =>
        {
            if (!reared && mossback.WindingUp)
            {
                reared = true;
                Moment("the creature rears");
            }
            return player.Health < player.MaxHealth;
        }, 30), "The creature comes for them and strikes.");
        Check.That(reared, "It reared up first: the warning.");
        Check.That(player.FlashFor > 0, "Struck, the player flashes.");
        Check.That(Math.Abs(player.Body.VX) + Math.Abs(player.Body.VY) > 40, "And is pushed.");
        h.Frame();
        Moment("struck");

        h.Hold(Items.WoodSword);
        bool flashed = false, pushed = false, staggered = false;
        Check.That(h.Until(() =>
        {
            h.PointAt(mossback.Body.X / TS, mossback.Body.Y / TS).Button();
            if (!flashed && mossback.FlashFor > 0 && mossback.Alive)
            {
                flashed = true;
                Moment("striking back");
            }
            pushed |= Math.Abs(mossback.Body.VX) + Math.Abs(mossback.Body.VY) > 40;
            staggered |= mossback.State == MobState.Stagger;
            return !mossback.Alive;
        }, 30), "The player strikes it back with a sword until it is dead.");
        h.Button(false);
        Check.That(flashed, "Struck, it flashed.");
        Check.That(pushed, "It was pushed back.");
        Check.That(staggered, "And could do nothing for a moment.");
        Moment("killed");
        Check.That(h.Until(() => !session.Mobs.All.Contains(mossback), 2), "A moment later it is gone.");
        Check.That(session.Drops.All.Any(d => d.Item == Items.Moss), "It leaves moss.");
        Check.That(h.Until(() =>
        {
            Drop? lies = session.Drops.All.FirstOrDefault();
            if (lies == null) return true;
            h.WalkTowards(lies.Body.X / TS, lies.Body.Y / TS);
            return false;
        }, 12), "The player walks over everything that lies about.");
        h.LetGo();
        Check.That(player.Bag.CountOf(Items.Moss) >= 1, "And carries what the creature left.");
        Moment("what it left");

        // ---- On to another, to die, and to wake where they started ----
        (int X, int Y) home = TileOf(mossback.Body);
        h.Follow(Hands.WayTo(map, TileOf(player.Body), (x, y) => lairs.Contains((x, y)) && Math.Abs(x - home.X) + Math.Abs(y - home.Y) > 12, 3000)!, Hunted);
        Hunts();
        h.LetGo();
        Check.That(h.Until(() => !player.Alive, 120), "Standing there, the player is struck until they die.");
        Check.Equal(1, player.Deaths, "That is one death.");
        Check.That(h.Sounds.Contains("die.player"), "It can be heard.");
        h.For(0.5);
        Moment("dead");
        h.Down(Keys.D).Button().For(1);
        Check.That(!player.Alive, "They lie there, whatever is held.");
        h.LetGo();
        Check.That(h.Until(() => player.Alive, Player.WakesAfter), "Then they wake.");
        Check.That(Math.Abs(player.Body.X - startX) < 2 && Math.Abs(player.Body.Y - startY) < 2, "Where they started.");
        Check.Equal(player.MaxHealth, player.Health, "With all their health.");
        Check.That(player.SafeFor > 1, "And a moment of safety.");
        Check.That(player.Bag.CountOf(Items.WoodPick) == 1 && player.Bag.CountOf(Items.WoodSword) == 1 && player.Bag.CountOf(Items.WoodBow) == 1,
            "Still carrying what they carried.");
        Check.That(h.Sounds.Contains("wake"), "Waking can be heard.");
        h.For(0.5);
        Moment("awake where they started");
        return h;
    }

    [Test]
    public static void ANewPlayerCanDoEverythingTheFirstPlayableAsksFor()
    {
        Hands first = Play();
        Check.That(first.Frames > 60 * 30, $"It is a good half minute of play ({first.Frames / 60.0:0} seconds).");
        Hands second = Play();
        Check.Equal(first.Session.Hash(), second.Session.Hash(), "Played again with the same hands, it all comes out the same.");
    }
}
