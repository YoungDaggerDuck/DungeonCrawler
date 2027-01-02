// The arms for every way of fighting as they are used (decision 0285): a short scene each, those of the first day first and those of steel last (build/shots/arsenal/film/<scene>/). SANDBOX_SCENES=02,05 makes those alone; to be watched by somebody.

using Engine.Graphics;
using Engine.Testing;
using Game.Content;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;
using Tests.Support;

namespace Tests.Game;

public static class ArsenalFilmTests
{
    [GpuTest]
    public static void EachAsItIsUsed(Renderer2D renderer)
    {
        GameSession s = NewGame.Start(1);
        using var film = new Film(renderer, s, false, ["arsenal", "film"]) { Bars = false };
        var show = new Showing(s, film);
        Hands h = film.Hands;

        // Somebody comes, and one is at them with it, keeping so far off.
        void Fight(string name, ushort with, double from, string who, double stands, double seconds, double keeps, params (double X, double Y)[] at)
        {
            show.Stands = stands;
            show.Has(with, Items.Of(with).Stack > 1 ? 40 : 1);
            show.Stand(from, 0);
            show.Come(who, at);
            show.Films(name);
            show.Fights(seconds, keeps);
        }

        show.Cave("01-firefly-twig", () => Fight("01-firefly-twig", Items.FireflyTwig, -3, "moss-slime", 120, 3.6, 2.2, (2.0, -1.2), (3.0, 0.9)));
        show.Open("02-sharp-stone", "quiet-isle", "sky-grass", () => Fight("02-sharp-stone", Items.SharpStone, -3, "moss-slime", 110, 3.2, 2.0, (1.8, -0.6), (2.8, 0.9)));
        show.Open("03-walking-stick", "quiet-isle", "sky-grass", () =>
        {
            show.Has(Items.WalkingStick);
            show.Stand(-4, 0);
            show.Come("moss-slime", (1.6, 0.3));
            show.Films("03-walking-stick");
            show.Goes((Keys.D, 0.9));
            show.Fights(1.8, -1.0);
        });
        show.Cave("04-spark-stones", () => Fight("04-spark-stones", Items.SparkStones, -1, "bat-cave", 60, 3.4, -1.3, (1.6, -0.8), (2.6, 0.9), (3.2, -0.2)));
        show.Open("05-bubble-wand", "strand", "drift-sand", () => Fight("05-bubble-wand", Items.BubbleWand, -3, "moss-slime", 190, 4.0, 2.2, (1.8, -0.9), (2.4, 0.4), (3.6, -0.2)));
        show.Open("06-short-bow", "quiet-isle", "sky-grass", () => Fight("06-short-bow", Items.ShortBow, -3, "goblin", 130, 3.2, 2.2, (1.4, -0.5), (2.8, 0.8)));
        show.Open("07-sling-staff", "quiet-isle", "sky-grass", () =>
        {
            h.Player.Bag.Put(1, new ItemStack(Items.Stone, 40));
            show.Rock("stone-wall", -1, -3, -1, 3);
            show.Stands = 260;
            show.Has(Items.SlingStaff);
            show.Stand(-4, 0.2);
            show.Come("goblin", (1.6, -0.8), (2.4, 0.6), (3.2, -0.1));
            show.Films("07-sling-staff");
            show.Fights(3.4);
        });
        show.Cave("08-bone-bow", () => Fight("08-bone-bow", Items.BoneBow, -4, "rattler", 150, 3.8, 2.4, (1.2, 0.0), (2.4, 0.3), (3.4, -0.4)));
        show.Open("09-gong", "quiet-isle", "sky-grass", () => Fight("09-gong", Items.Gong, 0, "goblin", 200, 3.4, 0, (1.8, -0.5), (-1.9, 0.7), (0.3, 2.0), (-0.4, -2.0), (2.2, 1.4)));
        show.Open("10-iron-star", "strand", "drift-sand", () =>
        {
            Fight("10-iron-star", Items.IronStar, -3, "shore-goblin", 150, 2.6, 2.2, (1.6, -0.7), (2.8, 0.8));
            show.Goes((Keys.D, 1.2));
        });
        show.Open("11-bola", "quiet-isle", "sky-grass", () => Fight("11-bola", Items.Bola, -3, "goblin", 160, 3.6, 2.4, (1.8, -0.6), (3.4, 0.7)));
        show.Cave("12-glass-knife", () => Fight("12-glass-knife", Items.GlassKnife, -3, "goblin", 170, 3.0, 2.2, (1.4, 0.0), (2.2, 0.4), (3.2, -0.4)));
        show.Cave("13-lodestone-disc", () =>
        {
            show.Stands = 220;
            show.Has(Items.LodestoneDisc);
            show.Stand(-4, 0);
            show.Come("goblin", (0.6, -0.5), (1.8, 0.6));
            foreach ((double x, double y, ushort item) in new[] { (-0.6, 0.8, Items.Stone), (0.6, -0.9, Items.Stone), (1.6, 0.9, Items.Stone), (2.4, -0.3, Items.Stone) }) s.Drops.Burst(item, 2, (show.Stage.X + x) * World.TS, (show.Stage.Y + y) * World.TS);
            h.For(0.7);
            show.Films("13-lodestone-disc");
            show.Fights(3.4, 2.0);
        });
        show.Open("14-iron-crossbow", "quiet-isle", "sky-grass", () => Fight("14-iron-crossbow", Items.IronCrossbow, -4, "goblin", 180, 3.4, 2.6, (1.6, -0.5), (3.0, 0.7)));
        show.Cave("15-blunderbuss", () => Fight("15-blunderbuss", Items.Blunderbuss, -2, "goblin", 210, 3.6, 1.6, (1.0, -0.6), (1.6, 0.6), (2.6, 0.0)));
        show.Open("16-dust-devil", "strand", "drift-sand", () => Fight("16-dust-devil", Items.DustDevil, -3, "shore-goblin", 220, 3.8, 2.4, (1.4, -0.7), (2.4, 0.6), (3.6, -0.1)));
        show.Open("17-thunder-glass", "strand", "shore-sand", () =>
        {
            show.Has(Items.None, 0);
            show.Stand(-1, 0);
            show.Come("drizzle", (2.0, -1.0));
            s.Mobs.All[^1].Health = 9000;
            // (One stroke in three leaves some: it is filmed from just before the one that does.)
            int had = Glass();
            show.Films("17-thunder-glass");
            for (int k = 0; k < 60 * 14 && Glass() == had; k++) show.Goes((k / 70 % 2 == 0 ? Keys.A : Keys.D, 1.0 / 60));
            show.Stays(0.6);
            show.Goes((Keys.D, 0.5), (Keys.A, 0.5));
        });
        show.Cave("18-thunder-stone", () => Fight("18-thunder-stone", Items.ThunderStone, -3, "goblin", 210, 3.2, 2.2, (1.4, 0.0), (2.6, -1.2), (2.8, 1.1)));
        show.Open("19-steel-arrow", "quiet-isle", "sky-grass", () =>
        {
            show.Loaded(Items.SteelArrow);
            Fight("19-steel-arrow", Items.Named("steel-bow")!.Id, -4, "goblin", 230, 3.2, 2.4, (1.2, 0.0), (2.6, 0.2), (4.0, -0.2));
        });
        show.Open("20-steel-glaives", "quiet-isle", "sky-grass", () => Fight("20-steel-glaives", Items.SteelGlaives, -4, "goblin", 300, 3.8, 2.4, (1.2, -0.9), (2.4, 0.9), (3.4, 0.0)));
        show.Open("21-steel-javelin", "snow-camp", "snow", () => Fight("21-steel-javelin", Items.SteelJavelin, -4, "snow-goblin", 260, 3.2, 2.4, (1.0, 0.0), (2.2, 0.2), (3.4, -0.2)));
        show.Cave("22-steel-repeater", () => Fight("22-steel-repeater", Items.SteelRepeater, -4, "goblin", 260, 3.2, 2.4, (1.4, -0.4), (2.8, 0.6)));
        show.Open("23-long-gun", "quiet-isle", "sky-grass", () => Fight("23-long-gun", Items.LongGun, -8, "goblin-brute", 420, 4.0, 3.0, (5.0, -0.3), (7.0, 0.5)));
        show.Cave("24-opal-staff", () => Fight("24-opal-staff", Items.OpalStaff, -3, "goblin", 320, 4.2, 2.2, (1.4, -0.7), (2.4, 0.7), (3.4, 0.0)));
        show.Open("25-fire-arrow", "quiet-isle", "sky-grass", () =>
        {
            show.Loaded(Items.FireArrow);
            Fight("25-fire-arrow", Items.Named("iron-bow")!.Id, -4, "goblin", 210, 3.4, 2.4, (1.4, -0.4), (2.8, 0.6));
        });
        show.Open("26-feather-arrow", "palm-isle", "jungle-grass", () =>
        {
            show.Loaded(Items.FeatherArrow);
            Fight("26-feather-arrow", Items.Named("iron-bow")!.Id, -8, "goblin", 150, 3.0, 3.0, (5.0, -0.4), (6.6, 0.6));
        });
        show.Open("27-frost-bullet", "snow-camp", "snow", () =>
        {
            show.Loaded(Items.FrostBullet);
            Fight("27-frost-bullet", Items.PiratesGun, -4, "goblin", 260, 3.4, 2.4, (1.2, -0.4), (2.6, 0.6));
        });
        show.Open("28-fire-bullet", "strand", "drift-sand", () =>
        {
            show.Loaded(Items.FireBullet);
            Fight("28-fire-bullet", Items.LongGun, -5, "shore-goblin", 300, 3.4, 2.4, (1.6, -0.4), (3.0, 0.6));
        });
        show.Open("29-coral-shot", "strand", "drift-sand", () =>
        {
            show.Loaded(Items.CoralShot);
            Fight("29-coral-shot", Items.PiratesGun, -3, "shore-goblin", 260, 3.4, 2.0, (1.0, -0.8), (1.8, 0.7), (2.8, 0.0));
        });
        show.Open("30-spore-shot", "underglow", "threadsoil", () =>
        {
            foreach ((int x, int y) in new[] { (-8, 1), (-6, -3), (-5, 3), (-2, -4), (0, 3), (3, -3), (6, 3), (7, -2) }) s.World.SetTile(TileLayer.Object, show.Stage.X + x, show.Stage.Y + y, Tiles.Glowcap);
            show.Loaded(Items.SporeShot);
            Fight("30-spore-shot", Items.PiratesGun, -4, "goblin", 260, 3.8, 2.4, (1.4, -0.4), (2.4, 0.6), (3.4, -0.1));
        });
        film.Cut();
        return;

        int Glass() => s.Drops.All.Where(static d => d.Item == Items.ThunderGlass).Sum(static d => d.Count) + h.Player.Bag.CountOf(Items.ThunderGlass);
    }
}
