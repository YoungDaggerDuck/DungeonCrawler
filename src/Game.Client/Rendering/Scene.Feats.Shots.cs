// What flies from the swords there is only one of, and what their blades let fall as they are swung (decision 0238; Scene.Feats.cs is the hub): feathers with ink after them, lumps of jelly that hop, a cut of light, splinters, a wave of the sea, a bee; and embers, stardust, drops and petals off the end of the blade.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba[] InkDrops = [Rgba.Hex("#a59ae2"), Rgba.Hex("#7469bd"), Rgba.Hex("#544c94"), Rgba.Hex("#403973")], JellyDrops = [Rgba.Hex("#daf996"), Rgba.Hex("#a6e462"), Rgba.Hex("#79c84e"), Rgba.Hex("#4fa44c")], LampDust = [Rgba.Hex("#fffef4"), Rgba.Hex("#fff3b4"), Rgba.Hex("#ffdc68")],
        StoneBits = [Rgba.Hex("#82be46"), Rgba.Hex("#528a36"), Rgba.Hex("#9a95ab")], BeeTrail = [Rgba.Hex("#ffe876"), Rgba.Hex("#fabe38")];
    static readonly Rgba[] GeodeDust = [Rgba.Hex("#ffffff"), Rgba.Hex("#f8e0ff"), Rgba.Hex("#dea8fa"), Rgba.Hex("#fa92ce"), Rgba.Hex("#9ae8f8")];
    static readonly Rgba InkLight = new(150, 130, 255), BlobLight = new(150, 230, 120), GeodePink = new(236, 170, 255);

    // How many of the ember's coals are alight, over whoever has it: a row of five, small.
    void AddCoals(int many, double clock)
    {
        for (int k = 0; k < 5; k++)
        {
            double x = PlayerX - 10 + k * 5, y = PlayerY - 27 - (k == 2 ? 2 : k is 1 or 3 ? 1 : 0);
            bool alight = k < many;
            Rgba tone = !alight ? new Rgba(74, 58, 70) : FireDust[many == 5 ? (int)(clock * 12 + k) % 3 : 2];
            Temple.Lights.Add(new TempleView.Point(x, y, tone, alight ? 1 : 0.8, 2));
            if (alight) Temple.Lights.Add(new TempleView.Point(x, y, FireDust[1], 0.8, 1));
        }
        if (many == 5) Lights.Add(new MovingLight { X = PlayerX, Y = PlayerY, Reach = 3.4, Colour = EmberLight_, Strength = 0.5 + 0.12 * Math.Sin(clock * 11) });
    }

    // Whoever is stung: honey drips from them, more the more stings there are.
    void AddStung(GameSession session, double clock)
    {
        for (int k = 0; k < session.Mobs.All.Count; k++)
        {
            Mob mob = session.Mobs.All[k];
            if (mob.StungFor <= 0 || OffScreen(mob.Body.X, mob.Body.Y) || fishChance.Below(14) >= mob.Stings) continue;
            Temple.Dust.Add(new Dust.Speck { X = mob.Body.X + fishChance.Between(-6.0, 6.0), Y = mob.Body.Y + 4, H = fishChance.Between(5.0, 14.0), VH = 6, Lasts = 0.6, Colour = HoneyDrops[fishChance.Below(HoneyDrops.Length)], Size = 1 + fishChance.Below(2), Weight = 150 });
        }
    }

    // ---- what flies ----

    bool AddBladeShot(GameSession session, Shot shot, double between)
    {
        if (!shot.Kind.OfABlade) return false;
        double x = Num.Lerp(shot.PreviousX, shot.X, between), y = Num.Lerp(shot.PreviousY, shot.Y, between), age = shot.Kind.Life - shot.Life + (between - 1) * GameSession.Tick, clock = session.Clock + (between - 1) * GameSession.Tick;
        int way = ((int)Math.Round(Math.Atan2(shot.DirY, shot.DirX) * ToolArt.Ways / Math.Tau) + ToolArt.Ways) & (ToolArt.Ways - 1);
        switch (shot.Kind.Name)
        {
            case "quill":
                Shown(art.Relics.Feather(way), x, y, 9 + 2 * Math.Sin(clock * 13 + shot.Id), 5);
                Lights.Add(new MovingLight { X = x, Y = y, Reach = 1.7, Colour = InkLight, Strength = 0.5 });
                if (fishChance.Below(3) == 0) Trails(x - shot.DirX * 6, y - shot.DirY * 5, 9, InkDrops, 0.3, shines: true);
                break;
            case "splinter":
                PixelCanvas splinter = art.Relics.Splinter(shot.Id & 1, way);
                Movers.Add(new Mover { Picture = splinter, Glow = splinter, OriginX = splinter.Width / 2, OriginY = splinter.Height / 2, X = x, Y = y + 4, H = 9, Order = 5, Id = shot.Id });
                if ((shot.Id & 1) == 0) Lights.Add(new MovingLight { X = x, Y = y, Reach = 1.6, Colour = GeodePink, Strength = 0.5 });
                if (fishChance.Below(4) == 0) Trails(x, y, 6, GeodeDust, 0.22, shines: true);
                break;
            case "lamp-arc":
                PixelCanvas arc = art.Relics.Arc(((int)Math.Round(Math.Atan2(shot.DirY, shot.DirX) * RelicPictures.ArcWays / Math.Tau) + RelicPictures.ArcWays) % RelicPictures.ArcWays, Math.Clamp((int)(age / shot.Kind.Life * RelicPictures.ArcMoments), 0, RelicPictures.ArcMoments - 1));
                Movers.Add(new Mover { Picture = arc, Glow = arc, OriginX = arc.Width / 2, OriginY = arc.Height / 2, X = x, Y = y + 14, H = 20, Order = 5, Id = shot.Id });
                Lights.Add(new MovingLight { X = x, Y = y, Reach = 3.4, Colour = WardenLight, Strength = 0.7 });
                if (fishChance.Below(3) == 0) Trails(x + fishChance.Between(-9.0, 9.0) * shot.DirY, y - fishChance.Between(-9.0, 9.0) * shot.DirX, 8, LampDust, 0.3, shines: true);
                break;
            case "tide":
                PixelCanvas wave = art.Relics.Wave(way, age < 0.07 ? 0 : shot.Life < 0.10 ? 4 : 1 + (int)(age * 13) % 3);
                Movers.Add(new Mover { Picture = wave, OriginX = RelicPictures.WaveX, OriginY = RelicPictures.WaveY, X = x, Y = y + 6, Order = 5, Id = shot.Id });
                Lights.Add(new MovingLight { X = x, Y = y, Reach = 3.2, Colour = OldWhaleLight, Strength = 0.5 });
                if (fishChance.Below(3) == 0) Temple.Dust.Burst(x + shot.DirX * 6 + fishChance.Between(-12.0, 12.0) * shot.DirY, y + shot.DirY * 6 - fishChance.Between(-12.0, 12.0) * shot.DirX, 2, 34, 70, 0.4, SeaDust, 1, 2, shines: true);
                break;
            case "blade-bee":
                Movers.Add(new Mover { Picture = art.Relics.Bee(shot.DirX >= 0, (int)(clock * 24)), OriginX = 2, OriginY = 3, X = x, Y = y + 5, H = 12 + 3 * Math.Sin(clock * 9 + shot.Id), Order = 5, Id = shot.Id, ShadowWidth = 4 });
                if (fishChance.Below(3) == 0) Trails(x - shot.DirX * 3, y - shot.DirY * 3, 12, BeeTrail, 0.25, shines: true);
                break;
            case "jelly-blob":
                double u = shot.LeapLasts <= 0 ? 0 : (shot.LeapFor + (between - 1) * GameSession.Tick) / shot.LeapLasts;
                Picture blob = art.Relics.Jellies[u < 0.14 || u > 0.90 ? 2 : u is < 0.40 or > 0.66 ? 1 : 0];
                Movers.Add(new Mover { Picture = blob.Colour, OriginX = blob.Colour.Width / 2, OriginY = blob.Colour.Height, X = x, Y = y + 4, H = shot.HighAt((between - 1) * GameSession.Tick), Order = 5, Id = shot.Id, ShadowWidth = 8 });
                Lights.Add(new MovingLight { X = x, Y = y, Reach = 1.5, Colour = BlobLight, Strength = 0.35 });
                if (fishChance.Below(8) == 0) Trails(x, y, 5, JellyDrops, 0.4, shines: false);
                break;
        }
        return true;

        void Shown(PixelCanvas picture, double atX, double atY, double h, int shadow) => Movers.Add(new Mover { Picture = picture, OriginX = picture.Width / 2, OriginY = picture.Height / 2, X = atX, Y = atY + 4, H = h, Order = 5, Id = shot.Id, ShadowWidth = shadow });
        void Trails(double atX, double atY, double h, Rgba[] tones, double lasts, bool shines) => Temple.Dust.Add(new Dust.Speck
        {
            X = atX + fishChance.Between(-1.5, 1.5), Y = atY + fishChance.Between(-1.5, 1.5) + 4, H = h, VX = -shot.DirX * 8, VY = -shot.DirY * 7, VH = fishChance.Between(-6.0, 6.0), Lasts = lasts * fishChance.Between(0.7, 1.2), Colour = tones[fishChance.Below(tones.Length)], Size = 1 + (fishChance.Below(3) == 0 ? 1 : 0), Shines = shines,
        });
    }

    // What flew has hit somebody, or is at its end.
    void BladeShotEnds(ShotKind kind, double x, double y, double dx, double dy, bool hit, double now)
    {
        Dust dust = Temple.Dust;
        switch (kind.Name)
        {
            case "quill": dust.Burst(x, y - 5, hit ? 4 : 2, 40, 46, 0.35, InkDrops, 1, 2); break;
            case "splinter": dust.Burst(x, y - 6, 2, 40, 40, 0.3, GeodeDust, 1, 1, shines: true); break;
            case "lamp-arc":
                dust.Burst(x, y - 6, hit ? 2 : 5, 46, 40, 0.3, LampDust, 1, 2, shines: true);
                break;
            case "tide": dust.Burst(x, y, hit ? 3 : 8, 46, 80, 0.45, SeaDust, 1, 3, shines: true); break;
            case "blade-bee": if (!hit) dust.Burst(x, y - 10, 4, 20, 20, 0.4, BeeTrail, 1, 1, shines: true); break;
        }
    }

    // A lump of jelly comes down: it spatters, and leaves a little of itself where it was.
    void BladeCameDown(GameSession session, in Splash splash)
    {
        Temple.Dust.Burst(splash.X, splash.Y, splash.Last ? 5 : 3, 34, 46, 0.35, JellyDrops, 1, 2);
        wetSpots.Add((splash.X, splash.Y, session.Clock, 1));
    }

    // What it leaves: a flat patch that draws together and is gone.
    void AddSplat(double x, double y, double u)
    {
        double half = 7 * (1 - u * u);
        for (int j = -3; j <= 3; j++)
        {
            int wide = (int)Math.Round(half * Math.Sqrt(Math.Max(0, 1 - j * j / 10.5)));
            for (int i = -wide; i <= wide; i++) Temple.OnFloor.Add(new TempleView.Point(Math.Round(x) + i, Math.Round(y) + j + 2, JellyDrops[j < -1 ? 0 : j < 2 ? 1 : 2], 0.62 * (1 - u), 1));
        }
    }
}
