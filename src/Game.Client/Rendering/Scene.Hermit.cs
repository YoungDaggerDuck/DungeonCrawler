// The hermit as a frame shows him (decision 0215; Scene.cs is the hub; Game.Sim's Hermit says where he is and what he does): walking with his jar of light, at his kettle, on his knees among the mushrooms, asleep by the stove; what he says; and the kettle, which steams, bubbles, and lights whoever stands
// at it in the colour of what is in it.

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
    static readonly Rgba HermitJar = new(150, 236, 226);

    // What is in the kettle as light, by how it looks (Brews): the water's, and each drink's, and of what tastes of boots.
    static readonly Rgba[] BrewLights =
    [
        Rgba.Hex("#7ab0ac"), Rgba.Hex("#ff7a70"), Rgba.Hex("#74ffe0"), Rgba.Hex("#86a8ff"), Rgba.Hex("#b8b2b4"), Rgba.Hex("#f0b84c"), Rgba.Hex("#ff8a34"), Rgba.Hex("#a6ec6a"), Rgba.Hex("#e896f4"), Rgba.Hex("#ffe070"), Rgba.Hex("#c8b45c"), Rgba.Hex("#9a7850"),
    ];

    static readonly Rgba[] SproutDust = [Rgba.Hex("#f4e8d0"), Rgba.Hex("#e09a78"), Rgba.Hex("#c2c08a")];

    const double HermitVoice = 0.86;
    readonly Speech hermitSays = new();
    double hermitClock = double.NaN, brewed = -99, kettleSteams;
    int brewLook;

    void AttachHermit(GameSession session)
    {
        session.Hermit.Says += words => hermitSays.Say(words, session.Clock);
        session.Hermit.Sprouts += (x, y) => Temple.Dust.Burst(x, y - 3, 6, 26, 30, 0.4, SproutDust, 1, 3);
        session.Hermit.Told += (moment, x, y, number) =>
        {
            double now = session.Clock;
            Dust dust = Temple.Dust;
            Rgba[] of = [BrewLights[Math.Clamp(number, 0, BrewLights.Length - 1)], Rgba.Lerp(BrewLights[Math.Clamp(number, 0, BrewLights.Length - 1)], Rgba.White, 128)];
            switch (moment)
            {
                case HermitMoment.Plops:
                    dust.Burst(x, y - 24, 9, 34, 60, 0.45, of, 1, 5, shines: true);
                    bursts.Add((x, y - 22, now, 3.4, 0.5, of[0]));
                    break;
                case HermitMoment.Boils: brewed = now; break;
                case HermitMoment.Done:
                    dust.Burst(x, y - 25, 22, 46, 80, 0.8, of, 2, 6, shines: true);
                    bursts.Add((x, y - 22, now, 6, 0.9, of[0]));
                    break;
                case HermitMoment.Drunk:
                    for (int k = 0; k < 16; k++) Sparkle(PlayerX, PlayerY - 12, 12, 18, of, 1.1);
                    bursts.Add((PlayerX, PlayerY - 10, now, 5, 0.8, of[0]));
                    break;
                case HermitMoment.Marks:
                    for (int k = 0; k < 8; k++) Sparkle(x, y - 26, 10, 8, CoinLights, 0.8);
                    break;
            }
        };
    }

    void AddHermit(GameSession session, double between)
    {
        double clock = session.Clock + (between - 1) * GameSession.Tick, passed = double.IsNaN(hermitClock) ? 0 : Math.Clamp(clock - hermitClock, 0, 0.1);
        hermitClock = clock;
        if (session.Hermit.State is not { } st || FarOff((st.X + HermitPlan.Wide / 2.0) * World.TS, (st.Y + HermitPlan.High / 2.0) * World.TS)) return;
        AddKettle(session, st, clock, passed);
        Walker w = st.Self;
        double x = Num.Lerp(w.PreviousX, w.X, between), y = Num.Lerp(w.PreviousY, w.Y, between);
        WildFolkPictures own = art.Wild(WildFolk.Hermit);
        bool says = AddSpeech(hermitSays, x, y, own.Top, HermitVoice, clock, passed), shut = clock % 4.1 < 0.12;
        HermitAct? act = st.Tells > 0 ? null : st.Act;
        WildPose pose = st.Tells > 0 ? hermitSays.Stands(clock) && clock - hermitSays.Since < 0.8 ? WildPose.Talks : says ? WildPose.Shut : WildPose.Stand
            : act switch
            {
                null => WildFolkPictures.StepAt(w.Walked, 18),
                HermitAct.Stirs => WildPose.Blow0 + (int)(clock * 2.4 % 4),
                HermitAct.Weeds => clock % 2.6 < 1.1 ? WildPose.Ready : WildPose.Sits,
                HermitAct.Sleeps => clock % 3.4 < 1.6 ? WildPose.Down : WildPose.Down1,
                HermitAct.Writes => clock % 1.7 < 0.4 ? WildPose.Ready : WildPose.Stand,
                _ => shut ? WildPose.Shut : WildPose.Stand,
            };
        FolkPictures.Look look = own.Of(w.Way, pose);
        Movers.Add(new Mover { Picture = look.Colour, OriginX = look.OriginX, OriginY = look.OriginY, X = x, Y = y, Order = 3, Id = 7_400_000, ShadowWidth = Math.Min(22, own.Wide - 2) });
        // His jar, which lights him wherever he goes.
        double side = w.Way switch { SpotWay.East => 7, SpotWay.West => -7, _ => 6 };
        if (act != HermitAct.Sleeps) Lights.Add(new MovingLight { X = x + side, Y = y - 4, Reach = 4.2, Colour = HermitJar, Strength = 0.7 + 0.04 * Math.Sin(clock * 2.1), HaloRadius = 9, HaloHeight = 6 });
    }

    // Steam and bubbles over the kettle: more of both while it boils, and in the colour of what is in it.
    void AddKettle(GameSession session, HermitState st, double clock, double passed)
    {
        double x = (st.X + HermitPlan.KettleAt.X + 0.5) * World.TS, y = (st.Y + HermitPlan.KettleAt.Y + 1) * World.TS, boils = st.Boils > 0 ? 1 - st.Boils / Brews.Takes : 0;
        brewLook = session.World.GetState(TileLayer.Object, st.X + HermitPlan.KettleAt.X, st.Y + HermitPlan.KettleAt.Y);
        Rgba tone = BrewLights[Math.Clamp(brewLook, 0, BrewLights.Length - 1)];
        if (brewLook > 0 || boils > 0)
            Lights.Add(new MovingLight { X = x, Y = y - 22, Reach = 3.6 + 2.4 * boils, Colour = tone, Strength = 0.55 + 0.35 * boils + 0.06 * Math.Sin(clock * 6.1), HaloRadius = 14, HaloHeight = 20 });
        kettleSteams += passed * (boils > 0 ? 16 : brewLook > 0 ? 3.4 : 1.6);
        for (; kettleSteams >= 1; kettleSteams--)
        {
            double at = Hash.Bits((int)(clock * 60), 7, 0x5E4) % 13 - 6.0;
            if (boils > 0 || brewLook > 0 && Hash.Bits((int)(clock * 60), 9, 0x5E5) % 3 == 0) Temple.Dust.Burst(x + at, y - 22, 1, 6, 26 + 30 * boils, 0.5, [tone, Rgba.Lerp(tone, Rgba.White, 154)], 1, 4, shines: true);
        }
        SteamAt(x, y - 25, boils > 0 ? 34 : 24, 91, boils > 0 ? 9 : 4, 10, boils > 0 ? 0.62 : 0.34, boils > 0 ? 0.5 : 0.3, clock);
        // Boiling, it goes through its colours before it settles on one.
        if (boils > 0) Temple.Lights.Add(new TempleView.Point(Math.Round(x + 5 * Math.Sin(clock * 9)), Math.Round(y - 23 + 2 * Math.Cos(clock * 9)), BrewLights[1 + (int)(clock * 9) % 9], 1, 2, true));
    }
}
