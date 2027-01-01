// Flit: an insect on small wings with nobody to mind (decision 0270): it goes to something (CreatureKind.Fancies) by way of everywhere, sits there for a while, and goes on to the next. A butterfly goes from flower to flower; a moth goes to any light, and round it; a firefly is about the place where it is at home.
//
// Where it goes is its Root, and for how long it sits its Rest: both saved and hashed for it. Which way it flies just now is its wander, as any critter's is.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public static class Flit
{
    const int TS = World.TS;

    /// <summary>How far off it finds the next flower, and a light; how far from home it goes, and how far at a time while it looks for a light; and how near somebody must come before it is up, in tiles.</summary>
    public const double Flowers = 7, Lights = 34, Home = 2.6, Searches = 7, Startled = 1.35;

    internal static void Step(Mob mob, CreatureKind kind, GameSession s, double dt)
    {
        Player player = s.Player;
        double px = mob.Body.X - player.Body.X, py = mob.Body.Y - player.Body.Y, startled = Startled * TS * (1 - Calm(player));
        // A light is what a moth wants most: one it can see, set down a moment ago or come in sight of, has it up and on its way.
        if (kind.Fancies == Fancy.Lights && (s.TickNo + mob.Id) % 20 == 0 && s.Census.LightNear(mob.Body.X, mob.Body.Y, Lights) is { } light
            && (light.X - mob.Root.X) * (light.X - mob.Root.X) + (light.Y - mob.Root.Y) * (light.Y - mob.Root.Y) > 9 * TS * TS)
        {
            mob.Rest = 0;
            Goes(mob, kind, s);
        }
        if (mob.Rest > 0)
        {
            // It sits. Whoever walks up to it has it up again.
            mob.Wander = (0, 0, 0);
            if (!player.Alive || !player.Walking || px * px + py * py > startled * startled) return;
            mob.Rest = 0;
            Goes(mob, kind, s);
        }
        mob.Wander.For -= dt;
        double dx = mob.Root.X - mob.Body.X, dy = mob.Root.Y - mob.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
        if (far < 4)
        {
            // There. It sits down, and has made up its mind about where to next when it gets up.
            bool sits = kind.Fancies != Fancy.Lights || s.Census.LightNear(mob.Body.X, mob.Body.Y, 3) == null;
            Goes(mob, kind, s);
            if (sits)
            {
                mob.Rest = s.Random.Between(kind.SitsFrom, kind.SitsTo);
                mob.Wander = (0, 0, 0);
                return;
            }
            (dx, dy) = (mob.Root.X - mob.Body.X, mob.Root.Y - mob.Body.Y);
            far = Math.Max(1, Math.Sqrt(dx * dx + dy * dy));
        }
        if (mob.Wander.For <= 0)
        {
            // By way of everywhere: a little to this side, a little to that, the less the nearer it is.
            double aside = (s.Random.Next() - 0.5) * Math.PI * (far > 1.5 * TS ? 1.0 : 0.5), c = StableMath.Cos(aside), n = StableMath.Sin(aside);
            mob.Wander = ((dx * c - dy * n) / far, (dx * n + dy * c) / far, s.Random.Between(0.18, 0.42));
        }
        mob.Face(mob.Wander.X, mob.Wander.Y);
        double will = kind.Fancies == Fancy.Lights && far > 2.5 * TS ? 0.72 : 0.4; // (to a light it does not dawdle)
        (mob.PushX, mob.PushY) = (mob.Wander.X * kind.Speed * will * Body.Drag, mob.Wander.Y * kind.Speed * will * Body.Drag);
    }

    /// <summary>How much nearer small animals let somebody come, from 0 to 0.8, with what they wear (ItemKind.Calms).</summary>
    public static double Calm(Player player) => Math.Min(0.8, player.Bag.Of(static k => k.Calms));

    // Where to next.
    static void Goes(Mob mob, CreatureKind kind, GameSession s)
    {
        mob.Wander.For = 0;
        (double x, double y) = (mob.Body.X, mob.Body.Y);
        switch (kind.Fancies)
        {
            case Fancy.Lights when s.Census.LightNear(x, y, Lights) is { } light:
                // Round it, never quite to it.
                double turn = s.Random.Next() * Math.PI * 2, out_ = s.Random.Between(0.5, 1.5) * TS;
                mob.Root = (light.X + StableMath.Cos(turn) * out_, light.Y + StableMath.Sin(turn) * out_ * 0.8);
                return;
            case Fancy.Flowers:
                int tx = Num.FloorToInt(x / TS), ty = Num.FloorToInt(y / TS), wide = (int)Flowers;
                for (int k = 0; k < 14; k++)
                {
                    int fx = tx + s.Random.Between(-wide, wide), fy = ty + s.Random.Between(-wide, wide);
                    if (fx == tx && fy == ty || Array.IndexOf(Tiles.FlowerKinds, s.World.GetTile(TileLayer.Object, fx, fy)) < 0) continue;
                    // (On its head, not at its foot.)
                    mob.Root = ((fx + 0.5) * TS, (fy + 0.5) * TS);
                    return;
                }
                break;
            case Fancy.Home:
                break;
        }
        // Nothing of the sort about: somewhere near, over ground it keeps to. One that is at home stays about it.
        double most = kind.Fancies == Fancy.Lights ? Searches : Home;
        for (int k = 0; k < 6; k++)
        {
            double to = s.Random.Next() * Math.PI * 2, far = s.Random.Between(0.6, most) * TS, nx = x + StableMath.Cos(to) * far, ny = y + StableMath.Sin(to) * far;
            int gx = Num.FloorToInt(nx / TS), gy = Num.FloorToInt(ny / TS);
            if (s.World.IsWall(gx, gy) || !Collision.Clear(s.World, x, y, nx, ny) || Creatures.KeepsTo(kind.Id) is { } keeps && !keeps[s.World.GetTile(TileLayer.Ground, gx, gy)]) continue;
            mob.Root = (nx, ny);
            return;
        }
        mob.Root = (x, y);
    }
}
