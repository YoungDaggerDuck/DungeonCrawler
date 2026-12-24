// What is in the air of the Blushgrove (Scene.Grove.cs is the hub): petals that somebody stirred or that come down off the old cherry, steam and smoke, the sun that falls through by day, dust in it, sparks over the hearth, fireflies once it is dark, and what goes up round the old cherry when
// it is awake. All of it comes from the clock and the place, and only what is near is made.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    // A chance of a thing's own, from 0 to 1.
    static double Own(int k, int j, int salt) => Hash.Hash2(k, j, 0x6E00 + salt);

    static readonly Rgba[] PetalLights = [new(255, 190, 214), new(255, 214, 224), new(255, 232, 206)];
    static readonly (int X, int Y, int Wide)[] Shafts = [(512, 456, 40), (642, 526, 44), (392, 406, 34), (792, 356, 36), (962, 316, 42), (572, 666, 40), (192, 496, 34), (892, 626, 36), (442, 186, 30), (992, 206, 38), (82, 356, 30)];

    void AddAir(GameSession session, GroveState st)
    {
        GroveArt own = GroveOf;
        TempleView view = Temple;
        double t = groveNow, dusk = groveDusk;
        PetalCover petals = grove.Petals!;

        // Petals under the feet of whoever walks.
        Player player = session.Player;
        petals.Land(t);
        if (player.Alive && !session.Blushgrove.Holds) petals.Walk(t, PlayerX, PlayerY + player.Body.HalfH - 1, player.Body.VX, player.Body.VY);
        foreach (ref readonly PetalCover.Flight f in petals.Aloft.AsSpan())
        {
            if (!f.Flies) continue;
            (double x, double y, double h, int turn) = PetalCover.At(f, t);
            Movers.Add(new Mover { Picture = own.Flakes[f.Tone, turn], X = x, Y = y, H = h, Depth = y + 0.5, Order = 1 });
            view.OnFloor.Add(new TempleView.Point(x, y, Rgba.Black, 0.18, 1));
        }
        // And off the crown of the old cherry, one after the other, a little sideways with the wind.
        (int treeX, int treeY) = GrovePlaces.Tree;
        if (Math.Abs(groveX - treeX) < 460 && Math.Abs(groveY - treeY) < 420)
            for (int k = 0; k < 18; k++)
            {
                double fromX = treeX + 100 * (Own(k, 1, 9) * 2 - 1), fromY = treeY + 10 + 22 * Own(k, 2, 9), z = 56 + 34 * Own(k, 3, 9), takes = z / (9 + 4 * Own(k, 4, 9)), waits = 3 + 5 * Own(k, 5, 9), u = (t + 40 * Own(k, 6, 9)) % (takes + waits) / takes;
                if (u >= 1) continue;
                double x = fromX + (10 + 22 * Own(k, 7, 9)) * u + 4 * Math.Sin(u * 11 + k) * Math.Sqrt(Math.Sin(Math.PI * u)), y = fromY + (3 + 9 * Own(k, 8, 9)) * u;
                Movers.Add(new Mover { Picture = own.Flakes[1 + k % 4, (int)(u * 26 + k) % 4], X = groveLeft + x, Y = groveTop + y, H = z * (1 - u), Depth = groveTop + y + 0.5, Order = 1, Id = k });
                if (u > 0.5) view.OnFloor.Add(new TempleView.Point(groveLeft + x, groveTop + y, Rgba.Black, 0.18, 1));
            }
        // Those that lie on the brook and go with it, and slowly over the pond.
        for (int k = 0; k < 40; k++)
        {
            double a = Own(k, 1, 77), b = Own(k, 2, 77), x, y;
            if (k < 14)
            {
                y = 48 + (b * 330 + t * (13 + 6 * a)) % 330;
                x = BrookAt(y) + (a - 0.5) * 22 + 2 * Math.Sin(t + k);
            }
            else (x, y) = (742 + (a * 350 + t * (1.2 + 1.2 * Own(k, 3, 77))) % 350, 376 + b * 164 + 2 * Math.Sin(t * 0.4 + k));
            if (Math.Abs(x - groveX) > 330 || Math.Abs(y - groveY) > 230 || !WetAt(x, y) || !WetAt(x + 1, y + 1)) continue;
            Rgba c = PetalCover.Tones[1 + k % 4];
            view.OnFloor.Add(new TempleView.Point(groveLeft + x, groveTop + y, c));
            view.OnFloor.Add(new TempleView.Point(groveLeft + x + 1, groveTop + y, c));
            view.OnFloor.Add(new TempleView.Point(groveLeft + x + k % 2, groveTop + y + 1, c));
        }

        // Steam off the spring and the pots, smoke out of the pipe of the stove, the mist over the foot of the fall.
        (int sx, int sy) = GrovePlaces.Spring;
        (int hx, int hy) = GrovePlaces.House;
        (int px, int py) = GrovePlaces.Table;
        Steam(sx + 10, sy + 8, 46, 5, 24, 170, 0.13, 0.15);
        Steam(px + 18, py - 44, 16, 6, 4, 3, 0.26, 0.26);
        Steam(hx + 187, hy + 102, 20, 7, 6, 3, 0.22, 0.30);
        Steam(hx + 47, hy - 22, 44, 8, 9, 3, 0.12, 0.34);
        Steam(hx + 40, hy + 6, 16, 9, 4, 5, 0.24, 0.24);
        Steam(hx + 178, hy + 46, 12, 10, 3, 2, 0.30, 0.24);
        (int fx, int fy) = GrovePlaces.Source;
        if (Math.Abs(fx - groveX) < 330 && Math.Abs(fy - groveY) < 260)
            for (int k = 0; k < own.Mist.Length; k++) view.Soft.Add(new TempleView.Laid(own.Mist[k].Colour, groveLeft + fx - own.Mist[k].OriginX + own.Mist[k].Width / 2 + Math.Round(1.5 * Math.Sin(t * 1.1 + k)), groveTop + fy - own.Mist[k].OriginY + own.Mist[k].Height / 2, 0.14));

        // The sun, in broad soft shafts from the upper left; and in his house, what of it falls onto the boards, with dust in it.
        if (dusk < 0.9)
            foreach ((int x, int y, int wide) in Shafts)
            {
                if (Math.Abs(x - groveX) > 380 || Math.Abs(y - 100 - groveY) > 330) continue;
                PixelCanvas ray = art.Ray(220, wide, SunRay);
                view.InAir.Add(new TempleView.Laid(ray, groveLeft + x - ray.Width / 2 + wide / 2, groveTop + y - ray.Height / 2, (0.62 + 0.14 * Math.Sin(t * 0.23 + x)) * (1 - dusk / 0.9)));
            }
        if (Math.Abs(hx + 200 - groveX) < 420 && Math.Abs(hy + 60 - groveY) < 330)
        {
            for (int k = 0; k < 22 && dusk < 0.5; k++)
                view.Lights.Add(new TempleView.Point(groveLeft + hx + 186 + 44 * Own(k, 1, 61) + 5 * Math.Sin(t * 0.4 + k), groveTop + hy + 18 + (52 * Own(k, 2, 61) + 2.2 * t * (0.4 + Own(k, 3, 61))) % 52, new Rgba(255, 236, 190), 0.55 * Math.Max(0, Math.Sin(t * 0.9 + k * 2.1)) * (1 - 2 * dusk)));
            for (int k = 0; k < 12; k++)
            {
                double u = (t * 0.5 * (0.6 + 0.8 * Own(k, 1, 62)) + Own(k, 2, 62)) % 1;
                if (u < 0.85) view.Lights.Add(new TempleView.Point(groveLeft + hx + 176 + 16 * (Own(k, 3, 62) - 0.5) + 4 * Math.Sin(u * 7 + k), groveTop + hy + 118 - 34 * u, new Rgba(255, (byte)(170 - 70 * u), 70), 1 - u));
            }
        }

        if (dusk > 0.35) Fireflies(session.World, Smooth((dusk - 0.35) / 0.5));
        if (grove.Bloom > 0) Awakened(Smooth(grove.Bloom));
        if (st.WakesFor is >= 0 and < 12) Wakes(st);
    }

    // The old cherry as it wakes: light runs up its trunk; a wind goes out from its foot, and light with it; and then it lets fall of its blossom, a great deal, turning as it comes down.
    void Wakes(GroveState st)
    {
        GroveArt own = GroveOf;
        (int x, int y) = GrovePlaces.Tree;
        double w = st.WakesFor;
        // Whoever woke it looks up at all of it, and then the view comes back to them.
        double up = Smooth(w / 1.1) * (1 - Smooth((w - 3.2) / 1.0));
        Looks = (Math.Clamp(x - groveX, -90, 90) * up, Math.Clamp(y - 92 - groveY, -84, 84) * up);
        double broad = w / 1.7;
        if (broad < 1) Lamp(x, y + 8, 3 + 20 * broad, 0.95 * (1 - broad), PinkLight);
        for (int k = 0; k < 70; k++)
        {
            double v = (w - 0.017 * k) / 0.8;
            if (v is <= 0 or >= 1) continue;
            Spark(groveLeft + x + (26 * (Own(k, 1, 41) - 0.5) + 14 * v) * (1 - 0.5 * v), groveTop + y + 6 - 104 * v, PetalLights[k % 3], Math.Sin(Math.PI * v));
        }
        for (int k = 0; k < 64; k++)
        {
            double v = (w - 0.25 - 0.3 * Own(k, 1, 42)) / (1.2 + 0.5 * Own(k, 2, 42));
            if (v is <= 0 or >= 1) continue;
            double a = 6.2832 * (k + Own(k, 3, 42)) / 64, r = 22 + (120 + 60 * Own(k, 4, 42)) * (1 - (1 - v) * (1 - v)), px = x + r * Math.Cos(a), py = y + 6 + 0.66 * r * Math.Sin(a);
            PixelCanvas flake = own.Blooms[k % 2, (int)(v * 14 + k) % 4];
            Movers.Add(new Mover { Picture = flake, Glow = flake, Dims = 0.4, X = groveLeft + px, Y = groveTop + py, H = 2 + 12 * Math.Sin(Math.PI * v) * Own(k, 5, 42), Depth = groveTop + py + 0.5, Order = 1, Id = 300 + k });
        }
        for (int k = 0; k < 210; k++)
        {
            double from = 0.5 + 6.2 * Math.Pow(Own(k, 1, 43), 1.4), takes = 2.6 + 2.0 * Own(k, 2, 43), v = (w - from) / takes;
            if (v is <= 0 or >= 1) continue;
            double z = 66 + 92 * Own(k, 3, 43), px = x + 106 * (Own(k, 4, 43) * 2 - 1) * (1 - 0.35 * Math.Abs(z - 100) / 60) + 26 * v + 8 * Math.Sin(v * 8 + k), py = y - 30 + 96 * Own(k, 5, 43) + 3 * Math.Sin(v * 6 + 2 * k);
            int turn = (int)(v * 20 + k) % 4;
            PixelCanvas flake = k % 3 == 0 ? own.Flakes[1 + k % 4, turn] : own.Blooms[k & 1, turn];
            Movers.Add(new Mover { Picture = flake, Glow = flake, Dims = 0.3, X = groveLeft + px, Y = groveTop + py, H = z * (1 - v), Depth = groveTop + py + 0.5, Order = 1, Id = 400 + k });
        }
    }

    static readonly Rgba SunRay = new(255, 226, 158);

    // The middle of the brook, so far down, from its fall to the pond: read off the plan by eye.
    static double BrookAt(double y) => y < 100 ? 775 - 0.4 * (y - 48) : y < 210 ? 752 - 6 * Math.Sin((y - 100) / 35) : y < 260 ? 744 + 0.2 * (y - 210) : 754 + 0.55 * (y - 260);

    bool WetAt(double x, double y)
    {
        foreach (OpenWater water in Waters)
            if (water.Ready && water.Wet(groveLeft + x, groveTop + y)) return true;
        return false;
    }

    // Puffs that rise off a place, one after the other, grow, and are gone: so many, over so broad a place, so fast, and how thick.
    void Steam(double x, double y, double up, int salt, int many, double wide, double rises, double thick)
    {
        if (Math.Abs(x - groveX) > 330 + wide || Math.Abs(y - groveY) > 240 + up) return;
        GroveArt own = GroveOf;
        for (int k = 0; k < many; k++)
        {
            double u = (groveNow * rises + Own(k, 1, salt)) % 1, a = x + (Own(k, 2, salt) - 0.5) * wide + 5 * Math.Sin(u * 5 + k) * u, b = y - up * u, r = 2.5 + (4 + wide * 0.09) * u;
            int size = 0;
            while (size < GroveArt.PuffSizes.Length - 1 && GroveArt.PuffSizes[size] < r) size++;
            Temple.Soft.Add(new TempleView.Laid(own.Puffs[size, k % 3], groveLeft + a, groveTop + b, thick * Math.Pow(Math.Sin(Math.PI * u), 0.8) * (0.94 - 0.24 * groveDusk)));
        }
    }

    // One or two to every few tiles of the open ground, each wandering about its own place, on and off.
    void Fireflies(World world, double many)
    {
        const int cell = 96;
        int x0 = Num.FloorToInt((groveX - 300) / cell), x1 = Num.FloorToInt((groveX + 300) / cell), y0 = Num.FloorToInt((groveY - 200) / cell), y1 = Num.FloorToInt((groveY + 200) / cell);
        for (int j = y0; j <= y1; j++)
            for (int i = x0; i <= x1; i++)
                for (int n = 0; n < 2; n++)
                {
                    int k = i * 131 + j * 17 + n;
                    double own = Own(k, 1, 6), x = (i + Own(k, 2, 6)) * cell + 22 * Math.Sin(groveNow * 0.31 + 6.28 * own) + 7 * Math.Sin(groveNow * 0.9 + k), y = (j + Own(k, 3, 6)) * cell + 13 * Math.Sin(groveNow * 0.27 + k), on = Math.Sin(groveNow * (0.9 + 0.5 * own) + 6.28 * own);
                    (int tx, int ty) = (Num.FloorToInt((groveLeft + x) / World.TS), Num.FloorToInt((groveTop + y) / World.TS));
                    ushort ground = world.GetTile(TileLayer.Ground, tx, ty);
                    if (on < 0.1 || !Tiles.IsGroveGround(ground) || ground == Tiles.GroveRoom || world.IsWall(tx, ty)) continue;
                    double strength = Math.Min(1, (on - 0.1) * 1.8) * many;
                    Spark(groveLeft + x, groveTop + y - 9, new Rgba(250, 222, 120), strength);
                }
    }

    // A point of light with a little of it on its four sides.
    void Spark(double x, double y, Rgba tone, double strength)
    {
        List<TempleView.Point> lights = Temple.Lights;
        lights.Add(new TempleView.Point(x, y, tone, strength));
        lights.Add(new TempleView.Point(x - 1, y, tone, 0.24 * strength));
        lights.Add(new TempleView.Point(x + 1, y, tone, 0.24 * strength));
        lights.Add(new TempleView.Point(x, y - 1, tone, 0.24 * strength));
        lights.Add(new TempleView.Point(x, y + 1, tone, 0.24 * strength));
    }

    // The old cherry is awake: light goes up out of the ground, and petals of light with it, in long turns round the tree and up through its boughs.
    void Awakened(double much)
    {
        (int x, int y) = GrovePlaces.Tree;
        if (Math.Abs(x - groveX) > 480 || Math.Abs(y - groveY) > 460) return;
        much *= 0.45 + 0.55 * groveDusk;
        Glow(x, y - 88, 150, 0.42 * much * (0.85 + 0.15 * Math.Sin(groveNow * 1.3)), PinkLight);
        for (int k = 0; k < 110; k++)
        {
            double w = 0.6 + 0.7 * Own(k, 1, 31), u = (groveNow * 0.085 * w + Own(k, 2, 31)) % 1, a = 6.28 * Own(k, 3, 31) + u * 4.2, r = (150 - 70 * u) * (0.35 + 0.65 * Own(k, 4, 31)), f = much * Math.Pow(Math.Sin(Math.PI * u), 0.6);
            if (f < 0.1) continue;
            Spark(groveLeft + x + r * Math.Cos(a), groveTop + y + 34 + 0.42 * r * Math.Sin(a) - 250 * Math.Pow(u, 1.25), PetalLights[k % 3], f);
        }
    }
}
