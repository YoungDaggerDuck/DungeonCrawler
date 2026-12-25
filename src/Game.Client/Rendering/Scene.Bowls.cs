// Fish that live behind glass (decision 0159; Scene.cs is the hub): the one in a bowl that stands in somebody's room, and those of the glass box on the bar of the tavern, where whatever the player has caught may come and live; before that there is bread in it. Which fish there are is Game.Sim's to
// say (Bowls, Errands, Angling); where in the water each is just now is told here from the clock alone, and decides nothing.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    // Where the glass box stands, in pixels from the hollow's corner: its left side and its foot; the counter's foot, which it is drawn just after; and how many fish are in it at once.
    const int BoxX = 361, BoxFoot = 130, CounterFoot = 144, BoxFish = 6;

    static readonly Rgba GlassLight = new(128, 214, 226);

    // Who is in the box, and for what day and how many kinds that was worked out.
    readonly FishKind?[] boxed = new FishKind?[BoxFish];
    int boxedDay = -1, boxedKinds = -1;

    void AddBowls(GameSession session, double clock)
    {
        int x0 = Num.FloorToInt((placeX - seenX) / World.TS) - 1, x1 = Num.FloorToInt((placeX + seenX) / World.TS) + 1, y0 = Num.FloorToInt((placeY - seenY) / World.TS) - 1, y1 = Num.FloorToInt((placeY + seenY) / World.TS) + 2;
        for (int ty = y0; ty <= y1; ty++)
            for (int tx = x0; tx <= x1; tx++)
            {
                if (session.World.GetTile(TileLayer.Object, tx, ty) != Tiles.FishBowl) continue;
                double x = (tx + 0.5) * World.TS, y = (ty + 1) * World.TS;
                int id = 3_200_000 + (ty & 511) * 512 + (tx & 511);
                if (Bowls.In(session.World.GetState(TileLayer.Object, tx, ty)) is { } fish) Swims(fish, x, y - 7, 1.6, 0.9, clock + 13.7 * Hash.Hash2(tx, ty, 77), y + 0.3, id);
                PixelCanvas front = art.Fish.Glass(1);
                Movers.Add(new Mover { Picture = front, OriginX = front.Width / 2, OriginY = front.Height, X = x, Y = y, Depth = y + 0.4, Order = 2, Id = id + 1 });
            }
    }

    // A fish in its water about a place, so many pixels to each side and up and down. It goes over, stands a while, turns and comes back; what lives on the bottom hardly leaves its place.
    void Swims(FishKind fish, double x, double y, double wide, double high, double t, double depth, int id)
    {
        double pace = fish.Creeps ? 0.10 : 0.30 / (0.7 + 0.3 * fish.Weight), a = t * pace, turn = a - Math.Floor(a), way = turn < 0.5 ? 1 : -1, over = Smooth((turn < 0.5 ? turn : turn - 0.5) * 2 * 1.35);
        double at = way > 0 ? -1 + 2 * over : 1 - 2 * over, up = fish.Creeps ? high : high * Math.Sin(t * 0.9 + 1.3 * Math.Sin(t * 0.37));
        PixelCanvas picture = art.Fish.Tiny(fish, way < 0);
        Movers.Add(new Mover { Picture = picture, OriginX = picture.Width / 2, OriginY = picture.Height / 2, X = x + Math.Round(wide * at), Y = y + Math.Round(up), Depth = depth, Order = 2, Id = id });
    }

    // The glass box on the bar: with bread in it from when Birger has his plan with it, with water from when it has worked.
    void AddGlassBox(GameSession session, ErrandState birger, double clock)
    {
        bool water = birger.Past("ten-kinds");
        if (!water && birger.Now is not { Name: "ten-kinds" } || session.Tavern.State is not { } st) return;
        double x = st.X * World.TS + BoxX, y = st.Y * World.TS + BoxFoot, depth = st.Y * World.TS + CounterFoot;
        PixelCanvas whole = art.Fish.Glass(water ? 2 : 4), front = art.Fish.Glass(water ? 3 : 5);
        Movers.Add(new Mover { Picture = whole, OriginY = whole.Height, X = x, Y = y, Depth = depth + 0.2, Order = 2, Id = 3_100_100 });
        if (water)
        {
            Fills(session);
            double middle = x + whole.Width / 2.0, bed = y - 5.5;
            for (int k = 0; k < BoxFish; k++)
            {
                if (boxed[k] is not { } fish) continue;
                // Each has a height of its own to keep to, and a stretch of the box.
                Swims(fish, middle + 9 * (k % 3 - 1) + (k > 2 ? 4 : -3), fish.Creeps ? bed - 2 : y - 9 - 3.4 * ((k + k / 3) % 3), fish.Creeps ? 3 : 6, fish.Creeps ? 0 : 1.2, clock + 5.3 * k, depth + 0.22 + 0.01 * k, 3_100_110 + k);
            }
            // A string of bubbles by the arch.
            for (int k = 0; k < 3; k++)
            {
                double q = clock * 0.45 + k / 3.0;
                q -= Math.Floor(q);
                PixelCanvas bubble = art.Fish.Bubble(0);
                Movers.Add(new Mover { Picture = bubble, OriginX = bubble.Width / 2, OriginY = bubble.Height / 2, X = x + 22 + Math.Round(Math.Sin(q * 9 + k) * 1.2), Y = y - 6 - Math.Round(14 * q), Depth = depth + 0.3, Order = 2, Id = 3_100_130 + k });
            }
            Lights.Add(new MovingLight { X = middle, Y = y + 2, Reach = 3.6, Colour = GlassLight, Strength = 0.62 + 0.05 * Math.Sin(clock * 1.7) });
        }
        Movers.Add(new Mover { Picture = front, OriginY = front.Height, X = x, Y = y, Depth = depth + 0.4, Order = 2, Id = 3_100_140 });
    }

    // Who swims in it today: the rarest of what the player has caught in three of the places, and in the others whoever's turn it is.
    void Fills(GameSession session)
    {
        int day = (int)Math.Floor(session.Tavern.Hours / 24), kinds = session.Angling.Kinds;
        if (day == boxedDay && kinds == boxedKinds) return;
        (boxedDay, boxedKinds) = (day, kinds);
        Array.Clear(boxed);
        for (int place = 0; place < BoxFish; place++)
        {
            FishKind? best = null;
            double most = double.MinValue;
            for (int k = 0; k < Fishes.All.Length; k++)
            {
                FishKind fish = Fishes.All[k];
                if (session.Angling.Caught(fish).Count == 0 || Array.IndexOf(boxed, fish) >= 0) continue;
                double worth = Hash.Hash2(k, day, 78) + (place < 3 ? 4 * (int)fish.Grade : 0);
                if (worth > most) (most, best) = (worth, fish);
            }
            boxed[place] = best;
        }
    }
}
