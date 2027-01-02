// The petals of the Blushgrove that are not still (Scene.Grove.cs is the hub; those that lie are PetalCover's): the few that lift under somebody's feet; those that come down off the old cherry, one after the other; those the wind carries over the whole of it (the owner, 24 December 2026: "I would maybe
// like a few more blossom petals in the air!"); and those that go with the brook and lie on the pond. All but the first come from the clock and their place alone. One in the air has a height over the ground it will come down on, so it goes behind what stands nearer and before what stands farther off; the
// wind's never go through a gate, nor into the house, nor over the rock, nor past the place's own bounds.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    // One of the wind's to a square so many pixels across; most of the time it is in the air.
    const int Drifts = 46;

    void AddPetals(GameSession session)
    {
        GroveArt own = GroveOf;
        TempleView view = Temple;
        double t = placeNow;
        PetalCover petals = grove.Petals!;

        // Under the feet of whoever walks.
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

        // Off the crown of the old cherry, one after the other, a little sideways with the wind.
        (int treeX, int treeY) = GrovePlaces.Tree;
        if (!PlaceOffScreen(treeX, treeY, 160))
            for (int k = 0; k < 34; k++)
            {
                double fromX = treeX + 104 * (Own(k, 1, 9) * 2 - 1), fromY = treeY + 6 + 34 * Own(k, 2, 9), z = 56 + 34 * Own(k, 3, 9), takes = z / (9 + 4 * Own(k, 4, 9)), waits = 3 + 5 * Own(k, 5, 9), u = (t + 40 * Own(k, 6, 9)) % (takes + waits) / takes;
                if (u >= 1) continue;
                double x = fromX + (10 + 22 * Own(k, 7, 9)) * u + 4 * Math.Sin(u * 11 + k) * Math.Sqrt(Math.Sin(Math.PI * u)), y = fromY + (3 + 9 * Own(k, 8, 9)) * u;
                Aloft(k, placeLeft + x, placeTop + y, z * (1 - u), u * takes, takes, k);
            }

        Adrift(session.World);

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
            if (PlaceOffScreen(x, y) || !WetAt(x, y) || !WetAt(x + 1, y + 1)) continue;
            Rgba c = PetalCover.Tones[1 + k % 4];
            view.OnFloor.Add(new TempleView.Point(placeLeft + x, placeTop + y, c));
            view.OnFloor.Add(new TempleView.Point(placeLeft + x + 1, placeTop + y, c));
            view.OnFloor.Add(new TempleView.Point(placeLeft + x + k % 2, placeTop + y + 1, c));
        }
    }

    // One in the air: turning over as it comes down, a large petal two times in five, a small one as often, and else a fleck of one; small as it comes and as it goes, so that none is there or gone at a stroke; its shade on the ground once it is low.
    void Aloft(int k, double x, double y, double h, double since, double takes, int id)
    {
        GroveArt own = GroveOf;
        double which = Own(k, 9, 91);
        int turn = (int)(since * (2.2 + 1.6 * Own(k, 8, 91)) + k) & 3, size = Math.Min(which < 0.4 ? 2 : which < 0.8 ? 1 : 0, (int)(Math.Min(since, takes - since) / 0.22));
        PixelCanvas petal = size == 0 ? own.Flakes[1 + (k & 3), turn] : own.Blooms[2 * (size - 1) + (k & 1), turn];
        Movers.Add(new Mover { Picture = petal, X = x, Y = y, H = h, Depth = y + 0.5, Order = 1, Id = id });
        if (h < 24) Temple.OnFloor.Add(new TempleView.Point(x, y, Rgba.Black, 0.18, 1));
    }

    // Those the wind carries: each square has one, that comes in high, goes with the wind as it sinks, and is gone a while; the next comes in elsewhere.
    void Adrift(World world)
    {
        double t = placeNow, wind = Wind(t);
        for (int cy = (int)Math.Floor((placeY - seenY) / Drifts); cy <= (int)Math.Floor((placeY + seenY + 40) / Drifts); cy++)
            for (int cx = (int)Math.Floor((placeX - seenX - 140) / Drifts); cx <= (int)Math.Floor((placeX + seenX) / Drifts); cx++)
            {
                int square = cx + 131 * cy;
                double takes = 7 + 4 * Own(square, 0, 91), every = takes + 0.6 + 4 * Own(square, 1, 91), at = t / every + Own(square, 2, 91), round = Math.Floor(at), since = (at - round) * every;
                if (since >= takes) continue;
                int one = square * 977 + (int)round;
                double fromX = (cx + Own(one, 1, 92)) * Drifts, fromY = (cy + Own(one, 2, 92)) * Drifts, high = 36 + 44 * Own(one, 3, 92), fast = 8 + 7 * Own(one, 4, 92), aside = 1 + 2.4 * Own(one, 5, 92), began = Wind(t - since);
                double u = since / takes, gone = wind - began;
                double x = fromX + fast * gone + 5 * Math.Sin(since * (0.9 + 0.5 * Own(one, 6, 92)) + one % 7), y = fromY + aside * gone, h = high * (1 - u) + 3 * Math.Sin(since * 1.7 + one % 5) * Math.Sin(Math.PI * u);
                if (PlaceOffScreen(x, y - h / 2, h / 2) || Hindered(world, t - since, takes, began, fromX, fromY, high, fast, aside)) continue;
                Aloft(one, placeLeft + x, placeTop + y, h, since, takes, 1000 + (cy & 63) * 64 + (cx & 63));
            }
    }

    // Whether it would, anywhere on its way, go before or behind a gate, over a room's floor, or over what is not under the sky: then it is not there at all, from first to last.
    bool Hindered(World world, double from, double takes, double began, double fromX, double fromY, double high, double fast, double aside)
    {
        for (int k = 0; k <= 5; k++)
        {
            double u = k / 5.0, gone = Wind(from + takes * u) - began, x = fromX + fast * gone, y = fromY + aside * gone, seen = y - high * (1 - u);
            // (Nor anywhere but over the place itself: a meadow or a grove beside it lies under the sky too, and has no petals of the Blushgrove's in its air, which would all be gone at a stroke as the player left the place behind.)
            if (x < 0 || y < 0 || x >= BlushgrovePlan.Wide * World.TS || y >= BlushgrovePlan.High * World.TS) return true;
            ushort ground = world.GetTile(TileLayer.Ground, Num.FloorToInt((placeLeft + x) / World.TS), Num.FloorToInt((placeTop + y) / World.TS));
            if (ground == Tiles.GroveRoom || !Tiles.IsSky[ground]) return true;
            foreach ((int gx, int gy) in GrovePlaces.Gates)
                if (Math.Abs(x - gx) < 50 && seen > gy - 80 && seen < gy + 8) return true;
        }
        return false;
    }

    // How far the wind has carried what it carries, in seconds of its ordinary breath: it freshens each time it comes to ring the bells (Blushgrove.WindEvery), for five seconds.
    static double Wind(double t)
    {
        double often = Math.Floor(t / Blushgrove.WindEvery);
        return t + 4.5 * (often + Smooth((t - often * Blushgrove.WindEvery) / 5));
    }
}
