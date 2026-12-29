// A film of the first metals, as somebody meets them (milestone 26): a vein of copper dug with a stone pick, bars melted and a pick, a sword and armour of copper made of them; tin dug out of rimstone, which copper opens; bronze, an anvil and armour of that; and slate, which only bronze opens. It is played in a real world by a
// script, an order at a time. build/shots/metal/film/ has a folder for each scene; tools/film.sh joins them.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class MetalFilmTests
{
    const int TS = World.TS;

    static (int X, int Y) TileOf(Hands h) => (Num.FloorToInt(h.Player.Body.X / TS), Num.FloorToInt(h.Player.Body.Y / TS));

    [GpuTest]
    public static void FromOreToBronze(Renderer2D renderer)
    {
        GameSession session = NewGame.Start(2);
        session.Spawning.Quiet = true;
        using var film = new Film(renderer, session, false, ["metal", "film"]) { Step = Film.Watched ? Film.Every : 30 };
        Hands h = film.Hands;
        World w = h.World;
        film.Cut();

        Bags((Items.StonePick, 1), (Items.Torch, 40));
        At(-24, -4);
        Check.That(Before(Tiles.StoneCopper, out (int X, int Y) copper), "There is a vein of copper not far from home that one can stand before.");
        Stands(copper, Items.StonePick);
        film.Scene("01-copper");
        h.For(0.5);
        Go(copper.X, copper.Y + 1);
        Follows(Tiles.StoneCopper, Items.StonePick, copper, 2);
        Check.That(Has(Items.CopperOre) > 0, "It gives ore.");

        Bags((Items.StonePick, 1), (Items.Torch, 40), (Items.CopperOre, 60), (Items.Named("wood")!.Id, 60), (Items.Moss, 30));
        Smithy();
        film.Scene("02-at-the-furnace");
        h.PointAtTile(-1, -1).For(0.5);
        Makes("copper-bar", 6, 2.0);
        Makes("copper-bar", 6, 1.4);
        Makes("copper-bar", 12, 0.3);
        h.PointAtTile(1, -1).For(0.4);
        Makes("copper-pick", 1, 0.7);
        Makes("copper-sword", 1, 0.7);
        Dresses("copper-helmet", "copper-breastplate", "copper-leggings");
        h.PointAtTile(0, 4).For(1.6);
        Check.Equal("copper", h.Player.Bag.WornSet?.Name ?? "", "All three pieces of copper are made and worn.");

        Bags((Items.CopperPick, 1), (Items.Arm(ArmKind.Sword, false), 1), (Items.Torch, 40));
        film.Cut();
        h.Say("/go rimstone-pools").For(12);
        (int X, int Y) tin = Tin();
        Stands(tin, Items.CopperPick);
        film.Scene("03-tin");
        h.For(0.5);
        Go(tin.X, tin.Y + 1);
        Follows(Tiles.RimstoneTin, Items.CopperPick, tin, 4);
        Check.That(Has(Items.TinOre) > 0, "Copper opens rimstone, and there is tin in it.");

        Bags((Items.CopperPick, 1), (Items.Arm(ArmKind.Sword, false), 1), (Items.Anvil, 1), (Items.CopperOre, 80), (Items.TinOre, 60), (Items.Named("wood")!.Id, 60), (Items.Moss, 30));
        Smithy();
        film.Scene("04-bronze");
        h.PointAtTile(-1, -1).For(0.4);
        Makes("bronze-bar", 12, 1.8);
        Makes("bronze-bar", 24, 0.8);
        h.Hold(Items.Anvil).PointAtTile(2, 0).For(0.3).Click().For(0.6);
        h.Hold(Items.CopperPick).PointAtTile(2, 0);
        Makes("bronze-pick", 1, 1.5);
        Dresses("bronze-helmet", "bronze-breastplate", "bronze-leggings");
        Makes("bronze-hammer", 1, 0.4);
        h.PointAtTile(0, 4).For(1.6);
        Check.Equal("bronze", h.Player.Bag.WornSet?.Name ?? "", "And all three of bronze.");

        Bags((Items.BronzePick, 1), (Items.Arm(ArmKind.Hammer, true), 1), (Items.Torch, 40));
        film.Cut();
        h.Say("/go slate-hollow").For(12);
        Check.That(Before(Tiles.SlateWall, out (int X, int Y) slate), "There is slate that one can stand before.");
        Stands(slate, Items.BronzePick);
        film.Scene("05-into-the-slate");
        h.For(0.5);
        Go(slate.X, slate.Y + 1);
        Follows(Tiles.SlateWall, Items.BronzePick, slate, 4);
        Check.That(!w.IsWall(slate.X, slate.Y), "Bronze opens it.");
        film.Cut();

        // What is in their bag, and nothing else.
        void Bags(params (ushort Item, int Count)[] with)
        {
            for (int i = 0; i < Bag.Slots; i++) h.Player.Bag.Put(i, i < with.Length ? new ItemStack(with[i].Item, with[i].Count) : ItemStack.Empty);
        }

        int Has(ushort item) => h.Player.Bag.CountInSlots(item);

        // Makes something, and waits.
        void Makes(string what, int times, double waits)
        {
            session.Orders.Add(Order.Craft(Recipes.Named(what)!.Id, times));
            h.For(waits);
        }

        // Makes pieces of armour, and puts each on as it is done, in place of what was worn there.
        void Dresses(params string[] pieces)
        {
            foreach (string piece in pieces)
            {
                Makes(piece, 1, 0.3);
                ushort item = Items.Named(piece)!.Id;
                for (int i = 0; i < Bag.Slots; i++)
                    if (h.Player.Bag[i].Item == item) h.Player.Bag.Put(i, ItemStack.Empty);
                for (int i = Bag.FirstGear; i < Bag.AllSlots; i++)
                    if (Bag.Fits(i, new ItemStack(item, 1))) { h.Player.Bag.Put(i, new ItemStack(item, 1)); break; }
                h.For(0.7);
            }
        }

        void At(int x, int y)
        {
            film.Cut();
            h.LeftStick(0, 0).Say($"/go {x} {y}").For(1);
            h.Player.StandAt((x + 0.5) * TS, (y + 0.5) * TS);
            h.PointAtScreen(6, 712).For(11);
        }

        void Go(int x, int y)
        {
            if (Hands.WayTo(w, TileOf(h), (wx, wy) => (wx, wy) == (x, y)) is { } way) h.Follow(way, secondsATile: 5);
        }

        void Dig(ushort with, (int X, int Y) block)
        {
            h.Hold(with).PointAtTile(block.X, block.Y).For(0.08).Button();
            h.Until(() => !w.IsWall(block.X, block.Y), 9);
            h.Button(false).PointAtScreen(6, 712).For(0.2);
        }

        // Digs on into it from below, through whatever of the kind is next to one, else straight on.
        void Follows(ushort ore, ushort with, (int X, int Y) at, int blocks)
        {
            Dig(with, at);
            Go(at.X, at.Y);
            for (int k = 1; k < blocks; k++)
            {
                (int px, int py) = TileOf(h);
                (int X, int Y)[] round = [(px, py - 1), (px - 1, py), (px + 1, py)];
                (int X, int Y) next = round.Where(q => w.GetTile(TileLayer.Wall, q.X, q.Y) == ore).Append((px, py - 1)).First();
                if (!w.IsWall(next.X, next.Y)) next = round.FirstOrDefault(q => w.IsWall(q.X, q.Y), next);
                Dig(with, next);
                Go(next.X, next.Y);
            }
            h.For(0.8);
        }

        // How many blocks of a kind lie together from one of its fronts on.
        int Together(ushort ore, int x, int y)
        {
            int more = 0;
            for (int oy = -3; oy <= 0; oy++)
                for (int ox = -2; ox <= 2; ox++)
                    if (w.GetTile(TileLayer.Wall, x + ox, y + oy) == ore) more++;
            return more;
        }

        bool Clear(int x, int y) => !w.IsWall(x, y) && Collision.At(w, x, y) == Layers.None && !Tiles.NoFooting(w.GetTile(TileLayer.Ground, x, y));

        // The nearest block of a kind that one can stand before, seen from its front, the more of the kind behind it the better.
        bool Before(ushort ore, out (int X, int Y) at)
        {
            (int px, int py) = TileOf(h);
            at = default;
            double best = double.MaxValue;
            for (int y = py - 40; y <= py + 40; y++)
                for (int x = px - 50; x <= px + 50; x++)
                {
                    if (w.GetTile(TileLayer.Wall, x, y) != ore) continue;
                    bool open = true;
                    for (int oy = 1; oy <= 3 && open; oy++)
                        for (int ox = -1; ox <= 1; ox++) open &= Clear(x + ox, y + oy);
                    double far = Math.Sqrt((x - px) * (x - px) + (y - py) * (y - py)) - 12 * Together(ore, x, y);
                    if (open && far < best) (best, at) = (far, (x, y));
                }
            return best < double.MaxValue;
        }

        // The greatest vein of tin round here. Nobody has dug to any yet: somebody has now.
        (int X, int Y) Tin()
        {
            (int hx, int hy) = TileOf(h);
            (int X, int Y) at = default;
            int most = -1;
            for (int y = hy - 40; y <= hy + 40; y++)
                for (int x = hx - 50; x <= hx + 50; x++)
                {
                    if (w.GetTile(TileLayer.Wall, x, y) != Tiles.RimstoneTin || w.GetTile(TileLayer.Wall, x, y + 1) == Tiles.RimstoneTin) continue;
                    if (Together(Tiles.RimstoneTin, x, y) is var more && more > most) (most, at) = (more, (x, y));
                }
            Check.That(most > 0, "There is tin in the rimstone round the pools.");
            for (int oy = 1; oy <= 5; oy++)
                for (int ox = -3 + oy % 2; ox <= 3 - (oy + 1) % 2; ox++)
                {
                    w.SetTile(TileLayer.Wall, at.X + ox, at.Y + oy, Tiles.None);
                    w.SetTile(TileLayer.Object, at.X + ox, at.Y + oy, Tiles.None);
                    w.SetTile(TileLayer.Ground, at.X + ox, at.Y + oy, Tiles.RimstoneGround);
                }
            return at;
        }

        // Stands before a block with something in hand, some torches set round.
        void Stands((int X, int Y) at, ushort with)
        {
            film.Cut();
            h.Player.StandAt((at.X + 0.5) * TS, (at.Y + 3.5) * TS);
            int set = 0;
            foreach ((int x, int y) in new[] { (at.X - 2, at.Y + 2), (at.X + 2, at.Y + 1), (at.X + 3, at.Y + 3), (at.X - 3, at.Y + 4), (at.X + 1, at.Y + 2), (at.X - 1, at.Y + 4), (at.X + 1, at.Y + 4) })
                if (set < 4 && Clear(x, y)) { w.SetTile(TileLayer.Object, x, y, Tiles.Torch); set++; }
            h.Hold(with).PointAtScreen(6, 712).For(11);
        }

        // The room one begins in, with a furnace and a workbench in it.
        void Smithy()
        {
            At(0, 1);
            for (int y = -6; y <= 6; y++)
                for (int x = -8; x <= 8; x++)
                    if (w.GetTile(TileLayer.Object, x, y) is var thing && thing != Tiles.None && thing != Tiles.Torch) w.SetTile(TileLayer.Object, x, y, Tiles.None);
            foreach ((int x, int y) in new[] { (-3, -2), (3, -2), (-3, 3), (4, 3) })
                if (session.Building.CanPlace(Tiles.Of(Tiles.Torch), x, y)) w.SetTile(TileLayer.Object, x, y, Tiles.Torch);
            w.SetTile(TileLayer.Object, -1, -1, Tiles.Named("furnace")!.Id);
            w.SetTile(TileLayer.Object, 1, -1, Tiles.Named("workbench")!.Id);
            h.For(2);
        }
    }
}
