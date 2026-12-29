// A chest with legs, as a frame shows it (decision 0212; Scene.cs is the hub; Game.Sim's Bolt.cs says what it does; its pictures are LeggedArt's). It sits as a chest sits, gets up, runs by steps that go by its way on the ground and not by the clock, and gasps with its lid up while it gets its breath
// back: that is when one catches it. Dust where its paws come down; coins that shine as it is hit are drops like any.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    void AddLegged(Mob mob, GameSession session, double between)
    {
        double clock = session.Clock + between * GameSession.Tick, x = Num.Lerp(mob.PreviousX, mob.Body.X, between), feet = Num.Lerp(mob.PreviousY, mob.Body.Y, between) + mob.Body.HalfH;
        bool up = mob.State is MobState.Bolt or MobState.Stagger, rising = up && mob.Held > 0, runs = up && !rising && (mob.Body.X != mob.PreviousX || mob.Body.Y != mob.PreviousY) && (mob.Wandering.X != 0 || mob.Wandering.Y != 0);
        Picture picture;
        double hop = 0;
        if (!up) picture = LeggedArt.Sitting;
        else if (rising) picture = mob.Held > mob.Kind.Rises * 0.66 ? LeggedArt.Rising(0) : mob.Held > mob.Kind.Rises * 0.33 ? LeggedArt.Rising(1) : LeggedArt.Standing(Heading.South);
        else if (runs)
        {
            double along = mob.Heading is Heading.East or Heading.West ? x : feet;
            int step = Num.FloorToInt(along / LeggedArt.Stride);
            if (mob.Heading is Heading.West or Heading.North) step = -step;
            picture = LeggedArt.Running(mob.Heading, ((step % LeggedArt.Steps) + LeggedArt.Steps) % LeggedArt.Steps);
        }
        // Out of breath: its lid goes up and down, quickly at first.
        else picture = mob.Heading is var way && (int)(clock * 5.2) % 2 == 0 ? LeggedArt.Gasping(way) : LeggedArt.Standing(way);
        bool flash = mob.FlashFor > 0;
        PixelCanvas colour = flash ? art.Flash(picture.Colour) : picture.Colour;
        int wades = Math.Min(Wades(x, feet), picture.Colour.Height / 4);
        PixelCanvas shade = art.Shadow(26);
        Movers.Add(new Mover
        {
            Picture = colour, Glow = flash ? colour : null, OriginX = picture.OriginX, OriginY = picture.OriginY, X = x, Y = feet + wades / 2, H = hop, Sunk = wades, Order = 3, Id = mob.Id,
            Cast = wades > 0 ? null : shade, CastX = -shade.Width / 2, CastY = -(int)mob.Body.HalfH - shade.Height / 2 + 1,
        });
        if (!up) AddSealedAt(x, feet, clock, mob.Id);
        if (runs && Math.Floor(clock * 14) != Math.Floor((clock - 1.0 / 60) * 14)) Temple.Dust.Burst(x - mob.Wandering.X * 6, feet - 1, 2, 10, 14, 0.35, SandMotes, 2, 6);
    }
}
