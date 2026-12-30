// A raven camp round its people (decision 0216; Scene.cs is the hub; the thieves themselves are Scene.Rooks.cs): whoever sits in the cage, and what they do once they are out; the bell that swings; coins that fly out of a pocket; a fire that goes out.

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
                case CampMoment.TornDown: dust.Burst(x, y, 20, 70, 50, 1.2, RookFeathers, 2, 30); break;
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
            if (!c.Here || c.Captive == 0) continue;
            double x = (c.X + c.Layout.Cage.X + 1.5) * World.TS, y = (c.Y + c.Layout.Cage.Y + 1) * World.TS - 9;
            if (NotSeen(x, y, 60) || session.World.GetTile(TileLayer.Object, c.X + c.Layout.Cage.X, c.Y + c.Layout.Cage.Y) != Tiles.CampCage) continue;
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
}
