// What is in the air of Amberhollow (Scene.Tavern.cs is the hub): smoke out of its chimneys, steam off the pots and the tubs, sparks over its fires, the day that falls in at its windows with dust in it, fireflies of an evening, and leaves: those that come down off the maple, one after the
// other, those the wind carries, and the few that lift under somebody's feet. All of it comes from the clock and the place, and only what is near is made.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    void AddTavernAir(GameSession session)
    {
        TempleView view = Temple;
        double t = placeNow, dusk = placeDusk;
        (int hx, int hy) = TavernPlaces.House;
        AddLeaves(session);

        // Steam off the kettles and the pots, and off the tubs; smoke over the great chimney and the baker's.
        Steam(TavernPlaces.Stove.X - 4, TavernPlaces.Stove.Y - 30, 20, 21, 4, 4, 0.26, 0.26);
        Steam(TavernPlaces.Kettle.X + 1, TavernPlaces.Kettle.Y - 40, 30, 22, 7, 12, 0.20, 0.30);
        foreach ((int x, int y) in TavernPlaces.Tubs) Steam(x, y - 16, 26, 23 + x % 7, 7, 26, 0.16, 0.24);
        Steam(TavernPlaces.Hearth.X, TavernPlaces.Hearth.Y - 74, 46, 24, 9, 6, 0.11, 0.26);
        Steam(TavernPlaces.Oven.X, TavernPlaces.Oven.Y - 62, 40, 25, 7, 4, 0.12, 0.24);
        Steam(TavernPlaces.Fire.X, TavernPlaces.Fire.Y - 26, 44, 26, 7, 5, 0.14, 0.18);

        foreach ((int x, int y, double high) in (ReadOnlySpan<(int, int, double)>)[(TavernPlaces.Hearth.X, TavernPlaces.Hearth.Y - 14, 26), (TavernPlaces.Fire.X, TavernPlaces.Fire.Y - 14, 52)])
        {
            if (Math.Abs(x - placeX) > 360 || Math.Abs(y - placeY) > 260) continue;
            for (int k = 0; k < 11; k++)
            {
                double u = (t * 0.5 * (0.6 + 0.8 * Own(k, 1, 63)) + Own(k, 2, 63)) % 1;
                if (u < 0.85) view.Lights.Add(new TempleView.Point(placeLeft + x + 18 * (Own(k, 3, 63) - 0.5) + 5 * Math.Sin(u * 7 + k), placeTop + y - high * u, new Rgba(255, (byte)(176 - 70 * u), 74), 1 - u));
            }
        }

        // The day comes in at the windows of the north wall and lies on the floors, with dust in it.
        if (dusk < 0.6 && placeY < hy + 420)
            foreach ((int x, int y) in sills)
            {
                if (Math.Abs(x + 14 - placeX) > 380) continue;
                PixelCanvas ray = art.Ray(64, 22, SunRay);
                view.InAir.Add(new TempleView.Laid(ray, placeLeft + x + 16, placeTop + y + 24, 0.66 * (1 - dusk / 0.6)));
                for (int k = 0; k < 7; k++)
                    view.Lights.Add(new TempleView.Point(placeLeft + x + 6 + 26 * Own(k, x, 64) + 4 * Math.Sin(t * 0.4 + k), placeTop + y + (46 * Own(k, x, 65) + 2.0 * t * (0.4 + Own(k, 3, 65))) % 46, new Rgba(255, 232, 186), 0.5 * (1 - dusk / 0.6) * Math.Max(0, Math.Sin(t * 0.7 + 2 * k + x))));
            }

        if (dusk > 0.35) Fireflies(session.World, 0.8 * Smooth((dusk - 0.35) / 0.5));
    }

    // Under the windows of its north wall.
    static readonly (int X, int Y)[] sills = [.. TavernDrawings.SunnyAt.Select(static at => (at.X + 8, at.Y + 2))];

    void AddLeaves(GameSession session)
    {
        TavernArt own = TavernOf;
        TempleView view = Temple;
        double t = placeNow;
        PetalCover leaves = tavern.Leaves!;

        Player player = session.Player;
        leaves.Land(t);
        if (player.Alive) leaves.Walk(t, PlayerX, PlayerY + player.Body.HalfH - 1, player.Body.VX, player.Body.VY);
        foreach (ref readonly PetalCover.Flight f in leaves.Aloft.AsSpan())
        {
            if (!f.Flies) continue;
            (double x, double y, double h, int turn) = PetalCover.At(f, t);
            Movers.Add(new Mover { Picture = own.Leaves[f.Tone, turn, 0], X = x, Y = y, H = h, Depth = y + 0.5, Order = 1 });
            view.OnFloor.Add(new TempleView.Point(x, y, Rgba.Black, 0.18, 1));
        }

        // Off the crown of the maple.
        (int treeX, int treeY) = TavernPlaces.Tree;
        if (Math.Abs(placeX - treeX) < 400 && Math.Abs(placeY - treeY) < 340)
            for (int k = 0; k < 13; k++)
            {
                double fromX = treeX + 54 * (Own(k, 1, 19) * 2 - 1), fromY = treeY + 4 + 26 * Own(k, 2, 19), z = 40 + 30 * Own(k, 3, 19), takes = z / (9 + 5 * Own(k, 4, 19)), waits = 3 + 6 * Own(k, 5, 19), u = (t + 40 * Own(k, 6, 19)) % (takes + waits) / takes;
                if (u >= 1) continue;
                double x = fromX + (8 + 18 * Own(k, 7, 19)) * u + 5 * Math.Sin(u * 10 + k) * Math.Sqrt(Math.Sin(Math.PI * u)), y = fromY + (3 + 8 * Own(k, 8, 19)) * u;
                LeafAloft(k, placeLeft + x, placeTop + y, z * (1 - u), u * takes, takes, 700 + k);
            }

        // And those the wind carries, as the Blushgrove's petals are (Adrift): each square has one.
        double wind = Wind(t);
        for (int cy = (int)Math.Floor((placeY - 150) / LeafDrifts); cy <= (int)Math.Floor((placeY + 190) / LeafDrifts); cy++)
            for (int cx = (int)Math.Floor((placeX - 380) / LeafDrifts); cx <= (int)Math.Floor((placeX + 240) / LeafDrifts); cx++)
            {
                int square = cx + 131 * cy;
                double takes = 6 + 4 * Own(square, 0, 95), every = takes + 2 + 5 * Own(square, 1, 95), at = t / every + Own(square, 2, 95), round = Math.Floor(at), since = (at - round) * every;
                if (since >= takes) continue;
                int one = square * 977 + (int)round;
                double fromX = (cx + Own(one, 1, 96)) * LeafDrifts, fromY = (cy + Own(one, 2, 96)) * LeafDrifts, high = 34 + 36 * Own(one, 3, 96), fast = 8 + 7 * Own(one, 4, 96), aside = 1 + 2.4 * Own(one, 5, 96), began = Wind(t - since);
                double u = since / takes, gone = wind - began, x = fromX + fast * gone + 5 * Math.Sin(since * (0.9 + 0.5 * Own(one, 6, 96)) + one % 7), y = fromY + aside * gone, h = high * (1 - u) + 3 * Math.Sin(since * 1.7 + one % 5) * Math.Sin(Math.PI * u);
                if (Math.Abs(x - placeX) > 240 || Math.Abs(y - placeY) > 200 || Roofed(session.World, t - since, takes, began, fromX, fromY, fast, aside, high)) continue;
                LeafAloft(one, placeLeft + x, placeTop + y, h, since, takes, 1000 + (cy & 63) * 64 + (cx & 63));
            }
    }

    const int LeafDrifts = 74;

    void LeafAloft(int k, double x, double y, double h, double since, double takes, int id)
    {
        TavernArt own = TavernOf;
        int turn = (int)(since * (2.0 + 1.6 * Own(k, 8, 97)) + k) & 3, tree = (int)(Own(k, 7, 97) * 4) & 3, size = Own(k, 9, 97) < 0.55 && Math.Min(since, takes - since) > 0.3 ? 1 : 0;
        PixelCanvas leaf = own.Leaves[tree, turn, size];
        Movers.Add(new Mover { Picture = leaf, X = x, Y = y, H = h, Depth = y + 0.5, Order = 1, Id = id });
        if (h < 24) Temple.OnFloor.Add(new TempleView.Point(x, y, Rgba.Black, 0.18, 1));
    }

    // Whether it would, anywhere on its way, go over a room or over what is not under the sky, or be seen before one, as high as it flies: then it is not there at all.
    bool Roofed(World world, double from, double takes, double began, double fromX, double fromY, double fast, double aside, double high)
    {
        for (int k = 0; k <= 5; k++)
        {
            double gone = Wind(from + takes * k / 5.0) - began, x = placeLeft + fromX + fast * gone, y = placeTop + fromY + aside * gone;
            if (!Open(x, y) || !Open(x, y - high * (1 - k / 5.0))) return true;
        }
        return false;

        bool Open(double x, double y) => world.GetTile(TileLayer.Ground, Num.FloorToInt(x / World.TS), Num.FloorToInt(y / World.TS)) is Tiles.TavernGrass or Tiles.TavernEarth;
    }
}
