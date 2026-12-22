// The first playable, played (the brief's "first playable is done when"): a new game of seed 1, and a script
// that does each thing a new player can, with keys, a pointer and a gamepad, through the game's own frame
// (tests/Support/Hands.cs). It checks each as it goes:
//
//   walk a figure with three facings round a torch-lit starting room, by keyboard and mouse or gamepad;
//   dig through earth, fail to dig stone with a weak tool, pick up what falls, place it again;
//   set a torch and see the floor behind a wall stay dark;
//   loose an arrow that flies over a fence and stops at a wall;
//   be noticed, chased and struck by a creature, strike it back, see it flash and be pushed, kill it and
//   take what it leaves;
//   die, and wake where they started.
//
// The script names each moment as it comes, so that FirstPlayableFilmTests.cs can take a frame of it through
// the real renderer. It finds its places from the start room as it is written (Game.Gen's StartRoom) and its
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

    // The start room's own things, in the world's tiles (StartRoom.cs): the player starts on (0, 0).
    static readonly (int X, int Y) Pillar = (7, -1), EarthNear = (7, 1), EarthFar = (8, 1), FenceWest = (1, -1), FenceEast = (2, -1);
    static readonly (int X, int Y) Gate = (14, 0), NewTorch = (13, -4), BehindTheWall = (15, -4);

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
        Check.That(StartRoom.Covers(0, 0) && world.IsOpen(0, 0), "A new player stands in the start room, on open ground.");
        Check.That(player.Bag.CountOf(Items.WoodPick) == 1 && player.Bag.CountOf(Items.Torch) == 8 && player.Bag.CountOf(Items.WoodSword) == 1 && player.Bag.CountOf(Items.WoodBow) == 1,
            "They carry a pick, eight torches, a sword and a bow.");
        double dimmest = double.MaxValue;
        for (int y = -4; y <= 4; y++)
            for (int x = -5; x <= 13; x++)
                if (world.IsOpen(x, y)) dimmest = Math.Min(dimmest, TorchLight(world, x, y));
        Check.That(dimmest > 0.15, $"The hall is torch-lit from end to end (its dimmest floor has {dimmest:0.00} of a torch's light).");
        Mob mossback = session.Mobs.All.Single(m => StartRoom.Covers(TileOf(m.Body).X, TileOf(m.Body).Y));
        Moment("a new game");

        // ---- Walking, by keyboard: three facings, the side one mirrored ----
        h.PointAt(0.5, 2.5);
        foreach ((Keys key, Heading heading, int dx, int dy) in new[] { (Keys.A, Heading.West, -1, 0), (Keys.W, Heading.North, 0, -1), (Keys.D, Heading.East, 1, 0), (Keys.S, Heading.South, 0, 1) })
        {
            double x0 = player.Body.X, y0 = player.Body.Y;
            h.Down(key).For(0.5);
            double walked = (player.Body.X - x0) * dx + (player.Body.Y - y0) * dy;
            Check.Equal(heading, player.Heading, $"Holding {key}, the figure faces {heading}.");
            Check.That(player.Walking && walked > 24, $"And walks that way ({walked:0} pixels in half a second).");
            Check.That(scene.Movers.Any(m => Enumerable.Range(0, 4).Any(step => ReferenceEquals(m.Picture, scene.Walking(heading, step)))), $"It is drawn facing {heading}.");
            if (key == Keys.W) Moment("walking");
            h.Up(key).For(0.2);
        }
        PixelCanvas front = scene.Figure(Heading.South), back = scene.Figure(Heading.North), east = scene.Figure(Heading.East), west = scene.Figure(Heading.West);
        Check.That(!front.SamePixels(back) && !front.SamePixels(east) && !back.SamePixels(east), "The figure has three facings: its front, its back and its side.");
        bool mirrored = !east.SamePixels(west);
        for (int y = 0; y < east.Height && mirrored; y++)
            for (int x = 0; x < east.Width; x++)
                mirrored &= east.GetPacked(x, y) == west.GetPacked(east.Width - 1 - x, y);
        Check.That(mirrored, "Facing west, it is its side mirrored.");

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

        // ---- Digging through earth, and taking what falls ----
        Check.That(h.WalkTo(EarthNear.X - 0.5, EarthNear.Y + 0.5), "The player walks up to the earth that stands in the hall.");
        h.Hold(Items.WoodPick).PointAtTile(EarthNear.X, EarthNear.Y).Button();
        bool cracked = false;
        Check.That(h.Until(() =>
        {
            if (!cracked && session.Digging.HealthLeft(EarthNear.X, EarthNear.Y) < 0.7)
            {
                cracked = true;
                Check.That(scene.Marks.Count >= 2, "Struck, the earth shows cracks.");
                Moment("digging earth");
            }
            return !world.IsWall(EarthNear.X, EarthNear.Y);
        }, 4), "A pick digs it away.");
        Check.That(cracked, "It took more than one strike.");
        h.PointAtTile(EarthFar.X, EarthFar.Y);
        Check.That(h.Until(() => !world.IsWall(EarthFar.X, EarthFar.Y), 4), "And the earth behind it.");
        h.Button(false);
        Check.That(h.Sounds.Contains("dig.earth") && h.Sounds.Contains("break.earth"), "Digging and breaking can be heard.");
        Check.That(h.WalkTo(EarthFar.X + 1.5, EarthFar.Y + 0.5), "The player walks through where the earth was.");
        Check.That(h.Until(() =>
        {
            Drop? lies = session.Drops.All.FirstOrDefault(d => d.Item == Items.Earth);
            if (lies == null) return true;
            h.WalkTowards(lies.Body.X / TS, lies.Body.Y / TS);
            return false;
        }, 6), "And over what fell.");
        h.LetGo();
        Check.Equal(2, player.Bag.CountOf(Items.Earth), "Each tile of earth that was dug is now carried.");
        Check.That(h.Sounds.Contains("pickup"), "Taking it can be heard.");
        Moment("through the earth");

        // ---- Stone is too hard for a first pick ----
        Check.That(h.WalkTo(Pillar.X - 0.5, Pillar.Y + 0.5), "The player walks up to the stone.");
        h.Hold(Items.WoodPick).PointAtTile(Pillar.X, Pillar.Y).Button();
        bool thrownBack = false;
        h.Until(() =>
        {
            thrownBack |= player.Body.VX < -10;
            return false;
        }, 1.6);
        h.Button(false);
        Check.Equal(Tiles.StoneWall, world.GetTile(TileLayer.Wall, Pillar.X, Pillar.Y), "After four strikes of a wooden pick, the stone still stands.");
        Check.Equal(1.0, session.Digging.HealthLeft(Pillar.X, Pillar.Y), "Without a scratch.");
        Check.That(h.Sounds.Count(s => s == "clank") >= 3, "Each strike rings off it.");
        Check.That(thrownBack, "And throws the player back a little.");
        Moment("stone is too hard");

        // ---- Placing it again ----
        Check.That(h.WalkTo(EarthNear.X - 0.5, EarthNear.Y - 0.5), "The player steps back.");
        h.Hold(Items.Earth).PointAtTile(EarthFar.X, EarthFar.Y).Click();
        Check.Equal(Tiles.EarthWall, world.GetTile(TileLayer.Wall, EarthFar.X, EarthFar.Y), "Earth that was dug is placed again where it stood.");
        Check.Equal(1, player.Bag.CountOf(Items.Earth), "One is left.");
        Check.That(h.Sounds.Contains("place.earth"), "Placing can be heard.");
        Moment("earth placed again");

        // ---- A torch, and the floor behind a wall ----
        Check.That(h.WalkTo(NewTorch.X - 0.5, NewTorch.Y + 1.5), "The player walks to the hall's north-east corner, by the closet's wall.");
        Check.Equal(0.0, TorchLight(world, BehindTheWall.X, BehindTheWall.Y), "No torch of the hall lights the closet's floor behind that wall.");
        double lightest = 0;
        for (int y = -4; y <= -2; y++)
            for (int x = 15; x <= 19; x++)
                lightest = Math.Max(lightest, TorchLight(world, x, y));
        Check.That(lightest > 0.1, $"Though through its doorway the closet's floor is lit ({lightest:0.00} of a torch): it is the wall that keeps the light out.");
        double nearBefore = TorchLight(world, NewTorch.X - 1, NewTorch.Y);
        h.Hold(Items.Torch).PointAtTile(NewTorch.X, NewTorch.Y).Click();
        Check.Equal(Tiles.Torch, world.GetTile(TileLayer.Object, NewTorch.X, NewTorch.Y), "The player sets a torch by the wall.");
        Check.Equal(7, player.Bag.CountOf(Items.Torch), "It came out of what they carry.");
        Check.That(TorchLight(world, NewTorch.X - 1, NewTorch.Y) > nearBefore + 0.8, "The floor beside it is bright.");
        var alone = new LightStamp();
        alone.Make(world, NewTorch.X + 0.5, NewTorch.Y + 0.5, Tiles.Of(Tiles.Torch).Light!.Reach);
        double Share(int x, int y) => alone.Share[(y - alone.Y0) * alone.Size + (x - alone.X0)];
        Check.That(Share(NewTorch.X - 2, NewTorch.Y) > 0.5, "Two tiles from it with nothing between, the floor takes more than half its light.");
        Check.Equal(0.0, Share(BehindTheWall.X, BehindTheWall.Y), "Two tiles from it behind the wall, the floor takes none.");
        Check.Equal(0.0, TorchLight(world, BehindTheWall.X, BehindTheWall.Y), "The floor behind the wall stays dark.");
        h.For(0.3);
        Moment("a torch, and the dark behind the wall");

        // ---- An arrow over a fence, to a wall ----
        Check.That(h.WalkTo(FenceWest.X - 0.5, FenceWest.Y + 0.5), "The player walks to the west of the fences.");
        Check.That(Body.Blocked(world, FenceWest.X, FenceWest.Y) && Body.Blocked(world, FenceEast.X, FenceEast.Y), "A fence stops feet.");
        h.Hold(Items.WoodBow).PointAt(Pillar.X + 0.5, Pillar.Y + 0.5).Click();
        Check.Equal(1, session.Flight.All.Count, "The bow looses an arrow.");
        Shot arrow = session.Flight.All[0];
        double furthest = 0;
        bool inFlight = false;
        Check.That(h.Until(() =>
        {
            furthest = Math.Max(furthest, arrow.X);
            if (!inFlight && arrow.X > (FenceEast.X + 0.5) * TS)
            {
                inFlight = true;
                Moment("an arrow over the fence");
            }
            return session.Flight.All.Count == 0;
        }, 2), "The arrow comes to an end.");
        Check.That(furthest > (FenceEast.X + 1) * TS, $"It flew over both fences (to {furthest / TS:0.0} tiles).");
        Check.That(furthest <= Pillar.X * TS + 1e-6 && furthest > (Pillar.X - 1) * TS, "And stopped at the wall beyond them.");
        Check.That(h.Sounds.Contains("loose.bow") && h.Sounds.Contains("shot.lands"), "Loosing and landing can both be heard.");

        // ---- A creature: noticed through the bars, shot over them, let out, and met ----
        Check.That(TileOf(mossback.Body).X > Gate.X && mossback.Health == mossback.MaxHealth, "The creature of the pen is still in it, unhurt: the fence has kept it there.");
        Check.That(h.WalkTo(Gate.X - 0.5, Gate.Y + 1), "The player walks up to the bars of the pen.");
        Check.That(h.Until(() => mossback.State == MobState.Chase, 10), "The creature notices them through the bars.");
        h.For(2.5);
        Check.That(mossback.Body.X < (Gate.X + 1.6) * TS, $"It comes for them, as far as the fence ({mossback.Body.X / TS:0.0}).");
        Check.That(TileOf(mossback.Body).X > Gate.X, "But it cannot pass.");
        Check.Equal(player.MaxHealth, player.Health, "Nor reach them across it.");
        h.Hold(Items.WoodBow).PointAt(mossback.Body.X / TS, mossback.Body.Y / TS).Click();
        Check.That(h.Until(() => mossback.Health < mossback.MaxHealth, 1.5), "An arrow loosed over the bars hits it.");
        Moment("shot over the bars");

        // From as far back as the pick will reach, the player takes a fence down, and the creature comes out.
        Check.That(h.WalkTo(Gate.X - 2.1, Gate.Y + 0.5), "The player steps back from the bars.");
        h.Hold(Items.WoodPick).PointAtTile(Gate.X, Gate.Y).Button();
        Check.That(h.Until(() => world.GetTile(TileLayer.Object, Gate.X, Gate.Y) == Tiles.None, 3), "The pick takes a fence of the gate down.");
        h.Button(false);
        bool reared = false;
        Check.That(h.Until(() =>
        {
            if (!reared && mossback.WindingUp)
            {
                reared = true;
                Moment("the creature rears");
            }
            return player.Health < player.MaxHealth;
        }, 30), "The creature comes out after them and strikes.");
        Check.That(reared, "It reared up first: the warning.");
        Check.That(mossback.Body.X < Gate.X * TS, "It came out through the gap.");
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
        Check.Equal(1, player.Bag.CountOf(Items.Fence), "And the fence that was the gate.");
        Moment("what it left");

        // ---- Out into the cave, to die, and to wake where they started ----
        Plan plan = session.Generation.Plan!;
        World map = GenTests.Whole(Seed); // the cave as generation makes it: the player has yet to see it
        var lairs = new HashSet<(int, int)>(plan.Spawns.Where(s => !StartRoom.Covers(s.X, s.Y)).Select(s => (s.X, s.Y)));
        List<(int X, int Y)>? way = Hands.WayTo(map, TileOf(player.Body), (x, y) => lairs.Contains((x, y)), 3000);
        Check.That(way != null, "There is a way on foot from the start room to a creature's chamber.");
        int madeBefore = session.Generation.Made;
        bool Hunted() => session.Mobs.All.Any(m => m.State is MobState.Chase or MobState.Attack);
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
        Check.That(h.Until(() =>
        {
            if (Hunted()) return true;
            Mob? nearest = session.Mobs.All.Where(m => m.Alive).MinBy(m => Far(m.Body, player.Body));
            if (nearest == null) return false;
            (int X, int Y) lair = TileOf(nearest.Body);
            List<(int X, int Y)>? after = Hands.WayTo(world, TileOf(player.Body), (x, y) => (x, y) == lair);
            if (after is { Count: > 0 }) h.WalkTowards(after[0].X + 0.5, after[0].Y + 0.5);
            else h.Frame();
            return false;
        }, 60), "Out in the cave, a creature notices the player.");
        h.LetGo();
        Check.That(session.Generation.Made > madeBefore, $"The cave was made as they walked ({session.Generation.Made - madeBefore} more chunks over {way.Count} tiles).");
        Check.That(Far(player.Body, new Body { X = startX, Y = startY }) > 12 * TS, "They are a good way from where they started.");
        Moment("a creature of the cave");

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
        Check.That(player.Bag.CountOf(Items.WoodPick) == 1 && player.Bag.CountOf(Items.WoodSword) == 1 && player.Bag.CountOf(Items.WoodBow) == 1 && player.Bag.CountOf(Items.Moss) >= 1,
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
