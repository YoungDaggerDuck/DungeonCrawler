// What a session looks like this frame: the things that move, the lights that move and the marks, made from
// the session for the renderer. The simulation knows nothing of this (engine guide §8.1): a thing is one
// object of logic, which the session owns, and what is drawn of it is made here, by looking.
//
// Everything that moves is drawn between where it was a tick ago and where it is now, by how far the frame is
// from the last tick to the next (§7). The player's figure is Scene.Player.cs, the slimes are Scene.Slimes.cs, and the stone that wakes in a
// temple is Scene.Temple.cs, what wands throw Scene.Wands.cs, the whales of a Starwell Scene.Starwell.cs, the keepers' house Scene.Keepers.cs, the pools and springs Scene.Waters.cs, the shore Scene.Beach.cs, and the waystones Scene.Forest.cs. A line in the water is Scene.Angling.cs.

using System.Runtime.InteropServices;
using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Art.Terrain;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene(ArtLibrary art)
{
    public List<Mover> Movers { get; } = [];
    public List<MovingLight> Lights { get; } = [];
    public List<Mark> Marks { get; } = [];

    /// <summary>What is being dug and is hurt, and how badly (WorldRenderer.Cracks.cs).</summary>
    public List<Crack> Cracks { get; } = [];

    // What has been struck and not healed, this frame (Digging.Hurt).
    readonly List<(TileLayer Layer, int X, int Y, double Left)> hurt = [];

    /// <summary>The colour of the light carried by whoever wears a crown of glowcaps.</summary>
    static readonly Rgba CrownLight = new(184, 236, 212);

    /// <summary>And by whoever wears a hat with a blossom on it (decision 0138): warm.</summary>
    static readonly Rgba HatLight = new(255, 226, 188);

    /// <summary>Where the player is drawn this frame, on the ground: what the camera follows.</summary>
    public double PlayerX { get; private set; }
    public double PlayerY { get; private set; }

    // How far from the player, in art pixels, something can lie and still be on the screen: half of what the window shows, and by how much its middle is off the player.
    double seenX = Rings.Seen * World.TS, seenY = Rings.Seen * World.TS;

    /// <summary>
    /// Says how far from the player this frame's window reaches, across and up or down, in art pixels; until somebody says so, as far as any does. Only what is as small as a petal or a puff of steam goes by it (OffScreen): what is
    /// broader is there well before it can be seen (Far).
    /// </summary>
    public void Shows(double across, double down) => (seenX, seenY) = (across, down);

    /// <summary>
    /// Makes the frame's movers, lights and marks. `between` is how far the frame is from the last tick to
    /// the next, from 0 to 1; `showTarget` is false when nothing is aiming (no pointer in the window).
    /// </summary>
    public void Build(GameSession session, double between, bool showTarget = true, bool showPlayer = true)
    {
        Movers.Clear();
        Lights.Clear();
        Marks.Clear();
        Cracks.Clear();
        Said.Clear();
        InPool.Clear();
        // (All of a frame's is thrown away here and nowhere else: what was cleared later on was never seen of whoever is drawn first.)
        Temple.Lights.Clear();
        Temple.OnFloor.Clear();
        Temple.OnGround.Clear();
        Temple.Trodden.Clear();
        Temple.Rings.Clear();
        Temple.Burning.Clear();
        Temple.InAir.Clear();
        Temple.Soft.Clear();

        Player player = session.Player;
        PlayerX = Num.Lerp(player.PreviousX, player.Body.X, between);
        PlayerY = Num.Lerp(player.PreviousY, player.Body.Y, between);
        KeepSea(session);
        // Nobody gives light of themselves (the owner, 31 December 2026: "Don't have character light up"; decision 0248): the dark is dark until something burns in it, and the explorer is only just seen there (WorldRenderer.LeastOfPlayer).
        // What is worn may give light (ItemKind.Light: a crown of glowcaps, a hat with a lamp), of its own colour, and so does what one has eaten.
        if (showPlayer && player.Bag.Light + (player.Ate(MealKind.Sight) ? Meals.Light : 0) > 0)
        {
            // Under the Blushgrove's sky it is less, or none (Scene.Grove.cs).
            double worn = player.Bag.Light + (player.Ate(MealKind.Sight) ? Meals.Light : 0), under = UnderGroveSky(session, between), share = 1 - under * (1 - 0.34 * (session.Blushgrove.State?.Dusk ?? 0));
            Rgba own = player.Bag[Bag.FirstGear].Item == Items.GlowcapCrown ? CrownLight : HatLight;
            if (share > 0.004) Lights.Add(new MovingLight { X = PlayerX, Y = PlayerY, Reach = LightKind.Carried.Reach + worn, Colour = Rgba.Lerp(own, LampLight, (int)(256 * under)), Strength = share });
        }
        if (player.Alive && showPlayer) AddPlayer(session, between);

        // By index, here and below: a foreach over a list behind an interface would make an enumerator each frame.
        for (int m = 0; m < session.Mobs.All.Count; m++)
        {
            Mob mob = session.Mobs.All[m];
            if (SlimeArt.Draws(mob.Kind.Id))
            {
                AddSlime(mob, session, between);
                continue;
            }
            if (mob.Kind.Id == Creatures.Bees)
            {
                AddSwarm(mob, between);
                continue;
            }
            if (mob.Kind.Bolts.Length > 0)
            {
                AddLegged(mob, session, between);
                continue;
            }
            if (BackArt.Draws(mob.Kind.Id))
            {
                AddBack(mob, session, between);
                continue;
            }
            if (Creatures.IsRook(mob.Kind.Id))
            {
                AddRook(mob, session, between);
                continue;
            }
            if (AddFoe(mob, session, between)) continue;
            // A dying creature flickers out.
            if (mob.State == MobState.Dying && (int)(mob.StateTime * 30) % 2 == 1) continue;
            // Its frame and how high it is drawn are the clock's (CreatureArt): a motewing's wings beat as it hovers, a
            // mudhop hops while it moves.
            bool moving = mob.Body.X != mob.PreviousX || mob.Body.Y != mob.PreviousY;
            int frame = CreatureArt.OfHollows(mob.Kind.Id) ? CrawlStep(mob) : CreatureArt.FrameAt(mob.Kind.Id, session.Clock, mob.Id, moving, mob.Fleeing);
            Picture picture = mob.Heading switch
            {
                Heading.South => art.Creature(mob.Kind.Id, Facing.Front, frame: frame),
                Heading.North => art.Creature(mob.Kind.Id, Facing.Back, frame: frame),
                Heading.East => art.Creature(mob.Kind.Id, Facing.Side, frame: frame),
                _ => art.Creature(mob.Kind.Id, Facing.Side, mirrored: true, frame: frame),
            };
            (PixelCanvas seen, PixelCanvas? glows) = Struck(picture.Colour, picture.Glow, StruckLeft(mob));
            double feetY = Num.Lerp(mob.PreviousY, mob.Body.Y, between) + mob.Body.HalfH;
            double lift = mob.WindingUp ? 3 : CreatureArt.Lift(mob.Kind.Id, session.Clock, mob.Id, moving, mob.Fleeing, mob.Kind.FleeFor - mob.WanderLeft, mob.WanderLeft);
            int shadow = picture.ShadowWidth;
            // A bird sits on things (decision 0083): standing still on a tile that holds something low, it is drawn on
            // that thing's top, wherever in the tile it stopped, and in front of it, with no shadow on the ground.
            if (!moving && !mob.Fleeing && CreatureArt.Perches(mob.Kind.Id))
            {
                int tx = Num.FloorToInt(mob.Body.X / World.TS), ty = Num.FloorToInt(mob.Body.Y / World.TS);
                int perch = ObjectArt.PerchHeight(session.World.GetTile(TileLayer.Object, tx, ty));
                if (perch > 0) (feetY, lift, shadow) = ((ty + 1) * World.TS + 1, perch + 1, 0);
            }
            // Whatever stands in the open sea is seen in it, a quarter of it at the most (decision 0162).
            int wades = lift == 0 ? Math.Min(Wades(Num.Lerp(mob.PreviousX, mob.Body.X, between), feetY), picture.Colour.Height / 4) : 0;
            Movers.Add(new Mover
            {
                Picture = seen, Glow = glows,
                OriginX = picture.OriginX, OriginY = picture.OriginY,
                X = Num.Lerp(mob.PreviousX, mob.Body.X, between), Y = feetY + wades / 2,
                // It rears up as it winds up for a blow: the warning.
                H = lift, Sunk = wades,
                Order = 3, Id = mob.Id, ShadowWidth = wades > 0 ? 0 : shadow,
            });
            // Nothing settles on what is always in the air.
            if (!mob.Kind.Flies)
            {
                Facing facing = mob.Heading switch { Heading.South => Facing.Front, Heading.North => Facing.Back, _ => Facing.Side };
                SettleOn(mob.Id, session.World, art.Creature(mob.Kind.Id, facing, mirrored: mob.Heading == Heading.West, frame: 0), picture, session.Clock, shows: StruckLeft(mob) <= 0);
            }
        }

        AddFires(session);
        AddClouds(session, between);
        AddTemple(session, between);
        AddHouse(session, between);
        AddSplashes(session, between);
        AddStarwell(session, between);
        AddWaters(session, between);
        AddSpray(session.Clock + (between - 1) * GameSession.Tick);
        AddAngling(session, between);
        AddGrove(session, between);
        AddBorders(session, between);
        AddHollows(session, between);
        AddFriend(session, between);
        AddTavern(session, between);
        AddWaystones(session);
        AddWaiting(session, between);
        AddFlowers(session, between);
        AddBowls(session, session.Clock);
        AddFinds(session, between, showPlayer);
        AddChests(session, between);
        AddSites(session, between);
        AddRiding(session, between);
        AddHermit(session, between);
        AddGulp(session, between);
        AddCamps(session, between);
        AddCalls(session, between);
        AddTosses(session, between);
        AddPacks(session, between);
        AddFeats(session, between);
        AddFarFinds(session, between);
        AddRares(session, between);
        AddAids(session, between);

        int flying = Movers.Count;
        for (int i = 0; i < session.Flight.All.Count; i++)
        {
            Shot shot = session.Flight.All[i];
            AddLoad(shot, between);
            if (AddFoeShot(session, shot, between) || AddFarFindShot(session, shot, between) || AddRareShot(session, shot, between) || AddArsenalShot(session, shot, between) || AddShooterShot(session, shot, between) || AddKitShot(session, shot, between) || AddBladeShot(session, shot, between)) continue;
            if (shot.Kind.Leaps > 0)
            {
                AddLeaping(session, shot, between);
                continue;
            }
            // A skull that comes home turns over and over as it goes (decision 0114).
            if (shot.Kind.Returns && !shot.Kind.Reels)
            {
                PixelCanvas skull = art.Skull((int)Math.Floor(session.Clock * 14) & 3);
                Movers.Add(new Mover
                {
                    // It shines, faintly and of itself, so that it is seen coming in the dark.
                    Picture = skull, Glow = skull, OriginX = skull.Width / 2, OriginY = skull.Height / 2,
                    X = Num.Lerp(shot.PreviousX, shot.X, between), Y = Num.Lerp(shot.PreviousY, shot.Y, between) + 4,
                    H = 10, Order = 5, Id = shot.Id, ShadowWidth = 7,
                });
                Lights.Add(new MovingLight { X = Num.Lerp(shot.PreviousX, shot.X, between), Y = Num.Lerp(shot.PreviousY, shot.Y, between), Reach = 2.2, Colour = SkullLight, Strength = 0.6 });
                continue;
            }
            if (AddStar(session, shot, between) || AddShoreShot(session, shot, between)) continue;
            (int way, double turn) = Tilt(shot.DirX, shot.DirY);
            PixelCanvas arrow = art.Arrow(way, shot.Kind.Name switch { "copper-arrow" => 0, "bronze-arrow" => 1, "iron-arrow" => 2, "steel-arrow" => 3, _ => -1 });
            (double asideX, double asideUp) = shot.Owner == player ? FromTheBow(player, shot, between) : (0, 0);
            Movers.Add(new Mover
            {
                Picture = arrow, OriginX = arrow.Width / 2, OriginY = arrow.Height / 2,
                X = Num.Lerp(shot.PreviousX, shot.X, between) + asideX, Y = Num.Lerp(shot.PreviousY, shot.Y, between),
                H = ArrowHigh + asideUp, Turn = turn, Order = 5, Id = shot.Id, ShadowWidth = 4,
            });
        }

        KeepOverTowers(session, flying);
        AddFlash(session.Clock + (between - 1) * GameSession.Tick);

        for (int i = 0; i < session.Drops.All.Count; i++)
        {
            Drop drop = session.Drops.All[i];
            // (Thrown knives and stars lie one by one, each as it fell: Scene.Kit.cs, Scene.Arsenal.cs.)
            PixelCanvas picture = drop.Item == Items.ThrowingKnife ? art.ThrownKnives[drop.Id * 5 & 15].Colour : drop.Item == Items.IronStar && drop.Count == 1 ? art.Arsenal.IronStar[drop.Id * 3 & 7] : art.Item(drop.Item);
            // A drop at rest rises and falls a little, each out of step with the next.
            double bob = drop.H > 0 ? 0 : 1 + Math.Sin(session.Clock * 4 + drop.Id * 1.7);
            // A fish that has had its water taken from under it jumps about (the drowned room, decision 0228).
            if (DrownedPool?.Room is { Phase: DrownedPhase.Sinks or DrownedPhase.Out } && isFish[drop.Item]) bob = Math.Max(0, 9 * Math.Sin(session.Clock * 7 + drop.Id * 2.3)) * (Math.Sin(session.Clock * 1.3 + drop.Id) > -0.2 ? 1 : 0.1);
            Movers.Add(new Mover
            {
                Picture = picture, OriginX = picture.Width / 2, OriginY = picture.Height,
                X = Num.Lerp(drop.PreviousX, drop.Body.X, between), Y = Num.Lerp(drop.PreviousY, drop.Body.Y, between) + 2,
                H = drop.H + bob, Order = 2, Id = drop.Id, ShadowWidth = 6,
            });
        }

        AddTrinkets(session, between);
        AddKit(session, between);
        AddAils(session, session.Clock + (between - 1) * GameSession.Tick);
        AddShooters(session, between);

        // What is hurt has cracks in it.
        session.Digging.Hurt(hurt);
        foreach ((TileLayer layer, int x, int y, double left) in hurt) Cracks.Add(new Crack(layer, x, y, left > 0.66 ? 1 : left > 0.33 ? 2 : 3));
        // A mark goes where the thing it marks is drawn: a wall's top is TopRise up the screen from its tile, and its face, if it has one, is on its tile. That of what is aimed at goes round all of the wall that shows.
        World world = session.World;
        // (In the Blushgrove only round what can be taken with what is held: nearly nothing there can.)
        if (showTarget && showPlayer && !session.OldShells.Holds && player.Target is { } target && (!session.Blushgrove.Here || Items.Of(player.Bag[player.Slot].Item).Places.Length > 0 || session.Digging.TargetAt(target.X, target.Y) != null))
        {
            bool wall = world.IsWall(target.X, target.Y);
            int high = !wall ? Look.TS : TerrainPainter.IsFaced(world, target.X, target.Y) ? Look.BlockHigh : Look.TS;
            Marks.Add(new Mark { Picture = art.TargetMark(high), X = target.X * World.TS, Y = target.Y * World.TS - (wall ? Look.TopRise : 0), Strength = 0.85 });
        }
    }
}
