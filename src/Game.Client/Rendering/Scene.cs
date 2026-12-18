// What a session looks like this frame: the things that move, the lights that move and the marks, made from
// the session for the renderer. The simulation knows nothing of this (engine guide §8.1): a thing is one
// object of logic, which the session owns, and what is drawn of it is made here, by looking.
//
// Everything that moves is drawn between where it was a tick ago and where it is now, by how far the frame is
// from the last tick to the next (§7).

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Art.Terrain;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed class Scene(ArtLibrary art)
{
    public List<Mover> Movers { get; } = [];
    public List<MovingLight> Lights { get; } = [];
    public List<Mark> Marks { get; } = [];

    /// <summary>Where the player is drawn this frame, on the ground: what the camera follows.</summary>
    public double PlayerX { get; private set; }
    public double PlayerY { get; private set; }

    /// <summary>The player's picture for a heading: its front, its back, its side, or its side mirrored.</summary>
    public PixelCanvas Figure(Heading heading) => heading switch
    {
        Heading.South => art.Figure(FigureLook.Player, Facing.Front),
        Heading.North => art.Figure(FigureLook.Player, Facing.Back),
        Heading.East => art.Figure(FigureLook.Player, Facing.Side),
        _ => art.Figure(FigureLook.Player, Facing.Side, mirrored: true),
    };

    /// <summary>
    /// Makes the frame's movers, lights and marks. `between` is how far the frame is from the last tick to
    /// the next, from 0 to 1; `showTarget` is false when nothing is aiming (no pointer in the window).
    /// </summary>
    public void Build(GameSession session, double between, bool showTarget = true, bool showPlayer = true)
    {
        Movers.Clear();
        Lights.Clear();
        Marks.Clear();

        Player player = session.Player;
        PlayerX = Num.Lerp(player.PreviousX, player.Body.X, between);
        PlayerY = Num.Lerp(player.PreviousY, player.Body.Y, between);
        // The player always carries a small light, so the dark is never total where they stand. A scene without
        // the player (the title's, Front.cs) has neither the light nor the figure.
        if (showPlayer) Lights.Add(new MovingLight { X = PlayerX, Y = PlayerY, Reach = LightKind.Carried.Reach, Colour = LightKind.Carried.Colour, Strength = 1 });
        if (player.Alive && showPlayer)
        {
            PixelCanvas figure = Figure(player.Heading);
            bool flash = player.FlashFor > 0;
            Movers.Add(new Mover
            {
                Picture = flash ? art.Flash(figure) : figure, Glow = flash ? art.Flash(figure) : null,
                OriginX = FigureArt.FeetX, OriginY = FigureArt.FeetY,
                // The body is the feet; the picture stands on their south edge. A walker rises a pixel through the
                // second half of each stride and comes down as the next begins, as its step is heard (Player.Stride);
                // pressed into a wall, going nowhere, it stands on the ground (Player.Striding).
                X = PlayerX, Y = PlayerY + player.Body.HalfH,
                H = player.Striding && player.Stride >= 0.5 ? 1 : 0,
                Order = WorldRenderer.PlayerOrder, ShadowWidth = 10,
            });
        }

        foreach (Mob mob in session.Mobs.All)
        {
            // A dying creature flickers out.
            if (mob.State == MobState.Dying && (int)(mob.StateTime * 30) % 2 == 1) continue;
            // Its frame and how high it is drawn are the clock's (CreatureArt): a motewing's wings beat as it hovers, a
            // mudhop hops while it moves.
            bool moving = mob.Body.X != mob.PreviousX || mob.Body.Y != mob.PreviousY;
            int frame = CreatureArt.FrameAt(mob.Kind.Id, session.Clock, mob.Id, moving, mob.Fleeing);
            Picture picture = mob.Heading switch
            {
                Heading.South => art.Creature(mob.Kind.Id, Facing.Front, frame: frame),
                Heading.North => art.Creature(mob.Kind.Id, Facing.Back, frame: frame),
                Heading.East => art.Creature(mob.Kind.Id, Facing.Side, frame: frame),
                _ => art.Creature(mob.Kind.Id, Facing.Side, mirrored: true, frame: frame),
            };
            bool flash = mob.FlashFor > 0 || mob.State == MobState.Dying;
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
            Movers.Add(new Mover
            {
                Picture = flash ? art.Flash(picture.Colour) : picture.Colour, Glow = flash ? art.Flash(picture.Colour) : picture.Glow,
                OriginX = picture.OriginX, OriginY = picture.OriginY,
                X = Num.Lerp(mob.PreviousX, mob.Body.X, between), Y = feetY,
                // It rears up as it winds up for a blow: the warning.
                H = lift,
                Order = 3, Id = mob.Id, ShadowWidth = shadow,
            });
        }

        foreach (Shot shot in session.Flight.All)
        {
            int octant = (int)Math.Round(Math.Atan2(shot.DirY, shot.DirX) / (Math.PI / 4));
            PixelCanvas arrow = art.Arrow(octant);
            Movers.Add(new Mover
            {
                Picture = arrow, OriginX = arrow.Width / 2, OriginY = arrow.Height / 2,
                X = Num.Lerp(shot.PreviousX, shot.X, between), Y = Num.Lerp(shot.PreviousY, shot.Y, between),
                H = 7, Order = 5, Id = shot.Id, ShadowWidth = 4,
            });
        }

        foreach (Drop drop in session.Drops.All)
        {
            PixelCanvas picture = art.Item(drop.Item);
            // A drop at rest rises and falls a little, each out of step with the next.
            double bob = drop.H > 0 ? 0 : 1 + Math.Sin(session.Clock * 4 + drop.Id * 1.7);
            Movers.Add(new Mover
            {
                Picture = picture, OriginX = picture.Width / 2, OriginY = picture.Height,
                X = Num.Lerp(drop.PreviousX, drop.Body.X, between), Y = Num.Lerp(drop.PreviousY, drop.Body.Y, between) + 2,
                H = drop.H + bob, Order = 2, Id = drop.Id, ShadowWidth = 6,
            });
        }

        // Marks go where the thing they mark is drawn. A wall's top is TopRise up the screen from its tile,
        // and its face, if it has one, is on its tile: cracks go on the face, or on the top of a wall that
        // has none, and the mark of what is aimed at goes round all of the wall that shows.
        World world = session.World;
        foreach ((int x, int y, double left) in session.Digging.Hurt)
        {
            bool onTop = world.IsWall(x, y) && !TerrainPainter.IsFaced(world, x, y);
            Marks.Add(new Mark { Picture = art.Cracks(left > 0.66 ? 1 : left > 0.33 ? 2 : 3), X = x * World.TS, Y = y * World.TS - (onTop ? Look.TopRise : 0), Strength = 1 });
        }
        if (showTarget && showPlayer && player.Target is { } target)
        {
            bool wall = world.IsWall(target.X, target.Y);
            int high = !wall ? Look.TS : TerrainPainter.IsFaced(world, target.X, target.Y) ? Look.BlockHigh : Look.TS;
            Marks.Add(new Mark { Picture = art.TargetMark(high), X = target.X * World.TS, Y = target.Y * World.TS - (wall ? Look.TopRise : 0), Strength = 0.85 });
        }
    }
}
