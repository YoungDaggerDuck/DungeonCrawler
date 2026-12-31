// A camp round its people (decisions 0216 and 0258; Scene.cs is the hub; the thieves themselves are Scene.Rooks.cs, goblins Scene.Foes.Goblins.cs): whoever sits in the cage, and what they do once they are out; the bell that swings; coins that fly out of a pocket; a fire that goes out; the light in a hut's door, and who snores behind it.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Life;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba[] ColdAsh = [Rgba.Hex("#8c8794"), Rgba.Hex("#c0bcc4"), Rgba.Hex("#5a545e")], RookFeathers = [Rgba.Hex("#46506c"), Rgba.Hex("#8b9fb2"), Rgba.Hex("#262638")];
    static readonly Rgba BellRing = new(255, 220, 130);

    /// <summary>What is in a cage that holds a beast: one with a horn.</summary>
    const ushort Caged = Creatures.Hornback;

    readonly Speech freedSays = new();

    void AttachCamps(GameSession session)
    {
        AttachRooks(session);
        session.Camps.Says += words => freedSays.Say(words, session.Clock);
        session.Camps.Told += (moment, x, y, number) =>
        {
            Dust dust = Temple.Dust;
            double now = session.Clock;
            switch (moment)
            {
                case CampMoment.Rings: bursts.Add((x - 4, y - 24, now, 5, 0.6, BellRing)); break;
                case CampMoment.Snatches:
                    for (int k = 0; k < Math.Min(8, 2 + number); k++) Sparkle(x, y - 10, 12, 12, CoinLights, 0.7);
                    dust.Burst(x, y - 8, Math.Min(7, number), 70, 80, 0.5, CoinLights, 2, 3);
                    break;
                case CampMoment.FireDies: dust.Burst(x, y - 10, 16, 24, 44, 1.1, ColdAsh, 2, 7); break;
                case CampMoment.TornDown: dust.Burst(x, y, 20, 70, 50, 1.2, number == (int)CampFolk.Goblins ? HideBits : RookFeathers, 2, 30); break;
                case CampMoment.ComesOut:
                    cameOut[number] = now;
                    dust.Burst(x, y - 4, 9, 40, 30, 0.4, DustTones, 2, 5);
                    break;
                case CampMoment.Roars:
                    rookSaw[number] = now;
                    Shaking(1.6, 0.35);
                    break;
                case CampMoment.Tumbles:
                    tumbled[number] = now;
                    dust.Burst(x, y - 22, 14, 74, 66, 0.7, SplinterTones, 2, 12);
                    break;
                case CampMoment.CageOpens:
                    dust.Burst(x + 8, y - 8, 10, 60, 50, 0.4, RailSparks, 1, 3, shines: true);
                    if (number == 2) Shaking(2.2, 0.25);
                    break;
                case CampMoment.Tramples:
                    dust.Burst(x, y, 14, 90, 70, 0.6, RookFeathers, 2, 5);
                    dust.Burst(x, y + 4, 8, 60, 30, 0.5, DustTones, 2, 4);
                    Shaking(1.6, 0.14);
                    break;
                case CampMoment.FreedGoes: dust.Settle(x, y - 6, 14, DustTones); break;
            }
        };
    }

    void AddCamps(GameSession session, double between)
    {
        AddRookTalk(session, between);
        double clock = session.Clock + (between - 1) * GameSession.Tick;
        for (int at = 0; at < session.Camps.All.Count; at++)
        {
            Camp c = session.Camps.All[at];
            if (!c.Here) continue;
            if (c.Folk == CampFolk.Goblins) AddHuts(session, c, clock);
            if (c.Captive == 0 || c.Setting.Cage is not { } cage) continue;
            double x = (c.X + cage.X + 1.5) * World.TS, y = (c.Y + cage.Y + 1) * World.TS - 9;
            if (NotSeen(x, y, 60) || session.World.GetTile(TileLayer.Object, c.X + cage.X, c.Y + cage.Y) != Tiles.CampCage) continue;
            if (c.Captive == 1)
            {
                // He sits there, and follows whoever goes by with his eyes.
                FolkPictures.Look look = art.Folk.Of(Camps.Captive).Of(SpotWay.South, clock % 3.9 < 0.13 ? FolkAct.SitShut : FolkAct.Sit);
                Movers.Add(new Mover { Picture = look.Colour, OriginX = look.OriginX, OriginY = look.OriginY, X = x - 4, Y = y, Order = 1, Id = 7_500_000 + c.Number });
            }
            else
            {
                Picture beast = art.Back(Caged).Of(clock % 7 < 3.5 ? Heading.East : Heading.West, clock % 1.7 < 0.8 ? BackPose.Stand : BackPose.Breath);
                Movers.Add(new Mover { Picture = beast.Colour, Glow = beast.Glow, OriginX = beast.OriginX, OriginY = beast.OriginY, X = x, Y = y + 2, Order = 1, Id = 7_500_000 + c.Number });
            }
        }
        if (session.Camps.Out is not { } f) return;
        Walker w = f.Self;
        double fx = Num.Lerp(w.PreviousX, w.X, between), fy = Num.Lerp(w.PreviousY, w.Y, between);
        bool goes = Math.Abs(w.X - w.PreviousX) + Math.Abs(w.Y - w.PreviousY) > 0.02;
        if (f.What == 1)
        {
            FolkPictures own = art.Folk.Of(Camps.Captive);
            bool says = AddSpeech(freedSays, fx, fy, own.Top, Folks.Of(Camps.Captive).Voice, clock, rookPassed);
            FolkAct act = goes ? FolkAct.Walk + (int)(w.Walked / 20 * 6 % 6) : says ? FolkAct.Say : clock % 3.9 < 0.13 ? FolkAct.Shut : FolkAct.Stand;
            FolkPictures.Look look = own.Of(w.Way, act);
            Movers.Add(new Mover { Picture = look.Colour, OriginX = look.OriginX, OriginY = look.OriginY, X = fx, Y = fy, Order = 3, Id = 7_500_900, ShadowWidth = Math.Min(22, own.Wide - 2) });
            return;
        }
        Heading heading = w.Way switch { SpotWay.East => Heading.East, SpotWay.West => Heading.West, SpotWay.North => Heading.North, _ => Heading.South };
        Picture runs = art.Back(Caged).Of(heading, BackPose.Charge + (int)(w.Walked / BackArt.RunWay * 6 % 6));
        PixelCanvas shade = art.Shadow(BackArt.Broad);
        Movers.Add(new Mover { Picture = runs.Colour, Glow = runs.Glow, OriginX = runs.OriginX, OriginY = runs.OriginY, X = fx, Y = fy, Order = 3, Id = 7_500_901, Cast = shade, CastX = -shade.Width / 2, CastY = -6 - shade.Height / 2 });
        if (goes && (int)(clock * 20) % 3 == 0) Temple.Dust.Burst(fx, fy, 2, 30, 24, 0.4, DustTones, 2, 5);
    }

    // Who has come out of a hut just now, and who has come down from the tower, by number, and when.
    readonly Dictionary<int, double> cameOut = [], tumbled = [];

    static readonly Rgba[] HideBits = [Rgba.Hex("#c08862"), Rgba.Hex("#8a5a40"), Rgba.Hex("#e8c8a0")], SplinterTones = [Rgba.Hex("#8f6a48"), Rgba.Hex("#d6b27e"), Rgba.Hex("#5a3e2c")];
    static readonly Rgba HutLight = new(255, 150, 80);

    // A hut somebody lives in has a light in its door; and at night, or while the chief is in, one hears who is behind it, and sees it.
    void AddHuts(GameSession session, Camp c, double clock)
    {
        if (!c.Lived) return;
        CampThing[] homes = c.Setting.Homes;
        for (int k = 0; k < homes.Length; k++)
        {
            int tx = c.X + homes[k].X, ty = c.Y + homes[k].Y;
            if (session.World.GetTile(TileLayer.Object, tx, ty) != Tiles.GoblinHut || (Tiles.OwnOf(session.World.GetState(TileLayer.Object, tx, ty)) & Tiles.HutCold) != 0) continue;
            double x = (tx + 1) * World.TS, foot = (ty + 1) * World.TS;
            if (NotSeen(x, foot, 60)) continue;
            Lights.Add(new MovingLight { X = x, Y = foot + 3, Reach = 2.5, Colour = HutLight, Strength = 0.62 + 0.05 * Math.Sin(clock * 11 + tx) + 0.03 * Math.Sin(clock * 23 + ty) });
            int inside = 0;
            for (int i = 0; i < session.Mobs.All.Count; i++)
                if (session.Mobs.All[i] is { Inside: true } mob && mob.Camp == c.Number && c.Setting.Posts[mob.Post].Hut == k + 1) inside++;
            for (int i = 0; i < Math.Min(2, inside); i++) Snores(x - 4 + 9 * i, foot - 25, clock + tx * 0.37 + i * 0.8);
        }
    }

    // What flies over a goblins' tower is drawn over it, from the so-manieth of those that move on.
    void KeepOverTowers(GameSession session, int from)
    {
        for (int i = from; i < Movers.Count; i++)
            if (Movers[i].Depth == 0 && OverTower(session, Movers[i].X, Movers[i].Y) is > 0 and var line) Movers[i] = Movers[i] with { Depth = line };
    }

    // The line something over a tower is to be drawn by, or 0 for its own.
    static double OverTower(GameSession session, double x, double y)
    {
        for (int k = 0; k < session.Camps.All.Count; k++)
        {
            Camp c = session.Camps.All[k];
            if (!c.Here || c.Setting.Tower is not { } t) continue;
            double tx = (c.X + t.X + 1) * World.TS, foot = (c.Y + t.Y + 1) * World.TS;
            if (Math.Abs(x - tx) < 24 && y < foot + 1 && y > foot - 66 && session.World.GetTile(TileLayer.Object, c.X + t.X, c.Y + t.Y) == Tiles.GoblinTower) return foot + 1;
        }
        return 0;
    }
}
