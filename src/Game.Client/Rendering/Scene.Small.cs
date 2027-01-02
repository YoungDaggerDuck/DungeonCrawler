// Insects and small animals as a frame shows them (decision 0270; Scene.Foes.cs is the hub for whoever has poses): which picture, how high it flies, its light, and what glints on a golden one. All of it is by the clock and the creature: nothing is kept but how far each has gone, for its feet. Beside them what one does
// to them: a knot of light as a net closes, a puff as one is let go, and whoever lives under a dome of glass.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba FireflyLight = new(190, 236, 90), EmberflyLight = new(255, 140, 60), WormLight = new(120, 232, 214), MoonWings = new(150, 226, 232);
    static readonly Rgba[] NetBits = [Rgba.White, Rgba.Hex("#e6eef6"), Rgba.Hex("#ffe9a8")], GoldBits = [Rgba.White, Rgba.Hex("#fff2b0"), Rgba.Hex("#ffd24a")], FlutterBits = [Rgba.Hex("#f4f8fb"), Rgba.Hex("#d4e2ea")];

    // How high on a flower one sits.
    const double OnAFlower = 11;

    void AttachSmall(GameSession session)
    {
        session.Nets.Netted_ += (page, x, y) =>
        {
            bool gold = Netted.All[page].Golden;
            Temple.Dust.Burst(x, y - 6, gold ? 26 : 9, gold ? 70 : 38, gold ? 60 : 34, gold ? 0.8 : 0.4, gold ? GoldBits : NetBits, 1, 6, shines: gold);
        };
        session.Nets.Moved += (x, y) => Temple.Dust.Burst(x, y - 4, 6, 30, 30, 0.4, FlutterBits, 1, 4);
    }

    // Which of its two steps one is in, by how far it has gone over the ground.
    FoePose SmallStep(Mob mob, double x, double y, double way) => WalkedOf(mob, x, y, way) < 0.5 ? FoePose.Walk0 : FoePose.Walk1;

    void AddSmall(Mob mob, GameSession session, double between)
    {
        ushort kind = mob.Kind.Id;
        double clock = session.Clock + (between - 1) * GameSession.Tick, x = Num.Lerp(mob.PreviousX, mob.Body.X, between), feet = Num.Lerp(mob.PreviousY, mob.Body.Y, between) + mob.Body.HalfH, high = 0;
        if (mob.State == MobState.Dying)
        {
            // As good as nothing: a few bits, once.
            if (mob.StateTime <= 1.5 * GameSession.Tick && !foesWent.ContainsKey(-mob.Id)) { foesWent[-mob.Id] = (x, feet, 0); Temple.Dust.Burst(x, feet - 5, 7, 34, 30, 0.4, FlutterBits, 1, 4); }
            return;
        }
        bool goes = Goes(mob), sits = mob.Rest > 0;
        double own = mob.Id * 0.61803 % 1 * 6.283;
        FoePose pose = FoePose.Stand;
        int shadow = 7;
        if (Creatures.IsButterfly(kind))
        {
            // Shut up over its back on a flower, opening now and then; and never the shortest way.
            if (sits) (pose, high) = ((clock * 0.55 + own) % 1 < 0.24 ? FoePose.Fly1 : FoePose.Stand, OnFlower(session, mob) ? OnAFlower : 0);
            else (pose, high) = (((int)(clock * 14 + own * 3) & 3) switch { 0 => FoePose.Fly0, 1 or 3 => FoePose.Fly1, _ => FoePose.Fly2 }, 13 + 4 * Math.Sin(clock * 1.9 + own) + 1.5 * Math.Sin(clock * 17 + own));
            shadow = 6;
            if (kind == Creatures.ButterflyMoon) Lights.Add(new MovingLight { X = x, Y = feet - 2, Reach = 1.5, Colour = MoonWings, Strength = 0.45 });
        }
        else if (kind is Creatures.Ladybird or Creatures.LadybirdGold) (pose, high, shadow) = sits ? (FoePose.Stand, OnFlower(session, mob) ? OnAFlower : 0, 5) : (FoePose.Fly1, 9 + 3 * Math.Sin(clock * 3.1 + own), 5);
        else if (kind is Creatures.LampMoth or Creatures.SkullMoth) (pose, high, shadow) = sits ? (FoePose.Stand, 0, 7) : ((int)(clock * 13 + own) % 2 == 0 ? FoePose.Fly0 : FoePose.Fly1, 15 + 5 * Math.Sin(clock * 2.3 + own) + 1.4 * Math.Sin(clock * 15 + own), 6);
        else if (kind is Creatures.Firefly or Creatures.Emberfly)
        {
            // They blink in waves that go through all of them, as people pass something on.
            bool ember = kind == Creatures.Emberfly;
            double wave = (clock * 0.42 + x * 0.0032 + feet * 0.0047 + own * 0.018) % 1, on = wave < 0.46 ? Math.Sin(Math.PI * wave / 0.46) : 0;
            high = 12 + 6 * Math.Sin(clock * 0.9 + own) + 2 * Math.Sin(clock * 2.7 + own * 2);
            (pose, shadow) = (on > 0.25 ? FoePose.Fly1 : FoePose.Other0, 4);
            Lights.Add(new MovingLight { X = x, Y = feet - 2, Reach = ember ? 1.8 : 2.3, Colour = ember ? EmberflyLight : FireflyLight, Strength = 0.12 + 0.66 * on });
        }
        else if (Creatures.IsDragonfly(kind)) (pose, high, shadow) = ((int)(clock * 22 + own) % 2 == 0 ? FoePose.Fly0 : FoePose.Fly1, 12 + 1.2 * Math.Sin(clock * 5 + own), 7);
        else if (kind is Creatures.Grasshopper or Creatures.GrasshopperGold or Creatures.CaveCricket)
        {
            bool cricket = kind == Creatures.CaveCricket;
            double near = Math.Abs(mob.Body.X - session.Player.Body.X) + Math.Abs(mob.Body.Y - session.Player.Body.Y), air = mob.Fleeing ? Math.Clamp(1 - mob.WanderLeft / mob.Kind.FleeFor, 0, 1) : 0;
            if (air > 0) (pose, high) = (cricket ? FoePose.Stand : FoePose.Fly1, 88 * air * (1 - air));
            // (It plays on one wing with the other: one sees them go.)
            else if (cricket && near > mob.Kind.Hushes * World.TS && (clock * 0.16 + own) % 1 < 0.35 && (int)(clock * 24) % 2 == 0) pose = FoePose.Other0;
            shadow = air > 0 ? 7 : 9;
        }
        else if (kind == Creatures.Hedgehog) (pose, shadow) = mob.Held > 0 ? (FoePose.Hides, 9) : (SmallStep(mob, x, feet, 7), 12);
        else if (Creatures.IsHermitCrab(kind)) (pose, shadow) = mob.Held > 0 ? (FoePose.Hides, 9) : (SmallStep(mob, x, feet, 5), 11);
        else if (kind == Creatures.Scorpling) (pose, shadow) = mob.Held > 0 ? (FoePose.Ready, 12) : (SmallStep(mob, x, feet, 6), 12);
        else if (kind == Creatures.Roller)
        {
            // A ball that hops a little as it goes, and is one for a moment more.
            bool ball = mob.Fleeing || sits;
            (pose, shadow) = (ball ? FoePose.Hides : SmallStep(mob, x, feet, 5), ball ? 7 : 10);
            if (mob.Fleeing) high = Math.Abs(Math.Sin(clock * 15 + own)) * 2.4 * mob.WanderLeft / mob.Kind.FleeFor;
        }
        else if (kind is Creatures.Mouse or Creatures.MouseGold) (pose, shadow) = (goes ? SmallStep(mob, x, feet, mob.Fleeing ? 12 : 7) : FoePose.Walk0, 11);
        else if (kind == Creatures.Newt) (pose, shadow) = (goes ? SmallStep(mob, x, feet, 7) : FoePose.Walk0, 0);
        else if (kind == Creatures.PondSkater) (pose, shadow) = (goes ? FoePose.Walk1 : FoePose.Walk0, 0);
        else if (kind == Creatures.Glowworm)
        {
            pose = (int)(clock * 1.5 + own) % 2 == 0 ? FoePose.Walk0 : FoePose.Walk1;
            shadow = 5;
            Lights.Add(new MovingLight { X = x, Y = feet - 1, Reach = 1.9, Colour = WormLight, Strength = 0.55 + 0.06 * Math.Sin(clock * 2 + own) });
        }
        else if (kind == Creatures.Penguin)
        {
            if (mob.Slipping > 0)
            {
                Slips(mob, x, feet, clock, Slip.Lasts - mob.Slipping - (1 - between) * GameSession.Tick);
                return;
            }
            // It walks, from one foot to the other; on ice one that flees lies down and slides.
            bool slides = goes && Slip.Smooth(session.World, x, feet - 1) && !Slip.Upright(mob);
            (pose, shadow) = slides ? (FoePose.Hides, 13) : (goes ? SmallStep(mob, x, feet, 6) : FoePose.Stand, 10);
        }
        else if (kind == Creatures.SnowHare)
        {
            double leap = goes ? WalkedOf(mob, x, feet, mob.Fleeing ? 30 : 18) : 0;
            (pose, high, shadow) = (leap is > 0.08 and < 0.86 ? FoePose.Fly1 : FoePose.Stand, goes ? (mob.Fleeing ? 7 : 4) * Math.Sin(Math.PI * Math.Clamp((leap - 0.08) / 0.78, 0, 1)) : 0, 10);
        }
        else if (kind == Creatures.MereStrider)
        {
            // It stands for long; now and then it strikes down, and stands again.
            double turn = (clock * 0.11 + own) % 1;
            (pose, shadow) = (goes ? SmallStep(mob, x, feet, 12) : turn is > 0.90 and < 0.93 ? FoePose.Strike1 : FoePose.Stand, 9);
        }
        else if (kind == Creatures.LanternFrog)
        {
            // One begins, the ones beside it join in, and it goes through all of them.
            double wave = (clock * 0.19 + x * 0.0021 + feet * 0.0029 + own * 0.012) % 1, air = mob.Fleeing ? Math.Clamp(1 - mob.WanderLeft / mob.Kind.FleeFor, 0, 1) : 0;
            bool sings = !goes && wave < 0.55 && wave * 7 % 1 < 0.62;
            (pose, high, shadow) = (goes ? FoePose.Fly1 : sings ? FoePose.Other0 : FoePose.Stand, air > 0 ? 40 * air * (1 - air) : 0, 9);
            if (sings) Lights.Add(new MovingLight { X = x, Y = feet - 2, Reach = 2.1, Colour = FireflyLight, Strength = 0.5 });
        }
        else if (kind is Creatures.CapSnail or Creatures.CapSnailRose) (pose, shadow) = (goes ? SmallStep(mob, x, feet, 7) : FoePose.Walk0, 11);
        else if (kind is Creatures.Parrot or Creatures.ParrotBlue or Creatures.ParrotGreen)
            (pose, high, shadow) = goes ? ((int)(clock * 9 + own) % 2 == 0 ? FoePose.Fly0 : FoePose.Fly1, 15 + 2 * Math.Sin(clock * 5 + own), 8) : (FoePose.Stand, 0, 7);
        else if (kind == Creatures.Tortoise) (pose, shadow) = (goes ? SmallStep(mob, x, feet, 7) : FoePose.Walk0, 11);
        else if (kind == Creatures.Sheep) (pose, shadow) = (goes ? SmallStep(mob, x, feet, 7) : (clock * 0.13 + own) % 1 < 0.66 ? FoePose.Other0 : FoePose.Walk0, 13);
        else if (kind == Creatures.Lamb)
        {
            (pose, shadow) = (goes ? SmallStep(mob, x, feet, 5) : FoePose.Walk0, 9);
            if (goes) high = 2.2 * Math.Abs(Math.Sin(clock * 9 + own)); // (it does not walk, it hops)
        }
        else if (kind == Creatures.SporeMite)
        {
            (pose, shadow) = (goes ? SmallStep(mob, x, feet, 5) : FoePose.Walk0, 7);
            Lights.Add(new MovingLight { X = x, Y = feet - 2, Reach = 1.6, Colour = WormLight, Strength = 0.4 });
        }
        else if (kind == Creatures.Frosthorn) (pose, shadow) = (goes ? SmallStep(mob, x, feet, 5) : FoePose.Walk0, 11);
        else if (mob.Kind.Family == "duck") (high, shadow) = (-Math.Round(0.5 + 0.5 * Math.Sin(clock * 2.8 + own)), 0);

        Picture picture = art.Foe(kind).Of(mob.Heading, pose);
        Movers.Add(new Mover { Picture = picture.Colour, Glow = picture.Glow, OriginX = picture.OriginX, OriginY = picture.OriginY, X = x, Y = feet, H = high, Order = 3, Id = mob.Id, ShadowWidth = shadow });
        if (mob.Kind.Golden.Length == 0 && Creatures.PageOf(kind) is >= 0 and var page && Netted.All[page].Golden) Glitters(x, feet - high - 5, clock, mob.Id);
    }

    // Its feet go, it comes down on its back and turns as it slides, its feet in the air; it sits there and shakes its head, little lights going round that; and is up again, and looks whether anybody saw (Sim/States/Slip.cs).
    readonly Dictionary<int, double> slipsSeen = [];

    void Slips(Mob mob, double x, double feet, double clock, double since)
    {
        const double down = 0.30, sits = 2.75;
        (Heading way, FoePose pose, double high, int shadow) = (mob.Heading, FoePose.Hurt, 0.0, 11);
        if (since < 0.15) high = 4 * Math.Sin(Math.PI * since / 0.30);
        else if (since < down) high = 4 * (1 - (since - 0.15) * (since - 0.15) / (0.15 * 0.15));
        else if (since < Slip.Slides)
        {
            // (Nearly twice round, fast at first.)
            double u = (since - down) / (Slip.Slides - down);
            way = (Heading)(((int)mob.Heading + (int)(7.5 * (1 - (1 - u) * (1 - u)))) & 3);
            (pose, shadow) = (((int)(since * 9) & 3) switch { 0 => FoePose.Down0, 2 => FoePose.Down1, _ => FoePose.Lies }, 13);
            if (since < down + 0.16) high = 2 * Math.Sin(Math.PI * (since - down) / 0.16);
        }
        else if (since < sits)
        {
            (way, pose) = (Heading.South, FoePose.Sits);
            if (since < Slip.Slides + 0.55) x += (int)(since * 15) % 2 == 0 ? 0.6 : -0.6;
            for (int k = 0; k < 3; k++)
            {
                double a = clock * 5.2 + k * 2 * Math.PI / 3;
                Temple.Lights.Add(new TempleView.Point(Math.Round(x + 6.5 * Math.Cos(a)), Math.Round(feet - 13 + 2 * Math.Sin(a)), GoldBits[1], 0.95 * Math.Clamp((sits - since) / 0.3, 0, 1), 2));
            }
        }
        else (way, pose) = (since < 3.05 ? Heading.East : since < 3.4 ? Heading.West : Heading.South, FoePose.Stand);
        // A puff of what lies on the ice as it lands, and some more behind it as it slides.
        double before = slipsSeen.TryGetValue(mob.Id, out double was) && was <= since ? was : 0;
        if (slipsSeen.Count > 40) slipsSeen.Clear();
        slipsSeen[mob.Id] = since;
        if (before < down && since >= down) Temple.Dust.Burst(x, feet - 2, 8, 34, 26, 0.4, FlutterBits, 1, 4);
        else if (since is > down and < 1.2 && (int)(before * 14) != (int)(since * 14)) Temple.Dust.Burst(x - 4 * (mob.Body.X - mob.PreviousX), feet - 1 - 4 * (mob.Body.Y - mob.PreviousY), 1, 14, 12, 0.35, FlutterBits, 1, 2);
        Picture picture = art.Foe(mob.Kind.Id).Of(way, pose);
        Movers.Add(new Mover { Picture = picture.Colour, Glow = picture.Glow, OriginX = picture.OriginX, OriginY = picture.OriginY, X = x, Y = feet, H = high, Order = 3, Id = mob.Id, ShadowWidth = shadow });
    }

    // A golden one glints: a small star here and there on it, one after another.
    void Glitters(double x, double y, double clock, int own)
    {
        int beat = (int)Math.Floor(clock * 2.6 + own * 0.37);
        double at = clock * 2.6 + own * 0.37 - beat, much = Math.Sin(Math.PI * Math.Min(1, at / 0.55));
        if (at > 0.55) return;
        double gx = Math.Round(x + (Engine.Hash.Hash2(beat, own, 0x601D) - 0.5) * 12), gy = Math.Round(y + (Engine.Hash.Hash2(beat, own, 0x601E) - 0.5) * 8);
        Temple.Lights.Add(new TempleView.Point(gx, gy, Rgba.White, much));
        if (much < 0.5) return;
        for (int k = -1; k <= 1; k += 2)
        {
            Temple.Lights.Add(new TempleView.Point(gx + k, gy, GoldBits[1], much * 0.8));
            Temple.Lights.Add(new TempleView.Point(gx, gy + k, GoldBits[1], much * 0.8));
        }
    }

    static bool OnFlower(GameSession session, Mob mob) => Array.IndexOf(Tiles.FlowerKinds, session.World.GetTile(TileLayer.Object, Num.FloorToInt(mob.Body.X / World.TS), Num.FloorToInt(mob.Body.Y / World.TS))) >= 0;

    // ---- Under glass, and in a jar ----

    // Whoever lives under a dome is before its back and behind what shines on its front. It does there what it does outside, in a small way.
    void AddDome(GameSession session, int tx, int ty, double clock)
    {
        double x = (tx + 0.5) * World.TS, y = (ty + 1) * World.TS, own = Hash.Hash2(tx, ty, 78) * 6.283;
        int id = 3_500_000 + (ty & 511) * 512 + (tx & 511);
        if (Nets.In(session.World.GetState(TileLayer.Object, tx, ty)) is not (>= 0 and var page)) return;
        ushort kind = Creatures.Named(Netted.All[page].Creature)!.Id;
        Heading way = (int)Math.Floor(clock * 0.13 + own) % 2 == 0 ? Heading.East : Heading.West;
        double up = 0;
        Picture picture;
        if (!Creatures.IsSmall(kind)) picture = art.Creature(kind, Facing.Side, frame: kind == Creatures.Motewing ? (int)(clock * 6) % 2 : 0);
        else
        {
            FoePose pose = FoePose.Stand;
            bool rests = (clock * 0.09 + own) % 1 < 0.55;
            if (Creatures.IsButterfly(kind)) (pose, up) = rests ? ((clock * 0.6 + own) % 1 < 0.3 ? FoePose.Fly1 : FoePose.Stand, 0) : (((int)(clock * 12) & 3) switch { 0 => FoePose.Fly0, 1 or 3 => FoePose.Fly1, _ => FoePose.Fly2 }, 3 + Math.Sin(clock * 2));
            else if (Creatures.IsDragonfly(kind)) (pose, up) = ((int)(clock * 20) % 2 == 0 ? FoePose.Fly0 : FoePose.Fly1, 3);
            else if (kind is Creatures.LampMoth or Creatures.SkullMoth) (pose, up) = rests ? (FoePose.Stand, 0) : ((int)(clock * 12) % 2 == 0 ? FoePose.Fly0 : FoePose.Fly1, 3 + Math.Sin(clock * 2.2));
            else if (kind is Creatures.Firefly or Creatures.Emberfly) (pose, up) = ((clock * 0.4 + own) % 1 < 0.6 ? FoePose.Fly1 : FoePose.Other0, 4 + 2 * Math.Sin(clock * 1.3 + own));
            else if (kind is Creatures.Roller or Creatures.Hedgehog || Creatures.IsHermitCrab(kind)) pose = rests ? FoePose.Hides : FoePose.Walk0;
            else pose = (int)(clock * 1.2 + own) % 2 == 0 && !rests ? FoePose.Walk1 : FoePose.Walk0;
            // (From above, a butterfly with open wings is seen best.)
            picture = art.Foe(kind).Of(Creatures.IsButterfly(kind) && !rests ? Heading.South : way, pose);
        }
        Movers.Add(new Mover { Picture = picture.Colour, Glow = picture.Glow, OriginX = picture.OriginX, OriginY = picture.OriginY, X = x - 1, Y = y - 5, H = up, Depth = y + 0.3, Order = 2, Id = id });
        PixelCanvas shine = NetArt.Shine.Colour;
        Movers.Add(new Mover { Picture = shine, OriginX = NetArt.Shine.OriginX, OriginY = NetArt.Shine.OriginY, X = x, Y = y, Depth = y + 0.4, Order = 2, Id = id + 1_000_000 });
        if (Netted.All[page].Golden) Glitters(x - 1, y - 11 - up, clock, id);
    }

    // Three fireflies in a jar, each with a way and a wink of its own.
    void AddJar(int tx, int ty, double clock)
    {
        double x = (tx + 0.5) * World.TS, y = (ty + 1) * World.TS, own = Hash.Hash2(tx, ty, 79) * 6.283;
        for (int k = 0; k < 3; k++)
        {
            double a = clock * (0.7 + 0.23 * k) + own + 2.1 * k, on = (clock * 0.5 + 0.31 * k + own) % 1 < 0.72 ? 1 : 0.35, px = Math.Round(x - 0.5 + 3.4 * Math.Sin(a)), py = Math.Round(y - 5.5 + 2.6 * Math.Sin(a * 1.37 + k));
            Temple.Lights.Add(new TempleView.Point(px, py, FireflyLight, 0.55 * on, 2));
            Temple.Lights.Add(new TempleView.Point(px, py, GoldBits[1], on));
        }
    }
}
