// The player in the scene: which picture of the figure shows this moment (decisions 0113 and 0144). It walks by its own stride, a foot to
// each tile walked; it stands with its hands empty; and for the moment of a blow, a shot or a reach it is seen doing it. A tool
// is a picture of its own, turned round the hand through the swing, laid over the figure or behind it, the hand closed round it. All of it is read
// from the session: how long ago the last use was (Player.SinceUse) and where the player aims. They are seen in what they wear
// (decision 0138); they carry a flame held up, hold up what they are given, and sit, in a spring or on a cushion; and as ravens they are Scene.Player.Ravens.cs's. Nothing here
// decides anything. Scene.cs is the hub.

using System.Runtime.InteropServices;
using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    /// <summary>Seconds a swing takes at most, a hand is held out, and a bow is seen after its arrow has gone; and how often, and for how long, their eyes are shut.</summary>
    const double SwingLasts = 0.4, Reaching = 0.15, Loosing = 0.28, Calling = 0.8, EyesShutEvery = 3.7, EyesShutFor = 0.13;

    // Which foot comes down next: the scene counts the strides itself, by seeing each begin.
    bool other;
    double lastStride;

    /// <summary>
    /// What the player is seen doing so many seconds after they last used what they hold: a place of a swing, a hand held out, a bow
    /// drawn, or nothing, their hands empty. A swing is quick at first and slows as it comes down, and with the button held the next begins
    /// where a tool's own time says. A pick goes as a pick does (PickAt), and otherwise where there is little `room` for it (DigAt); `goesOn` says that the button is held.
    /// </summary>
    public static FigurePose? UseOf(Player player, double since, bool goesOn, RoomToDig room = RoomToDig.Plenty)
    {
        ItemKind held = player.Held.IsEmpty ? Items.Of(Items.None) : Items.Of(player.Held.Item);
        // Held over a fire, for as long as it takes.
        if (player.Grilled != Items.None) return since < Player.GrillTime ? FigurePose.Out : null;
        if (held.Grills.Length > 0) return null;
        if (held.Places.Length > 0) return since < Reaching ? FigurePose.Out : null;
        // What is blown or unrolled is held up before them for as long as that takes (decision 0168).
        if (held.Calls.Length > 0) return since < Calling ? FigurePose.Out : null;
        // (A glass and a rod are held up for as long as the button is down: decision 0286.)
        if (held.Trick is Trick.Looks or Trick.Dowses) return since < 0.12 ? FigurePose.Out : null;
        if (IsWand(held)) return CastAt(since, player.UseLasts, goesOn)?.Pose;
        if (Items.IsShooter(held.Id) && !ToolArt.IsBow(held.Id)) return ShooterPose(held, since, player.UseLasts, goesOn);
        // (A cannon is held out until the smoke has gone, decision 0283; and so is every other gun, and a crossbow until it is laden again.)
        if (held.Shoots.Length > 0) return since >= (held.Id == Items.HandCannon || held.Id == Items.Blunderbuss || held.Id == Items.LongGun || held.KeepsLoad ? 0.55 : Loosing) ? null : FigurePose.Out;
        // What is swung goes as its kind goes (Scene.Player.Strokes.cs).
        return StrokeAt(player.Heading, held, player.UseLasts, since, goesOn, room);
    }

    // A heading's facing, and whether it is the side seen from the west: a creature's picture is mirrored for that; the player has four sides of their own.
    static (Facing Facing, bool Mirrored) FacingOf(Heading heading) => heading switch
    {
        Heading.South => (Facing.Front, false),
        Heading.North => (Facing.Back, false),
        Heading.East => (Facing.Side, false),
        _ => (Facing.Side, true),
    };

    /// <summary>The player facing a way with nothing worn, standing or doing something.</summary>
    public PixelCanvas Figure(Heading heading, FigurePose pose = FigurePose.Stand) => art.Figure(FigureLook.Player, heading, pose).Colour;

    /// <summary>The player as they are dressed: everything in their gear slots that is seen when it is worn (FigureWears.cs).</summary>
    public static FigureLook LookOf(Player player)
    {
        FigureLook look = FigureLook.Player;
        for (int slot = Bag.FirstGear; slot < Bag.PastGear; slot++) look = look.With(player.Bag[slot].Item);
        return look;
    }

    /// <summary>How far a step of the walk has lifted whoever walks: nothing as a foot comes down, a pixel between.</summary>
    static int LiftOf(int step) => step >= 0 && step % 4 != 0 ? 1 : 0;

    void AddPlayer(GameSession session, double between)
    {
        int first = Movers.Count;
        double now = session.Clock + between * GameSession.Tick;
        AddFigure(session, between, now);
        // Whoever is off the ground is drawn as high as they are, their shadow under them on the floor.
        double high = Math.Round(session.Player.High);
        if (high > 0)
            foreach (ref Mover part in CollectionsMarshal.AsSpan(Movers)[first..]) part.H += high;
        if (aside != 0)
            foreach (ref Mover part in CollectionsMarshal.AsSpan(Movers)[first..]) part.X += aside;
    }

    void AddFigure(GameSession session, double between, double now)
    {
        Player player = session.Player;
        int first = Movers.Count;
        if (AsRavens(player, between))
        {
            ShakeOffPlayer(session, LookOf(player), seen: true);
            return;
        }
        if (player.Stride < lastStride) other = !other;
        lastStride = player.Stride;

        // A foot comes down as a stride begins and is heard; through the rest of it the other leg passes and the body is lifted
        // over it (Player.Stride). Pressed into a wall, going nowhere, it stands on the ground (Player.Striding).
        int step = player.Striding ? (other ? 4 : 0) + Math.Min(3, (int)(player.Stride * 4)) : -1;
        double since = player.SinceUse + between * GameSession.Tick;
        // How far the rock is on either side of them, a tile and a half at the most.
        Rock west = RockBeside(session.World, PlayerX, PlayerY, -1), east = RockBeside(session.World, PlayerX, PlayerY, 1);
        KeepsOff(west.Far, east.Far, now);
        var takes = TakesAt(player, since);
        FigurePose? use = session.Angling.State is { } line ? PoseOf(line, session.Input.UseHeld) : takes is { } sip ? sip.Pose : HoldsALine(player) ? FigurePose.Out : UseOf(player, since, session.Input.UseHeld, RoomOf(player.Heading, west.Far + aside, east.Far - aside));
        // A bow points where they aim, and so do they, both arms along it.
        bool archer = session.Angling.State == null && !player.Held.IsEmpty && ToolArt.IsBow(player.Held.Item) && player.Grilled == Items.None;
        (bool Drawn, BowString String)? bow = !archer ? null : player.Held.Item == Items.Moonbow ? MothBowAt(player.DrawnFor, since) : BowAt(since, player.UseLasts, session.Input.UseHeld);
        // The plate off the old shell is caught with a hand held out (Scene.Shooters.cs).
        if (use == null && player.Held.Item == Items.Skimmer && now - shellBack is >= 0 and < ShellCaught) use = FigurePose.Out;
        if (archer) use = bow is { } b ? (b.Drawn ? FigurePose.Aim : FigurePose.Nock) + PlaceOf(WayTo(player, session.Input), player.Heading) : null;
        FigureLook look = LookOf(player);
        if (AddAsleep(session, between))
        {
            ShakeOffPlayer(session, look, seen: false);
            return;
        }
        // Led into the spring or to a cushion they have no stride of their own: they walk by the clock (Player.Lead).
        bool rests = session.Blushgrove is { Holds: true, State.Sits: > 0 };
        bool seated = session.Tavern.State is { You.Seat: >= 0 };
        if ((rests || seated) && player.Walking) step = (int)(session.Clock * 11) & 7;
        // Going the other way than they look, as one does who backs off and shoots: their steps go backwards.
        if (step >= 0 && use != null && Backwards(player)) step = (8 - step) & 7;
        FigurePose legs = step >= 0 ? FigurePose.Walk + step : FigurePose.Stand;
        if (rests && AddResting(session, look, legs) || seated && AddSeated(session, look, session.Tavern.State!))
        {
            // Whoever sits down has brushed off what lay on them.
            ShakeOffPlayer(session, look, seen: false);
            return;
        }
        // In a jar, whoever they are (Scene.Rares.cs, decision 0284).
        if (session.Trinkets.InJar)
        {
            AddJar(session, step);
            ShakeOffPlayer(session, look, seen: false);
            return;
        }
        // Up on a hill that walks (Scene.OldShell.cs, decision 0229).
        if (session.OldShells.Under is { } hill)
        {
            AddHillRider(session, look, hill, between);
            return;
        }
        // Holding up what they were given, both arms up; carrying a flame, one.
        if (session.Giving.Now is { For: > Giving.Comes * 0.9 })
        {
            Put(art.Figure(look, Heading.South, FigurePose.Cheer), PlayerX, PlayerY + player.Body.HalfH);
            SettleOnPlayer(session, look, Heading.South, FigurePose.Cheer, FigurePose.Cheer, 0);
            return;
        }
        if ((session.Blushgrove.Flame || TorchInHand && player.Held.Item == Items.Torch && session.Angling.State == null) && player.SwallowedBy == 0)
        {
            AddBearer(session, look, step);
            return;
        }
        // A sword's stroke goes its own way, whichever way they aim (Scene.Swings.cs), wherever there is room for one: not inside a slime, nor in a cart.
        Mob? holder = player.SwallowedBy != 0 ? session.Mobs.Holding(player.SwallowedBy) : null;
        GulpState? within = session.Gulps.HasSomebody ? session.Gulps.State : null;
        bool rides = session.Riding.Now is { Ridden: true };
        SwordSeen swung = default;
        bool strikes = holder == null && within == null && !rides && session.Angling.State == null && Swings(session, since, now, LiftOf(step), out swung);
        Heading heading = strikes ? swung.Heading : player.Heading;
        // Striking as they walk, their legs walk and the rest of them strikes; standing, they shut their eyes now and then.
        FigurePose pose = strikes ? swung.Pose : use ?? (step >= 0 ? legs : session.Clock % EyesShutEvery < EyesShutFor ? FigurePose.Shut : FigurePose.Stand);
        if (step < 0) legs = pose;
        int up = strikes || use != null ? LiftOf(step) : 0;
        Picture whole = art.Figure(look, heading, pose, legs, up);
        PixelCanvas figure = whole.Colour;
        // Stone, as they stand there (decision 0284).
        if (player.IsStatue) figure = art.OfStone(figure);
        // Inside a slime they are seen through it, off their feet (decision 0114).
        if (holder != null) figure = art.Tinted(figure, SlimeArt.Tone(holder.Kind.Id, 3), 0.32);
        if (within != null) figure = art.Tinted(figure, GulpTones[1], 0.30);
        bool flash = player.FlashFor > 0;
        // The body is the feet; the picture stands on their south edge.
        double y = PlayerY + player.Body.HalfH, h = 0;
        if (holder != null) (y, h) = (Num.Lerp(holder.PreviousY, holder.Body.Y, between) + holder.Body.HalfH, 2 + Math.Sin(session.Clock * 5));
        if (within != null) (y, h) = (within.AtY + Gulps.Foot * within.Size, 13 + 2.5 * Math.Sin(session.Clock * 4.1));
        // On a Starwell's water, a hand deep, their feet are under it and they lie in it upside down (decision 0125).
        int sunk = 0;
        if (holder == null && within == null && Pool is { Ready: true } pool && pool.Wet(PlayerX, y))
        {
            (InPool.Figure, InPool.FeetX, InPool.FeetY, InPool.FigureX, InPool.FigureY) = (figure, whole.OriginX, whole.OriginY, PlayerX, y);
            (figure, sunk) = (art.Wading(figure, whole.OriginY), 3);
        }
        // In a cart they stand in it to the waist, wherever it is (Scene.Riding.cs, decision 0214).
        if (rides)
        {
            (_, y, h) = Rider(session.Riding.Now!, between);
            (figure, sunk) = (art.Wading(figure, whole.OriginY, RiderDeep), RiderDeep);
        }
        // In the open sea they stand in it to the shins (decision 0162): a little lower, with no shadow, and what of them is under the water is seen in it (OpenSea.Sink).
        int wades = holder == null && within == null && sunk == 0 && !player.Drank(Draught.WaterWalk) ? Wades(PlayerX, y) : 0;
        // (On the bottom of a pond with a skater's bubble about their head it is up to their chest, decision 0268.)
        if (player.Under) wades = UnderTo + (Math.Sin(session.Clock * 2.6) > 0.3 ? 1 : 0);
        y += wades / 2;
        var body = new Mover
        {
            Picture = Struck(figure, null, player.FlashFor).Colour, Glow = Struck(figure, null, player.FlashFor).Glow,
            OriginX = whole.OriginX, OriginY = whole.OriginY - sunk,
            X = PlayerX + swung.X, Y = y + swung.Y, H = h + swung.Up, Sunk = wades,
            // (Mist after a hit, and under a grey veil hardly there: decision 0284.)
            Clear = player.Misty ? 0.5f : player.Veiled ? 0.58f : 0,
            Depth = holder != null || within != null ? y + 0.4 : 0, Order = WorldRenderer.PlayerOrder, ShadowWidth = holder != null || within != null || sunk > 0 || wades > 0 ? 0 : FigureArt.Shadow,
        };
        // (An arm that goes round them goes into the rock beside them as what is in it does.)
        if (strikes) body.InRock = InRock(heading, body, west, east, 0);
        Movers.Add(body);
        if (player.Under) AddBubble(PlayerX, y, session.Clock);
        SettleOnPlayer(session, look, heading, pose, legs, up, shows: !flash && holder == null && within == null && sunk == 0 && !rides);
        if (strikes) AddStroke(swung, look, legs, y, up, west, east);
        if (!strikes && takes is { } sips && use == sips.Pose && session.Angling.State == null)
        {
            AddTaken(session, sips, look, legs, y, h + up - sunk, up, since);
            return;
        }
        if (strikes || use == null || player.Held.IsEmpty) return;
        if (session.Angling.State is { } out_)
        {
            (RodFeet, RodUp) = (y, up);
            AddRod(session, out_, look, pose, legs, between);
            return;
        }

        // What is in the hand. A bow and a wand point where the player aims; a tool where its swing has got to.
        ushort item = player.Held.Item;
        bool aimed = Items.Of(item).Shoots.Length > 0;
        // A harpoon that has been thrown is on its line (Scene.Finds.Shots.cs), not in the hand.
        if (item == Items.Harpoon && session.Flight.IsOut(player)) return;
        // A wand is behind the way it points while it is flicked, and kicks (Scene.Casting.cs).
        bool casts = IsWand(Items.Of(item));
        int points = aimed ? WayTo(player, session.Input) : 0;
        if (casts && CastAt(since, player.UseLasts, session.Input.UseHeld) is { } cast) points -= cast.Behind * SwingsRound(player.Heading);
        if (item == Items.LeafWand) wand = (pose, points, since, player.UseLasts, session.Input.UseHeld);
        if (AddHeldAid(session, item, pose, y, h + up - sunk, now) || AddHeldUseful(session, item, pose, points, y, h + up - sunk)) return;
        if (Items.Of(item).Calls.Length > 0)
        {
            (int atX, int atY, bool behind) = art.Figures.Hand(player.Heading, pose);
            PixelCanvas thing = art.Item(item);
            bool turned = player.Heading == Heading.East && Items.Of(item).Calls != "chart";
            Movers.Add(new Mover { Picture = turned ? art.Turned(item) : thing, OriginX = thing.Width / 2, OriginY = thing.Height / 2 + 2, X = PlayerX + atX, Y = y, H = h - atY + up - sunk, Depth = behind ? y - 0.1 : y + 0.1, Order = WorldRenderer.PlayerOrder, Id = 1 });
            return;
        }
        BlowKind? blow = Blows.Named(Items.Of(item).Blow);
        bool thrust = blow is { Stroke: BlowStroke.Stab or BlowStroke.Thrust or BlowStroke.Lash }, digs = pose is >= FigurePose.Dig and <= FigurePose.Dig4 || pose is >= FigurePose.Peck and <= FigurePose.Peck4 && player.Heading is Heading.East or Heading.West;
        int way = digs ? FigureArt.DigWay(player.Heading, pose) : bow != null ? ToolArt.BowWay(player.Heading, (pose - FigurePose.Nock) % ToolArt.BowPlaces) : aimed ? points & (ToolArt.Ways - 1) : thrust ? ThrustWay(player, session.Input) : FigureArt.Way(player.Heading, Math.Clamp(pose - FigurePose.Blow, 0, FigureArt.Blows - 1));
        bool chops = pose is >= FigurePose.Chop and <= FigurePose.Chop4 || pose is >= FigurePose.Peck and <= FigurePose.Peck4 && !digs;
        PixelCanvas? shines = null;
        if ((chops ? art.Chop(item, player.Heading == Heading.South, pose - (pose >= FigurePose.Peck ? FigurePose.Peck : FigurePose.Chop)) : bow is { } moth && ShooterArt.IsBow(item) ? Shooter(moth.String) : item == Items.Blackbeak ? CrossbowNow(way, player.Heading, since) : bow is { } string_ ? art.Bow(item, way, string_.String) : art.Tool(item, way, player.Heading == Heading.West && !aimed && !thrust)) is not { } tool) return;
        int originX = tool.Width / 2, originY = tool.Height / 2;
        (int handX, int handY, bool beyond) = art.Figures.Hand(player.Heading, pose);
        Rgba slime = holder != null ? SlimeArt.Tone(holder.Kind.Id, 3) : default;
        if (holder != null) tool = art.Tinted(tool, slime, 0.32);
        // What comes down before their feet is seen over what it strikes, which stands farther down the screen than they do. Everything else is seen before the blocks beside them, in their own row, but for what of it is in the rock (Scene.Player.Room.cs); and where it is behind them, over a
        // shoulder or beyond their head, what they hide of it is cut out of it, since such a block is before them and yet must not hide it. (Inside a slime all of it is in there with them.)
        double front = holder != null ? y + 0.4 : blow != null && player.Heading == Heading.South ? y + ComesOver : (Num.FloorToInt((y - 0.01) / World.TS) + 1) * World.TS + 0.2;
        // A thrust goes out along the way it points and comes back.
        double slides = thrust && blow!.Stroke != BlowStroke.Lash ? Slides(blow, since) : 0, turn = way * 2 * Math.PI / ToolArt.Ways, slidesX = Math.Round(slides * Math.Cos(turn)), slidesY = Math.Round(slides * Math.Sin(turn));
        if (holder == null && beyond) tool = art.Behind(look, player.Heading, pose, legs, up, tool, handX + (int)slidesX - originX, handY + (int)slidesY - up - originY);
        if (holder == null && beyond && shines != null) shines = art.Behind(look, player.Heading, pose, legs, up, shines, handX - originX, handY - up - originY);
        // As a pick bites they lean a pixel into it.
        int leans = blow is { Stroke: BlowStroke.Chop } && !digs && Bites(since / player.UseLasts) ? 1 : 0;
        var held = new Mover
        {
            Picture = tool, Glow = shines, OriginX = originX, OriginY = originY, X = PlayerX + handX + slidesX, Y = y, H = h - handY - slidesY + up - sunk,
            Depth = holder != null && beyond ? front - 0.1 : front + 0.1, Order = WorldRenderer.PlayerOrder, Id = 1,
        };
        if (holder == null) held.InRock = InRock(player.Heading, held, west, east, leans);
        Movers.Add(held);
        // Their fingers, closed round it.
        if (!beyond && art.Fist(look, player.Heading, pose, legs, up) is { } fist) AddFingers(fist);
        if (blow is { Stroke: BlowStroke.Slam }) ThrowsUp(session, player, blow, since);
        if (leans != 0)
            foreach (ref Mover part in CollectionsMarshal.AsSpan(Movers)[first..])
            {
                part.X += player.Heading == Heading.East ? 1 : player.Heading == Heading.West ? -1 : 0;
                part.H += player.Heading == Heading.North ? 1 : player.Heading == Heading.South ? -1 : 0;
            }
        return;

        // One of the two bows with strings of their own; what of it shines is laid over it.
        PixelCanvas Shooter(BowString string_)
        {
            Picture seen = art.Shooters.Bow(item, way, string_);
            shines = seen.Glow;
            return seen.Colour;
        }

        void AddFingers(Picture fist)
        {
            PixelCanvas fingers = holder != null ? art.Tinted(fist.Colour, slime, 0.32) : fist.Colour;
            var part = new Mover { Picture = Struck(fingers, null, player.FlashFor).Colour, Glow = Struck(fingers, null, player.FlashFor).Glow, OriginX = fist.OriginX, OriginY = fist.OriginY - sunk, X = PlayerX, Y = y, H = h, Depth = front + 0.15, Order = WorldRenderer.PlayerOrder, Id = 2 };
            if (holder == null) part.InRock = InRock(player.Heading, part, west, east, leans);
            Movers.Add(part);
        }

        void Put(Picture picture, double x, double at) => Movers.Add(new Mover { Picture = picture.Colour, OriginX = picture.OriginX, OriginY = picture.OriginY, X = x, Y = at, Order = WorldRenderer.PlayerOrder, ShadowWidth = FigureArt.Shadow });
    }

    /// <summary>Whether a torch in hand is held up and lights the way; from Look.TorchInHand, and a film may turn it on.</summary>
    public bool TorchInHand { get; set; } = Look.TorchInHand;

    // Somebody with a torch held up: the figure and the stick, what the flame's light does to them, the flame, which leans back from the way they go, and its light on all about them.
    void AddBearer(GameSession session, FigureLook look, int step)
    {
        Heading heading = session.Player.Heading;
        double y = PlayerY + session.Player.Body.HalfH, clock = session.Clock;
        int up = LiftOf(step), wades = Wades(PlayerX, y);
        y += wades / 2;
        Picture bears = art.Bearing(look, heading, step >= 0 ? FigurePose.Walk + step : FigurePose.Bear, up);
        Movers.Add(new Mover { Picture = bears.Colour, Glow = bears.Glow, OriginX = bears.OriginX, OriginY = bears.OriginY, X = PlayerX, Y = y, Sunk = wades, Order = WorldRenderer.PlayerOrder, ShadowWidth = wades > 0 ? 0 : FigureArt.Shadow });
        SettleOnPlayer(session, look, heading, FigurePose.Bear, step >= 0 ? FigurePose.Walk + step : FigurePose.Bear, up);
        (int flameX, int flameY) = FigureArt.FlameAt(art.Figures, look, heading);
        int lean = step < 0 ? 0 : heading switch { Heading.East => -2, Heading.West => 2, _ => 0 };
        PixelCanvas flame = art.CarriedFlame((int)(clock * FigureArt.FlameRate) % FigureArt.FlameFrames, lean);
        Movers.Add(new Mover { Picture = flame, Glow = flame, OriginX = FigureArt.FlameX, OriginY = FigureArt.FlameHeight, X = PlayerX + flameX, Y = y, H = up - flameY, Depth = y + 0.4, Order = WorldRenderer.PlayerOrder, Id = 1 });
        double flicker = 0.035 * Math.Sin(clock * 13) + 0.03 * Math.Sin(clock * 7.3 + 1);
        Lights.Add(new MovingLight { X = PlayerX + flameX * 0.6, Y = PlayerY, Reach = 5.4 + 0.12 * Math.Sin(clock * 9.1), Colour = TorchLight, Strength = 0.80 + flicker, HaloRadius = 18, HaloHeight = -flameY + 2 });
    }

    static readonly Rgba TorchLight = new(255, 194, 112);

    // Sitting: up to the shoulders in the hot spring, a towel on their head; on the cushion at the table; or on the way to either. It says whether that is what is seen.
    bool AddResting(GameSession session, FigureLook look, FigurePose legs)
    {
        Player player = session.Player;
        GroveState? st = session.Blushgrove.Holds ? session.Blushgrove.State : null;
        double y = PlayerY + player.Body.HalfH, clock = session.Clock;
        bool wet = session.World.GetTile(TileLayer.Ground, Num.FloorToInt(PlayerX / World.TS), Num.FloorToInt(y / World.TS)) == Tiles.GroveSpring;
        if (player.Walking)
        {
            if (!wet) return false;
            // Waist deep on the way through it.
            const int deep = 8;
            Picture wades = art.Figure(look, player.Heading, legs);
            Movers.Add(new Mover { Picture = art.Wading(wades.Colour, wades.OriginY, deep), OriginX = wades.OriginX, OriginY = wades.OriginY - deep, X = PlayerX, Y = y, Order = WorldRenderer.PlayerOrder });
            return true;
        }
        if (st == null || st.Sits == 1)
        {
            const int deep = 9;
            Picture bathes = art.Figure(FigureLook.Bathing, Heading.South, FigurePose.Shut);
            Movers.Add(new Mover { Picture = art.Wading(bathes.Colour, bathes.OriginY, deep), OriginX = bathes.OriginX, OriginY = bathes.OriginY - deep, X = PlayerX, Y = y - 2, H = Math.Round(0.8 * Math.Sin(clock * 1.1 + 8.5)), Depth = y, Order = WorldRenderer.PlayerOrder });
            return true;
        }
        Picture sits = art.Figure(look, Heading.South, clock % EyesShutEvery < EyesShutFor ? FigurePose.SitShut : FigurePose.Sit);
        Movers.Add(new Mover { Picture = art.Wading(sits.Colour, sits.OriginY, FigureArt.Folded), OriginX = sits.OriginX, OriginY = sits.OriginY - FigureArt.Folded, X = PlayerX, Y = y - 1, Depth = y - 0.5, Order = WorldRenderer.PlayerOrder });
        return true;
    }
}
