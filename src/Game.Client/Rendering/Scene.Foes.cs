// The enemies of the wide world as a frame shows them (decision 0256; Scene.cs is the hub; the pictures are FoePictures.cs's): what is common to all of them, what they let fly, and what a shield does to a blow. Each sort has a file of its own that says which of its poses shows at a moment:
//
//   Scene.Foes.Bats.cs     small bats: in the air, darting, falling from under the roof
//   Scene.Foes.Bones.cs    the dead: walking, striking, falling apart, lying there, getting up, calling each other up
//   Scene.Foes.Odd.cs      the rest of the dead, the eye that flies, and the living pots
//   Scene.Foes.Plants.cs   the living plants, and the spores, pools and roots that come of them
//   Scene.Foes.Webs.cs     the spiders, their threads and webs
//   Scene.Foes.Sky.cs      the hare with antlers, and the small cloud and its rain
//   Scene.Foes.Goblins.cs  the goblins: in and out, laughing, mending each other, blowing their horn, going over on their backs
//
// All of it is read from the creature: how far it has come, how long it has been in its state. Nothing is kept here that decides anything.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba HexLight = new(88, 212, 196), GreenLight = new(92, 218, 132);
    static readonly Rgba[] CoalBits = [Rgba.Hex("#5a3430"), Rgba.Hex("#7a4a40"), Rgba.Hex("#40282a")];
    static readonly Rgba[] GreenMotes = [Rgba.Hex("#b4f8bc"), Rgba.Hex("#5cda84"), Rgba.Hex("#28ac64")];
    static readonly Rgba[] HexMotes = [Rgba.Hex("#a0f0de"), Rgba.Hex("#58d4c4"), Rgba.Hex("#26a8a2")], ShieldSparks = [Rgba.Hex("#fff6d8"), Rgba.Hex("#ffd46a"), Rgba.Hex("#c8ccd8")], BoneChips = [Rgba.Hex("#f9f1dc"), Rgba.Hex("#d0bfa4"), Rgba.Hex("#a8968a")];

    void AttachFoes(GameSession session)
    {
        AttachGoblins(session);
        AttachReaping(session);
        AttachOdd(session);
        AttachPlants(session);
        AttachSky(session);
        AttachSmall(session);
        session.Fighting.Warded += mob =>
        {
            // Sparks off its shield, on the side it is held.
            (double dx, double dy) = mob.Heading switch { Heading.East => (12.0, 0.0), Heading.West => (-12.0, 0.0), Heading.South => (-8.0, 2.0), _ => (8.0, -2.0) };
            Temple.Dust.Burst(mob.Body.X + dx, mob.Body.Y + mob.Body.HalfH - 6 + dy, 13, 96, 80, 0.30, ShieldSparks, 2, 2, shines: true);
            flares.Add(new Flare(mob.Body.X + dx, mob.Body.Y + dy, session.Clock, 0.14, 2.6, ShieldSparks[1]));
            if (clangs.Count > 6) clangs.RemoveAt(0);
            clangs.Add((mob.Body.X + dx, mob.Body.Y + mob.Body.HalfH - 8 + dy, session.Clock));
        };
        session.Flight.Met += (shot, met) =>
        {
            ColdMeets(shot);
            if (shot.Kind.Name is "hex" or "own-hex" or "goblin-fire") Temple.Dust.Burst(shot.X, shot.Y - 6, 12, 60, 50, 0.4, shot.Kind.Name == "goblin-fire" ? GreenMotes : HexMotes, 2, 2, shines: true);
            else if (shot.Kind.Name is "rib" or "bone-arrow" && met == null) Temple.Dust.Burst(shot.X, shot.Y - 5, 5, 40, 46, 0.4, BoneChips, 1, 1);
        };
    }

    // Where a shield has just stopped something, and when.
    readonly List<(double X, double Y, double At)> clangs = [];

    // A star on it for a moment: four short rays, that are gone from the inside out.
    void AddClangs(double clock)
    {
        for (int i = clangs.Count - 1; i >= 0; i--)
        {
            (double x, double y, double at) = clangs[i];
            double u = (clock - at) / 0.13;
            if (u is < 0 or >= 1)
            {
                clangs.RemoveAt(i);
                continue;
            }
            int from = (int)(u * 5), to = 3 + (int)(u * 5);
            (x, y) = (Math.Round(x), Math.Round(y));
            if (from == 0) Temple.Lights.Add(new TempleView.Point(x - 1, y - 1, Rgba.White, 1, 3));
            for (int k = Math.Max(1, from); k <= to; k++)
            {
                Rgba tone = ShieldSparks[k > to - 1 ? 1 : 0];
                Temple.Lights.Add(new TempleView.Point(x + k, y, tone));
                Temple.Lights.Add(new TempleView.Point(x - k, y, tone));
                Temple.Lights.Add(new TempleView.Point(x, y + k, tone));
                Temple.Lights.Add(new TempleView.Point(x, y - k, tone));
            }
        }
    }

    // True if one of these has been drawn.
    bool AddFoe(Mob mob, GameSession session, double between)
    {
        ushort kind = mob.Kind.Id;
        if (Creatures.IsBat(kind)) AddBat(mob, session, between);
        else if (Creatures.IsBones(kind)) AddBones(mob, session, between);
        else if (Creatures.IsGoblin(kind)) AddGoblin(mob, session, between);
        else if (Creatures.IsOfTheGraves(kind) || Creatures.IsPot(kind)) AddOdd(mob, session, between);
        else if (Creatures.IsPlant(kind)) AddPlant(mob, session, between);
        else if (Creatures.IsWraith(kind)) AddWraith(mob, session, between);
        else if (Creatures.IsGhost(kind)) AddGhost(mob, session, between);
        else if (Creatures.IsGargoyle(kind)) AddGargoyle(mob, session, between);
        else if (Creatures.IsSpider(kind)) AddSpider(mob, session, between);
        else if (kind == Creatures.Wolpertinger) AddHare(mob, session, between);
        else if (kind == Creatures.Drizzle) AddCloudlet(mob, session, between);
        else if (Creatures.IsSmall(kind)) AddSmall(mob, session, between);
        else return false;
        return true;
    }

    /// <summary>How far the dead go with a whole walk of theirs, both feet, in art pixels.</summary>
    public const double FoeWay = 22;

    // How far each of them has gone, by its number, and where it was then.
    readonly Dictionary<int, (double X, double Y, double Gone)> foesWent = [];

    // Where in its walk one is whose steps, all of them, take it so far, in art pixels, from 0 to 1: by how far it has gone over the ground, whichever way it looks, so that its feet stay where they are set down; backwards if it goes backwards.
    double WalkedOf(Mob mob, double x, double y, double way)
    {
        if (foesWent.Count > 96) foesWent.Clear();
        (double X, double Y, double Gone) was = foesWent.TryGetValue(mob.Id, out var had) ? had : (x, y, mob.Id * 0.37 * way);
        (double lx, double ly) = mob.LooksAlong;
        double dx = x - was.X, dy = y - was.Y, far = Math.Sqrt(dx * dx + dy * dy), ahead = dx * lx + dy * ly;
        // (Put somewhere else it has not walked there.)
        if (far < 24) was.Gone += ahead < -0.55 * far ? -far : far;
        foesWent[mob.Id] = (x, y, was.Gone);
        double along = was.Gone / way;
        return along - Math.Floor(along);
    }

    FoePose FoeStep(Mob mob, double x, double y, double way) => FoePose.Walk0 + Math.Min(FoePictures.Steps - 1, (int)(WalkedOf(mob, x, y, way) * FoePictures.Steps));

    static bool Goes(Mob mob) => (mob.Body.X - mob.PreviousX) * (mob.Body.X - mob.PreviousX) + (mob.Body.Y - mob.PreviousY) * (mob.Body.Y - mob.PreviousY) > 0.0004;

    // What they let fly, and the player with what is theirs: a rib or an arrow of bone, turned as it flies; and a hexer's light with its trail.
    bool AddFoeShot(GameSession session, Shot shot, double between)
    {
        double x = Num.Lerp(shot.PreviousX, shot.X, between), y = Num.Lerp(shot.PreviousY, shot.Y, between), clock = session.Clock + (between - 1) * GameSession.Tick;
        if (AddHauntShot(shot, x, y, clock) || AddOddShot(shot, x, y) || AddPlantShot(session, shot, x, y, clock, between) || AddWebShot(session, shot, x, y, clock, between) || AddColdShot(session, shot, x, y, between)) return true;
        switch (shot.Kind.Name)
        {
            case "rib" or "bone-arrow":
                (int way, double turn) = Tilt(shot.DirX, shot.DirY);
                PixelCanvas bone = art.Arrow(way, ToolArt.OfBone);
                (double asideX, double asideUp) = shot.Owner == session.Player ? FromTheBow(session.Player, shot, between) : (0, 0);
                Movers.Add(new Mover { Picture = bone, OriginX = bone.Width / 2, OriginY = bone.Height / 2, X = x + asideX, Y = y, H = ArrowHigh + asideUp, Turn = turn, Order = 5, Id = shot.Id, ShadowWidth = 4 });
                return true;
            case "rook-feathers": AddFeatherShot(shot, x, y); return true;
            case "hot-coal":
                Picture coal = art.Coal((int)Math.Floor(clock * 14 + shot.Id));
                double high = shot.HighAt((between - 1) * GameSession.Tick) + 5;
                Movers.Add(new Mover { Picture = coal.Colour, Glow = coal.Glow, OriginX = coal.OriginX, OriginY = coal.OriginY, X = x, Y = y, H = high, Order = 5, Id = shot.Id, ShadowWidth = 5 });
                Lights.Add(new MovingLight { X = x, Y = y, Reach = 2.0, Colour = BatEmber, Strength = 0.7 });
                if (fishChance.Below(3) == 0) Temple.Dust.Add(new Dust.Speck { X = x + fishChance.Between(-2.0, 2.0), Y = y, H = high, VX = 0, VY = 0, VH = 8, Lasts = 0.4, Colour = BatSparks[fishChance.Below(3)], Size = 1, Weight = 60, Shines = true });
                return true;
            case "hex" or "own-hex" or "goblin-fire":
                // (It leaves the end of the staff, not the middle of whoever holds it.)
                if ((shot.Kind.Life - shot.Life + (between - 1) * GameSession.Tick) * shot.Kind.Speed * World.TS < 13) return true;
                bool green = shot.Kind.Name == "goblin-fire";
                Rgba[] motes = green ? GreenMotes : HexMotes;
                Picture light = art.Hex((int)Math.Floor(clock * 11 + shot.Id), green);
                Movers.Add(new Mover { Picture = light.Colour, Glow = light.Glow, OriginX = light.OriginX, OriginY = light.OriginY, X = x, Y = y, H = 9 + Math.Sin(clock * 9 + shot.Id), Order = 5, Id = shot.Id, ShadowWidth = 6 });
                Lights.Add(new MovingLight { X = x, Y = y, Reach = 2.4, Colour = green ? GreenLight : HexLight, Strength = 0.75 });
                // Three wisps after it, each smaller and paler.
                for (int k = 1; k <= 4; k++)
                {
                    double back = 3.2 * k, sway = 1.3 * Math.Sin(clock * 15 - k * 1.1 + shot.Id);
                    Temple.Lights.Add(new TempleView.Point(Math.Round(x - shot.DirX * back - shot.DirY * sway), Math.Round(y - 9 - shot.DirY * back + shot.DirX * sway), motes[Math.Min(2, k / 2)], 0.85 - 0.17 * k, k < 3 ? 2 : 1));
                }
                return true;
        }
        return false;
    }
}
